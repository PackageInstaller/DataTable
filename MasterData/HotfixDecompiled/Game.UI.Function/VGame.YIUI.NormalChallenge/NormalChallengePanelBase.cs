namespace VGame.YIUI.NormalChallenge
{
	public abstract class NormalChallengePanelBase : BasePanel
	{
		public enum EDirection
		{
			Left,
			Right
		}

		public const string PkgName = "NormalChallenge";

		public const string ResName = "NormalChallengePanel";

		public const string ResLoadPath = "VGameUI/NormalChallenge/Prefabs/NormalChallengePanel.prefab";

		public static string Item_NormalChallenge_Bub_Roun = "VGameUI/NormalChallenge/Prefabs/DependentRes/Item_NormalChallenge_Bub_Roun.prefab";

		public static string Item_NormalChallenge_Bub_Square = "VGameUI/NormalChallenge/Prefabs/DependentRes/Item_NormalChallenge_Bub_Square.prefab";

		public static string Item_NormalChallenge_CoreBox = "VGameUI/NormalChallenge/Prefabs/DependentRes/Item_NormalChallenge_CoreBox.prefab";

		public static string Item_NormalChallenge_Profile = "VGameUI/NormalChallenge/Prefabs/DependentRes/Item_NormalChallenge_Profile.prefab";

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

		public UIAnimationAdapter u_ComNormalChallengePanelUIAnimationAdapter { get; private set; }

		public RectTransform u_ComCivilRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public UIStateBinder u_ComDirection_3 { get; private set; }

		public UIStateBinder u_ComDirection { get; private set; }

		public UIStateBinder u_ComDirection_1 { get; private set; }

		public UIStateBinder u_ComDirection_2 { get; private set; }

		public RectTransform u_ComMartialRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI_1 { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public Design_NormalChallenge_Civil u_UIDesign_NormalChallenge_Civil { get; private set; }

		public Design_NormalChallenge_Martial u_UIDesign_NormalChallenge_Martial { get; private set; }

		public Item_NormalChallenge_Bub_Roun u_UIItem_NormalChallenge_Bub_Roun { get; private set; }

		public Item_NormalChallenge_Bub_Roun u_UIItem_NormalChallenge_Bub_Roun_1 { get; private set; }

		public Item_NormalChallenge_Bub_Roun u_UIItem_NormalChallenge_Bub_Roun_2 { get; private set; }

		public Item_NormalChallenge_Bub_Roun u_UIItem_NormalChallenge_Bub_Roun_3 { get; private set; }

		public Item_NormalChallenge_Bub_Square u_UIItem_NormalChallenge_Bub_Square0 { get; private set; }

		public Item_NormalChallenge_Bub_Square u_UIItem_NormalChallenge_Bub_Square1 { get; private set; }

		public Item_NormalChallenge_Bub_Square u_UIItem_NormalChallenge_Bub_Square2 { get; private set; }

		public Item_NormalChallenge_Bub_Square u_UIItem_NormalChallenge_Bub_Square3 { get; private set; }

		public Item_NormalChallenge_CoreBox u_UIItem_NormalChallenge_CoreBox { get; private set; }

		public Panel_Back u_UIPanel_Back { get; private set; }

		public Btn_Common_Big u_UIBtn_Common_Big { get; private set; }

		public Item_NormalChallenge_Profile u_UIItem_NormalChallenge_Profile { get; private set; }

		public List<Item_NormalChallenge_Bub_Roun> Item_NormalChallenge_Bub_RounList { get; private set; }

		public List<Item_NormalChallenge_Bub_Square> Item_NormalChallenge_Bub_SquareList { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Item_NormalChallenge_Bub_Roun);
			lstRes.Add(Item_NormalChallenge_Bub_Square);
			lstRes.Add(Item_NormalChallenge_CoreBox);
			lstRes.Add(Item_NormalChallenge_Profile);
			lstRes.Add(Btn_MenuPath);
		}

		protected sealed override void UIBind()
		{
			((NormalChallengePanelBase)(this)).u_ComNormalChallengePanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComNormalChallengePanelUIAnimationAdapter")));
			((NormalChallengePanelBase)(this)).u_ComCivilRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCivilRectTransform")));
			((NormalChallengePanelBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((NormalChallengePanelBase)(this)).u_ComDirection_3 = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComDirection_3")));
			((NormalChallengePanelBase)(this)).u_ComDirection = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComDirection")));
			((NormalChallengePanelBase)(this)).u_ComDirection_1 = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComDirection_1")));
			((NormalChallengePanelBase)(this)).u_ComDirection_2 = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComDirection_2")));
			((NormalChallengePanelBase)(this)).u_ComMartialRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComMartialRectTransform")));
			((NormalChallengePanelBase)(this)).u_ComTxt_NameTextMeshProUGUI_1 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI_1")));
			((NormalChallengePanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((NormalChallengePanelBase)(this)).u_UIDesign_NormalChallenge_Civil = (Design_NormalChallenge_Civil)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Design_NormalChallenge_Civil>((string)("Design_NormalChallenge_Civil")));
			((NormalChallengePanelBase)(this)).u_UIDesign_NormalChallenge_Martial = (Design_NormalChallenge_Martial)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Design_NormalChallenge_Martial>((string)("Design_NormalChallenge_Martial")));
			((NormalChallengePanelBase)(this)).u_UIItem_NormalChallenge_Bub_Roun = (Item_NormalChallenge_Bub_Roun)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_NormalChallenge_Bub_Roun>((string)("Item_NormalChallenge_Bub_Roun")));
			((NormalChallengePanelBase)(this)).u_UIItem_NormalChallenge_Bub_Roun_1 = (Item_NormalChallenge_Bub_Roun)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_NormalChallenge_Bub_Roun>((string)("Item_NormalChallenge_Bub_Roun_1")));
			((NormalChallengePanelBase)(this)).u_UIItem_NormalChallenge_Bub_Roun_2 = (Item_NormalChallenge_Bub_Roun)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_NormalChallenge_Bub_Roun>((string)("Item_NormalChallenge_Bub_Roun_2")));
			((NormalChallengePanelBase)(this)).u_UIItem_NormalChallenge_Bub_Roun_3 = (Item_NormalChallenge_Bub_Roun)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_NormalChallenge_Bub_Roun>((string)("Item_NormalChallenge_Bub_Roun_3")));
			((NormalChallengePanelBase)(this)).u_UIItem_NormalChallenge_Bub_Square0 = (Item_NormalChallenge_Bub_Square)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_NormalChallenge_Bub_Square>((string)("Item_NormalChallenge_Bub_Square0")));
			((NormalChallengePanelBase)(this)).u_UIItem_NormalChallenge_Bub_Square1 = (Item_NormalChallenge_Bub_Square)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_NormalChallenge_Bub_Square>((string)("Item_NormalChallenge_Bub_Square1")));
			((NormalChallengePanelBase)(this)).u_UIItem_NormalChallenge_Bub_Square2 = (Item_NormalChallenge_Bub_Square)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_NormalChallenge_Bub_Square>((string)("Item_NormalChallenge_Bub_Square2")));
			((NormalChallengePanelBase)(this)).u_UIItem_NormalChallenge_Bub_Square3 = (Item_NormalChallenge_Bub_Square)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_NormalChallenge_Bub_Square>((string)("Item_NormalChallenge_Bub_Square3")));
			((NormalChallengePanelBase)(this)).u_UIItem_NormalChallenge_CoreBox = (Item_NormalChallenge_CoreBox)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_NormalChallenge_CoreBox>((string)("Item_NormalChallenge_CoreBox")));
			((NormalChallengePanelBase)(this)).u_UIPanel_Back = (Panel_Back)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Panel_Back>((string)("Panel_Back")));
			((NormalChallengePanelBase)(this)).u_UIBtn_Common_Big = (Btn_Common_Big)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Big>((string)("Btn_Common_Big")));
			((NormalChallengePanelBase)(this)).u_UIItem_NormalChallenge_Profile = (Item_NormalChallenge_Profile)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_NormalChallenge_Profile>((string)("Item_NormalChallenge_Profile")));
			((NormalChallengePanelBase)(this)).Item_NormalChallenge_Bub_RounList = (List<Item_NormalChallenge_Bub_Roun>)(new List<Item_NormalChallenge_Bub_Roun>(4)
			{
				((NormalChallengePanelBase)(this)).u_UIItem_NormalChallenge_Bub_Roun,
				((NormalChallengePanelBase)(this)).u_UIItem_NormalChallenge_Bub_Roun_1,
				((NormalChallengePanelBase)(this)).u_UIItem_NormalChallenge_Bub_Roun_2,
				((NormalChallengePanelBase)(this)).u_UIItem_NormalChallenge_Bub_Roun_3
			});
			((NormalChallengePanelBase)(this)).Item_NormalChallenge_Bub_SquareList = (List<Item_NormalChallenge_Bub_Square>)(new List<Item_NormalChallenge_Bub_Square>(4)
			{
				((NormalChallengePanelBase)(this)).u_UIItem_NormalChallenge_Bub_Square0,
				((NormalChallengePanelBase)(this)).u_UIItem_NormalChallenge_Bub_Square1,
				((NormalChallengePanelBase)(this)).u_UIItem_NormalChallenge_Bub_Square2,
				((NormalChallengePanelBase)(this)).u_UIItem_NormalChallenge_Bub_Square3
			});
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateDirection(EDirection stateEnum)
		{
			((UIStateBinder)(((NormalChallengePanelBase)(this)).u_ComDirection_2)).ApplyState(((int)stateEnum));
		}
	}
}
