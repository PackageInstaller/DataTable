namespace DeviceBattery
{
	public interface IDeviceBattery
	{
		float GetCurrentElectricity();

		float GetAverageElectricity();

		float GetVoltage();

		bool IsCharging();

		EDeviceThermalStatus GetThermalStatus();

		float GetThermalHeadroom();

		float GetLightHeadroomThreshold();

		void AddListener(IDeviceBatteryEventListener listener);

		void RemoveListener(IDeviceBatteryEventListener listener);

		void Update();

		void SetEnable(bool enable);

		bool GetEnable();

		void ClearAndResetAverageCurrent();
	}
}
