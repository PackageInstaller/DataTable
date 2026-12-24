namespace VGame.YIUI.MyIdol
{
	public abstract class MyIdolPlayerViewBase : BaseView
	{
		public enum ESwitchIcon
		{
			Play,
			Mute
		}

		public const string PkgName = "MyIdol";

		public const string ResName = "MyIdolPlayerView";

		public const string ResLoadPath = "VGameUI/MyIdol/Prefabs/MyIdolPlayerView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)(0);

		public override EViewStackOption StackOption => (EViewStackOption)ExprUtility.Xor((-2097817526), (-2097817525));

		public override EUICategory Category => (EUICategory)(0);

		public RectTransform u_ComPlayerRectTransform { get; private set; }

		public RectTransform u_ComImg_IconRectTransform { get; private set; }

		public UIButton u_ComImg_IconUIButton { get; private set; }

		public TextMeshProUGUI u_ComPlayerNameTexTextMeshProUGUI_1 { get; private set; }

		public TextMeshProUGUI u_ComPlayerNameTexTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_Deco_1TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComPlayerLevelText { get; private set; }

		public UnityEngine.UI.Slider u_ComPlayerExperienceSlider { get; private set; }

		public RectTransform u_ComIdolMedalIconRectTransform { get; private set; }

		public Image u_ComIdolMedalIconImage { get; private set; }

		public RectTransform u_ComNoneIdolMedalIconRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_ExperienceTextMeshProUGUI { get; private set; }

		public RectTransform u_ComRoomRectTransform { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComLoopScrollVerticalLoopVerticalScrollRect { get; private set; }

		public UIStateBinder u_ComSwitchIcon { get; private set; }

		public RectTransform u_ComShowdolInfoRectTransform { get; private set; }

		public TextMeshProUGUI u_ComShowIdolNameTexTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComShowIdolDexTexTextMeshProUGUI { get; private set; }

		public RectTransform u_ComLastVideoBtnRectTransform { get; private set; }

		public RectTransform u_ComMaskRectTransform { get; private set; }

		public RectTransform u_ComNextVideoBtnRectTransform { get; private set; }

		public RectTransform u_ComMaskRectTransform_1 { get; private set; }

		public RectTransform u_ComNoMyIdolRectTransform { get; private set; }

		public TextMeshProUGUI u_ComNoMyIdolTipsTextMeshProUGUI { get; private set; }

		public RectTransform u_ComBot_TipsRectTransform { get; private set; }

		public RectTransform u_ComMyIdolStandingRectTransform { get; private set; }

		public RectTransform u_ComMyIdolSketchImg_silhouetteRectTransform { get; private set; }

		public RawImage u_ComMyIdolSketchImg_silhouetteRawImage { get; private set; }

		public RectTransform u_ComMyIdolShadowRectTransform { get; private set; }

		public RawImage u_ComMyIdolShadowRawImage { get; private set; }

		public RawImage u_ComMyIdolSketchImgRawImage { get; private set; }

		public RectTransform u_ComVotingTicketBtnRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		public RectTransform u_ComTips_ProgressRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI_1 { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public UnityEngine.UI.Slider u_ComSlider_ProgressSlider { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI_1 { get; private set; }

		public TextMeshProUGUI u_ComTxt_TimeTextMeshProUGUI { get; private set; }

		public UIButton u_ComBtn_SetupUIButton { get; private set; }

		public MyIdolAvatarItem u_UIMyIdolAvatarItem { get; private set; }

		public MyIdolAvatarItem u_UIMyIdolAvatarItem_1 { get; private set; }

		public MyIdolAvatarItem u_UIMyIdolAvatarItem_2 { get; private set; }

		public MyIdolAvatarItem u_UIMyIdolAvatarItem_3 { get; private set; }

		public List<MyIdolAvatarItem> MyIdolAvatarItemList { get; private set; }

		public UIEventP0 u_EventClickMuteBtn { get; private set; }

		protected UIEventHandleP0 u_EventClickMuteBtnHandle { get; private set; }

		public UIEventP0 u_EventClickLastVideoBtn { get; private set; }

		protected UIEventHandleP0 u_EventClickLastVideoBtnHandle { get; private set; }

		public UIEventP0 u_EventClickNextVideoBtn { get; private set; }

		protected UIEventHandleP0 u_EventClickNextVideoBtnHandle { get; private set; }

		public UIEventP0 u_EventClickFansMedal { get; private set; }

		protected UIEventHandleP0 u_EventClickFansMedalHandle { get; private set; }

		public UIEventP0 u_EventClickGiveSupportLatter { get; private set; }

		protected UIEventHandleP0 u_EventClickGiveSupportLatterHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((MyIdolPlayerViewBase)(this)).u_ComPlayerRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPlayerRectTransform")));
			((MyIdolPlayerViewBase)(this)).u_ComImg_IconRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_IconRectTransform")));
			((MyIdolPlayerViewBase)(this)).u_ComImg_IconUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComImg_IconUIButton")));
			((MyIdolPlayerViewBase)(this)).u_ComPlayerNameTexTextMeshProUGUI_1 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComPlayerNameTexTextMeshProUGUI_1")));
			((MyIdolPlayerViewBase)(this)).u_ComPlayerNameTexTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComPlayerNameTexTextMeshProUGUI")));
			((MyIdolPlayerViewBase)(this)).u_ComTxt_Deco_1TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Deco_1TextMeshProUGUI")));
			((MyIdolPlayerViewBase)(this)).u_ComPlayerLevelText = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComPlayerLevelText")));
			((MyIdolPlayerViewBase)(this)).u_ComPlayerExperienceSlider = (UnityEngine.UI.Slider)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.Slider>((string)("u_ComPlayerExperienceSlider")));
			((MyIdolPlayerViewBase)(this)).u_ComIdolMedalIconRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComIdolMedalIconRectTransform")));
			((MyIdolPlayerViewBase)(this)).u_ComIdolMedalIconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComIdolMedalIconImage")));
			((MyIdolPlayerViewBase)(this)).u_ComNoneIdolMedalIconRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNoneIdolMedalIconRectTransform")));
			((MyIdolPlayerViewBase)(this)).u_ComTxt_ExperienceTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ExperienceTextMeshProUGUI")));
			((MyIdolPlayerViewBase)(this)).u_ComRoomRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRoomRectTransform")));
			((MyIdolPlayerViewBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComLoopScrollVerticalLoopVerticalScrollRect")));
			((MyIdolPlayerViewBase)(this)).u_ComSwitchIcon = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComSwitchIcon")));
			((MyIdolPlayerViewBase)(this)).u_ComShowdolInfoRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComShowdolInfoRectTransform")));
			((MyIdolPlayerViewBase)(this)).u_ComShowIdolNameTexTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComShowIdolNameTexTextMeshProUGUI")));
			((MyIdolPlayerViewBase)(this)).u_ComShowIdolDexTexTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComShowIdolDexTexTextMeshProUGUI")));
			((MyIdolPlayerViewBase)(this)).u_ComLastVideoBtnRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLastVideoBtnRectTransform")));
			((MyIdolPlayerViewBase)(this)).u_ComMaskRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComMaskRectTransform")));
			((MyIdolPlayerViewBase)(this)).u_ComNextVideoBtnRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNextVideoBtnRectTransform")));
			((MyIdolPlayerViewBase)(this)).u_ComMaskRectTransform_1 = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComMaskRectTransform_1")));
			((MyIdolPlayerViewBase)(this)).u_ComNoMyIdolRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNoMyIdolRectTransform")));
			((MyIdolPlayerViewBase)(this)).u_ComNoMyIdolTipsTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComNoMyIdolTipsTextMeshProUGUI")));
			((MyIdolPlayerViewBase)(this)).u_ComBot_TipsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBot_TipsRectTransform")));
			((MyIdolPlayerViewBase)(this)).u_ComMyIdolStandingRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComMyIdolStandingRectTransform")));
			((MyIdolPlayerViewBase)(this)).u_ComMyIdolSketchImg_silhouetteRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComMyIdolSketchImg_silhouetteRectTransform")));
			((MyIdolPlayerViewBase)(this)).u_ComMyIdolSketchImg_silhouetteRawImage = (RawImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RawImage>((string)("u_ComMyIdolSketchImg_silhouetteRawImage")));
			((MyIdolPlayerViewBase)(this)).u_ComMyIdolShadowRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComMyIdolShadowRectTransform")));
			((MyIdolPlayerViewBase)(this)).u_ComMyIdolShadowRawImage = (RawImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RawImage>((string)("u_ComMyIdolShadowRawImage")));
			((MyIdolPlayerViewBase)(this)).u_ComMyIdolSketchImgRawImage = (RawImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RawImage>((string)("u_ComMyIdolSketchImgRawImage")));
			((MyIdolPlayerViewBase)(this)).u_ComVotingTicketBtnRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComVotingTicketBtnRectTransform")));
			((MyIdolPlayerViewBase)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((MyIdolPlayerViewBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((MyIdolPlayerViewBase)(this)).u_ComTips_ProgressRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTips_ProgressRectTransform")));
			((MyIdolPlayerViewBase)(this)).u_ComTxt_TitleTextMeshProUGUI_1 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI_1")));
			((MyIdolPlayerViewBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((MyIdolPlayerViewBase)(this)).u_ComSlider_ProgressSlider = (UnityEngine.UI.Slider)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.Slider>((string)("u_ComSlider_ProgressSlider")));
			((MyIdolPlayerViewBase)(this)).u_ComTxt_NumTextMeshProUGUI_1 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI_1")));
			((MyIdolPlayerViewBase)(this)).u_ComTxt_TimeTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TimeTextMeshProUGUI")));
			((MyIdolPlayerViewBase)(this)).u_ComBtn_SetupUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_SetupUIButton")));
			((MyIdolPlayerViewBase)(this)).u_EventClickMuteBtn = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickMuteBtn")));
			((MyIdolPlayerViewBase)(this)).u_EventClickMuteBtnHandle = (UIEventHandleP0)(((UIEventP0)(((MyIdolPlayerViewBase)(this)).u_EventClickMuteBtn)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickMuteBtnAction))));
			((MyIdolPlayerViewBase)(this)).u_EventClickLastVideoBtn = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickLastVideoBtn")));
			((MyIdolPlayerViewBase)(this)).u_EventClickLastVideoBtnHandle = (UIEventHandleP0)(((UIEventP0)(((MyIdolPlayerViewBase)(this)).u_EventClickLastVideoBtn)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickLastVideoBtnAction))));
			((MyIdolPlayerViewBase)(this)).u_EventClickNextVideoBtn = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickNextVideoBtn")));
			((MyIdolPlayerViewBase)(this)).u_EventClickNextVideoBtnHandle = (UIEventHandleP0)(((UIEventP0)(((MyIdolPlayerViewBase)(this)).u_EventClickNextVideoBtn)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickNextVideoBtnAction))));
			((MyIdolPlayerViewBase)(this)).u_EventClickFansMedal = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickFansMedal")));
			((MyIdolPlayerViewBase)(this)).u_EventClickFansMedalHandle = (UIEventHandleP0)(((UIEventP0)(((MyIdolPlayerViewBase)(this)).u_EventClickFansMedal)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickFansMedalAction))));
			((MyIdolPlayerViewBase)(this)).u_EventClickGiveSupportLatter = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickGiveSupportLatter")));
			((MyIdolPlayerViewBase)(this)).u_EventClickGiveSupportLatterHandle = (UIEventHandleP0)(((UIEventP0)(((MyIdolPlayerViewBase)(this)).u_EventClickGiveSupportLatter)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickGiveSupportLatterAction))));
			((MyIdolPlayerViewBase)(this)).u_UIMyIdolAvatarItem = (MyIdolAvatarItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<MyIdolAvatarItem>((string)("MyIdolAvatarItem")));
			((MyIdolPlayerViewBase)(this)).u_UIMyIdolAvatarItem_1 = (MyIdolAvatarItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<MyIdolAvatarItem>((string)("MyIdolAvatarItem_1")));
			((MyIdolPlayerViewBase)(this)).u_UIMyIdolAvatarItem_2 = (MyIdolAvatarItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<MyIdolAvatarItem>((string)("MyIdolAvatarItem_2")));
			((MyIdolPlayerViewBase)(this)).u_UIMyIdolAvatarItem_3 = (MyIdolAvatarItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<MyIdolAvatarItem>((string)("MyIdolAvatarItem_3")));
			((MyIdolPlayerViewBase)(this)).MyIdolAvatarItemList = (List<MyIdolAvatarItem>)(new List<MyIdolAvatarItem>(ExprUtility.Add((2018297415), (-2018297411)))
			{
				((MyIdolPlayerViewBase)(this)).u_UIMyIdolAvatarItem,
				((MyIdolPlayerViewBase)(this)).u_UIMyIdolAvatarItem_1,
				((MyIdolPlayerViewBase)(this)).u_UIMyIdolAvatarItem_2,
				((MyIdolPlayerViewBase)(this)).u_UIMyIdolAvatarItem_3
			});
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((MyIdolPlayerViewBase)(this)).u_EventClickMuteBtn)).Remove((UIEventHandleP0)(((MyIdolPlayerViewBase)(this)).u_EventClickMuteBtnHandle));
			((UIEventP0)(((MyIdolPlayerViewBase)(this)).u_EventClickLastVideoBtn)).Remove((UIEventHandleP0)(((MyIdolPlayerViewBase)(this)).u_EventClickLastVideoBtnHandle));
			((UIEventP0)(((MyIdolPlayerViewBase)(this)).u_EventClickNextVideoBtn)).Remove((UIEventHandleP0)(((MyIdolPlayerViewBase)(this)).u_EventClickNextVideoBtnHandle));
			((UIEventP0)(((MyIdolPlayerViewBase)(this)).u_EventClickFansMedal)).Remove((UIEventHandleP0)(((MyIdolPlayerViewBase)(this)).u_EventClickFansMedalHandle));
		}

		protected virtual void OnEventClickMuteBtnAction()
		{
		}

		protected virtual void OnEventClickLastVideoBtnAction()
		{
		}

		protected virtual void OnEventClickNextVideoBtnAction()
		{
		}

		protected virtual void OnEventClickFansMedalAction()
		{
		}

		protected virtual void OnEventClickGiveSupportLatterAction()
		{
		}

		public virtual void ApplyStateSwitchIcon(ESwitchIcon stateEnum)
		{
			((UIStateBinder)(((MyIdolPlayerViewBase)(this)).u_ComSwitchIcon)).ApplyState(((int)stateEnum));
		}
	}
}
