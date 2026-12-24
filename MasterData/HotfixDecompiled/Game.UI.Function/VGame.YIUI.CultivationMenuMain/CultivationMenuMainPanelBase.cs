namespace VGame.YIUI.CultivationMenuMain
{
	public abstract class CultivationMenuMainPanelBase : BasePanel
	{
		public const string PkgName = "CultivationMenuMain";

		public const string ResName = "CultivationMenuMainPanel";

		public const string ResLoadPath = "VGameUI/CultivationMenuMain/Prefabs/CultivationMenuMainPanel.prefab";

		public static string Item_MenuMainBtn = "VGameUI/CultivationMenuMain/Prefabs/DependentRes/Item_MenuMainBtn.prefab";

		public static string Item_MenuSubBtn = "VGameUI/CultivationMenuMain/Prefabs/DependentRes/Item_MenuSubBtn.prefab";

		public static string Item_MenuTitle = "VGameUI/CultivationMenuMain/Prefabs/DependentRes/Item_MenuTitle.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)36;

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		protected override float CachePanelTime => -649406715;

		public UIAnimationAdapter u_ComCultivationMenuMainPanelUIAnimationAdapter { get; private set; }

		public UIButton u_ComMaskUIButton { get; private set; }

		public TextMeshProUGUI u_ComTxt_MenuTitle { get; private set; }

		public UIButton u_ComBtn_CloseUIButton { get; private set; }

		public UIAnimationAdapter u_ComMenuTitle_1UIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_MenuLeague { get; private set; }

		public UIAnimationAdapter u_ComMenuTitle_2UIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_MenuInfo { get; private set; }

		public Item_MenuMainBtn u_UIBtn_Menu_Back { get; private set; }

		public Item_MenuMainBtn u_UIBtn_Menu_GiveUp { get; private set; }

		public Item_MenuSubBtn u_UIBtn_SubMenu_Story { get; private set; }

		public Btn_Common_Big u_UIBtn_Back { get; private set; }

		public List<Item_MenuMainBtn> Item_MenuMainBtnList { get; private set; }

		public UIEventP0 u_EventCloseMenu { get; private set; }

		protected UIEventHandleP0 u_EventCloseMenuHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Item_MenuMainBtn);
			lstRes.Add(Item_MenuSubBtn);
			lstRes.Add(Item_MenuTitle);
		}

		protected sealed override void UIBind()
		{
			((CultivationMenuMainPanelBase)(this)).u_ComCultivationMenuMainPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComCultivationMenuMainPanelUIAnimationAdapter")));
			((CultivationMenuMainPanelBase)(this)).u_ComMaskUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComMaskUIButton")));
			((CultivationMenuMainPanelBase)(this)).u_ComTxt_MenuTitle = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_MenuTitle")));
			((CultivationMenuMainPanelBase)(this)).u_ComBtn_CloseUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_CloseUIButton")));
			((CultivationMenuMainPanelBase)(this)).u_ComMenuTitle_1UIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComMenuTitle_1UIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[1];
			array[ExprUtility.Multiply((-1691519837), (0))] = ((CultivationMenuMainPanelBase)(this)).u_ComMenuTitle_1UIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((CultivationMenuMainPanelBase)(this)).u_ComTxt_MenuLeague = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_MenuLeague")));
			((CultivationMenuMainPanelBase)(this)).u_ComMenuTitle_2UIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComMenuTitle_2UIAnimationAdapter")));
			UIAnimationAdapter[] array2 = new UIAnimationAdapter[1];
			array2[0] = ((CultivationMenuMainPanelBase)(this)).u_ComMenuTitle_2UIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array2));
			((CultivationMenuMainPanelBase)(this)).u_ComTxt_MenuInfo = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_MenuInfo")));
			((CultivationMenuMainPanelBase)(this)).u_EventCloseMenu = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventCloseMenu")));
			((CultivationMenuMainPanelBase)(this)).u_EventCloseMenuHandle = (UIEventHandleP0)(((UIEventP0)(((CultivationMenuMainPanelBase)(this)).u_EventCloseMenu)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCloseMenuAction))));
			((CultivationMenuMainPanelBase)(this)).u_UIBtn_Menu_Back = (Item_MenuMainBtn)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_MenuMainBtn>((string)("Btn_Menu_Back")));
			((CultivationMenuMainPanelBase)(this)).u_UIBtn_Menu_GiveUp = (Item_MenuMainBtn)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_MenuMainBtn>((string)("Btn_Menu_GiveUp")));
			((CultivationMenuMainPanelBase)(this)).u_UIBtn_SubMenu_Story = (Item_MenuSubBtn)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_MenuSubBtn>((string)("Btn_SubMenu_Story")));
			((CultivationMenuMainPanelBase)(this)).u_UIBtn_Back = (Btn_Common_Big)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Big>((string)("Btn_Back")));
			((CultivationMenuMainPanelBase)(this)).Item_MenuMainBtnList = (List<Item_MenuMainBtn>)(new List<Item_MenuMainBtn>(2)
			{
				((CultivationMenuMainPanelBase)(this)).u_UIBtn_Menu_Back,
				((CultivationMenuMainPanelBase)(this)).u_UIBtn_Menu_GiveUp
			});
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((CultivationMenuMainPanelBase)(this)).u_EventCloseMenu)).Remove((UIEventHandleP0)(((CultivationMenuMainPanelBase)(this)).u_EventCloseMenuHandle));
		}

		protected virtual void OnEventCloseMenuAction()
		{
		}
	}
}
