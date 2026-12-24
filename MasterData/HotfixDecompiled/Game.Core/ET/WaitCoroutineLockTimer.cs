namespace ET
{
	[Invoke(1)]
	public class WaitCoroutineLockTimer : ATimer<WaitCoroutineLock>
	{
		protected override void Run(WaitCoroutineLock waitCoroutineLock)
		{
			if (WrappersManagerImpl.IsPatched(174))
			{
				WrappersManagerImpl.GetPatch(174).__Gen_Wrap_23(this, waitCoroutineLock);
			}
			else if (!waitCoroutineLock.IsDisposed())
			{
				waitCoroutineLock.OnWaitTimer();
			}
		}
	}
}
