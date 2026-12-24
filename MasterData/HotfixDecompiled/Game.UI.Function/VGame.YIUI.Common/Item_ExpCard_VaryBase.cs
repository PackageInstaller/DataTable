namespace VGame.YIUI.Common
{
	public abstract class Item_ExpCard_VaryBase : BaseComponent
	{
		public enum ETypeColor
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

		public const string ResName = "Item_ExpCard_Vary";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_ExpCard_Vary.prefab";

		public UIStateBinder u_ComItem_ExpCard_VaryUIStateBinder { get; private set; }

		public Image u_ComPic_IconImage { get; private set; }

		public UIStateBinder u_ComItem_RefCardIconUIStateBinder { get; private set; }

		public TextMeshProUGUI u_ComTxt_CardLevelTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_CardNameTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComText_PtTextMeshProUGUI { get; private set; }

		public YIUIButton u_ComClickableYIUIButton { get; private set; }

		public UIEventP0 u_EventClick { get; private set; }

		protected UIEventHandleP0 u_EventClickHandle { get; private set; }

		public UIEventP0 u_EventPress { get; private set; }

		protected UIEventHandleP0 u_EventPressHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_ExpCard_VaryBase)(this)).u_ComItem_ExpCard_VaryUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_ExpCard_VaryUIStateBinder")));
			((Item_ExpCard_VaryBase)(this)).u_ComPic_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComPic_IconImage")));
			((Item_ExpCard_VaryBase)(this)).u_ComItem_RefCardIconUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_RefCardIconUIStateBinder")));
			((Item_ExpCard_VaryBase)(this)).u_ComTxt_CardLevelTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_CardLevelTextMeshProUGUI")));
			((Item_ExpCard_VaryBase)(this)).u_ComTxt_CardNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_CardNameTextMeshProUGUI")));
			((Item_ExpCard_VaryBase)(this)).u_ComText_PtTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_PtTextMeshProUGUI")));
			((Item_ExpCard_VaryBase)(this)).u_ComClickableYIUIButton = (YIUIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIButton>((string)("u_ComClickableYIUIButton")));
			((Item_ExpCard_VaryBase)(this)).u_EventClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClick")));
			((Item_ExpCard_VaryBase)(this)).u_EventClickHandle = (UIEventHandleP0)(((UIEventP0)(((Item_ExpCard_VaryBase)(this)).u_EventClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickAction))));
			((Item_ExpCard_VaryBase)(this)).u_EventPress = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventPress")));
			((Item_ExpCard_VaryBase)(this)).u_EventPressHandle = (UIEventHandleP0)(((UIEventP0)(((Item_ExpCard_VaryBase)(this)).u_EventPress)).Add((UIEventDelegate)(new UIEventDelegate(OnEventPressAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_ExpCard_VaryBase)(this)).u_EventClick)).Remove((UIEventHandleP0)(((Item_ExpCard_VaryBase)(this)).u_EventClickHandle));
			((UIEventP0)(((Item_ExpCard_VaryBase)(this)).u_EventPress)).Remove((UIEventHandleP0)(((Item_ExpCard_VaryBase)(this)).u_EventPressHandle));
		}

		protected virtual void OnEventClickAction()
		{
		}

		protected virtual void OnEventPressAction()
		{
		}

		public virtual void ApplyStateTypeColor(ETypeColor stateEnum)
		{
			((UIStateBinder)(((Item_ExpCard_VaryBase)(this)).u_ComItem_ExpCard_VaryUIStateBinder)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateIconStyle(EIconStyle stateEnum)
		{
			((UIStateBinder)(((Item_ExpCard_VaryBase)(this)).u_ComItem_RefCardIconUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
