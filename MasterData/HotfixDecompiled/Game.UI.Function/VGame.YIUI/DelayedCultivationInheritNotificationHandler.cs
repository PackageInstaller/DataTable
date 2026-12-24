namespace VGame.YIUI
{
	[DelayedNotificationHandler]
	public class DelayedCultivationInheritNotificationHandler : DelayedNotificationHandler<DelayedCultivationInheritNotificationData>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Handle>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DelayedCultivationInheritNotificationHandler <>4__this;

			public DelayedNotificationComponent comp;

			private PanelMgr <panelMgr>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DelayedCultivationInheritNotificationHandler delayedCultivationInheritNotificationHandler = <>4__this;
				try
				{
					int num2 = 1;
					while (true)
					{
						switch (num2)
						{
						case 0:
							delayedCultivationInheritNotificationHandler._generation = comp.Generation;
							delayedCultivationInheritNotificationHandler._inheritSource = null;
							delayedCultivationInheritNotificationHandler._popupChoice = null;
							break;
						default:
							if ((uint)num > (uint)5)
							{
								goto IL_0077;
							}
							break;
						}
						break;
						IL_0077:
						num2 = 0;
					}
					try
					{
						num2 = num switch
						{
							4 => 25, 
							5 => 2, 
							3 => 5, 
							1 => 31, 
							2 => 32, 
							0 => 17, 
							_ => 28, 
						};
						ETTask eTTask = default;
						NewbieGuideComponent newbieGuideComponent = default;
						ETTask<bool> eTTask2 = default;
						while (true)
						{
							switch (num2)
							{
							case 21:
								if (delayedCultivationInheritNotificationHandler._inheritSource == null)
								{
									break;
								}
								num2 = 0;
								continue;
							case 20:
								((ETTask)(eTTask)).GetResult();
								eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 26;
									continue;
								}
								goto IL_07eb;
							case 5:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0504;
							default:
								newbieGuideComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<NewbieGuideComponent>();
								if (newbieGuideComponent != null)
								{
									num2 = 8;
									continue;
								}
								break;
							case 24:
								eTTask = ((ETTask)(((PanelMgr)(<panelMgr>5__2)).OpenPanelAsync<ReflectionCardInheritPanel, CultivationInheritSourceData>((CultivationInheritSourceData)(delayedCultivationInheritNotificationHandler._inheritSource), (EWindowOpenOption)(0)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 27;
									continue;
								}
								goto IL_0504;
							case 23:
								if (((DelayedCultivationInheritNotificationHandler)(delayedCultivationInheritNotificationHandler)).IsCurrentScope())
								{
									num2 = 4;
									continue;
								}
								break;
							case 30:
								((ETTask)(eTTask)).GetResult();
								goto IL_059a;
							case 4:
								if (delayedCultivationInheritNotificationHandler._popupChoice == null)
								{
									break;
								}
								num2 = 7;
								continue;
							case 14:
								eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 12;
									continue;
								}
								goto IL_0121;
							case 0:
							{
								<panelMgr>5__2 = YIUIFramework.Singleton<PanelMgr>.Inst;
								PanelMgr panelMgr = <panelMgr>5__2;
								CommonPopupData commonPopupData = new CommonPopupData
								{
									Content = ((string)(YIUIL10N.GetText((300238)))).ToStyle((ETextStyle)(ExprUtility.Xor((-2097817526), (-2097817525))), (((byte)(1))) != 0),
									Title = YIUIL10N.GetText((300588)),
									CancelLabel = YIUIL10N.GetText((300239)),
									OkLabel = YIUIL10N.GetText((300240)),
									Style = (MessageBoxStyle)3,
									EnableUIBlur = ((byte)(1) != 0),
									CommonPopupState = (CommonPopupState)(0)
								};
								object[] array = new object[ExprUtility.Xor((-2097817526), (-2097817525))];
								array[0] = delayedCultivationInheritNotificationHandler._inheritSource;
								commonPopupData.Args = array;
								commonPopupData.Callback = delayedCultivationInheritNotificationHandler.OnPopupChoice;
								eTTask = ((ETTask)(((PanelMgr)(panelMgr)).OpenPanelAsync<CommonPopupPanel, CommonPopupData>((CommonPopupData)(commonPopupData), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 19;
									continue;
								}
								goto IL_08c6;
							}
							case 16:
								eTTask2 = ((ETTask<bool>)(CultivationInheritUtil.InheritProcess((Action<CultivationInheritSourceData>)(new Action<CultivationInheritSourceData>(delayedCultivationInheritNotificationHandler.OnInheritSourceReady)), (System.Action)(null)))).GetAwaiter();
								if (!((ETTask<bool>)(eTTask2)).IsCompleted)
								{
									num2 = 18;
									continue;
								}
								goto IL_05c9;
							case 1:
								((ETTask)(eTTask)).GetResult();
								goto IL_0198;
							case 10:
								if (((PanelMgr)(<panelMgr>5__2)).HasOpened<ReflectionCardInheritPanel>((((byte)(1))) != 0))
								{
									num2 = 3;
									continue;
								}
								goto IL_0454;
							case 29:
								if (((DelayedCultivationInheritNotificationHandler)(delayedCultivationInheritNotificationHandler)).IsCurrentScope())
								{
									num2 = 10;
									continue;
								}
								goto IL_0454;
							case 6:
								((ETTask)(eTTask)).GetResult();
								goto IL_0198;
							case 22:
								if (((DelayedCultivationInheritNotificationHandler)(delayedCultivationInheritNotificationHandler)).IsCurrentScope())
								{
									num2 = 15;
									continue;
								}
								goto IL_0255;
							case 17:
								eTTask2 = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_05c9;
							case 11:
								((ETTask<bool>)(eTTask2)).GetResult();
								if (((DelayedCultivationInheritNotificationHandler)(delayedCultivationInheritNotificationHandler)).IsCurrentScope())
								{
									num2 = 21;
									continue;
								}
								break;
							case 32:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0121;
							case 2:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_07eb;
							case 27:
								num = (<>1__state = 3);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 26:
								num = (<>1__state = 5);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 12:
								num = (<>1__state = 2);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 18:
								num = (<>1__state = 0);
								<>u__1 = eTTask2;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
								return;
							case 13:
								num = (<>1__state = ExprUtility.Add((2018297415), (-2018297411)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 9:
								((ETTask)(eTTask)).GetResult();
								goto IL_059a;
							case 8:
								if (((NewbieGuideComponent)(newbieGuideComponent)).IsGuideCompleted((2200001)))
								{
									num2 = 16;
									continue;
								}
								break;
							case 19:
								num = (<>1__state = 1);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 7:
								if (delayedCultivationInheritNotificationHandler._popupChoice.style == (MessageBoxStyle)(1))
								{
									num2 = 24;
									continue;
								}
								break;
							case 3:
								eTTask = ((ETTask)(((DelayedNotificationComponent)(comp)).DispatchPendingWhileLocked((Func<IDelayedNotificationData, bool>)(new Func<IDelayedNotificationData, bool>(IsInterruptGuide))))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 13;
									continue;
								}
								goto IL_0837;
							case 25:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0837;
							case 31:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_08c6;
							case 15:
								if (((PanelMgr)(<panelMgr>5__2)).HasOpened<CommonPopupPanel>((((byte)(0))) != 0))
								{
									num2 = 14;
									continue;
								}
								goto IL_0255;
							case 33:
								{
									<panelMgr>5__2 = null;
									break;
								}
								IL_0504:
								num2 = 1;
								continue;
								IL_0837:
								num2 = 20;
								continue;
								IL_059a:
								num2 = 22;
								continue;
								IL_0255:
								num2 = 23;
								continue;
								IL_0454:
								num2 = 33;
								continue;
								IL_0198:
								num2 = 29;
								continue;
								IL_05c9:
								num2 = 11;
								continue;
								IL_07eb:
								num2 = 6;
								continue;
								IL_08c6:
								num2 = 9;
								continue;
								IL_0121:
								num2 = 30;
								continue;
							}
							break;
						}
					}
					finally
					{
						num2 = 0;
						while (true)
						{
							switch (num2)
							{
							case 2:
								((DelayedNotificationHandler<DelayedCultivationInheritNotificationData>)(delayedCultivationInheritNotificationHandler)).Continue();
								break;
							case 1:
								if (((DelayedCultivationInheritNotificationHandler)(delayedCultivationInheritNotificationHandler)).IsCurrentScope())
								{
									num2 = 2;
									continue;
								}
								break;
							default:
								if (num < 0)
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

		private const int InheritContentTextID = 300238;

		private const int InheritCancelTextID = 300239;

		private const int InheritConfirmTextID = 300240;

		private const int ReflectionCardInheritPopTitleID = 300588;

		private static readonly int[] InterruptGuideIds;

		private long _generation;

		private CultivationInheritSourceData _inheritSource;

		private CommonPopupCallbackData _popupChoice;

		[AsyncStateMachine(typeof(<Handle>d__8))]
		protected unsafe override ETTask Handle(DelayedNotificationComponent comp, DelayedCultivationInheritNotificationData data)
		{
			<Handle>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.comp = comp;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static bool IsInterruptGuide(IDelayedNotificationData notification)
		{
			int num = 0;
			GuideNotificationData guideNotificationData = default;
			GuideIndexEntry current = default;
			while (true)
			{
				switch (num)
				{
				default:
					guideNotificationData = notification as GuideNotificationData;
					if (guideNotificationData != null)
					{
						num = 2;
						break;
					}
					goto IL_0048;
				case 2:
					if (guideNotificationData.Candidates != null)
					{
						num = 1;
						break;
					}
					goto IL_0048;
				case 3:
					return (byte)(0) != 0;
				case 1:
					{
						List<GuideIndexEntry>.Enumerator enumerator = guideNotificationData.Candidates.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0097:
								num = 3;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 0;
											continue;
										}
										break;
									case 3:
										if (!enumerator.MoveNext())
										{
											goto end_IL_007e;
										}
										num = 1;
										continue;
									case 0:
										if (Array.IndexOf(InterruptGuideIds, current.GuideId) >= 0)
										{
											num = 2;
											continue;
										}
										break;
									case 2:
										return (byte)(1) != 0;
									}
									goto IL_0097;
									continue;
									end_IL_007e:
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
						return 0 switch
						{
							_ => (byte)(0) != 0, 
						};
					}
					IL_0048:
					num = 3;
					break;
				}
			}
		}

		private bool IsCurrentScope()
		{
						goto __obf_state_120_default;
			__obf_state_120_2:
				if (Comp.Generation == _generation)
				{
					goto __obf_state_120_1;
				}
				goto IL_0078;
			__obf_state_120_1:
				return Comp.CurrentScope == (ENotificationScopeType)(1);
			__obf_state_120_default:
				if (!((Entity)(Comp)).IsDisposed)
				{
					goto __obf_state_120_2;
				}
				goto IL_0078;
			__obf_state_120_0:
				{
					return (byte)(0) != 0;
				}
			IL_0078:
				goto __obf_state_120_0;


		}

		private void OnInheritSourceReady(CultivationInheritSourceData source)
		{
			_inheritSource = source;
		}

		private void OnPopupChoice(CommonPopupCallbackData choice)
		{
			_popupChoice = choice;
		}

		static DelayedCultivationInheritNotificationHandler()
		{
			int[] array = new int[1];
			array[0] = 2200002;
			InterruptGuideIds = array;
		}
	}
}
