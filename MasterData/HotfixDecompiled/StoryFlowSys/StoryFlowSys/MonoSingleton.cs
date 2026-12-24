namespace StoryFlowSys
{
	[AutoSingleton(true)]
	public class MonoSingleton<T> : MonoBehaviour where T : UnityEngine.Component
	{
		private static UnityEngine.Component SInstance;

		public static T instance => GetInstance();

		public static T GetInstance()
		{
			if ((UnityEngine.Object)(SInstance) == (UnityEngine.Object)(null))
			{
				SInstance = (T)UnityEngine.Object.FindObjectOfType((Type)(typeof(T)));
				if ((UnityEngine.Object)(SInstance) == (UnityEngine.Object)(null))
				{
					GameObject gameObject = new GameObject(typeof(T).Name);
					SInstance = gameObject.AddComponent<T>();
					ApplyOverwriteParent(gameObject);
					SubscribeParentOverwriteChanged();
				}
			}
			return SInstance as T;
		}

		public static T CreateInstance()
		{
			if (HasInstance())
			{
				return GetInstance();
			}
			GameObject gameObject = new GameObject(typeof(T).Name);
			SInstance = gameObject.AddComponent<T>();
			ApplyOverwriteParent(gameObject);
			SubscribeParentOverwriteChanged();
			return SInstance as T;
		}

		private static void ApplyOverwriteParent(GameObject go)
		{
			Func<Transform> func = StoryFlowParentManager.GetParentOverwrite;
			if (func != null)
			{
				Transform transform = func();
				if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
				{
					((Transform)(((GameObject)(go)).transform)).SetParent((Transform)(transform), (((byte)(0))) != 0);
				}
			}
		}

		private static void SubscribeParentOverwriteChanged()
		{
			StoryFlowParentManager.OnParentOverwriteChanged -= (Action)(new Action(OnParentOverwriteChangedHandler));
			StoryFlowParentManager.OnParentOverwriteChanged += (Action)(new Action(OnParentOverwriteChangedHandler));
		}

		private static void UnsubscribeParentOverwriteChanged()
		{
			StoryFlowParentManager.OnParentOverwriteChanged -= (Action)(new Action(OnParentOverwriteChangedHandler));
		}

		private static void OnParentOverwriteChangedHandler()
		{
			if ((UnityEngine.Object)(SInstance) != (UnityEngine.Object)(null))
			{
				ApplyOverwriteParent(((UnityEngine.Component)(SInstance)).gameObject);
			}
		}

		public static void DestroyInstance()
		{
			UnsubscribeParentOverwriteChanged();
			if ((UnityEngine.Object)(SInstance) != (UnityEngine.Object)(null))
			{
				AutoDestroy(((UnityEngine.Component)(SInstance)).gameObject);
			}
			SInstance = null;
		}

		protected void Awake()
		{
			if ((UnityEngine.Object)(SInstance) != (UnityEngine.Object)(null) && (UnityEngine.Object)(((UnityEngine.Component)(SInstance)).gameObject) != (UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject))
			{
				AutoDestroy(((UnityEngine.Component)(this)).gameObject);
			}
			else if ((UnityEngine.Object)(SInstance) == (UnityEngine.Object)(null))
			{
				SInstance = this;
				Init();
			}
		}

		protected void OnDestroy()
		{
			Uninit();
			if ((UnityEngine.Object)(SInstance) != (UnityEngine.Object)(null) && (UnityEngine.Object)(((UnityEngine.Component)(SInstance)).gameObject) == (UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject))
			{
				UnsubscribeParentOverwriteChanged();
				SInstance = null;
			}
		}

		protected virtual void DestroySelf()
		{
			SInstance = null;
			AutoDestroy(((UnityEngine.Component)(this)).gameObject);
		}

		protected static void AutoDestroy(GameObject gameObject)
		{
			StoryFlowUtilities.CommonDestroy((UnityEngine.Object)(gameObject), (((byte)(0))) != 0);
		}

		public static bool HasInstance()
		{
			return (UnityEngine.Object)(SInstance) != (UnityEngine.Object)(null);
		}

		protected virtual void Init()
		{
		}

		protected virtual void Uninit()
		{
		}
	}
}
