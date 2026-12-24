namespace YIUIFramework
{
	public abstract class MonoSingleton<T> : DisposerMonoSingleton where T : MonoSingleton<T>
	{
		private static T g_Inst;

		public static bool Exist => g_Inst != null;

		public static T Inst
		{
			get
			{
				if (g_Inst == null)
				{
					if (!UIOperationHelper.IsPlaying())
					{
						UnityEngine.Debug.LogError("非运行时 禁止调用");
						return null;
					}
					if (SingletonMgr.Disposing)
					{
						UnityEngine.Debug.LogError(" " + typeof(T).Name + " 单例管理器已释放或未初始化 禁止使用");
						return null;
					}
					GameObject gameObject = new GameObject();
					g_Inst = gameObject.AddComponent<T>();
					gameObject.name = g_Inst.GetCreateName();
					if (g_Inst.GetDontDestroyOnLoad())
					{
						UnityEngine.Object.DontDestroyOnLoad(gameObject);
					}
					if (g_Inst.GetHideAndDontSave())
					{
						gameObject.hideFlags = HideFlags.HideAndDontSave;
					}
					SingletonMgr.Add(g_Inst);
					g_Inst.OnInitSingleton();
				}
				g_Inst.OnUseSingleton();
				return g_Inst;
			}
		}

		private string GetCreateName()
		{
			return "[Singleton]" + typeof(T).Name;
		}

		protected override bool GetHideAndDontSave()
		{
			return true;
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			SingletonMgr.Remove(g_Inst);
			g_Inst = null;
		}

		public static bool DisposeInst()
		{
			if (g_Inst == null)
			{
				return true;
			}
			return g_Inst.Dispose();
		}
	}
}
