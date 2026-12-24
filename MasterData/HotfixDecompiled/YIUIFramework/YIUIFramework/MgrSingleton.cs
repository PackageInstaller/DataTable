namespace YIUIFramework
{
	public abstract class MgrSingleton<T> : Singleton<T>, IManagerAsyncInit, IManager, ISingleton, IDisposer where T : MgrSingleton<T>, new()
	{
		private bool m_Enabled;

		private bool m_InitedSucceed;

		public bool Enabled => m_Enabled;

		public bool InitedSucceed => m_InitedSucceed;

		public async ETTask<bool> ManagerAsyncInit()
		{
			if (m_InitedSucceed)
			{
				UnityEngine.Debug.LogError(typeof(T).Name + "已成功初始化过 请勿重复初始化");
				return true;
			}
			bool flag = await MgrAsyncInit();
			if (!flag)
			{
				UnityEngine.Debug.LogError(typeof(T).Name + " 初始化失败");
			}
			else
			{
				m_InitedSucceed = true;
			}
			return flag;
		}

		public void SetEnabled(bool value)
		{
			m_Enabled = value;
		}

		protected sealed override void OnInitSingleton()
		{
		}

		protected virtual async ETTask<bool> MgrAsyncInit()
		{
			await ETTask.CompletedTask;
			return true;
		}
	}
}
