namespace VGame.YIUI.BattleSettlementOutcome
{
	public abstract class BattleSettlementOutcomePanelBase : BasePanel
	{
		public enum EWinOrLose
		{
			Victory,
			Defeat,
			PerfectVictory,
			CrushingDefeat
		}

		public enum EAnimation
		{
			Victory,
			Defeat,
			PerfectVictory,
			CrushingDefeat
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventCloseAction>d__67 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a2;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00a2;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00a2:
							num2 = 1;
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
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		public const string PkgName = "BattleSettlementOutcome";

		public const string ResName = "BattleSettlementOutcomePanel";

		public const string ResLoadPath = "VGameUI/BattleSettlementOutcome/Prefabs/BattleSettlementOutcomePanel.prefab";

		public static string BattleSettleScene = "VGameUI/BattleSettlementOutcome/Prefabs/DependentRes/BattleSettleScene.prefab";

		public static string BattleSettlementOutcomeRewardItem = "VGameUI/BattleSettlementOutcome/Prefabs/DependentRes/Item/BattleSettlementOutcomeRewardItem.prefab";

		public static string BattleSettlementOutcomeUnlockItem = "VGameUI/BattleSettlementOutcome/Prefabs/DependentRes/Item/BattleSettlementOutcomeUnlockItem.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)36;

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => -649406715;

		public UIStateBinder u_ComWinOrLose { get; private set; }

		public UIStateBinder u_ComAnimation { get; private set; }

		public UIAnimationAdapter u_ComBattleSettlementOutcomePanelUIAnimationAdapter { get; private set; }

		public RectTransform u_ComContainer_RewardsRectTransform { get; private set; }

		public VerticalLayoutGroup u_ComContainer_RewardsVerticalLayoutGroup { get; private set; }

		public YIUIMatchUIElementSlot u_ComContainer_RewardsYIUIMatchUIElementSlot { get; private set; }

		public RectTransform u_ComContainer_UnlocksRectTransform { get; private set; }

		public VerticalLayoutGroup u_ComContainer_UnlocksVerticalLayoutGroup { get; private set; }

		public YIUIMatchUIElementSlot u_ComContainer_UnlocksYIUIMatchUIElementSlot { get; private set; }

		public UITaskEventP0 u_EventClose { get; private set; }

		protected UITaskEventHandleP0 u_EventCloseHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(BattleSettleScene);
			lstRes.Add(BattleSettlementOutcomeRewardItem);
			lstRes.Add(BattleSettlementOutcomeUnlockItem);
		}

		protected sealed override void UIBind()
		{
			((BattleSettlementOutcomePanelBase)(this)).u_ComWinOrLose = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComWinOrLose")));
			((BattleSettlementOutcomePanelBase)(this)).u_ComAnimation = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComAnimation")));
			((BattleSettlementOutcomePanelBase)(this)).u_ComBattleSettlementOutcomePanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComBattleSettlementOutcomePanelUIAnimationAdapter")));
			((BattleSettlementOutcomePanelBase)(this)).u_ComContainer_RewardsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComContainer_RewardsRectTransform")));
			((BattleSettlementOutcomePanelBase)(this)).u_ComContainer_RewardsVerticalLayoutGroup = (VerticalLayoutGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<VerticalLayoutGroup>((string)("u_ComContainer_RewardsVerticalLayoutGroup")));
			((BattleSettlementOutcomePanelBase)(this)).u_ComContainer_RewardsYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComContainer_RewardsYIUIMatchUIElementSlot")));
			((BattleSettlementOutcomePanelBase)(this)).u_ComContainer_UnlocksRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComContainer_UnlocksRectTransform")));
			((BattleSettlementOutcomePanelBase)(this)).u_ComContainer_UnlocksVerticalLayoutGroup = (VerticalLayoutGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<VerticalLayoutGroup>((string)("u_ComContainer_UnlocksVerticalLayoutGroup")));
			((BattleSettlementOutcomePanelBase)(this)).u_ComContainer_UnlocksYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComContainer_UnlocksYIUIMatchUIElementSlot")));
			((BattleSettlementOutcomePanelBase)(this)).u_EventClose = (UITaskEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UITaskEventP0>((string)("u_EventClose")));
			((BattleSettlementOutcomePanelBase)(this)).u_EventCloseHandle = (UITaskEventHandleP0)(((UITaskEventP0)(((BattleSettlementOutcomePanelBase)(this)).u_EventClose)).Add((UITaskEventDelegate)(new UITaskEventDelegate(OnEventCloseAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UITaskEventP0)(((BattleSettlementOutcomePanelBase)(this)).u_EventClose)).Remove((UITaskEventHandleP0)(((BattleSettlementOutcomePanelBase)(this)).u_EventCloseHandle));
		}

		[AsyncStateMachine(typeof(<OnEventCloseAction>d__67))]
		protected unsafe virtual ETTask OnEventCloseAction()
		{
			<OnEventCloseAction>d__67 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public virtual void ApplyStateWinOrLose(EWinOrLose stateEnum)
		{
			((UIStateBinder)(((BattleSettlementOutcomePanelBase)(this)).u_ComWinOrLose)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateAnimation(EAnimation stateEnum)
		{
			((UIStateBinder)(((BattleSettlementOutcomePanelBase)(this)).u_ComAnimation)).ApplyState(((int)stateEnum));
		}
	}
}
