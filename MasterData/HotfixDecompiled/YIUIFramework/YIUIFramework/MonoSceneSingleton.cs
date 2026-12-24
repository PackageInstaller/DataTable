namespace YIUIFramework
{
	public abstract class MonoSceneSingleton<T> : DisposerMonoSingleton where T : MonoSceneSingleton<T>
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
					UnityEngine.Debug.LogError(" " + typeof(T).Name + " g_inst == null 这个是MonoSceneSingleton 需要自己创建对象的单例 不会自动创建");
					return null;
				}
				g_Inst.OnUseSingleton();
				return g_Inst;
			}
		}

		protected virtual void Awake()
		{
			if (SingletonMgr.Disposing)
			{
				UnityEngine.Debug.LogError(" " + typeof(T).Name + " 单例管理器已释放或未初始化 禁止使用");
				return;
			}
			if (g_Inst != null)
			{
				UnityEngine.Debug.LogError(typeof(T).Name + "是单例组件，不能在场景中存在多个");
				gameObject.SafeDestroySelf();
				return;
			}
			g_Inst = (T)this;
			gameObject.name = g_Inst.GetCreateName();
			if (g_Inst.GetDontDestroyOnLoad())
			{
				UnityEngine.Object.DontDestroyOnLoad(g_Inst);
			}
			if (g_Inst.GetHideAndDontSave())
			{
				gameObject.hideFlags = HideFlags.HideAndDontSave;
			}
			SingletonMgr.Add(g_Inst);
			g_Inst.OnInitSingleton();
		}

		private string GetCreateName()
		{
			return "[Singleton]" + typeof(T).Name;
		}

		protected new virtual void OnDestroy()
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
