namespace VGame.YIUI.BattleTopHud
{
	public abstract class BattleTopHudPanelBase : BasePanel
	{
		public const string PkgName = "BattleTopHud";

		public const string ResName = "BattleTopHudPanel";

		public const string ResLoadPath = "VGameUI/BattleTopHud/Prefabs/BattleTopHudPanel.prefab";

		public static string Item_ActionPoint = "VGameUI/BattleTopHud/Prefabs/DependentRes/Item/Item_ActionPoint.prefab";

		public static string Item_AP = "VGameUI/BattleTopHud/Prefabs/DependentRes/Item/Item_AP.prefab";

		public static string Item_BloodBar_Enemy = "VGameUI/BattleTopHud/Prefabs/DependentRes/Item/Item_BloodBar_Enemy.prefab";

		public static string Item_BloodBar_Our = "VGameUI/BattleTopHud/Prefabs/DependentRes/Item/Item_BloodBar_Our.prefab";

		public static string Item_Buff = "VGameUI/BattleTopHud/Prefabs/DependentRes/Item/Item_Buff.prefab";

		public static string Item_Buff_Skill = "VGameUI/BattleTopHud/Prefabs/DependentRes/Item/Item_Buff_Skill.prefab";

		public static string Item_Buff_Strategy = "VGameUI/BattleTopHud/Prefabs/DependentRes/Item/Item_Buff_Strategy.prefab";

		public static string Item_Head_Big = "VGameUI/BattleTopHud/Prefabs/DependentRes/Item/Item_Head_Big.prefab";

		public static string Item_Head_Small = "VGameUI/BattleTopHud/Prefabs/DependentRes/Item/Item_Head_Small.prefab";

		public static string Item_Round_Score = "VGameUI/BattleTopHud/Prefabs/DependentRes/Item/Item_Round_Score.prefab";

		public static string Item_SkillBuff_Big = "VGameUI/BattleTopHud/Prefabs/DependentRes/Item/Item_SkillBuff_Big.prefab";

		public static string Item_SkillBuff_Small = "VGameUI/BattleTopHud/Prefabs/DependentRes/Item/Item_SkillBuff_Small.prefab";

		public static string Item_SPSkill_Big = "VGameUI/BattleTopHud/Prefabs/DependentRes/Item/Item_SPSkill_Big.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)(4);

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => -649406715;

		public Animator u_ComBattleTopHudPanelAnimator { get; private set; }

		public RectTransform u_ComClickableRectTransform { get; private set; }

		public RectTransform u_ComItem_NewBuffRectTransform { get; private set; }

		public PressBtn u_ComMyBuffTipsBtnPressBtn { get; private set; }

		public RectTransform u_ComItem_NewBuffRectTransform_1 { get; private set; }

		public PressBtn u_ComEnemyBuffTipsBtnPressBtn { get; private set; }

		public OurPlayerHead u_UIOurPlayerHead { get; private set; }

		public Item_ActionPoint u_UIItem_ActionPoint_1 { get; private set; }

		public Item_BloodBar_Our u_UIItem_BloodBar_Our { get; private set; }

		public Popup_TeamFeatures u_UIMy_Popup_TeamFeatures { get; private set; }

		public Item_Round_Score u_UIItem_Round_Score { get; private set; }

		public Item_ActionPoint u_UIItem_ActionPoint_2 { get; private set; }

		public Item_BloodBar_Our u_UIItem_BloodBar_Enemy { get; private set; }

		public Popup_TeamFeatures u_UIEnemy_Popup_TeamFeatures { get; private set; }

		public OurPlayerHead u_UIEnemyPlayerHead { get; private set; }

		public List<OurPlayerHead> OurPlayerHeadList { get; private set; }

		public List<Item_ActionPoint> Item_ActionPointList { get; private set; }

		public List<Item_BloodBar_Our> Item_BloodBar_OurList { get; private set; }

		public List<Popup_TeamFeatures> Popup_TeamFeaturesList { get; private set; }

		public UIEventP0 u_EventCloseTips { get; private set; }

		protected UIEventHandleP0 u_EventCloseTipsHandle { get; private set; }

		public UIEventP0 u_EventOurHeadDetail { get; private set; }

		protected UIEventHandleP0 u_EventOurHeadDetailHandle { get; private set; }

		public UIEventP0 u_EventEnemyHeadDetail { get; private set; }

