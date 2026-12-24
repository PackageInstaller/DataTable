namespace VGame.YIUI.AssistCardDetail
{
	public abstract class AssistCardDetailPanelBase : BasePanel
	{
		public const string PkgName = "AssistCardDetail";

		public const string ResName = "AssistCardDetailPanel";

		public const string ResLoadPath = "VGameUI/AssistCardDetail/Prefabs/AssistCardDetailPanel.prefab";

		public static string Item_SingleStar = "VGameUI/AssistCardDetail/Prefabs/DependentRes/Item_SingleStar.prefab";

		public static string Item_StarsLevel = "VGameUI/AssistCardDetail/Prefabs/DependentRes/Item_StarsLevel.prefab";

		public static string Btn_MenuPath = "VGameUI/Common/Prefabs/Item/Btn_Menu.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Add((2018297415), (-2018297411));

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => -649406715;

		public override bool PanelUseNewTransition => (byte)(1) != 0;

		public override EPanelCoverType PanelCoverType => (EPanelCoverType)(0);

		public UIAnimationAdapter u_ComAssistCardDetailPanelUIAnimationAdapter { get; private set; }

		public UIAnimationAdapter u_ComCommonCopyProcessBgUIAnimationAdapter { get; private set; }

		public RectTransform u_ComAssistCardDetailRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_Lv_CurrentTextMeshProUGUI { get; private set; }

		public Image u_ComImg_ArrowImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_Lv_UpTextMeshProUGUI { get; private set; }

		public RectTransform u_ComMateredRectTransform { get; private set; }

		public RectTransform u_ComPanel_KeySkillsRectTransform { get; private set; }

		public RectTransform u_ComTitle_AdditionalRectTransform { get; private set; }

		public YIUIMatchUIElementSlot u_ComAdditional_ListYIUIMatchUIElementSlot { get; private set; }

		public Image u_ComImg_ShadowImage { get; private set; }

		public RectTransform u_ComTitleRectTransform { get; private set; }

		public RectTransform u_ComPanel_EnergyRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_EnergyTextMeshProUGUI { get; private set; }

		public RectTransform u_ComPanel_BtmRectTransform { get; private set; }

		public RectTransform u_ComGroup_DetailRectTransform { get; private set; }

		public RectTransform u_ComNode_StarUpRed { get; private set; }

		public Panel_ExpBar u_UIPanel_ExpBar { get; private set; }

		public Item_LevelTenLabel u_UIItem_LevelTenLabel { get; private set; }

		public Item_CardEffect u_UIItem_CardEffect_1 { get; private set; }

		public Item_AssistCard_Big u_UIItem_AssistCard_Big { get; private set; }

		public PowerProgress20 u_UIPowerProgress20 { get; private set; }

		public PowerProgress40 u_UIPowerProgress40 { get; private set; }

		public Btn_Common_Big u_UIBtn_UpStar { get; private set; }

		public Btn_Common_Big u_UIBtn_UpLevel { get; private set; }

		public Panel_Back u_UIPanel_Back { get; private set; }

		public List<Btn_Common_Big> Btn_Common_BigList { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Item_SingleStar);
			lstRes.Add(Item_StarsLevel);
			lstRes.Add(Btn_MenuPath);
		}

		protected sealed override void UIBind()
		{
			((AssistCardDetailPanelBase)(this)).u_ComAssistCardDetailPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComAssistCardDetailPanelUIAnimationAdapter")));
			((AssistCardDetailPanelBase)(this)).u_ComCommonCopyProcessBgUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComCommonCopyProcessBgUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[ExprUtility.Xor((-2097817526), (-2097817525))];
			array[0] = ((AssistCardDetailPanelBase)(this)).u_ComCommonCopyProcessBgUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((AssistCardDetailPanelBase)(this)).u_ComAssistCardDetailRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComAssistCardDetailRectTransform")));
			((AssistCardDetailPanelBase)(this)).u_ComTxt_Lv_CurrentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Lv_CurrentTextMeshProUGUI")));
			((AssistCardDetailPanelBase)(this)).u_ComImg_ArrowImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_ArrowImage")));
			((AssistCardDetailPanelBase)(this)).u_ComTxt_Lv_UpTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Lv_UpTextMeshProUGUI")));
			((AssistCardDetailPanelBase)(this)).u_ComMateredRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComMateredRectTransform")));
			((AssistCardDetailPanelBase)(this)).u_ComPanel_KeySkillsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPanel_KeySkillsRectTransform")));
			((AssistCardDetailPanelBase)(this)).u_ComTitle_AdditionalRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTitle_AdditionalRectTransform")));
			((AssistCardDetailPanelBase)(this)).u_ComAdditional_ListYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComAdditional_ListYIUIMatchUIElementSlot")));
			((AssistCardDetailPanelBase)(this)).u_ComImg_ShadowImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_ShadowImage")));
			((AssistCardDetailPanelBase)(this)).u_ComTitleRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTitleRectTransform")));
			((AssistCardDetailPanelBase)(this)).u_ComPanel_EnergyRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPanel_EnergyRectTransform")));
			((AssistCardDetailPanelBase)(this)).u_ComTxt_EnergyTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_EnergyTextMeshProUGUI")));
			((AssistCardDetailPanelBase)(this)).u_ComPanel_BtmRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPanel_BtmRectTransform")));
			((AssistCardDetailPanelBase)(this)).u_ComGroup_DetailRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComGroup_DetailRectTransform")));
			((AssistCardDetailPanelBase)(this)).u_ComNode_StarUpRed = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_StarUpRed")));
			((AssistCardDetailPanelBase)(this)).u_UIPanel_ExpBar = (Panel_ExpBar)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Panel_ExpBar>((string)("Panel_ExpBar")));
			((AssistCardDetailPanelBase)(this)).u_UIItem_LevelTenLabel = (Item_LevelTenLabel)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_LevelTenLabel>((string)("Item_LevelTenLabel")));
			((AssistCardDetailPanelBase)(this)).u_UIItem_CardEffect_1 = (Item_CardEffect)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CardEffect>((string)("u_UIItem_CardEffect_1")));
			((AssistCardDetailPanelBase)(this)).u_UIItem_AssistCard_Big = (Item_AssistCard_Big)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_AssistCard_Big>((string)("Item_AssistCard_Big")));
			((AssistCardDetailPanelBase)(this)).u_UIPowerProgress20 = (PowerProgress20)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<PowerProgress20>((string)("PowerProgress20")));
			((AssistCardDetailPanelBase)(this)).u_UIPowerProgress40 = (PowerProgress40)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<PowerProgress40>((string)("PowerProgress40")));
			((AssistCardDetailPanelBase)(this)).u_UIBtn_UpStar = (Btn_Common_Big)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Big>((string)("Btn_UpStar")));
			((AssistCardDetailPanelBase)(this)).u_UIBtn_UpLevel = (Btn_Common_Big)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Big>((string)("Btn_UpLevel")));
			((AssistCardDetailPanelBase)(this)).u_UIPanel_Back = (Panel_Back)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Panel_Back>((string)("Panel_Back")));
			((AssistCardDetailPanelBase)(this)).Btn_Common_BigList = (List<Btn_Common_Big>)(new List<Btn_Common_Big>(2)
			{
				((AssistCardDetailPanelBase)(this)).u_UIBtn_UpStar,
				((AssistCardDetailPanelBase)(this)).u_UIBtn_UpLevel
			});
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
