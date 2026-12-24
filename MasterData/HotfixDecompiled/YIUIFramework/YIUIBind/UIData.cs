namespace YIUIBind
{
	[Serializable]
	public sealed class UIData
	{
		[SerializeField]
		private string m_Name;

		[SerializeField]
		[HideInInspector]
		private int m_DataGuid;

		[SerializeReference]
		private UIDataValue m_DataValue;

		public string Name
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(866))
				{
					return WrappersManagerImpl.GetPatch(866).__Gen_Wrap_229(this);
				}
				return m_Name;
			}
		}

		public int DataGuid
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(888))
				{
					return WrappersManagerImpl.GetPatch(888).__Gen_Wrap_88(this);
				}
				return m_DataGuid;
			}
		}

		public UIDataValue DataValue
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(862))
				{
					return WrappersManagerImpl.GetPatch(862).__Gen_Wrap_228(this);
				}
				return m_DataValue;
			}
		}

		private UIData()
		{
		}

		public UIData(string name, UIDataValue dataValue)
		{
			m_Name = name;
			m_DataValue = dataValue;
			m_DataGuid = Guid.NewGuid().GetHashCode();
		}
	}
}
