namespace YIUIBind
{
	public abstract class UIDataBindBool : UIDataBindSelectBase
	{
		[SerializeField]
		private UIBooleanLogic m_BooleanLogic;

		[SerializeReference]
		private List<UIDataBoolRef> m_Datas = new List<UIDataBoolRef>();

		protected override int Mask()
		{
			if (WrappersManagerImpl.IsPatched(884))
			{
				return WrappersManagerImpl.GetPatch(884).__Gen_Wrap_88(this);
			}
			return 15;
		}

		protected bool GetResult()
		{
			if (WrappersManagerImpl.IsPatched(885))
			{
				return WrappersManagerImpl.GetPatch(885).__Gen_Wrap_21(this);
			}
			if (m_Datas == null || m_Datas.Count <= 0)
			{
				return false;
			}
			switch (m_BooleanLogic)
			{
			case UIBooleanLogic.And:
			{
				bool flag2 = true;
				{
					foreach (UIDataBoolRef data in m_Datas)
					{
						if (data != null)
						{
							flag2 = flag2 && data.GetResult();
						}
					}
					return flag2;
				}
			}
			case UIBooleanLogic.Or:
			{
				bool flag = false;
				{
					foreach (UIDataBoolRef data2 in m_Datas)
					{
						if (data2 != null)
						{
							flag = flag || data2.GetResult();
						}
					}
					return flag;
				}
			}
			default:
				YIUIFramework.Logger.LogError($"没有其他逻辑 也不允许有其他逻辑 {m_BooleanLogic}");
				return false;
			}
		}

		protected override void OnDataBound()
		{
			if (WrappersManagerImpl.IsPatched(886))
			{
				WrappersManagerImpl.GetPatch(886).__Gen_Wrap_11(this);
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
				foreach (UIDataBoolRef data in m_Datas)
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
					m_Datas.Add(new UIDataBoolRef(uIData));
				}
			}
			for (int num = m_Datas.Count - 1; num >= 0; num--)
			{
				UIDataBoolRef uIDataBoolRef = m_Datas[num];
				if (FindSelectData(uIDataBoolRef.DataGuid) == null)
				{
					if (flag)
					{
						m_Datas.RemoveAt(num);
					}
					else
					{
						uIDataBoolRef.Unbind();
					}
				}
			}
		}

		public void <>iFixBaseProxy_OnDataBound()
		{
			base.OnDataBound();
		}
	}
}
