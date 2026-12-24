namespace VGame.YIUI.PlotRecap
{
	public abstract class Item_DropdownMenuBase : BaseComponent
	{
		public enum EItemdifferentstatus
		{
			State0_noramal,
			State1_select,
			State2_other
		}

		public const string PkgName = "PlotRecap";

		public const string ResName = "Item_DropdownMenu";

		public const string ResLoadPath = "VGameUI/PlotRecap/Prefabs/DependentRes/Item_DropdownMenu.prefab";

		public TextMeshProUGUI u_ComLabelTextMeshProUGUI { get; private set; }

		public UIStateBinder u_ComItemdifferentstatus { get; private set; }

		public TMP_Dropdown_WithLocker u_ComDropdownMenu { get; private set; }

		protected sealed override void UIBind()
		{
			((VGame.YIUI.PlotRecap.Item_DropdownMenuBase)(this)).u_ComLabelTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComLabelTextMeshProUGUI")));
			((VGame.YIUI.PlotRecap.Item_DropdownMenuBase)(this)).u_ComItemdifferentstatus = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItemdifferentstatus")));
			((VGame.YIUI.PlotRecap.Item_DropdownMenuBase)(this)).u_ComDropdownMenu = (TMP_Dropdown_WithLocker)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_Dropdown_WithLocker>((string)("u_ComDropdownMenu")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateItemdifferentstatus(EItemdifferentstatus stateEnum)
		{
			((UIStateBinder)(((VGame.YIUI.PlotRecap.Item_DropdownMenuBase)(this)).u_ComItemdifferentstatus)).ApplyState(((int)stateEnum));
		}
	}
}
