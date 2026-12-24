namespace VGame.YIUI.PVPMainEntrance
{
	[PanelEvent]
	public sealed class PVPMainEntrancePanel : PVPMainEntrancePanelBase, IYIUIOpen<int>, IYIUIOpen
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass38_0
		{
			public PVPMainEntrancePanel <>4__this;

			public bool noTicket;

			internal void <OnStartBalanceAsync>b__0()
			{
				((PVPMainEntrancePanel)(<>4__this)).OnBalanceEnterConfirmed(((noTicket ? ((byte)1) : ((byte)0))) != 0);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <AwaitTween>d__60 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Tween tween;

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
							goto IL_00b4;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
						{
							ETTask eTTask2 = ETTask.Create((((byte)(1))) != 0);
							((Tween)(tween)).OnKill((TweenCallback)(new TweenCallback(eTTask2.SetResult)));
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00b4;
						}
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00b4:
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
		private struct <BackToLobbyAsync>d__22 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HomePanel((string)("LobbyPanel"), (((byte)(1))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_008c;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_008c;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_008c:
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
		private struct <FadeDecorAsync>d__56 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPMainEntrancePanel <>4__this;

			public float alpha;

			public float duration;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVPMainEntrancePanel pVPMainEntrancePanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(PVPMainEntrancePanel.AwaitTween((Tween)(((DG.Tweening.Sequence)(((DG.Tweening.Sequence)(((DG.Tweening.Sequence)(((DG.Tweening.Sequence)(DOTween.Sequence())).Join((Tween)(((CanvasGroup)(((PVPMainEntrancePanelBase)(pVPMainEntrancePanel)).u_ComPanel_TitleCanvasGroup)).DOFade((alpha), (duration)))))).Join((Tween)(((CanvasGroup)(((PVPMainEntrancePanelBase)(pVPMainEntrancePanel)).u_ComImg_VX_GlowCanvasGroup)).DOFade((alpha), (duration)))))).Join((Tween)(((Image)(((PVPMainEntrancePanelBase)(pVPMainEntrancePanel)).u_ComImg_Deco_3Image)).DOFade((pVPMainEntrancePanel._deco3Alpha * alpha), (duration)))))).SetLink((GameObject)(pVPMainEntrancePanel.OwnerGameObject)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0116;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0116;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0116:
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
		private struct <OnOpen>d__27 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PVPMainEntrancePanel <>4__this;

			public int mode;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVPMainEntrancePanel pVPMainEntrancePanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 8 : 4);
					int num3 = default;
					ETTask<bool> eTTask = default;
					PVPArenaComponent pVPArenaComponent = default;
					while (true)
					{
						int num4;
						switch (num2)
						{
						case 3:
							num4 = 0;
							goto IL_0251;
						case 0:
						{
							EModeStates eModeStates = (EModeStates)num3;
							((PVPMainEntrancePanel)(pVPMainEntrancePanel)).ShowModeImmediate((PVPMainEntrancePanelBase.EModeStates)((int)eModeStates));
							((PVPMainEntrancePanel)(pVPMainEntrancePanel)).CheckFuncUnlock();
							PVPMainEntranceRedPointHelper.BindAndRefresh((RectTransform)(pVPMainEntrancePanel.OwnerRectTransform));
							if (((FunctionUnlockComponent)(((Entity)(YIUIComponent.ClientScene)).FunctionUnlockComp())).IsSystemUnlocked((ESystemType)(16)))
							{
								num2 = 5;
								continue;
							}
							goto IL_01c0;
						}
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							pVPArenaComponent = ((Entity)(YIUIComponent.ClientScene)).PVPArenaComp();
							if (pVPArenaComponent != null)
							{
								num2 = 6;
								continue;
							}
							goto IL_01c0;
						case 6:
							eTTask = ((ETTask<bool>)(((PVPArenaComponent)(pVPArenaComponent)).PVPArenaMainInfoReq((((byte)(1))) != 0))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_014b;
						case 1:
							if (mode <= 3)
							{
								num4 = mode;
								goto IL_0251;
							}
							goto IL_01db;
						case 7:
							((ETTask<bool>)(eTTask)).GetResult();
							goto IL_01c0;
						case 8:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_014b;
						default:
							DisplayUtility.PauseMainInterfaceCutscene();
							((PVPMainEntrancePanel)(pVPMainEntrancePanel)).RefreshTicketCurrency();
							((PVPMainEntrancePanel)(pVPMainEntrancePanel)).ResetSwitchAnim();
							if (mode >= 0)
							{
								num2 = 1;
								continue;
							}
							goto IL_01db;
						case 9:
							{
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_01db:
							num2 = 3;
							continue;
							IL_0251:
							num3 = num4;
							num2 = 0;
							continue;
							IL_01c0:
							num2 = 9;
							continue;
							IL_014b:
							num2 = 7;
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
				<>1__state = -2;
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
		private struct <OnOpen>d__28 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PVPMainEntrancePanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVPMainEntrancePanel pVPMainEntrancePanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 1 : 3);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f1;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask<bool>)(((PVPMainEntrancePanel)(pVPMainEntrancePanel)).OnOpen((0)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00f1;
						case 2:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_00f1:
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
		private struct <OnStartBalanceAsync>d__38 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPMainEntrancePanel <>4__this;

			private <>c__DisplayClass38_0 <>8__1;

			private Scene <scene>5__2;

			private PVPArenaComponent <arena>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVPMainEntrancePanel pVPMainEntrancePanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 8 : 6);
					int num13 = default;
					int num15 = default;
					int num17 = default;
					object obj6 = default;
					System.Action action4 = default;
					int num11 = default;
					int num10 = default;
					CItemConf cItemConf = default;
					PVPBalanceComponent pVPBalanceComponent = default;
					ETTask eTTask = default;
					ETTask<bool> eTTask2 = default;
					BackpackComponent backpackComponent = default;
					int num4 = default;
					int num6 = default;
					int num8 = default;
					object obj2 = default;
					System.Action action2 = default;
					object obj4 = default;
					while (true)
					{
						int num12;
						int num14;
						int num16;
						object obj5;
						System.Action action3;
						string text;
						int num9;
						switch (num2)
						{
						case 13:
							num12 = num13;
							num14 = num15;
							num16 = num17;
							obj5 = obj6;
							action3 = action4;
							text = "没有门票也可进行天平赛，但是不会有奖励";
							goto IL_0608;
						case 3:
							num12 = num13;
							num14 = num15;
							num16 = num17;
							obj5 = obj6;
							action3 = action4;
							text = string.Empty;
							goto IL_0608;
						case 0:
							num11 = num10;
							cItemConf = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((((PVPBalanceComponent)(pVPBalanceComponent)).TicketItemId));
							<>8__1.noTicket = num11 < ((PVPBalanceComponent)(pVPBalanceComponent)).TicketConsumeCount;
							if (<>8__1.noTicket)
							{
								num2 = 7;
								continue;
							}
							goto IL_0228;
						case 23:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_04d6;
						case 5:
							Log.LogInfo((string)("[PVP][MainEntrance] 剩余免费次数={0}，直接进入天平赛"), (((BindableProperty<int>)(pVPMainEntrancePanel._uiComp.RemainFreeCount)).Value));
							((PVPMainEntrancePanel)(pVPMainEntrancePanel)).OnBalanceEnterConfirmed((((byte)(0))) != 0);
							break;
						case 6:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00dd;
						case 18:
							num2 = ((((BindableProperty<int>)(pVPMainEntrancePanel._uiComp.RemainFreeCount)).Value <= 0) ? 9 : 5);
							continue;
						case 12:
							num9 = (int)((BackpackComponent)(backpackComponent)).GetBagItemCountByItemID((((PVPBalanceComponent)(pVPBalanceComponent)).TicketItemId));
							goto IL_05ce;
						case 14:
							num2 = (((PVPArenaComponent)(<arena>5__3)).IsArenaInit() ? 18 : 15);
							continue;
						case 15:
						{
							Log.LogInfo((string)("[PVP][MainEntrance] 服务端 status={0}，本局仍在，直接恢复到天平赛主界面（不消耗门票）"), (ZoneArenaMainInfo.Types.Status)((int)((PVPArenaComponent)(<arena>5__3)).GetArenaStatus()));
							Scene scene = <scene>5__2;
							int num21 = 5;
							TraceRt.ViewEnter((361521605));
							ETTask eTTask3 = SystemDomainChangeHelper.GotoDomainAsync((Scene)(scene), (ESystemDomainType)(num21), (string)(""), (default));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask3)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 21;
								continue;
							}
							goto IL_04d6;
						}
						case 11:
							<>8__1 = new <>c__DisplayClass38_0();
							<>8__1.<>4__this = <>4__this;
							<scene>5__2 = YIUIComponent.ClientScene;
							<arena>5__3 = ((Entity)(<scene>5__2)).PVPArenaComp();
							num2 = ((<arena>5__3 == null) ? 2 : 10);
							continue;
						case 22:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 16:
						{
							int num18 = ((PVPBalanceComponent)(pVPBalanceComponent)).TicketItemId;
							int num19 = num11;
							int num20 = ((PVPBalanceComponent)(pVPBalanceComponent)).TicketConsumeCount;
							string text2 = ZString.Format((string)(Lang.GetText((302083), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (string)(((CItemConf)(cItemConf)).Name), (((PVPBalanceComponent)(pVPBalanceComponent)).TicketConsumeCount));
							System.Action action5 = () =>
							{
								((PVPMainEntrancePanel)(<>8__1.<>4__this)).OnBalanceEnterConfirmed(((<>8__1.noTicket ? ((byte)1) : ((byte)0))) != 0);
							};
							if (!<>8__1.noTicket)
							{
								action4 = action5;
								obj6 = text2;
								num17 = num20;
								num15 = num19;
								num13 = num18;
								num2 = 3;
							}
							else
							{
								action4 = action5;
								obj6 = text2;
								num17 = num20;
								num15 = num19;
								num13 = num18;
								num2 = 13;
							}
							continue;
						}
						case 10:
							eTTask2 = ((ETTask<bool>)(((PVPArenaComponent)(<arena>5__3)).PVPArenaMainInfoReq((((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 22;
								continue;
							}
							goto IL_00dd;
						case 2:
							Log.LogError((string)("[PVP][MainEntrance] 进入天平赛失败：PVPArenaComponent 缺失"));
							break;
						default:
							num2 = ((num == (1)) ? 23 : 11);
							continue;
						case 4:
							num9 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_05ce;
						case 7:
							Log.LogInfo((string)("[PVP][MainEntrance] 门票不足(拥有{0}/需要{1})，确认后进入无奖励模式"), (num11), (((PVPBalanceComponent)(pVPBalanceComponent)).TicketConsumeCount));
							goto IL_0228;
						case 21:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 17:
							num2 = ((!((ETTask<bool>)(eTTask2)).GetResult()) ? 19 : 14);
							continue;
						case 19:
							Log.LogError((string)("[PVP][MainEntrance] 拉取 ArenaMainInfo 失败，取消进入天平赛"));
							break;
						case 1:
							((ETTask)(eTTask)).GetResult();
							break;
						case 9:
							backpackComponent = ((Entity)(<scene>5__2)).BackpackComp();
							pVPBalanceComponent = ((PVPArenaComponent)(<arena>5__3)).BalanceComp();
							num2 = ((backpackComponent == null) ? 4 : 12);
							continue;
						case 20:
							{
								int num3 = num4;
								int num5 = num6;
								int num7 = num8;
								object obj = obj2;
								System.Action action = action2;
								object obj3 = obj4;
								TraceRt.ViewEnter((64626483));
								UIHelper.ShowCommonConsumePopup((num3), (num5), (num7), (string)(obj), (System.Action)(action), (string)(obj3));
								TraceRt.ViewExit();
								break;
							}
							IL_0228:
							num2 = 16;
							continue;
							IL_05ce:
							num10 = num9;
							num2 = 0;
							continue;
							IL_00dd:
							num2 = 17;
							continue;
							IL_04d6:
							num2 = 1;
							continue;
							IL_0608:
							obj4 = text;
							action2 = action3;
							obj2 = obj5;
							num8 = num16;
							num6 = num14;
							num4 = num12;
							num2 = 20;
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
					<>8__1 = null;
					<scene>5__2 = null;
					<arena>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
				<scene>5__2 = null;
				<arena>5__3 = null;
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
		private struct <PlaySwitchAsync>d__54 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPMainEntrancePanel <>4__this;

			public EModeStates state;

			private Image[] <prevBgs>5__2;

			private Image[] <nextBgs>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVPMainEntrancePanel pVPMainEntrancePanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 8 : 13);
					ETTask eTTask = default;
					Image image = default;
					Image[] array = default;
					int num3 = default;
					while (true)
					{
						switch (num2)
						{
						case 15:
							<prevBgs>5__2 = pVPMainEntrancePanel._shownBgs;
							<nextBgs>5__3 = pVPMainEntrancePanel._modeBgGroups[(int)state];
							pVPMainEntrancePanel._shownBgs = <nextBgs>5__3;
							((PVPMainEntrancePanel)(pVPMainEntrancePanel)).ShowBackground((<prevBgs>5__2), (<nextBgs>5__3));
							eTTask = ((ETTask)(((PVPMainEntrancePanel)(pVPMainEntrancePanel)).FadeDecorAsync((1908845755), (-1532093147)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								break;
							}
							goto IL_032a;
						case 7:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 13:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0277;
						case 14:
							image = array[num3];
							if (!PVPMainEntrancePanel.IsIn((<nextBgs>5__3), (Image)(image)))
							{
								num2 = 1;
								break;
							}
							goto IL_00fa;
						case 9:
							num3 += 1;
							goto IL_0397;
						case 3:
							((ETTask)(eTTask)).GetResult();
							if (pVPMainEntrancePanel == null)
							{
								goto end_IL_0037;
							}
							num2 = 5;
							break;
						case 6:
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30139), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
							goto IL_02d1;
						default:
							num2 = ((num == (1)) ? 4 : 2);
							break;
						case 1:
							((GameObject)(((UnityEngine.Component)(image)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							goto IL_00fa;
						case 11:
							((PVPMainEntrancePanelBase)(pVPMainEntrancePanel)).ApplyStateModeStates((PVPMainEntrancePanelBase.EModeStates)((int)state));
							if (state == (EModeStates)3)
							{
								num2 = 6;
								break;
							}
							goto IL_02d1;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_032a;
						case 5:
							array = <prevBgs>5__2;
							num3 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0397;
						case 10:
							((ETTask)(eTTask)).GetResult();
							if (pVPMainEntrancePanel == null)
							{
								goto end_IL_0037;
							}
							num2 = 11;
							break;
						case 0:
							if (num3 < array.Length)
							{
								num2 = 14;
								break;
							}
							goto end_IL_0037;
						case 2:
							eTTask = ((ETTask)(((PVPMainEntrancePanel)(pVPMainEntrancePanel)).FadeDecorAsync((1913848805), (-1787512659)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 12;
								break;
							}
							goto IL_0277;
						case 12:
							{
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							}
							IL_032a:
							num2 = 3;
							break;
							IL_00fa:
							num2 = 9;
							break;
							IL_0277:
							num2 = 10;
							break;
							IL_02d1:
							num2 = 15;
							break;
							IL_0397:
							num2 = 0;
							break;
						}
						continue;
						end_IL_0037:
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
					<prevBgs>5__2 = null;
					<nextBgs>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<prevBgs>5__2 = null;
				<nextBgs>5__3 = null;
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
		private struct <SwitchModeAsync>d__43 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPMainEntrancePanel <>4__this;

			public EModeStates state;

			public ERedDot redDot;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVPMainEntrancePanel pVPMainEntrancePanel = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_00b7;
					}
					int num2 = 2;
					while (true)
					{
						switch (num2)
						{
						default:
							if (pVPMainEntrancePanel._switching)
							{
								goto end_IL_0037;
							}
							num2 = 0;
							continue;
						case 0:
							if (state != (EModeStates)((UIStateBinder)(((PVPMainEntrancePanelBase)(pVPMainEntrancePanel)).u_ComModeStates_1)).CurrentState)
							{
								num2 = 1;
								continue;
							}
							goto end_IL_0037;
						case 1:
							pVPMainEntrancePanel._switching = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							break;
						}
						goto IL_00b7;
						continue;
						end_IL_0037:
						break;
					}
					goto end_IL_002b;
					IL_00b7:
					try
					{
						num2 = ((num == 0) ? 1 : 2);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							default:
								PVPMainEntranceRedPointHelper.Consume((ERedDot)((int)redDot));
								eTTask = ((ETTask)(((PVPMainEntrancePanel)(pVPMainEntrancePanel)).PlaySwitchAsync((PVPMainEntrancePanelBase.EModeStates)((int)state)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_0191;
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0191;
							case 0:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 3:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0191:
								num2 = 3;
								continue;
							}
							break;
						}
					}
					finally
					{
						num2 = 1;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									goto IL_01c2;
								}
								break;
							case 0:
								pVPMainEntrancePanel._switching = (byte)(0) != 0;
								break;
							}
							break;
							IL_01c2:
							num2 = 0;
						}
					}
					end_IL_002b:;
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

		public int ticketId = 0x64EF9E24 ^ 628126575;

		private const int TextIdStartBattle = 302055;

		private const int TextIdContinueBattle = 302056;

		private const int TextIdRuleTitle = 302084;

		private const int TextIdRecord = 302132;

		private const int TextIdCreateRoom = 302136;

		private const int TextIdJoinRoom = 302137;

		private const int TextIdTicketConfirm = 302083;

		private const string NoTicketExtraContent = "没有门票也可进行天平赛，但是不会有奖励";

		private YIUI_PVPMainEntranceComponent _uiComp;

		private const float HideDuration = 0.083f;

		private const float ShowFadeDuration = 0.267f;

		private Image[][] _modeBgGroups;

		private Image[] _shownBgs;

		private float _deco3Alpha = 1908845755;

		private bool _switching;

		private int GetRuleDescId(EModeStates eModeStates)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return 302051;
				case 2:
					return ExprUtility.Multiply((-1691519837), (0));
				}
				switch (eModeStates - (1))
				{
				case EModeStates.PeakMode:
					num = 1;
					break;
				case EModeStates.InvitationMode:
					return 302050;
				default:
					num = 2;
					break;
				case EModeStates.Default:
					return 302049;
				}
			}
		}

		protected override void Initialize()
		{
			int num = 5;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			CCommon cCommon = default;
			while (true)
			{
				switch (num)
				{
				case 4:
				{
					((Item_Currency)(((PVPMainEntrancePanelBase)(this)).u_UIItem_Currency)).SetInfo((ticketId), (((byte)(0))) != 0, (Action<int>)(new Action<int>(OnClickAdd)));
					((PVPMainEntrancePanel)(this)).RefreshTicketCurrency();
					EventDispatcherComponent eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent == null)
					{
						eventDispatcherComponent2 = eventDispatcherComponent;
						num = 3;
					}
					else
					{
						eventDispatcherComponent2 = eventDispatcherComponent;
						num = 2;
					}
					break;
				}
				case 2:
					((EventDispatcherComponent)(eventDispatcherComponent2)).RegisterEvent((Action<Evt_BackpackDataUpdated>)(new Action<Evt_BackpackDataUpdated>(OnBackpackDataUpdated)), (((byte)(0))) != 0);
					goto case 3;
				case 3:
					num = 0;
					break;
				default:
					((Panel_Back)(((PVPMainEntrancePanelBase)(this)).u_UIPanel_Back)).SetClickBack((System.Action)(new System.Action(OnClickBack)));
					cCommon = ((TbCommon)(((Tables)(CfgManager.tables)).TbCommon)).GetOrDefault((0));
					if (cCommon != null)
					{
						num = 1;
						break;
					}
					goto IL_0029;
				case 1:
					ticketId = ((CCommon)(cCommon)).TicketItemID;
					((UIDataValueBase<int>)(((PVPMainEntrancePanelBase)(this)).u_DataCostTicketCount)).SetValue((((CCommon)(cCommon)).TicketITemCnt), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_0029;
				case 0:
					{
						YIUIComponent instance = YIUIComponent.Instance;
						TraceRt.ViewEnter((370784933));
						YIUI_PVPMainEntranceComponent uiComp = ((Entity)(instance)).GetOrAddComponent<YIUI_PVPMainEntranceComponent>();
						TraceRt.ViewExit();
						_uiComp = uiComp;
						((BindableProperty<int>)(_uiComp.RemainFreeCount)).RegisterWithInitValue((Action<int>)(new Action<int>(OnRemainFreeCountChange)));
						((BindableProperty<bool>)(_uiComp.IsArenaOngoing)).RegisterWithInitValue((Action<bool>)(new Action<bool>(OnArenaOngoingChange)));
						((BindableProperty<int>)(_uiComp.ChestGrade)).RegisterWithInitValue((Action<int>)(new Action<int>(OnChestGradeChange)));
						((PVPMainEntrancePanel)(this)).InitSwitchAnim();
						((TMP_Text)(((PVPMainEntrancePanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).SetText((string)(Lang.GetText((ExprUtility.Add((362850839), (-362548707))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (((byte)(1))) != 0);
						((TMP_Text)(((PVPMainEntrancePanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI_2)).SetText((string)(Lang.GetText((302137), (((byte)(0))) != 0)), (((byte)(1))) != 0);
						((TMP_Text)(((PVPMainEntrancePanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI_3)).SetText((string)(Lang.GetText((ExprUtility.Xor((-87935045), (-87643261))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (((byte)(1))) != 0);
						return;
					}
					IL_0029:
					num = 4;
					break;
				}
			}
		}

		private void OnRemainFreeCountChange(int remainCount)
		{
			((UIDataValueBase<int>)(((PVPMainEntrancePanelBase)(this)).u_DataRemainFreeCount)).SetValue((remainCount), (((byte)(0))) != 0, (((byte)(1))) != 0);
			((PVPMainEntrancePanel)(this)).RefreshEntryState();
		}

		private void OnArenaOngoingChange(bool ongoing)
		{
			((PVPMainEntrancePanel)(this)).RefreshEntryState();
		}

		private void OnChestGradeChange(int _)
		{
			((PVPMainEntrancePanel)(this)).RefreshBoxState();
		}

		private void RefreshBoxState()
		{
			FunctionUnlockComponent functionUnlockComponent = default;
						goto __obf_state_337_default;
			__obf_state_337_0:
				functionUnlockComponent = ((Entity)(YIUIComponent.ClientScene)).FunctionUnlockComp();
				if (functionUnlockComponent != null)
				{
					goto __obf_state_337_1;
				}
				goto IL_004b;
			__obf_state_337_default:
				if (_uiComp != null)
				{
					goto __obf_state_337_0;
				}
				return;
			__obf_state_337_1:
				if (!((FunctionUnlockComponent)(functionUnlockComponent)).IsSystemUnlocked((ESystemType)(16)))
				{
					return;
				}
				goto IL_004b;
			__obf_state_337_3:
				{
					((PVPMainEntrancePanelBase)(this)).ApplyStateBox((PVPMainEntrancePanelBase.EBox)(ExprUtility.Subtract((Mathf.Clamp((((BindableProperty<int>)(_uiComp.ChestGrade)).Value), (1), (5))), (ExprUtility.Xor((-2097817526), (-2097817525))))));
					return;
				}
			IL_004b:
				goto __obf_state_337_3;


		}

		public override void ApplyStateModeStates(EModeStates stateEnum)
		{
			((PVPMainEntrancePanelBase)(this)).ApplyStateModeStates((PVPMainEntrancePanelBase.EModeStates)((int)stateEnum));
			((PVPMainEntrancePanel)(this)).RefreshBoxState();
		}

		private void RefreshEntryState()
		{
			int num = 8;
			TextMeshProUGUI textMeshProUGUI3 = default;
			PVPMainEntrancePanel pVPMainEntrancePanel3 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			int num4 = default;
			bool flag = default;
			PVPMainEntrancePanel pVPMainEntrancePanel = default;
			int num2 = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				int num5;
				PVPMainEntrancePanel pVPMainEntrancePanel2;
				int num3;
				switch (num)
				{
				case 0:
					((PVPMainEntrancePanelBase)(this)).ApplyStateBalanceTimes((PVPMainEntrancePanelBase.EBalanceTimes)(2));
					return;
				case 6:
					textMeshProUGUI2 = textMeshProUGUI3;
					num5 = 302055;
					goto IL_0134;
				case 3:
					if (((BindableProperty<int>)(_uiComp.RemainFreeCount)).Value <= ExprUtility.Multiply((-1691519837), (0)))
					{
						pVPMainEntrancePanel3 = this;
						num = 7;
					}
					else
					{
						pVPMainEntrancePanel3 = this;
						num = 5;
					}
					continue;
				case 4:
					textMeshProUGUI2 = textMeshProUGUI3;
					num5 = 302056;
					goto IL_0134;
				case 5:
					pVPMainEntrancePanel2 = pVPMainEntrancePanel3;
					num3 = 0;
					goto IL_015c;
				case 2:
					((TMP_Text)(textMeshProUGUI)).text = (string)(Lang.GetText((num4), (((byte)(0))) != 0));
					num = (flag ? 0 : 3);
					continue;
				case 7:
					pVPMainEntrancePanel2 = pVPMainEntrancePanel3;
					num3 = 1;
					goto IL_015c;
				case 1:
					{
						((PVPMainEntrancePanelBase)(pVPMainEntrancePanel)).ApplyStateBalanceTimes((PVPMainEntrancePanelBase.EBalanceTimes)(num2));
						return;
					}
					IL_0134:
					num4 = num5;
					textMeshProUGUI = textMeshProUGUI2;
					num = 2;
					continue;
					IL_015c:
					num2 = num3;
					pVPMainEntrancePanel = pVPMainEntrancePanel2;
					num = 1;
					continue;
				}
				flag = ((BindableProperty<bool>)(_uiComp.IsArenaOngoing)).Value;
				TextMeshProUGUI textMeshProUGUI4 = ((PVPMainEntrancePanelBase)(this)).u_ComTxt_EntryTitle;
				if (!flag)
				{
					textMeshProUGUI3 = textMeshProUGUI4;
					num = 6;
				}
				else
				{
					textMeshProUGUI3 = textMeshProUGUI4;
					num = 4;
				}
			}
		}

		private void OnClickAdd(int itemId)
		{
		}

		private void RefreshTicketCurrency()
		{
			int num = 0;
			BackpackComponent backpackComponent = default;
			CItemConf cItemConf = default;
			long num3 = default;
			while (true)
			{
				long num4;
				switch (num)
				{
				case 2:
					num4 = ((BackpackComponent)(backpackComponent)).GetBagItemCountByItemID((ticketId));
					goto IL_0181;
				case 6:
					if (!string.IsNullOrEmpty(((CItemConf)(cItemConf)).ItemIconName))
					{
						num = 1;
						break;
					}
					goto IL_00bb;
				case 4:
					backpackComponent = ((Entity)(YIUIComponent.ClientScene)).BackpackComp();
					num = ((backpackComponent == null) ? 3 : 2);
					break;
				case 3:
					num4 = 0;
					goto IL_0181;
				default:
					cItemConf = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((ticketId));
					if (cItemConf != null)
					{
						num = 6;
						break;
					}
					goto IL_00bb;
				case 1:
					((ETTask)(((Image)(((Item_CurrencyBase)(((PVPMainEntrancePanelBase)(this)).u_UIItem_Currency)).u_ComImg_ResIconImage)).SetImageSpriteByIconStr((string)(((CItemConf)(cItemConf)).ItemIconName), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					((ETTask)(((Image)(((PVPMainEntrancePanelBase)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(((CItemConf)(cItemConf)).ItemIconName), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					goto IL_00bb;
				case 5:
					{
						long num2 = num3;
						((Item_Currency)(((PVPMainEntrancePanelBase)(this)).u_UIItem_Currency)).UpdateCount((num2));
						return;
					}
					IL_0181:
					num3 = num4;
					num = 5;
					break;
					IL_00bb:
					num = 4;
					break;
				}
			}
		}

		private void OnBackpackDataUpdated(Evt_BackpackDataUpdated evt)
		{
						goto __obf_state_338_default;
			__obf_state_338_default:
				if (evt.UpdatedItemIds != null)
				{
					goto __obf_state_338_0;
				}
				goto IL_004f;
			__obf_state_338_0:
				if (!((HashSet<int>)(evt.UpdatedItemIds)).Contains((ticketId)))
				{
					return;
				}
				goto IL_004f;
			__obf_state_338_2:
				{
					((PVPMainEntrancePanel)(this)).RefreshTicketCurrency();
					return;
				}
			IL_004f:
				goto __obf_state_338_2;


		}

		private void OnClickBack()
		{
			((SystemBGMDomainManager)(StandardSingleton<SystemBGMDomainManager>.Instance)).EnterSystem((ESystemType)(1));
			((ETTask)(((PVPMainEntrancePanel)(this)).BackToLobbyAsync())).Coroutine();
		}

		[AsyncStateMachine(typeof(<BackToLobbyAsync>d__22))]
		private unsafe ETTask BackToLobbyAsync()
		{
			<BackToLobbyAsync>d__22 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void Start()
		{
		}

		protected override void OnOpenTweenStart()
		{
			((SystemBGMDomainManager)(StandardSingleton<SystemBGMDomainManager>.Instance)).EnterSystem((ESystemType)(23));
		}

		protected override void OnCloseTweenStart()
		{
			((SystemBGMDomainManager)(StandardSingleton<SystemBGMDomainManager>.Instance)).LeaveSystem((ESystemType)(23));
		}

		protected override void OnDestroy()
		{
			int num = 3;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = 1;
					break;
				default:
				{
					EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 2;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 0;
					}
					break;
				}
				case 0:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_BackpackDataUpdated>)(new Action<Evt_BackpackDataUpdated>(OnBackpackDataUpdated)));
					goto case 2;
				case 1:
				{
					YIUIComponent instance = YIUIComponent.Instance;
					TraceRt.ViewEnter((440594484));
					YIUI_PVPMainEntranceComponent yIUI_PVPMainEntranceComponent = ((Entity)(instance)).GetOrAddComponent<YIUI_PVPMainEntranceComponent>();
					TraceRt.ViewExit();
					((BindableProperty<int>)(yIUI_PVPMainEntranceComponent.RemainFreeCount)).UnRegister((Action<int>)(new Action<int>(OnRemainFreeCountChange)));
					((BindableProperty<bool>)(yIUI_PVPMainEntranceComponent.IsArenaOngoing)).UnRegister((Action<bool>)(new Action<bool>(OnArenaOngoingChange)));
					((BindableProperty<int>)(yIUI_PVPMainEntranceComponent.ChestGrade)).UnRegister((Action<int>)(new Action<int>(OnChestGradeChange)));
					return;
				}
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__27))]
		public unsafe ETTask<bool> OnOpen(int mode)
		{
			<OnOpen>d__27 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.mode = mode;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__28))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__28 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventClickTipsAction()
		{
			int num = 0;
			string text = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					int num2 = ((UIStateBinder)(((PVPMainEntrancePanelBase)(this)).u_ComModeStates_1)).CurrentState;
					text = Lang.GetText((((PVPMainEntrancePanel)(this)).GetRuleDescId((PVPMainEntrancePanelBase.EModeStates)(num2))), (((byte)(0))) != 0);
					if (string.IsNullOrWhiteSpace(text))
					{
						return;
					}
					break;
				}
				case 1:
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Panel_SmallTipsPanel, Panel_SmallTipsPanelData>((Panel_SmallTipsPanelData)(new Panel_SmallTipsPanelData
					{
						target = ((PVPMainEntrancePanelBase)(this)).u_ComBtn_TipsRectTransform,
						title = Lang.GetText((302084), (((byte)(0))) != 0),
						desc = text
					}), (EWindowOpenOption)(0)))).Coroutine();
					return;
				}
				num = 1;
			}
		}

		protected override void OnEventClickItemTipsAction()
		{
			((PVPMainEntrancePanel)(this)).ShowTicketTips();
		}

		protected override void OnEventCreateRoomAction()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((PVPMainEntrancePanel)(this)).IsInviteUnlocked())
					{
						return;
					}
					break;
				case 0:
				{
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30015), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene = YIUIComponent.ClientScene;
					PVPShowPeakTeamEditorPanelEvent pVPShowPeakTeamEditorPanelEvent = new PVPShowPeakTeamEditorPanelEvent
					{
						Mode = ExprUtility.Multiply((-1691519837), (0))
					};
					TraceRt.ViewEnter((ExprUtility.Add((-951695221), (1473514781))));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (pVPShowPeakTeamEditorPanelEvent));
					TraceRt.ViewExit();
					return;
				}
				}
				num = 0;
			}
		}

		protected override void OnEventJoinRoomAction()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((PVPMainEntrancePanel)(this)).IsInviteUnlocked())
					{
						return;
					}
					break;
				case 0:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30015), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<PVPJoinRoomPanel>((EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
					return;
				}
				num = 0;
			}
		}

		protected override void OnEventInviteModeAction()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((PVPMainEntrancePanel)(this)).IsInviteUnlocked())
					{
						return;
					}
					break;
				case 1:
					((ETTask)(((PVPMainEntrancePanel)(this)).SwitchModeAsync((PVPMainEntrancePanelBase.EModeStates)(1), (ERedDot)(44)))).Coroutine();
					return;
				}
				num = 1;
			}
		}

		private bool IsInviteUnlocked()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = (((FunctionUnlockComponent)(((Entity)(YIUIComponent.ClientScene)).FunctionUnlockComp())).IsSystemUnlocked((ESystemType)(21)) ? 2 : 1);
					break;
				case 2:
					return (byte)(1) != 0;
				case 1:
				{
					string text = Lang.GetText((((CSystemUnlockConf)(((TbSystemUnlockConf)(((Tables)(CfgManager.tables)).TbSystemUnlockConf)).GetOrDefault((ESystemType)(21)))).LockTextID), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					int num2 = 0;
					int num3 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((352965550));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return (byte)(0) != 0;
				}
				}
			}
		}

		protected override void OnEventPeakModeAction()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!((FunctionUnlockComponent)(((Entity)(YIUIComponent.ClientScene)).FunctionUnlockComp())).IsSystemUnlocked((ESystemType)(22))) ? 0 : 1);
					break;
				case 0:
				{
					string text = Lang.GetText((((CSystemUnlockConf)(((TbSystemUnlockConf)(((Tables)(CfgManager.tables)).TbSystemUnlockConf)).GetOrDefault((ESystemType)(22)))).LockTextID), (((byte)(0))) != 0);
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					int num3 = 0;
					TraceRt.ViewEnter((438185262));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				case 1:
					((ETTask)(((PVPMainEntrancePanel)(this)).SwitchModeAsync((PVPMainEntrancePanelBase.EModeStates)(2), (ERedDot)(45)))).Coroutine();
					return;
				}
			}
		}

		protected override void OnEventSpaceTimeCupModeAction()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					string text = Lang.GetText((((CSystemUnlockConf)(((TbSystemUnlockConf)(((Tables)(CfgManager.tables)).TbSystemUnlockConf)).GetOrDefault((ESystemType)(16)))).LockTextID), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					int num2 = 0;
					int num3 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((0x69B190E0 ^ 1724019271));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				default:
					num = (((FunctionUnlockComponent)(((Entity)(YIUIComponent.ClientScene)).FunctionUnlockComp())).IsSystemUnlocked((ESystemType)(16)) ? 1 : 0);
					break;
				case 1:
					((ETTask)(((PVPMainEntrancePanel)(this)).SwitchModeAsync((PVPMainEntrancePanelBase.EModeStates)(3), (ERedDot)(46)))).Coroutine();
					return;
				}
			}
		}

		protected override void OnEventStartSpaceTimeCupAction()
		{
			((ETTask)(((PVPMainEntrancePanel)(this)).OnStartBalanceAsync())).Coroutine();
		}

		[AsyncStateMachine(typeof(<OnStartBalanceAsync>d__38))]
		private unsafe ETTask OnStartBalanceAsync()
		{
			<OnStartBalanceAsync>d__38 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnBalanceEnterConfirmed(bool noReward = false)
		{
			PVPArenaComponent pVPArenaComponent = default;
						goto __obf_state_339_default;
			__obf_state_339_default:
				pVPArenaComponent = ((Entity)(YIUIComponent.ClientScene)).PVPArenaComp();
				if (pVPArenaComponent != null)
				{
					goto __obf_state_339_1;
				}
				goto IL_003d;
			__obf_state_339_1:
				((PVPArenaComponent)(pVPArenaComponent)).EnterNoReward = ((noReward ? ((byte)1) : ((byte)0))) != 0;
				goto IL_003d;
			__obf_state_339_0:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					int num2 = 5;
					TraceRt.ViewEnter((505747288));
					ETTask eTTask = SystemDomainChangeHelper.GotoDomainAsync((Scene)(clientScene), (ESystemDomainType)(num2), (string)(""), (default));
					TraceRt.ViewExit();
					((ETTask)(eTTask)).Coroutine();
					return;
				}
			IL_003d:
				goto __obf_state_339_0;


		}

		protected override void OnEventClickCheckBattleRecordAction()
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<PVPBattleRecordPanel>((EWindowOpenOption)(0)))).Coroutine();
		}

		protected override void OnEventClickStartPeakAction()
		{
			ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
			Scene clientScene = YIUIComponent.ClientScene;
			PVPShowPeakTeamEditorPanelEvent pVPShowPeakTeamEditorPanelEvent = new PVPShowPeakTeamEditorPanelEvent
			{
				Mode = (1)
			};
			TraceRt.ViewEnter((204774628));
			((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (pVPShowPeakTeamEditorPanelEvent));
			TraceRt.ViewExit();
		}

		private void ShowTicketTips()
		{
			int num = 1;
			CItemConf cItemConf = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					Log.LogWarning((string)("[PVP][MainEntrance] 门票配置缺失 ticketId={0}"), (ticketId));
					return;
				default:
					cItemConf = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((ticketId));
					num = ((cItemConf == null) ? 0 : 2);
					break;
				case 2:
					UITipsPanelHelper.ShowItemTips((RectTransform)(((PVPMainEntrancePanelBase)(this)).u_UIItem_Currency.OwnerRectTransform), (ticketId), (string)(((CItemConf)(cItemConf)).Name), (string)(((CItemConf)(cItemConf)).Desc), (TipsAlignCorner)(3), (TipsAlignDir)(6), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (new Vector2(1913848805, -1384010288)));
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<SwitchModeAsync>d__43))]
		private unsafe ETTask SwitchModeAsync(EModeStates state, ERedDot redDot)
		{
			<SwitchModeAsync>d__43 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.state = state;
			obj.redDot = redDot;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void CheckFuncUnlock()
		{
			int num = 4;
			PVPMainEntrancePanel pVPMainEntrancePanel8 = default;
			PVPMainEntrancePanel pVPMainEntrancePanel5 = default;
			PVPMainEntrancePanel pVPMainEntrancePanel3 = default;
			PVPMainEntrancePanel pVPMainEntrancePanel9 = default;
			int num7 = default;
			bool flag2 = default;
			PVPMainEntrancePanel pVPMainEntrancePanel4 = default;
			int num4 = default;
			bool flag = default;
			PVPMainEntrancePanel pVPMainEntrancePanel = default;
			int num2 = default;
			while (true)
			{
				PVPMainEntrancePanel pVPMainEntrancePanel7;
				int num6;
				PVPMainEntrancePanel pVPMainEntrancePanel6;
				int num5;
				PVPMainEntrancePanel pVPMainEntrancePanel2;
				int num3;
				switch (num)
				{
				case 3:
					pVPMainEntrancePanel7 = pVPMainEntrancePanel8;
					num6 = 0;
					goto IL_0186;
				case 9:
					pVPMainEntrancePanel6 = pVPMainEntrancePanel5;
					num5 = 1;
					goto IL_01af;
				case 7:
					pVPMainEntrancePanel2 = pVPMainEntrancePanel3;
					num3 = 0;
					goto IL_015d;
				case 2:
					((PVPMainEntrancePanelBase)(pVPMainEntrancePanel9)).ApplyStateInvitationStates((PVPMainEntrancePanelBase.EInvitationStates)(num7));
					if (!flag2)
					{
						pVPMainEntrancePanel8 = this;
						num = 1;
					}
					else
					{
						pVPMainEntrancePanel8 = this;
						num = 3;
					}
					continue;
				case 1:
					pVPMainEntrancePanel7 = pVPMainEntrancePanel8;
					num6 = 1;
					goto IL_0186;
				case 8:
					pVPMainEntrancePanel6 = pVPMainEntrancePanel5;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01af;
				case 5:
					((PVPMainEntrancePanelBase)(pVPMainEntrancePanel4)).ApplyStatePeakStates((PVPMainEntrancePanelBase.EPeakStates)(num4));
					if (!flag)
					{
						pVPMainEntrancePanel5 = this;
						num = 9;
					}
					else
					{
						pVPMainEntrancePanel5 = this;
						num = 8;
					}
					continue;
				case 6:
					pVPMainEntrancePanel2 = pVPMainEntrancePanel3;
					num3 = 1;
					goto IL_015d;
				case 0:
					{
						((PVPMainEntrancePanelBase)(pVPMainEntrancePanel)).ApplyStateBalanceStates((PVPMainEntrancePanelBase.EBalanceStates)(num2));
						((PVPMainEntrancePanel)(this)).RefreshBoxState();
						return;
					}
					IL_01af:
					num2 = num5;
					pVPMainEntrancePanel = pVPMainEntrancePanel6;
					num = 0;
					continue;
					IL_0186:
					num4 = num6;
					pVPMainEntrancePanel4 = pVPMainEntrancePanel7;
					num = 5;
					continue;
					IL_015d:
					num7 = num3;
					pVPMainEntrancePanel9 = pVPMainEntrancePanel2;
					num = 2;
					continue;
				}
				FunctionUnlockComponent functionUnlockComponent = ((Entity)(YIUIComponent.ClientScene)).FunctionUnlockComp();
				bool flag3 = ((FunctionUnlockComponent)(functionUnlockComponent)).IsSystemUnlocked((ESystemType)(21));
				flag2 = ((FunctionUnlockComponent)(functionUnlockComponent)).IsSystemUnlocked((ESystemType)(ExprUtility.Multiply((-1705688535), (-2088206810))));
				flag = ((FunctionUnlockComponent)(functionUnlockComponent)).IsSystemUnlocked((ESystemType)(16));
				if (!flag3)
				{
					pVPMainEntrancePanel3 = this;
					num = 6;
				}
				else
				{
					pVPMainEntrancePanel3 = this;
					num = 7;
				}
			}
		}

		private void InitSwitchAnim()
		{
			Image[][] array = new Image[4][];
			int num = 0;
			Image[] array2 = new Image[1];
			array2[0] = ((PVPMainEntrancePanelBase)(this)).u_ComBg_MainImage;
			array[num] = array2;
			int num2 = ExprUtility.Xor((-2097817526), (-2097817525));
			Image[] array3 = new Image[2];
			array3[0] = ((PVPMainEntrancePanelBase)(this)).u_ComBg_MainImage;
			array3[1] = ((PVPMainEntrancePanelBase)(this)).u_ComBg_Main_VX2Image;
			array[num2] = array3;
			int num3 = 2;
			Image[] array4 = new Image[1];
			array4[0] = ((PVPMainEntrancePanelBase)(this)).u_ComBg_Main_VX3Image;
			array[num3] = array4;
			int num4 = 3;
			Image[] array5 = new Image[ExprUtility.Xor((-2097817526), (-2097817525))];
			array5[0] = ((PVPMainEntrancePanelBase)(this)).u_ComBg_Main_VX1Image;
			array[num4] = array5;
			_modeBgGroups = array;
			_shownBgs = _modeBgGroups[0];
			_deco3Alpha = ((Graphic)(((PVPMainEntrancePanelBase)(this)).u_ComImg_Deco_3Image)).color.a;
		}

		private void ShowModeImmediate(EModeStates state)
		{
			int num = 9;
			Image image = default;
			int num2 = default;
			Image[] array = default;
			Image[][] modeBgGroups = default;
			int num3 = default;
			Image[] array2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((GameObject)(((UnityEngine.Component)(image)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_0091;
				case 5:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00c8;
				case 8:
					array = modeBgGroups[num2];
					num3 = 0;
					goto IL_009d;
				case 7:
				{
					Image obj = array[num2];
					((GameObject)(((UnityEngine.Component)(obj)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					PVPMainEntrancePanel.SetAlpha((Image)(obj), (1908845755));
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00e0;
				}
				case 4:
					array = array2;
					num2 = 0;
					goto IL_00e0;
				case 2:
					num3 += 1;
					goto IL_009d;
				case 6:
					num = ((num3 >= array.Length) ? 5 : 11);
					break;
				case 11:
					image = array[num3];
					if (!PVPMainEntrancePanel.IsIn((array2), (Image)(image)))
					{
						num = 3;
						break;
					}
					goto IL_0091;
				case 1:
					num = ((num2 >= modeBgGroups.Length) ? 4 : 8);
					break;
				default:
					((PVPMainEntrancePanelBase)(this)).ApplyStateModeStates((PVPMainEntrancePanelBase.EModeStates)((int)state));
					array2 = (_shownBgs = _modeBgGroups[(int)state]);
					modeBgGroups = _modeBgGroups;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00c8;
				case 10:
					num = ((num2 >= array.Length) ? 0 : 7);
					break;
				case 0:
					{
						((PVPMainEntrancePanel)(this)).SetDecorAlpha((1908845755));
						return;
					}
					IL_00e0:
					num = 10;
					break;
					IL_009d:
					num = 6;
					break;
					IL_00c8:
					num = 1;
					break;
					IL_0091:
					num = 2;
					break;
				}
			}
		}

		private void ResetSwitchAnim()
		{
			int num = 4;
			Image[] array = default;
			Image[][] modeBgGroups = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					array = modeBgGroups[num2];
					num3 = 0;
					goto IL_0073;
				case 5:
					PVPMainEntrancePanel.SetAlpha((Image)(array[num3]), (1908845755));
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0073;
				case 1:
					if (num2 >= modeBgGroups.Length)
					{
						return;
					}
					num = 3;
					break;
				default:
					_shownBgs = _modeBgGroups[0];
					((PVPMainEntrancePanel)(this)).SetDecorAlpha((1908845755));
					modeBgGroups = _modeBgGroups;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00df;
				case 2:
					num = ((num3 < array.Length) ? 5 : 0);
					break;
				case 0:
					{
						num2 += 1;
						goto IL_00df;
					}
					IL_00df:
					num = 1;
					break;
					IL_0073:
					num = 2;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlaySwitchAsync>d__54))]
		private unsafe ETTask PlaySwitchAsync(EModeStates state)
		{
			<PlaySwitchAsync>d__54 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.state = state;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ShowBackground(Image[] prevBgs, Image[] nextBgs)
		{
			int num = 3;
			int num3 = default;
			Image[] array = default;
			int num4 = default;
			Image image2 = default;
			Image image = default;
			while (true)
			{
				switch (num)
				{
				default:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					array = prevBgs;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0194;
				case 1:
					num = ((num4 < array.Length) ? 2 : 4);
					break;
				case 9:
					if (num4 >= array.Length)
					{
						return;
					}
					num = 5;
					break;
				case 7:
					PVPMainEntrancePanel.SetAlpha((Image)(image2), (1908845755));
					goto IL_0188;
				case 2:
					image = array[num4];
					if (!PVPMainEntrancePanel.IsIn((nextBgs), (Image)(image)))
					{
						num = 0;
						break;
					}
					goto IL_00c6;
				case 10:
					num4 = ExprUtility.Add((num4), (1));
					goto IL_0194;
				case 8:
					num4 = ExprUtility.Add((num4), (1));
					goto IL_017c;
				case 6:
					PVPMainEntrancePanel.SetAlpha((Image)(image2), (1913848805));
					((TweenerCore<Color, Color, ColorOptions>)(((Image)(image2)).DOFade((1908845755), (-1532093147)))).SetLink((GameObject)(((UnityEngine.Component)(image2)).gameObject));
					goto IL_0188;
				case 5:
				{
					image2 = array[num4];
					((GameObject)(((UnityEngine.Component)(image2)).gameObject)).SetActive((((byte)(1))) != 0);
					Transform transform2 = ((UnityEngine.Component)(image2)).transform;
					int num5 = num3;
					num3 = num5 + ExprUtility.Xor((-2097817526), (-2097817525));
					((Transform)(transform2)).SetSiblingIndex((num5));
					num = ((!PVPMainEntrancePanel.IsIn((prevBgs), (Image)(image2))) ? 6 : 7);
					break;
				}
				case 4:
					array = nextBgs;
					num4 = 0;
					goto IL_017c;
				case 0:
					{
						((GameObject)(((UnityEngine.Component)(image)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						PVPMainEntrancePanel.SetAlpha((Image)(image), (1908845755));
						Transform transform = ((UnityEngine.Component)(image)).transform;
						int num2 = num3;
						num3 = num2 + (1);
						((Transform)(transform)).SetSiblingIndex((num2));
						goto IL_00c6;
					}
					IL_0194:
					num = 1;
					break;
					IL_017c:
					num = 9;
					break;
					IL_00c6:
					num = 10;
					break;
					IL_0188:
					num = 8;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<FadeDecorAsync>d__56))]
		private unsafe ETTask FadeDecorAsync(float alpha, float duration)
		{
			<FadeDecorAsync>d__56 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.alpha = alpha;
			obj.duration = duration;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetDecorAlpha(float alpha)
		{
			((CanvasGroup)(((PVPMainEntrancePanelBase)(this)).u_ComPanel_TitleCanvasGroup)).alpha = (alpha);
			((CanvasGroup)(((PVPMainEntrancePanelBase)(this)).u_ComImg_VX_GlowCanvasGroup)).alpha = (alpha);
			PVPMainEntrancePanel.SetAlpha((Image)(((PVPMainEntrancePanelBase)(this)).u_ComImg_Deco_3Image), (_deco3Alpha * alpha));
		}

		private static void SetAlpha(Image image, float alpha)
		{
			Color color = ((Graphic)(image)).color;
			color.a = alpha;
			((Graphic)(image)).color = (color);
		}

		private static bool IsIn(Image[] group, Image image)
		{
			int num = 0;
			int num2 = default;
			Image[] array = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((num2 >= array.Length) ? 3 : 4);
					break;
				case 4:
					num = ((UnityEngine.Object)(array[num2]) == (UnityEngine.Object)(image) ? 1 : 5);
					break;
				case 5:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0048;
				case 1:
					return (byte)(1) != 0;
				default:
					array = group;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0048;
				case 3:
					{
						return (byte)(0) != 0;
					}
					IL_0048:
					num = 2;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<AwaitTween>d__60))]
		private unsafe static ETTask AwaitTween(Tween tween)
		{
			<AwaitTween>d__60 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.tween = tween;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
