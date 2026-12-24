namespace DeviceBattery
{
	public class IOSDeviceBattery : IDeviceBattery
	{
		private ThermalState _thermalState;

		private float _thermalStateEnterTime;

		private bool _isCharging;

		private BatteryStatus _batteryStatus;

		private int _lastQueryFrameCount = -1;

		private List<IDeviceBatteryEventListener> _listeners = new List<IDeviceBatteryEventListener>();

		private bool _enable = true;

		private const float NominalHeadroom = 0.3f;

		private const float FairStartHeadroom = 0.7f;

		private const float FairEndHeadroom = 0.85f;

		private const float FairRampSeconds = 120f;

		private const float SeriousHeadroom = 1f;

		private const float CriticalHeadroom = 1.2f;

		public float GetCurrentElectricity()
		{
			return 0f;
		}

		public float GetAverageElectricity()
		{
			return 0f;
		}

		public float GetVoltage()
		{
			return 0f;
		}

		public void ClearAndResetAverageCurrent()
		{
		}

		public bool IsCharging()
		{
			return SystemInfo.batteryStatus == BatteryStatus.Charging;
		}

		public void SetEnable(bool enable)
		{
			_enable = enable;
			if (!_enable)
			{
				_thermalState = ThermalState.Nominal;
			}
		}

		public bool GetEnable()
		{
			return _enable;
		}

		public void AddListener(IDeviceBatteryEventListener listener)
		{
			if (!_listeners.Contains(listener))
			{
				_listeners.Add(listener);
			}
		}

		public void RemoveListener(IDeviceBatteryEventListener listener)
		{
			_listeners.Remove(listener);
		}

		public void Update()
		{
			if (!_enable || Time.frameCount - _lastQueryFrameCount < 60)
			{
				return;
			}
			_lastQueryFrameCount = Time.frameCount;
			bool flag = false;
			ThermalState thermalState = ProcessInfoBridge.ThermalState;
			if (thermalState != _thermalState)
			{
				_thermalState = thermalState;
				_thermalStateEnterTime = Time.realtimeSinceStartup;
				flag = true;
			}
			if (_batteryStatus != SystemInfo.batteryStatus)
			{
				_batteryStatus = SystemInfo.batteryStatus;
				bool flag2 = _batteryStatus == BatteryStatus.Charging;
				if (_isCharging != flag2)
				{
					_isCharging = flag2;
					flag = true;
				}
			}
			if (flag)
			{
				for (int i = 0; i < _listeners.Count; i++)
				{
					_listeners[i].UpdateBatteryEvent(GetThermalStatus(), _isCharging, shouldNotic: true);
				}
			}
		}

		public EDeviceThermalStatus GetThermalStatus()
		{
			return ProcessInfoBridge.ThermalState switch
			{
				ThermalState.Fair => EDeviceThermalStatus.Light, 
				ThermalState.Serious => EDeviceThermalStatus.Severe, 
				ThermalState.Critical => EDeviceThermalStatus.Critical, 
				_ => EDeviceThermalStatus.None, 
			};
		}

		public float GetThermalHeadroom()
		{
			if (!_enable)
			{
				return float.NaN;
			}
			switch (_thermalState)
			{
			case ThermalState.Fair:
			{
				float t = Mathf.Clamp01((Time.realtimeSinceStartup - _thermalStateEnterTime) / 120f);
				return Mathf.Lerp(0.7f, 0.85f, t);
			}
			case ThermalState.Serious:
				return 1f;
			case ThermalState.Critical:
				return 1.2f;
			default:
				return 0.3f;
			}
		}

		public float GetLightHeadroomThreshold()
		{
			return float.NaN;
		}
	}
}
