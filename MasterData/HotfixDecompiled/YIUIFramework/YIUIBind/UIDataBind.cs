namespace YIUIBind
{
	[ExecuteInEditMode]
	public abstract class UIDataBind : MonoBehaviour
	{
		[SerializeField]
		private UIBindDataTable m_DataTable;

		private bool m_Binded;

		public UIBindDataTable DataTable
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(876))
				{
					return WrappersManagerImpl.GetPatch(876).__Gen_Wrap_233(this);
				}
				return m_DataTable;
			}
		}

		internal UIData FindData(string dataName)
		{
			if (WrappersManagerImpl.IsPatched(877))
			{
				return WrappersManagerImpl.GetPatch(877).__Gen_Wrap_234(this, dataName);
			}
			if (string.IsNullOrEmpty(dataName))
			{
				YIUIFramework.Logger.LogWarning(name + " 不能找一个空变量 请检查配置");
				return null;
			}
			UIData uIData = m_DataTable?.FindData(dataName);
			if (uIData == null)
			{
				if (m_DataTable == null)
				{
					YIUIFramework.Logger.LogErrorContext(this, name + " 未设置变量表 所以无法找到变量 " + dataName + " 请检查配置");
					return null;
				}
				YIUIFramework.Logger.LogErrorContext(this, name + " 没有找到这个变量 " + dataName + " 请检查配置");
				return null;
			}
			return uIData;
		}

		internal void Initialize(bool refresh = false)
		{
			if (WrappersManagerImpl.IsPatched(881))
			{
				WrappersManagerImpl.GetPatch(881).__Gen_Wrap_22(this, refresh);
			}
			else if (refresh || !m_Binded)
			{
				m_Binded = true;
				RefreshDataTable();
				UnBindData();
				BindData();
				OnRefreshData();
			}
		}

		protected void OnDestroy()
		{
			if (WrappersManagerImpl.IsPatched(883))
			{
				WrappersManagerImpl.GetPatch(883).__Gen_Wrap_11(this);
				return;
			}
			UnBindData();
			m_Binded = false;
		}

		protected abstract void BindData();

		protected abstract void UnBindData();

		protected abstract void OnRefreshData();

		private void RefreshDataTable()
		{
			if (WrappersManagerImpl.IsPatched(882))
			{
				WrappersManagerImpl.GetPatch(882).__Gen_Wrap_11(this);
			}
			else if (m_DataTable == null)
			{
				m_DataTable = this.GetComponentInParentHard<UIBindDataTable>();
			}
		}
	}
}
