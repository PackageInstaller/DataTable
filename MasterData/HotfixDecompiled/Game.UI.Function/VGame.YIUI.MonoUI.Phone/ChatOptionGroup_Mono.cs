namespace VGame.YIUI.MonoUI.Phone
{
	public class ChatOptionGroup_Mono : VGameMonoUIBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <HideOptionsAsync>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ChatOptionGroup_Mono <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__tasks>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ChatOptionGroup_Mono chatOptionGroup_Mono = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<__tasks>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2;
						if (num != 0)
						{
							switch (0)
							{
							}
							List<ChatOptionItem_Mono>.Enumerator enumerator = chatOptionGroup_Mono.chatOptionItems.GetEnumerator();
							try
							{
								ChatOptionItem_Mono current = default;
								while (true)
								{
									IL_0125:
									num2 = 3;
									while (true)
									{
										switch (num2)
										{
										case 4:
											list.Add(((ChatOptionItem_Mono)(current)).PlayHideAnimationAsync());
											break;
										case 3:
											if (!enumerator.MoveNext())
											{
												goto end_IL_00a0;
											}
											num2 = 2;
											continue;
										default:
											current = enumerator.Current;
											if (!(UnityEngine.Object)(current) == (UnityEngine.Object)(null))
											{
												num2 = 1;
												continue;
											}
											break;
										case 1:
											if (!(UnityEngine.Object)(((VGameMonoUIBase)(current)).OwnerGameObject) == (UnityEngine.Object)(null))
											{
												num2 = 0;
												continue;
											}
											break;
										case 0:
											if (((GameObject)(((VGameMonoUIBase)(current)).OwnerGameObject)).activeSelf)
											{
												num2 = 4;
												continue;
											}
											break;
										}
										goto IL_0125;
										continue;
										end_IL_00a0:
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
							num2 = 3;
						}
						else
						{
							num2 = 0;
						}
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 2:
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 4;
									continue;
								}
								goto IL_01e8;
							case 0:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_01e8;
							case 1:
								((ETTask)(eTTask)).GetResult();
								break;
							default:
								if (list.Count > 0)
								{
									num2 = 2;
									continue;
								}
								break;
							case 4:
								{
									num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								}
								IL_01e8:
								num2 = 1;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num2 = 1;
						while (true)
						{
							switch (num2)
							{
							case 0:
								((IDisposable)<__tasks>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							default:
								if (num < 0)
								{
									num2 = 0;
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
					<__tasks>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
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
		private struct <ShowOptionsAsync>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public List<ChatOptionItemData> chatOptionItemDatas;

			public ChatOptionGroup_Mono <>4__this;

			private int <count>5__2;

			private int <i>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ChatOptionGroup_Mono chatOptionGroup_Mono = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 5 : 4);
					ChatOptionItem_Mono chatOptionItem_Mono = default;
					ETTask<ChatOptionItem_Mono> eTTask = default;
					int num3 = default;
					int num4 = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
						{
							chatOptionGroup_Mono.chatOptionItems.Add(chatOptionItem_Mono);
							int num5 = <i>5__3;
							<i>5__3 = ExprUtility.Add((num5), (1));
							goto IL_018a;
						}
						case 4:
							eTTask = (ETTask<ChatOptionItem_Mono>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c9;
						case 14:
							((VGameMonoUIBase)(chatOptionGroup_Mono.chatOptionItems[num3])).SetActive((((byte)(0))) != 0);
							num3 += ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_0381;
						case 11:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 12:
							chatOptionItem_Mono = ((ETTask<ChatOptionItem_Mono>)(eTTask)).GetResult();
							if ((UnityEngine.Object)(chatOptionItem_Mono) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 6;
							continue;
						case 2:
							<count>5__2 = chatOptionItemDatas.Count;
							<i>5__3 = chatOptionGroup_Mono.chatOptionItems.Count;
							goto IL_018a;
						case 13:
							num2 = ((num3 >= chatOptionGroup_Mono.chatOptionItems.Count) ? 9 : 14);
							continue;
						case 7:
							((ToggleGroup)(chatOptionGroup_Mono.u_ComChatOptionGroupToggleGroup)).allowSwitchOff = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
							goto IL_02a1;
						case 3:
							if (num4 < <count>5__2)
							{
								num2 = 1;
								continue;
							}
							break;
						case 15:
							eTTask = ((ETTask<ChatOptionItem_Mono>)(VGameMonoUIBase.InstantiateAsync<ChatOptionItem_Mono>((string)(Phone_Mono.ChatOptionItem), (Transform)(((VGameMonoUIBase)(chatOptionGroup_Mono)).OwnerRectTransform)))).GetAwaiter();
							if (!((ETTask<ChatOptionItem_Mono>)(eTTask)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_00c9;
						case 8:
							num3 = <count>5__2;
							goto IL_0381;
						case 9:
							num4 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_023a;
						case 1:
						{
							ChatOptionItem_Mono chatOptionItem_Mono2 = chatOptionGroup_Mono.chatOptionItems[num4];
							((Transform)(((VGameMonoUIBase)(chatOptionItem_Mono2)).OwnerRectTransform)).SetSiblingIndex((num4));
							((VGameMonoUIBase)(chatOptionItem_Mono2)).SetActive((((byte)(1))) != 0);
							((ChatOptionGroup_Mono)(chatOptionGroup_Mono)).SetItemData((chatOptionItemDatas[num4]), (ChatOptionItem_Mono)(chatOptionItem_Mono2), (num4));
							num4 += 1;
							goto IL_023a;
						}
						case 10:
							if (chatOptionItemDatas.Count <= ExprUtility.Multiply((-1691519837), (0)))
							{
								break;
							}
							num2 = 0;
							continue;
						case 16:
							num2 = ((<i>5__3 < <count>5__2) ? 15 : 8);
							continue;
						case 0:
							((LayoutElement)(chatOptionGroup_Mono.u_ComChatOptionGroupLayoutElement)).ignoreLayout = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
							if ((UnityEngine.Object)(chatOptionGroup_Mono.u_ComChatOptionGroupToggleGroup))
							{
								num2 = 7;
								continue;
							}
							goto IL_02a1;
						default:
							{
								if (chatOptionItemDatas != null)
								{
									num2 = 10;
									continue;
								}
								break;
							}
							IL_018a:
							num2 = 16;
							continue;
							IL_023a:
							num2 = 3;
							continue;
							IL_0381:
							num2 = 13;
							continue;
							IL_02a1:
							num2 = 2;
							continue;
							IL_00c9:
							num2 = 12;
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

		public const string ResPath = "VGameUI/Phone_New/Prefabs/ChatOptionGroup_Mono.prefab";

		public const string PkgName = "Phone";

		public const string ResName = "ChatOptionGroup";

		public ToggleGroup u_ComChatOptionGroupToggleGroup;

		public LayoutElement u_ComChatOptionGroupLayoutElement;

		private readonly List<ChatOptionItem_Mono> chatOptionItems = new List<ChatOptionItem_Mono>();

		private YIUI_PhoneComponent phoneComponent;

		public override void GetDependentRes(List<string> lstRes)
		{
			lstRes.Add(Phone_Mono.ChatOptionItem);
		}

		[AsyncStateMachine(typeof(<ShowOptionsAsync>d__8))]
		public unsafe ETTask ShowOptionsAsync(List<ChatOptionItemData> chatOptionItemDatas)
		{
			<ShowOptionsAsync>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.chatOptionItemDatas = chatOptionItemDatas;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetItemData(ChatOptionItemData data, ChatOptionItem_Mono item, int idx)
		{
			Toggle u_ComBtnSelectToggle = item.u_ComBtnSelectToggle;
			((UnityEventBase)(u_ComBtnSelectToggle.onValueChanged)).RemoveAllListeners();
			((Toggle)(u_ComBtnSelectToggle)).isOn = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
			((Toggle)(u_ComBtnSelectToggle)).group = (ToggleGroup)(u_ComChatOptionGroupToggleGroup);
			((UnityEvent<bool>)(u_ComBtnSelectToggle.onValueChanged)).AddListener((UnityAction<bool>)((UnityAction<bool>)((bool isOn) =>
			{
				((ChatOptionGroup_Mono)(this)).OnIdxToggleChange(((isOn ? ((byte)1) : ((byte)0))) != 0, (idx));
			})));
			((ChatOptionItem_Mono)(item)).SetData((data), (idx));
		}

		public void ClearSelect()
		{
			int num = 2;
			ChatOptionItem_Mono chatOptionItem_Mono = default;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(u_ComChatOptionGroupToggleGroup))
					{
						num = 1;
						break;
					}
					goto IL_002e;
				case 1:
					((ToggleGroup)(u_ComChatOptionGroupToggleGroup)).allowSwitchOff = (((byte)(1))) != 0;
					goto IL_002e;
				case 0:
					{
						List<ChatOptionItem_Mono>.Enumerator enumerator = chatOptionItems.GetEnumerator();
						try
						{
							while (true)
							{
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 1:
										((ChatOptionItem_Mono)(chatOptionItem_Mono)).Off();
										break;
									default:
									{
										ChatOptionItem_Mono current = enumerator.Current;
										if ((object)current == null)
										{
											chatOptionItem_Mono = current;
											num = 3;
										}
										else
										{
											chatOptionItem_Mono = current;
											num = 1;
										}
										continue;
									}
									case 2:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 0;
										continue;
									case 3:
										break;
									}
									break;
								}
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
					}
					IL_002e:
					num = 0;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<HideOptionsAsync>d__11))]
		public unsafe ETTask HideOptionsAsync()
		{
			<HideOptionsAsync>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnIdxToggleChange(bool isOn, int idx)
		{
			int num = 6;
			ChatOptionItem_Mono chatOptionItem_Mono = default;
			while (true)
			{
				switch (num)
				{
				default:
					UnityEngine.Debug.Log(($"isOn:{isOn}_idx：{idx}"));
					if (idx >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 5;
						break;
					}
					return;
				case 8:
					((ChatOptionItem_Mono)(chatOptionItem_Mono)).RefreshSelectState((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					if ((UnityEngine.Object)(u_ComChatOptionGroupToggleGroup))
					{
						num = 0;
						break;
					}
					goto IL_00bd;
				case 1:
					num = ((!((ChatOptionItem_Mono)(chatOptionItem_Mono)).IsReviewBlocked) ? 8 : 3);
					break;
				case 4:
					chatOptionItem_Mono = chatOptionItems[idx];
					if ((UnityEngine.Object)(chatOptionItem_Mono) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = ((!isOn) ? 2 : 1);
					break;
				case 3:
					((ChatOptionItem_Mono)(chatOptionItem_Mono)).ShowReviewBlockedTip();
					return;
				case 2:
					((ChatOptionItem_Mono)(chatOptionItem_Mono)).RefreshSelectState((((byte)(0))) != 0);
					return;
				case 0:
					((ToggleGroup)(u_ComChatOptionGroupToggleGroup)).allowSwitchOff = (((byte)(0))) != 0;
					goto IL_00bd;
				case 5:
					if (idx < chatOptionItems.Count)
					{
						num = 4;
						break;
					}
					return;
				case 7:
					{
						((BindableProperty<int>)(((YIUI_PhoneComponent)(phoneComponent)).OptionSelectIdx)).SetValueAndForceNotify((idx));
						return;
					}
					IL_00bd:
					num = 7;
					break;
				}
			}
		}

		protected override void Initialize()
		{
			phoneComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_PhoneComponent>();
		}

		protected override void OnDestroy()
		{
			switch (0)
			{
			}
			List<ChatOptionItem_Mono>.Enumerator enumerator = chatOptionItems.GetEnumerator();
			try
			{
				while (true)
				{
					IL_0049:
					int num = 1;
					while (true)
					{
						switch (num)
						{
						case 1:
							if (!enumerator.MoveNext())
							{
								goto end_IL_002e;
							}
							num = 0;
							continue;
						}
						VGameMonoUIBase.DestroyUI((VGameMonoUIBase)(enumerator.Current));
						goto IL_0049;
						continue;
						end_IL_002e:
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
			switch (0)
			{
			}
			chatOptionItems.Clear();
			((VGameMonoUIBase)(this)).OnDestroy();
		}
	}
}
