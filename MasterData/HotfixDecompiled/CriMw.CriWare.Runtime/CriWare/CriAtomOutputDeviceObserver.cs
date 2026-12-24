namespace CriWare
{
	public class CriAtomOutputDeviceObserver : CriMonoBehaviour
	{
		public enum OutputDeviceType
		{
			BuiltinSpeaker,
			WiredDevice,
			WirelessDevice
		}

		public delegate void DeviceConnectionChangeCallback(bool isConnected, OutputDeviceType deviceType);

		private static class UnsafeNativeMethods
		{
		}

		[SerializeField]
		private bool dontDestroyOnLoad;

		private bool lastIsConnected;

		private bool isConnected;

		private OutputDeviceType lastDeviceType;

		private OutputDeviceType deviceType;

		private static CriAtomOutputDeviceObserver instance;

		private static AndroidJavaObject checker;

		public static bool IsDeviceConnected
		{
			get
			{
				if (instance == null)
				{
					return false;
				}
				return instance.isConnected;
			}
		}

		public static OutputDeviceType DeviceType
		{
			get
			{
				if (instance == null)
				{
					return OutputDeviceType.BuiltinSpeaker;
				}
				return instance.deviceType;
			}
		}

		public static event DeviceConnectionChangeCallback OnDeviceConnectionChanged
		{
			add
			{
				_onDeviceConnectionChanged += value;
				if ((bool)instance)
				{
					value(IsDeviceConnected, DeviceType);
				}
			}
			remove
			{
				_onDeviceConnectionChanged -= value;
			}
		}

		private static event DeviceConnectionChangeCallback _onDeviceConnectionChanged;

		private void Awake()
		{
			if (instance != null)
			{
				UnityEngine.Object.Destroy(this);
				return;
			}
			if (!CriAtomPlugin.IsLibraryInitialized())
			{
				UnityEngine.Debug.LogError("[CRIWARE] Atom library is not initialized. Cannot setup CriAtomExOutputDeviceObserver.");
				UnityEngine.Object.Destroy(this);
				return;
			}
			instance = this;
			AndroidJavaObject androidJavaObject = new AndroidJavaClass("com.unity3d.player.UnityPlayer").GetStatic<AndroidJavaObject>("currentActivity");
			if (checker == null)
			{
				checker = new AndroidJavaObject("com.crimw.crijavaclasses.CriOutputDeviceObserver", androidJavaObject, gameObject.name, "CallbackFromObserver_ANDROID");
			}
			if (checker == null)
			{
				UnityEngine.Debug.LogError("[CRIWARE] Cannot load CriOutputDeviceObserver class in library.");
			}
			checker.Call("Start", androidJavaObject);
			CheckOutputDevice_ANDROID();
			isConnected = (lastIsConnected = IsDeviceConnected);
			deviceType = (lastDeviceType = DeviceType);
			if (_onDeviceConnectionChanged != null)
			{
				_onDeviceConnectionChanged(isConnected, deviceType);
			}
			if (dontDestroyOnLoad)
			{
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
			}
		}

		private void OnDestroy()
		{
			if (!(instance != this))
			{
				instance = null;
				AndroidJavaObject androidJavaObject = new AndroidJavaClass("com.unity3d.player.UnityPlayer").GetStatic<AndroidJavaObject>("currentActivity");
				if (androidJavaObject != null && checker != null)
				{
					checker.Call("Stop", androidJavaObject);
				}
				checker = null;
			}
		}

		public override void CriInternalUpdate()
		{
			isConnected = IsDeviceConnected;
			deviceType = DeviceType;
			if ((isConnected != lastIsConnected || deviceType != lastDeviceType) && _onDeviceConnectionChanged != null)
			{
				_onDeviceConnectionChanged(isConnected, deviceType);
			}
			lastIsConnected = isConnected;
			lastDeviceType = deviceType;
		}

		public override void CriInternalLateUpdate()
		{
		}

		private void CallbackFromObserver_ANDROID(string message)
		{
			if (message[0] == 'a')
			{
				CheckOutputDevice_ANDROID();
			}
			else if (message[0] == 'b')
			{
				StartCoroutine("CoroutineForCheck_ANDROID");
			}
		}

		private void CheckOutputDevice_ANDROID()
		{
			if (checker != null)
			{
				AndroidJavaObject androidJavaObject = new AndroidJavaClass("com.unity3d.player.UnityPlayer").GetStatic<AndroidJavaObject>("currentActivity");
				int num = checker.Call<int>("CheckOutputDeviceType", new object[1] { androidJavaObject });
				deviceType = (OutputDeviceType)num;
				isConnected = deviceType != OutputDeviceType.BuiltinSpeaker;
			}
		}

		private IEnumerator CoroutineForCheck_ANDROID()
		{
			for (float time = 0f; time < 2f; time += Time.deltaTime)
			{
				yield return null;
			}
			CheckOutputDevice_ANDROID();
		}
	}
}
