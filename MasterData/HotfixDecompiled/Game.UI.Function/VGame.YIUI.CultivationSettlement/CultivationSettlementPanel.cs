namespace VGame.YIUI.CultivationSettlement
{
	[PanelEvent]
	public sealed class CultivationSettlementPanel : CultivationSettlementPanelBase, IYIUIOpen<MemoryCardDetailData>, IYIUIOpen
	{
		public enum ESequenceTransition
		{
			None,
			BgShow,
			Switch
		}

		public class DoActionCommand : ICommand
		{
			private readonly System.Action _action;

			private readonly System.Action _preAction;

			public ESequenceTransition Transition { get; }

			public DoActionCommand(System.Action action, ESequenceTransition transition = ESequenceTransition.None)
			{
				_action = action;
				Transition = transition;
			}

			public void Execute()
			{
				int num = 0;
				System.Action action = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return;
					case 2:
						action();
						return;
					}
					System.Action action2 = _action;
					if (action2 == null)
					{
						action = action2;
						num = 1;
					}
					else
					{
						action = action2;
						num = 2;
					}
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CloseToLobbyAsync>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationSettlementPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationSettlementPanel cultivationSettlementPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0053;
						default:
						{
							((CultivationSettlementPanel)(cultivationSettlementPanel)).PlayBgHideAnimation();
							((BasePanel)(cultivationSettlementPanel)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
							Scene clientScene = YIUIComponent.ClientScene;
							TraceRt.ViewEnter((497746023));
							ETTask eTTask2 = SystemDomainChangeHelper.GotoLobbyAsync((Scene)(clientScene), (string)(""));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0053;
						}
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0053:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnBtnClickEventInternal>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationSettlementPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationSettlementPanel cultivationSettlementPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 4 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0153;
						default:
							if (cultivationSettlementPanel.u_CurrentOpenView != null)
							{
								num2 = 5;
								continue;
							}
							goto IL_0147;
						case 1:
							((ETTask)(eTTask)).GetResult();
							goto IL_0147;
						case 5:
							((CultivationSettlementPanel)(cultivationSettlementPanel)).MarkCloseTransition();
							eTTask = ((ETTask)(((BaseView)(cultivationSettlementPanel.u_CurrentOpenView)).CloseAsync((((byte)(1))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0153;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							{
								((YIUI_CultivationSettlementComponent)(cultivationSettlementPanel.yiuiCmp)).ExecuteSequence();
								break;
							}
							IL_0153:
							num2 = 1;
							continue;
							IL_0147:
							num2 = 0;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CultivationSettlementPanel <>4__this;

			public MemoryCardDetailData detailData;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationSettlementPanel cultivationSettlementPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 1 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_004d;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_004d;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								cultivationSettlementPanel.yiuiCmp = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_CultivationSettlementComponent>();
								((YIUI_CultivationSettlementComponent)(cultivationSettlementPanel.yiuiCmp)).SetSequence((CommandSequence)(((CultivationSettlementPanel)(cultivationSettlementPanel)).BuildSequence((System.Action)(new System.Action(cultivationSettlementPanel.TryClose)))));
								((YIUI_CultivationSettlementComponent)(cultivationSettlementPanel.yiuiCmp)).SetDetailsData((MemoryCardDetailData)(detailData));
								((YIUI_CultivationSettlementComponent)(cultivationSettlementPanel.yiuiCmp)).ExecuteSequence();
								flag = (byte)(1) != 0;
								break;
							}
							IL_004d:
							num2 = 3;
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayBgShowAnimation>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationSettlementPanel <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__taskList>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationSettlementPanel cultivationSettlementPanel = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						((UIBase)(((CultivationSettlementPanelBase)(cultivationSettlementPanel)).u_UITitle_CultivateSettle)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						<__taskList>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num != 0) ? 1 : 0);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 3:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 0:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00e7;
							default:
								list.Add(((UIAnimationAdapter)(((CultivationSettlementPanelBase)(cultivationSettlementPanel)).u_ComCultivateSettleBgUIAnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0))), (0)));
								list.Add(((CultivationSettlement_Btn)(((CultivationSettlementPanelBase)(cultivationSettlementPanel)).u_UICultivationSettlement_Btn)).PlayShowAnimation());
								list.Add(((Title_CultivateSettle)(((CultivationSettlementPanelBase)(cultivationSettlementPanel)).u_UITitle_CultivateSettle)).PlayShowAnimation());
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_00e7;
							case 2:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_00e7:
								num2 = 2;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num2 = 0;
						while (true)
						{
							switch (num2)
							{
							case 1:
								((IDisposable)<__taskList>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							default:
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									num2 = 1;
									continue;
								}
								break;
							}
							break;
						}
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<__taskList>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<__taskList>5__2 = default;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayBtnHideAnimation>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationSettlementPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationSettlementPanel cultivationSettlementPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((CultivationSettlement_Btn)(((CultivationSettlementPanelBase)(cultivationSettlementPanel)).u_UICultivationSettlement_Btn)).PlayHideAnimation())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00ce;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ce;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00ce:
							num2 = 3;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlaySwitchOutAnimation>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationSettlementPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationSettlementPanel cultivationSettlementPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e5;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((Title_CultivateSettle)(((CultivationSettlementPanelBase)(cultivationSettlementPanel)).u_UITitle_CultivateSettle)).PlaySwitchOutAnimation())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00e5;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00e5:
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

		public YIUI_CultivationSettlementComponent yiuiCmp;

		protected override void Initialize()
		{
			((CultivationSettlement_Btn)(((CultivationSettlementPanelBase)(this)).u_UICultivationSettlement_Btn)).SetBtnAction((UnityAction)(new UnityAction(OnBtnClickEvent)));
			yiuiCmp = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_CultivationSettlementComponent>();
			((YIUI_CultivationSettlementComponent)(yiuiCmp)).SetBgShowAction((Func<ETTask>)(new Func<ETTask>(PlayBgShowAnimation)));
			((YIUI_CultivationSettlementComponent)(yiuiCmp)).SetSwitchOutAction((Func<ETTask>)(new Func<ETTask>(PlaySwitchOutAnimation)));
			((YIUI_CultivationSettlementComponent)(yiuiCmp)).SetBtnHideAction((Func<ETTask>)(new Func<ETTask>(PlayBtnHideAnimation)));
		}

		protected override void OnDestroy()
		{
			int num = 3;
			YIUI_CultivationSettlementComponent yIUI_CultivationSettlementComponent3 = default;
			YIUI_CultivationSettlementComponent yIUI_CultivationSettlementComponent2 = default;
			YIUI_CultivationSettlementComponent yIUI_CultivationSettlementComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 6:
					num = 7;
					continue;
				case 7:
				{
					YIUI_CultivationSettlementComponent yIUI_CultivationSettlementComponent5 = yiuiCmp;
					if (yIUI_CultivationSettlementComponent5 == null)
					{
						yIUI_CultivationSettlementComponent3 = yIUI_CultivationSettlementComponent5;
						num = 8;
					}
					else
					{
						yIUI_CultivationSettlementComponent3 = yIUI_CultivationSettlementComponent5;
						num = 2;
					}
					continue;
				}
				case 4:
					((YIUI_CultivationSettlementComponent)(yIUI_CultivationSettlementComponent2)).SetBgShowAction((Func<ETTask>)(null));
					goto case 6;
				case 8:
					num = 1;
					continue;
				case 1:
				{
					YIUI_CultivationSettlementComponent yIUI_CultivationSettlementComponent4 = yiuiCmp;
					if (yIUI_CultivationSettlementComponent4 == null)
					{
						yIUI_CultivationSettlementComponent = yIUI_CultivationSettlementComponent4;
						num = 0;
					}
					else
					{
						yIUI_CultivationSettlementComponent = yIUI_CultivationSettlementComponent4;
						num = 5;
					}
					continue;
				}
				case 2:
					((YIUI_CultivationSettlementComponent)(yIUI_CultivationSettlementComponent3)).SetSwitchOutAction((Func<ETTask>)(null));
					goto case 8;
				case 5:
					((YIUI_CultivationSettlementComponent)(yIUI_CultivationSettlementComponent)).SetBtnHideAction((Func<ETTask>)(null));
					return;
				}
				((CultivationSettlement_Btn)(((CultivationSettlementPanelBase)(this)).u_UICultivationSettlement_Btn)).RemoveBtnAction((UnityAction)(new UnityAction(OnBtnClickEvent)));
				YIUI_CultivationSettlementComponent yIUI_CultivationSettlementComponent6 = yiuiCmp;
				if (yIUI_CultivationSettlementComponent6 == null)
				{
					yIUI_CultivationSettlementComponent2 = yIUI_CultivationSettlementComponent6;
					num = 6;
				}
				else
				{
					yIUI_CultivationSettlementComponent2 = yIUI_CultivationSettlementComponent6;
					num = 4;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__3))]
		public unsafe ETTask<bool> OnOpen(MemoryCardDetailData detailData)
		{
			<OnOpen>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.detailData = detailData;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnBtnClickEvent()
		{
			((ETTask)(((CultivationSettlementPanel)(this)).OnBtnClickEventInternal())).Coroutine();
		}

		[AsyncStateMachine(typeof(<OnBtnClickEventInternal>d__5))]
		private unsafe ETTask OnBtnClickEventInternal()
		{
			<OnBtnClickEventInternal>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void MarkCloseTransition()
		{
			int num = 0;
			CommandSequence commandSequence = default;
			DoActionCommand doActionCommand = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 4:
					obj = ((CommandSequence)(commandSequence)).PeekNext();
					goto IL_0102;
				case 3:
					num = ((((CultivationSettlementPanel.DoActionCommand)(doActionCommand)).Transition == (ESequenceTransition)(1)) ? 2 : 5);
					continue;
				case 5:
					if (((CultivationSettlementPanel.DoActionCommand)(doActionCommand)).Transition == (ESequenceTransition)2)
					{
						num = 7;
						continue;
					}
					return;
				case 1:
					doActionCommand = obj2 as DoActionCommand;
					if (doActionCommand != null)
					{
						num = 3;
						continue;
					}
					return;
				case 2:
					((YIUI_CultivationSettlementComponent)(yiuiCmp)).MarkBtnHidePending();
					return;
				case 7:
					((YIUI_CultivationSettlementComponent)(yiuiCmp)).MarkSwitchOutPending();
					return;
				case 6:
					{
						obj = null;
						goto IL_0102;
					}
					IL_0102:
					obj2 = obj;
					num = 1;
					continue;
				}
				CommandSequence commandSequence2 = ((YIUI_CultivationSettlementComponent)(yiuiCmp)).Sequence;
				if (commandSequence2 == null)
				{
					commandSequence = commandSequence2;
					num = 6;
				}
				else
				{
					commandSequence = commandSequence2;
					num = 4;
				}
			}
		}

		private void CaseMemoryCardSequenceAction()
		{
			((TMP_Text)(((CultivationSettlementPanelBase)(this)).u_ComTxt_titleTextMeshProUGUI)).text = (string)(Lang.GetText((300244), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
			((ETTask<BaseView>)(((BasePanel)(this)).OpenViewAsync((string)(((ECultivationSettlementPanelViewEnum)(1)/*cast due to constrained. prefix*/).ToString())))).Coroutine();
			((ETTask)(((CultivationSettlement_Btn)(((CultivationSettlementPanelBase)(this)).u_UICultivationSettlement_Btn)).PlayShowAnimation())).Coroutine();
			((CultivationSettlement_Btn)(((CultivationSettlementPanelBase)(this)).u_UICultivationSettlement_Btn)).SetBtnName((string)("下一步"));
		}

		private void TryClose()
		{
			((ETTask)(((CultivationSettlementPanel)(this)).CloseToLobbyAsync())).Coroutine();
		}

		[AsyncStateMachine(typeof(<CloseToLobbyAsync>d__9))]
		private unsafe ETTask CloseToLobbyAsync()
		{
			<CloseToLobbyAsync>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private CommandSequence BuildSequence(System.Action closeAction)
		{
			int num = 12;
			CommandSequence commandSequence = default;
			CultivationSettlementComponent cultivationSettlementComponent = default;
			CultivationComponent cultivationComponent = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((CommandSequence)(commandSequence)).Register((ICommand)(new DoActionCommand(closeAction, (ESequenceTransition)ExprUtility.Multiply((-1691519837), (0)))));
					break;
				case 7:
					((CommandSequence)(commandSequence)).Register((ICommand)(new DoActionCommand(() =>
					{
						((CultivationSettlementPanel)(this)).PlayBgSwitchAnimation((string)(Lang.GetText((300750), (((byte)(0))) != 0)), (string)("确定"));
						ECultivationSettlementPanelViewEnum eCultivationSettlementPanelViewEnum = (ECultivationSettlementPanelViewEnum)2;
						((ETTask<BaseView>)(((BasePanel)(this)).OpenViewAsync((string)(eCultivationSettlementPanelViewEnum.ToString())))).Coroutine();
					}, (ESequenceTransition)2)));
					goto IL_021a;
				case 9:
					((CommandSequence)(commandSequence)).Register((ICommand)(new DoActionCommand(() =>
					{
						((CultivationSettlementPanel)(this)).PrepareBgShow();
						((CultivationSettlementPanel)(this)).SetTitleAndBtnText((string)(Lang.GetText((300237), (((byte)(0))) != 0)), (string)("结束"));
						((YIUI_CultivationSettlementComponent)(yiuiCmp)).MarkBgShowPending();
						ECultivationSettlementPanelViewEnum eCultivationSettlementPanelViewEnum = (ECultivationSettlementPanelViewEnum)3;
						((ETTask<BaseView>)(((BasePanel)(this)).OpenViewAsync((string)(eCultivationSettlementPanelViewEnum.ToString())))).Coroutine();
					}, (ESequenceTransition)(1))));
					((CommandSequence)(commandSequence)).Register((ICommand)(new DoActionCommand(closeAction, (ESequenceTransition)(0))));
					break;
				case 2:
					if (((CultivationSettlementComponent)(cultivationSettlementComponent)).ShouldShowSettleReward())
					{
						num = 1;
						continue;
					}
					goto IL_02fa;
				case 6:
					((CommandSequence)(commandSequence)).Register((ICommand)(new DoActionCommand(() =>
					{
						((CultivationSettlementPanel)(this)).PlayBgSwitchAnimation((string)(Lang.GetText((300237), (((byte)(0))) != 0)), (string)("结束"));
						ECultivationSettlementPanelViewEnum eCultivationSettlementPanelViewEnum = (ECultivationSettlementPanelViewEnum)3;
						((ETTask<BaseView>)(((BasePanel)(this)).OpenViewAsync((string)(eCultivationSettlementPanelViewEnum.ToString())))).Coroutine();
					}, (ESequenceTransition)2)));
					goto IL_025e;
				case 10:
					if (((CultivationSettlementComponent)(cultivationSettlementComponent)).ShouldShowSettleReward())
					{
						num = 6;
						continue;
					}
					goto IL_025e;
				default:
					commandSequence = new CommandSequence();
					cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
					cultivationSettlementComponent = ((CultivationComponent)(cultivationComponent)).SettlementComp();
					((CultivationComponent)(cultivationComponent)).ScriptComp();
					switch (((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).GetScriptType())
					{
					case cfg.Cultivation.EScriptType.Story:
						num = 9;
						continue;
					case cfg.Cultivation.EScriptType.Cultivation:
						num = 11;
						continue;
					case cfg.Cultivation.EScriptType.GrandSlam:
						num = 8;
						continue;
					}
					break;
				case 5:
					((CommandSequence)(commandSequence)).Register((ICommand)(new DoActionCommand(CaseMemoryCardSequenceAction, (ESequenceTransition)(0))));
					goto IL_0324;
				case 3:
					((CommandSequence)(commandSequence)).Register((ICommand)(new DoActionCommand(() =>
					{
						((CultivationSettlementPanel)(this)).PlayBgSwitchAnimation((string)(Lang.GetText((300750), (((byte)(0))) != 0)), (string)("确定"));
						ECultivationSettlementPanelViewEnum eCultivationSettlementPanelViewEnum = (ECultivationSettlementPanelViewEnum)2;
						((ETTask<BaseView>)(((BasePanel)(this)).OpenViewAsync((string)(eCultivationSettlementPanelViewEnum.ToString())))).Coroutine();
					}, (ESequenceTransition)2)));
					goto IL_01fd;
				case 11:
					if (!((CultivationComponent)(cultivationComponent)).GetOpenWithNotEnoughEnergy())
					{
						num = 5;
						continue;
					}
					goto IL_0324;
				case 8:
					((CommandSequence)(commandSequence)).Register((ICommand)(new DoActionCommand(() =>
					{
						((CultivationSettlementPanel)(this)).PrepareBgShow();
						((CultivationSettlementPanel)(this)).SetTitleAndBtnText((string)(Lang.GetText((ExprUtility.Xor((-1088364257), (-1088129821))), (((byte)(0))) != 0)), (string)("确定"));
						((YIUI_CultivationSettlementComponent)(yiuiCmp)).MarkBgShowPending();
						ECultivationSettlementPanelViewEnum eCultivationSettlementPanelViewEnum = (ECultivationSettlementPanelViewEnum)5;
						((ETTask<BaseView>)(((BasePanel)(this)).OpenViewAsync((string)(eCultivationSettlementPanelViewEnum.ToString())))).Coroutine();
					}, (ESequenceTransition)(1))));
					if (((CultivationSettlementPanel)(this)).CycleAssistDataValid())
					{
						num = 3;
						continue;
					}
					goto IL_01fd;
				case 13:
					((CommandSequence)(commandSequence)).Register((ICommand)(new DoActionCommand(() =>
					{
						((CultivationSettlementPanel)(this)).PrepareBgShow();
						((CultivationSettlementPanel)(this)).SetTitleAndBtnText((string)(Lang.GetText((300540), (((byte)(0))) != 0)), (string)("确定"));
						((YIUI_CultivationSettlementComponent)(yiuiCmp)).MarkBgShowPending();
						ECultivationSettlementPanelViewEnum eCultivationSettlementPanelViewEnum = (ECultivationSettlementPanelViewEnum)5;
						((ETTask<BaseView>)(((BasePanel)(this)).OpenViewAsync((string)(eCultivationSettlementPanelViewEnum.ToString())))).Coroutine();
					}, (ESequenceTransition)(1))));
					if (((CultivationSettlementPanel)(this)).CycleAssistDataValid())
					{
						num = 7;
						continue;
					}
					goto IL_021a;
				case 0:
					((CommandSequence)(commandSequence)).Register((ICommand)(new DoActionCommand(closeAction, (ESequenceTransition)(0))));
					break;
				case 1:
					{
						((CommandSequence)(commandSequence)).Register((ICommand)(new DoActionCommand(() =>
						{
							((CultivationSettlementPanel)(this)).PlayBgSwitchAnimation((string)(Lang.GetText((300237), (((byte)(0))) != 0)), (string)("结束"));
							ECultivationSettlementPanelViewEnum eCultivationSettlementPanelViewEnum = (ECultivationSettlementPanelViewEnum)3;
							((ETTask<BaseView>)(((BasePanel)(this)).OpenViewAsync((string)(eCultivationSettlementPanelViewEnum.ToString())))).Coroutine();
						}, (ESequenceTransition)2)));
						goto IL_02fa;
					}
					IL_02fa:
					num = 0;
					continue;
					IL_01fd:
					num = 2;
					continue;
					IL_0324:
					num = 13;
					continue;
					IL_021a:
					num = 10;
					continue;
					IL_025e:
					num = 4;
					continue;
				}
				break;
			}
			return commandSequence;
		}

		private void SetTitleAndBtnText(string title, string btnText)
		{
			((Title_CultivateSettle)(((CultivationSettlementPanelBase)(this)).u_UITitle_CultivateSettle)).SetTitle((string)(title));
			((CultivationSettlement_Btn)(((CultivationSettlementPanelBase)(this)).u_UICultivationSettlement_Btn)).SetBtnName((string)(btnText));
		}

		private void PrepareBgShow()
		{
			((GameObject)(((UnityEngine.Component)(((CultivationSettlementPanelBase)(this)).u_ComBg_SwitchRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
			((UIBase)(((CultivationSettlementPanelBase)(this)).u_UITitle_CultivateSettle)).SetActive((((byte)(0))) != 0);
		}

		[AsyncStateMachine(typeof(<PlayBgShowAnimation>d__13))]
		private unsafe ETTask PlayBgShowAnimation()
		{
			<PlayBgShowAnimation>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlaySwitchOutAnimation>d__14))]
		private unsafe ETTask PlaySwitchOutAnimation()
		{
			<PlaySwitchOutAnimation>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayBtnHideAnimation>d__15))]
		private unsafe ETTask PlayBtnHideAnimation()
		{
			<PlayBtnHideAnimation>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void PlayBgSwitchAnimation(string title, string btnText)
		{
			((CultivationSettlementPanel)(this)).SetTitleAndBtnText((string)(title), (string)(btnText));
			((ETTask)(((CultivationSettlement_Btn)(((CultivationSettlementPanelBase)(this)).u_UICultivationSettlement_Btn)).PlaySwitchAnimation())).Coroutine();
			((ETTask)(((Title_CultivateSettle)(((CultivationSettlementPanelBase)(this)).u_UITitle_CultivateSettle)).PlaySwitchAnimation())).Coroutine();
		}

		private void PlayBgHideAnimation()
		{
			((ETTask)(((UIAnimationAdapter)(((CultivationSettlementPanelBase)(this)).u_ComCultivateSettleBgUIAnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Xor((-2097817526), (-2097817525))), (ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
			((ETTask)(((CultivationSettlement_Btn)(((CultivationSettlementPanelBase)(this)).u_UICultivationSettlement_Btn)).PlayHideAnimation())).Coroutine();
			((ETTask)(((Title_CultivateSettle)(((CultivationSettlementPanelBase)(this)).u_UITitle_CultivateSettle)).PlayHideAnimation())).Coroutine();
		}

		private bool CycleAssistDataValid()
		{
			int num = 5;
			List<Item_AssistCardData> list2 = default;
			object obj4 = default;
			List<Item_AssistCardData> list = default;
			CultivationCycleSettleData cultivationCycleSettleData2 = default;
			CultivationCycleSettleData cultivationCycleSettleData6 = default;
			CultivationCycleSettleData cultivationCycleSettleData5 = default;
			CultivationCycleSettleData cultivationCycleSettleData4 = default;
			object obj3 = default;
			while (true)
			{
				CultivationCycleSettleData cultivationCycleSettleData;
				object obj2;
				object obj;
				switch (num)
				{
				case 9:
					list2 = (List<Item_AssistCardData>)obj4;
					if (list != null && list2 != null)
					{
						num = 1;
						continue;
					}
					goto IL_0052;
				case 4:
					if (list.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 2;
						continue;
					}
					goto IL_0052;
				case 6:
					cultivationCycleSettleData = cultivationCycleSettleData2;
					obj2 = cultivationCycleSettleData6.OriginAssistCards;
					goto IL_012d;
				case 1:
					if (list.Count == list2.Count)
					{
						num = 4;
						continue;
					}
					goto IL_0052;
				case 8:
					obj = cultivationCycleSettleData5.UpgradeAssistCards;
					goto IL_0156;
				case 7:
				{
					CultivationCycleSettleData cultivationCycleSettleData3 = cultivationCycleSettleData4;
					list = (List<Item_AssistCardData>)obj3;
					if (cultivationCycleSettleData3 == null)
					{
						cultivationCycleSettleData5 = cultivationCycleSettleData3;
						num = 0;
					}
					else
					{
						cultivationCycleSettleData5 = cultivationCycleSettleData3;
						num = 8;
					}
					continue;
				}
				case 10:
					cultivationCycleSettleData = cultivationCycleSettleData2;
					obj2 = null;
					goto IL_012d;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					obj = null;
					goto IL_0156;
				case 3:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0052:
					num = 3;
					continue;
					IL_0156:
					obj4 = obj;
					num = 9;
					continue;
					IL_012d:
					obj3 = obj2;
					cultivationCycleSettleData4 = cultivationCycleSettleData;
					num = 7;
					continue;
				}
				CultivationCycleSettleData cultivationCycleSettleData7 = ((CultivationSettlementComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).SettlementComp())).GetCycleData();
				if (cultivationCycleSettleData7 == null)
				{
					cultivationCycleSettleData6 = cultivationCycleSettleData7;
					cultivationCycleSettleData2 = cultivationCycleSettleData7;
					num = 10;
				}
				else
				{
					cultivationCycleSettleData6 = cultivationCycleSettleData7;
					cultivationCycleSettleData2 = cultivationCycleSettleData7;
					num = 6;
				}
			}
		}
	}
}
