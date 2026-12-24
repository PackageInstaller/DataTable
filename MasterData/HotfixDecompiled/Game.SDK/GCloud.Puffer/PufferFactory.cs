namespace GCloud.Puffer
{
	public class PufferFactory
	{
		public const ulong InvalidFileId = ulong.MaxValue;

		public const ulong InvalidTaskId = ulong.MaxValue;

		private static volatile PufferFactory _instance = null;

		private static readonly object lockHelper = new object();

		private IPufferMgrInterface resManager;

		private PufferFactory()
		{
		}

		public static PufferFactory GetInstance()
		{
			if (_instance == null)
			{
				lock (lockHelper)
				{
					if (_instance == null)
					{
						_instance = new PufferFactory();
					}
				}
			}
			return _instance;
		}

		public void CreatePufferMgr()
		{
			if (resManager == null)
			{
				resManager = new PufferResMgrCore();
			}
		}

		public IPufferMgrInterface GetPufferMgr()
		{
			return resManager;
		}

		public void ReleasePufferMgr()
		{
			resManager = null;
		}
	}
}
