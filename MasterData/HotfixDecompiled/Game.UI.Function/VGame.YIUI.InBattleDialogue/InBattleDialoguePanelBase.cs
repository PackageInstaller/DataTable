namespace VGame.YIUI.InBattleDialogue
{
	public abstract class InBattleDialoguePanelBase : BasePanel
	{
		public const string PkgName = "InBattleDialogue";

		public const string ResName = "InBattleDialoguePanel";

		public const string ResLoadPath = "VGameUI/InBattleDialogue/Prefabs/InBattleDialoguePanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(0);

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 11;

		public RectTransform u_ComCallingBtnRectTransform { get; private set; }

		public RectTransform u_ComMiddleAreaRectTransform { get; private set; }

		public TextMeshProUGUI u_ComMessageTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComNameTextMeshProUGUI { get; private set; }

		public UIButton u_ComCallingBtnButton { get; private set; }

		public RectTransform u_ComSP_WAITINGRectTransform { get; private set; }

		public UIDOTweenEx u_ComCallingBtnUIDOTweenEx { get; private set; }

		public UIDOTweenEx u_ComSP_WAITINGUIDOTweenEx { get; private set; }

		public UIDOTweenEx u_ComMiddleAreaUIDOTweenEx { get; private set; }

		public UIButton u_ComClickButton { get; private set; }

		public UIButton u_ComClickSkipButton { get; private set; }

		public RectTransform u_ComOptionsRectTransform { get; private set; }

		public UIButton u_ComButtonButton { get; private set; }

		public RectTransform u_ComArrowRectTransform { get; private set; }

		public UIDOTweenEx u_ComEnemyAreaUIDOTweenEx { get; private set; }

		public RectTransform u_ComEnemyAreaRectTransform { get; private set; }

		public RectTransform u_ComTeam_1RectTransform { get; private set; }

		public RectTransform u_ComTeam_2RectTransform { get; private set; }

		public RectTransform u_ComTeam_3RectTransform { get; private set; }

		public RectTransform u_ComEnemy_1RectTransform { get; private set; }

		public RectTransform u_ComEnemy_2RectTransform { get; private set; }

		public RectTransform u_ComEnemy_3RectTransform { get; private set; }

		public UI3DDisplay u_ComTeam_1_ModelUI3DDisplay { get; private set; }

		public UI3DDisplay u_ComTeam_2_ModelUI3DDisplay { get; private set; }

		public UI3DDisplay u_ComTeam_3_ModelUI3DDisplay { get; private set; }

		public UI3DDisplay u_ComSP_Waiting_ModelUI3DDisplay { get; private set; }

		public UI3DDisplay u_ComEnemy_3_ModelUI3DDisplay { get; private set; }

		public UI3DDisplay u_ComEnemy_2_ModelUI3DDisplay { get; private set; }

		public UI3DDisplay u_ComEnemy_1_ModelUI3DDisplay { get; private set; }

		public Image u_ComSliderTeam_1Image { get; private set; }

		public Image u_ComSliderTeam_2Image { get; private set; }

		public Image u_ComSliderTeam_3Image { get; private set; }

		public Camera u_ComUI3DCameraTeam_3Camera { get; private set; }

		public Camera u_ComUI3DCameraTeam_1Camera { get; private set; }

		public Camera u_ComUI3DCameraTeam_2Camera { get; private set; }

		public RectTransform u_ComBtn_SpeakerRectTransform { get; private set; }

		public RectTransform u_ComTeam_1_speakRectTransform { get; private set; }

		public RectTransform u_ComTeam_2_not_speakRectTransform { get; private set; }

		public RectTransform u_ComTeam_3_speakRectTransform { get; private set; }

		public Animator u_ComUI_InBattleDialoguePanelAnimator { get; private set; }

		public UIButton u_ComBtn_SpeakerUIButton { get; private set; }

		public UIEventP0 u_EventOnCallingBtnClick { get; private set; }

		protected UIEventHandleP0 u_EventOnCallingBtnClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((InBattleDialoguePanelBase)(this)).u_ComCallingBtnRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCallingBtnRectTransform")));
			((InBattleDialoguePanelBase)(this)).u_ComMiddleAreaRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComMiddleAreaRectTransform")));
			((InBattleDialoguePanelBase)(this)).u_ComMessageTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComMessageTextMeshProUGUI")));
			((InBattleDialoguePanelBase)(this)).u_ComNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComNameTextMeshProUGUI")));
			((InBattleDialoguePanelBase)(this)).u_ComCallingBtnButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComCallingBtnButton")));
			((InBattleDialoguePanelBase)(this)).u_ComSP_WAITINGRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSP_WAITINGRectTransform")));
			((InBattleDialoguePanelBase)(this)).u_ComCallingBtnUIDOTweenEx = (UIDOTweenEx)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIDOTweenEx>((string)("u_ComCallingBtnUIDOTweenEx")));
			((InBattleDialoguePanelBase)(this)).u_ComSP_WAITINGUIDOTweenEx = (UIDOTweenEx)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIDOTweenEx>((string)("u_ComSP_WAITINGUIDOTweenEx")));
			((InBattleDialoguePanelBase)(this)).u_ComMiddleAreaUIDOTweenEx = (UIDOTweenEx)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIDOTweenEx>((string)("u_ComMiddleAreaUIDOTweenEx")));
			((InBattleDialoguePanelBase)(this)).u_ComClickButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComClickButton")));
			((InBattleDialoguePanelBase)(this)).u_ComClickSkipButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComClickSkipButton")));
			((InBattleDialoguePanelBase)(this)).u_ComOptionsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComOptionsRectTransform")));
			((InBattleDialoguePanelBase)(this)).u_ComButtonButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComButtonButton")));
			((InBattleDialoguePanelBase)(this)).u_ComArrowRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComArrowRectTransform")));
			((InBattleDialoguePanelBase)(this)).u_ComEnemyAreaUIDOTweenEx = (UIDOTweenEx)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIDOTweenEx>((string)("u_ComEnemyAreaUIDOTweenEx")));
			((InBattleDialoguePanelBase)(this)).u_ComEnemyAreaRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComEnemyAreaRectTransform")));
			((InBattleDialoguePanelBase)(this)).u_ComTeam_1RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTeam_1RectTransform")));
			((InBattleDialoguePanelBase)(this)).u_ComTeam_2RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTeam_2RectTransform")));
			((InBattleDialoguePanelBase)(this)).u_ComTeam_3RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTeam_3RectTransform")));
			((InBattleDialoguePanelBase)(this)).u_ComEnemy_1RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComEnemy_1RectTransform")));
			((InBattleDialoguePanelBase)(this)).u_ComEnemy_2RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComEnemy_2RectTransform")));
			((InBattleDialoguePanelBase)(this)).u_ComEnemy_3RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComEnemy_3RectTransform")));
			((InBattleDialoguePanelBase)(this)).u_ComTeam_1_ModelUI3DDisplay = (UI3DDisplay)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UI3DDisplay>((string)("u_ComTeam_1_ModelUI3DDisplay")));
			((InBattleDialoguePanelBase)(this)).u_ComTeam_2_ModelUI3DDisplay = (UI3DDisplay)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UI3DDisplay>((string)("u_ComTeam_2_ModelUI3DDisplay")));
			((InBattleDialoguePanelBase)(this)).u_ComTeam_3_ModelUI3DDisplay = (UI3DDisplay)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UI3DDisplay>((string)("u_ComTeam_3_ModelUI3DDisplay")));
			((InBattleDialoguePanelBase)(this)).u_ComSP_Waiting_ModelUI3DDisplay = (UI3DDisplay)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UI3DDisplay>((string)("u_ComSP_Waiting_ModelUI3DDisplay")));
			((InBattleDialoguePanelBase)(this)).u_ComEnemy_3_ModelUI3DDisplay = (UI3DDisplay)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UI3DDisplay>((string)("u_ComEnemy_3_ModelUI3DDisplay")));
			((InBattleDialoguePanelBase)(this)).u_ComEnemy_2_ModelUI3DDisplay = (UI3DDisplay)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UI3DDisplay>((string)("u_ComEnemy_2_ModelUI3DDisplay")));
			((InBattleDialoguePanelBase)(this)).u_ComEnemy_1_ModelUI3DDisplay = (UI3DDisplay)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UI3DDisplay>((string)("u_ComEnemy_1_ModelUI3DDisplay")));
			((InBattleDialoguePanelBase)(this)).u_ComSliderTeam_1Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComSliderTeam_1Image")));
			((InBattleDialoguePanelBase)(this)).u_ComSliderTeam_2Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComSliderTeam_2Image")));
			((InBattleDialoguePanelBase)(this)).u_ComSliderTeam_3Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComSliderTeam_3Image")));
			((InBattleDialoguePanelBase)(this)).u_ComUI3DCameraTeam_3Camera = (Camera)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Camera>((string)("u_ComUI3DCameraTeam_3Camera")));
			((InBattleDialoguePanelBase)(this)).u_ComUI3DCameraTeam_1Camera = (Camera)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Camera>((string)("u_ComUI3DCameraTeam_1Camera")));
			((InBattleDialoguePanelBase)(this)).u_ComUI3DCameraTeam_2Camera = (Camera)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Camera>((string)("u_ComUI3DCameraTeam_2Camera")));
			((InBattleDialoguePanelBase)(this)).u_ComBtn_SpeakerRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtn_SpeakerRectTransform")));
			((InBattleDialoguePanelBase)(this)).u_ComTeam_1_speakRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTeam_1_speakRectTransform")));
			((InBattleDialoguePanelBase)(this)).u_ComTeam_2_not_speakRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTeam_2_not_speakRectTransform")));
			((InBattleDialoguePanelBase)(this)).u_ComTeam_3_speakRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTeam_3_speakRectTransform")));
			((InBattleDialoguePanelBase)(this)).u_ComUI_InBattleDialoguePanelAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComUI_InBattleDialoguePanelAnimator")));
			((InBattleDialoguePanelBase)(this)).u_ComBtn_SpeakerUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_SpeakerUIButton")));
			((InBattleDialoguePanelBase)(this)).u_EventOnCallingBtnClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventOnCallingBtnClick")));
			((InBattleDialoguePanelBase)(this)).u_EventOnCallingBtnClickHandle = (UIEventHandleP0)(((UIEventP0)(((InBattleDialoguePanelBase)(this)).u_EventOnCallingBtnClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventOnCallingBtnClickAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((InBattleDialoguePanelBase)(this)).u_EventOnCallingBtnClick)).Remove((UIEventHandleP0)(((InBattleDialoguePanelBase)(this)).u_EventOnCallingBtnClickHandle));
		}

		protected virtual void OnEventOnCallingBtnClickAction()
		{
		}
	}
}
