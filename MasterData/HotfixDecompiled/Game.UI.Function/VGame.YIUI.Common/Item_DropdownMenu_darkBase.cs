namespace VGame.YIUI.Common
{
	public abstract class Item_DropdownMenu_darkBase : BaseComponent
	{
		public enum Eitem_statue
		{
			State0_select,
			State1_normal
		}

		public const string PkgName = "Common";

		public const string ResName = "Item_DropdownMenu_dark";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_DropdownMenu_dark.prefab";

		public TextMeshProUGUI u_ComLableTextMeshProUGUI { get; private set; }

		public UIStateBinder u_ComItem_statue { get; private set; }

		public Image u_ComImg_OutLineImage { get; private set; }

		public TMP_Dropdown_WithBorder u_ComItem_DropdownMenu_darkTMP_Dropdown_WithBorder { get; private set; }

		public UIEventP1<int> u_EventGraphicsLevelDropdown { get; private set; }

		protected UIEventHandleP1<int> u_EventGraphicsLevelDropdownHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_DropdownMenu_darkBase)(this)).u_ComLableTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComLableTextMeshProUGUI")));
			((Item_DropdownMenu_darkBase)(this)).u_ComItem_statue = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_statue")));
			((Item_DropdownMenu_darkBase)(this)).u_ComImg_OutLineImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_OutLineImage")));
			((Item_DropdownMenu_darkBase)(this)).u_ComItem_DropdownMenu_darkTMP_Dropdown_WithBorder = (TMP_Dropdown_WithBorder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_Dropdown_WithBorder>((string)("u_ComItem_DropdownMenu_darkTMP_Dropdown_WithBorder")));
			((Item_DropdownMenu_darkBase)(this)).u_EventGraphicsLevelDropdown = (UIEventP1<int>)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP1<int>>((string)("u_EventGraphicsLevelDropdown")));
			((Item_DropdownMenu_darkBase)(this)).u_EventGraphicsLevelDropdownHandle = (UIEventHandleP1<int>)(((UIEventP1<int>)(((Item_DropdownMenu_darkBase)(this)).u_EventGraphicsLevelDropdown)).Add((UIEventDelegate<int>)(new UIEventDelegate<int>(OnEventGraphicsLevelDropdownAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP1<int>)(((Item_DropdownMenu_darkBase)(this)).u_EventGraphicsLevelDropdown)).Remove((UIEventHandleP1<int>)(((Item_DropdownMenu_darkBase)(this)).u_EventGraphicsLevelDropdownHandle));
		}

		protected virtual void OnEventGraphicsLevelDropdownAction(int p1)
		{
		}

		protected virtual void ApplyStateitem_statue(Eitem_statue stateEnum)
		{
			((UIStateBinder)(((Item_DropdownMenu_darkBase)(this)).u_ComItem_statue)).ApplyState(((int)stateEnum));
		}
	}
}
