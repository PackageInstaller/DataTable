namespace VGame.YIUI.MyIdolFollow
{
	[PanelEvent]
	public sealed class MyIdolFollowPanel : MyIdolFollowPanelBase
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static YIUILoopScroll<cfg.ip_character.IPCharacterEnum, MyIdolFollowListItem>.ListItemRelease <>9__9_0;

			public static Predicate<FollowIdolData> <>9__25_0;

			internal void <Initialize>b__9_0(int index, MyIdolFollowListItem item)
			{
				((MyIdolFollowListItem)(item)).ResetAnimationState();
			}

			internal bool <AttentionStreamerChanged>b__25_0(FollowIdolData x)
			{
				return x.CharacterIP == (cfg.ip_character.IPCharacterEnum)(0);
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass23_0
		{
			public Dictionary<cfg.ip_character.IPCharacterEnum, int> streamerOrder;

			internal int <SetFollowMyIdolList>b__0(cfg.ip_character.IPCharacterEnum id)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
					{
						if (!streamerOrder.TryGetValue(id, out var value))
						{
							break;
						}
						return value;
					}
					case 1:
						return 2147483647;
					}
					num = 1;
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass25_0
		{
			public Evt_MyIdolAttentionStreamer evt;

			internal bool <AttentionStreamerChanged>b__1(FollowIdolData x)
			{
				return x.CharacterIP == evt.CharacterIP;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MyIdolFollowPanel <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <_taskList>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MyIdolFollowPanel myIdolFollowPanel = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<_taskList>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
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
								list.Add(((MyIdolFollowPanel)(myIdolFollowPanel)).<>n__0());
								if (myIdolFollowPanel._loopScroll != null)
								{
									num2 = 0;
									continue;
								}
								goto IL_0176;
							case 5:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 4:
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 5;
									continue;
								}
								goto IL_00b8;
							case 0:
								list.Add(((YIUILoopScroll<cfg.ip_character.IPCharacterEnum, MyIdolFollowListItem>)(myIdolFollowPanel._loopScroll)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Xor((-2097817526), (-2097817525))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
								goto IL_0176;
							case 2:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00b8;
							case 3:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0176:
								num2 = 4;
								continue;
								IL_00b8:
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
							case 1:
								((IDisposable)<_taskList>5__2/*cast due to constrained. prefix*/).Dispose();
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
					<_taskList>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<_taskList>5__2 = default;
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
		private struct <OnEventClickConfirmAction>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public MyIdolFollowPanel <>4__this;

			private object <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MyIdolFollowPanel myIdolFollowPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 7 : 3);
					int num3 = default;
					List<int> list = default;
					ETTask<bool> awaiter = default;
					while (true)
					{
						switch (num2)
						{
						case 9:
							num3 += ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_00a2;
						default:
							list = new List<int>();
							num3 = 0;
							goto IL_00a2;
						case 8:
							if (myIdolFollowPanel._followIdolDataList[num3].CharacterIP != cfg.ip_character.IPCharacterEnum.None)
							{
								num2 = 10;
								continue;
							}
							goto IL_023d;
						case 2:
							((BasePanel)(myIdolFollowPanel)).Close((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0));
							break;
						case 6:
							awaiter = ((ETTask<bool>)(((MyIdolNetworkComponent)(((MyIdolComponent)(myIdolFollowPanel._myIdolComponent)).NetworkComp())).RequestMyIdolFollow((List<int>)(list)))).GetAwaiter();
							if (!((ETTask<bool>)(awaiter)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0100;
						case 4:
							list.Add((int)myIdolFollowPanel._followIdolDataList[num3].CharacterIP);
							goto IL_023d;
						case 3:
							awaiter = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0100;
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 5:
							num2 = ((num3 < myIdolFollowPanel._followIdolDataList.Count) ? 8 : 6);
							continue;
						case 10:
							if (myIdolFollowPanel._followIdolDataList[num3].CharacterIP != (cfg.ip_character.IPCharacterEnum)-1)
							{
								num2 = 4;
								continue;
							}
							goto IL_023d;
						case 0:
							{
								if (((ETTask<bool>)(awaiter)).GetResult())
								{
									num2 = 2;
									continue;
								}
								break;
							}
							IL_00a2:
							num2 = 5;
							continue;
							IL_023d:
							num2 = 9;
							continue;
							IL_0100:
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
					Exception exception = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <OnOpen>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public MyIdolFollowPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MyIdolFollowPanel myIdolFollowPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0050;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0050;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								myIdolFollowPanel._followIdolDataList.Clear();
								myIdolFollowPanel._dataList.Clear();
								List<FollowIdolData>.Enumerator enumerator = ((MyIdolComponent)(myIdolFollowPanel._myIdolComponent)).GetFollowIdols().GetEnumerator();
								try
								{
									while (true)
									{
										IL_0194:
										num2 = 1;
										while (true)
										{
											switch (num2)
											{
											case 1:
												if (enumerator.MoveNext())
												{
													num2 = 0;
													continue;
												}
												goto end_IL_0138;
											}
											FollowIdolData current = enumerator.Current;
											myIdolFollowPanel._followIdolDataList.Add(new FollowIdolData
											{
												CharacterIP = current.CharacterIP,
												IsWearingMedal = current.IsWearingMedal,
												FollowTimestamp = current.FollowTimestamp
											});
											goto IL_0194;
											continue;
											end_IL_0138:
											break;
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
												goto IL_01e0;
											}
											break;
										case 0:
											((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
											break;
										}
										break;
										IL_01e0:
										num2 = 0;
									}
								}
								while (true)
								{
									IL_02ee:
									num2 = 3;
									while (true)
									{
										switch (num2)
										{
										case 3:
											num2 = ((myIdolFollowPanel._followIdolDataList.Count < 4) ? 2 : 0);
											continue;
										case 1:
											((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideWaitEventNotify
											{
												Key = "Evt_MyIdolFollowPanelOpened"
											}));
											goto IL_0287;
										case 0:
											((MyIdolFollowPanel)(myIdolFollowPanel)).SetFollowMyIdol();
											((MyIdolFollowPanel)(myIdolFollowPanel)).SetFollowMyIdolList();
											if (GuideTriggerService.RunningGuideId == 1000002)
											{
												num2 = 1;
												continue;
											}
											goto IL_0287;
										case 4:
											{
												flag = (byte)(1) != 0;
												goto end_IL_0209;
											}
											IL_0287:
											num2 = 4;
											continue;
										}
										myIdolFollowPanel._followIdolDataList.Add(new FollowIdolData
										{
											CharacterIP = (cfg.ip_character.IPCharacterEnum)ExprUtility.Multiply((-1691519837), (0))
										});
										goto IL_02ee;
										continue;
										end_IL_0209:
										break;
									}
									break;
								}
								break;
							}
							IL_0050:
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

		public const string GuideCompleteKey_PanelOpened = "Evt_MyIdolFollowPanelOpened";

		private MyIdolComponent _myIdolComponent;

		private CharacterComponent _characterComponent;

		private YIUILoopScroll<cfg.ip_character.IPCharacterEnum, MyIdolFollowListItem> _loopScroll;

		private List<cfg.ip_character.IPCharacterEnum> _dataList = new List<cfg.ip_character.IPCharacterEnum>();

		private List<FollowIdolData> _followIdolDataList = new List<FollowIdolData>();

		private bool _playItemIconAnim;

		private int _itemIconDelayFrame;

		private int _itemIconIntervalFrame;

		protected override void Initialize()
		{
			int num = 1;
			YIUILoopScroll<cfg.ip_character.IPCharacterEnum, MyIdolFollowListItem> yIUILoopScroll = default;
			YIUILoopScroll<cfg.ip_character.IPCharacterEnum, MyIdolFollowListItem>.ListItemRelease listItemRelease = default;
			while (true)
			{
				YIUILoopScroll<cfg.ip_character.IPCharacterEnum, MyIdolFollowListItem> yIUILoopScroll2;
				YIUILoopScroll<cfg.ip_character.IPCharacterEnum, MyIdolFollowListItem>.ListItemRelease listItemRelease2;
				switch (num)
				{
				case 0:
					yIUILoopScroll2 = yIUILoopScroll;
					listItemRelease2 = (<>c.<>9__9_0 = (int index, MyIdolFollowListItem item) =>
					{
						((MyIdolFollowListItem)(item)).ResetAnimationState();
					});
					goto IL_00a7;
				default:
					_myIdolComponent = ((Entity)(YIUIComponent.ClientScene)).MyIdolComp();
					_characterComponent = ((Entity)(YIUIComponent.ClientScene)).CharacterComp();
					_loopScroll = new YIUILoopScroll<cfg.ip_character.IPCharacterEnum, MyIdolFollowListItem>(((MyIdolFollowPanelBase)(this)).u_ComLoopScrollVerticalGroupLoopVerticalScrollRect, ItemRenderer);
					yIUILoopScroll2 = _loopScroll;
					listItemRelease2 = <>c.<>9__9_0;
					if (listItemRelease2 == null)
					{
						listItemRelease = listItemRelease2;
						yIUILoopScroll = yIUILoopScroll2;
						num = 0;
						break;
					}
					goto IL_00a7;
				case 2:
					{
						((YIUILoopScroll<cfg.ip_character.IPCharacterEnum, MyIdolFollowListItem>)(yIUILoopScroll)).AddItemReleaseListener((YIUILoopScroll<cfg.ip_character.IPCharacterEnum, MyIdolFollowListItem>.ListItemRelease)(listItemRelease));
						((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_MyIdolAttentionStreamer>)(new Action<Evt_MyIdolAttentionStreamer>(AttentionStreamerChanged)), (((byte)(0))) != 0);
						((Btn_Common_Mid)(((MyIdolFollowPanelBase)(this)).u_UIConfirmBtn)).SetBtnAction((UnityAction)(new UnityAction(OnEventClickConfirmAction)));
						((Btn_Common_Mid)(((MyIdolFollowPanelBase)(this)).u_UICancelBtn)).SetBtnAction((UnityAction)(new UnityAction(OnEventClickCancelAction)));
						return;
					}
					IL_00a7:
					listItemRelease = listItemRelease2;
					yIUILoopScroll = yIUILoopScroll2;
					num = 2;
					break;
				}
			}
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
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_MyIdolAttentionStreamer>)(new Action<Evt_MyIdolAttentionStreamer>(AttentionStreamerChanged)));
		}

		[AsyncStateMachine(typeof(<OnOpen>d__14))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__15))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventClickCancelAction()
		{
			((BasePanel)(this)).Close((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0));
		}

		protected override void OnEventClickCloseAction()
		{
			((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0));
		}

		[AsyncStateMachine(typeof(<OnEventClickConfirmAction>d__18))]
		protected void OnEventClickConfirmAction()
		{
			<OnEventClickConfirmAction>d__18 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}

		public void SwapFollowSlot(int fromIndex, int toIndex)
		{
			int num = 10;
			int num2 = default;
			int num4 = default;
			int num3 = default;
			FollowIdolData followIdolData2 = default;
			FollowIdolData followIdolData = default;
			while (true)
			{
				switch (num)
				{
				case 14:
					if (num2 >= num4)
					{
						goto IL_0083;
					}
					num = 13;
					break;
				case 5:
					num = ((fromIndex >= num4) ? 2 : 7);
					break;
				case 12:
					_followIdolDataList[num3] = _followIdolDataList[num3 - (1)];
					num3 -= 1;
					goto IL_008f;
				case 7:
					num2 = fromIndex;
					goto IL_01a9;
				case 1:
					if (fromIndex != toIndex)
					{
						num = 3;
						break;
					}
					return;
				case 6:
					if (num3 > num4)
					{
						num = 12;
						break;
					}
					goto IL_0083;
				case 8:
					num4 = ExprUtility.Subtract((((MyIdolFollowPanel)(this)).GetValidDataLength()), (ExprUtility.Xor((-2097817526), (-2097817525))));
					if (num4 != fromIndex)
					{
						num = 5;
						break;
					}
					return;
				case 3:
					followIdolData2 = _followIdolDataList[fromIndex];
					if (((MyIdolFollowPanel)(this)).IsSlotEmpty((FollowIdolData)(followIdolData2)))
					{
						return;
					}
					num = 11;
					break;
				case 9:
					_followIdolDataList[fromIndex] = followIdolData;
					_followIdolDataList[toIndex] = followIdolData2;
					goto IL_00da;
				case 4:
					_followIdolDataList[num4] = followIdolData2;
					goto IL_00da;
				case 13:
					_followIdolDataList[num2] = _followIdolDataList[num2 + (1)];
					num2 += 1;
					goto IL_01a9;
				default:
					if (fromIndex < 0)
					{
						return;
					}
					num = 15;
					break;
				case 15:
					if (toIndex < ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 1;
					break;
				case 2:
					num3 = fromIndex;
					goto IL_008f;
				case 11:
					followIdolData = _followIdolDataList[toIndex];
					num = ((!((MyIdolFollowPanel)(this)).IsSlotEmpty((FollowIdolData)(followIdolData))) ? 9 : 8);
					break;
				case 0:
					{
						((MyIdolFollowPanel)(this)).SetFollowMyIdol();
						return;
					}
					IL_0083:
					num = 4;
					break;
					IL_01a9:
					num = 14;
					break;
					IL_00da:
					num = 0;
					break;
					IL_008f:
					num = 6;
					break;
				}
			}
		}

		private void SetFollowMyIdol()
		{
			int num2 = default;
						goto __obf_state_510_default;
			__obf_state_510_default:
				num2 = 0;
				goto IL_0038;
			__obf_state_510_1:
				if (num2 < ((MyIdolFollowPanelBase)(this)).MyIdolFollowItemList.Count)
				{
					goto __obf_state_510_0;
				}
				return;
			__obf_state_510_0:
				{
					((MyIdolFollowItem)(((MyIdolFollowPanelBase)(this)).MyIdolFollowItemList[num2])).SetMyIdolFollowItem((FollowIdolData)(_followIdolDataList[num2]), (num2));
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0038;
				}
			IL_0038:
				goto __obf_state_510_1;


		}

		private int GetValidDataLength()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (!((MyIdolFollowPanel)(this)).IsSlotEmpty((FollowIdolData)(_followIdolDataList[num2])))
					{
						num = 2;
						break;
					}
					return num2;
				case 4:
					num = ((num2 >= _followIdolDataList.Count) ? 1 : 3);
					break;
				default:
					num2 = 0;
					goto IL_002a;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_002a;
				case 1:
					{
						return _followIdolDataList.Count;
					}
					IL_002a:
					num = 4;
					break;
				}
			}
		}

		private bool IsSlotEmpty(FollowIdolData data)
		{
			int num;
			if (data != null)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0021:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					return data.CharacterIP == (cfg.ip_character.IPCharacterEnum)-1;
				case 2:
					return (byte)(1) != 0;
				}
				if (data.CharacterIP == cfg.ip_character.IPCharacterEnum.None)
				{
					break;
				}
				num = 1;
			}
			goto IL_0021;
		}

		private void SetFollowMyIdolList()
		{
			switch (0)
			{
			default:
			{
				_dataList.Clear();
				List<cfg.ip_character.IPCharacterEnum>.Enumerator enumerator = ((MyIdolRunningComponent)(((MyIdolComponent)(_myIdolComponent)).RunningComp())).GetCanFollowIdols().GetEnumerator();
				int num;
				try
				{
					cfg.ip_character.IPCharacterEnum current = default;
					while (true)
					{
						IL_00a1:
						num = 3;
						while (true)
						{
							switch (num)
							{
							case 2:
								_dataList.Add(current);
								break;
							case 0:
								if (current != (cfg.ip_character.IPCharacterEnum)-1)
								{
									num = 2;
									continue;
								}
								break;
							case 3:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								goto end_IL_0051;
							default:
								current = enumerator.Current;
								if (current != cfg.ip_character.IPCharacterEnum.None)
								{
									num = 0;
									continue;
								}
								break;
							}
							goto IL_00a1;
							continue;
							end_IL_0051:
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
				<>c__DisplayClass23_0 obj = default;
				List<CStreamerInfo> list = default;
				int num2 = default;
				YIUIMultipleElementAnimEvent yIUIMultipleElementAnimEvent = default;
				while (true)
				{
					switch (num)
					{
					case 4:
						obj = new <>c__DisplayClass23_0();
						obj.streamerOrder = new Dictionary<cfg.ip_character.IPCharacterEnum, int>(list.Count);
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_01a5;
					case 5:
						num = ((num2 < list.Count) ? 2 : 8);
						break;
					case 7:
						if (((YIUISerializedDictionary<UIAnimationAdapter.UIAnimEvent, YIUIMultipleElementAnimEventSetting>)(yIUIMultipleElementAnimEvent.MultipleElementAnimEventSetting)).ContainsKey((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0)))))
						{
							num = 6;
							break;
						}
						goto IL_0280;
					case 9:
						_itemIconDelayFrame = 0;
						_itemIconIntervalFrame = 0;
						yIUIMultipleElementAnimEvent = ((UnityEngine.Component)(((MyIdolFollowPanelBase)(this)).u_ComLoopScrollVerticalGroupLoopVerticalScrollRect)).GetComponent<YIUIMultipleElementAnimEvent>();
						if ((UnityEngine.Object)(yIUIMultipleElementAnimEvent) != (UnityEngine.Object)(null))
						{
							num = 7;
							break;
						}
						goto IL_0280;
					default:
						list = ((TbStreamerInfo)(((Tables)(CfgManager.tables)).TbStreamerInfo)).DataList;
						if (list.Count > 0)
						{
							num = 1;
							break;
						}
						goto IL_01b1;
					case 1:
						if (_dataList.Count > (1))
						{
							num = 4;
							break;
						}
						goto IL_01b1;
					case 6:
					{
						YIUIMultipleElementAnimEventSetting yIUIMultipleElementAnimEventSetting = ((YIUISerializedDictionary<UIAnimationAdapter.UIAnimEvent, YIUIMultipleElementAnimEventSetting>)(yIUIMultipleElementAnimEvent.MultipleElementAnimEventSetting))[(UIAnimationAdapter.UIAnimEvent)(0)];
						_itemIconDelayFrame = yIUIMultipleElementAnimEventSetting.DelayFrame;
						_itemIconIntervalFrame = yIUIMultipleElementAnimEventSetting.IntervalFrame;
						goto IL_0280;
					}
					case 8:
					{
						List<cfg.ip_character.IPCharacterEnum> collection = ((IEnumerable<cfg.ip_character.IPCharacterEnum>)(((IEnumerable<cfg.ip_character.IPCharacterEnum>)(_dataList)).OrderBy((Func<cfg.ip_character.IPCharacterEnum, int>)(new Func<cfg.ip_character.IPCharacterEnum, int>(obj.<SetFollowMyIdolList>b__0))))).ToList();
						_dataList.Clear();
						_dataList.AddRange(collection);
						goto IL_01b1;
					}
					case 2:
						obj.streamerOrder[((CStreamerInfo)(list[num2])).ID] = num2;
						num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
						goto IL_01a5;
					case 3:
						{
							_playItemIconAnim = (byte)(1) != 0;
							((YIUILoopScroll<cfg.ip_character.IPCharacterEnum, MyIdolFollowListItem>)(_loopScroll)).SetDataRefresh((IList<cfg.ip_character.IPCharacterEnum>)(_dataList));
							_playItemIconAnim = (byte)(0) != 0;
							((ETTask)(((YIUILoopScroll<cfg.ip_character.IPCharacterEnum, MyIdolFollowListItem>)(_loopScroll)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (((byte)(0))) != 0))).Coroutine();
							return;
						}
						IL_0280:
						num = 3;
						break;
						IL_01b1:
						num = 9;
						break;
						IL_01a5:
						num = 5;
						break;
					}
				}
			}
			}
		}

		private void ItemRenderer(int index, cfg.ip_character.IPCharacterEnum data, MyIdolFollowListItem item, bool select)
		{
			if (data != cfg.ip_character.IPCharacterEnum.None && item != null)
			{
				switch (0)
				{
				}
				((MyIdolFollowListItem)(item)).SetFollowListItemData((cfg.ip_character.IPCharacterEnum)((int)data), (List<FollowIdolData>)(_followIdolDataList), ((_playItemIconAnim ? ((byte)1) : ((byte)0))) != 0, (_itemIconDelayFrame + ExprUtility.Multiply((index), (_itemIconIntervalFrame))));
			}
		}

		private void AttentionStreamerChanged(Evt_MyIdolAttentionStreamer evt)
		{
			int num = 1;
			int num3 = default;
			<>c__DisplayClass25_0 obj = default;
			Predicate<FollowIdolData> match = default;
			List<FollowIdolData> list2 = default;
			int num2 = default;
			while (true)
			{
				List<FollowIdolData> list;
				Predicate<FollowIdolData> predicate;
				switch (num)
				{
				case 3:
					_followIdolDataList[num3].CharacterIP = obj.evt.CharacterIP;
					goto IL_00f8;
				case 5:
					list = _followIdolDataList;
					predicate = <>c.<>9__25_0;
					if (predicate == null)
					{
						match = predicate;
						list2 = list;
						num = 6;
						break;
					}
					goto IL_0169;
				case 7:
					num3 = list2.FindIndex(match);
					if (num3 >= 0)
					{
						num = 3;
						break;
					}
					goto IL_00f8;
				default:
					obj = new <>c__DisplayClass25_0();
					obj.evt = evt;
					num = (obj.evt.AttentionStreamer ? 5 : 0);
					break;
				case 0:
					num2 = _followIdolDataList.FindIndex(obj.<AttentionStreamerChanged>b__1);
					if (num2 >= 0)
					{
						num = 2;
						break;
					}
					goto IL_00f8;
				case 6:
					list = list2;
					predicate = (<>c.<>9__25_0 = (FollowIdolData x) => x.CharacterIP == (cfg.ip_character.IPCharacterEnum)(0));
					goto IL_0169;
				case 2:
				{
					FollowIdolData followIdolData = _followIdolDataList[num2];
					followIdolData.CharacterIP = (cfg.ip_character.IPCharacterEnum)(0);
					_followIdolDataList.RemoveAt(num2);
					_followIdolDataList.Add(followIdolData);
					goto IL_00f8;
				}
				case 4:
					{
						((MyIdolFollowPanel)(this)).SetFollowMyIdol();
						((YIUILoopScroll<cfg.ip_character.IPCharacterEnum, MyIdolFollowListItem>)(_loopScroll)).UpdateDataOnly((IList<cfg.ip_character.IPCharacterEnum>)(_dataList));
						((YIUILoopScroll<cfg.ip_character.IPCharacterEnum, MyIdolFollowListItem>)(_loopScroll)).RefreshCells();
						return;
					}
					IL_00f8:
					num = 4;
					break;
					IL_0169:
					match = predicate;
					list2 = list;
					num = 7;
					break;
				}
			}
		}
	}
}
