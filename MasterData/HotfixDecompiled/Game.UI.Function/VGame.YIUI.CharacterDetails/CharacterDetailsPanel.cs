namespace VGame.YIUI.CharacterDetails
{
	[PanelEvent]
	public sealed class CharacterDetailsPanel : CharacterDetailsPanelBase, IYIUIOpen<int, bool, System.Action, string>, IYIUIOpen, IYIUIOpen<int, bool, System.Action, string, bool>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <<AfterUnlockStory>b__51_0>d : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharacterDetailsPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterDetailsPanel characterDetailsPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							((ETTask)(((CharacterUnlockHelper)(characterDetailsPanel.unlockHelper)).FlushUnlockStoryAsync())).Coroutine();
							eTTask = ((ETTask)(((CharacterDetailsPanel)(characterDetailsPanel)).OnUnlockSuccessFromDetails())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00e8;
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e8;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00e8:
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
		private struct <AfterUnlockStory>d__51 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharacterDetailsPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterDetailsPanel CS$<>8__locals5 = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 9);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							((ETTask)(eTTask)).GetResult();
							((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanelAsync<CharacterUnlockPanel>((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0)))).Coroutine();
							((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanelAsync<CharacterDetailsPanel>((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).Coroutine();
							((ETTask)(((CharacterUnlockHelper)(CS$<>8__locals5.unlockHelper)).FlushUnlockStoryAsync())).Coroutine();
							((ETTask)(NewbieHelper.NewbieEnterGame((System.Action)(null)))).Coroutine();
							break;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02f5;
						case 3:
							num2 = (((CharacterDetailsPanel)(CS$<>8__locals5)).ShouldContinueNewbieAfterUnlock() ? 1 : 2);
							continue;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01bc;
						case 1:
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<PureWhitePanel>((EWindowOpenOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_02f5;
						default:
							num2 = ((num == (1)) ? 7 : 3);
							continue;
						case 2:
							eTTask = ((ETTask)(SystemStoryUtil.PlayCharacterDetailStory((cfg.ip_character.IPCharacterEnum)((int)CS$<>8__locals5._ipCharacterEnum), (string)("WhiteScreenLoadingPanel"), (Func<ETTask>)((Func<ETTask>)([AsyncStateMachine(typeof(<<AfterUnlockStory>b__51_0>d))] () =>
							{
								<<AfterUnlockStory>b__51_0>d obj = default;
								obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
								obj.<>4__this = CS$<>8__locals5;
								obj.<>1__state = -1;
								((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
								return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
							}))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_01bc;
						case 8:
							{
								((ETTask)(eTTask)).GetResult();
								((CharacterDetailsPanel)(CS$<>8__locals5)).TryStartFourthCharacterStarUpGuide();
								break;
							}
							IL_02f5:
							num2 = 5;
							continue;
							IL_01bc:
							num2 = 8;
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
		private struct <DisplayCharacterSwitchPanel>d__59 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public bool active;

			public CharacterDetailsPanel <>4__this;

			public bool changeSubView;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterDetailsPanel characterDetailsPanel = <>4__this;
				try
				{
					int num2 = num switch
					{
						0 => 10, 
						2 => 0, 
						3 => 5, 
						1 => 7, 
						_ => 1, 
					};
					ETTask eTTask = default;
					ICharacterDetailSubView characterDetailSubView2 = default;
					ICharacterDetailSubView characterDetailSubView = default;
					while (true)
					{
						switch (num2)
						{
						case 17:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01f9;
						case 2:
							num = (<>1__state = 3);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0156;
						case 12:
							((ETTask)(eTTask)).GetResult();
							goto IL_01d4;
						case 14:
							((CharacterDetailsPanel)(characterDetailsPanel)).SetCharacterSwitchPanelActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							((CharacterDetailsPanel)(characterDetailsPanel)).RefreshSwitchList();
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30038), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
							eTTask = ((ETTask)(((Animator)(((CharacterDetailsPanelBase)(characterDetailsPanel)).u_ComPop_CharaterSwitchAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.ShowHash), (1913848805), (1908845755), (0), (ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 17;
								continue;
							}
							goto IL_0570;
						case 10:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_013e;
						default:
							num2 = ((!active) ? 8 : 16);
							continue;
						case 13:
							eTTask = ((ETTask)(((ICharacterDetailSubView)(characterDetailSubView2)).WaitCharacterSwitchPanelDisplay((((byte)(1))) != 0, ((changeSubView ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_013e;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0570;
						case 8:
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30039), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
							eTTask = ((ETTask)(((Animator)(((CharacterDetailsPanelBase)(characterDetailsPanel)).u_ComPop_CharaterSwitchAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.HideHash), (1913848805), (1908845755), (0), (ExprUtility.Multiply((-1691519837), (0))), (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0156;
						case 16:
							characterDetailSubView2 = characterDetailsPanel.u_CurrentOpenView as ICharacterDetailSubView;
							if (characterDetailSubView2 != null)
							{
								num2 = 13;
								continue;
							}
							goto IL_01d4;
						case 4:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 9:
							((ETTask)(eTTask)).GetResult();
							break;
						case 6:
							((ETTask)(eTTask)).GetResult();
							((CharacterDetailsPanel)(characterDetailsPanel)).SetCharacterSwitchPanelActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							characterDetailSubView = characterDetailsPanel.u_CurrentOpenView as ICharacterDetailSubView;
							if (characterDetailSubView != null)
							{
								num2 = 11;
								continue;
							}
							break;
						case 11:
							eTTask = ((ETTask)(((ICharacterDetailSubView)(characterDetailSubView)).WaitCharacterSwitchPanelDisplay((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, ((changeSubView ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_01f9;
						case 15:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_01d4:
							num2 = 14;
							continue;
							IL_0156:
							num2 = 6;
							continue;
							IL_01f9:
							num2 = 15;
							continue;
							IL_013e:
							num2 = 12;
							continue;
							IL_0570:
							num2 = 9;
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
		private struct <HideView>d__69 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharacterDetailsPanel <>4__this;

			public bool closeTween;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterDetailsPanel characterDetailsPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0057;
						default:
							if (characterDetailsPanel.u_CurrentOpenView != null)
							{
								num2 = 2;
								break;
							}
							goto end_IL_0037;
						case 2:
							{
								eTTask = ((ETTask)(((BaseView)(characterDetailsPanel.u_CurrentOpenView)).CloseAsync(((closeTween ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									break;
								}
								goto IL_0057;
							}
							IL_0057:
							num2 = 3;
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
		private struct <OnBeforeSwitchView>d__97 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharacterDetailsViewEnum targetView;

			private EventDispatcherComponent <dispatcher>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = num switch
					{
						1 => 13, 
						2 => 5, 
						0 => 11, 
						_ => 4, 
					};
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							<dispatcher>5__2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
							if (<dispatcher>5__2 == null)
							{
								goto end_IL_0030;
							}
							num2 = 9;
							continue;
						case 1:
							((EventDispatcherComponent)(<dispatcher>5__2)).Dispatch((new DisplayEvent((DisplayEventType)6, new int[ExprUtility.Xor((-2097817526), (-2097817525))])));
							goto end_IL_0030;
						case 13:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01be;
						case 12:
						{
							EventDispatcherComponent eventDispatcherComponent = <dispatcher>5__2;
							int eventType = 5;
							int[] array = new int[1];
							array[ExprUtility.Multiply((-1691519837), (0))] = ExprUtility.Xor((-2097817526), (-2097817525));
							((EventDispatcherComponent)(eventDispatcherComponent)).Dispatch((new DisplayEvent((DisplayEventType)eventType, array)));
							goto end_IL_0030;
						}
						case 9:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							break;
						case 11:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							break;
						case 7:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_01b2;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01b2;
						case 2:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 10:
							((EventDispatcherComponent)(<dispatcher>5__2)).Dispatch((new DisplayEvent((DisplayEventType)5, new int[ExprUtility.Xor((-2097817526), (-2097817525))])));
							goto end_IL_0030;
						case 3:
							((ETTask)(eTTask)).GetResult();
							switch (targetView)
							{
							case CharacterDetailsViewEnum.CultivationStarsView:
								num2 = 10;
								continue;
							case CharacterDetailsViewEnum.BattleStarsView:
								num2 = 12;
								continue;
							case CharacterDetailsViewEnum.TwoPeopleStarsView:
								num2 = 1;
								continue;
							}
							goto end_IL_0030;
						case 0:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_01be;
						case 8:
							{
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							}
							IL_01be:
							num2 = 7;
							continue;
							IL_01b2:
							num2 = 3;
							continue;
						}
						num2 = 6;
						continue;
						end_IL_0030:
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
					<dispatcher>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<dispatcher>5__2 = null;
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
		private struct <OnCharacterIncreaseSuccess>d__85 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public CharacterDetailsPanel <>4__this;

			private object <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterDetailsPanel characterDetailsPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask awaiter = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ea;
						default:
							awaiter = ((ETTask)(((YIUI_CharacterDetailsComponent)(characterDetailsPanel._characterDetailsComponent)).UpdateCharacterData((cfg.ip_character.IPCharacterEnum)((int)characterDetailsPanel._ipCharacterEnum)))).GetAwaiter();
							if (!((ETTask)(awaiter)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00ea;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 1:
							{
								((ETTask)(awaiter)).GetResult();
								((CharacterDetailsPanel)(characterDetailsPanel)).UpdateCharacterInfo();
								((CharacterDetailsPanel)(characterDetailsPanel)).RefreshIncreaseBtn();
								((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
								break;
							}
							IL_00ea:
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
					Exception exception = ex;
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>t__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnClickUnlockCharacterOrIncreaseStarsBtn>d__46 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public CharacterDetailsPanel <>4__this;

			private object <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterDetailsPanel characterDetailsPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 12 : 5);
					string text2 = default;
					cfg.ip_character.CIPCharacter cIPCharacter = default;
					ETTask awaiter = default;
					IPCharacterData iPCharacterData = default;
					while (true)
					{
						switch (num2)
						{
						case 8:
						{
							string text = ZString.Format((string)(text2), (string)(((cfg.ip_character.CIPCharacter)(cIPCharacter)).Name));
							int num3 = ExprUtility.Multiply((-1691519837), (0));
							int num4 = 0;
							TraceRt.ViewEnter((129452665));
							UIHelper.ShowTips((string)(text), (TipsMode)(num3), (num4));
							TraceRt.ViewExit();
							break;
						}
						case 3:
						{
							string text3 = Lang.GetText((300841), (((byte)(0))) != 0);
							int num5 = 0;
							int num6 = 0;
							TraceRt.ViewEnter((67958));
							UIHelper.ShowTips((string)(text3), (TipsMode)(num5), (num6));
							TraceRt.ViewExit();
							break;
						}
						case 2:
							((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideWaitEventNotify
							{
								Key = "ClickIncreaseBtn"
							}));
							awaiter = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<IncreaseStarsPanel, int, int>(((int)characterDetailsPanel._ipCharacterEnum), (((YIUI_CharacterDetailsComponent)(characterDetailsPanel._characterDetailsComponent)).IpCharacterData.BattleCharacterID), (EWindowOpenOption)(0)))).GetAwaiter();
							if (!((ETTask)(awaiter)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_02f9;
						case 10:
						{
							string text4 = YIUIL10N.GetText((300207));
							int num7 = 0;
							int num8 = 0;
							TraceRt.ViewEnter((325259721));
							UIHelper.ShowTips((string)(text4), (TipsMode)(num7), (num8));
							TraceRt.ViewExit();
							break;
						}
						case 5:
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02f9;
						case 1:
							num2 = (characterDetailsPanel.CanIncrease ? 0 : 10);
							continue;
						case 11:
							((ETTask)(((CharacterDetailsPanel)(characterDetailsPanel)).TryUnlockCharacter())).Coroutine();
							break;
						case 6:
							num2 = ((iPCharacterData.Level < 5) ? 14 : 8);
							continue;
						default:
							if (!characterDetailsPanel._isSwitchBusy)
							{
								num2 = 13;
								continue;
							}
							break;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 0:
							iPCharacterData = ((CharacterComponent)(characterDetailsPanel._characterComponent)).GetUnlockedIPCharacter((cfg.ip_character.IPCharacterEnum)((int)characterDetailsPanel._ipCharacterEnum));
							cIPCharacter = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).Get((cfg.ip_character.IPCharacterEnum)((int)characterDetailsPanel._ipCharacterEnum));
							text2 = YIUIL10N.GetText((ExprUtility.Add((-1501607445), (1501907997))));
							if (cIPCharacter == null || text2 == null)
							{
								break;
							}
							num2 = 6;
							continue;
						case 13:
							if (((CharacterDetailsPanel)(characterDetailsPanel)).IpCharacterData != null)
							{
								num2 = 9;
								continue;
							}
							goto IL_02bd;
						case 9:
							if (!((CharacterDetailsPanel)(characterDetailsPanel)).IpCharacterData.Unlocked)
							{
								goto IL_02bd;
							}
							num2 = 1;
							continue;
						case 14:
							num2 = ((((CharacterComponent)(characterDetailsPanel._characterComponent)).GetUnlockedIPCharacterCount() >= ((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).CanIncreaseUnlockCount) ? 2 : 3);
							continue;
						case 7:
							{
								((ETTask)(awaiter)).GetResult();
								break;
							}
							IL_02f9:
							num2 = 7;
							continue;
							IL_02bd:
							num2 = 11;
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
					Exception exception = ex;
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>t__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventSelectConfirmAction>d__61 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharacterDetailsPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterDetailsPanel characterDetailsPanel = <>4__this;
				try
				{
					int num2 = num switch
					{
						6 => 20, 
						4 => 8, 
						5 => 16, 
						0 => 23, 
						2 => 0, 
						1 => 13, 
						3 => 1, 
						_ => 27, 
					};
					ETTask eTTask = default;
					ETTask<CultivationStarsView> eTTask4 = default;
					ETTask<BattleStarsView> eTTask3 = default;
					ETTask<TwoPeopleStarsView> eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						case 24:
							num = (<>1__state = 3);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							eTTask4 = (ETTask<CultivationStarsView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0580;
						case 29:
							((ETTask)(eTTask)).GetResult();
							switch (characterDetailsPanel._characterDetailsViewEnum)
							{
							case CharacterDetailsViewEnum.BattleStarsView:
								num2 = 21;
								continue;
							case CharacterDetailsViewEnum.CultivationStarsView:
								num2 = 6;
								continue;
							case CharacterDetailsViewEnum.TwoPeopleStarsView:
								num2 = 10;
								continue;
							}
							goto IL_03a1;
						case 21:
							eTTask3 = ((ETTask<BattleStarsView>)(((BasePanel)(characterDetailsPanel)).OpenViewAsync<BattleStarsView>())).GetAwaiter();
							if (!((ETTask<BattleStarsView>)(eTTask3)).IsCompleted)
							{
								num2 = 26;
								continue;
							}
							goto IL_016c;
						case 3:
							if (characterDetailsPanel._selectIpCharacterEnum == cfg.ip_character.IPCharacterEnum.None)
							{
								goto IL_02ea;
							}
							num2 = 11;
							continue;
						case 12:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((CharacterDetailsPanel)(characterDetailsPanel)).DisplayCharacterSwitchPanel((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 24;
								continue;
							}
							goto IL_0663;
						case 7:
							((ETTask<CultivationStarsView>)(eTTask4)).GetResult();
							goto IL_03a1;
						case 18:
							num = (<>1__state = 6);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0663;
						case 20:
							eTTask2 = (ETTask<TwoPeopleStarsView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0703;
						case 2:
							if (characterDetailsPanel._canOperateCharacter)
							{
								num2 = 3;
								continue;
							}
							goto IL_02ea;
						case 23:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_040f;
						default:
							if (characterDetailsPanel._selectIpCharacterEnum != characterDetailsPanel._ipCharacterEnum)
							{
								num2 = 2;
								continue;
							}
							goto IL_02ea;
						case 9:
							num = (<>1__state = 4);
							<>u__1 = eTTask4;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask4, ref this);
							return;
						case 4:
							((ETTask<TwoPeopleStarsView>)(eTTask2)).GetResult();
							goto IL_03a1;
						case 19:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_045b;
						case 28:
							((ETTask)(eTTask)).GetResult();
							break;
						case 16:
							eTTask3 = (ETTask<BattleStarsView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_016c;
						case 13:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_041b;
						case 6:
							eTTask4 = ((ETTask<CultivationStarsView>)(((BasePanel)(characterDetailsPanel)).OpenViewAsync<CultivationStarsView>())).GetAwaiter();
							if (!((ETTask<CultivationStarsView>)(eTTask4)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_0580;
						case 26:
							num = (<>1__state = 5);
							<>u__1 = eTTask3;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask3, ref this);
							return;
						case 17:
							eTTask = ((ETTask)(((CharacterDetailsPanel)(characterDetailsPanel)).DisplayCharacterSwitchPanel((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 12;
								continue;
							}
							goto IL_040f;
						case 11:
							characterDetailsPanel._ipCharacterEnum = characterDetailsPanel._selectIpCharacterEnum;
							((CharacterDetailsPanel)(characterDetailsPanel)).RefreshIncreaseBtnByLocalData();
							eTTask = ((ETTask)(((YIUI_CharacterDetailsComponent)(characterDetailsPanel._characterDetailsComponent)).UpdateCharacterData((cfg.ip_character.IPCharacterEnum)((int)characterDetailsPanel._ipCharacterEnum)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 19;
								continue;
							}
							goto IL_041b;
						case 25:
							((ETTask<BattleStarsView>)(eTTask3)).GetResult();
							goto IL_03a1;
						case 10:
							eTTask2 = ((ETTask<TwoPeopleStarsView>)(((BasePanel)(characterDetailsPanel)).OpenViewAsync<TwoPeopleStarsView>())).GetAwaiter();
							if (!((ETTask<TwoPeopleStarsView>)(eTTask2)).IsCompleted)
							{
								num2 = 18;
								continue;
							}
							goto IL_0703;
						case 15:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 14:
							((ETTask)(eTTask)).GetResult();
							((CharacterDetailsPanel)(characterDetailsPanel)).UpdateCharacterInfo();
							((CharacterDetailsPanel)(characterDetailsPanel)).RefreshIncreaseBtn();
							((CharacterDetailsPanel)(characterDetailsPanel)).ResetBtnStatus();
							eTTask = ((ETTask)(SystemStoryUtil.SwitchCharacterDetailStory((cfg.ip_character.IPCharacterEnum)((int)characterDetailsPanel._ipCharacterEnum)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 15;
								continue;
							}
							goto IL_045b;
						case 22:
							{
								((CharacterDetailsPanel)(characterDetailsPanel)).TryStartFourthCharacterStarUpGuide();
								break;
							}
							IL_02ea:
							num2 = 17;
							continue;
							IL_0580:
							num2 = 7;
							continue;
							IL_016c:
							num2 = 25;
							continue;
							IL_041b:
							num2 = 14;
							continue;
							IL_045b:
							num2 = 5;
							continue;
							IL_040f:
							num2 = 28;
							continue;
							IL_03a1:
							num2 = 22;
							continue;
							IL_0703:
							num2 = 4;
							continue;
							IL_0663:
							num2 = 29;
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
		private struct <OnEventShowFullLevelInfoAction>d__57 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharacterDetailsPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterDetailsPanel characterDetailsPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 6 : 7);
					ETTask eTTask2 = default;
					ETTask<CharacterFullLevelInfo> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e2;
						case 1:
							eTTask2 = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00e2;
						case 4:
							eTTask = (ETTask<CharacterFullLevelInfo>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a9;
						default:
							num2 = ((num != (1)) ? 3 : 4);
							continue;
						case 0:
							((ETTask)(eTTask2)).GetResult();
							eTTask = ((ETTask<CharacterFullLevelInfo>)(((CharacterComponent)(characterDetailsPanel._characterComponent)).RequestCharacterFullLevelInfo((cfg.ip_character.IPCharacterEnum)((int)characterDetailsPanel._ipCharacterEnum), (5)))).GetAwaiter();
							if (!((ETTask<CharacterFullLevelInfo>)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_00a9;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 8:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							if (!characterDetailsPanel._isSwitchBusy)
							{
								num2 = 1;
								continue;
							}
							break;
						case 5:
							{
								CharacterFullLevelInfo characterFullLevelInfo = ((ETTask<CharacterFullLevelInfo>)(eTTask)).GetResult();
								characterDetailsPanel._characterFullLevelInfo = characterFullLevelInfo;
								((CharacterDetailsPanel)(characterDetailsPanel)).UpdateBtnStatus();
								break;
							}
							IL_00a9:
							num2 = 5;
							continue;
							IL_00e2:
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
		private struct <OnOpen>d__63 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CharacterDetailsPanel <>4__this;

			public int id;

			public bool showIncreaseBtn;

			public System.Action closeCallback;

			public string originPanel;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterDetailsPanel characterDetailsPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_008d;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask<bool>)(((CharacterDetailsPanel)(characterDetailsPanel)).OnOpen((id), ((showIncreaseBtn ? ((byte)1) : ((byte)0))) != 0, (System.Action)(closeCallback), (string)(originPanel), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_008d;
						case 3:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_008d:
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
		private struct <OnOpen>d__64 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CharacterDetailsPanel <>4__this;

			public bool newbieGuide;

			public string originPanel;

			public int id;

			public System.Action closeCallback;

			public bool showIncreaseBtn;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterDetailsPanel characterDetailsPanel = <>4__this;
				bool flag;
				try
				{
					switch (0)
					{
					default:
						_ = 1;
						try
						{
							int num2 = ((num != 0) ? 15 : 19);
							ETTask eTTask2 = default;
							DataAnalysisComponent dataAnalysisComponent = default;
							object obj = default;
							int num3 = default;
							ETTask<TwoPeopleStarsView> eTTask = default;
							Scene scene = default;
							while (true)
							{
								int num4;
								object obj2;
								switch (num2)
								{
								case 0:
									((ETTask)(eTTask2)).GetResult();
									((CharacterDetailsPanel)(characterDetailsPanel)).UpdateCharacterInfo();
									num2 = ((((CharacterDetailsPanelBase)(characterDetailsPanel)).u_UIIncreaseBtn_New != null) ? 27 : 23);
									continue;
								case 23:
									Log.Error((string)("u_UIIncreaseBtn_New is null"));
									goto IL_0563;
								case 19:
									eTTask2 = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_02d2;
								case 12:
									characterDetailsPanel.unlockHelper.isNewbieGuide = characterDetailsPanel.isNewbieGuide;
									goto IL_0399;
								case 10:
									Log.Error((string)("u_ComBtn_HomeRectTransform is null"));
									goto IL_018e;
								case 8:
									dataAnalysisComponent = (DataAnalysisComponent)obj;
									num2 = ((dataAnalysisComponent == null) ? 20 : 24);
									continue;
								case 1:
									characterDetailsPanel.originPanelName = originPanel;
									characterDetailsPanel._ipCharacterEnum = (cfg.ip_character.IPCharacterEnum)id;
									characterDetailsPanel._closeCallback = closeCallback;
									characterDetailsPanel.CanIncrease = showIncreaseBtn;
									num2 = ((((CharacterDetailsPanelBase)(characterDetailsPanel)).u_UIPanel_Back != null) ? 3 : 4);
									continue;
								case 25:
								{
									bool flag2 = (byte)num3 != 0;
									((GameObject)(((UnityEngine.Component)(((Panel_BackBase)(((CharacterDetailsPanelBase)(characterDetailsPanel)).u_UIPanel_Back)).u_ComBtn_HomeRectTransform)).gameObject)).SetActive(((flag2 ? ((byte)1) : ((byte)0))) != 0);
									goto IL_018e;
								}
								case 9:
									num = (<>1__state = 1);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 24:
									((DataAnalysisComponent)(dataAnalysisComponent)).OpenSpecialPanelNumberLog((string)("CharacterDetailsPanel"), (string)(originPanel));
									((DataAnalysisComponent)(dataAnalysisComponent)).OpenPanelTimeLog();
									goto IL_00e3;
								case 26:
									num4 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_05b1;
								case 20:
									Log.Error((string)("DataAnalysisComponent is null"));
									goto IL_00e3;
								case 2:
									((CharacterDetailsPanel)(characterDetailsPanel)).RefreshIncreaseBtnByLocalData();
									eTTask2 = ((ETTask)(((YIUI_CharacterDetailsComponent)(characterDetailsPanel._characterDetailsComponent)).UpdateCharacterData((cfg.ip_character.IPCharacterEnum)((int)characterDetailsPanel._ipCharacterEnum)))).GetAwaiter();
									if (!((ETTask)(eTTask2)).IsCompleted)
									{
										num2 = 17;
										continue;
									}
									goto IL_02d2;
								case 5:
									obj2 = null;
									goto IL_05a3;
								case 13:
									eTTask = (ETTask<TwoPeopleStarsView>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0118;
								case 22:
									eTTask = ((ETTask<TwoPeopleStarsView>)(((BasePanel)(characterDetailsPanel)).OpenViewAsync<TwoPeopleStarsView>())).GetAwaiter();
									if (!((ETTask<TwoPeopleStarsView>)(eTTask)).IsCompleted)
									{
										num2 = 9;
										continue;
									}
									goto IL_0118;
								case 21:
									characterDetailsPanel._characterDetailsViewEnum = (CharacterDetailsViewEnum)2;
									num2 = ((characterDetailsPanel._characterComponent == null) ? 6 : 2);
									continue;
								case 3:
									num2 = ((!(UnityEngine.Object)(((Panel_BackBase)(((CharacterDetailsPanelBase)(characterDetailsPanel)).u_UIPanel_Back)).u_ComBtn_HomeRectTransform) == (UnityEngine.Object)(null)) ? 7 : 10);
									continue;
								case 14:
									num4 = ((originPanel != "CharacterCreatTeamPanel") ? 1 : 0);
									goto IL_05b1;
								case 11:
									obj2 = ((Entity)(scene)).DataAnalysisComp();
									goto IL_05a3;
								case 28:
									characterDetailsPanel.isNewbieGuide = newbieGuide;
									if (characterDetailsPanel.unlockHelper != null)
									{
										num2 = 12;
										continue;
									}
									goto IL_0399;
								case 17:
									num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
									return;
								case 18:
								{
									Scene clientScene = YIUIComponent.ClientScene;
									if (clientScene == null)
									{
										scene = clientScene;
										num2 = 5;
									}
									else
									{
										scene = clientScene;
										num2 = 11;
									}
									continue;
								}
								case 7:
									num2 = ((!showIncreaseBtn) ? 26 : 14);
									continue;
								case 6:
									Log.Error((string)("_characterComponent is null"));
									flag = (byte)(0) != 0;
									break;
								default:
									num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 28 : 13);
									continue;
								case 4:
									Log.Error((string)("u_UIPanel_Back is null"));
									goto IL_018e;
								case 27:
									((CharacterDetailsPanel)(characterDetailsPanel)).RefreshIncreaseBtn();
									goto IL_0563;
								case 16:
									{
										((ETTask<TwoPeopleStarsView>)(eTTask)).GetResult();
										((CharacterDetailsPanel)(characterDetailsPanel)).RegisterEvent();
										((Animator)(((CharacterDetailsPanelBase)(characterDetailsPanel)).u_ComPop_CharaterSwitchAnimator)).CancelCurrentAnimation();
										((CharacterDetailsPanel)(characterDetailsPanel)).SetCharacterSwitchPanelActive((((byte)(0))) != 0);
										characterDetailsPanel._canOperateCharacter = (byte)(0) != 0;
										characterDetailsPanel._canOperateCharacter = SystemStoryUtil.IsCharacterDetailIdle();
										((CharacterDetailsPanel)(characterDetailsPanel)).TryStartFourthCharacterStarUpGuide();
										flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
										break;
									}
									IL_02d2:
									num2 = 0;
									continue;
									IL_0563:
									num2 = 22;
									continue;
									IL_018e:
									num2 = 21;
									continue;
									IL_0399:
									num2 = 18;
									continue;
									IL_0118:
									num2 = 16;
									continue;
									IL_05a3:
									obj = obj2;
									num2 = 8;
									continue;
									IL_05b1:
									num3 = num4;
									num2 = 25;
									continue;
									IL_00e3:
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
							default:
							{
								Exception ex2 = ex;
								Log.Error((string)(ZString.Format((string)("CharacterDetailsPanel.OnOpen Exception: {0}"), (Exception)(ex2))));
								flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								break;
							}
							}
						}
						break;
					}
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception ex4 = ex3;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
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
		private struct <OnUnlockSuccessFromDetails>d__49 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharacterDetailsPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterDetailsPanel characterDetailsPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((YIUI_CharacterDetailsComponent)(characterDetailsPanel._characterDetailsComponent)).UpdateCharacterData((cfg.ip_character.IPCharacterEnum)((int)characterDetailsPanel._ipCharacterEnum)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00fd;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00fd;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								((CharacterDetailsPanel)(characterDetailsPanel)).UpdateCharacterInfo();
								((CharacterDetailsPanel)(characterDetailsPanel)).RefreshIncreaseBtn();
								((CharacterDetailsPanel)(characterDetailsPanel)).RefreshCharacterDataList();
								((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_UI_CharacterUnlocked
								{
									IP = characterDetailsPanel._ipCharacterEnum
								}));
								break;
							}
							IL_00fd:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ShowPnlBack>d__102 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharacterDetailsPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterDetailsPanel characterDetailsPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							((UIBase)(((CharacterDetailsPanelBase)(characterDetailsPanel)).u_UIPanel_Back)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							eTTask = ((ETTask)(((Panel_Back)(((CharacterDetailsPanelBase)(characterDetailsPanel)).u_UIPanel_Back)).PlayShowAnim())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00a8;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a8;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00a8:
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
		private struct <SwitchToNextView>d__86 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharacterDetailsPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterDetailsPanel characterDetailsPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 4 : 1);
					ETTask eTTask = default;
					CharacterDetailsViewEnum characterDetailsViewEnum = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							((ETTask)(eTTask)).GetResult();
							break;
						case 0:
							((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
							eTTask = ((ETTask)(((CharacterDetailsPanel)(characterDetailsPanel)).SwitchView((CharacterDetailsViewEnum)((int)characterDetailsViewEnum)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_010b;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_010b;
						default:
							{
								characterDetailsViewEnum = ((CharacterDetailsPanel)(characterDetailsPanel)).GetNextView((CharacterDetailsViewEnum)((int)characterDetailsPanel._characterDetailsViewEnum));
								if (characterDetailsViewEnum != characterDetailsPanel._characterDetailsViewEnum)
								{
									num2 = 0;
									continue;
								}
								break;
							}
							IL_010b:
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
		private struct <SwitchToPreviousView>d__87 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharacterDetailsPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterDetailsPanel characterDetailsPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 2);
					ETTask eTTask = default;
					CharacterDetailsViewEnum characterDetailsViewEnum = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
							eTTask = ((ETTask)(((CharacterDetailsPanel)(characterDetailsPanel)).SwitchView((CharacterDetailsViewEnum)((int)characterDetailsViewEnum)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0107;
						default:
							characterDetailsViewEnum = ((CharacterDetailsPanel)(characterDetailsPanel)).GetPreviousView((CharacterDetailsViewEnum)((int)characterDetailsPanel._characterDetailsViewEnum));
							if (characterDetailsViewEnum != characterDetailsPanel._characterDetailsViewEnum)
							{
								num2 = 1;
								continue;
							}
							break;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0107;
						case 4:
							((ETTask)(eTTask)).GetResult();
							break;
						case 0:
							{
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							}
							IL_0107:
							num2 = 4;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <SwitchView>d__90 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharacterDetailsPanel <>4__this;

			public CharacterDetailsViewEnum targetView;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterDetailsPanel characterDetailsPanel = <>4__this;
				try
				{
					int num2 = num switch
					{
						0 => 14, 
						1 => 0, 
						4 => 7, 
						2 => 1, 
						5 => 17, 
						3 => 10, 
						_ => 12, 
					};
					ETTask eTTask2 = default;
					ETTask<BattleStarsView> eTTask3 = default;
					ETTask<CultivationStarsView> eTTask4 = default;
					ETTask<TwoPeopleStarsView> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							((ETTask)(eTTask2)).GetResult();
							eTTask3 = ((ETTask<BattleStarsView>)(((BasePanel)(characterDetailsPanel)).OpenViewAsync<BattleStarsView>())).GetAwaiter();
							if (!((ETTask<BattleStarsView>)(eTTask3)).IsCompleted)
							{
								num2 = 22;
								continue;
							}
							goto IL_03ac;
						case 9:
							num = (<>1__state = 2);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 7:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0669;
						case 0:
							eTTask4 = (ETTask<CultivationStarsView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_065d;
						case 8:
							((ETTask)(eTTask2)).GetResult();
							eTTask = ((ETTask<TwoPeopleStarsView>)(((BasePanel)(characterDetailsPanel)).OpenViewAsync<TwoPeopleStarsView>())).GetAwaiter();
							if (!((ETTask<TwoPeopleStarsView>)(eTTask)).IsCompleted)
							{
								num2 = 21;
								continue;
							}
							goto IL_047d;
						case 17:
							eTTask = (ETTask<TwoPeopleStarsView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_047d;
						case 14:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0465;
						case 18:
							((BasePanel)(characterDetailsPanel)).CloseView<TwoPeopleStarsView>((((byte)(1))) != 0);
							eTTask2 = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((2000), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 19;
								continue;
							}
							goto IL_0465;
						case 11:
							((ETTask<BattleStarsView>)(eTTask3)).GetResult();
							goto IL_019e;
						case 4:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask4;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask4, ref this);
							return;
						case 16:
							((ETTask)(eTTask2)).GetResult();
							eTTask4 = ((ETTask<CultivationStarsView>)(((BasePanel)(characterDetailsPanel)).OpenViewAsync<CultivationStarsView>())).GetAwaiter();
							if (!((ETTask<CultivationStarsView>)(eTTask4)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_065d;
						case 2:
							((BasePanel)(characterDetailsPanel)).CloseView<TwoPeopleStarsView>((((byte)(1))) != 0);
							eTTask2 = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((2000), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_0103;
						case 1:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0103;
						case 6:
							num = (<>1__state = ExprUtility.Add((2018297415), (-2018297411)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 21:
							num = (<>1__state = 5);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 22:
							num = (<>1__state = 3);
							<>u__1 = eTTask3;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask3, ref this);
							return;
						case 19:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 13:
							((ETTask<CultivationStarsView>)(eTTask4)).GetResult();
							goto IL_019e;
						case 10:
							eTTask3 = (ETTask<BattleStarsView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03ac;
						case 20:
							((BasePanel)(characterDetailsPanel)).CloseView<CultivationStarsView>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							((BasePanel)(characterDetailsPanel)).CloseView<BattleStarsView>((((byte)(1))) != 0);
							eTTask2 = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((2000), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_0669;
						default:
							characterDetailsPanel._isSwitchBusy = (byte)(1) != 0;
							((ETTask)(((CharacterDetailsPanel)(characterDetailsPanel)).DisplayCharacterSwitchPanel((((byte)(0))) != 0, (((byte)(0))) != 0))).Coroutine();
							characterDetailsPanel._characterDetailsViewEnum = targetView;
							((ETTask)(((CharacterDetailsPanel)(characterDetailsPanel)).OnBeforeSwitchView((CharacterDetailsViewEnum)((int)targetView)))).Coroutine();
							switch (targetView)
							{
							case CharacterDetailsViewEnum.CultivationStarsView:
								num2 = 18;
								continue;
							case CharacterDetailsViewEnum.TwoPeopleStarsView:
								num2 = 20;
								continue;
							case CharacterDetailsViewEnum.BattleStarsView:
								num2 = 2;
								continue;
							}
							goto IL_019e;
						case 15:
							((ETTask<TwoPeopleStarsView>)(eTTask)).GetResult();
							goto IL_019e;
						case 3:
							{
								((CharacterDetailsPanel)(characterDetailsPanel)).ResetBtnStatus();
								characterDetailsPanel._isSwitchBusy = (byte)(0) != 0;
								break;
							}
							IL_0669:
							num2 = 8;
							continue;
							IL_0103:
							num2 = 5;
							continue;
							IL_019e:
							num2 = 3;
							continue;
							IL_0465:
							num2 = 16;
							continue;
							IL_03ac:
							num2 = 11;
							continue;
							IL_047d:
							num2 = 15;
							continue;
							IL_065d:
							num2 = 13;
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
		private struct <TryUnlockCharacter>d__48 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharacterDetailsPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterDetailsPanel characterDetailsPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 5);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							((CharacterDetailsPanel)(characterDetailsPanel)).InitUnlockHelper();
							goto IL_00d7;
						case 4:
							eTTask = ((ETTask)(((CharacterUnlockHelper)(characterDetailsPanel.unlockHelper)).RequestCharacterUnlockCost())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00ab;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ab;
						default:
							if (characterDetailsPanel.unlockHelper == null)
							{
								num2 = 2;
								continue;
							}
							goto IL_00d7;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								bool unlockable = ((CharacterUnlockHelper)(characterDetailsPanel.unlockHelper)).QueryUnlockable((cfg.ip_character.IPCharacterEnum)((int)characterDetailsPanel._ipCharacterEnum));
								List<(int, int)> list = ((CharacterUnlockHelper)(characterDetailsPanel.unlockHelper)).CommonCostData;
								Evt_OpenUnlockCostPop evt_OpenUnlockCostPop = new Evt_OpenUnlockCostPop
								{
									IP = (int)characterDetailsPanel._ipCharacterEnum,
									Unlockable = unlockable,
									CommonItemList = list,
									SpecialItemList = ((CharacterUnlockHelper)(characterDetailsPanel.unlockHelper)).SpecialCostData,
									CommonEnough = ((CharacterUnlockHelper)(characterDetailsPanel.unlockHelper)).HasEnoughGoods((List<(int, int)>)(list)),
									SpecialEnough = ((CharacterUnlockHelper)(characterDetailsPanel.unlockHelper)).HasEnoughGoods((List<(int, int)>)(((CharacterUnlockHelper)(characterDetailsPanel.unlockHelper)).SpecialCostData))
								};
								((CharacterUnlockHelper)(characterDetailsPanel.unlockHelper)).OnOpenCostPop((evt_OpenUnlockCostPop), (string)("CharacterDetailsPanel"));
								break;
							}
							IL_00d7:
							num2 = 4;
							continue;
							IL_00ab:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <WaitDisplayIdleStart>d__91 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharacterDetailsPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterDetailsPanel characterDetailsPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_011d;
						default:
						{
							characterDetailsPanel._idleStartTcs = ETTask.Create((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							ETTask idleStartTcs = characterDetailsPanel._idleStartTcs;
							((ETTask)(((CharacterDetailsPanel)(characterDetailsPanel)).WaitIdleStartTimeout((ETTask)(idleStartTcs)))).Coroutine();
							eTTask = ((ETTask)(idleStartTcs)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_011d;
						}
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_011d:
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
		private struct <WaitIdleStartTimeout>d__92 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharacterDetailsPanel <>4__this;

			public ETTask tcs;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterDetailsPanel characterDetailsPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							((ETTask)(eTTask)).GetResult();
							if (characterDetailsPanel._idleStartTcs == tcs)
							{
								num2 = 4;
								continue;
							}
							goto end_IL_0037;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							break;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							characterDetailsPanel._idleStartTcs = null;
							((ETTask)(tcs)).SetResult();
							goto end_IL_0037;
						default:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((0x5C36BFB3 ^ 1547086019), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							break;
						}
						num2 = 0;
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

		private CharacterComponent _characterComponent;

		private YIUI_CharacterDetailsComponent _characterDetailsComponent;

		private cfg.ip_character.IPCharacterEnum _ipCharacterEnum;

		private System.Action _closeCallback;

		private bool isNewbieGuide;

		private CharacterFullLevelInfo _characterFullLevelInfo;

		private const int FullLevel = 5;

		private const int CurLevelTextID = 300859;

		private const int FullLevelTextID = 300860;

		private const int IncreaseBtnTextID = 300861;

		private const int UnlockBtnTextID = 300862;

		private const int SwitchCancelTextID = 300863;

		private const int SwitchConfirmTextID = 300864;

		private bool _isCurStatus = (byte)(1) != 0;

		private YIUILoopScroll<ItemCharacterData, Item_CharaterList> _characterLoopScroll;

		private List<ItemCharacterData> _characterDataList = new List<ItemCharacterData>();

		private cfg.ip_character.IPCharacterEnum _selectIpCharacterEnum;

		private CharacterDetailsViewEnum _characterDetailsViewEnum;

		private Vector2 _dragStartPosition;

		private Vector2 _dragCurrentPosition;

		private const float SwipeThreshold = 50f;

		private bool _isDragging;

		private bool _canOperateCharacter;

		private const int FullStarLevelHintID = 300552;

		private const int IncreaseDisableHintID = 300207;

		private bool CanIncrease;

		private CharacterUnlockHelper unlockHelper;

		private string originPanelName;

		private bool _isSwitchBusy;

		private bool switchListDirty = (byte)(1) != 0;

		private ETTask _idleStartTcs;

		private const int IdleStartTimeoutMs = 6000;

		private IPCharacterData IpCharacterData => ((YIUI_CharacterDetailsComponent)(_characterDetailsComponent)).IpCharacterData;

		private string CurLevelStr => YIUIL10N.GetText((300859));

		private string FullLevelStr => YIUIL10N.GetText((ExprUtility.Add((-1246965153), (1247266013))));

		private string IncreaseBtnStr => YIUIL10N.GetText((300861));

		private string UnlockBtnStr => YIUIL10N.GetText((300862));

		protected override void Initialize()
		{
			((CharacterDetailsPanel)(this)).Init();
			((CharacterDetailsPanel)(this)).InitUnlockHelper();
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_Close_EXP_Tips>)(new Action<Evt_UI_Close_EXP_Tips>(OnCloseExpTips)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_CloseAllCharacterDetailTips>)(new Action<Evt_UI_CloseAllCharacterDetailTips>(OnCloseCharacterDetailTips)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_ShowStyleDetail>)(new Action<Evt_UI_ShowStyleDetail>(OnShowStyleDetail)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_OnIncreaseSuccess>)(new Action<Evt_UI_OnIncreaseSuccess>(OnCharacterIncreaseSuccess)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<UpdateCharacterFullLevelInfo>)(new Action<UpdateCharacterFullLevelInfo>(OnUpdateCharacterFullLevelInfo)), (((byte)(0))) != 0);
			((CharacterDetailsPanel)(this)).InitSwipeDetection();
		}

		private void InitSwipeDetection()
		{
			EventTrigger eventTrigger = default;
						goto __obf_state_850_default;
			__obf_state_850_0:
				eventTrigger = ((GameObject)(OwnerGameObject)).AddComponent<EventTrigger>();
				goto IL_0062;
			__obf_state_850_default:
				eventTrigger = ((GameObject)(OwnerGameObject)).GetComponent<EventTrigger>();
				if ((UnityEngine.Object)(eventTrigger) == (UnityEngine.Object)(null))
				{
					goto __obf_state_850_0;
				}
				goto IL_0062;
			__obf_state_850_1:
				{
					EventTrigger.Entry entry = new EventTrigger.Entry
					{
						eventID = (EventTriggerType)13
					};
					((UnityEvent<BaseEventData>)(entry.callback)).AddListener((UnityAction<BaseEventData>)((UnityAction<BaseEventData>)((BaseEventData data) =>
					{
						((CharacterDetailsPanel)(this)).OnBeginDrag((PointerEventData)((PointerEventData)data));
					})));
					((EventTrigger)(eventTrigger)).triggers.Add(entry);
					EventTrigger.Entry entry2 = new EventTrigger.Entry
					{
						eventID = (EventTriggerType)5
					};
					((UnityEvent<BaseEventData>)(entry2.callback)).AddListener((UnityAction<BaseEventData>)((UnityAction<BaseEventData>)((BaseEventData data) =>
					{
						((CharacterDetailsPanel)(this)).OnDrag((PointerEventData)((PointerEventData)data));
					})));
					((EventTrigger)(eventTrigger)).triggers.Add(entry2);
					EventTrigger.Entry entry3 = new EventTrigger.Entry
					{
						eventID = (EventTriggerType)(14)
					};
					((UnityEvent<BaseEventData>)(entry3.callback)).AddListener((UnityAction<BaseEventData>)((UnityAction<BaseEventData>)((BaseEventData data) =>
					{
						((CharacterDetailsPanel)(this)).OnEndDrag((PointerEventData)((PointerEventData)data));
					})));
					((EventTrigger)(eventTrigger)).triggers.Add(entry3);
					return;
				}
			IL_0062:
				goto __obf_state_850_1;


		}

		protected override void OnDestroy()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_UI_Close_EXP_Tips>)(new Action<Evt_UI_Close_EXP_Tips>(OnCloseExpTips)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_UI_CloseAllCharacterDetailTips>)(new Action<Evt_UI_CloseAllCharacterDetailTips>(OnCloseCharacterDetailTips)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_UI_ShowStyleDetail>)(new Action<Evt_UI_ShowStyleDetail>(OnShowStyleDetail)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_UI_OnIncreaseSuccess>)(new Action<Evt_UI_OnIncreaseSuccess>(OnCharacterIncreaseSuccess)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<UpdateCharacterFullLevelInfo>)(new Action<UpdateCharacterFullLevelInfo>(OnUpdateCharacterFullLevelInfo)));
			((Btn_Common_Big)(((CharacterDetailsPanelBase)(this)).u_UIIncreaseBtn_New)).RemoveBtnAction((UnityAction)(new UnityAction(OnClickUnlockCharacterOrIncreaseStarsBtn)));
			((Btn_Common_Small)(((CharacterDetailsPanelBase)(this)).u_UIBtn_Cancel_New)).RemoveBtnAction((UnityAction)(new UnityAction(OnEventSelectCancelAction)));
			((Btn_Common_Small)(((CharacterDetailsPanelBase)(this)).u_UIBtn_Confirm_New)).RemoveBtnAction((UnityAction)(new UnityAction(OnSwitchConfirmClicked)));
			unlockHelper = null;
		}

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			((CharacterDetailsPanelBase)(this)).GetDependentRes((List<string>)(lstRes), (ParamVo)(paramVo));
			lstRes.Add("VGameUI/Common/Prefabs/CommonStatusTips.prefab");
			lstRes.Add("VGameUI/Common/Prefabs/Item/Item_Attribute.prefab");
			lstRes.Add("VGameUI/Common/Prefabs/Item/Item_ResistCard.prefab");
			lstRes.Add("VGameUI/Common/Prefabs/Item/Item_SkillCard_1.prefab");
			lstRes.Add("VGameUI/Common/Prefabs/Item/Item_StyleTxtContent.prefab");
			lstRes.Add("VGameUI/Common/Prefabs/Item/Item_LogicSkill_2.prefab");
			lstRes.Add("VGameUI/Common/Prefabs/Item/Item_SkillCard_2.prefab");
		}

		[AsyncStateMachine(typeof(<OnClickUnlockCharacterOrIncreaseStarsBtn>d__46))]
		private void OnClickUnlockCharacterOrIncreaseStarsBtn()
		{
			<OnClickUnlockCharacterOrIncreaseStarsBtn>d__46 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}

		private void InitUnlockHelper()
		{
			unlockHelper = new CharacterUnlockHelper();
			unlockHelper.isNewbieGuide = isNewbieGuide;
			unlockHelper.BeforeUnlockStory = null;
			unlockHelper.AfterUnlockStory = AfterUnlockStory;
		}

		[AsyncStateMachine(typeof(<TryUnlockCharacter>d__48))]
		private unsafe ETTask TryUnlockCharacter()
		{
			<TryUnlockCharacter>d__48 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnUnlockSuccessFromDetails>d__49))]
		private unsafe ETTask OnUnlockSuccessFromDetails()
		{
			<OnUnlockSuccessFromDetails>d__49 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void TryStartFourthCharacterStarUpGuide()
		{
			NewbieGuideComponent newbieGuideComponent = default;
			IPCharacterData iPCharacterData = default;
			RedPointComponent redPointComponent = default;
						goto __obf_state_851_default;
			__obf_state_851_2:
				if (((NewbieGuideComponent)(newbieGuideComponent)).IsGuideCompleted((3002101)))
				{
					return;
				}
				goto __obf_state_851_8;
			__obf_state_851_3:
				iPCharacterData = ((CharacterComponent)(_characterComponent)).GetIPCharacter((Func<IPCharacterData, bool>)((Func<IPCharacterData, bool>)((IPCharacterData x) => ((x == null) ? 0 : 1) switch
				{
					0 => (byte)(0) != 0, 
					_ => x.IP == _ipCharacterEnum, 
				})));
				if (iPCharacterData != null)
				{
					goto __obf_state_851_7;
				}
				return;
			__obf_state_851_8:
				redPointComponent = ((Entity)(YIUIComponent.ClientScene)).RedPointComp();
				if (redPointComponent == null)
				{
					return;
				}
				goto __obf_state_851_9;
			__obf_state_851_6:
				newbieGuideComponent = ((Entity)(YIUIComponent.ClientScene)).NewbieGuideComp();
				if (newbieGuideComponent != null)
				{
					goto __obf_state_851_2;
				}
				return;
			__obf_state_851_1:
				if (_characterComponent != null)
				{
					goto __obf_state_851_3;
				}
				return;
			__obf_state_851_9:
				if (((RedPointComponent)(redPointComponent)).HasRedPoint((60)))
				{
					goto __obf_state_851_5;
				}
				return;
			__obf_state_851_7:
				if (iPCharacterData.Unlocked)
				{
					goto __obf_state_851_6;
				}
				return;
			__obf_state_851_5:
				if (GuideTriggerService.IsGuideRunning)
				{
					return;
				}
				goto __obf_state_851_0;
			__obf_state_851_default:
				if (!isNewbieGuide)
				{
					goto __obf_state_851_1;
				}
				return;
			__obf_state_851_0:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene = YIUIComponent.ClientScene;
					Evt_UI_NewbieGuide evt_UI_NewbieGuide = new Evt_UI_NewbieGuide
					{
						GuideID = 3002101
					};
					TraceRt.ViewEnter((343288846));
					ETTask eTTask = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (evt_UI_NewbieGuide));
					TraceRt.ViewExit();
					((ETTask)(eTTask)).Coroutine();
					return;
				}


		}

		[AsyncStateMachine(typeof(<AfterUnlockStory>d__51))]
		private unsafe ETTask AfterUnlockStory()
		{
			<AfterUnlockStory>d__51 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private bool ShouldContinueNewbieAfterUnlock()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				default:
					num = ((!isNewbieGuide) ? 1 : 0);
					break;
				case 0:
				{
					CharacterComponent characterComponent = ((Entity)(YIUIComponent.ClientScene)).CharacterComp();
					return ((((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).MAXCHARACTERUNLOCKSFORBEGINNERS - ((CharacterComponent)(characterComponent)).GetUnlockedIPCharacterCount() > 0) ? 1 : 0) == 0;
				}
				}
			}
		}

		private void RefreshIncreaseBtn()
		{
			int num = 1;
			int num8 = default;
			IPCharacterData iPCharacterData = default;
			int num6 = default;
			CharacterDetailsPanel characterDetailsPanel3 = default;
			CharacterDetailsPanel characterDetailsPanel = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				int num4;
				CharacterDetailsPanel characterDetailsPanel2;
				int num5;
				int num7;
				switch (num)
				{
				default:
					num = ((((CharacterDetailsPanel)(this)).IpCharacterData == null) ? 6 : 3);
					break;
				case 2:
				{
					bool flag = (byte)num8 != 0;
					bool flag2 = flag;
					IPCharacterData iPCharacterData2 = ((CharacterDetailsPanel)(this)).IpCharacterData;
					if (iPCharacterData2 == null)
					{
						iPCharacterData = iPCharacterData2;
						num6 = (flag2 ? 1 : 0);
						characterDetailsPanel3 = this;
						num = 5;
					}
					else
					{
						iPCharacterData = iPCharacterData2;
						num6 = (flag2 ? 1 : 0);
						characterDetailsPanel3 = this;
						num = 4;
					}
					break;
				}
				case 3:
					num4 = (((CharacterDetailsPanel)(this)).IpCharacterData.Unlocked ? 1 : 0);
					goto IL_00bd;
				case 5:
					characterDetailsPanel2 = characterDetailsPanel3;
					num5 = num6;
					num7 = 0;
					goto IL_00e9;
				case 4:
					characterDetailsPanel2 = characterDetailsPanel3;
					num5 = num6;
					num7 = ((((iPCharacterData.Level < 5) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_00e9;
				case 6:
					num4 = 0;
					goto IL_00bd;
				case 0:
					{
						((CharacterDetailsPanel)(characterDetailsPanel)).ApplyIncreaseBtn((((byte)num2)) != 0, (((byte)num3)) != 0);
						return;
					}
					IL_00e9:
					num3 = num7;
					num2 = num5;
					characterDetailsPanel = characterDetailsPanel2;
					num = 0;
					break;
					IL_00bd:
					num8 = num4;
					num = 2;
					break;
				}
			}
		}

		private void RefreshIncreaseBtnByLocalData()
		{
			int num = 6;
			IPCharacterData iPCharacterData = default;
			CharacterDetailsPanel characterDetailsPanel2 = default;
			int num6 = default;
			int num5 = default;
			CharacterDetailsPanel characterDetailsPanel = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				CharacterDetailsPanel characterDetailsPanel3;
				int num7;
				int num8;
				int num4;
				switch (num)
				{
				case 8:
					iPCharacterData = ((CharacterComponent)(_characterComponent)).GetIPCharacter((Func<IPCharacterData, bool>)((Func<IPCharacterData, bool>)((IPCharacterData x) => x.IP == _ipCharacterEnum)));
					num = ((iPCharacterData != null) ? 4 : 7);
					break;
				case 5:
					characterDetailsPanel3 = characterDetailsPanel2;
					num7 = num6;
					num8 = 0;
					goto IL_0130;
				default:
					num = ((_characterComponent == null) ? 3 : 8);
					break;
				case 3:
					((CharacterDetailsPanel)(this)).ApplyIncreaseBtn((((byte)(0))) != 0, (((byte)(0))) != 0);
					return;
				case 2:
					characterDetailsPanel3 = characterDetailsPanel2;
					num7 = num6;
					num8 = ((((iPCharacterData.Level < 5) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_0130;
				case 1:
				{
					bool flag = (byte)num5 != 0;
					bool flag2 = flag;
					if (iPCharacterData == null)
					{
						num6 = (flag2 ? 1 : 0);
						characterDetailsPanel2 = this;
						num = 5;
					}
					else
					{
						num6 = (flag2 ? 1 : 0);
						characterDetailsPanel2 = this;
						num = 2;
					}
					break;
				}
				case 7:
					num4 = 0;
					goto IL_0106;
				case 4:
					num4 = (iPCharacterData.Unlocked ? 1 : 0);
					goto IL_0106;
				case 0:
					{
						((CharacterDetailsPanel)(characterDetailsPanel)).ApplyIncreaseBtn((((byte)num2)) != 0, (((byte)num3)) != 0);
						return;
					}
					IL_0106:
					num5 = num4;
					num = 1;
					break;
					IL_0130:
					num3 = num8;
					num2 = num7;
					characterDetailsPanel = characterDetailsPanel3;
					num = 0;
					break;
				}
			}
		}

		private void ApplyIncreaseBtn(bool unlocked, bool isMaxLevel = false)
		{
			int num = 3;
			Btn_Common_Big btn_Common_Big3 = default;
			Btn_Common_Big btn_Common_Big = default;
			int num2 = default;
			while (true)
			{
				Btn_Common_Big btn_Common_Big2;
				Btn_Common_Big btn_Common_Big4;
				int num3;
				switch (num)
				{
				case 7:
					((Btn_Common_Big)(((CharacterDetailsPanelBase)(this)).u_UIIncreaseBtn_New)).SetBtnName((string)(((CharacterDetailsPanel)(this)).IncreaseBtnStr));
					btn_Common_Big2 = ((CharacterDetailsPanelBase)(this)).u_UIIncreaseBtn_New;
					if (CanIncrease)
					{
						btn_Common_Big3 = btn_Common_Big2;
						num = 5;
						break;
					}
					goto IL_0148;
				case 6:
					((Btn_Common_Big)(((CharacterDetailsPanelBase)(this)).u_UIIncreaseBtn_New)).SetBtnName((string)(((CharacterDetailsPanel)(this)).UnlockBtnStr));
					((Btn_Common_Big)(((CharacterDetailsPanelBase)(this)).u_UIIncreaseBtn_New)).SetBtnState((Btn_Common_Big.EBtn_Cultivation_BigState)(0));
					return;
				case 0:
					btn_Common_Big4 = btn_Common_Big3;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0160;
				case 2:
					btn_Common_Big4 = btn_Common_Big3;
					num3 = 2;
					goto IL_0160;
				default:
					if (((CharacterDetailsPanelBase)(this)).u_UIIncreaseBtn_New == null)
					{
						return;
					}
					num = 1;
					break;
				case 1:
					((Btn_Common_Big)(((CharacterDetailsPanelBase)(this)).u_UIIncreaseBtn_New)).SetBtnAudio((30014));
					num = ((!unlocked) ? 6 : 7);
					break;
				case 5:
					btn_Common_Big2 = btn_Common_Big3;
					if (isMaxLevel)
					{
						goto IL_0148;
					}
					btn_Common_Big3 = btn_Common_Big2;
					num = 0;
					break;
				case 4:
					{
						((Btn_Common_Big)(btn_Common_Big)).SetBtnState((Btn_Common_Big.EBtn_Cultivation_BigState)(num2));
						return;
					}
					IL_0160:
					num2 = num3;
					btn_Common_Big = btn_Common_Big4;
					num = 4;
					break;
					IL_0148:
					btn_Common_Big3 = btn_Common_Big2;
					num = 2;
					break;
				}
			}
		}

		private void RefreshCharacterDataList()
		{
			switchListDirty = (byte)(1) != 0;
		}

		[AsyncStateMachine(typeof(<OnEventShowFullLevelInfoAction>d__57))]
		protected unsafe override ETTask OnEventShowFullLevelInfoAction()
		{
			<OnEventShowFullLevelInfoAction>d__57 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventSelectCancelAction()
		{
			_selectIpCharacterEnum = _ipCharacterEnum;
			((ETTask)(((CharacterDetailsPanel)(this)).DisplayCharacterSwitchPanel((((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
		}

		[AsyncStateMachine(typeof(<DisplayCharacterSwitchPanel>d__59))]
		private unsafe ETTask DisplayCharacterSwitchPanel(bool active, bool changeSubView = true)
		{
			<DisplayCharacterSwitchPanel>d__59 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.active = active;
			obj.changeSubView = changeSubView;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetCharacterSwitchPanelActive(bool active)
		{
			((GameObject)(((UnityEngine.Component)(((CharacterDetailsPanelBase)(this)).u_ComPop_CharaterSwitchParentRectTransform)).gameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((CharacterDetailsPanelBase)(this)).u_ComPop_CharaterSwitchAnimator)).gameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
		}

		[AsyncStateMachine(typeof(<OnEventSelectConfirmAction>d__61))]
		protected unsafe override ETTask OnEventSelectConfirmAction()
		{
			<OnEventSelectConfirmAction>d__61 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void Init()
		{
						goto __obf_state_852_default;
			__obf_state_852_1:
				_characterLoopScroll = new YIUILoopScroll<ItemCharacterData, Item_CharaterList>(((CharacterDetailsPanelBase)(this)).u_ComLoopScrollVerticalGroupLoopVerticalScrollRect, CharacterItemRenderer);
				goto IL_003f;
			__obf_state_852_default:
				_characterComponent = ((Entity)(YIUIComponent.ClientScene)).CharacterComp();
				_characterDetailsComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_CharacterDetailsComponent>();
				if ((UnityEngine.Object)(((CharacterDetailsPanelBase)(this)).u_ComLoopScrollVerticalGroupLoopVerticalScrollRect) != (UnityEngine.Object)(null))
				{
					goto __obf_state_852_1;
				}
				goto IL_003f;
			__obf_state_852_2:
				{
					((UIBase)(((CharacterDetailsPanelBase)(this)).u_UIPanel_Back)).SetActive((((byte)(0))) != 0);
					((CharacterDetailsPanel)(this)).InitBtnStatus();
					return;
				}
			IL_003f:
				goto __obf_state_852_2;


		}

		[AsyncStateMachine(typeof(<OnOpen>d__63))]
		public unsafe ETTask<bool> OnOpen(int id, bool showIncreaseBtn, System.Action closeCallback, string originPanel)
		{
			<OnOpen>d__63 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.id = id;
			obj.showIncreaseBtn = showIncreaseBtn;
			obj.closeCallback = closeCallback;
			obj.originPanel = originPanel;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__64))]
		public unsafe ETTask<bool> OnOpen(int id, bool showIncreaseBtn, System.Action closeCallback, string originPanel, bool newbieGuide)
		{
			<OnOpen>d__64 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.id = id;
			obj.showIncreaseBtn = showIncreaseBtn;
			obj.closeCallback = closeCallback;
			obj.originPanel = originPanel;
			obj.newbieGuide = newbieGuide;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnClose()
		{
			switch (0)
			{
			}
			((BaseWindow)(this)).OnClose();
			((DataAnalysisComponent)(((Entity)(YIUIComponent.ClientScene)).DataAnalysisComp())).ClosePanelTimeLog((string)("CharacterDetailsPanel"));
			((CharacterDetailsPanel)(this)).UnRegisterEvent();
			if (originPanelName != "CharacterUnlockPanel")
			{
				SystemStoryUtil.StopCharacterDetailStory();
			}
		}

		protected override void OnOpenTweenStart()
		{
			((BasePanel)(this)).OnOpenTweenStart();
			((SystemBGMDomainManager)(StandardSingleton<SystemBGMDomainManager>.Instance)).EnterSystem((ESystemType)(36));
		}

		private void UpdateCharacterInfo()
		{
			int num = 1;
			cfg.ip_character.CIPCharacter cIPCharacter = default;
			while (true)
			{
				switch (num)
				{
				default:
					cIPCharacter = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).Get((cfg.ip_character.IPCharacterEnum)((int)_ipCharacterEnum));
					if (cIPCharacter == null)
					{
						return;
					}
					break;
				case 0:
					((Item_CharaHead_1)(((CharacterDetailsPanelBase)(this)).u_UIItem_CharaHead_1)).Update((cfg.ip_character.IPCharacterEnum)((int)_ipCharacterEnum), (string)(((cfg.ip_character.CIPCharacter)(cIPCharacter)).Name), (((CharacterDetailsPanel)(this)).IpCharacterData.Level), (Action<cfg.ip_character.IPCharacterEnum>)(new Action<cfg.ip_character.IPCharacterEnum>(OnChangeCharacter)));
					return;
				}
				num = 0;
			}
		}

		private void OnChangeCharacter(cfg.ip_character.IPCharacterEnum ipCharacterEnum)
		{
						goto __obf_state_853_default;
			__obf_state_853_default:
				if (_isSwitchBusy)
				{
					return;
				}
				goto __obf_state_853_2;
			__obf_state_853_0:
				((CharacterDetailsPanelBase)(this)).OnEventSelectCancelAction();
				return;
			__obf_state_853_3:
				if (((GameObject)(((UnityEngine.Component)(((CharacterDetailsPanelBase)(this)).u_ComPop_CharaterSwitchParentRectTransform)).gameObject)).activeSelf)
				{
					goto __obf_state_853_0;
				}
				goto IL_0074;
			__obf_state_853_2:
				if ((UnityEngine.Object)(((CharacterDetailsPanelBase)(this)).u_ComPop_CharaterSwitchParentRectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_853_3;
				}
				goto IL_0074;
			__obf_state_853_4:
				{
					_selectIpCharacterEnum = _ipCharacterEnum;
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_UI_CharacterDetailsUpdateSelect
					{
						IPCharacterEnum = _ipCharacterEnum
					}));
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
					((ETTask)(((CharacterDetailsPanel)(this)).DisplayCharacterSwitchPanel((((byte)(1))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
					return;
				}
			IL_0074:
				goto __obf_state_853_4;


		}

		[AsyncStateMachine(typeof(<HideView>d__69))]
		private unsafe ETTask HideView(bool closeTween)
		{
			<HideView>d__69 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.closeTween = closeTween;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void InitBtnStatus()
		{
			((TMP_Text)(((CharacterDetailsPanelBase)(this)).u_ComNomalGreenTextTextMeshProUGUI)).text = (string)(((CharacterDetailsPanel)(this)).FullLevelStr);
			((TMP_Text)(((CharacterDetailsPanelBase)(this)).u_ComNomalWhiteTextTextMeshProUGUI)).text = (string)(((CharacterDetailsPanel)(this)).FullLevelStr);
			((CharacterDetailsPanelBase)(this)).u_ComBtn_MidUIButton.btnAudioId = 9999;
			((Panel_Back)(((CharacterDetailsPanelBase)(this)).u_UIPanel_Back)).SetClickBack((System.Action)(new System.Action(ClickBack)));
			((Panel_Back)(((CharacterDetailsPanelBase)(this)).u_UIPanel_Back)).SetClickHome((System.Action)(new System.Action(ClickHome)));
			((Btn_Common_Big)(((CharacterDetailsPanelBase)(this)).u_UIIncreaseBtn_New)).SetBtnName((string)(((CharacterDetailsPanel)(this)).IncreaseBtnStr));
			((Btn_Common_Big)(((CharacterDetailsPanelBase)(this)).u_UIIncreaseBtn_New)).SetBtnState((Btn_Common_Big.EBtn_Cultivation_BigState)(2));
			((Btn_Common_Big)(((CharacterDetailsPanelBase)(this)).u_UIIncreaseBtn_New)).SetBtnAction((UnityAction)(new UnityAction(OnClickUnlockCharacterOrIncreaseStarsBtn)));
			((Btn_Common_Small)(((CharacterDetailsPanelBase)(this)).u_UIBtn_Cancel_New)).SetBtnAction((UnityAction)(new UnityAction(OnEventSelectCancelAction)));
			((Btn_Common_Small)(((CharacterDetailsPanelBase)(this)).u_UIBtn_Confirm_New)).SetBtnAction((UnityAction)(new UnityAction(OnSwitchConfirmClicked)));
			((Btn_Common_Small)(((CharacterDetailsPanelBase)(this)).u_UIBtn_Cancel_New)).SetBtnName((string)(YIUIL10N.GetText((300863))));
			((Btn_Common_Small)(((CharacterDetailsPanelBase)(this)).u_UIBtn_Confirm_New)).SetBtnName((string)(YIUIL10N.GetText((300864))));
		}

		private void OnSwitchConfirmClicked()
		{
			((ETTask)(((CharacterDetailsPanelBase)(this)).OnEventSelectConfirmAction())).Coroutine();
		}

		private void ClickBack()
		{
			int num = 5;
			CharacterDetailsViewEnum characterDetailsViewEnum = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((SystemBGMDomainManager)(StandardSingleton<SystemBGMDomainManager>.Instance)).LeaveSystem((ESystemType)(36));
					characterDetailsViewEnum = _characterDetailsViewEnum;
					num = ((characterDetailsViewEnum == CharacterDetailsViewEnum.CultivationStarsView) ? 0 : 3);
					break;
				default:
					if (_isSwitchBusy)
					{
						return;
					}
					num = 2;
					break;
				case 0:
					((ETTask)(((CharacterDetailsPanel)(this)).SwitchToNextView())).Coroutine();
					return;
				case 3:
					num = ((characterDetailsViewEnum != (CharacterDetailsViewEnum)ExprUtility.Xor((-2097817526), (-2097817525))) ? 7 : 4);
					break;
				case 4:
					((ETTask)(((CharacterDetailsPanel)(this)).SwitchToPreviousView())).Coroutine();
					return;
				case 8:
					_closeCallback();
					return;
				case 7:
					num = ((_closeCallback != null) ? 8 : 6);
					break;
				case 2:
					if (!_canOperateCharacter)
					{
						return;
					}
					num = 1;
					break;
				case 6:
					((BasePanel)(this)).Close((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
					return;
				}
			}
		}

		private void ClickHome()
		{
			((SystemBGMDomainManager)(StandardSingleton<SystemBGMDomainManager>.Instance)).LeaveSystem((ESystemType)(36));
			Scene clientScene = YIUIComponent.ClientScene;
			TraceRt.ViewEnter((471352300));
			ETTask eTTask = SystemDomainChangeHelper.GotoLobbyAsync((Scene)(clientScene), (string)("CommonLoadingPanel"));
			TraceRt.ViewExit();
			((ETTask)(eTTask)).Coroutine();
		}

		private void ResetBtnStatus()
		{
			((TMP_Text)(((CharacterDetailsPanelBase)(this)).u_ComNomalGreenTextTextMeshProUGUI)).text = (string)(((CharacterDetailsPanel)(this)).FullLevelStr);
			((TMP_Text)(((CharacterDetailsPanelBase)(this)).u_ComNomalWhiteTextTextMeshProUGUI)).text = (string)(((CharacterDetailsPanel)(this)).FullLevelStr);
			_isCurStatus = (byte)(1) != 0;
			((CharacterDetailsPanel)(this)).UpdateCharacterInfo();
		}

		private void UpdateBtnStatus()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!_isCurStatus) ? 3 : 2);
					break;
				case 2:
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new UpdateCharacterFullLevelInfo
					{
						Attributes = _characterFullLevelInfo.FullLevelAttributes,
						Specialities = _characterFullLevelInfo.FullLevelSpecialities,
						Level = 5,
						Full = ((byte)(1) != 0),
						FullLevelLeaderStatusID = _characterFullLevelInfo.FullLevelLeaderStatusID
					}));
					((TMP_Text)(((CharacterDetailsPanelBase)(this)).u_ComNomalGreenTextTextMeshProUGUI)).text = (string)(((CharacterDetailsPanel)(this)).CurLevelStr);
					((TMP_Text)(((CharacterDetailsPanelBase)(this)).u_ComNomalWhiteTextTextMeshProUGUI)).text = (string)(((CharacterDetailsPanel)(this)).CurLevelStr);
					goto IL_0026;
				case 3:
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new UpdateCharacterFullLevelInfo
					{
						Attributes = ((CharacterDetailsPanel)(this)).IpCharacterData.Attributes,
						Specialities = ((CharacterDetailsPanel)(this)).IpCharacterData.Specialities,
						Level = ((CharacterDetailsPanel)(this)).IpCharacterData.Level,
						Full = ((byte)ExprUtility.Multiply((-1691519837), (0)) != 0),
						FullLevelLeaderStatusID = _characterFullLevelInfo.FullLevelLeaderStatusID
					}));
					((TMP_Text)(((CharacterDetailsPanelBase)(this)).u_ComNomalGreenTextTextMeshProUGUI)).text = (string)(((CharacterDetailsPanel)(this)).FullLevelStr);
					((TMP_Text)(((CharacterDetailsPanelBase)(this)).u_ComNomalWhiteTextTextMeshProUGUI)).text = (string)(((CharacterDetailsPanel)(this)).FullLevelStr);
					goto IL_0026;
				case 1:
					{
						_isCurStatus = (_isCurStatus ? 1 : 0) == 0;
						return;
					}
					IL_0026:
					num = 1;
					break;
				}
			}
		}

		private void RefreshSwitchList()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					_characterDataList.Clear();
					((CharacterDetailsPanel)(this)).InitCharacterData();
					switchListDirty = (byte)(0) != 0;
					return;
				default:
					num = (switchListDirty ? 0 : 2);
					break;
				case 2:
					((YIUILoopScroll<ItemCharacterData, Item_CharaterList>)(_characterLoopScroll)).SetDataRefresh((IList<ItemCharacterData>)(_characterDataList));
					return;
				}
			}
		}

		private void InitCharacterData()
		{
			int num = 1;
			List<IPCharacterData> list = default;
			IPCharacterData current = default;
			while (true)
			{
				switch (num)
				{
				default:
					list = null;
					if (_characterComponent != null)
					{
						num = 0;
						break;
					}
					goto IL_0038;
				case 0:
					list = _characterComponent.IPCharacters;
					goto IL_0038;
				case 2:
					if (list.Count != 0)
					{
						num = 3;
						break;
					}
					return;
				case 3:
					{
						List<IPCharacterData>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								IL_009d:
								num = 2;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 1;
											continue;
										}
										break;
									case 2:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_0077;
									case 1:
										_characterDataList.Add(new ItemCharacterData
										{
											IPCharacterEnum = current.IP,
											IsUnlock = current.Unlocked
										});
										break;
									}
									goto IL_009d;
									continue;
									end_IL_0077:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								if (_characterLoopScroll != null)
								{
									break;
								}
								return;
							case 1:
								((YIUILoopScroll<ItemCharacterData, Item_CharaterList>)(_characterLoopScroll)).SetDataRefresh((IList<ItemCharacterData>)(_characterDataList));
								return;
							}
							num = 1;
						}
					}
					IL_0038:
					if (list == null)
					{
						return;
					}
					num = 2;
					break;
				}
			}
		}

		private void CharacterItemRenderer(int index, ItemCharacterData data, Item_CharaterList item, bool select)
		{
			if (item != null && data != null)
			{
				switch (0)
				{
				}
				((Item_CharaterList)(item)).OnUpdate((cfg.ip_character.IPCharacterEnum)((int)data.IPCharacterEnum), ((data.IsUnlock ? ((byte)1) : ((byte)0))) != 0, (Action<cfg.ip_character.IPCharacterEnum>)(new Action<cfg.ip_character.IPCharacterEnum>(OnSelectCharacterAction)));
			}
		}

		private void OnSelectCharacterAction(cfg.ip_character.IPCharacterEnum ipCharacterEnum)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!CharacterUnlockHelper.CheckCharacterDetailOrTips((cfg.ip_character.IPCharacterEnum)((int)ipCharacterEnum)))
					{
						return;
					}
					break;
				case 1:
					_selectIpCharacterEnum = ipCharacterEnum;
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_UI_CharacterDetailsUpdateSelect
					{
						IPCharacterEnum = _selectIpCharacterEnum
					}));
					return;
				}
				num = 1;
			}
		}

		private void OnCloseExpTips(Evt_UI_Close_EXP_Tips evt)
		{
			((CharacterDetailsPanel)(this)).Closeu_UIPnl_StyleDetail();
		}

		private void OnCloseCharacterDetailTips(Evt_UI_CloseAllCharacterDetailTips evt)
		{
			((CharacterDetailsPanel)(this)).Closeu_UIPnl_StyleDetail();
		}

		private void Closeu_UIPnl_StyleDetail()
		{
			((GameObject)(((UnityEngine.Component)(((CharacterDetailsPanelBase)(this)).u_ComMask_StyleDetailRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
		}

		private void OnShowStyleDetail(Evt_UI_ShowStyleDetail evt)
		{
			((GameObject)(((UnityEngine.Component)(((CharacterDetailsPanelBase)(this)).u_ComMask_StyleDetailRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
		}

		private void OnUpdateCharacterFullLevelInfo(UpdateCharacterFullLevelInfo fullLevelInfo)
		{
			int num = 1;
			cfg.ip_character.CIPCharacter cIPCharacter = default;
			while (true)
			{
				switch (num)
				{
				default:
					cIPCharacter = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).Get((cfg.ip_character.IPCharacterEnum)((int)_ipCharacterEnum));
					if (cIPCharacter == null)
					{
						return;
					}
					break;
				case 0:
					((Item_CharaHead_1)(((CharacterDetailsPanelBase)(this)).u_UIItem_CharaHead_1)).Update((cfg.ip_character.IPCharacterEnum)((int)_ipCharacterEnum), (string)(((cfg.ip_character.CIPCharacter)(cIPCharacter)).Name), (fullLevelInfo.Level), (Action<cfg.ip_character.IPCharacterEnum>)(new Action<cfg.ip_character.IPCharacterEnum>(OnChangeCharacter)));
					return;
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<OnCharacterIncreaseSuccess>d__85))]
		private void OnCharacterIncreaseSuccess(Evt_UI_OnIncreaseSuccess evt)
		{
			<OnCharacterIncreaseSuccess>d__85 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}

		[AsyncStateMachine(typeof(<SwitchToNextView>d__86))]
		private unsafe ETTask SwitchToNextView()
		{
			<SwitchToNextView>d__86 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<SwitchToPreviousView>d__87))]
		private unsafe ETTask SwitchToPreviousView()
		{
			<SwitchToPreviousView>d__87 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private CharacterDetailsViewEnum GetNextView(CharacterDetailsViewEnum currentView)
		{
			int num;
			switch (currentView)
			{
			default:
				num = 2;
				goto IL_0008;
			case CharacterDetailsViewEnum.CultivationStarsView:
				return (CharacterDetailsViewEnum)2;
			case CharacterDetailsViewEnum.TwoPeopleStarsView:
				num = 1;
				goto IL_0008;
			case CharacterDetailsViewEnum.BattleStarsView:
				{
					num = 0;
					goto IL_0008;
				}
				IL_0008:
				return num switch
				{
					0 => (CharacterDetailsViewEnum)(1), 
					2 => (CharacterDetailsViewEnum)(1), 
					_ => (CharacterDetailsViewEnum)(1), 
				};
			}
		}

		private CharacterDetailsViewEnum GetPreviousView(CharacterDetailsViewEnum currentView)
		{
			int num;
			switch (currentView)
			{
			case CharacterDetailsViewEnum.TwoPeopleStarsView:
				num = 1;
				goto IL_0008;
			case CharacterDetailsViewEnum.BattleStarsView:
				return (CharacterDetailsViewEnum)2;
			default:
				num = 2;
				goto IL_0008;
			case CharacterDetailsViewEnum.CultivationStarsView:
				{
					num = 0;
					goto IL_0008;
				}
				IL_0008:
				return num switch
				{
					0 => (CharacterDetailsViewEnum)(0), 
					2 => (CharacterDetailsViewEnum)(0), 
					_ => (CharacterDetailsViewEnum)(0), 
				};
			}
		}

		[AsyncStateMachine(typeof(<SwitchView>d__90))]
		private unsafe ETTask SwitchView(CharacterDetailsViewEnum targetView)
		{
			<SwitchView>d__90 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.targetView = targetView;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<WaitDisplayIdleStart>d__91))]
		private unsafe ETTask WaitDisplayIdleStart()
		{
			<WaitDisplayIdleStart>d__91 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<WaitIdleStartTimeout>d__92))]
		private unsafe ETTask WaitIdleStartTimeout(ETTask tcs)
		{
			<WaitIdleStartTimeout>d__92 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.tcs = tcs;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void NotifyIdleStart()
		{
			int num = 0;
			ETTask idleStartTcs = default;
			while (true)
			{
				switch (num)
				{
				default:
					idleStartTcs = _idleStartTcs;
					if (idleStartTcs == null)
					{
						return;
					}
					break;
				case 1:
					_idleStartTcs = null;
					((ETTask)(idleStartTcs)).SetResult();
					return;
				}
				num = 1;
			}
		}

		public void OnBeginDrag(PointerEventData eventData)
		{
			_isDragging = (byte)(1) != 0;
			_dragStartPosition = ((PointerEventData)(eventData)).position;
			_dragCurrentPosition = ((PointerEventData)(eventData)).position;
		}

		public void OnDrag(PointerEventData eventData)
		{
			_dragCurrentPosition = ((PointerEventData)(eventData)).position;
		}

		public void OnEndDrag(PointerEventData eventData)
		{
			int num = 0;
			Vector2 vector = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (Mathf.Abs((vector.x)) > -1668732347)
					{
						num = 2;
						break;
					}
					return;
				case 5:
					((ETTask)(((CharacterDetailsPanel)(this)).SwitchToPreviousView())).Coroutine();
					return;
				case 2:
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
					num = ((vector.x < 1913848805) ? 6 : 5);
					break;
				default:
					if (_isDragging)
					{
						num = 1;
						break;
					}
					return;
				case 3:
					_isDragging = (byte)(0) != 0;
					vector = (((PointerEventData)(eventData)).position) - (_dragStartPosition);
					if (Mathf.Abs((vector.x)) > Mathf.Abs((vector.y)))
					{
						num = 4;
						break;
					}
					return;
				case 6:
					((ETTask)(((CharacterDetailsPanel)(this)).SwitchToNextView())).Coroutine();
					return;
				case 1:
					if (_canOperateCharacter)
					{
						num = 3;
						break;
					}
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnBeforeSwitchView>d__97))]
		private unsafe ETTask OnBeforeSwitchView(CharacterDetailsViewEnum targetView)
		{
			<OnBeforeSwitchView>d__97 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.targetView = targetView;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void RegisterEvent()
		{
			int num = 0;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent != null)
					{
						break;
					}
					return;
				case 1:
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<DisplayEvent>)(new Action<DisplayEvent>(OnDisplayAnimEvent)), (((byte)(0))) != 0);
					return;
				}
				num = 1;
			}
		}

		private void UnRegisterEvent()
		{
			int num = 1;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent != null)
					{
						break;
					}
					return;
				case 0:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<DisplayEvent>)(new Action<DisplayEvent>(OnDisplayAnimEvent)));
					return;
				}
				num = 0;
			}
		}

		private void OnDisplayAnimEvent(DisplayEvent displayAnimEvent)
		{
						goto __obf_state_854_default;
			__obf_state_854_1:
				if (displayAnimEvent.EventType == (DisplayEventType)8)
				{
					goto __obf_state_854_4;
				}
				return;
			__obf_state_854_6:
				_canOperateCharacter = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				goto IL_0077;
			__obf_state_854_2:
				if (displayAnimEvent.EventType != (DisplayEventType)2)
				{
					goto __obf_state_854_3;
				}
				goto IL_0099;
			__obf_state_854_0:
				if (displayAnimEvent.EventType != (DisplayEventType)9)
				{
					goto __obf_state_854_2;
				}
				goto IL_00be;
			__obf_state_854_4:
				((CharacterDetailsPanel)(this)).NotifyIdleStart();
				return;
			__obf_state_854_5:
				_canOperateCharacter = (byte)(1) != 0;
				goto IL_0077;
			__obf_state_854_default:
				if (displayAnimEvent.EventType != (DisplayEventType)(1))
				{
					goto __obf_state_854_0;
				}
				goto IL_00be;
			__obf_state_854_3:
				{
					if (displayAnimEvent.EventType != (DisplayEventType)8)
					{
						goto IL_0077;
					}
					goto IL_0099;
				}
			IL_00be:
				goto __obf_state_854_6;
			IL_0077:
				goto __obf_state_854_1;
			IL_0099:
				goto __obf_state_854_5;


		}

		private bool SpecialIP()
		{
			return _ipCharacterEnum == (cfg.ip_character.IPCharacterEnum)ExprUtility.Add((2018297415), (-2018297411));
		}

		[AsyncStateMachine(typeof(<ShowPnlBack>d__102))]
		public unsafe ETTask ShowPnlBack()
		{
			<ShowPnlBack>d__102 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
