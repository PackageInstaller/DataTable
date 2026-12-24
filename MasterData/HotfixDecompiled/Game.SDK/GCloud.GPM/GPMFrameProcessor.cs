namespace GCloud.GPM
{
	[DefaultExecutionOrder(32000)]
	public class GPMFrameProcessor : MonoBehaviour
	{
		private float cpuTime;

		private float cpuTimestamp;

		private bool isInitialized;

		private CommandBuffer commandBufferStart;

		private CommandBuffer commandBufferEnd;

		private Coroutine glCoroutine;

		private bool isOpenglES3;

		private bool isGpuTimeEnabled;

		private bool isCpuTimeEnabled;

		private static readonly WaitForEndOfFrame EndOfFrame = new WaitForEndOfFrame();

		[DllImport("GPM")]
		private static extern IntPtr GetStartTimingFunc();

		[DllImport("GPM")]
		private static extern IntPtr GetEndTimingFunc();

		private void Init()
		{
			isOpenglES3 = SystemInfo.graphicsDeviceType == GraphicsDeviceType.OpenGLES3;
			if (!isOpenglES3)
			{
				isInitialized = true;
				return;
			}
			isGpuTimeEnabled = GPMAgent.GetPostGpuFlag() > 0 && isOpenglES3;
			isCpuTimeEnabled = GPMAgent.GetPostCpuFlag() > 0;
			if (isGpuTimeEnabled)
			{
				commandBufferStart = new CommandBuffer();
				commandBufferStart.name = "StartGpuTime";
				commandBufferStart.IssuePluginEvent(GetStartTimingFunc(), 0);
				commandBufferEnd = new CommandBuffer();
				commandBufferEnd.name = "EndGpuTime";
				commandBufferEnd.IssuePluginEvent(GetEndTimingFunc(), 0);
			}
			isInitialized = true;
		}

		private void LateUpdate()
		{
			if (isGpuTimeEnabled && GPMAgent.IsInLevelState())
			{
				GL.IssuePluginEvent(GetStartTimingFunc(), 0);
			}
		}

		private IEnumerator FrameEnd()
		{
			while (true)
			{
				yield return EndOfFrame;
				if (isCpuTimeEnabled && GPMAgent.IsInLevelState())
				{
					cpuTimestamp = Time.realtimeSinceStartup;
				}
				if (isGpuTimeEnabled && GPMAgent.IsInLevelState())
				{
					GL.IssuePluginEvent(GetEndTimingFunc(), 0);
				}
			}
		}

		private void OnEnable()
		{
			if (!isInitialized)
			{
				Init();
			}
			if (glCoroutine == null && (isGpuTimeEnabled || isCpuTimeEnabled))
			{
				glCoroutine = StartCoroutine(FrameEnd());
			}
		}

		private void OnDisable()
		{
			if (glCoroutine != null)
			{
				StopCoroutine(glCoroutine);
				glCoroutine = null;
			}
		}

		private void Update()
		{
			GPMAgent.PostFrame();
			if (isCpuTimeEnabled && GPMAgent.IsInLevelState())
			{
				cpuTime = Time.realtimeSinceStartup - cpuTimestamp;
				GPMAgent.PostCpuTime((int)(cpuTime * 10000f), Time.frameCount);
			}
			GPMAgent.InvokeCpuAffinity();
		}

		private void OnApplicationPause(bool flag)
		{
			if (flag)
			{
				GPMAgent.SetAppPauseState(1);
			}
			else
			{
				GPMAgent.SetAppPauseState(0);
			}
		}
	}
}
