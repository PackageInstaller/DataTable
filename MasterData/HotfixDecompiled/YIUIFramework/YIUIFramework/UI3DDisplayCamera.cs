namespace YIUIFramework
{
	public sealed class UI3DDisplayCamera : MonoBehaviour
	{
		private GameObject m_ShowObject;

		private int m_ShowLayer;

		internal GameObject ShowObject
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2273))
				{
					return WrappersManagerImpl.GetPatch(2273).__Gen_Wrap_410(this);
				}
				return m_ShowObject;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2276))
				{
					WrappersManagerImpl.GetPatch(2276).__Gen_Wrap_12(this, value);
					return;
				}
				if (m_ShowObject != null && m_ShowObject != value)
				{
					ResetRenderer(m_ShowObject.transform);
				}
				m_ShowObject = value;
				if (value != null)
				{
					SetupRenderer(value.transform);
				}
			}
		}

		internal int ShowLayer
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2275))
				{
					return WrappersManagerImpl.GetPatch(2275).__Gen_Wrap_88(this);
				}
				return m_ShowLayer;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2272))
				{
					WrappersManagerImpl.GetPatch(2272).__Gen_Wrap_18(this, value);
				}
				else if (m_ShowLayer != value)
				{
					m_ShowLayer = value;
					if (ShowObject != null)
					{
						SetupRenderer(ShowObject.transform);
					}
				}
			}
		}

		private static void ResetRenderer(Transform transform)
		{
			if (WrappersManagerImpl.IsPatched(2277))
			{
				WrappersManagerImpl.GetPatch(2277).__Gen_Wrap_11(transform);
				return;
			}
			List<Renderer> list = ListPool<Renderer>.Get();
			transform.GetComponentsInChildren(includeInactive: true, list);
			foreach (Renderer item in list)
			{
				item.gameObject.layer = 0;
			}
			ListPool<Renderer>.Put(list);
		}

		public void SetupRenderer(Transform transform)
		{
			if (WrappersManagerImpl.IsPatched(2274))
			{
				WrappersManagerImpl.GetPatch(2274).__Gen_Wrap_12(this, transform);
			}
			else
			{
				if (ShowObject == null)
				{
					return;
				}
				List<Renderer> list = ListPool<Renderer>.Get();
				transform.GetComponentsInChildren(includeInactive: true, list);
				foreach (Renderer item in list)
				{
					item.gameObject.layer = ShowLayer;
				}
				ListPool<Renderer>.Put(list);
			}
		}

		private void OnEnable()
		{
			if (WrappersManagerImpl.IsPatched(2334))
			{
				WrappersManagerImpl.GetPatch(2334).__Gen_Wrap_11(this);
			}
			else if (ShowObject != null)
			{
				SetupRenderer(ShowObject.transform);
			}
		}

		private void OnDisable()
		{
			if (WrappersManagerImpl.IsPatched(2335))
			{
				WrappersManagerImpl.GetPatch(2335).__Gen_Wrap_11(this);
			}
			else if (ShowObject != null)
			{
				ResetRenderer(ShowObject.transform);
			}
		}
	}
}
