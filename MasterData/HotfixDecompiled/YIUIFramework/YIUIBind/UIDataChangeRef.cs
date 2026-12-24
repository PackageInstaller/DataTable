namespace YIUIBind
{
	[Serializable]
	internal class UIDataChangeRef
	{
		[SerializeField]
		[HideInInspector]
		private UIDataKey m_Data;

		[NonSerialized]
		private UIData m_BoundData;

		private string m_DataName;

		[SerializeReference]
		private UIDataValue m_ChangeData;

		public UIData Data
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1191))
				{
					return WrappersManagerImpl.GetPatch(1191).__Gen_Wrap_232(this);
				}
				return m_BoundData;
			}
		}

		public int DataGuid
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1197))
				{
					return WrappersManagerImpl.GetPatch(1197).__Gen_Wrap_88(this);
				}
				return m_Data.DataGuid;
			}
		}

		public UIDataValue ChangeData
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1192))
				{
					return WrappersManagerImpl.GetPatch(1192).__Gen_Wrap_228(this);
				}
				return m_ChangeData;
			}
		}

		private UIDataChangeRef()
		{
		}

		public UIDataChangeRef(UIData data)
		{
			Refresh(data);
		}

		public void Refresh(UIData data)
		{
			if (WrappersManagerImpl.IsPatched(1193))
			{
				WrappersManagerImpl.GetPatch(1193).__Gen_Wrap_12(this, data);
				return;
			}
			m_Data = new UIDataKey(data);
			m_BoundData = data;
			m_DataName = m_BoundData.Name;
			if (m_ChangeData == null || m_ChangeData.UIBindDataType != data.DataValue.UIBindDataType)
			{
				m_ChangeData = UIDataHelper.GetNewDataValue(data.DataValue);
			}
		}

		public void Unbind()
		{
			if (WrappersManagerImpl.IsPatched(1198))
			{
				WrappersManagerImpl.GetPatch(1198).__Gen_Wrap_11(this);
			}
			else
			{
				m_BoundData = null;
			}
		}
	}
}
