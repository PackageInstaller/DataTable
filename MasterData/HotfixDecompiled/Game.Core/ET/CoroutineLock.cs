namespace ET
{
	public class CoroutineLock : IDisposable
	{
		private int type;

		private long key;

		private int level;

		public static CoroutineLock Create(int type, long k, int count)
		{
			if (WrappersManagerImpl.IsPatched(129))
			{
				return WrappersManagerImpl.GetPatch(129).__Gen_Wrap_68(type, k, count);
			}
			CoroutineLock coroutineLock = Singleton<Pools>.Instance.Fetch<CoroutineLock>();
			coroutineLock.type = type;
			coroutineLock.key = k;
			coroutineLock.level = count;
			return coroutineLock;
		}

		public void Dispose()
		{
			if (WrappersManagerImpl.IsPatched(130))
			{
				WrappersManagerImpl.GetPatch(130).__Gen_Wrap_4(this);
				return;
			}
			Singleton<CoroutineLockComponent>.Instance.RunNextCoroutine(type, key, level + 1);
			type = 0;
			key = 0L;
			level = 0;
			Singleton<Pools>.Instance.Recycle(this);
		}
	}
}
