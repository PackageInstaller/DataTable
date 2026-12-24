namespace YIUIFramework
{
	[DefaultExecutionOrder(int.MaxValue)]
	internal class AutoListPool : MonoBehaviour
	{
		internal static readonly List<Recycler> g_recyclers = new List<Recycler>();

		internal static bool g_dirty;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		public static void OnLoad()
		{
			if (WrappersManagerImpl.IsPatched(2340))
			{
				WrappersManagerImpl.GetPatch(2340).__Gen_Wrap_221();
				return;
			}
			SceneManager.sceneLoaded -= OnSceneLoadedHandler;
			SceneManager.sceneLoaded += OnSceneLoadedHandler;
		}

		private static void OnSceneLoadedHandler(UnityEngine.SceneManagement.Scene arg0, LoadSceneMode arg1)
		{
			if (WrappersManagerImpl.IsPatched(2341))
			{
				WrappersManagerImpl.GetPatch(2341).__Gen_Wrap_416(arg0, arg1);
				return;
			}
			GameObject gameObject = new GameObject("AutoListPool");
			gameObject.hideFlags = HideFlags.HideInHierarchy;
			gameObject.AddComponent<AutoListPool>();
		}

		private void LateUpdate()
		{
			if (WrappersManagerImpl.IsPatched(2342))
			{
				WrappersManagerImpl.GetPatch(2342).__Gen_Wrap_11(this);
			}
			else
			{
				if (!g_dirty)
				{
					return;
				}
				g_dirty = false;
				for (int i = 0; i < g_recyclers.Count; i++)
				{
					Recycler recycler = g_recyclers[i];
					if (recycler.Dirty)
					{
						recycler.Recycle();
					}
				}
			}
		}
	}
}
