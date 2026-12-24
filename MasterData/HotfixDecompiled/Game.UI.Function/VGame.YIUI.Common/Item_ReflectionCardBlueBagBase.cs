namespace VGame.YIUI.Common
{
	public abstract class Item_ReflectionCardBlueBagBase : BaseComponent
	{
		public enum EShowStatus
		{
			AddCard,
			Locked,
			CostInfo,
			None
		}

		public const string PkgName = "Common";

		public const string ResName = "Item_ReflectionCardBlueBag";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_ReflectionCardBlueBag.prefab";

		public UIStateBinder u_ComShowStatus { get; private set; }

		public UIAnimationAdapter u_ComItem_ReflectionCardBlueBagUIAnimationAdapter { get; private set; }

		public RectTransform u_ComNode_ReflectionCardRectTransform { get; private set; }

		public UIButton u_ComPanel_AddCardUIButton { get; private set; }

		public RectTransform u_ComCostRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_CostTextMeshProUGUI { get; private set; }

		public RectTransform u_ComBg_BottomRectTransform { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_ReflectionCardBlueBagBase)(this)).u_ComShowStatus = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComShowStatus")));
			((Item_ReflectionCardBlueBagBase)(this)).u_ComItem_ReflectionCardBlueBagUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_ReflectionCardBlueBagUIAnimationAdapter")));
			((Item_ReflectionCardBlueBagBase)(this)).u_ComNode_ReflectionCardRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_ReflectionCardRectTransform")));
			((Item_ReflectionCardBlueBagBase)(this)).u_ComPanel_AddCardUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComPanel_AddCardUIButton")));
			((Item_ReflectionCardBlueBagBase)(this)).u_ComCostRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCostRectTransform")));
			((Item_ReflectionCardBlueBagBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((Item_ReflectionCardBlueBagBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((Item_ReflectionCardBlueBagBase)(this)).u_ComTxt_CostTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_CostTextMeshProUGUI")));
			((Item_ReflectionCardBlueBagBase)(this)).u_ComBg_BottomRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBg_BottomRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateShowStatus(EShowStatus stateEnum)
		{
			((UIStateBinder)(((Item_ReflectionCardBlueBagBase)(this)).u_ComShowStatus)).ApplyState(((int)stateEnum));
		}
	}
}
