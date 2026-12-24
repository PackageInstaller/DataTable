namespace VGame.YIUI.DungeonSummary
{
	public abstract class DungeonSummaryPanelBase : BasePanel
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventClickTeamAction>d__115 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_006e;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_006e;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_006e:
							num2 = 2;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public const string PkgName = "DungeonSummary";

		public const string ResName = "DungeonSummaryPanel";

		public const string ResLoadPath = "VGameUI/DungeonSummary/Prefabs/DungeonSummaryPanel.prefab";

		public static string Item_Dungeon_TeamSlot = "VGameUI/DungeonSummary/Prefabs/DependentRes/Item_Dungeon_TeamSlot.prefab";

		public static string Item_Summary_Tab = "VGameUI/DungeonSummary/Prefabs/DependentRes/Item_Summary_Tab.prefab";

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

		public UIAnimationAdapter u_ComDungeonSummaryPanelUIAnimationAdapter { get; private set; }

		public UIAnimationAdapter u_ComDungeonBgUIAnimationAdapter { get; private set; }

		public Image u_ComImg_TeamLogoImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_TeamNameTextMeshProUGUI { get; private set; }

		public YIUIMatchUIElementSlot u_ComSlot_TeamMemberYIUIMatchUIElementSlot { get; private set; }

		public YIUIMatchUIElementSlot u_ComSlot_SpecialityYIUIMatchUIElementSlot { get; private set; }

		public RectTransform u_ComNode_CommissionTimeRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_TimeTextMeshProUGUI { get; private set; }

		public RectTransform u_ComEnergyRectTransform { get; private set; }

		public Panel_Back u_UIPanel_Back { get; private set; }

		public Btn_Common_Big u_UIBtn_Adjust { get; private set; }

		public Btn_Common_Big u_UIBtn_Go { get; private set; }

		public Item_Consume u_UIItem_Consume_Main { get; private set; }

		public Item_RedTips_Small u_UIItem_RedTips_Small { get; private set; }

		public Item_Summary_Tab u_UIItem_Tab_1 { get; private set; }

		public Item_Summary_Tab u_UIItem_Tab_2 { get; private set; }

		public Item_Summary_Tab u_UIItem_Tab_3 { get; private set; }

		public Item_Summary_Tab u_UIItem_Tab_4 { get; private set; }

		public List<Btn_Common_Big> Btn_Common_BigList { get; private set; }

		public List<Item_Summary_Tab> Item_Summary_TabList { get; private set; }

		public UITaskEventP0 u_EventClickTeam { get; private set; }

		protected UITaskEventHandleP0 u_EventClickTeamHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Item_Dungeon_TeamSlot);
			lstRes.Add(Item_Summary_Tab);
			lstRes.Add(Btn_MenuPath);
		}

		protected sealed override void UIBind()
		{
			((DungeonSummaryPanelBase)(this)).u_ComDungeonSummaryPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComDungeonSummaryPanelUIAnimationAdapter")));
			((DungeonSummaryPanelBase)(this)).u_ComDungeonBgUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComDungeonBgUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[1];
			array[0] = ((DungeonSummaryPanelBase)(this)).u_ComDungeonBgUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((DungeonSummaryPanelBase)(this)).u_ComImg_TeamLogoImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_TeamLogoImage")));
			((DungeonSummaryPanelBase)(this)).u_ComTxt_TeamNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TeamNameTextMeshProUGUI")));
			((DungeonSummaryPanelBase)(this)).u_ComSlot_TeamMemberYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_TeamMemberYIUIMatchUIElementSlot")));
			((DungeonSummaryPanelBase)(this)).u_ComSlot_SpecialityYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_SpecialityYIUIMatchUIElementSlot")));
			((DungeonSummaryPanelBase)(this)).u_ComNode_CommissionTimeRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_CommissionTimeRectTransform")));
			((DungeonSummaryPanelBase)(this)).u_ComTxt_TimeTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TimeTextMeshProUGUI")));
			((DungeonSummaryPanelBase)(this)).u_ComEnergyRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComEnergyRectTransform")));
			((DungeonSummaryPanelBase)(this)).u_EventClickTeam = (UITaskEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UITaskEventP0>((string)("u_EventClickTeam")));
			((DungeonSummaryPanelBase)(this)).u_EventClickTeamHandle = (UITaskEventHandleP0)(((UITaskEventP0)(((DungeonSummaryPanelBase)(this)).u_EventClickTeam)).Add((UITaskEventDelegate)(new UITaskEventDelegate(OnEventClickTeamAction))));
			((DungeonSummaryPanelBase)(this)).u_UIPanel_Back = (Panel_Back)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Panel_Back>((string)("Panel_Back")));
			((DungeonSummaryPanelBase)(this)).u_UIBtn_Adjust = (Btn_Common_Big)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Big>((string)("Btn_Adjust")));
			((DungeonSummaryPanelBase)(this)).u_UIBtn_Go = (Btn_Common_Big)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Big>((string)("Btn_Go")));
			((DungeonSummaryPanelBase)(this)).u_UIItem_Consume_Main = (Item_Consume)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Consume>((string)("Item_Consume_Main")));
			((DungeonSummaryPanelBase)(this)).u_UIItem_RedTips_Small = (Item_RedTips_Small)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_RedTips_Small>((string)("Item_RedTips_Small")));
			((DungeonSummaryPanelBase)(this)).u_UIItem_Tab_1 = (Item_Summary_Tab)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Summary_Tab>((string)("Item_Tab_1")));
			((DungeonSummaryPanelBase)(this)).u_UIItem_Tab_2 = (Item_Summary_Tab)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Summary_Tab>((string)("Item_Tab_2")));
			((DungeonSummaryPanelBase)(this)).u_UIItem_Tab_3 = (Item_Summary_Tab)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Summary_Tab>((string)("Item_Tab_3")));
			((DungeonSummaryPanelBase)(this)).u_UIItem_Tab_4 = (Item_Summary_Tab)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Summary_Tab>((string)("Item_Tab_4")));
			((DungeonSummaryPanelBase)(this)).Btn_Common_BigList = (List<Btn_Common_Big>)(new List<Btn_Common_Big>(2)
			{
				((DungeonSummaryPanelBase)(this)).u_UIBtn_Adjust,
				((DungeonSummaryPanelBase)(this)).u_UIBtn_Go
			});
			((DungeonSummaryPanelBase)(this)).Item_Summary_TabList = (List<Item_Summary_Tab>)(new List<Item_Summary_Tab>(4)
			{
				((DungeonSummaryPanelBase)(this)).u_UIItem_Tab_1,
				((DungeonSummaryPanelBase)(this)).u_UIItem_Tab_2,
				((DungeonSummaryPanelBase)(this)).u_UIItem_Tab_3,
				((DungeonSummaryPanelBase)(this)).u_UIItem_Tab_4
			});
		}

		protected sealed override void UnUIBind()
		{
			((UITaskEventP0)(((DungeonSummaryPanelBase)(this)).u_EventClickTeam)).Remove((UITaskEventHandleP0)(((DungeonSummaryPanelBase)(this)).u_EventClickTeamHandle));
		}

		[AsyncStateMachine(typeof(<OnEventClickTeamAction>d__115))]
		protected unsafe virtual ETTask OnEventClickTeamAction()
		{
			<OnEventClickTeamAction>d__115 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
