namespace VGame.YIUI.Common
{
	public abstract class Item_ExpCard_OriginBase : BaseComponent
	{
		public enum EShadow
		{
			NoShadow,
			Shadow
		}

		public enum E_TypeColor
		{
			White,
			Green,
			Blue,
			Purple,
			Yellow
		}

		public enum EIconStyle
		{
			Block,
			Dodge,
			Focus,
			Crush
		}

		public const string PkgName = "Common";

		public const string ResName = "Item_ExpCard_Origin";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_ExpCard_Origin.prefab";

		public UIAnimationAdapter u_ComItem_ExpCard_OriginUIAnimationAdapter { get; private set; }

		public UIStateBinder u_ComShadow { get; private set; }

		public Image u_ComPic_IconImage { get; private set; }

		public UIStateBinder u_ComImg_ItemRankUIStateBinder { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public UIStateBinder u_ComItem_RefCardIcon_1UIStateBinder { get; private set; }

		public YIUIPrefabSlot u_ComSlot_ExpCard_Comp_1YIUIPrefabSlot { get; private set; }

		public UIPointerEventCapture u_ComClickableUIPointerEventCapture { get; private set; }

		public RectTransform u_ComLockRectTransform { get; private set; }

		public UIAnimationAdapter u_ComItem_CommonLockUIAnimationAdapter { get; private set; }

		public UIEventP0 u_EventSelect { get; private set; }

		protected UIEventHandleP0 u_EventSelectHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_ExpCard_OriginBase)(this)).u_ComItem_ExpCard_OriginUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_ExpCard_OriginUIAnimationAdapter")));
			((Item_ExpCard_OriginBase)(this)).u_ComShadow = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComShadow")));
			((Item_ExpCard_OriginBase)(this)).u_ComPic_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComPic_IconImage")));
			((Item_ExpCard_OriginBase)(this)).u_ComImg_ItemRankUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComImg_ItemRankUIStateBinder")));
			((Item_ExpCard_OriginBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((Item_ExpCard_OriginBase)(this)).u_ComItem_RefCardIcon_1UIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_RefCardIcon_1UIStateBinder")));
			((Item_ExpCard_OriginBase)(this)).u_ComSlot_ExpCard_Comp_1YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_ExpCard_Comp_1YIUIPrefabSlot")));
			((Item_ExpCard_OriginBase)(this)).u_ComClickableUIPointerEventCapture = (UIPointerEventCapture)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIPointerEventCapture>((string)("u_ComClickableUIPointerEventCapture")));
			((Item_ExpCard_OriginBase)(this)).u_ComLockRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLockRectTransform")));
			((Item_ExpCard_OriginBase)(this)).u_ComItem_CommonLockUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_CommonLockUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[1];
			array[0] = ((Item_ExpCard_OriginBase)(this)).u_ComItem_CommonLockUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((Item_ExpCard_OriginBase)(this)).u_EventSelect = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventSelect")));
			((Item_ExpCard_OriginBase)(this)).u_EventSelectHandle = (UIEventHandleP0)(((UIEventP0)(((Item_ExpCard_OriginBase)(this)).u_EventSelect)).Add((UIEventDelegate)(new UIEventDelegate(OnEventSelectAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_ExpCard_OriginBase)(this)).u_EventSelect)).Remove((UIEventHandleP0)(((Item_ExpCard_OriginBase)(this)).u_EventSelectHandle));
		}

		protected virtual void OnEventSelectAction()
		{
		}

		public virtual void ApplyStateShadow(EShadow stateEnum)
		{
			((UIStateBinder)(((Item_ExpCard_OriginBase)(this)).u_ComShadow)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyState_TypeColor(E_TypeColor stateEnum)
		{
			((UIStateBinder)(((Item_ExpCard_OriginBase)(this)).u_ComImg_ItemRankUIStateBinder)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateIconStyle(EIconStyle stateEnum)
		{
			((UIStateBinder)(((Item_ExpCard_OriginBase)(this)).u_ComItem_RefCardIcon_1UIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
