namespace GCloud.UQM
{
	public class UQMMessageCenter : MonoBehaviour
	{
		private delegate string UQMRetJsonEventHandler(int methodId, int callType, int logUploadResult);

		private static bool initialzed;

		private static UQMMessageCenter instance;

		public static UQMMessageCenter Instance
		{
			get
			{
				if (instance != null)
				{
					return instance;
				}
				GameObject gameObject = new GameObject
				{
					name = "UQMMessageCenter"
				};
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
				instance = gameObject.AddComponent(typeof(UQMMessageCenter)) as UQMMessageCenter;
				UQMLog.Log("UQMMessageCenter  instance=" + instance);
				return instance;
			}
		}

		[MonoPInvokeCallback(typeof(UQMRetJsonEventHandler))]
		public static string OnUQMRet(int methodId, int crashType, int logUploadResult)
		{
			RetArgsWrapper arg = new RetArgsWrapper(methodId, crashType, logUploadResult);
			UQMLog.Log("OnUQMRet, the methodId is ( " + methodId + " )  crashType=" + crashType);
			if (methodId == 1012 || methodId == 1011 || methodId == 1013 || methodId == 1014)
			{
				lock (CrashSightAgent.callbackThreadsLock)
				{
					CrashSightAgent.callbackThreads.Add(Thread.CurrentThread.ManagedThreadId);
				}
				string result = SynchronousDelegate(arg);
				lock (CrashSightAgent.callbackThreadsLock)
				{
					CrashSightAgent.callbackThreads.Remove(Thread.CurrentThread.ManagedThreadId);
					return result;
				}
			}
			return "";
		}

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern void cs_setUnityCallback(UQMRetJsonEventHandler eventHandler);

		public void Init()
		{
			if (!initialzed)
			{
				cs_setUnityCallback(OnUQMRet);
				initialzed = true;
				UQMLog.Log("UQM Init, set unity callback");
			}
		}

		public void Uninit()
		{
			cs_setUnityCallback(null);
			UQMLog.Log("UQM Uninit, set unity callback to null");
		}

		private static string SynchronousDelegate(object arg)
		{
			RetArgsWrapper retArgsWrapper = (RetArgsWrapper)arg;
			int methodId = retArgsWrapper.MethodId;
			int crashType = retArgsWrapper.CrashType;
			UQMLog.Log("the methodId is ( " + methodId + " ) and crashType=" + crashType);
			return methodId switch
			{
				1012 => UQMCrash.OnCrashCallbackMessage(methodId, crashType), 
				1011 => UQMCrash.OnCrashCallbackData(methodId, crashType), 
				1013 => UQMCrash.OnCrashSetLogPathMessage(methodId, crashType), 
				1014 => UQMCrash.OnCrashLogUploadMessage(methodId, crashType, retArgsWrapper.LogUploadResult), 
				_ => "", 
			};
		}
	}
}
