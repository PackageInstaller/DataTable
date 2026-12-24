namespace ET
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	[AsyncMethodBuilder(typeof(AsyncETVoidMethodBuilder))]
	internal struct ETVoid : ICriticalNotifyCompletion, INotifyCompletion
	{
		[DebuggerHidden]
		public bool IsCompleted
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(359))
				{
					return WrappersManagerImpl.GetPatch(359).__Gen_Wrap_141(ref this);
				}
				return true;
			}
		}

		[DebuggerHidden]
		public void Coroutine()
		{
			if (WrappersManagerImpl.IsPatched(329))
			{
				WrappersManagerImpl.GetPatch(329).__Gen_Wrap_136(ref this);
			}
		}

		[DebuggerHidden]
		public void OnCompleted(Action continuation)
		{
			if (WrappersManagerImpl.IsPatched(360))
			{
				WrappersManagerImpl.GetPatch(360).__Gen_Wrap_142(ref this, continuation);
			}
		}

		[DebuggerHidden]
		public void UnsafeOnCompleted(Action continuation)
		{
			if (WrappersManagerImpl.IsPatched(361))
			{
				WrappersManagerImpl.GetPatch(361).__Gen_Wrap_142(ref this, continuation);
			}
		}
	}
}
