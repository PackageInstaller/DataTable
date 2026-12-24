namespace VGame.YIUI.Phone
{
	public sealed class ChatOptionGroup : ChatOptionGroupBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <HideOptionsAsync>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ChatOptionGroup <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__tasks>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ChatOptionGroup chatOptionGroup = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_0080;
					}
					int num2 = 1;
					List<ETTask> list = default;
					while (true)
					{
						switch (num2)
						{
						default:
							if (chatOptionGroup.chatOptionItems != null)
							{
								goto IL_0071;
							}
							goto end_IL_0034;
						case 0:
							<__tasks>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
							break;
						}
						goto IL_0080;
						IL_0071:
						num2 = 0;
						continue;
						end_IL_0034:
						break;
					}
					goto end_IL_002b;
					IL_0080:
					try
					{
						if (num != 0)
						{
							switch (0)
							{
							}
							IEnumerator<ChatOptionItem> enumerator = chatOptionGroup.chatOptionItems.GetEnumerator();
							try
							{
								ChatOptionItem current = default;
								while (true)
								{
									IL_0141:
									num2 = 2;
									while (true)
									{
										switch (num2)
										{
										case 3:
											if (!(UnityEngine.Object)(current.OwnerGameObject) == (UnityEngine.Object)(null))
											{
												num2 = 1;
												continue;
											}
											break;
										case 2:
											if (enumerator.MoveNext())
											{
												num2 = 4;
												continue;
											}
											goto end_IL_00bc;
										default:
											current = enumerator.Current;
											if (current != null)
											{
												num2 = 3;
												continue;
											}
											break;
										case 0:
											list.Add(((ChatOptionItem)(current)).PlayHideAnimationAsync());
											break;
										case 1:
											if (((GameObject)(current.OwnerGameObject)).activeSelf)
											{
												num2 = 0;
												continue;
											}
											break;
										}
										goto IL_0141;
										continue;
										end_IL_00bc:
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
							num2 = 0;
						}
						else
						{
							num2 = 1;
						}
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 4:
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_0248;
							case 3:
								((ETTask)(eTTask)).GetResult();
								break;
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0248;
							default:
								if (list.Count > 0)
								{
									num2 = 4;
									continue;
								}
								break;
							case 2:
								{
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								}
								IL_0248:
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
								if (num < 0)
								{
									goto IL_02c2;
								}
								break;
							case 0:
								((IDisposable)<__tasks>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_02c2:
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
					<__tasks>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<__tasks>5__2 = default;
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
		private struct <ShowOptionsAsync>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public List<ChatOptionItemData> chatOptionItemDatas;

			public ChatOptionGroup <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ChatOptionGroup chatOptionGroup = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 5 : 0);
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							if (chatOptionGroup.chatOptionItems == null)
							{
								break;
							}
							num2 = 6;
							continue;
						case 8:
							if (chatOptionItemDatas.Count <= 0)
							{
								break;
							}
							num2 = 4;
							continue;
						case 2:
							((ToggleGroup)(((ChatOptionGroupBase)(chatOptionGroup)).u_ComChatOptionGroupToggleGroup)).allowSwitchOff = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
							goto IL_007e;
						default:
							if (chatOptionItemDatas != null)
							{
								num2 = 8;
								continue;
							}
							break;
						case 7:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<ChatOptionItemData>)(chatOptionItemDatas), (PooledUIElementCollection<ChatOptionItem>)(chatOptionGroup.chatOptionItems), (Action<ChatOptionItemData, ChatOptionItem, int>)(new Action<ChatOptionItemData, ChatOptionItem, int>(chatOptionGroup.SetItemData)), (RectTransform)(chatOptionGroup.OwnerRectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_00eb;
						case 6:
							if ((UnityEngine.Object)(((ChatOptionGroupBase)(chatOptionGroup)).u_ComChatOptionGroupToggleGroup))
							{
								num2 = 2;
								continue;
							}
							goto IL_007e;
						case 5:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00eb;
						case 3:
							{
								((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
								break;
							}
							IL_007e:
							num2 = 1;
							continue;
							IL_00eb:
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

		private PooledUIElementCollection<ChatOptionItem> chatOptionItems;

		private YIUI_PhoneComponent phoneComponent;

		[AsyncStateMachine(typeof(<ShowOptionsAsync>d__2))]
		public unsafe ETTask ShowOptionsAsync(List<ChatOptionItemData> chatOptionItemDatas)
		{
			<ShowOptionsAsync>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.chatOptionItemDatas = chatOptionItemDatas;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetItemData(ChatOptionItemData data, ChatOptionItem item, int idx)
		{
			Toggle toggle = ((ChatOptionItemBase)(item)).u_ComBtnSelectToggle;
			((UnityEventBase)(toggle.onValueChanged)).RemoveAllListeners();
			((Toggle)(toggle)).isOn = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
			((Toggle)(toggle)).group = (ToggleGroup)(((ChatOptionGroupBase)(this)).u_ComChatOptionGroupToggleGroup);
			((UnityEvent<bool>)(toggle.onValueChanged)).AddListener((UnityAction<bool>)((UnityAction<bool>)((bool isOn) =>
			{
				((ChatOptionGroup)(this)).OnIdxToggleChange(((isOn ? ((byte)1) : ((byte)0))) != 0, (idx));
			})));
			((ChatOptionItem)(item)).SetData((data), (idx));
		}

		public void ClearSelect()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 3:
					((ToggleGroup)(((ChatOptionGroupBase)(this)).u_ComChatOptionGroupToggleGroup)).allowSwitchOff = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					goto IL_001e;
				case 0:
					if ((UnityEngine.Object)(((ChatOptionGroupBase)(this)).u_ComChatOptionGroupToggleGroup))
					{
						num = 3;
						break;
					}
					goto IL_001e;
				default:
					if (chatOptionItems == null)
					{
						return;
					}
					num = 0;
					break;
				case 2:
					{
						using IEnumerator<ChatOptionItem> enumerator = chatOptionItems.GetEnumerator();
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 1;
									continue;
								}
								break;
							}
							((ChatOptionItem)(enumerator.Current)).Off();
						}
					}
					IL_001e:
					num = 2;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<HideOptionsAsync>d__5))]
		public unsafe ETTask HideOptionsAsync()
		{
			<HideOptionsAsync>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnIdxToggleChange(bool isOn, int idx)
		{
			int num = 0;
			ChatOptionItem chatOptionItem = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					((ChatOptionItem)(chatOptionItem)).ShowReviewBlockedTip();
					return;
				case 7:
					((ToggleGroup)(((ChatOptionGroupBase)(this)).u_ComChatOptionGroupToggleGroup)).allowSwitchOff = (((byte)(0))) != 0;
					goto IL_00fc;
				default:
					UnityEngine.Debug.Log(($"isOn:{isOn}_idx：{idx}"));
					if (chatOptionItems != null)
					{
						num = 3;
						break;
					}
					return;
				case 3:
					if (idx >= 0)
					{
						num = 4;
						break;
					}
					return;
				case 8:
					((ChatOptionItem)(chatOptionItem)).RefreshSelectState((((byte)(0))) != 0);
					return;
				case 4:
					if (idx < ((PooledUIElementCollection<ChatOptionItem>)(chatOptionItems)).Count)
					{
						num = 1;
						break;
					}
					return;
				case 5:
					((ChatOptionItem)(chatOptionItem)).RefreshSelectState((((byte)(1))) != 0);
					if ((UnityEngine.Object)(((ChatOptionGroupBase)(this)).u_ComChatOptionGroupToggleGroup))
					{
						num = 7;
						break;
					}
					goto IL_00fc;
				case 9:
					num = (((ChatOptionItem)(chatOptionItem)).IsReviewBlocked ? 6 : 5);
					break;
				case 1:
					chatOptionItem = ((PooledUIElementCollection<ChatOptionItem>)(chatOptionItems))[(idx)];
					if (chatOptionItem == null)
					{
						return;
					}
					num = ((!isOn) ? 8 : 9);
					break;
				case 2:
					{
						((BindableProperty<int>)(((YIUI_PhoneComponent)(phoneComponent)).OptionSelectIdx)).SetValueAndForceNotify((idx));
						return;
					}
					IL_00fc:
					num = 2;
					break;
				}
			}
		}

		protected override void Initialize()
		{
			phoneComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_PhoneComponent>();
			chatOptionItems = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<ChatOptionItem>((UIBase)(this));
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
			chatOptionItems = null;
		}
	}
}
