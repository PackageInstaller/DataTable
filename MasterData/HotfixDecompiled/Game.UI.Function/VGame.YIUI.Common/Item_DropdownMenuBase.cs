namespace VGame.YIUI.Common
{
	public abstract class Item_DropdownMenuBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_DropdownMenu";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_DropdownMenu.prefab";

		public TMP_Dropdown u_ComItem_DropdownMenuTMP_Dropdown { get; private set; }

		public TextMeshProUGUI u_ComLabelTextMeshProUGUI { get; private set; }

		public UIEventP1<int> u_EventGraphicsLevelDropdown { get; private set; }

		protected UIEventHandleP1<int> u_EventGraphicsLevelDropdownHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((VGame.YIUI.Common.Item_DropdownMenuBase)(this)).u_ComItem_DropdownMenuTMP_Dropdown = (TMP_Dropdown)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_Dropdown>((string)("u_ComItem_DropdownMenuTMP_Dropdown")));
			((VGame.YIUI.Common.Item_DropdownMenuBase)(this)).u_ComLabelTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComLabelTextMeshProUGUI")));
			((VGame.YIUI.Common.Item_DropdownMenuBase)(this)).u_EventGraphicsLevelDropdown = (UIEventP1<int>)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP1<int>>((string)("u_EventGraphicsLevelDropdown")));
			((VGame.YIUI.Common.Item_DropdownMenuBase)(this)).u_EventGraphicsLevelDropdownHandle = (UIEventHandleP1<int>)(((UIEventP1<int>)(((VGame.YIUI.Common.Item_DropdownMenuBase)(this)).u_EventGraphicsLevelDropdown)).Add((UIEventDelegate<int>)(new UIEventDelegate<int>(OnEventGraphicsLevelDropdownAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP1<int>)(((VGame.YIUI.Common.Item_DropdownMenuBase)(this)).u_EventGraphicsLevelDropdown)).Remove((UIEventHandleP1<int>)(((VGame.YIUI.Common.Item_DropdownMenuBase)(this)).u_EventGraphicsLevelDropdownHandle));
		}

		protected virtual void OnEventGraphicsLevelDropdownAction(int p1)
		{
		}
	}
}
