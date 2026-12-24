namespace GCloud.TGPA
{
	public class TGPAGameComponent : MonoBehaviour
	{
		private static TGPAGameComponent sInstance;

		private ITGPACallback tgpaCallback;

		private ITGPASuperFrameCallback tgpaSuperFrameCallback;

		public static TGPAGameComponent Instance
		{
			get
			{
				if (sInstance == null)
				{
					GameObject gameObject = new GameObject("TGPAGameObject");
					sInstance = gameObject.AddComponent<TGPAGameComponent>();
					UnityEngine.Object.DontDestroyOnLoad(gameObject);
				}
				return sInstance;
			}
		}

		private void Start()
		{
		}

		private void Update()
		{
		}

		public void SetGameCallback(ITGPACallback callback)
		{
			tgpaCallback = callback;
		}

		public void notifySystemInfo(string json)
		{
			if (tgpaCallback != null)
			{
				tgpaCallback.notifySystemInfo(json);
			}
		}

		public void SetSuperFrameCallback(ITGPASuperFrameCallback callback)
		{
			tgpaSuperFrameCallback = callback;
		}

		public void notifySuperFrameInfo(string json)
		{
			if (tgpaSuperFrameCallback != null)
			{
				UnityEngine.Debug.Log("TGPA SuperFrame Callback is null");
				return;
			}
			VendorAbilityStatus status = JsonUtility.FromJson<VendorAbilityStatus>(json);
			NotifySuperFrameInfoToGameBase(status);
		}

		private void NotifySuperFrameInfoToGameBase(VendorAbilityStatus status)
		{
			switch (status.action)
			{
			case 1001:
				if (tgpaSuperFrameCallback != null)
				{
					tgpaSuperFrameCallback.IsSupported(status.type, status.isSupported, status.param);
				}
				break;
			case 1002:
				if (tgpaSuperFrameCallback != null)
				{
					tgpaSuperFrameCallback.SwitchStateChange(status.type, status.switchState, status.param);
				}
				break;
			}
		}
	}
}
