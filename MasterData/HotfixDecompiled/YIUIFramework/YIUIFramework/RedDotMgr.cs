namespace YIUIFramework
{
	public class RedDotMgr : MgrSingleton<RedDotMgr>, IManagerAsyncInit, IManager, ISingleton, IDisposer
	{
		public Func<int, Action<int, int>, bool> AddChanged;

		public Func<int, Action<int, int>, bool> RemoveChanged;
	}
}
