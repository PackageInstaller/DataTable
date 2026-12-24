namespace YIUIBind
{
	public abstract class UIDataBindTextBase : UIDataBindSelectBase
	{
		[SerializeField]
		[Delayed]
		[TextArea(2, 10)]
		protected string m_Format;

		[SerializeField]
		protected bool m_ChangeEnabled = true;

		[SerializeField]
		protected bool m_NumberPrecision;

		[SerializeField]
		protected string m_NumberPrecisionStr = "F1";

		private object[] m_ParamList;

		protected override int Mask()
		{
			if (WrappersManagerImpl.IsPatched(1284))
			{
				return WrappersManagerImpl.GetPatch(1284).__Gen_Wrap_88(this);
			}
			return -1;
		}

		protected override void OnRefreshData()
		{
			if (WrappersManagerImpl.IsPatched(1285))
			{
				WrappersManagerImpl.GetPatch(1285).__Gen_Wrap_11(this);
				return;
			}
			base.OnRefreshData();
			OnInit();
		}

		private void BaseSetEnabled(bool set)
		{
			if (WrappersManagerImpl.IsPatched(1286))
			{
				WrappersManagerImpl.GetPatch(1286).__Gen_Wrap_22(this, set);
			}
			else if (m_ChangeEnabled)
			{
				SetEnabled(set);
			}
		}

		protected override void OnValueChanged()
		{
			if (WrappersManagerImpl.IsPatched(1287))
			{
				WrappersManagerImpl.GetPatch(1287).__Gen_Wrap_11(this);
			}
			else
			{
				if (!ExistText())
				{
					return;
				}
				if (DataSelectDic == null || DataSelectDic.Count <= 0)
				{
					BaseSetEnabled(set: false);
					SetText("");
					return;
				}
				if (!string.IsNullOrEmpty(m_Format))
				{
					if (m_ParamList == null || m_ParamList.Length != DataSelectDic.Count)
					{
						m_ParamList = new object[DataSelectDic.Count];
					}
					int num = -1;
					foreach (UIDataSelect value2 in DataSelectDic.Values)
					{
						num++;
						m_ParamList[num] = GetDataToString(value2);
					}
					BaseSetEnabled(set: true);
					try
					{
						SetText(string.Format(m_Format, m_ParamList));
						return;
					}
					catch (FormatException ex)
					{
						YIUIFramework.Logger.LogError(name + " 字符串拼接Format 出错请检查是否有拼写错误  " + m_Format);
						YIUIFramework.Logger.LogError(ex.Message, this);
						return;
					}
				}
				UIDataSelect value = DataSelectDic.First().Value;
				string dataToString = GetDataToString(value);
				BaseSetEnabled(!string.IsNullOrEmpty(dataToString));
				SetText(dataToString);
			}
		}

		private string GetDataToString(UIDataSelect dataSelect)
		{
			if (WrappersManagerImpl.IsPatched(1288))
			{
				return WrappersManagerImpl.GetPatch(1288).__Gen_Wrap_273(this, dataSelect);
			}
			UIDataValue uIDataValue = dataSelect?.Data?.DataValue;
			if (uIDataValue == null)
			{
				return "";
			}
			if (!m_NumberPrecision)
			{
				return uIDataValue.GetValueToString();
			}
			return uIDataValue.UIBindDataType switch
			{
				EUIBindDataType.Float => uIDataValue.GetValue<float>().ToString(m_NumberPrecisionStr), 
				EUIBindDataType.Double => uIDataValue.GetValue<double>().ToString(m_NumberPrecisionStr), 
				_ => uIDataValue.GetValueToString(), 
			};
		}

		protected abstract void OnInit();

		protected abstract void SetEnabled(bool value);

		protected abstract void SetText(string value);

		protected abstract bool ExistText();

		public void <>iFixBaseProxy_OnRefreshData()
		{
			base.OnRefreshData();
		}
	}
}
