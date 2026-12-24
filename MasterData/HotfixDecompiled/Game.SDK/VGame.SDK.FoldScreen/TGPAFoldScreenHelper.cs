namespace VGame.SDK.FoldScreen
{
	public static class TGPAFoldScreenHelper
	{
		public const string ReceiverObjectName = "TGPAFoldScreenObject";

		private const string BridgeClassName = "com.tencent.VGame.TGPAFoldScreenBridge";

		private const string LogTag = "[TGPAFold]";

		public static bool IsInitialized { get; private set; }

		public static bool IsFoldDevice { get; private set; }

		public static FoldScreenStatus FoldStatus { get; private set; } = FoldScreenStatus.Unknown;

		public static FoldScreenMetrics Metrics { get; private set; }

		public static event Action<FoldScreenStatus> OnFoldStatusChanged;

		public static event Action<FoldScreenMetrics, FoldScreenMetrics> OnScreenMetricsChanged;

		public static FoldScreenStatus GetFoldStatus()
		{
			try
			{
				using AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.tencent.VGame.TGPAFoldScreenBridge");
				return NormalizeFoldStatus(androidJavaClass.CallStatic<int>("getFoldStatus", Array.Empty<object>()));
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogWarning("[TGPAFold] getFoldStatus failed, fallback to cached value: " + ex.Message);
			}
			return FoldStatus;
		}

		public static void Init()
		{
			if (IsInitialized)
			{
				return;
			}
			IsInitialized = true;
			TGPAFoldScreenReceiver.Ensure();
			try
			{
				using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.tencent.VGame.TGPAFoldScreenBridge"))
				{
					IsFoldDevice = androidJavaClass.CallStatic<bool>("isFoldDevice", Array.Empty<object>());
					androidJavaClass.CallStatic("setUnityCallbackObject", "TGPAFoldScreenObject");
				}
				UnityEngine.Debug.Log("[TGPAFold] initialized, isFoldDevice=" + IsFoldDevice);
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogWarning("[TGPAFold] bridge unavailable, fold screen events disabled: " + ex.Message);
			}
		}

		public static void Shutdown()
		{
			if (!IsInitialized)
			{
				return;
			}
			IsInitialized = false;
			try
			{
				using AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.tencent.VGame.TGPAFoldScreenBridge");
				androidJavaClass.CallStatic("setUnityCallbackObject", string.Empty);
			}
			catch (Exception)
			{
			}
			TGPAFoldScreenReceiver.Release();
			OnFoldStatusChanged = null;
			OnScreenMetricsChanged = null;
		}

		internal static void HandleFoldStatus(int rawStatus)
		{
			FoldScreenStatus foldScreenStatus = NormalizeFoldStatus(rawStatus);
			if (foldScreenStatus == FoldStatus)
			{
				return;
			}
			FoldScreenStatus foldStatus = FoldStatus;
			FoldStatus = foldScreenStatus;
			UnityEngine.Debug.Log("[TGPAFold] fold status changed: " + foldStatus.ToString() + " -> " + foldScreenStatus);
			try
			{
				OnFoldStatusChanged?.Invoke(foldScreenStatus);
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogError("[TGPAFold] OnFoldStatusChanged handler threw: " + ex);
			}
		}

		internal static void HandleMetrics(FoldScreenMetrics metrics, string source)
		{
			if (AndroidAppWindow.TryGet(out var width, out var height))
			{
				metrics.Width = width;
				metrics.Height = height;
			}
			if (!metrics.IsValid || metrics.Equals(Metrics))
			{
				return;
			}
			FoldScreenMetrics metrics2 = Metrics;
			Metrics = metrics;
			if (!metrics2.IsValid || (metrics2.Width == metrics.Height && metrics2.Height == metrics.Width))
			{
				return;
			}
			UnityEngine.Debug.Log(string.Format("{0} screen metrics changed ({1}): {2} -> {3}, aspect {4:F3} -> {5:F3}", "[TGPAFold]", source, metrics2, metrics, metrics2.Aspect, metrics.Aspect));
			try
			{
				OnScreenMetricsChanged?.Invoke(metrics2, metrics);
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogError("[TGPAFold] OnScreenMetricsChanged handler threw: " + ex);
			}
		}

		private static FoldScreenStatus NormalizeFoldStatus(int rawStatus)
		{
			if (!Enum.IsDefined(typeof(FoldScreenStatus), rawStatus))
			{
				return FoldScreenStatus.Unknown;
			}
			return (FoldScreenStatus)rawStatus;
		}
	}
}
