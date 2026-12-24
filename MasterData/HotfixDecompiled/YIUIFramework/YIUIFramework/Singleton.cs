namespace YIUIFramework
{
	public abstract class Singleton<T> : ISingleton, IDisposer where T : Singleton<T>, new()
	{
		private static T g_Inst;

		private bool m_Disposed;

		public static bool Exist => g_Inst != null;

		public bool Disposed => m_Disposed;

		public static T Inst
		{
			get
			{
				if (g_Inst == null)
				{
					if (SingletonMgr.IsQuitting)
					{
						return null;
					}
					if (SingletonMgr.Disposing)
					{
						UnityEngine.Debug.LogError(" " + typeof(T).Name + " 单例管理器已释放或未初始化 禁止使用");
						return null;
					}
					g_Inst = new T();
					g_Inst.OnInitSingleton();
					SingletonMgr.Add(g_Inst);
				}
				g_Inst.OnUseSingleton();
				return g_Inst;
			}
		}

		protected Singleton()
		{
			_ = g_Inst;
		}

		public static bool DisposeInst()
		{
			if (g_Inst == null)
			{
				return true;
			}
			return g_Inst.Dispose();
		}

		public bool Dispose()
		{
			if (m_Disposed)
			{
				return false;
			}
			SingletonMgr.Remove(g_Inst);
			g_Inst = null;
			m_Disposed = true;
			OnDispose();
			return true;
		}

		protected virtual void OnDispose()
		{
		}

		protected virtual void OnInitSingleton()
		{
		}

		protected virtual void OnUseSingleton()
		{
		}
	}
}
