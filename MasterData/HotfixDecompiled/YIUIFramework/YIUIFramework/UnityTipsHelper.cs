namespace YIUIFramework
{
	public static class UnityTipsHelper
	{
		public static void Show(string content)
		{
			if (WrappersManagerImpl.IsPatched(2419))
			{
				WrappersManagerImpl.GetPatch(2419).__Gen_Wrap_11(content);
			}
		}

		[IDTag(0)]
		public static void ShowError(string message)
		{
			if (WrappersManagerImpl.IsPatched(2420))
			{
				WrappersManagerImpl.GetPatch(2420).__Gen_Wrap_11(message);
			}
		}

		[IDTag(1)]
		public static void ShowError(object message)
		{
			if (WrappersManagerImpl.IsPatched(2421))
			{
				WrappersManagerImpl.GetPatch(2421).__Gen_Wrap_11(message);
			}
		}

		[IDTag(0)]
		public static void ShowErrorContext(UnityEngine.Object context, string message)
		{
			if (WrappersManagerImpl.IsPatched(2422))
			{
				WrappersManagerImpl.GetPatch(2422).__Gen_Wrap_12(context, message);
			}
		}

		[IDTag(1)]
		public static void ShowErrorContext(UnityEngine.Object context, object message)
		{
			if (WrappersManagerImpl.IsPatched(2423))
			{
				WrappersManagerImpl.GetPatch(2423).__Gen_Wrap_12(context, message);
			}
		}

		public static void CallBack(string content, Action okCallBack, Action cancelCallBack = null)
		{
			if (WrappersManagerImpl.IsPatched(2424))
			{
				WrappersManagerImpl.GetPatch(2424).__Gen_Wrap_0(content, okCallBack, cancelCallBack);
			}
		}

		public static void CallBackOk(string content, Action okCallBack, Action cancelCallBack = null)
		{
			if (WrappersManagerImpl.IsPatched(2425))
			{
				WrappersManagerImpl.GetPatch(2425).__Gen_Wrap_0(content, okCallBack, cancelCallBack);
			}
		}
	}
}
