namespace Plugins.vivoGameSDK.Runtime
{
	public abstract class VivoGameFrameProcessorBase : IVivoGameFrameProcessor
	{
		protected int LastScreenWidth;

		protected int LastScreenHeight;

		protected int LastRenderWidth;

		protected int LastRenderHeight;

		public abstract void CheckFrameProcessorResolution(int newRenderWidth, int newRenderHeight, int newScreenWidth, int newScreenHeight);

		public abstract void ProcessFrame(IFrameProcessorDataProvider dataProvider);

		protected bool UpdateResolution(int newRenderWidth, int newRenderHeight, int newScreenWidth, int newScreenHeight)
		{
			if (LastScreenWidth != newScreenWidth || LastScreenHeight != newScreenHeight || LastRenderWidth != newRenderWidth || LastRenderHeight != newRenderHeight)
			{
				LastScreenWidth = newScreenWidth;
				LastScreenHeight = newScreenHeight;
				LastRenderWidth = newRenderWidth;
				LastRenderHeight = newRenderHeight;
				UnityEngine.Debug.Log($"VivoGameDemoLog: Screen.width = {LastRenderWidth}");
				OnResolutionChanged();
				return true;
			}
			return false;
		}

		protected virtual void OnResolutionChanged()
		{
		}

		protected static bool ValidateFrameData(IFrameProcessorDataProvider dataProvider)
		{
			if (dataProvider != null && dataProvider.UITextureHandle != 0L)
			{
				return dataProvider.ColorTextureHandle != 0;
			}
			return false;
		}

		protected static ulong SafeGetNativePtr(RTHandle handle, string tag)
		{
			if (handle == null)
			{
				UnityEngine.Debug.LogWarning("VivoGameDemoLog: " + tag + " == null");
				return 0uL;
			}
			if (!handle.rt)
			{
				UnityEngine.Debug.LogWarning("VivoGameDemoLog: " + tag + " is not valid (released?)");
				return 0uL;
			}
			IntPtr nativeTexturePtr = handle.rt.GetNativeTexturePtr();
			if (nativeTexturePtr == IntPtr.Zero)
			{
				UnityEngine.Debug.LogWarning("VivoGameDemoLog: " + tag + " native ptr == 0");
				return 0uL;
			}
			return (ulong)nativeTexturePtr.ToInt64();
		}

		protected static float[] MatrixToFloatArray(Matrix4x4 matrix)
		{
			return new float[16]
			{
				matrix.m00, matrix.m01, matrix.m02, matrix.m03, matrix.m10, matrix.m11, matrix.m12, matrix.m13, matrix.m20, matrix.m21,
				matrix.m22, matrix.m23, matrix.m30, matrix.m31, matrix.m32, matrix.m33
			};
		}

		public abstract void InitializeResources();

		public abstract void ReleaseResources();

		~VivoGameFrameProcessorBase()
		{
			ReleaseResources();
		}
	}
}
