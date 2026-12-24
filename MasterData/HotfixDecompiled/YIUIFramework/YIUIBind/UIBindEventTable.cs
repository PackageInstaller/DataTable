namespace YIUIBind
{
	[AddComponentMenu("YIUIBind/★★★UI Event Table 事件表★★★")]
	[DisallowMultipleComponent]
	public sealed class UIBindEventTable : MonoBehaviour
	{
		[SerializeField]
		[Delayed]
		internal RefDict_String_UIEventBase m_EventDic = new RefDict_String_UIEventBase();

		public RefDict_String_UIEventBase EventDic
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1111))
				{
					return WrappersManagerImpl.GetPatch(1111).__Gen_Wrap_262(this);
				}
				return m_EventDic;
			}
		}

		public UIEventBase FindEvent(string eventName)
		{
			if (WrappersManagerImpl.IsPatched(1070))
			{
				return WrappersManagerImpl.GetPatch(1070).__Gen_Wrap_251(this, eventName);
			}
			if (string.IsNullOrEmpty(eventName))
			{
				YIUIFramework.Logger.LogError("空的事件名称  请检查");
				return null;
			}
			if (!m_EventDic.TryGetValue(eventName, out var value))
			{
				return null;
			}
			return value;
		}

		public T FindEvent<T>(string eventName) where T : UIEventBase
		{
			return (T)FindEvent(eventName);
		}

		public bool ClearEvent(string eventName)
		{
			if (WrappersManagerImpl.IsPatched(1112))
			{
				return WrappersManagerImpl.GetPatch(1112).__Gen_Wrap_226(this, eventName);
			}
			if (!m_EventDic.TryGetValue(eventName, out var value))
			{
				YIUIFramework.Logger.LogError("没有这个事件定义" + eventName);
				return false;
			}
			return value.Clear();
		}

		public void ClearAllEvents()
		{
			if (WrappersManagerImpl.IsPatched(1113))
			{
				WrappersManagerImpl.GetPatch(1113).__Gen_Wrap_11(this);
				return;
			}
			foreach (UIEventBase value in m_EventDic.Values)
			{
				value.Clear();
			}
			m_EventDic.Clear();
		}

		private void OnDestroy()
		{
			if (WrappersManagerImpl.IsPatched(1114))
			{
				WrappersManagerImpl.GetPatch(1114).__Gen_Wrap_11(this);
				return;
			}
			foreach (UIEventBase value in m_EventDic.Values)
			{
				value.Clear();
			}
			m_EventDic = null;
		}

		private void Awake()
		{
			if (WrappersManagerImpl.IsPatched(1115))
			{
				WrappersManagerImpl.GetPatch(1115).__Gen_Wrap_11(this);
			}
			else
			{
				InitEventTable();
			}
		}

		private void InitEventTable()
		{
			if (WrappersManagerImpl.IsPatched(1116))
			{
				WrappersManagerImpl.GetPatch(1116).__Gen_Wrap_11(this);
			}
			else
			{
				InitializeBinds(transform);
			}
		}

		private static void InitializeBinds(Transform transform)
		{
			if (WrappersManagerImpl.IsPatched(1117))
			{
				WrappersManagerImpl.GetPatch(1117).__Gen_Wrap_11(transform);
				return;
			}
			List<UIEventBind> list = YIUIFramework.ListPool<UIEventBind>.Get();
			transform.GetComponents(list);
			foreach (UIEventBind item in list)
			{
				item.Initialize(refresh: true);
			}
			YIUIFramework.ListPool<UIEventBind>.Put(list);
			foreach (Transform item2 in transform)
			{
				InitializeBindsDeep(item2);
			}
		}

		private static void InitializeBindsDeep(Transform transform)
		{
			if (WrappersManagerImpl.IsPatched(1118))
			{
				WrappersManagerImpl.GetPatch(1118).__Gen_Wrap_11(transform);
			}
			else
			{
				if (transform.HasComponent<UIBindEventTable>())
				{
					return;
				}
				List<UIEventBind> list = YIUIFramework.ListPool<UIEventBind>.Get();
				transform.GetComponents(list);
				foreach (UIEventBind item in list)
				{
					item.Initialize(refresh: true);
				}
				YIUIFramework.ListPool<UIEventBind>.Put(list);
				foreach (Transform item2 in transform)
				{
					InitializeBindsDeep(item2);
				}
			}
		}
	}
}
