namespace VGame.YIUI.AssistCardStarRating
{
	[PanelEvent]
	public sealed class AssistCardStarRatingPanel : AssistCardStarRatingPanelBase, IYIUIOpen<AssistCardStarRatingOpenArgs>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__25 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public AssistCardStarRatingPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				AssistCardStarRatingPanel assistCardStarRatingPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((UIBase)(assistCardStarRatingPanel)).PlayByAnimEventHide())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_007b;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_007b;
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
							IL_007b:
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
		private struct <OnOpen>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public AssistCardStarRatingOpenArgs args;

			public AssistCardStarRatingPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				AssistCardStarRatingPanel assistCardStarRatingPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 1 : 7);
					ETTask eTTask = default;
					AssistCardStarRatingOpenArgs assistCardStarRatingOpenArgs = default;
					Item_AssistCardData item_AssistCardData = default;
					AssistCardStarRatingPanel assistCardStarRatingPanel3 = default;
					AssistCardStarRatingPanel assistCardStarRatingPanel4 = default;
					int beforeStar = default;
					object obj = default;
					while (true)
					{
						object obj2;
						AssistCardStarRatingPanel assistCardStarRatingPanel2;
						int num3;
						switch (num2)
						{
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02ef;
						case 8:
							((TMP_Text)(assistCardStarRatingPanel._txtNum)).text = (string)("0%");
							goto IL_007b;
						case 13:
							flag = (byte)(0) != 0;
							break;
						case 5:
							obj2 = assistCardStarRatingOpenArgs.Card;
							goto IL_0352;
						case 2:
							assistCardStarRatingPanel._isStarUpgrade = args.Status == (ETwoStatus)(0);
							((AssistCardStarRatingPanelBase)(assistCardStarRatingPanel)).ApplyStateTwoStatus((AssistCardStarRatingPanelBase.ETwoStatus)((int)args.Status));
							((Item_LayoutStar)(((AssistCardStarRatingPanelBase)(assistCardStarRatingPanel)).u_UIItem_LayoutStar)).SetStarCount((item_AssistCardData.star));
							((TMP_Text)(((AssistCardStarRatingPanelBase)(assistCardStarRatingPanel)).u_ComTxt_Level_2TextMeshProUGUI)).text = (string)(args.BeforeLevel.ToString("D2"));
							((TMP_Text)(((AssistCardStarRatingPanelBase)(assistCardStarRatingPanel)).u_ComTxt_Level_3TextMeshProUGUI)).text = (string)(item_AssistCardData.level.ToString("D2"));
							((Item_AssistCard_Big)(((AssistCardStarRatingPanelBase)(assistCardStarRatingPanel)).u_UIItem_AssistCard_Big)).UpdateData((Item_AssistCardData)(item_AssistCardData));
							assistCardStarRatingPanel._finalStar = item_AssistCardData.star;
							if (args.BeforeStar < 0)
							{
								assistCardStarRatingPanel3 = assistCardStarRatingPanel;
								num2 = 12;
							}
							else
							{
								assistCardStarRatingPanel3 = assistCardStarRatingPanel;
								num2 = 3;
							}
							continue;
						case 9:
							obj2 = null;
							goto IL_0352;
						case 4:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_02ef;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 10:
							assistCardStarRatingPanel4._beforeStar = beforeStar;
							assistCardStarRatingPanel._swapped = (byte)(0) != 0;
							assistCardStarRatingPanel._closePending = (byte)(0) != 0;
							((Item_AssistCard_Big)(((AssistCardStarRatingPanelBase)(assistCardStarRatingPanel)).u_UIItem_AssistCard_Big)).OverrideStar((assistCardStarRatingPanel._beforeStar));
							((Item_AssistCard_Big)(((AssistCardStarRatingPanelBase)(assistCardStarRatingPanel)).u_UIItem_AssistCard_Big)).SetLevelRoll((args.BeforeLevel), (item_AssistCardData.level));
							if ((UnityEngine.Object)(assistCardStarRatingPanel._txtNum) != (UnityEngine.Object)(null))
							{
								num2 = 8;
								continue;
							}
							goto IL_007b;
						case 12:
							assistCardStarRatingPanel2 = assistCardStarRatingPanel3;
							num3 = item_AssistCardData.star;
							goto IL_037c;
						case 3:
							assistCardStarRatingPanel2 = assistCardStarRatingPanel3;
							num3 = args.BeforeStar;
							goto IL_037c;
						default:
						{
							AssistCardStarRatingOpenArgs assistCardStarRatingOpenArgs2 = args;
							if (assistCardStarRatingOpenArgs2 == null)
							{
								assistCardStarRatingOpenArgs = assistCardStarRatingOpenArgs2;
								num2 = 9;
							}
							else
							{
								assistCardStarRatingOpenArgs = assistCardStarRatingOpenArgs2;
								num2 = 5;
							}
							continue;
						}
						case 11:
							item_AssistCardData = (Item_AssistCardData)obj;
							num2 = ((item_AssistCardData == null) ? 13 : 2);
							continue;
						case 6:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_02ef:
							num2 = 6;
							continue;
							IL_0352:
							obj = obj2;
							num2 = 11;
							continue;
							IL_037c:
							beforeStar = num3;
							assistCardStarRatingPanel4 = assistCardStarRatingPanel2;
							num2 = 10;
							continue;
							IL_007b:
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
		private struct <OnOpenTween>d__23 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public AssistCardStarRatingPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				AssistCardStarRatingPanel assistCardStarRatingPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 5);
					VGameAudioManager vGameAudioManager3 = default;
					ETTask eTTask = default;
					VGameAudioManager vGameAudioManager = default;
					int num3 = default;
					while (true)
					{
						VGameAudioManager vGameAudioManager4;
						int num4;
						switch (num2)
						{
						default:
						{
							VGameAudioManager vGameAudioManager2 = VGameAudioManager.Instance;
							if (!assistCardStarRatingPanel._isStarUpgrade)
							{
								vGameAudioManager3 = vGameAudioManager2;
								num2 = 2;
							}
							else
							{
								vGameAudioManager3 = vGameAudioManager2;
								num2 = 4;
							}
							continue;
						}
						case 4:
							vGameAudioManager4 = vGameAudioManager3;
							num4 = 30146;
							goto IL_0193;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d1;
						case 2:
							vGameAudioManager4 = vGameAudioManager3;
							num4 = ExprUtility.Xor((1465523210), (1465543115));
							goto IL_0193;
						case 1:
							((VGameAudioManager)(vGameAudioManager)).PlaySound((num3), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
							eTTask = ((ETTask)(((UIBase)(assistCardStarRatingPanel)).PlayByAnimEventShow())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_00d1;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00d1:
							num2 = 0;
							continue;
							IL_0193:
							num3 = num4;
							vGameAudioManager = vGameAudioManager4;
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
		private struct <PlayNumCountAsync>d__22 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public AssistCardStarRatingPanel <>4__this;

			private int <version>5__2;

			private float <duration>5__3;

			private float <elapsed>5__4;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				AssistCardStarRatingPanel assistCardStarRatingPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 6 : 0);
					float num3 = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							if (!(UnityEngine.Object)(assistCardStarRatingPanel.OwnerGameObject) == (UnityEngine.Object)(null))
							{
								num2 = 10;
								break;
							}
							goto end_IL_0037;
						case 1:
							<elapsed>5__4 = 1913848805;
							goto IL_01aa;
						case 3:
							if (!(<elapsed>5__4 < <duration>5__3))
							{
								goto end_IL_0037;
							}
							num2 = 2;
							break;
						case 10:
							if (!((UIBase)(assistCardStarRatingPanel)).ActiveSelf)
							{
								goto end_IL_0037;
							}
							num2 = 11;
							break;
						case 11:
						{
							<elapsed>5__4 += Time.deltaTime;
							float num4 = Mathf.Clamp01((<elapsed>5__4 / <duration>5__3));
							num3 = num4 * num4 * (-875652431 - -1492999995 * num4);
							if ((UnityEngine.Object)(assistCardStarRatingPanel._txtNum) != (UnityEngine.Object)(null))
							{
								num2 = 5;
								break;
							}
							goto IL_01aa;
						}
						case 8:
							((TMP_Text)(assistCardStarRatingPanel._txtNum)).text = (string)("0%");
							goto IL_0073;
						case 2:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								break;
							}
							goto IL_0150;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0150;
						case 9:
							((ETTask)(eTTask)).GetResult();
							if (assistCardStarRatingPanel._showVersion != <version>5__2)
							{
								goto end_IL_0037;
							}
							num2 = 4;
							break;
						case 5:
							((TMP_Text)(assistCardStarRatingPanel._txtNum)).text = (string)(Mathf.RoundToInt((num3 * -1148162845)) + "%");
							goto IL_01aa;
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							{
								<version>5__2 = (assistCardStarRatingPanel._showVersion += 1);
								<duration>5__3 = ((AssistCardStarRatingPanel)(assistCardStarRatingPanel)).GetNumDuration();
								if ((UnityEngine.Object)(assistCardStarRatingPanel._txtNum) != (UnityEngine.Object)(null))
								{
									num2 = 8;
									break;
								}
								goto IL_0073;
							}
							IL_01aa:
							num2 = 3;
							break;
							IL_0150:
							num2 = 9;
							break;
							IL_0073:
							num2 = 1;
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

		private const string SwapFrameEventName = "AssistCardStarRating_Swap";

		private const string NumStartFrameEventName = "AssistCardStarRating_NumStart";

		private const string NumEndFrameEventName = "AssistCardStarRating_NumEnd";

		private const float FallbackNumDuration = 1.3333334f;

		private const int StarStaggerFrames = 2;

		private TextMeshProUGUI _txtNum;

		private int _showVersion;

		private int _finalStar;

		private int _beforeStar;

		private bool _swapped;

		private bool _closePending;

		private bool _isStarUpgrade;

		protected override void Initialize()
		{
			int num = 0;
			AssistCardStarRatingPanel assistCardStarRatingPanel3 = default;
			Transform transform = default;
			AssistCardStarRatingPanel assistCardStarRatingPanel = default;
			object txtNum = default;
			while (true)
			{
				AssistCardStarRatingPanel assistCardStarRatingPanel2;
				object obj;
				switch (num)
				{
				case 1:
					assistCardStarRatingPanel2 = assistCardStarRatingPanel3;
					obj = null;
					goto IL_008c;
				case 3:
					assistCardStarRatingPanel2 = assistCardStarRatingPanel3;
					obj = ((UnityEngine.Component)(transform)).GetComponent<TextMeshProUGUI>();
					goto IL_008c;
				case 2:
					{
						assistCardStarRatingPanel._txtNum = (TextMeshProUGUI)txtNum;
						return;
					}
					IL_008c:
					txtNum = obj;
					assistCardStarRatingPanel = assistCardStarRatingPanel2;
					num = 2;
					continue;
				}
				((Item_AssistCard_Big)(((AssistCardStarRatingPanelBase)(this)).u_UIItem_AssistCard_Big)).SetZoomOutVisible((((byte)(0))) != 0);
				Transform transform2 = ((Transform)(OwnerRectTransform)).Find((string)("UI_StarRating/Node_Starus/Txt_Num"));
				if ((object)transform2 == null)
				{
					transform = transform2;
					assistCardStarRatingPanel3 = this;
					num = 1;
				}
				else
				{
					transform = transform2;
					assistCardStarRatingPanel3 = this;
					num = 3;
				}
			}
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_UIAnimFrame>)(new Action<Evt_UIAnimFrame>(OnUIAnimFrame)), (((byte)(0))) != 0);
		}

		protected override void OnDisable()
		{
			int num = 3;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = 1;
					continue;
				case 2:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_UIAnimFrame>)(new Action<Evt_UIAnimFrame>(OnUIAnimFrame)));
					goto case 0;
				case 1:
					_showVersion = ExprUtility.Add((_showVersion), (1));
					return;
				}
				EventDispatcherComponent eventDispatcherComponent2 = YIUIComponent.EventDispatcher;
				if (eventDispatcherComponent2 == null)
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 0;
				}
				else
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 2;
				}
			}
		}

		protected override void OnDestroy()
		{
		}

		[AsyncStateMachine(typeof(<OnOpen>d__17))]
		public unsafe ETTask<bool> OnOpen(AssistCardStarRatingOpenArgs args)
		{
			<OnOpen>d__17 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.args = args;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnUIAnimFrame(Evt_UIAnimFrame evt)
		{
			int num = 1;
			string eventName = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((AssistCardStarRatingPanel)(this)).FinishNumCount();
					return;
				default:
					eventName = evt.EventName;
					num = ((eventName == "AssistCardStarRating_NumStart") ? 5 : 2);
					break;
				case 5:
					((ETTask)(((AssistCardStarRatingPanel)(this)).PlayNumCountAsync())).Coroutine();
					return;
				case 2:
					num = ((eventName == "AssistCardStarRating_NumEnd") ? 4 : 3);
					break;
				case 3:
					if (!(eventName == "AssistCardStarRating_Swap"))
					{
						return;
					}
					num = 0;
					break;
				case 0:
					((AssistCardStarRatingPanel)(this)).SwapToFinal();
					return;
				}
			}
		}

		private void FinishNumCount()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					_showVersion += 1;
					if ((UnityEngine.Object)(_txtNum) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((TMP_Text)(_txtNum)).text = (string)("100%");
					return;
				}
				num = 0;
			}
		}

		private void SwapToFinal()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (_closePending)
					{
						num = 1;
						break;
					}
					return;
				case 4:
					num = ((num2 <= _finalStar) ? 2 : 3);
					break;
				default:
					if (_swapped)
					{
						return;
					}
					num = 5;
					break;
				case 1:
					_closePending = (byte)(0) != 0;
					((ETTask)(((BasePanel)(this)).CloseAsync((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).Coroutine();
					return;
				case 2:
					((Item_AssistCard_Big)(((AssistCardStarRatingPanelBase)(this)).u_UIItem_AssistCard_Big)).PlayStarShow((num2), (ExprUtility.Multiply((ExprUtility.Subtract((num2 - _beforeStar), (ExprUtility.Xor((-2097817526), (-2097817525))))), (2))));
					num2 += 1;
					goto IL_004f;
				case 5:
					{
						_swapped = (byte)(1) != 0;
						((AssistCardStarRatingPanel)(this)).FinishNumCount();
						((Item_AssistCard_Big)(((AssistCardStarRatingPanelBase)(this)).u_UIItem_AssistCard_Big)).OverrideStar((_finalStar));
						((Item_AssistCard_Big)(((AssistCardStarRatingPanelBase)(this)).u_UIItem_AssistCard_Big)).PlayLevelRoll();
						num2 = ExprUtility.Add((_beforeStar), (1));
						goto IL_004f;
					}
					IL_004f:
					num = 4;
					break;
				}
			}
		}

		private float GetNumDuration()
		{
			int num = 1;
			AnimationEvent animationEvent = default;
			UIAnimSetting uIAnimSetting = default;
			UIAnimEventItem value = default;
			AnimMappingItem value2 = default;
			AnimationEvent[] array = default;
			int num4 = default;
			float num3 = default;
			float num2 = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 4:
					if (((AnimationEvent)(animationEvent)).stringParameter == "AssistCardStarRating_NumEnd")
					{
						num = 14;
						continue;
					}
					goto IL_01da;
				case 16:
					if (uIAnimSetting.animationMappings.TryGetValue(value.ClipName, out value2) && value2 != null)
					{
						num = 6;
						continue;
					}
					break;
				case 7:
					animationEvent = array[num4];
					if (!(((AnimationEvent)(animationEvent)).functionName != "PublishEvent"))
					{
						num = 11;
						continue;
					}
					goto IL_01da;
				case 6:
					if ((UnityEngine.Object)(value2.runtimeAnimClip) != (UnityEngine.Object)(null))
					{
						num = 3;
						continue;
					}
					break;
				case 9:
					num4 += 1;
					goto IL_00c7;
				case 3:
					num3 = 943836882;
					num2 = 943836882;
					array = ((AnimationClip)(value2.runtimeAnimClip)).events;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00c7;
				case 5:
					num = ((num4 < array.Length) ? 7 : 10);
					continue;
				case 12:
					if (uIAnimSetting.animationEventMappings.TryGetValue((UIAnimationAdapter.UIAnimEvent)ExprUtility.Multiply((-1691519837), (0)), out value))
					{
						num = 16;
						continue;
					}
					break;
				case 13:
					return num2 - num3;
				case 8:
					num3 = ((AnimationEvent)(animationEvent)).time;
					goto IL_01da;
				default:
					if ((UnityEngine.Object)(uIAnimationAdapter) != (UnityEngine.Object)(null))
					{
						num = 15;
						continue;
					}
					obj = null;
					goto IL_02bb;
				case 2:
					uIAnimSetting = (UIAnimSetting)obj2;
					if ((UnityEngine.Object)(uIAnimSetting) != (UnityEngine.Object)(null))
					{
						num = 12;
						continue;
					}
					break;
				case 15:
					obj = uIAnimationAdapter.animSetting;
					goto IL_02bb;
				case 11:
					num = ((((AnimationEvent)(animationEvent)).stringParameter == "AssistCardStarRating_NumStart") ? 8 : 4);
					continue;
				case 10:
					if (num3 >= 1913848805)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					if (num2 > num3)
					{
						num = 13;
						continue;
					}
					break;
				case 14:
					{
						num2 = ((AnimationEvent)(animationEvent)).time;
						goto IL_01da;
					}
					IL_01da:
					num = 9;
					continue;
					IL_00c7:
					num = 5;
					continue;
					IL_02bb:
					obj2 = obj;
					num = 2;
					continue;
				}
				break;
			}
			return -1838453519;
		}

		[AsyncStateMachine(typeof(<PlayNumCountAsync>d__22))]
		private unsafe ETTask PlayNumCountAsync()
		{
			<PlayNumCountAsync>d__22 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__23))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__23 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnOpenTweenEnd()
		{
						goto __obf_state_1074_default;
			__obf_state_1074_0:
				((AssistCardStarRatingPanel)(this)).SwapToFinal();
				goto IL_0037;
			__obf_state_1074_default:
				if ((UnityEngine.Object)(OwnerGameObject) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1074_0;
				}
				goto IL_0037;
			__obf_state_1074_2:
				{
					((BasePanel)(this)).OnOpenTweenEnd();
					return;
				}
			IL_0037:
				goto __obf_state_1074_2;


		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__25))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__25 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventCloseAction()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = (_swapped ? 0 : 2);
					break;
				case 2:
					_closePending = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					return;
				case 0:
					((ETTask)(((BasePanel)(this)).CloseAsync((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
					return;
				}
			}
		}
	}
}
