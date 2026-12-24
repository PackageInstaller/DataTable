namespace NativeGalleryNamespace
{
	public class NGCallbackHelper : MonoBehaviour
	{
		private bool autoDestroyWithCallback;

		private Action mainThreadAction;

		public static NGCallbackHelper Create(bool autoDestroyWithCallback)
		{
			NGCallbackHelper nGCallbackHelper = new GameObject("NGCallbackHelper").AddComponent<NGCallbackHelper>();
			nGCallbackHelper.autoDestroyWithCallback = autoDestroyWithCallback;
			UnityEngine.Object.DontDestroyOnLoad(nGCallbackHelper.gameObject);
			return nGCallbackHelper;
		}

		public void CallOnMainThread(Action function)
		{
			lock (this)
			{
				mainThreadAction = (Action)Delegate.Combine(mainThreadAction, function);
			}
		}

		private void Update()
		{
			if (mainThreadAction == null)
			{
				return;
			}
			try
			{
				Action action;
				lock (this)
				{
					action = mainThreadAction;
					mainThreadAction = null;
				}
				action();
			}
			finally
			{
				if (autoDestroyWithCallback)
				{
					UnityEngine.Object.Destroy(gameObject);
				}
			}
		}
	}
}
