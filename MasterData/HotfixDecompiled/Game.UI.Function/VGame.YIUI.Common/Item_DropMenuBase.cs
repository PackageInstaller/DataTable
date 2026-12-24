namespace VGame.YIUI.Common
{
	public abstract class Item_DropMenuBase : BaseComponent
	{
		public enum EIsChoose
		{
			Normal,
			Selected
		}

		public const string PkgName = "Common";

		public const string ResName = "Item_DropMenu";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Panel_Filter/Item_DropMenu.prefab";

		public TextMeshProUGUI u_ComTxt_ItemTextMeshProUGUI { get; private set; }

		public UIStateBinder u_ComIsChoose { get; private set; }

		public UIEventP0 u_EventSelect { get; private set; }

		protected UIEventHandleP0 u_EventSelectHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_DropMenuBase)(this)).u_ComTxt_ItemTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ItemTextMeshProUGUI")));
			((Item_DropMenuBase)(this)).u_ComIsChoose = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsChoose")));
			((Item_DropMenuBase)(this)).u_EventSelect = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventSelect")));
			((Item_DropMenuBase)(this)).u_EventSelectHandle = (UIEventHandleP0)(((UIEventP0)(((Item_DropMenuBase)(this)).u_EventSelect)).Add((UIEventDelegate)(new UIEventDelegate(OnEventSelectAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_DropMenuBase)(this)).u_EventSelect)).Remove((UIEventHandleP0)(((Item_DropMenuBase)(this)).u_EventSelectHandle));
		}

		protected virtual void OnEventSelectAction()
		{
		}

		public virtual void ApplyStateIsChoose(EIsChoose stateEnum)
		{
			((UIStateBinder)(((Item_DropMenuBase)(this)).u_ComIsChoose)).ApplyState(((int)stateEnum));
		}
	}
}
