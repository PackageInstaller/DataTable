namespace YIUIBind
{
	[Serializable]
	internal class UIDataBoolRef
	{
		[SerializeField]
		[HideInInspector]
		private UIDataKey m_Data;

		[NonSerialized]
		private UIData m_BoundData;

		private string m_DataName;

		[SerializeField]
		private UICompareModeEnum m_CompareMode = UICompareModeEnum.Equal;

		[SerializeReference]
		public UIDataValue m_ReferenceData;

		[SerializeField]
		private bool m_Reverse;

		public int DataGuid
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(859))
				{
					return WrappersManagerImpl.GetPatch(859).__Gen_Wrap_88(this);
				}
				return m_Data.DataGuid;
			}
		}

		public UIDataValue ReferenceData
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(864))
				{
					return WrappersManagerImpl.GetPatch(864).__Gen_Wrap_228(this);
				}
				return m_ReferenceData;
			}
		}

		private bool ShowCompareMode()
		{
			if (WrappersManagerImpl.IsPatched(861))
			{
				return WrappersManagerImpl.GetPatch(861).__Gen_Wrap_21(this);
			}
			EUIBindDataType? eUIBindDataType = m_BoundData?.DataValue?.UIBindDataType;
			if (eUIBindDataType == EUIBindDataType.Int || eUIBindDataType == EUIBindDataType.Float)
			{
				return true;
			}
			return false;
		}

		private UIDataBoolRef()
		{
		}

		public UIDataBoolRef(UIData data)
		{
			Refresh(data);
		}

		public void Refresh(UIData data)
		{
			if (WrappersManagerImpl.IsPatched(865))
			{
				WrappersManagerImpl.GetPatch(865).__Gen_Wrap_12(this, data);
				return;
			}
			m_Data = new UIDataKey(data);
			m_BoundData = data;
			m_DataName = m_BoundData.Name;
			if (m_BoundData.DataValue.UIBindDataType == EUIBindDataType.Bool || m_BoundData.DataValue.UIBindDataType == EUIBindDataType.String)
			{
				m_CompareMode = UICompareModeEnum.Equal;
			}
			if (m_ReferenceData == null || m_ReferenceData.UIBindDataType != m_BoundData.DataValue.UIBindDataType)
			{
				m_ReferenceData = UIDataHelper.GetNewDataValue(m_BoundData.DataValue.UIBindDataType);
			}
		}

		public void Unbind()
		{
			if (WrappersManagerImpl.IsPatched(869))
			{
				WrappersManagerImpl.GetPatch(869).__Gen_Wrap_11(this);
			}
			else
			{
				m_BoundData = null;
			}
		}

		public bool GetResult()
		{
			if (WrappersManagerImpl.IsPatched(870))
			{
				return WrappersManagerImpl.GetPatch(870).__Gen_Wrap_21(this);
			}
			if (m_BoundData?.DataValue == null)
			{
				return false;
			}
			bool flag = false;
			switch (m_BoundData.DataValue.UIBindDataType)
			{
			case EUIBindDataType.Bool:
			{
				bool value7 = m_BoundData.GetValue<bool>();
				bool value8 = m_ReferenceData.GetValue<bool>();
				flag = value7 == value8;
				break;
			}
			case EUIBindDataType.Int:
			{
				int value5 = m_BoundData.GetValue<int>();
				int value6 = m_ReferenceData.GetValue<int>();
				switch (m_CompareMode)
				{
				case UICompareModeEnum.Less:
					flag = value5 < value6;
					break;
				case UICompareModeEnum.LessEqual:
					flag = value5 <= value6;
					break;
				case UICompareModeEnum.Equal:
					flag = value5 == value6;
					break;
				case UICompareModeEnum.Great:
					flag = value5 > value6;
					break;
				case UICompareModeEnum.GreatEqual:
					flag = value5 >= value6;
					break;
				default:
					YIUIFramework.Logger.LogError($"不可能有其他类型 不允许扩展 {m_CompareMode}");
					break;
				}
				break;
			}
			case EUIBindDataType.Float:
			{
				float value3 = m_BoundData.GetValue<float>();
				float value4 = m_ReferenceData.GetValue<float>();
				switch (m_CompareMode)
				{
				case UICompareModeEnum.Less:
					flag = value3 < value4;
					break;
				case UICompareModeEnum.LessEqual:
					flag = value3 <= value4;
					break;
				case UICompareModeEnum.Equal:
					flag = Mathf.Approximately(value3, value4);
					break;
				case UICompareModeEnum.Great:
					flag = value3 > value4;
					break;
				case UICompareModeEnum.GreatEqual:
					flag = value3 >= value4;
					break;
				default:
					YIUIFramework.Logger.LogError($"不可能有其他类型 不允许扩展 {m_CompareMode}");
					break;
				}
				break;
			}
			case EUIBindDataType.String:
			{
				string value = m_BoundData.GetValue<string>();
				string value2 = m_ReferenceData.GetValue<string>();
				switch (m_CompareMode)
				{
				case UICompareModeEnum.Equal:
					flag = value == value2;
					break;
				default:
					YIUIFramework.Logger.LogError("String 的 bool 比较只支持 == 取反就是 != 不支持其他");
					break;
				}
				break;
			}
			default:
				YIUIFramework.Logger.LogError($"类型比较 不支持这个类型 {m_BoundData.DataValue.UIBindDataType}");
				return false;
			}
			if (m_Reverse)
			{
				flag = !flag;
			}
			return flag;
		}
	}
}
