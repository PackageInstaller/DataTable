namespace YIUIFramework
{
	public static class SingletonMgr
	{
		private static List<ISingleton> g_Singles;

		[CompilerGenerated]
		private static bool <Disposing>k__BackingField;

		public static bool Disposing
		{
			[CompilerGenerated]
			get
			{
				return <Disposing>k__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				<Disposing>k__BackingField = value;
			}
		}

		public static int Count
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2791))
				{
					return WrappersManagerImpl.GetPatch(2791).__Gen_Wrap_104();
				}
				return g_Singles.Count;
			}
		}

		public static bool IsQuitting { get; private set; }

		static SingletonMgr()
		{
			g_Singles = new List<ISingleton>();
			<Disposing>k__BackingField = true;
			Application.quitting -= OnQuitting;
			Application.quitting += OnQuitting;
		}

		private static void OnQuitting()
		{
			if (WrappersManagerImpl.IsPatched(2792))
			{
				WrappersManagerImpl.GetPatch(2792).__Gen_Wrap_221();
			}
			else
			{
				IsQuitting = true;
			}
		}

		public static void Dispose()
		{
			if (WrappersManagerImpl.IsPatched(2794))
			{
				WrappersManagerImpl.GetPatch(2794).__Gen_Wrap_221();
			}
			else
			{
				if (IsQuitting)
				{
					return;
				}
				Disposing = true;
				ISingleton[] array = g_Singles.ToArray();
				for (int i = 0; i < array.Length; i++)
				{
					ISingleton singleton = array[i];
					if (singleton != null && !singleton.Disposed)
					{
						singleton.Dispose();
						array[i] = null;
					}
				}
				g_Singles.Clear();
			}
		}

		public static void Initialize()
		{
			if (WrappersManagerImpl.IsPatched(2796))
			{
				WrappersManagerImpl.GetPatch(2796).__Gen_Wrap_221();
			}
			else if (IsQuitting)
			{
				UnityEngine.Debug.Log("正在退出游戏 禁止初始化");
			}
			else
			{
				Disposing = false;
			}
		}

		internal static void Add(ISingleton single)
		{
			if (WrappersManagerImpl.IsPatched(2797))
			{
				WrappersManagerImpl.GetPatch(2797).__Gen_Wrap_11(single);
			}
			else
			{
				g_Singles.Add(single);
			}
		}

		internal static void Remove(ISingleton single)
		{
			if (WrappersManagerImpl.IsPatched(2798))
			{
				WrappersManagerImpl.GetPatch(2798).__Gen_Wrap_11(single);
			}
			else
			{
				g_Singles.Remove(single);
			}
		}
	}
}
