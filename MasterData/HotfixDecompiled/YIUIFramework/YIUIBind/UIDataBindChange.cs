namespace YIUIBind
{
	[Serializable]
	[AddComponentMenu("YIUIBind/Data/★改变数据 【Change】 UIDataBindSelectBase")]
	public class UIDataBindChange : UIDataBindSelectBase, IPointerClickHandler, IEventSystemHandler
	{
		[SerializeReference]
		private List<UIDataChangeRef> m_Datas = new List<UIDataChangeRef>();

		[SerializeField]
		private bool m_InvokeClick = true;

		[SerializeField]
		private bool m_SkipWhenDrag;

		[SerializeField]
		private Selectable m_Selectable;

		private event Action OnChangeDataValueAction;

		public void AddChangeAction(Action changeAction)
		{
			if (WrappersManagerImpl.IsPatched(1185))
			{
				WrappersManagerImpl.GetPatch(1185).__Gen_Wrap_12(this, changeAction);
				return;
			}
			OnChangeDataValueAction -= changeAction;
			OnChangeDataValueAction += changeAction;
		}

		public void RemoveChangeAction(Action changeAction)
		{
			if (WrappersManagerImpl.IsPatched(1188))
			{
				WrappersManagerImpl.GetPatch(1188).__Gen_Wrap_12(this, changeAction);
			}
			else
			{
				OnChangeDataValueAction -= changeAction;
			}
		}

		public void OnPointerClick(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(1189))
			{
				WrappersManagerImpl.GetPatch(1189).__Gen_Wrap_12(this, eventData);
			}
			else if (m_InvokeClick && (!(m_Selectable != null) || m_Selectable.interactable) && (!m_SkipWhenDrag || !eventData.dragging))
			{
				ChangeDataValue();
			}
		}

		protected override int Mask()
		{
			if (WrappersManagerImpl.IsPatched(1194))
			{
				return WrappersManagerImpl.GetPatch(1194).__Gen_Wrap_88(this);
			}
			return -1;
		}

		public void ChangeDataValue()
		{
			if (WrappersManagerImpl.IsPatched(1190))
			{
				WrappersManagerImpl.GetPatch(1190).__Gen_Wrap_11(this);
			}
			else
			{
				if (m_Datas == null || m_Datas.Count <= 0)
				{
					return;
				}
				foreach (UIDataChangeRef data2 in m_Datas)
				{
					UIData data = data2.Data;
					if (data != null)
					{
						data.SetValueFrom(data2.ChangeData);
						data2.Refresh(data);
					}
				}
				try
				{
					OnChangeDataValueAction?.Invoke();
				}
				catch (Exception)
				{
					throw;
				}
			}
		}

		protected override void OnValueChanged()
		{
			if (WrappersManagerImpl.IsPatched(1195))
			{
				WrappersManagerImpl.GetPatch(1195).__Gen_Wrap_11(this);
			}
		}

		protected override void OnDataBound()
		{
			if (WrappersManagerImpl.IsPatched(1196))
			{
				WrappersManagerImpl.GetPatch(1196).__Gen_Wrap_11(this);
				return;
			}
			bool flag = true;
			foreach (UIDataSelect value in DataSelectDic.Values)
			{
				UIData uIData = value?.Data;
				if (uIData == null)
				{
					flag = false;
					continue;
				}
				bool flag2 = false;
				foreach (UIDataChangeRef data in m_Datas)
				{
					if (uIData.DataGuid == data.DataGuid)
					{
						data.Refresh(uIData);
						flag2 = true;
						break;
					}
				}
				if (!flag2)
				{
					m_Datas.Add(new UIDataChangeRef(uIData));
				}
			}
			for (int num = m_Datas.Count - 1; num >= 0; num--)
			{
				UIDataChangeRef uIDataChangeRef = m_Datas[num];
				if (FindSelectData(uIDataChangeRef.DataGuid) == null)
				{
					if (flag)
					{
						m_Datas.RemoveAt(num);
					}
					else
					{
						uIDataChangeRef.Unbind();
					}
				}
			}
		}

		protected override void OnRefreshData()
		{
			if (WrappersManagerImpl.IsPatched(1199))
			{
				WrappersManagerImpl.GetPatch(1199).__Gen_Wrap_11(this);
				return;
			}
			base.OnRefreshData();
			if ((object)m_Selectable == null)
			{
				m_Selectable = GetComponent<Selectable>();
			}
		}

		public void <>iFixBaseProxy_OnDataBound()
		{
			base.OnDataBound();
		}

		public void <>iFixBaseProxy_OnRefreshData()
		{
			base.OnRefreshData();
		}
	}
}