		protected UIEventHandleP0 u_EventEnemyHeadDetailHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Item_ActionPoint);
			lstRes.Add(Item_AP);
			lstRes.Add(Item_BloodBar_Enemy);
			lstRes.Add(Item_BloodBar_Our);
			lstRes.Add(Item_Buff);
			lstRes.Add(Item_Buff_Skill);
			lstRes.Add(Item_Buff_Strategy);
			lstRes.Add(Item_Head_Big);
			lstRes.Add(Item_Head_Small);
			lstRes.Add(Item_Round_Score);
			lstRes.Add(Item_SkillBuff_Big);
			lstRes.Add(Item_SkillBuff_Small);
			lstRes.Add(Item_SPSkill_Big);
		}

		protected sealed override void UIBind()
		{
			((BattleTopHudPanelBase)(this)).u_ComBattleTopHudPanelAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComBattleTopHudPanelAnimator")));
			((BattleTopHudPanelBase)(this)).u_ComClickableRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComClickableRectTransform")));
			((BattleTopHudPanelBase)(this)).u_ComItem_NewBuffRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComItem_NewBuffRectTransform")));
			((BattleTopHudPanelBase)(this)).u_ComMyBuffTipsBtnPressBtn = (PressBtn)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<PressBtn>((string)("u_ComMyBuffTipsBtnPressBtn")));
			((BattleTopHudPanelBase)(this)).u_ComItem_NewBuffRectTransform_1 = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComItem_NewBuffRectTransform_1")));
			((BattleTopHudPanelBase)(this)).u_ComEnemyBuffTipsBtnPressBtn = (PressBtn)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<PressBtn>((string)("u_ComEnemyBuffTipsBtnPressBtn")));
			((BattleTopHudPanelBase)(this)).u_EventCloseTips = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventCloseTips")));
			((BattleTopHudPanelBase)(this)).u_EventCloseTipsHandle = (UIEventHandleP0)(((UIEventP0)(((BattleTopHudPanelBase)(this)).u_EventCloseTips)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCloseTipsAction))));
			((BattleTopHudPanelBase)(this)).u_EventOurHeadDetail = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventOurHeadDetail")));
			((BattleTopHudPanelBase)(this)).u_EventOurHeadDetailHandle = (UIEventHandleP0)(((UIEventP0)(((BattleTopHudPanelBase)(this)).u_EventOurHeadDetail)).Add((UIEventDelegate)(new UIEventDelegate(OnEventOurHeadDetailAction))));
			((BattleTopHudPanelBase)(this)).u_EventEnemyHeadDetail = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventEnemyHeadDetail")));
			((BattleTopHudPanelBase)(this)).u_EventEnemyHeadDetailHandle = (UIEventHandleP0)(((UIEventP0)(((BattleTopHudPanelBase)(this)).u_EventEnemyHeadDetail)).Add((UIEventDelegate)(new UIEventDelegate(OnEventEnemyHeadDetailAction))));
			((BattleTopHudPanelBase)(this)).u_UIOurPlayerHead = (OurPlayerHead)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<OurPlayerHead>((string)("OurPlayerHead")));
			((BattleTopHudPanelBase)(this)).u_UIItem_ActionPoint_1 = (Item_ActionPoint)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_ActionPoint>((string)("u_UIItem_ActionPoint_1")));
			((BattleTopHudPanelBase)(this)).u_UIItem_BloodBar_Our = (Item_BloodBar_Our)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_BloodBar_Our>((string)("Item_BloodBar_Our")));
			((BattleTopHudPanelBase)(this)).u_UIMy_Popup_TeamFeatures = (Popup_TeamFeatures)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Popup_TeamFeatures>((string)("My_Popup_TeamFeatures")));
			((BattleTopHudPanelBase)(this)).u_UIItem_Round_Score = (Item_Round_Score)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Round_Score>((string)("Item_Round_Score")));
			((BattleTopHudPanelBase)(this)).u_UIItem_ActionPoint_2 = (Item_ActionPoint)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_ActionPoint>((string)("u_UIItem_ActionPoint_2")));
			((BattleTopHudPanelBase)(this)).u_UIItem_BloodBar_Enemy = (Item_BloodBar_Our)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_BloodBar_Our>((string)("Item_BloodBar_Enemy")));
			((BattleTopHudPanelBase)(this)).u_UIEnemy_Popup_TeamFeatures = (Popup_TeamFeatures)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Popup_TeamFeatures>((string)("Enemy_Popup_TeamFeatures")));
			((BattleTopHudPanelBase)(this)).u_UIEnemyPlayerHead = (OurPlayerHead)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<OurPlayerHead>((string)("EnemyPlayerHead")));
			((BattleTopHudPanelBase)(this)).OurPlayerHeadList = (List<OurPlayerHead>)(new List<OurPlayerHead>(2)
			{
				((BattleTopHudPanelBase)(this)).u_UIOurPlayerHead,
				((BattleTopHudPanelBase)(this)).u_UIEnemyPlayerHead
			});
			((BattleTopHudPanelBase)(this)).Item_ActionPointList = (List<Item_ActionPoint>)(new List<Item_ActionPoint>(2)
			{
				((BattleTopHudPanelBase)(this)).u_UIItem_ActionPoint_1,
				((BattleTopHudPanelBase)(this)).u_UIItem_ActionPoint_2
			});
			((BattleTopHudPanelBase)(this)).Item_BloodBar_OurList = (List<Item_BloodBar_Our>)(new List<Item_BloodBar_Our>(2)
			{
				((BattleTopHudPanelBase)(this)).u_UIItem_BloodBar_Our,
				((BattleTopHudPanelBase)(this)).u_UIItem_BloodBar_Enemy
			});
			((BattleTopHudPanelBase)(this)).Popup_TeamFeaturesList = (List<Popup_TeamFeatures>)(new List<Popup_TeamFeatures>(2)
			{
				((BattleTopHudPanelBase)(this)).u_UIMy_Popup_TeamFeatures,
				((BattleTopHudPanelBase)(this)).u_UIEnemy_Popup_TeamFeatures
			});
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((BattleTopHudPanelBase)(this)).u_EventCloseTips)).Remove((UIEventHandleP0)(((BattleTopHudPanelBase)(this)).u_EventCloseTipsHandle));
			((UIEventP0)(((BattleTopHudPanelBase)(this)).u_EventOurHeadDetail)).Remove((UIEventHandleP0)(((BattleTopHudPanelBase)(this)).u_EventOurHeadDetailHandle));
			((UIEventP0)(((BattleTopHudPanelBase)(this)).u_EventEnemyHeadDetail)).Remove((UIEventHandleP0)(((BattleTopHudPanelBase)(this)).u_EventEnemyHeadDetailHandle));
		}

		protected virtual void OnEventCloseTipsAction()
		{
		}

		protected virtual void OnEventOurHeadDetailAction()
		{
		}

		protected virtual void OnEventEnemyHeadDetailAction()
		{
		}
	}
}
