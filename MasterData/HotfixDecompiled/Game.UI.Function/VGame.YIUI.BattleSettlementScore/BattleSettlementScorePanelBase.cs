namespace VGame.YIUI.BattleSettlementScore
{
	public abstract class BattleSettlementScorePanelBase : BasePanel
	{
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

		public const string PkgName = "BattleSettlementScore";

		public const string ResName = "BattleSettlementScorePanel";

		public const string ResLoadPath = "VGameUI/BattleSettlementScore/Prefabs/BattleSettlementScorePanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)36;

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		protected override float CachePanelTime => -649406715;

		public override bool PanelUseNewTransition => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public override EPanelCoverType PanelCoverType => (EPanelCoverType)ExprUtility.Xor((-2097817526), (-2097817525));

		public UIAnimationAdapter u_ComBattleSettlementScorePanelUIAnimationAdapter { get; private set; }

		public Image u_ComImg_mvpImage { get; private set; }

		public Image u_ComImg_svpImage { get; private set; }

		public RawImage u_ComPreviewRawImageRawImage { get; private set; }

		public BattleSettlementScoreCharacter u_UICharacter_0 { get; private set; }

		public BattleSettlementScoreCharacter u_UICharacter_1 { get; private set; }

		public BattleSettlementScoreCharacter u_UICharacter_2 { get; private set; }

		public Btn_Battle_CommonSmall u_UIBtn_Battle_CommonSmall { get; private set; }

		public List<BattleSettlementScoreCharacter> BattleSettlementScoreCharacterList { get; private set; }

		public UITaskEventP0 u_EventClose { get; private set; }

		protected UITaskEventHandleP0 u_EventCloseHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((BattleSettlementScorePanelBase)(this)).u_ComBattleSettlementScorePanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComBattleSettlementScorePanelUIAnimationAdapter")));
			((BattleSettlementScorePanelBase)(this)).u_ComImg_mvpImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_mvpImage")));
			((BattleSettlementScorePanelBase)(this)).u_ComImg_svpImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_svpImage")));
			((BattleSettlementScorePanelBase)(this)).u_ComPreviewRawImageRawImage = (RawImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RawImage>((string)("u_ComPreviewRawImageRawImage")));
			((BattleSettlementScorePanelBase)(this)).u_EventClose = (UITaskEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UITaskEventP0>((string)("u_EventClose")));
			((BattleSettlementScorePanelBase)(this)).u_EventCloseHandle = (UITaskEventHandleP0)(((UITaskEventP0)(((BattleSettlementScorePanelBase)(this)).u_EventClose)).Add((UITaskEventDelegate)(new UITaskEventDelegate(OnEventCloseAction))));
			((BattleSettlementScorePanelBase)(this)).u_UICharacter_0 = (BattleSettlementScoreCharacter)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<BattleSettlementScoreCharacter>((string)("Character_0")));
			((BattleSettlementScorePanelBase)(this)).u_UICharacter_1 = (BattleSettlementScoreCharacter)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<BattleSettlementScoreCharacter>((string)("Character_1")));
			((BattleSettlementScorePanelBase)(this)).u_UICharacter_2 = (BattleSettlementScoreCharacter)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<BattleSettlementScoreCharacter>((string)("Character_2")));
			((BattleSettlementScorePanelBase)(this)).u_UIBtn_Battle_CommonSmall = (Btn_Battle_CommonSmall)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Battle_CommonSmall>((string)("Btn_Battle_CommonSmall")));
			((BattleSettlementScorePanelBase)(this)).BattleSettlementScoreCharacterList = (List<BattleSettlementScoreCharacter>)(new List<BattleSettlementScoreCharacter>(3)
			{
				((BattleSettlementScorePanelBase)(this)).u_UICharacter_0,
				((BattleSettlementScorePanelBase)(this)).u_UICharacter_1,
				((BattleSettlementScorePanelBase)(this)).u_UICharacter_2
			});
		}

		protected sealed override void UnUIBind()
		{
			((UITaskEventP0)(((BattleSettlementScorePanelBase)(this)).u_EventClose)).Remove((UITaskEventHandleP0)(((BattleSettlementScorePanelBase)(this)).u_EventCloseHandle));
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
	}
}
