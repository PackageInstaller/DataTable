namespace VGame.YIUI.SideHud
{
	public abstract class SideHudPanelBase : BasePanel
	{
		public const string PkgName = "SideHud";

		public const string ResName = "SideHudPanel";

		public const string ResLoadPath = "VGameUI/SideHud/Prefabs/SideHudPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(1);

		public override EPanelLayer Layer => (EPanelLayer)(4);

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 10;

		public RectTransform u_ComRT_BlockRectTransform { get; private set; }

		public UIButton u_ComBtn_PauseButton { get; private set; }

		public Image u_ComPic_Times_BG_1Image { get; private set; }

		public Image u_ComPic_Times_BG_2Image { get; private set; }

		public Image u_ComPic_Times_BG_3Image { get; private set; }

		public RectTransform u_ComUI_SideHudRectTransform { get; private set; }

		public Animator u_ComUI_SideHudAnimator { get; private set; }

		public Animator u_ComPauseRootAnimator { get; private set; }

		public TextMeshProUGUI u_ComTxt_PauseTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_PauseCNTextMeshProUGUI { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Item_SkillAttriValue_BlueYIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Item_SkillAttriValue_RedYIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Item_SkillBarYIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Item_SkillBarRightYIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Item_BrustPoint_ScoreYIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_ExplosionPointTipsYIUIPrefabSlot { get; private set; }

		public UIButton u_ComClickAreaUIButton { get; private set; }

		public RT_Team1VP u_UIRT_Team1VP { get; private set; }

		public RT_Team1VP u_UIRT_Team2VP { get; private set; }

		public PauseItem u_UIPauseItem_1 { get; private set; }

		public PauseItem u_UIPauseItem_2 { get; private set; }

		public PauseItem u_UIPauseItem_3 { get; private set; }

		public Tips_SkillDetail u_UITips_SkillDetail { get; private set; }

		public List<RT_Team1VP> RT_Team1VPList { get; private set; }

		public List<PauseItem> PauseItemList { get; private set; }

		public List<Item_SkillAttriValue> u_UISlot_Item_SkillAttriValue_BlueList { get; private set; }

		public List<Item_SkillAttriValueRight> u_UISlot_Item_SkillAttriValue_RedList { get; private set; }

		public Item_SkillBar u_UISlot_Item_SkillBar { get; private set; }

		public Item_SkillBarRight u_UISlot_Item_SkillBarRight { get; private set; }

		public Item_BrustPoint_Score u_UISlot_Item_BrustPoint_Score { get; private set; }

		public ExplosionPointTips u_UISlot_ExplosionPointTips { get; private set; }

		public UIEventP0 u_EventClickAttrBlue { get; private set; }

		protected UIEventHandleP0 u_EventClickAttrBlueHandle { get; private set; }

		public UIEventP0 u_EventClickAttrRed { get; private set; }

		protected UIEventHandleP0 u_EventClickAttrRedHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((SideHudPanelBase)(this)).u_ComRT_BlockRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRT_BlockRectTransform")));
			((SideHudPanelBase)(this)).u_ComBtn_PauseButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_PauseButton")));
			((SideHudPanelBase)(this)).u_ComPic_Times_BG_1Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComPic_Times_BG_1Image")));
			((SideHudPanelBase)(this)).u_ComPic_Times_BG_2Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComPic_Times_BG_2Image")));
			((SideHudPanelBase)(this)).u_ComPic_Times_BG_3Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComPic_Times_BG_3Image")));
			((SideHudPanelBase)(this)).u_ComUI_SideHudRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComUI_SideHudRectTransform")));
			((SideHudPanelBase)(this)).u_ComUI_SideHudAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComUI_SideHudAnimator")));
			((SideHudPanelBase)(this)).u_ComPauseRootAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComPauseRootAnimator")));
			((SideHudPanelBase)(this)).u_ComTxt_PauseTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_PauseTextMeshProUGUI")));
			((SideHudPanelBase)(this)).u_ComTxt_PauseCNTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_PauseCNTextMeshProUGUI")));
			((SideHudPanelBase)(this)).u_ComSlot_Item_SkillAttriValue_BlueYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Item_SkillAttriValue_BlueYIUIPrefabSlot")));
			((SideHudPanelBase)(this)).u_ComSlot_Item_SkillAttriValue_RedYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Item_SkillAttriValue_RedYIUIPrefabSlot")));
			((SideHudPanelBase)(this)).u_ComSlot_Item_SkillBarYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Item_SkillBarYIUIPrefabSlot")));
			((SideHudPanelBase)(this)).u_ComSlot_Item_SkillBarRightYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Item_SkillBarRightYIUIPrefabSlot")));
			((SideHudPanelBase)(this)).u_ComSlot_Item_BrustPoint_ScoreYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Item_BrustPoint_ScoreYIUIPrefabSlot")));
			((SideHudPanelBase)(this)).u_ComSlot_ExplosionPointTipsYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_ExplosionPointTipsYIUIPrefabSlot")));
			((SideHudPanelBase)(this)).u_ComClickAreaUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComClickAreaUIButton")));
			((SideHudPanelBase)(this)).u_EventClickAttrBlue = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickAttrBlue")));
			((SideHudPanelBase)(this)).u_EventClickAttrBlueHandle = (UIEventHandleP0)(((UIEventP0)(((SideHudPanelBase)(this)).u_EventClickAttrBlue)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickAttrBlueAction))));
			((SideHudPanelBase)(this)).u_EventClickAttrRed = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickAttrRed")));
			((SideHudPanelBase)(this)).u_EventClickAttrRedHandle = (UIEventHandleP0)(((UIEventP0)(((SideHudPanelBase)(this)).u_EventClickAttrRed)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickAttrRedAction))));
			((SideHudPanelBase)(this)).u_UIRT_Team1VP = (RT_Team1VP)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<RT_Team1VP>((string)("RT_Team1VP")));
			((SideHudPanelBase)(this)).u_UIRT_Team2VP = (RT_Team1VP)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<RT_Team1VP>((string)("RT_Team2VP")));
			((SideHudPanelBase)(this)).u_UIPauseItem_1 = (PauseItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<PauseItem>((string)("PauseItem_1")));
			((SideHudPanelBase)(this)).u_UIPauseItem_2 = (PauseItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<PauseItem>((string)("PauseItem_2")));
			((SideHudPanelBase)(this)).u_UIPauseItem_3 = (PauseItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<PauseItem>((string)("PauseItem_3")));
			((SideHudPanelBase)(this)).u_UITips_SkillDetail = (Tips_SkillDetail)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Tips_SkillDetail>((string)("Tips_SkillDetail")));
			((SideHudPanelBase)(this)).RT_Team1VPList = (List<RT_Team1VP>)(new List<RT_Team1VP>(2)
			{
				((SideHudPanelBase)(this)).u_UIRT_Team1VP,
				((SideHudPanelBase)(this)).u_UIRT_Team2VP
			});
			((SideHudPanelBase)(this)).PauseItemList = (List<PauseItem>)(new List<PauseItem>(3)
			{
				((SideHudPanelBase)(this)).u_UIPauseItem_1,
				((SideHudPanelBase)(this)).u_UIPauseItem_2,
				((SideHudPanelBase)(this)).u_UIPauseItem_3
			});
			((SideHudPanelBase)(this)).u_UISlot_Item_SkillBar = (Item_SkillBar)(YIUIFactory.InstantiateResetToFullScreen<Item_SkillBar>((RectTransform)(((SideHudPanelBase)(this)).u_ComSlot_Item_SkillBarYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UISlot_Item_SkillBar"), (UIBase)(((SideHudPanelBase)(this)).u_UISlot_Item_SkillBar));
			((SideHudPanelBase)(this)).u_ComSlot_Item_SkillBarYIUIPrefabSlot.rumTimeChildUIBase = ((SideHudPanelBase)(this)).u_UISlot_Item_SkillBar;
			((UIBase)(((SideHudPanelBase)(this)).u_UISlot_Item_SkillBar)).SetState((StateBindTreeNode)(((SideHudPanelBase)(this)).u_ComSlot_Item_SkillBarYIUIPrefabSlot.StateBindTreeNode));
			((SideHudPanelBase)(this)).u_UISlot_Item_SkillBarRight = (Item_SkillBarRight)(YIUIFactory.InstantiateResetToFullScreen<Item_SkillBarRight>((RectTransform)(((SideHudPanelBase)(this)).u_ComSlot_Item_SkillBarRightYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UISlot_Item_SkillBarRight"), (UIBase)(((SideHudPanelBase)(this)).u_UISlot_Item_SkillBarRight));
			((SideHudPanelBase)(this)).u_ComSlot_Item_SkillBarRightYIUIPrefabSlot.rumTimeChildUIBase = ((SideHudPanelBase)(this)).u_UISlot_Item_SkillBarRight;
			((UIBase)(((SideHudPanelBase)(this)).u_UISlot_Item_SkillBarRight)).SetState((StateBindTreeNode)(((SideHudPanelBase)(this)).u_ComSlot_Item_SkillBarRightYIUIPrefabSlot.StateBindTreeNode));
			((SideHudPanelBase)(this)).u_UISlot_Item_BrustPoint_Score = (Item_BrustPoint_Score)(YIUIFactory.InstantiateResetToFullScreen<Item_BrustPoint_Score>((RectTransform)(((SideHudPanelBase)(this)).u_ComSlot_Item_BrustPoint_ScoreYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UISlot_Item_BrustPoint_Score"), (UIBase)(((SideHudPanelBase)(this)).u_UISlot_Item_BrustPoint_Score));
			((SideHudPanelBase)(this)).u_ComSlot_Item_BrustPoint_ScoreYIUIPrefabSlot.rumTimeChildUIBase = ((SideHudPanelBase)(this)).u_UISlot_Item_BrustPoint_Score;
			((UIBase)(((SideHudPanelBase)(this)).u_UISlot_Item_BrustPoint_Score)).SetState((StateBindTreeNode)(((SideHudPanelBase)(this)).u_ComSlot_Item_BrustPoint_ScoreYIUIPrefabSlot.StateBindTreeNode));
			((SideHudPanelBase)(this)).u_UISlot_ExplosionPointTips = (ExplosionPointTips)(YIUIFactory.InstantiateResetToFullScreen<ExplosionPointTips>((RectTransform)(((SideHudPanelBase)(this)).u_ComSlot_ExplosionPointTipsYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UISlot_ExplosionPointTips"), (UIBase)(((SideHudPanelBase)(this)).u_UISlot_ExplosionPointTips));
			((SideHudPanelBase)(this)).u_ComSlot_ExplosionPointTipsYIUIPrefabSlot.rumTimeChildUIBase = ((SideHudPanelBase)(this)).u_UISlot_ExplosionPointTips;
			((UIBase)(((SideHudPanelBase)(this)).u_UISlot_ExplosionPointTips)).SetState((StateBindTreeNode)(((SideHudPanelBase)(this)).u_ComSlot_ExplosionPointTipsYIUIPrefabSlot.StateBindTreeNode));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((SideHudPanelBase)(this)).u_EventClickAttrBlue)).Remove((UIEventHandleP0)(((SideHudPanelBase)(this)).u_EventClickAttrBlueHandle));
			((UIEventP0)(((SideHudPanelBase)(this)).u_EventClickAttrRed)).Remove((UIEventHandleP0)(((SideHudPanelBase)(this)).u_EventClickAttrRedHandle));
		}

		protected virtual void OnEventClickAttrBlueAction()
		{
		}

		protected virtual void OnEventClickAttrRedAction()
		{
		}
	}
}
