namespace VGame.YIUI.LobbyCultivate
{
	public abstract class LobbyCultivatePanelBase : BasePanel
	{
		public enum ETitle
		{
			Up,
			Spoils
		}

		public const string PkgName = "LobbyCultivate";

		public const string ResName = "LobbyCultivatePanel";

		public const string ResLoadPath = "VGameUI/LobbyCultivate/Prefabs/LobbyCultivatePanel.prefab";

		public static string Item_Title = "VGameUI/LobbyCultivate/Prefabs/DependentRes/Item_Title.prefab";

		public static string LobbyCultivate_BigItem = "VGameUI/LobbyCultivate/Prefabs/DependentRes/LobbyCultivate_BigItem.prefab";

		public static string LobbyCultivate_SmallItem = "VGameUI/LobbyCultivate/Prefabs/DependentRes/LobbyCultivate_SmallItem.prefab";

		public static string Btn_MenuPath = "VGameUI/Common/Prefabs/Item/Btn_Menu.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => -649406715;

		public override bool PanelUseNewTransition => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public override EPanelCoverType PanelCoverType => (EPanelCoverType)(0);

		public UIAnimationAdapter u_ComLobbyCultivatePanelUIAnimationAdapter { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public UIStateBinder u_ComTitle { get; private set; }

		public LobbyCultivate_BigItem u_UIItem_Growth_ProtocolSkill { get; private set; }

		public LobbyCultivate_BigItem u_UIItem_Growth_Protocol { get; private set; }

		public LobbyCultivate_BigItem u_UIItem_Growth_Character { get; private set; }

		public LobbyCultivate_SmallItem u_UIItem_Record { get; private set; }

		public LobbyCultivate_SmallItem u_UIItem_Inheirt { get; private set; }

		public LobbyCultivate_SmallItem u_UIItem_Memory { get; private set; }

		public Panel_Back u_UIPanel_Back { get; private set; }

		public List<LobbyCultivate_BigItem> LobbyCultivate_BigItemList { get; private set; }

		public List<LobbyCultivate_SmallItem> LobbyCultivate_SmallItemList { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Item_Title);
			lstRes.Add(LobbyCultivate_BigItem);
			lstRes.Add(LobbyCultivate_SmallItem);
			lstRes.Add(Btn_MenuPath);
		}

		protected sealed override void UIBind()
		{
			((LobbyCultivatePanelBase)(this)).u_ComLobbyCultivatePanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComLobbyCultivatePanelUIAnimationAdapter")));
			((LobbyCultivatePanelBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[1];
			array[0] = ((LobbyCultivatePanelBase)(this)).u_ComUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((LobbyCultivatePanelBase)(this)).u_ComTitle = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComTitle")));
			((LobbyCultivatePanelBase)(this)).u_UIItem_Growth_ProtocolSkill = (LobbyCultivate_BigItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<LobbyCultivate_BigItem>((string)("Item_Growth_ProtocolSkill")));
			((LobbyCultivatePanelBase)(this)).u_UIItem_Growth_Protocol = (LobbyCultivate_BigItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<LobbyCultivate_BigItem>((string)("Item_Growth_Protocol")));
			((LobbyCultivatePanelBase)(this)).u_UIItem_Growth_Character = (LobbyCultivate_BigItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<LobbyCultivate_BigItem>((string)("Item_Growth_Character")));
			((LobbyCultivatePanelBase)(this)).u_UIItem_Record = (LobbyCultivate_SmallItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<LobbyCultivate_SmallItem>((string)("Item_Record")));
			((LobbyCultivatePanelBase)(this)).u_UIItem_Inheirt = (LobbyCultivate_SmallItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<LobbyCultivate_SmallItem>((string)("Item_Inheirt")));
			((LobbyCultivatePanelBase)(this)).u_UIItem_Memory = (LobbyCultivate_SmallItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<LobbyCultivate_SmallItem>((string)("Item_Memory")));
			((LobbyCultivatePanelBase)(this)).u_UIPanel_Back = (Panel_Back)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Panel_Back>((string)("Panel_Back")));
			((LobbyCultivatePanelBase)(this)).LobbyCultivate_BigItemList = (List<LobbyCultivate_BigItem>)(new List<LobbyCultivate_BigItem>(3)
			{
				((LobbyCultivatePanelBase)(this)).u_UIItem_Growth_ProtocolSkill,
				((LobbyCultivatePanelBase)(this)).u_UIItem_Growth_Protocol,
				((LobbyCultivatePanelBase)(this)).u_UIItem_Growth_Character
			});
			((LobbyCultivatePanelBase)(this)).LobbyCultivate_SmallItemList = (List<LobbyCultivate_SmallItem>)(new List<LobbyCultivate_SmallItem>(3)
			{
				((LobbyCultivatePanelBase)(this)).u_UIItem_Record,
				((LobbyCultivatePanelBase)(this)).u_UIItem_Inheirt,
				((LobbyCultivatePanelBase)(this)).u_UIItem_Memory
			});
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateTitle(ETitle stateEnum)
		{
			((UIStateBinder)(((LobbyCultivatePanelBase)(this)).u_ComTitle)).ApplyState(((int)stateEnum));
		}
	}
}
