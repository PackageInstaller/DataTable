namespace VGame.YIUI.MyIdolMessage
{
	[PanelEvent]
	public sealed class MyIdolMessagePanel : MyIdolMessagePanelBase, IYIUIOpen<List<SupportLetterData>>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public MyIdolMessagePanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MyIdolMessagePanel myIdolMessagePanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 5 : 4);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00bc;
						case 0:
							myIdolMessagePanel._myIdolRunningComponent = ((MyIdolComponent)(myIdolMessagePanel._myIdolComponent)).RunningComp();
							goto IL_005b;
						case 3:
							((ETTask)(eTTask)).GetResult();
							if (myIdolMessagePanel._myIdolComponent != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_005b;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00bc;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								myIdolMessagePanel._letters.Clear();
								myIdolMessagePanel.isAcceptReward = (byte)(0) != 0;
								myIdolMessagePanel._letters.AddRange(((MyIdolRunningComponent)(myIdolMessagePanel._myIdolRunningComponent)).GetSupportLetters());
								((MyIdolMessagePanel)(myIdolMessagePanel)).SetSupportLetterData();
								((TMP_Text)(((MyIdolMessagePanelBase)(myIdolMessagePanel)).u_ComTXt_NumTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}"), (((MyIdolRunningComponent)(myIdolMessagePanel._myIdolRunningComponent)).GetTotalSupportLetterCount())));
								((TMP_Text)(((MyIdolMessagePanelBase)(myIdolMessagePanel)).u_ComMessageTitleText)).text = (string)(ZString.Format((string)("{0}"), (string)("本赛季收的心意寄语")));
								flag = (byte)(1) != 0;
								break;
							}
							IL_00bc:
							num2 = 3;
							continue;
							IL_005b:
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
		private struct <OnOpen>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public MyIdolMessagePanel <>4__this;

			public List<SupportLetterData> letters;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MyIdolMessagePanel myIdolMessagePanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0131;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0131;
						case 5:
							((ETTask)(eTTask)).GetResult();
							if (myIdolMessagePanel._myIdolComponent != null)
							{
								num2 = 4;
								continue;
							}
							goto IL_013d;
						case 4:
							myIdolMessagePanel._myIdolRunningComponent = ((MyIdolComponent)(myIdolMessagePanel._myIdolComponent)).RunningComp();
							goto IL_013d;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								myIdolMessagePanel.isAcceptReward = (byte)(1) != 0;
								myIdolMessagePanel._letters.Clear();
								myIdolMessagePanel._letters.AddRange(letters);
								((MyIdolMessagePanel)(myIdolMessagePanel)).SetSupportLetterData();
								long num3 = ExprUtility.Multiply((-1691519837), (0));
								List<SupportLetterData>.Enumerator enumerator = letters.GetEnumerator();
								try
								{
									while (true)
									{
										IL_01ca:
										num2 = 0;
										while (true)
										{
											switch (num2)
											{
											case 0:
												if (!enumerator.MoveNext())
												{
													goto end_IL_01b9;
												}
												num2 = 1;
												continue;
											}
											SupportLetterData current = enumerator.Current;
											num3 += current.Num;
											goto IL_01ca;
											continue;
											end_IL_01b9:
											break;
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
										case 1:
											((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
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
								switch (0)
								{
								default:
									((TMP_Text)(((MyIdolMessagePanelBase)(myIdolMessagePanel)).u_ComMessageTitleText)).text = (string)(ZString.Format((string)("{0}"), (string)("本次接收的心意寄语")));
									((TMP_Text)(((MyIdolMessagePanelBase)(myIdolMessagePanel)).u_ComTXt_NumTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}"), (num3)));
									flag = (byte)(1) != 0;
									break;
								}
								break;
							}
							IL_0131:
							num2 = 5;
							continue;
							IL_013d:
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
		private struct <ShowReward>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public MyIdolMessagePanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MyIdolMessagePanel myIdolMessagePanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 4 : 3);
					StreamGetRewardResult streamGetRewardResult = default;
					ETTask<StreamGetRewardResult> eTTask = default;
					Dictionary<int, int> dictionary = default;
					ItemMsg current = default;
					int num3 = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							streamGetRewardResult = ((ETTask<StreamGetRewardResult>)(eTTask)).GetResult();
							if (streamGetRewardResult.Success)
							{
								num2 = 1;
								continue;
							}
							goto IL_040c;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							if (streamGetRewardResult.AwardNotify != null)
							{
								num2 = 2;
								continue;
							}
							goto IL_041e;
						default:
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30008), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
							eTTask = ((ETTask<StreamGetRewardResult>)(((MyIdolNetworkComponent)(((MyIdolComponent)(((Entity)(YIUIComponent.Instance)).MyIdolComp())).NetworkComp())).RequestMyIdolStreamerReward())).GetAwaiter();
							if (!((ETTask<StreamGetRewardResult>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00bc;
						case 1:
							num2 = ((!streamGetRewardResult.ReachRewardLimit) ? 7 : 6);
							continue;
						case 6:
							((MyIdolMessagePanel)(myIdolMessagePanel)).ShowPopup();
							((BasePanel)(myIdolMessagePanel)).Close((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
							flag = (byte)(0) != 0;
							break;
						case 3:
							eTTask = (ETTask<StreamGetRewardResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00bc;
						case 2:
							{
								dictionary = new Dictionary<int, int>();
								IEnumerator<ItemMsg> enumerator = ((AwardNotify)(streamGetRewardResult.AwardNotify)).AwardItem.GetEnumerator();
								try
								{
									while (true)
									{
										IL_0299:
										num2 = 4;
										while (true)
										{
											switch (num2)
											{
											default:
												current = enumerator.Current;
												if (current != null)
												{
													num2 = 0;
													continue;
												}
												break;
											case 1:
												num3 = (int)((ItemMsg)(current)).ChangeCount;
												if (!dictionary.TryAdd(((ItemMsg)(current)).Id, num3))
												{
													num2 = 2;
													continue;
												}
												break;
											case 4:
												if (!enumerator.MoveNext())
												{
													goto end_IL_026d;
												}
												num2 = 3;
												continue;
											case 2:
											{
												Dictionary<int, int> dictionary2 = dictionary;
												int key = ((ItemMsg)(current)).Id;
												dictionary2[key] = ExprUtility.Add((dictionary2[key]), (num3));
												break;
											}
											case 0:
												if (((ItemMsg)(current)).ChangeCount > 0)
												{
													num2 = 1;
													continue;
												}
												break;
											}
											goto IL_0299;
											continue;
											end_IL_026d:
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
										if (num < 0)
										{
											enumerator?.Dispose();
										}
										break;
									}
								}
								num2 = 1;
								goto IL_03a7;
							}
							IL_041e:
							num2 = 2;
							goto IL_03a7;
							IL_040c:
							num2 = 0;
							goto IL_03a7;
							IL_00bc:
							num2 = 5;
							continue;
							IL_03a7:
							while (true)
							{
								switch (num2)
								{
								case 3:
									break;
								default:
									goto IL_03f6;
								case 2:
									goto end_IL_03a7;
								case 0:
									flag = (byte)(1) != 0;
									goto end_IL_0039;
								}
								((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<MyIdolTotalPanel, Dictionary<int, int>>((Dictionary<int, int>)(dictionary), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
								goto IL_041e;
								IL_03f6:
								if (dictionary.Count > 0)
								{
									num2 = 3;
									continue;
								}
								goto IL_041e;
								continue;
								end_IL_03a7:
								break;
							}
							((BasePanel)(myIdolMessagePanel)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
							goto IL_040c;
							end_IL_0039:
							break;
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

		private MyIdolComponent _myIdolComponent;

		private MyIdolRunningComponent _myIdolRunningComponent;

		private YIUILoopScroll<SupportLetterData, MyIdolSupportLetterItem> _loopScroll;

		private List<SupportLetterData> _letters = new List<SupportLetterData>();

		private bool isAcceptReward;

		protected override void Initialize()
		{
			_myIdolComponent = ((Entity)(YIUIComponent.Instance)).MyIdolComp();
			_loopScroll = new YIUILoopScroll<SupportLetterData, MyIdolSupportLetterItem>(((MyIdolMessagePanelBase)(this)).u_ComLoopScrollVerticalGroupLoopVerticalScrollRect, ItemRenderer);
			((Btn_Common_Big)(((MyIdolMessagePanelBase)(this)).u_UIBtn_Common_Big)).SetBtnName((string)("点击领取奖励"));
			((Btn_Common_Big)(((MyIdolMessagePanelBase)(this)).u_UIBtn_Common_Big)).SetBtnNumber((string)(string.Empty));
			((Btn_Common_Big)(((MyIdolMessagePanelBase)(this)).u_UIBtn_Common_Big)).SetBtnAction((UnityAction)(new UnityAction(OnClickAcceptReward)));
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		[AsyncStateMachine(typeof(<OnOpen>d__10))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__11))]
		public unsafe ETTask<bool> OnOpen(List<SupportLetterData> letters)
		{
			<OnOpen>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.letters = letters;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventClickCloseBtnAction()
		{
			((BasePanel)(this)).Close((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
		}

		private void ItemRenderer(int index, SupportLetterData data, MyIdolSupportLetterItem item, bool select)
		{
			if (data != null && item != null)
			{
				switch (0)
				{
				}
				((MyIdolSupportLetterItem)(item)).SetSupportLetterData((SupportLetterData)(data), (index));
			}
		}

		private void SetSupportLetterData()
		{
			((YIUILoopScroll<SupportLetterData, MyIdolSupportLetterItem>)(_loopScroll)).SetDataRefresh((IList<SupportLetterData>)(_letters));
			((GameObject)(((MyIdolMessagePanelBase)(this)).u_UIBtn_Common_Big.OwnerGameObject)).SetActive(((isAcceptReward ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((MyIdolMessagePanelBase)(this)).u_ComCloseBtnRectTransform)).gameObject)).SetActive(((((isAcceptReward ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
		}

		private void OnClickAcceptReward()
		{
			((ETTask<bool>)(((MyIdolMessagePanel)(this)).ShowReward())).Coroutine();
		}

		[AsyncStateMachine(typeof(<ShowReward>d__16))]
		private unsafe ETTask<bool> ShowReward()
		{
			<ShowReward>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ShowPopup()
		{
			int num = ExprUtility.Multiply((-1691519837), (0));
			int num2 = 0;
			TraceRt.ViewEnter((124427871));
			UIHelper.ShowTips((string)("已达到本赛季补给获取上限\n接收应援将不再获得补给道具"), (TipsMode)(num), (num2));
			TraceRt.ViewExit();
		}
	}
}
