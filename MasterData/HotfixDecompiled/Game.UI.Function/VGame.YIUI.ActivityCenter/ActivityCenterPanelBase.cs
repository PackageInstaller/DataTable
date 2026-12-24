namespace VGame.YIUI.ActivityCenter
{
	public abstract class ActivityCenterPanelBase : BasePanel
	{
		public const string PkgName = "ActivityCenter";

		public const string ResName = "ActivityCenterPanel";

		public const string ResLoadPath = "VGameUI/ActivityCenter/Prefabs/ActivityCenterPanel.prefab";

		public static string Bg_Activity_VtuberBless = "VGameUI/ActivityCenter/Prefabs/DependentRes/Bg_Activity_VtuberBless.prefab";

		public static string Item_Active_AssistCard = "VGameUI/ActivityCenter/Prefabs/DependentRes/Item_Active_AssistCard.prefab";

		public static string Item_DailyActivity_Task = "VGameUI/ActivityCenter/Prefabs/DependentRes/Item_DailyActivity_Task.prefab";

		public static string Item_ManualDays = "VGameUI/ActivityCenter/Prefabs/DependentRes/Item_ManualDays.prefab";

		public static string Item_ManualTask = "VGameUI/ActivityCenter/Prefabs/DependentRes/Item_ManualTask.prefab";

		public static string Item_Manual_CardRarity = "VGameUI/ActivityCenter/Prefabs/DependentRes/Item_Manual_CardRarity.prefab";

		public static string Item_Manual_DailyBonus = "VGameUI/ActivityCenter/Prefabs/DependentRes/Item_Manual_DailyBonus.prefab";

		public static string Item_SevenLogin_1 = "VGameUI/ActivityCenter/Prefabs/DependentRes/Item_SevenLogin_1.prefab";

		public static string Item_SevenLogin_2 = "VGameUI/ActivityCenter/Prefabs/DependentRes/Item_SevenLogin_2.prefab";

		public static string Item_SevenLogin_3 = "VGameUI/ActivityCenter/Prefabs/DependentRes/Item_SevenLogin_3.prefab";

		public static string Item_TabActivity = "VGameUI/ActivityCenter/Prefabs/DependentRes/Item_TabActivity.prefab";

		public static string Item_VtuberChallenge_Btn_1 = "VGameUI/ActivityCenter/Prefabs/DependentRes/Item_VtuberChallenge_Btn_1.prefab";

		public static string Item_VtuberChallenge_Btn_2 = "VGameUI/ActivityCenter/Prefabs/DependentRes/Item_VtuberChallenge_Btn_2.prefab";

		public static string Item_VtuberChallenge_Privilege = "VGameUI/ActivityCenter/Prefabs/DependentRes/Item_VtuberChallenge_Privilege.prefab";

		public static string Item_VtuberChallenge_Reward = "VGameUI/ActivityCenter/Prefabs/DependentRes/Item_VtuberChallenge_Reward.prefab";

		public static string Item_VtuberChallenge_Tips = "VGameUI/ActivityCenter/Prefabs/DependentRes/Item_VtuberChallenge_Tips.prefab";

		public static string Item_VtuberChallenge_Title = "VGameUI/ActivityCenter/Prefabs/DependentRes/Item_VtuberChallenge_Title.prefab";

		public static string Btn_MenuPath = "VGameUI/Common/Prefabs/Item/Btn_Menu.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => -649406715;

		public override bool PanelUseNewTransition => (byte)(1) != 0;

		public override EPanelCoverType PanelCoverType => (EPanelCoverType)(0);

		public UIAnimationAdapter u_ComActivityCenterPanelUIAnimationAdapter { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComLoopScrollVerticalLoopVerticalScrollRect { get; private set; }

		public Panel_Back u_UIPanel_Back { get; private set; }

		public UIEventP0 u_EventClose { get; private set; }

		protected UIEventHandleP0 u_EventCloseHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Bg_Activity_VtuberBless);
			lstRes.Add(Item_Active_AssistCard);
			lstRes.Add(Item_DailyActivity_Task);
			lstRes.Add(Item_ManualDays);
			lstRes.Add(Item_ManualTask);
			lstRes.Add(Item_Manual_CardRarity);
			lstRes.Add(Item_Manual_DailyBonus);
			lstRes.Add(Item_SevenLogin_1);
			lstRes.Add(Item_SevenLogin_2);
			lstRes.Add(Item_SevenLogin_3);
			lstRes.Add(Item_TabActivity);
			lstRes.Add(Item_VtuberChallenge_Btn_1);
			lstRes.Add(Item_VtuberChallenge_Btn_2);
			lstRes.Add(Item_VtuberChallenge_Privilege);
			lstRes.Add(Item_VtuberChallenge_Reward);
			lstRes.Add(Item_VtuberChallenge_Tips);
			lstRes.Add(Item_VtuberChallenge_Title);
			lstRes.Add(Btn_MenuPath);
		}

		protected sealed override void UIBind()
		{
			((ActivityCenterPanelBase)(this)).u_ComActivityCenterPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComActivityCenterPanelUIAnimationAdapter")));
			((ActivityCenterPanelBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComLoopScrollVerticalLoopVerticalScrollRect")));
			((ActivityCenterPanelBase)(this)).u_EventClose = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClose")));
			((ActivityCenterPanelBase)(this)).u_EventCloseHandle = (UIEventHandleP0)(((UIEventP0)(((ActivityCenterPanelBase)(this)).u_EventClose)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCloseAction))));
			((ActivityCenterPanelBase)(this)).u_UIPanel_Back = (Panel_Back)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Panel_Back>((string)("Panel_Back")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((ActivityCenterPanelBase)(this)).u_EventClose)).Remove((UIEventHandleP0)(((ActivityCenterPanelBase)(this)).u_EventCloseHandle));
		}

		protected virtual void OnEventCloseAction()
		{
		}
	}
}
