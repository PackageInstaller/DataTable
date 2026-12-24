namespace VGame.YIUI.Common
{
	public abstract class Item_CommonAwardClaimBase : BaseComponent
	{
		public enum Etextcolor
		{
			gray,
			light,
			claim,
			hideLinelight,
			hideLinegray,
			hideLineclaim
		}

		public const string PkgName = "Common";

		public const string ResName = "Item_CommonAwardClaim";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_CommonAwardClaim.prefab";

		public UIStateBinder u_ComNode_AwardUIStateBinder { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public RectTransform u_ComNode_MaskRectTransform { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public Item_CommonItem_1 u_UIItem_CommonItem_1 { get; private set; }

		public UIEventP0 u_EventClick { get; private set; }

		protected UIEventHandleP0 u_EventClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_CommonAwardClaimBase)(this)).u_ComNode_AwardUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComNode_AwardUIStateBinder")));
			((Item_CommonAwardClaimBase)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((Item_CommonAwardClaimBase)(this)).u_ComNode_MaskRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_MaskRectTransform")));
			((Item_CommonAwardClaimBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((Item_CommonAwardClaimBase)(this)).u_EventClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClick")));
			((Item_CommonAwardClaimBase)(this)).u_EventClickHandle = (UIEventHandleP0)(((UIEventP0)(((Item_CommonAwardClaimBase)(this)).u_EventClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickAction))));
			((Item_CommonAwardClaimBase)(this)).u_UIItem_CommonItem_1 = (Item_CommonItem_1)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CommonItem_1>((string)("Item_CommonItem_1")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_CommonAwardClaimBase)(this)).u_EventClick)).Remove((UIEventHandleP0)(((Item_CommonAwardClaimBase)(this)).u_EventClickHandle));
		}

		protected virtual void OnEventClickAction()
		{
		}

		public virtual void ApplyStatetextcolor(Etextcolor stateEnum)
		{
			((UIStateBinder)(((Item_CommonAwardClaimBase)(this)).u_ComNode_AwardUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
