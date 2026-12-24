namespace YIUIBind
{
	[Serializable]
	internal struct UIDataKey
	{
		[SerializeField]
		private string m_Name;

		[SerializeField]
		private int m_DataGuid;

		public string Name
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(871))
				{
					return WrappersManagerImpl.GetPatch(871).__Gen_Wrap_231(ref this);
				}
				return m_Name;
			}
		}

		public int DataGuid
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(860))
				{
					return WrappersManagerImpl.GetPatch(860).__Gen_Wrap_227(ref this);
				}
				return m_DataGuid;
			}
		}

		public UIDataKey(UIData data)
		{
			m_Name = data.Name;
			m_DataGuid = data.DataGuid;
		}
	}
}
