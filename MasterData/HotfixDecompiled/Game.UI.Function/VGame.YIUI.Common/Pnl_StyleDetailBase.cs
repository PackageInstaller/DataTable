namespace VGame.YIUI.Common
{
	public abstract class Pnl_StyleDetailBase : BaseComponent
	{
		public enum EHasBtn
		{
			HaveBtn,
			NoBtn
		}

		public enum EColor
		{
			Blue,
			Purple,
			Green
		}

		public enum EPos
		{
			Right,
			Left
		}

		public const string PkgName = "Common";

		public const string ResName = "Pnl_StyleDetail";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Pnl_StyleDetail.prefab";

		public RectTransform u_ComPnl_StyleDetailRectTransform { get; private set; }

		public Animator u_ComPnl_StyleDetailAnimator { get; private set; }

		public UIStateBinder u_ComHasBtn { get; private set; }

		public UIStateBinder u_ComColor { get; private set; }

		public UIStateBinder u_ComPos { get; private set; }

		public RectTransform u_ComLayoutRectTransform { get; private set; }

		public RectTransform u_ComImg_TitleBgRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_DemoTitleTextMeshProUGUI { get; private set; }

		public RectTransform u_ComVideoContentRectTransform { get; private set; }

		public CriVideoPanel u_ComCriVideoPanelCriVideoPanel { get; private set; }

		public TextMeshProUGUI u_ComTxt_DescriptionTitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_LevelunlockTextMeshProUGUI { get; private set; }

		public ScrollRect u_ComScrollRectScrollRectScrollRect { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public UIButton u_ComBtn_CloseUIButton { get; private set; }

		public Item_StyleTxtContent u_UIItem_StyleTxtContent { get; private set; }

		public Btn_Battle_CommonBig u_UIBtn_Battle_CommonBig { get; private set; }

		public UIEventP0 u_EventClose { get; private set; }

		protected UIEventHandleP0 u_EventCloseHandle { get; private set; }

		public UIEventP0 u_EventSkillDetails { get; private set; }

		protected UIEventHandleP0 u_EventSkillDetailsHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Pnl_StyleDetailBase)(this)).u_ComPnl_StyleDetailRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPnl_StyleDetailRectTransform")));
			((Pnl_StyleDetailBase)(this)).u_ComPnl_StyleDetailAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComPnl_StyleDetailAnimator")));
			((Pnl_StyleDetailBase)(this)).u_ComHasBtn = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComHasBtn")));
			((Pnl_StyleDetailBase)(this)).u_ComColor = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComColor")));
			((Pnl_StyleDetailBase)(this)).u_ComPos = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComPos")));
			((Pnl_StyleDetailBase)(this)).u_ComLayoutRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLayoutRectTransform")));
			((Pnl_StyleDetailBase)(this)).u_ComImg_TitleBgRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_TitleBgRectTransform")));
			((Pnl_StyleDetailBase)(this)).u_ComTxt_DemoTitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_DemoTitleTextMeshProUGUI")));
			((Pnl_StyleDetailBase)(this)).u_ComVideoContentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComVideoContentRectTransform")));
			((Pnl_StyleDetailBase)(this)).u_ComCriVideoPanelCriVideoPanel = (CriVideoPanel)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CriVideoPanel>((string)("u_ComCriVideoPanelCriVideoPanel")));
			((Pnl_StyleDetailBase)(this)).u_ComTxt_DescriptionTitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_DescriptionTitleTextMeshProUGUI")));
			((Pnl_StyleDetailBase)(this)).u_ComTxt_LevelunlockTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_LevelunlockTextMeshProUGUI")));
			((Pnl_StyleDetailBase)(this)).u_ComScrollRectScrollRectScrollRect = (ScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<ScrollRect>((string)("u_ComScrollRectScrollRectScrollRect")));
			((Pnl_StyleDetailBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((Pnl_StyleDetailBase)(this)).u_ComBtn_CloseUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_CloseUIButton")));
			((Pnl_StyleDetailBase)(this)).u_EventClose = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClose")));
			((Pnl_StyleDetailBase)(this)).u_EventCloseHandle = (UIEventHandleP0)(((UIEventP0)(((Pnl_StyleDetailBase)(this)).u_EventClose)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCloseAction))));
			((Pnl_StyleDetailBase)(this)).u_EventSkillDetails = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventSkillDetails")));
			((Pnl_StyleDetailBase)(this)).u_EventSkillDetailsHandle = (UIEventHandleP0)(((UIEventP0)(((Pnl_StyleDetailBase)(this)).u_EventSkillDetails)).Add((UIEventDelegate)(new UIEventDelegate(OnEventSkillDetailsAction))));
			((Pnl_StyleDetailBase)(this)).u_UIItem_StyleTxtContent = (Item_StyleTxtContent)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_StyleTxtContent>((string)("Item_StyleTxtContent")));
			((Pnl_StyleDetailBase)(this)).u_UIBtn_Battle_CommonBig = (Btn_Battle_CommonBig)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Battle_CommonBig>((string)("Btn_Battle_CommonBig")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Pnl_StyleDetailBase)(this)).u_EventClose)).Remove((UIEventHandleP0)(((Pnl_StyleDetailBase)(this)).u_EventCloseHandle));
			((UIEventP0)(((Pnl_StyleDetailBase)(this)).u_EventSkillDetails)).Remove((UIEventHandleP0)(((Pnl_StyleDetailBase)(this)).u_EventSkillDetailsHandle));
		}

		protected virtual void OnEventCloseAction()
		{
		}

		protected virtual void OnEventSkillDetailsAction()
		{
		}

		public virtual void ApplyStateHasBtn(EHasBtn stateEnum)
		{
			((UIStateBinder)(((Pnl_StyleDetailBase)(this)).u_ComHasBtn)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateColor(EColor stateEnum)
		{
			((UIStateBinder)(((Pnl_StyleDetailBase)(this)).u_ComColor)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStatePos(EPos stateEnum)
		{
			((UIStateBinder)(((Pnl_StyleDetailBase)(this)).u_ComPos)).ApplyState(((int)stateEnum));
		}
	}
}
