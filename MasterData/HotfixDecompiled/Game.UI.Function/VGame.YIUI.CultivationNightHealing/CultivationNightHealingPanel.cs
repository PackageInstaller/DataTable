namespace VGame.YIUI.CultivationNightHealing
{
	[PanelEvent]
	public sealed class CultivationNightHealingPanel : CultivationNightHealingPanelBase, IYIUIOpen<int>, IYIUIOpen, IYIUIOpen<List<string>>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <HidePanel>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationNightHealingPanel <>4__this;

			private int <foreverCode>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationNightHealingPanel cultivationNightHealingPanel = <>4__this;
				try
				{
					if (num != 0)
					{
						switch (0)
						{
						}
						<foreverCode>5__2 = ((PanelMgr)(cultivationNightHealingPanel.m_PanelMgr)).BanLayerOptionForever();
					}
					try
					{
						int num2 = ((num == 0) ? 0 : 1);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_008a;
							default:
								eTTask = ((ETTask)(((BaseWindow)(cultivationNightHealingPanel)).OnCloseTween())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_008a;
							case 2:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 3:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_008a:
								num2 = 3;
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
							default:
								if (num < 0)
								{
									goto IL_0163;
								}
								break;
							case 1:
								((PanelMgr)(cultivationNightHealingPanel.m_PanelMgr)).RecoverLayerOptionForever((<foreverCode>5__2));
								break;
							}
							break;
							IL_0163:
							num2 = 1;
						}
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationNightHealingPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationNightHealingPanel cultivationNightHealingPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 4);
					ETTask eTTask = default;
					NightHealingView nightHealingView = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0034;
						default:
							nightHealingView = cultivationNightHealingPanel.u_CurrentOpenView as NightHealingView;
							if (nightHealingView != null)
							{
								num2 = 1;
								break;
							}
							goto end_IL_0034;
						case 1:
							eTTask = ((ETTask)(((NightHealingView)(nightHealingView)).PlayCloseAnimation())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								break;
							}
							goto IL_0083;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0083;
						case 3:
							{
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							}
							IL_0083:
							num2 = 2;
							break;
						}
						continue;
						end_IL_0034:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public List<string> p1;

			public CultivationNightHealingPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationNightHealingPanel cultivationNightHealingPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 3 : 2);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
						{
							int num3 = Convert.ToInt32(p1[0]);
							eTTask = ((ETTask<bool>)(((CultivationNightHealingPanel)(cultivationNightHealingPanel)).OnOpen((num3)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0113;
						}
						case 2:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0113;
						case 1:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_0113:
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
		private struct <OnOpen>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CultivationNightHealingPanel <>4__this;

			public int p1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationNightHealingPanel cultivationNightHealingPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = num switch
					{
						0 => 10, 
						1 => 0, 
						2 => 1, 
						_ => 4, 
					};
					ETTask eTTask = default;
					ETTask<NightHealingView> eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 12:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 10:
							eTTask2 = (ETTask<NightHealingView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_007b;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02a3;
						case 11:
							eTTask2 = ((ETTask<NightHealingView>)(((BasePanel)(cultivationNightHealingPanel)).OpenViewAsync<NightHealingView>())).GetAwaiter();
							if (!((ETTask<NightHealingView>)(eTTask2)).IsCompleted)
							{
								num2 = 12;
								continue;
							}
							goto IL_007b;
						case 7:
							((ETTask)(eTTask)).GetResult();
							goto IL_017b;
						case 5:
							eTTask = ((ETTask)(((CultivationNightHealingPanel)(cultivationNightHealingPanel)).OpenMeetingSettlementView())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_016f;
						case 6:
							((ETTask)(eTTask)).GetResult();
							goto IL_017b;
						case 9:
							((ETTask<NightHealingView>)(eTTask2)).GetResult();
							goto IL_017b;
						case 3:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							eTTask = ((ETTask)(((CultivationNightHealingPanel)(cultivationNightHealingPanel)).OpenHealingSettlementView())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_02a3;
						default:
						{
							((GameObject)(((UnityEngine.Component)(((CultivationNightHealingPanelBase)(cultivationNightHealingPanel)).u_ComImageBlurRectTransform)).gameObject)).Active((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							int num3 = p1;
							switch (ExprUtility.Subtract((num3), (1)))
							{
							case 0:
								num2 = 11;
								continue;
							case 1:
								num2 = 8;
								continue;
							case 2:
								num2 = 5;
								continue;
							}
							goto IL_017b;
						}
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_016f;
						case 13:
							{
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_007b:
							num2 = 9;
							continue;
							IL_016f:
							num2 = 7;
							continue;
							IL_017b:
							num2 = 13;
							continue;
							IL_02a3:
							num2 = 6;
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
		private struct <OnOpenTween>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationNightHealingPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationNightHealingPanel cultivationNightHealingPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 5 : 6);
					NightHealingEndView nightHealingEndView = default;
					ETTask eTTask = default;
					NightHealingView nightHealingView = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							nightHealingEndView = cultivationNightHealingPanel.u_CurrentOpenView as NightHealingEndView;
							if (nightHealingEndView != null)
							{
								num2 = 1;
								break;
							}
							goto end_IL_0037;
						case 7:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							((ETTask)(eTTask)).GetResult();
							goto IL_0098;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = ((ETTask)(((NightHealingView)(nightHealingView)).PlayOpenAnimation())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								break;
							}
							goto IL_0086;
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 9 : 10);
							break;
						case 8:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 10:
							nightHealingView = cultivationNightHealingPanel.u_CurrentOpenView as NightHealingView;
							if (nightHealingView != null)
							{
								num2 = 0;
								break;
							}
							goto IL_0098;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0086;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00dd;
						case 1:
							{
								eTTask = ((ETTask)(((NightHealingEndView)(nightHealingEndView)).PlayOpenAnimation())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 7;
									break;
								}
								goto IL_00dd;
							}
							IL_00dd:
							num2 = 8;
							break;
							IL_0098:
							num2 = 3;
							break;
							IL_0086:
							num2 = 2;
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
		private struct <OpenHealingSettlementView>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationNightHealingPanel <>4__this;

			private CultivationComponent <comp>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationNightHealingPanel cultivationNightHealingPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 7);
					ETTask<bool> eTTask2 = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 11:
							num = (<>1__state = 1);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 5:
							((ETTask)(eTTask)).GetResult();
							eTTask2 = ((ETTask<bool>)(((CultivationNetworkComponent)(((CultivationComponent)(<comp>5__2)).NetworkComp())).RequestCultivateNightHealingResult())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_00f6;
						case 3:
							((GameObject)(((UnityEngine.Component)(((CultivationNightHealingPanelBase)(cultivationNightHealingPanel)).u_ComImageBlurRectTransform)).gameObject)).Active((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							((BasePanel)(cultivationNightHealingPanel)).OpenView<NightHealingEndView, bool>((((byte)(0))) != 0);
							break;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							num2 = ((!((ETTask<bool>)(eTTask2)).GetResult()) ? 4 : 3);
							continue;
						case 9:
							<comp>5__2 = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
							num2 = ((!CultivationUtil.SkipNightHealingSettlement((((CultivationComponent)(<comp>5__2)).GetScheduleID()))) ? 10 : 1);
							continue;
						case 2:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f6;
						case 10:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_CultivationStoryStageRequestBatch evt_CultivationStoryStageRequestBatch = new Evt_CultivationStoryStageRequestBatch
							{
								CurrentStage = (cfg.Cultivation.EScheduleStageType)(91)
							};
							TraceRt.ViewEnter((440311189));
							ETTask eTTask3 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (evt_CultivationStoryStageRequestBatch));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask3)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_0347;
						}
						case 1:
							((BasePanel)(cultivationNightHealingPanel)).Close((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
							break;
						default:
							num2 = ((num == (1)) ? 2 : 9);
							continue;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0347;
						case 4:
							{
								((BasePanel)(cultivationNightHealingPanel)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
								break;
							}
							IL_00f6:
							num2 = 8;
							continue;
							IL_0347:
							num2 = 5;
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
					<comp>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<comp>5__2 = null;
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
		private struct <OpenMeetingSettlementView>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationNightHealingPanel <>4__this;

			private CultivationComponent <comp>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationNightHealingPanel cultivationNightHealingPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 3);
					ETTask eTTask = default;
					ETTask<bool> eTTask3 = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							((BasePanel)(cultivationNightHealingPanel)).Close((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
							goto end_IL_0037;
						case 1:
							((ETTask)(eTTask)).GetResult();
							eTTask3 = ((ETTask<bool>)(((CultivationNetworkComponent)(((CultivationComponent)(<comp>5__2)).NetworkComp())).RequestCultivateNightMeetingResult())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask3)).IsCompleted)
							{
								num2 = 7;
								break;
							}
							goto IL_00ae;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02bc;
						case 5:
							num2 = ((!((ETTask<bool>)(eTTask3)).GetResult()) ? 6 : 0);
							break;
						case 0:
							((GameObject)(((UnityEngine.Component)(((CultivationNightHealingPanelBase)(cultivationNightHealingPanel)).u_ComImageBlurRectTransform)).gameObject)).Active((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							((BasePanel)(cultivationNightHealingPanel)).OpenView<NightHealingEndView, bool>((((byte)(1))) != 0);
							goto end_IL_0037;
						default:
							num2 = ((num == (1)) ? 8 : 2);
							break;
						case 7:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask3;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask3, ref this);
							return;
						case 8:
							eTTask3 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ae;
						case 2:
						{
							<comp>5__2 = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_CultivationStoryStageRequestBatch evt_CultivationStoryStageRequestBatch = new Evt_CultivationStoryStageRequestBatch
							{
								CurrentStage = (cfg.Cultivation.EScheduleStageType)105
							};
							TraceRt.ViewEnter((434082787));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (evt_CultivationStoryStageRequestBatch));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 9;
								break;
							}
							goto IL_02bc;
						}
						case 9:
							{
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							}
							IL_02bc:
							num2 = 1;
							break;
							IL_00ae:
							num2 = 5;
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
					<comp>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<comp>5__2 = null;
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
		private struct <ShowPanel>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationNightHealingPanel <>4__this;

			private int <foreverCode>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationNightHealingPanel cultivationNightHealingPanel = <>4__this;
				try
				{
					if (num != 0)
					{
						int num2 = 0;
						while (true)
						{
							switch (num2)
							{
							default:
								if (!((UIBase)(cultivationNightHealingPanel)).ActiveSelf)
								{
									num2 = 2;
									continue;
								}
								goto IL_0079;
							case 2:
								((UIBase)(cultivationNightHealingPanel)).SetActive((((byte)(1))) != 0);
								goto IL_0079;
							case 1:
								break;
								IL_0079:
								num2 = 1;
								continue;
							}
							break;
						}
						<foreverCode>5__2 = ((PanelMgr)(cultivationNightHealingPanel.m_PanelMgr)).BanLayerOptionForever();
					}
					try
					{
						int num2 = ((num == 0) ? 2 : 1);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							default:
								eTTask = ((ETTask)(((BaseWindow)(cultivationNightHealingPanel)).OnOpenTween())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_012e;
							case 3:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 2:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_012e;
							case 0:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_012e:
								num2 = 0;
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
								((PanelMgr)(cultivationNightHealingPanel.m_PanelMgr)).RecoverLayerOptionForever((<foreverCode>5__2));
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

		private readonly List<(ECultivationStorySourceType Type, int LogicID, bool IsGuideStory)> m_HidingStories = new List<(ECultivationStorySourceType, int, bool)>();

		protected override void Initialize()
		{
			((GameObject)(((UnityEngine.Component)(((CultivationNightHealingPanelBase)(this)).u_ComImageBlurRectTransform)).gameObject)).Active((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((SkipMgr)(YIUIFramework.Singleton<SkipMgr>.Inst)).CloseSkip();
		}

		protected override void Start()
		{
			EventDispatcherComponent eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_CultivationLogicStoryPlayStart>)(new Action<Evt_CultivationLogicStoryPlayStart>(OnGuideStoryStart)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_CultivationLogicStoryPlayEnd>)(new Action<Evt_CultivationLogicStoryPlayEnd>(OnGuideStoryEnd)), (((byte)(0))) != 0);
		}

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			((BasePanel)(this)).GetDependentRes((List<string>)(lstRes), (ParamVo)(paramVo));
			lstRes.Add("VGameUI/Common/Prefabs/CommonStatusTips.prefab");
			lstRes.Add("VGameUI/Common/Prefabs/Item/Item_IconDes.prefab");
			lstRes.Add("VGameUI/CultivationSchedule/Prefabs/Items/CultivationStatusBrief.prefab");
		}

		protected override void OnDestroy()
		{
			int num = 10;
			CultivationComponent cultivationComponent2 = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			object obj2 = default;
			CultivationScheduleComponent cultivationScheduleComponent = default;
			object obj3 = default;
			Scene scene2 = default;
			Scene scene = default;
			while (true)
			{
				object obj4;
				object obj;
				switch (num)
				{
				case 11:
					obj4 = null;
					goto IL_0176;
				case 9:
					obj4 = ((CultivationComponent)(cultivationComponent2)).ScheduleComp();
					goto IL_0176;
				case 1:
					obj = null;
					goto IL_0135;
				case 4:
					eventDispatcherComponent = (EventDispatcherComponent)obj2;
					if (eventDispatcherComponent != null)
					{
						num = 3;
						break;
					}
					goto IL_005b;
				case 6:
					cultivationScheduleComponent = (CultivationScheduleComponent)obj3;
					if (cultivationScheduleComponent != null)
					{
						num = 7;
						break;
					}
					return;
				case 8:
					obj4 = null;
					goto IL_0176;
				case 3:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_CultivationLogicStoryPlayStart>)(new Action<Evt_CultivationLogicStoryPlayStart>(OnGuideStoryStart)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_CultivationLogicStoryPlayEnd>)(new Action<Evt_CultivationLogicStoryPlayEnd>(OnGuideStoryEnd)));
					goto IL_005b;
				case 2:
				{
					Scene clientScene2 = YIUIComponent.ClientScene;
					if (clientScene2 == null)
					{
						scene2 = clientScene2;
						num = 11;
					}
					else
					{
						scene2 = clientScene2;
						num = 5;
					}
					break;
				}
				case 5:
				{
					CultivationComponent cultivationComponent = ((Entity)(scene2)).CultivationComp();
					if (cultivationComponent == null)
					{
						cultivationComponent2 = cultivationComponent;
						num = 8;
					}
					else
					{
						cultivationComponent2 = cultivationComponent;
						num = 9;
					}
					break;
				}
				case 7:
					((CultivationScheduleComponent)(cultivationScheduleComponent)).ClearInteractData();
					return;
				default:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 1;
					}
					else
					{
						scene = clientScene;
						num = 0;
					}
					break;
				}
				case 0:
					{
						obj = ((Entity)(scene)).GetComponent<EventDispatcherComponent>();
						goto IL_0135;
					}
					IL_0176:
					obj3 = obj4;
					num = 6;
					break;
					IL_005b:
					num = 2;
					break;
					IL_0135:
					obj2 = obj;
					num = 4;
					break;
				}
			}
		}

		protected override void OnOpenTweenStart()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((default));
			((BasePanel)(this)).OnOpenTweenStart();
		}

		protected override void OnCloseTweenStart()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((default));
			((BasePanel)(this)).OnCloseTweenStart();
		}

		[AsyncStateMachine(typeof(<OnOpen>d__6))]
		public unsafe ETTask<bool> OnOpen(List<string> p1)
		{
			<OnOpen>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__7))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__8))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__9))]
		public unsafe ETTask<bool> OnOpen(int p1)
		{
			<OnOpen>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenHealingSettlementView>d__10))]
		private unsafe ETTask OpenHealingSettlementView()
		{
			<OpenHealingSettlementView>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenMeetingSettlementView>d__11))]
		private unsafe ETTask OpenMeetingSettlementView()
		{
			<OpenMeetingSettlementView>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnGuideStoryStart(Evt_CultivationLogicStoryPlayStart evt)
		{
						goto __obf_state_763_default;
			__obf_state_763_2:
				if (evt.Type == (ECultivationStorySourceType)2)
				{
					goto __obf_state_763_6;
				}
				goto IL_002a;
			__obf_state_763_default:
				if (!evt.IsGuideStory)
				{
					goto __obf_state_763_3;
				}
				goto IL_0073;
			__obf_state_763_6:
				if (!CultivationStoryUtil.ShouldHideForStageStory((evt.LogicID)))
				{
					return;
				}
				goto IL_002a;
			__obf_state_763_0:
				if (!evt.IsGuideStory)
				{
					goto __obf_state_763_2;
				}
				goto IL_002a;
			__obf_state_763_5:
				if (evt.Type != (ECultivationStorySourceType)2)
				{
					return;
				}
				goto IL_0073;
			__obf_state_763_3:
				if (evt.Type != (ECultivationStorySourceType)3)
				{
					goto __obf_state_763_5;
				}
				goto IL_0073;
			__obf_state_763_1:
				{
					m_HidingStories.Add((evt.Type, evt.LogicID, evt.IsGuideStory));
					((ETTask)(((CultivationNightHealingPanel)(this)).HidePanel())).Coroutine();
					return;
				}
			IL_0073:
				goto __obf_state_763_0;
			IL_002a:
				goto __obf_state_763_1;


		}

		private void OnGuideStoryEnd(Evt_CultivationLogicStoryPlayEnd evt)
		{
						goto __obf_state_764_default;
			__obf_state_764_0:
				if (m_HidingStories.Count == 0)
				{
					goto __obf_state_764_1;
				}
				return;
			__obf_state_764_1:
				((ETTask)(((CultivationNightHealingPanel)(this)).ShowPanel())).Coroutine();
				return;
			__obf_state_764_default:
				if (!m_HidingStories.Remove((evt.Type, evt.LogicID, evt.IsGuideStory)))
				{
					return;
				}
				goto __obf_state_764_0;


		}

		[AsyncStateMachine(typeof(<HidePanel>d__15))]
		private unsafe ETTask HidePanel()
		{
			<HidePanel>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ShowPanel>d__16))]
		private unsafe ETTask ShowPanel()
		{
			<ShowPanel>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
