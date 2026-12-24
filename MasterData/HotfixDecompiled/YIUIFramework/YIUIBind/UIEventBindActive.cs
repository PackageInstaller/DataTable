namespace YIUIBind
{
	[AddComponentMenu("YIUIBind/Event/显隐 【Active】 UIEventBindActive")]
	public class UIEventBindActive : UIEventBind
	{
		internal List<EUIEventParamType> m_FilterParamType = new List<EUIEventParamType>
		{
			EUIEventParamType.UnityGameObject,
			EUIEventParamType.Bool
		};

		protected override bool IsTaskEvent
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1293))
				{
					return WrappersManagerImpl.GetPatch(1293).__Gen_Wrap_21(this);
				}
				return false;
			}
		}

		protected override List<EUIEventParamType> GetFilterParamType()
		{
			if (WrappersManagerImpl.IsPatched(1294))
			{
				return WrappersManagerImpl.GetPatch(1294).__Gen_Wrap_274(this);
			}
			return m_FilterParamType;
		}

		private void OnEnable()
		{
			if (WrappersManagerImpl.IsPatched(1295))
			{
				WrappersManagerImpl.GetPatch(1295).__Gen_Wrap_11(this);
				return;
			}
			try
			{
				UIEventBase uIEvent = m_UIEvent;
				if (uIEvent != null)
				{
					uIEvent.Invoke(gameObject, p2: true);
				}
			}
			catch (Exception)
			{
				throw;
			}
		}

		private void OnDisable()
		{
			if (WrappersManagerImpl.IsPatched(1296))
			{
				WrappersManagerImpl.GetPatch(1296).__Gen_Wrap_11(this);
				return;
			}
			try
			{
				UIEventBase uIEvent = m_UIEvent;
				if (uIEvent != null)
				{
					uIEvent.Invoke(gameObject, p2: false);
				}
			}
			catch (Exception)
			{
				throw;
			}
		}
	}
}
