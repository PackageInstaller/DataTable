namespace VGame.SDK.FoldScreen
{
	[DisallowMultipleComponent]
	public sealed class TGPAFoldScreenReceiver : MonoBehaviour
	{
		private static TGPAFoldScreenReceiver sInstance;

		internal static void Ensure()
		{
			if (!(sInstance != null))
			{
				GameObject gameObject = new GameObject("TGPAFoldScreenObject");
				sInstance = gameObject.AddComponent<TGPAFoldScreenReceiver>();
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
			}
		}

		internal static void Release()
		{
			if (!(sInstance == null))
			{
				UnityEngine.Object.Destroy(sInstance.gameObject);
				sInstance = null;
			}
		}

		private void OnDestroy()
		{
			if (sInstance == this)
			{
				sInstance = null;
			}
		}

		public void OnFoldStatusChanged(string payload)
		{
			if (!int.TryParse(payload, out var result))
			{
				result = -1;
			}
			TGPAFoldScreenHelper.HandleFoldStatus(result);
		}

		public void OnScreenMetricsChanged(string payload)
		{
			if (!FoldScreenMetrics.TryParse(payload, out var metrics))
			{
				UnityEngine.Debug.LogWarning("[TGPAFold] malformed metrics payload: " + payload);
			}
			else
			{
				TGPAFoldScreenHelper.HandleMetrics(metrics, "android-config");
			}
		}

		internal static FoldScreenMetrics CaptureFromUnity()
		{
			int width = Screen.width;
			int height = Screen.height;
			float num = ((Screen.dpi > 0f) ? Screen.dpi : 160f);
			float num2 = num / 160f;
			return new FoldScreenMetrics
			{
				Width = width,
				Height = height,
				DpWidth = Mathf.RoundToInt((float)width / num2),
				DpHeight = Mathf.RoundToInt((float)height / num2),
				Orientation = ((width < height) ? 1 : 2),
				Dpi = Mathf.RoundToInt(num)
			};
		}
	}
}
