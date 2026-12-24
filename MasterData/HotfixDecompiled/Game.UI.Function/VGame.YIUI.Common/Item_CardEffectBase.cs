namespace VGame.YIUI.Common
{
	public abstract class Item_CardEffectBase : BaseComponent
	{
		public enum EUpEffectState
		{
			Normal,
			Lock
		}

		public enum EIconStyle
		{
			green,
			blue,
			purple,
			orange,
			White
		}

		public const string PkgName = "Common";

		public const string ResName = "Item_CardEffect";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_CardEffect.prefab";

		public UIStateBinder u_ComUpEffectState { get; private set; }

		public UIAnimationAdapter u_ComItem_CardEffectUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_EffectContentTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_UpValueTextMeshProUGUI { get; private set; }

		public UIStateBinder u_ComIconStyle { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		public RectTransform u_ComUnlockRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_LabelTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_CardEffectBase)(this)).u_ComUpEffectState = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComUpEffectState")));
			((Item_CardEffectBase)(this)).u_ComItem_CardEffectUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_CardEffectUIAnimationAdapter")));
			((Item_CardEffectBase)(this)).u_ComTxt_EffectContentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_EffectContentTextMeshProUGUI")));
			((Item_CardEffectBase)(this)).u_ComTxt_UpValueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_UpValueTextMeshProUGUI")));
			((Item_CardEffectBase)(this)).u_ComIconStyle = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIconStyle")));
			((Item_CardEffectBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((Item_CardEffectBase)(this)).u_ComUnlockRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComUnlockRectTransform")));
			((Item_CardEffectBase)(this)).u_ComTxt_LabelTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_LabelTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateUpEffectState(EUpEffectState stateEnum)
		{
			((UIStateBinder)(((Item_CardEffectBase)(this)).u_ComUpEffectState)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateIconStyle(EIconStyle stateEnum)
		{
			((UIStateBinder)(((Item_CardEffectBase)(this)).u_ComIconStyle)).ApplyState(((int)stateEnum));
		}
	}
}
