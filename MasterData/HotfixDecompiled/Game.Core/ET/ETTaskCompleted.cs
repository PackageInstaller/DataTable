namespace ET
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	[AsyncMethodBuilder(typeof(AsyncETTaskCompletedMethodBuilder))]
	public struct ETTaskCompleted : ICriticalNotifyCompletion, INotifyCompletion
	{
		[DebuggerHidden]
		public bool IsCompleted
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(337))
				{
					return WrappersManagerImpl.GetPatch(337).__Gen_Wrap_138(ref this);
				}
				return true;
			}
		}

		[DebuggerHidden]
		public ETTaskCompleted GetAwaiter()
		{
			if (WrappersManagerImpl.IsPatched(336))
			{
				return WrappersManagerImpl.GetPatch(336).__Gen_Wrap_137(ref this);
			}
			return this;
		}

		[DebuggerHidden]
		public void GetResult()
		{
			if (WrappersManagerImpl.IsPatched(338))
			{
				WrappersManagerImpl.GetPatch(338).__Gen_Wrap_139(ref this);
			}
		}

		[DebuggerHidden]
		public void OnCompleted(Action continuation)
		{
			if (WrappersManagerImpl.IsPatched(339))
			{
				WrappersManagerImpl.GetPatch(339).__Gen_Wrap_140(ref this, continuation);
			}
		}

		[DebuggerHidden]
		public void UnsafeOnCompleted(Action continuation)
		{
			if (WrappersManagerImpl.IsPatched(340))
			{
				WrappersManagerImpl.GetPatch(340).__Gen_Wrap_140(ref this, continuation);
			}
		}
	}
}
