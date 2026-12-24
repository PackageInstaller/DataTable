namespace YIUIBind
{
	[Serializable]
	public class UIDataSelect
	{
		private string m_DataName;

		private EUIBindDataType m_DataType;

		[NonSerialized]
		private UIData m_Data;

		public UIData Data
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(872))
				{
					return WrappersManagerImpl.GetPatch(872).__Gen_Wrap_232(this);
				}
				return m_Data;
			}
		}

		private UIDataSelect()
		{
		}

		public UIDataSelect(UIData uiData)
		{
			RefreshData(uiData);
		}

		public void RefreshData(UIData uiData)
		{
			if (WrappersManagerImpl.IsPatched(873))
			{
				WrappersManagerImpl.GetPatch(873).__Gen_Wrap_12(this, uiData);
				return;
			}
			m_Data = uiData;
			m_DataName = m_Data.Name;
			m_DataType = m_Data.DataValue.UIBindDataType;
		}

		public void Unbind()
		{
			if (WrappersManagerImpl.IsPatched(874))
			{
				WrappersManagerImpl.GetPatch(874).__Gen_Wrap_11(this);
			}
			else
			{
				m_Data = null;
			}
		}

		public void ChangeName(string name)
		{
			if (WrappersManagerImpl.IsPatched(875))
			{
				WrappersManagerImpl.GetPatch(875).__Gen_Wrap_12(this, name);
			}
			else
			{
				m_DataName = name;
			}
		}
	}
}
