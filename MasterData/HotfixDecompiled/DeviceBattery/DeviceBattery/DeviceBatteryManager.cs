namespace DeviceBattery
{
	public class DeviceBatteryManager : MonoBehaviour
	{
		private static bool _isInited;

		private static IDeviceBattery _deviceBattery;

		public static IDeviceBattery DeviceBattery
		{
			get
			{
				if (_deviceBattery == null)
				{
					Init();
				}
				return _deviceBattery;
			}
		}

		public static void Init()
		{
			if (!_isInited)
			{
				_isInited = true;
				_deviceBattery = new AndroidDeviceBattery();
				GameObject gameObject = new GameObject("DeviceBatteryManager");
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
				gameObject.AddComponent<DeviceBatteryManager>();
			}
		}

		private void LateUpdate()
		{
			if (_deviceBattery != null)
			{
				_deviceBattery.Update();
			}
		}

		private void OnDestroy()
		{
			_isInited = false;
			_deviceBattery = null;
		}
	}
}
