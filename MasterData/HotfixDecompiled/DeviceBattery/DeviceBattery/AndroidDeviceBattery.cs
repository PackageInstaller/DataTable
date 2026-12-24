namespace DeviceBattery
{
	public class AndroidDeviceBattery : IDeviceBattery
	{
		private float _voltage;

		private float _totalElectricity;

		private float _electricity;

		private BatteryStatus _batteryStatus;

		private bool _isCharging;

		private EDeviceThermalStatus _thermalStatus;

		private AndroidJavaObject _batteryManager;

		private object[] _currentElecParam = new object[1] { 2 };

		private object[] _paramNull = new object[0];

		private const int MaxElectricityDataCount = 50;

		private ConcurrentQueue<float> _electricityDataQueue = new ConcurrentQueue<float>();

		private AndroidThermalStatusChanged _thermalStatusListener;

		private int _sdkLevel;

		private int _lastQueryFrameCount = -1;

		private bool _supportPowerManager;

		private bool _enableElectricitySample;

		private bool _enable = true;

		private const float HeadroomQueryInterval = 1.5f;

		private const int HeadroomForecastSeconds = 10;

		private AndroidJavaObject _powerManager;

		private bool _supportHeadroom;

		private float _thermalHeadroom = float.NaN;

		private float _nextHeadroomQueryTime;

		private readonly object[] _headroomParam = new object[1] { 10 };

		private const int HeadroomThresholdsSdkLevel = 35;

		private const int ThermalStatusLight = 1;

		private float _lightHeadroomThreshold = float.NaN;

		private float[] _powerLevel = new float[6] { 0f, 1800f, 3240f, 4500f, 5400f, 6480f };

		private List<IDeviceBatteryEventListener> _listeners = new List<IDeviceBatteryEventListener>();

		public AndroidDeviceBattery()
		{
			AndroidJavaObject androidJavaObject = new AndroidJavaClass("com.unity3d.player.UnityPlayer").GetStatic<AndroidJavaObject>("currentActivity");
			_batteryManager = androidJavaObject.Call<AndroidJavaObject>("getSystemService", new object[1] { "batterymanager" });
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("android.os.Build$VERSION");
			_sdkLevel = androidJavaClass.GetStatic<int>("SDK_INT");
			_supportPowerManager = _sdkLevel >= 29;
			_supportHeadroom = _sdkLevel >= 30;
			if (_supportPowerManager)
			{
				_thermalStatusListener = new AndroidThermalStatusChanged();
				_powerManager = androidJavaObject.Call<AndroidJavaObject>("getSystemService", new object[1] { "power" });
				_powerManager.Call("addThermalStatusListener", _thermalStatusListener);
				if (_sdkLevel >= 35)
				{
					_lightHeadroomThreshold = QueryLightHeadroomThreshold();
				}
			}
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("registerReceiver", new object[2]
			{
				null,
				new AndroidJavaObject("android.content.IntentFilter", "android.intent.action.BATTERY_CHANGED")
			});
			if (androidJavaObject2 != null)
			{
				_voltage = (float)androidJavaObject2.Call<int>("getIntExtra", new object[2] { "voltage", 0 }) / 1000f;
			}
		}

		~AndroidDeviceBattery()
		{
			if (_supportPowerManager)
			{
				new AndroidJavaClass("com.unity3d.player.UnityPlayer").GetStatic<AndroidJavaObject>("currentActivity").Call<AndroidJavaObject>("getSystemService", new object[1] { "powermanager" }).Call("removeThermalStatusListener", _thermalStatusListener);
			}
		}

		private float ToMA(float maOrua)
		{
			if (!(Mathf.Abs(maOrua) < 10000f))
			{
				return maOrua / 1000f;
			}
			return maOrua;
		}

		public float GetCurrentElectricity()
		{
			return ToMA(_electricity);
		}

		public float GetAverageElectricity()
		{
			if (_electricityDataQueue.Count == 0)
			{
				return 0f;
			}
			return ToMA(_totalElectricity / (float)_electricityDataQueue.Count);
		}

		public float GetVoltage()
		{
			return _voltage;
		}

		public bool IsCharging()
		{
			return SystemInfo.batteryStatus == BatteryStatus.Charging;
		}

		public EDeviceThermalStatus GetThermalStatus()
		{
			return _thermalStatusListener?.ThermalStatus ?? EDeviceThermalStatus.None;
		}

		public float GetThermalHeadroom()
		{
			return _thermalHeadroom;
		}

		public float GetLightHeadroomThreshold()
		{
			return _lightHeadroomThreshold;
		}

		private float QueryLightHeadroomThreshold()
		{
			try
			{
				using AndroidJavaObject androidJavaObject = _powerManager.Call<AndroidJavaObject>("getThermalHeadroomThresholds", Array.Empty<object>());
				using AndroidJavaObject androidJavaObject2 = new AndroidJavaObject("java.lang.Integer", 1);
				using AndroidJavaObject androidJavaObject3 = androidJavaObject?.Call<AndroidJavaObject>("get", new object[1] { androidJavaObject2 });
				if (androidJavaObject3 == null)
				{
					return float.NaN;
				}
				float num = androidJavaObject3.Call<float>("floatValue", Array.Empty<object>());
				UnityEngine.Debug.Log($"[DeviceBattery] LIGHT 温控余量阈值 {num}");
				return (num > 0f) ? num : float.NaN;
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogWarning("[DeviceBattery] getThermalHeadroomThresholds 失败：" + ex.Message);
				return float.NaN;
			}
		}

		private void UpdateThermalHeadroom()
		{
			if (_supportHeadroom && _powerManager != null && !(Time.realtimeSinceStartup < _nextHeadroomQueryTime))
			{
				_nextHeadroomQueryTime = Time.realtimeSinceStartup + 1.5f;
				float num = _powerManager.Call<float>("getThermalHeadroom", _headroomParam);
				if (!float.IsNaN(num))
				{
					_thermalHeadroom = num;
				}
			}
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

		public void SetEnable(bool enable)
		{
			_enable = enable;
			if (!_enable)
			{
				_thermalStatus = EDeviceThermalStatus.None;
				_thermalHeadroom = float.NaN;
			}
		}

		public bool GetEnable()
		{
			return _enable;
		}

		public void Update()
		{
			if (!_enable)
			{
				return;
			}
			UpdateThermalHeadroom();
			if (Time.frameCount - _lastQueryFrameCount < 60)
			{
				return;
			}
			_lastQueryFrameCount = Time.frameCount;
			bool flag = false;
			if (_batteryStatus != SystemInfo.batteryStatus)
			{
				_batteryStatus = SystemInfo.batteryStatus;
				bool flag2 = _batteryStatus == BatteryStatus.Charging;
				if (flag2 != _isCharging)
				{
					flag = true;
					_isCharging = flag2;
				}
			}
			if (_enableElectricitySample && _sdkLevel >= 21)
			{
				_electricity = _batteryManager.Call<int>("getIntProperty", _currentElecParam);
				if (_electricityDataQueue.Count >= 50)
				{
					float result = 0f;
					if (_electricityDataQueue.TryDequeue(out result))
					{
						_totalElectricity -= result;
					}
				}
				_electricityDataQueue.Enqueue(_electricity);
				_totalElectricity += _electricity;
				if (!_supportPowerManager)
				{
					if (_electricityDataQueue.Count < 50)
					{
						_thermalStatus = EDeviceThermalStatus.None;
					}
					else
					{
						EDeviceThermalStatus thermalStatusByPower = GetThermalStatusByPower(GetAverageElectricity() * _voltage);
						if (thermalStatusByPower != _thermalStatus)
						{
							flag = true;
						}
						_thermalStatus = thermalStatusByPower;
					}
				}
			}
			if (_supportPowerManager)
			{
				EDeviceThermalStatus eDeviceThermalStatus = _thermalStatusListener.ThermalStatus;
				if (eDeviceThermalStatus == EDeviceThermalStatus.None && _electricityDataQueue.Count == 50 && !_isCharging)
				{
					eDeviceThermalStatus = GetThermalStatusByPower(GetAverageElectricity() * _voltage);
				}
				if (eDeviceThermalStatus != _thermalStatus)
				{
					flag = true;
				}
				_thermalStatus = eDeviceThermalStatus;
			}
			if (flag)
			{
				for (int i = 0; i < _listeners.Count; i++)
				{
					_listeners[i].UpdateBatteryEvent(_thermalStatus, _isCharging, shouldNotic: true);
				}
			}
		}

		private EDeviceThermalStatus GetThermalStatusByPower(float power)
		{
			if (_isCharging)
			{
				return EDeviceThermalStatus.None;
			}
			float num = Mathf.Abs(power);
			for (int i = 0; i < _powerLevel.Length; i++)
			{
				if (num < _powerLevel[i])
				{
					return (EDeviceThermalStatus)i;
				}
			}
			return EDeviceThermalStatus.None;
		}

		public void ClearAndResetAverageCurrent()
		{
			float result;
			while (_electricityDataQueue.TryDequeue(out result))
			{
			}
			_totalElectricity = 0f;
			_electricity = 0f;
		}
	}
}
