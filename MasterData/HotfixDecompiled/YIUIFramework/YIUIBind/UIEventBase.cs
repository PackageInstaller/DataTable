namespace YIUIBind
{
	[Serializable]
	public class UIEventBase
	{
		[SerializeField]
		private string m_EventName;

		[SerializeField]
		public List<EUIEventParamType> AllEventParamType = new List<EUIEventParamType>();

		public string EventName
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1075))
				{
					return WrappersManagerImpl.GetPatch(1075).__Gen_Wrap_229(this);
				}
				return m_EventName;
			}
		}

		public virtual bool IsTaskEvent { get; }

		public void RefreshAllEventParamType(List<EUIEventParamType> targetType)
		{
			if (WrappersManagerImpl.IsPatched(1101))
			{
				WrappersManagerImpl.GetPatch(1101).__Gen_Wrap_12(this, targetType);
				return;
			}
			AllEventParamType.Clear();
			AllEventParamType.AddRange(targetType);
		}

		public void SetName(string name)
		{
			if (WrappersManagerImpl.IsPatched(1100))
			{
				WrappersManagerImpl.GetPatch(1100).__Gen_Wrap_12(this, name);
			}
			else
			{
				m_EventName = name;
			}
		}

		protected UIEventBase()
		{
		}

		protected UIEventBase(string name)
		{
			m_EventName = name;
		}

		public virtual bool Clear()
		{
			if (WrappersManagerImpl.IsPatched(1110))
			{
				return WrappersManagerImpl.GetPatch(1110).__Gen_Wrap_21(this);
			}
			return false;
		}
	}
}
