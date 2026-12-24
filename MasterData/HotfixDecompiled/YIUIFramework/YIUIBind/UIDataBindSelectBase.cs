namespace YIUIBind
{
	[Serializable]
	public abstract class UIDataBindSelectBase : UIDataBind
	{
		[SerializeField]
		internal RefDict_String_UIDataSelect m_DataSelectDic = new RefDict_String_UIDataSelect();

		public RefDict_String_UIDataSelect DataSelectDic
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(887))
				{
					return WrappersManagerImpl.GetPatch(887).__Gen_Wrap_235(this);
				}
				return m_DataSelectDic;
			}
		}

		protected T GetFirstValue<T>(T defaultValue = default(T))
		{
			if (DataSelectDic.Count <= 0)
			{
				return default;
			}
			UIData uIData = DataSelectDic?.First().Value?.Data;
			if (uIData != null)
			{
				return uIData.GetValue(defaultValue);
			}
			return default;
		}

		protected void SetFirstValue<T>(T value, bool force = false)
		{
			if (DataSelectDic.Count > 0)
			{
				DataSelectDic?.First().Value?.Data?.Set(value, force);
			}
		}

		protected UIData FindSelectData(int dataGuid)
		{
			if (WrappersManagerImpl.IsPatched(889))
			{
				return WrappersManagerImpl.GetPatch(889).__Gen_Wrap_236(this, dataGuid);
			}
			foreach (UIDataSelect value in m_DataSelectDic.Values)
			{
				UIData uIData = value?.Data;
				if (uIData != null && uIData.DataGuid == dataGuid)
				{
					return uIData;
				}
			}
			return null;
		}

		protected override void BindData()
		{
			if (WrappersManagerImpl.IsPatched(890))
			{
				WrappersManagerImpl.GetPatch(890).__Gen_Wrap_11(this);
				return;
			}
			foreach (SerializedRefKVPair<string, UIDataSelect> item in m_DataSelectDic)
			{
				string key = item.Key;
				if (string.IsNullOrEmpty(key))
				{
					item.Value?.Unbind();
					continue;
				}
				UIData uIData = FindData(key);
				if (uIData == null)
				{
					item.Value?.Unbind();
					continue;
				}
				uIData.AddValueChangeAction(OnValueChanged);
				item.Value.RefreshData(uIData);
			}
			OnDataBound();
			OnValueChanged();
		}

		[IDTag(1)]
		private void UnbindData(string dataName)
		{
			UIDataSelect value;
			if (WrappersManagerImpl.IsPatched(894))
			{
				WrappersManagerImpl.GetPatch(894).__Gen_Wrap_12(this, dataName);
			}
			else if (m_DataSelectDic.TryGetValue(dataName, out value))
			{
				UnbindData(value);
			}
		}

		[IDTag(0)]
		private void UnbindData(UIDataSelect value)
		{
			if (WrappersManagerImpl.IsPatched(895))
			{
				WrappersManagerImpl.GetPatch(895).__Gen_Wrap_12(this, value);
				return;
			}
			UIData uIData = value?.Data;
			if (uIData != null)
			{
				uIData.RemoveValueChangeAction(OnValueChanged);
			}
		}

		protected override void UnBindData()
		{
			if (WrappersManagerImpl.IsPatched(898))
			{
				WrappersManagerImpl.GetPatch(898).__Gen_Wrap_11(this);
				return;
			}
			foreach (SerializedRefKVPair<string, UIDataSelect> item in m_DataSelectDic)
			{
				UnbindData(item.Value);
			}
		}

		protected virtual void OnDataBound()
		{
			if (WrappersManagerImpl.IsPatched(893))
			{
				WrappersManagerImpl.GetPatch(893).__Gen_Wrap_11(this);
			}
		}

		protected abstract void OnValueChanged();

		protected override void OnRefreshData()
		{
			if (WrappersManagerImpl.IsPatched(899))
			{
				WrappersManagerImpl.GetPatch(899).__Gen_Wrap_11(this);
			}
		}

		protected abstract int Mask();

		protected virtual int SelectMax()
		{
			if (WrappersManagerImpl.IsPatched(900))
			{
				return WrappersManagerImpl.GetPatch(900).__Gen_Wrap_88(this);
			}
			return int.MaxValue;
		}
	}
}
