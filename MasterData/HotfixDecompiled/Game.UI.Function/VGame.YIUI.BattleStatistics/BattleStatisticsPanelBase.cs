namespace VGame.YIUI.BattleStatistics
{
	public abstract class BattleStatisticsPanelBase : BasePanel
	{
		public enum EVictoryOrDefeat
		{
			Victory,
			Defeat
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventCloseAction>d__63 : IAsyncStateMachine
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
					int num2 = ((num == 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0044;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0044;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0044:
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
					<>1__state = -2;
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

		public const string PkgName = "BattleStatistics";

		public const string ResName = "BattleStatisticsPanel";

		public const string ResLoadPath = "VGameUI/BattleStatistics/Prefabs/BattleStatisticsPanel.prefab";

		public static string BattleStatisticsBuffTokenItem = "VGameUI/BattleStatistics/Prefabs/DependentRes/Item/BattleStatisticsBuffTokenItem.prefab";

		public static string BattleStatisticsCharacterItem = "VGameUI/BattleStatistics/Prefabs/DependentRes/Item/BattleStatisticsCharacterItem.prefab";

		public static string BattleStatisticsSkillItem = "VGameUI/BattleStatistics/Prefabs/DependentRes/Item/BattleStatisticsSkillItem.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => -649406715;

		public override bool PanelUseNewTransition => (byte)(1) != 0;

		public override EPanelCoverType PanelCoverType => (EPanelCoverType)(0);

		public UIStateBinder u_ComVictoryOrDefeat { get; private set; }

		public UIAnimationAdapter u_ComBattleStatisticsPanelUIAnimationAdapter { get; private set; }

		public RectTransform u_ComCharacterSkillContainerRectTransform { get; private set; }

		public BattleStatisticsCharacterSkillGroup u_UIBattleStatisticsCharacterSkillGroup { get; private set; }

		public BattleStatisticsCharacterSkillGroup u_UIBattleStatisticsCharacterSkillGroup_1 { get; private set; }

		public BattleStatisticsCharacterSkillGroup u_UIBattleStatisticsCharacterSkillGroup_2 { get; private set; }

		public List<BattleStatisticsCharacterSkillGroup> BattleStatisticsCharacterSkillGroupList { get; private set; }

		public UITaskEventP0 u_EventClose { get; private set; }

		protected UITaskEventHandleP0 u_EventCloseHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(BattleStatisticsBuffTokenItem);
			lstRes.Add(BattleStatisticsCharacterItem);
			lstRes.Add(BattleStatisticsSkillItem);
		}

		protected sealed override void UIBind()
		{
			((BattleStatisticsPanelBase)(this)).u_ComVictoryOrDefeat = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComVictoryOrDefeat")));
			((BattleStatisticsPanelBase)(this)).u_ComBattleStatisticsPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComBattleStatisticsPanelUIAnimationAdapter")));
			((BattleStatisticsPanelBase)(this)).u_ComCharacterSkillContainerRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCharacterSkillContainerRectTransform")));
			((BattleStatisticsPanelBase)(this)).u_EventClose = (UITaskEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UITaskEventP0>((string)("u_EventClose")));
			((BattleStatisticsPanelBase)(this)).u_EventCloseHandle = (UITaskEventHandleP0)(((UITaskEventP0)(((BattleStatisticsPanelBase)(this)).u_EventClose)).Add((UITaskEventDelegate)(new UITaskEventDelegate(OnEventCloseAction))));
			((BattleStatisticsPanelBase)(this)).u_UIBattleStatisticsCharacterSkillGroup = (BattleStatisticsCharacterSkillGroup)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<BattleStatisticsCharacterSkillGroup>((string)("BattleStatisticsCharacterSkillGroup")));
			((BattleStatisticsPanelBase)(this)).u_UIBattleStatisticsCharacterSkillGroup_1 = (BattleStatisticsCharacterSkillGroup)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<BattleStatisticsCharacterSkillGroup>((string)("BattleStatisticsCharacterSkillGroup_1")));
			((BattleStatisticsPanelBase)(this)).u_UIBattleStatisticsCharacterSkillGroup_2 = (BattleStatisticsCharacterSkillGroup)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<BattleStatisticsCharacterSkillGroup>((string)("BattleStatisticsCharacterSkillGroup_2")));
			((BattleStatisticsPanelBase)(this)).BattleStatisticsCharacterSkillGroupList = (List<BattleStatisticsCharacterSkillGroup>)(new List<BattleStatisticsCharacterSkillGroup>(3)
			{
				((BattleStatisticsPanelBase)(this)).u_UIBattleStatisticsCharacterSkillGroup,
				((BattleStatisticsPanelBase)(this)).u_UIBattleStatisticsCharacterSkillGroup_1,
				((BattleStatisticsPanelBase)(this)).u_UIBattleStatisticsCharacterSkillGroup_2
			});
		}

		protected sealed override void UnUIBind()
		{
			((UITaskEventP0)(((BattleStatisticsPanelBase)(this)).u_EventClose)).Remove((UITaskEventHandleP0)(((BattleStatisticsPanelBase)(this)).u_EventCloseHandle));
		}

		[AsyncStateMachine(typeof(<OnEventCloseAction>d__63))]
		protected unsafe virtual ETTask OnEventCloseAction()
		{
			<OnEventCloseAction>d__63 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public virtual void ApplyStateVictoryOrDefeat(EVictoryOrDefeat stateEnum)
		{
			((UIStateBinder)(((BattleStatisticsPanelBase)(this)).u_ComVictoryOrDefeat)).ApplyState(((int)stateEnum));
		}
	}
}
