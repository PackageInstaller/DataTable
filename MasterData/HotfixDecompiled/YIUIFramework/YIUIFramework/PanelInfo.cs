namespace YIUIFramework
{
	public class PanelInfo
	{
		public BasePanel UIBasePanel { get; private set; }

		public bool ActiveSelf
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2082))
				{
					return WrappersManagerImpl.GetPatch(2082).__Gen_Wrap_21(this);
				}
				return UIBasePanel?.ActiveSelf ?? false;
			}
		}

		public string PkgName { get; internal set; }

		public string ResName { get; internal set; }

		public string ResLoadPath { get; internal set; }

		public string Name { get; internal set; }

		internal void Reset(UIBase uiBase)
		{
			if (WrappersManagerImpl.IsPatched(1910))
			{
				WrappersManagerImpl.GetPatch(1910).__Gen_Wrap_12(this, uiBase);
			}
			else if (uiBase != null)
			{
				if (uiBase is BasePanel uIBasePanel)
				{
					UIBasePanel = uIBasePanel;
				}
				else
				{
					UnityEngine.Debug.LogError("当前UI 不是Panel 请检查 " + PkgName + " " + ResName);
				}
			}
			else
			{
				UIBasePanel = null;
			}
		}
	}
}
