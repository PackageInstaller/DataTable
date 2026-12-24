namespace VGame.YIUI.Common
{
	public abstract class Item_SkillCard_1Base : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_SkillCard_1";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_SkillCard_1.prefab";

		public Image u_ComBg_AddImage { get; private set; }

		public Image u_ComBg_CardImage { get; private set; }

		public PressBtn u_ComPressBtnPressBtn { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		public Image u_ComImg_SelectFrameImage { get; private set; }

		public Image u_ComLockedImage { get; private set; }

		public RectTransform u_ComImg_SelectFrameRectTransform { get; private set; }

		public UIStateBinder u_ComState { get; private set; }

		public TextMeshProUGUI u_ComTxtLevelTextMeshProUGUI { get; private set; }

		public UIStateBinder u_ComState_1 { get; private set; }

		public UIEventP0 u_EventClick { get; private set; }

		protected UIEventHandleP0 u_EventClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_SkillCard_1Base)(this)).u_ComBg_AddImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBg_AddImage")));
			((Item_SkillCard_1Base)(this)).u_ComBg_CardImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBg_CardImage")));
			((Item_SkillCard_1Base)(this)).u_ComPressBtnPressBtn = (PressBtn)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<PressBtn>((string)("u_ComPressBtnPressBtn")));
			((Item_SkillCard_1Base)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((Item_SkillCard_1Base)(this)).u_ComImg_SelectFrameImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_SelectFrameImage")));
			((Item_SkillCard_1Base)(this)).u_ComLockedImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComLockedImage")));
			((Item_SkillCard_1Base)(this)).u_ComImg_SelectFrameRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_SelectFrameRectTransform")));
			((Item_SkillCard_1Base)(this)).u_ComState = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComState")));
			((Item_SkillCard_1Base)(this)).u_ComTxtLevelTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxtLevelTextMeshProUGUI")));
			((Item_SkillCard_1Base)(this)).u_ComState_1 = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComState_1")));
			((Item_SkillCard_1Base)(this)).u_EventClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClick")));
			((Item_SkillCard_1Base)(this)).u_EventClickHandle = (UIEventHandleP0)(((UIEventP0)(((Item_SkillCard_1Base)(this)).u_EventClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_SkillCard_1Base)(this)).u_EventClick)).Remove((UIEventHandleP0)(((Item_SkillCard_1Base)(this)).u_EventClickHandle));
		}

		protected virtual void OnEventClickAction()
		{
		}
	}
}
