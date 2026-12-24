namespace VGame.YIUI.Common
{
	public abstract class Item_TipsWithDontShowAgainBase : BaseComponent
	{
		public enum EIsChecked
		{
			Yes,
			No
		}

		public const string PkgName = "Common";

		public const string ResName = "Item_TipsWithDontShowAgain";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_TipsWithDontShowAgain.prefab";

		public VerticalLayoutGroup u_ComItem_TipsWithDontShowAgainVerticalLayoutGroup { get; private set; }

		public UIStateBinder u_ComIsChecked { get; private set; }

		public TextMeshProUGUI u_ComTxt_ContentTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_TipsTextMeshProUGUI { get; private set; }

		public UIEventP0 u_EventClickDontShowAgain { get; private set; }

		protected UIEventHandleP0 u_EventClickDontShowAgainHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_TipsWithDontShowAgainBase)(this)).u_ComItem_TipsWithDontShowAgainVerticalLayoutGroup = (VerticalLayoutGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<VerticalLayoutGroup>((string)("u_ComItem_TipsWithDontShowAgainVerticalLayoutGroup")));
			((Item_TipsWithDontShowAgainBase)(this)).u_ComIsChecked = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsChecked")));
			((Item_TipsWithDontShowAgainBase)(this)).u_ComTxt_ContentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ContentTextMeshProUGUI")));
			((Item_TipsWithDontShowAgainBase)(this)).u_ComTxt_TipsTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TipsTextMeshProUGUI")));
			((Item_TipsWithDontShowAgainBase)(this)).u_EventClickDontShowAgain = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickDontShowAgain")));
			((Item_TipsWithDontShowAgainBase)(this)).u_EventClickDontShowAgainHandle = (UIEventHandleP0)(((UIEventP0)(((Item_TipsWithDontShowAgainBase)(this)).u_EventClickDontShowAgain)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickDontShowAgainAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_TipsWithDontShowAgainBase)(this)).u_EventClickDontShowAgain)).Remove((UIEventHandleP0)(((Item_TipsWithDontShowAgainBase)(this)).u_EventClickDontShowAgainHandle));
		}

		protected virtual void OnEventClickDontShowAgainAction()
		{
		}

		public virtual void ApplyStateIsChecked(EIsChecked stateEnum)
		{
			((UIStateBinder)(((Item_TipsWithDontShowAgainBase)(this)).u_ComIsChecked)).ApplyState(((int)stateEnum));
		}
	}
}
