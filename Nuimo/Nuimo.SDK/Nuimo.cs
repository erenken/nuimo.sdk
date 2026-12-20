using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;
using Windows.Devices.Bluetooth;
using Windows.Devices.Bluetooth.GenericAttributeProfile;
using Windows.Devices.Enumeration;
using Windows.Storage.Streams;

namespace Nuimo.SDK
{
	public class Nuimo
	{
		private BluetoothLEDevice _nuimo = null;

		public async Task<bool> Connect(bool pairIfUnpaired = true)
		{
			//	Search for device paired first
			DeviceInformation deviceInformation = await GetDeviceInformation(true);

			//	Search for unpaird devices
			if (deviceInformation == null)
			{
				deviceInformation = await GetDeviceInformation(false);

				//	If we found the device then pair it if requested.
				//	Pairing makes initial detection so much faster.
				if (deviceInformation != null && pairIfUnpaired)
					await deviceInformation.Pairing.PairAsync();
			}

			if (deviceInformation != null)
				_nuimo = await BluetoothLEDevice.FromIdAsync(deviceInformation.Id);

			return _nuimo != null;
		}

		private static async Task<DeviceInformation> GetDeviceInformation(bool paired)
		{
			var deviceSelector = BluetoothLEDevice.GetDeviceSelectorFromPairingState(paired);

			//	Get a list of all devices
			var deviceInfoCollection = await DeviceInformation.FindAllAsync(deviceSelector);

			//	See if the devices found are a Nuimo and return that if not return null
			var deviceInfo = deviceInfoCollection.FirstOrDefault(di => di.Name.Equals("Nuimo", StringComparison.CurrentCultureIgnoreCase));
			return deviceInfo;
		}

		public bool Connected { get { return _nuimo != null; } }

		private async Task<GattCharacteristic> GetCharacteristicAsync(Guid serviceId, Guid characteristicId)
		{
			if (_nuimo == null)
				throw new InvalidOperationException("Connect to the Nuimo before accessing Bluetooth services.");

			var services = await _nuimo.GetGattServicesForUuidAsync(serviceId);
			if (services.Status != GattCommunicationStatus.Success || services.Services.Count == 0)
				throw new InvalidOperationException($"Nuimo service {serviceId} unavailable ({services.Status}).");

			var result = await services.Services[0].GetCharacteristicsForUuidAsync(characteristicId);
			if (result.Status != GattCommunicationStatus.Success || result.Characteristics.Count == 0)
				throw new InvalidOperationException($"Nuimo characteristic {characteristicId} unavailable ({result.Status}).");

			return result.Characteristics[0];
		}

		public async Task<byte> GetBatteryStatus()
		{
			var characteristic = await GetCharacteristicAsync(Constants.Services.Battery, Constants.Characteristics.Battery);
			var readResult = await characteristic.ReadValueAsync();

			var value = readResult.Value.ToArray();
			return value[0];
		}

		public async Task<string> GetDeviceInformation()
		{
			var characteristic = await GetCharacteristicAsync(Constants.Services.DeviceInformation, Constants.Characteristics.DeviceInformation);
			var readResult = await characteristic.ReadValueAsync();

			var value = Encoding.UTF8.GetString(readResult.Value.ToArray());
			return value;
		}

		public async Task<LED> GetLEDMatrix()
		{
			var characteristic = await GetCharacteristicAsync(Constants.Services.LEDMatrix, Constants.Characteristics.LEDMatrix);
			var readResult = await characteristic.ReadValueAsync();

			return LED.FromByteArrary(readResult.Value.ToArray());
		}

		public async Task SetLEDMatrix(string characterMatrix, byte brightness = 0x7F, byte timeout = 0x64)
		{
			var characteristic = await GetCharacteristicAsync(Constants.Services.LEDMatrix, Constants.Characteristics.LEDMatrix);

			LED led = new LED(characterMatrix, brightness, timeout);
			byte[] buffer = led.ToByteArrary();
			
			var writer = new DataWriter();
			writer.ByteOrder = ByteOrder.BigEndian;
			writer.WriteBytes(buffer);

			await characteristic.WriteValueAsync(writer.DetachBuffer());
		}
	}
}
