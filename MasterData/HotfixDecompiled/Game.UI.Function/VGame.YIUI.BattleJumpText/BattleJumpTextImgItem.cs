namespace VGame.YIUI.BattleJumpText
{
	public class BattleJumpTextImgItem : BattleJumpTextItem, IComponentPoolable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayAnimationEvent>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public UIAnimationAdapter adapter;

			public string eventName;

			public ETCancellationToken cancellation;

			public BattleJumpTextImgItem <>4__this;

			public bool waitForCompletion;

			private UIAnimEventItem <eventItem>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleJumpTextImgItem battleJumpTextImgItem = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 6 : 7);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = ((ETTask)(((UIAnimationAdapter)(adapter)).Play((string)(<eventItem>5__2.ClipName), ((waitForCompletion ? ((byte)1) : ((byte)0))) != 0, (0), ((<eventItem>5__2.InitHide ? ((byte)1) : ((byte)0))) != 0, (<eventItem>5__2.layer), (ETCancellationToken)(cancellation), (<eventItem>5__2.CrossFadeTime), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_020a;
						case 12:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_020a;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0187;
						case 3:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							if (!((ETCancellationToken)(cancellation)).IsDispose())
							{
								num2 = 1;
								continue;
							}
							break;
						case 10:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFramesAsync((<eventItem>5__2.delayFrame), (ETCancellationToken)(cancellation)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_0187;
						case 4:
							if ((UnityEngine.Object)(battleJumpTextImgItem))
							{
								num2 = 2;
								continue;
							}
							break;
						case 9:
							if (<eventItem>5__2.InitHide)
							{
								num2 = 0;
								continue;
							}
							goto IL_02d6;
						case 0:
							BattleJumpTextImgItem.ResetAnimation((UIAnimationAdapter)(adapter), (string)(eventName), (1913848805));
							goto IL_02d6;
						case 11:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 13 : 12);
							continue;
						case 13:
							<eventItem>5__2 = adapter.animSetting.customEventMappings[eventName];
							if (<eventItem>5__2.delayFrame > 0)
							{
								num2 = 9;
								continue;
							}
							goto IL_0309;
						case 5:
							((ETTask)(eTTask)).GetResult();
							goto IL_0309;
						case 8:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_020a:
							num2 = 8;
							continue;
							IL_0309:
							num2 = 4;
							continue;
							IL_0187:
							num2 = 5;
							continue;
							IL_02d6:
							num2 = 10;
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
					<eventItem>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<eventItem>5__2 = null;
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
		private struct <PlayGroupExitAsync>d__20 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleJumpTextImgItem <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleJumpTextImgItem battleJumpTextImgItem = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 0);
					ETTask eTTask = default;
					ETCancellationToken eTCancellationToken = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_005f;
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							num2 = 6;
							continue;
						default:
						{
							battleJumpTextImgItem.InStateEnd = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							ETCancellationToken animationCancellation = battleJumpTextImgItem.animationCancellation;
							if (animationCancellation == null)
							{
								eTCancellationToken = animationCancellation;
								num2 = 2;
							}
							else
							{
								eTCancellationToken = animationCancellation;
								num2 = 5;
							}
							continue;
						}
						case 5:
							((ETCancellationToken)(eTCancellationToken)).Cancel();
							goto case 2;
						case 6:
							battleJumpTextImgItem.animationCancellation = new ETCancellationToken();
							BattleJumpTextImgItem.ResetAnimation((UIAnimationAdapter)(battleJumpTextImgItem.accumulateAnimation), (string)("Accumulate"), (1908845755));
							eTTask = ((ETTask)(((BattleJumpTextImgItem)(battleJumpTextImgItem)).PlayAnimationEvent((UIAnimationAdapter)(battleJumpTextImgItem.accumulateExitAnimation), (string)("AccumulateExit"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (ETCancellationToken)(battleJumpTextImgItem.animationCancellation)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_005f;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_005f:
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

		[SerializeField]
		private UIDisplayNumberDynamic uIDisplayNumberDynamic;

		[SerializeField]
		private CanvasGroup cg;

		[SerializeField]
		private Animator signAnimator;

		[SerializeField]
		private JumpTextModificationGroup jumpTextModificationGroup;

		private DG.Tweening.Sequence tweenSequence;

		private const string AccumulateEvent = "Accumulate";

		private const string AccumulateExitEvent = "AccumulateExit";

		private UIAnimationAdapter accumulateAnimation;

		private UIAnimationAdapter accumulateExitAnimation;

		private UIDisplayNumberDynamic previousValueDisplay;

		private ETCancellationToken animationCancellation;

		private bool isGroupJumpText;

		public override bool IsGroupJumpText => isGroupJumpText;

		public unsafe override void ShowJumpText(JumpTextData data, float startDuration, float loopDuration)
		{
			int num = 13;
			BattleJumpTextImgItem battleJumpTextImgItem2 = default;
			Image image2 = default;
			BattleJumpTextImgItem battleJumpTextImgItem = default;
			int num2 = default;
			Transform transform3 = default;
			float num4 = default;
			Image image3 = default;
			Color color = default;
			Transform transform = default;
			Vector3 vector = default;
			while (true)
			{
				BattleJumpTextImgItem battleJumpTextImgItem4;
				int num3;
				BattleJumpTextImgItem battleJumpTextImgItem3;
				Image image4;
				Color color2;
				Transform transform2;
				Vector3 vector4;
				switch (num)
				{
				case 27:
					battleJumpTextImgItem4 = battleJumpTextImgItem2;
					num3 = (BattleJumpTextImgItem.HasAnimationEvent((UIAnimationAdapter)(accumulateExitAnimation), (string)("AccumulateExit")) ? 1 : 0);
					goto IL_0779;
				case 6:
					((RectTransform)(rectTransform)).anchoredPosition = (data.SpawnReferencePosition);
					goto IL_03e0;
				case 5:
					battleJumpTextImgItem3 = battleJumpTextImgItem2;
					if ((UnityEngine.Object)(previousValueDisplay))
					{
						battleJumpTextImgItem2 = battleJumpTextImgItem3;
						num = 23;
						break;
					}
					goto IL_076b;
				case 23:
					battleJumpTextImgItem3 = battleJumpTextImgItem2;
					if ((UnityEngine.Object)(uIDisplayNumberDynamic))
					{
						battleJumpTextImgItem2 = battleJumpTextImgItem3;
						num = 26;
						break;
					}
					goto IL_076b;
				default:
					currentJumpTextData = data;
					((BattleJumpTextItem)(this)).ApplySpawnParent((JumpTextData)(data));
					InStateEnd = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((BattleJumpTextImgItem)(this)).InitializeAccumulateAnimation();
					((BattleJumpTextImgItem)(this)).ResetAccumulateAnimation();
					battleJumpTextImgItem3 = this;
					if (data.GroupSessionId > 0)
					{
						battleJumpTextImgItem2 = battleJumpTextImgItem3;
						num = 30;
						break;
					}
					goto IL_076b;
				case 36:
					((BattleJumpTextImgItem)(this)).PlayFlyAndFade((JumpTextData)(data));
					goto IL_00c0;
				case 0:
					image4 = image2;
					color2 = BattleJumpTextItem.myTeamColor;
					goto IL_07d1;
				case 32:
					image4 = image2;
					color2 = BattleJumpTextItem.enemyTeamColor;
					goto IL_07d1;
				case 12:
					animationCancellation = new ETCancellationToken();
					((CanvasGroup)(cg)).alpha = (1908845755);
					goto IL_0437;
				case 30:
					battleJumpTextImgItem3 = battleJumpTextImgItem2;
					if (data.FlyAnimationDuration <= 1913848805)
					{
						battleJumpTextImgItem2 = battleJumpTextImgItem3;
						num = 5;
						break;
					}
					goto IL_076b;
				case 34:
					battleJumpTextImgItem.isGroupJumpText = (byte)num2 != 0;
					((BattleJumpTextImgItem)(this)).KillTween();
					((BattleJumpTextItem)(this)).SetAnimatorsEnabled((((byte)(1))) != 0);
					if ((UnityEngine.Object)(animator))
					{
						num = 35;
						break;
					}
					goto IL_06cf;
				case 11:
				{
					Vector2 spawnReferencePosition = data.SpawnReferencePosition;
					Rect rect = ((RectTransform)(rectTransform)).rect;
					float x = ((Rect*)((nint)(&rect)))->width;
					rect = ((RectTransform)(rectTransform)).rect;
					Vector2 vector2 = (spawnReferencePosition) - ((new Vector2(x, ((Rect*)((nint)(&rect)))->height)) / (-1492999995));
					float x2 = vector2.x;
					float y = vector2.y;
					rect = ((RectTransform)(rectTransform)).rect;
					float width = ((Rect*)((nint)(&rect)))->width;
					rect = ((RectTransform)(rectTransform)).rect;
					Rect rect2 = new Rect(x2, y, width, ((Rect*)((nint)(&rect)))->height);
					Vector2 vector3 = ((YIUI_BattleJumpTextComponent)(jumpTextComponent)).AvoidBlock((rect2));
					((RectTransform)(rectTransform)).anchoredPosition = ((data.SpawnReferencePosition) + (vector3));
					goto IL_03e0;
				}
				case 26:
					battleJumpTextImgItem3 = battleJumpTextImgItem2;
					if (BattleJumpTextImgItem.HasAnimationEvent((UIAnimationAdapter)(accumulateAnimation), (string)("Accumulate")))
					{
						battleJumpTextImgItem2 = battleJumpTextImgItem3;
						num = 27;
						break;
					}
					goto IL_076b;
				case 15:
					num = ((!data.IsOnStage) ? 6 : 11);
					break;
				case 9:
					if (data.IsOnStage)
					{
						num = 17;
						break;
					}
					goto IL_0524;
				case 33:
					((BattleJumpTextItem)(this)).SetModificationIndicator((JumpTextData)(data));
					if ((UnityEngine.Object)(jumpTextModificationGroup))
					{
						num = 2;
						break;
					}
					goto IL_03ec;
				case 8:
					num = ((!isGroupJumpText) ? 21 : 12);
					break;
				case 21:
					if ((UnityEngine.Object)(animator))
					{
						num = 10;
						break;
					}
					goto IL_0437;
				case 7:
					transform2 = transform3;
					vector4 = (Vector3.one) * (num4);
					goto IL_07a5;
				case 17:
				{
					int num5 = UnityEngine.Random.Range((0), (BattleJumpTextItem.uiParabolaAnimationHashArr.Length));
					int num6 = BattleJumpTextItem.uiParabolaAnimationHashArr[num5];
					((Animator)(animator)).Play((num6), (1), (1913848805));
					goto IL_0437;
				}
				case 19:
				{
					num4 = ((BattleJumpTextItem)(this)).CalcScale((JumpTextData)(data));
					Transform transform4 = ((UnityEngine.Component)(this)).transform;
					if (!(UnityEngine.Object)(data.SpawnParent))
					{
						transform3 = transform4;
						num = 7;
					}
					else
					{
						transform3 = transform4;
						num = 24;
					}
					break;
				}
				case 10:
					if ((UnityEngine.Object)(((Animator)(animator)).runtimeAnimatorController))
					{
						num = 20;
						break;
					}
					goto IL_0437;
				case 1:
					((Graphic)(image3)).color = (color);
					goto IL_0497;
				case 4:
					((BattleJumpTextItem)(this)).SetIconImage((JumpTextData)(data));
					((BattleJumpTextImgItem)(this)).OnShowJumpTextImg((JumpTextData)(data));
					if (isGroupJumpText)
					{
						num = 22;
						break;
					}
					goto IL_038c;
				case 16:
					if ((UnityEngine.Object)(imgCamp))
					{
						num = 25;
						break;
					}
					goto IL_0497;
				case 28:
					((RectTransform)(rectTransform)).anchoredPosition = (Vector2.zero);
					goto IL_03e0;
				case 24:
					transform2 = transform3;
					vector4 = Vector3.one;
					goto IL_07a5;
				case 2:
					((JumpTextModificationGroup)(jumpTextModificationGroup)).SetActive((((data.Icon != null) ? ((byte)1) : ((byte)0))) != 0);
					goto IL_03ec;
				case 25:
				{
					Image image = imgCamp;
					if (!data.IsMyTeam)
					{
						image2 = image;
						num = 32;
					}
					else
					{
						image2 = image;
						num = 0;
					}
					break;
				}
				case 31:
					battleJumpTextImgItem4 = battleJumpTextImgItem2;
					num3 = 0;
					goto IL_0779;
				case 20:
					((CanvasGroup)(cg)).alpha = (1913848805);
					if (PlayUIParabolaAnimation)
					{
						num = 9;
						break;
					}
					goto IL_0524;
				case 14:
					((Animator)(animator)).Play((string)("Show"), (0), (1913848805));
					goto IL_0437;
				case 29:
					if (data.FlyAnimationDuration > 1913848805)
					{
						num = 36;
						break;
					}
					goto IL_00c0;
				case 18:
					((Transform)(transform)).localScale = (vector);
					num = ((UnityEngine.Object)(data.SpawnParent) ? 28 : 15);
					break;
				case 35:
					((Behaviour)(animator)).enabled = ((((isGroupJumpText ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0;
					goto IL_06cf;
				case 22:
					((BattleJumpTextImgItem)(this)).RebuildNumberLayout();
					((ETTask)(((BattleJumpTextImgItem)(this)).PlayAnimationEvent((UIAnimationAdapter)(accumulateAnimation), (string)("Accumulate"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (ETCancellationToken)(animationCancellation)))).Coroutine();
					goto IL_038c;
				case 3:
					{
						((BattleJumpTextItem)(this)).PlayJumpSound((JumpTextData)(data));
						return;
					}
					IL_076b:
					battleJumpTextImgItem2 = battleJumpTextImgItem3;
					num = 31;
					break;
					IL_06cf:
					num = 8;
					break;
					IL_0437:
					num = 19;
					break;
					IL_038c:
					num = 29;
					break;
					IL_0497:
					num = 33;
					break;
					IL_07d1:
					color = color2;
					image3 = image4;
					num = 1;
					break;
					IL_07a5:
					vector = vector4;
					transform = transform2;
					num = 18;
					break;
					IL_00c0:
					num = 3;
					break;
					IL_03e0:
					num = 16;
					break;
					IL_03ec:
					num = 4;
					break;
					IL_0524:
					num = 14;
					break;
					IL_0779:
					num2 = num3;
					battleJumpTextImgItem = battleJumpTextImgItem4;
					num = 34;
					break;
				}
			}
		}

		private void InitializeAccumulateAnimation()
		{
			int num = 7;
			int num2 = default;
			BattleJumpTextImgItem battleJumpTextImgItem2 = default;
			Transform transform2 = default;
			Transform transform = default;
			UIAnimationAdapter[] array = default;
			BattleJumpTextImgItem battleJumpTextImgItem = default;
			object obj = default;
			UIAnimationAdapter uIAnimationAdapter = default;
			while (true)
			{
				BattleJumpTextImgItem battleJumpTextImgItem3;
				object obj2;
				switch (num)
				{
				case 9:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0073;
				case 4:
					battleJumpTextImgItem3 = battleJumpTextImgItem2;
					obj2 = null;
					break;
				case 10:
					battleJumpTextImgItem3 = battleJumpTextImgItem2;
					obj2 = ((UnityEngine.Component)(transform2)).GetComponent<UIDisplayNumberDynamic>();
					break;
				case 8:
					accumulateExitAnimation = ((UnityEngine.Component)(transform)).GetComponent<UIAnimationAdapter>();
					array = ((UnityEngine.Component)(transform)).GetComponentsInChildren<UIAnimationAdapter>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					num2 = 0;
					goto IL_0073;
				case 1:
					battleJumpTextImgItem.previousValueDisplay = (UIDisplayNumberDynamic)obj;
					return;
				case 2:
					uIAnimationAdapter = array[num2];
					if ((UnityEngine.Object)(uIAnimationAdapter.animSetting))
					{
						num = 6;
						continue;
					}
					goto IL_0159;
				default:
					if (!(UnityEngine.Object)(accumulateAnimation))
					{
						num = 3;
						continue;
					}
					return;
				case 0:
					accumulateAnimation = uIAnimationAdapter;
					transform2 = ((Transform)(((UnityEngine.Component)(uIAnimationAdapter)).transform)).Find((string)("VX_PreviousValue"));
					if (!(UnityEngine.Object)(transform2))
					{
						battleJumpTextImgItem2 = this;
						num = 4;
					}
					else
					{
						battleJumpTextImgItem2 = this;
						num = 10;
					}
					continue;
				case 5:
					if (num2 >= array.Length)
					{
						return;
					}
					num = 2;
					continue;
				case 3:
					transform = ((Transform)(((UnityEngine.Component)(this)).transform)).Find((string)("Group"));
					if ((UnityEngine.Object)(transform))
					{
						num = 8;
						continue;
					}
					return;
				case 6:
					{
						if (uIAnimationAdapter.animSetting.customEventMappings.ContainsKey("Accumulate"))
						{
							num = 0;
							continue;
						}
						goto IL_0159;
					}
					IL_0159:
					num = 9;
					continue;
					IL_0073:
					num = 5;
					continue;
				}
				obj = obj2;
				battleJumpTextImgItem = battleJumpTextImgItem3;
				num = 1;
			}
		}

		private static bool HasAnimationEvent(UIAnimationAdapter adapter, string eventName)
		{
			int num = 6;
			UIAnimEventItem value = default;
			UnityEngine.Animation animation = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!adapter.animSetting.customEventMappings.TryGetValue(eventName, out value))
					{
						goto IL_00e6;
					}
					num = 2;
					break;
				case 5:
					return (UnityEngine.Object)(((UnityEngine.Animation)(animation)).GetClip((string)(value.ClipName)));
				default:
					if ((UnityEngine.Object)(adapter))
					{
						num = 3;
						break;
					}
					goto IL_00e6;
				case 3:
					if ((UnityEngine.Object)(adapter.animSetting))
					{
						num = 0;
						break;
					}
					goto IL_00e6;
				case 4:
					return (byte)(0) != 0;
				case 2:
					animation = ((UnityEngine.Component)(adapter)).GetComponent<UnityEngine.Animation>();
					num = ((UnityEngine.Object)(animation) ? 5 : 1);
					break;
				case 1:
					{
						return (byte)(0) != 0;
					}
					IL_00e6:
					num = 4;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlayAnimationEvent>d__17))]
		private unsafe ETTask PlayAnimationEvent(UIAnimationAdapter adapter, string eventName, bool waitForCompletion, ETCancellationToken cancellation)
		{
			<PlayAnimationEvent>d__17 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.adapter = adapter;
			obj.eventName = eventName;
			obj.waitForCompletion = waitForCompletion;
			obj.cancellation = cancellation;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public override bool TryAccumulate(JumpTextData data)
		{
			int num = 10;
			JumpTextArea jumpTextArea = default;
			ETCancellationToken eTCancellationToken = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (((JumpTextData)(data)).Type == ((JumpTextData)(currentJumpTextData)).Type)
					{
						num = 11;
						break;
					}
					goto IL_020c;
				case 0:
					return ((JumpTextData)(data)).Type == (JumpTextType)6;
				case 11:
					if (data.FlyAnimationDuration > 1913848805)
					{
						goto IL_020c;
					}
					num = 1;
					break;
				case 12:
					((BattleJumpTextItem)(this)).SetIconImage((JumpTextData)(data));
					((BattleJumpTextImgItem)(this)).RebuildNumberLayout();
					((ETTask)(((BattleJumpTextImgItem)(this)).PlayAnimationEvent((UIAnimationAdapter)(accumulateAnimation), (string)("Accumulate"), (((byte)(0))) != 0, (ETCancellationToken)(animationCancellation)))).Coroutine();
					jumpTextArea = ((UnityEngine.Component)(rectTransform)).GetComponent<JumpTextArea>();
					if ((UnityEngine.Object)(jumpTextArea))
					{
						num = 6;
						break;
					}
					goto IL_025a;
				case 1:
				{
					ETCancellationToken eTCancellationToken2 = animationCancellation;
					if (eTCancellationToken2 == null)
					{
						eTCancellationToken = eTCancellationToken2;
						num = 9;
					}
					else
					{
						eTCancellationToken = eTCancellationToken2;
						num = 13;
					}
					break;
				}
				case 5:
					if (currentJumpTextData != null)
					{
						num = 7;
						break;
					}
					goto IL_020c;
				case 4:
					animationCancellation = new ETCancellationToken();
					((UIDisplayNumberDynamic)(previousValueDisplay)).DisplayNumber((currentJumpTextData.Value));
					currentJumpTextData = data;
					((BattleJumpTextImgItem)(this)).OnShowJumpTextImg((JumpTextData)(data));
					((Transform)(((UnityEngine.Component)(this)).transform)).localScale = ((Vector3.one) * (((BattleJumpTextItem)(this)).CalcScale((JumpTextData)(data))));
					((BattleJumpTextItem)(this)).SetModificationIndicator((JumpTextData)(data));
					if ((UnityEngine.Object)(jumpTextModificationGroup))
					{
						num = 8;
						break;
					}
					goto IL_006e;
				case 13:
					((ETCancellationToken)(eTCancellationToken)).Cancel();
					goto case 9;
				default:
					if (isGroupJumpText)
					{
						num = 2;
						break;
					}
					goto IL_020c;
				case 8:
					((JumpTextModificationGroup)(jumpTextModificationGroup)).SetActive((((data.Icon != null) ? ((byte)1) : ((byte)0))) != 0);
					goto IL_006e;
				case 9:
					num = 4;
					break;
				case 2:
					if (!InStateEnd)
					{
						num = 5;
						break;
					}
					goto IL_020c;
				case 6:
					((JumpTextArea)(jumpTextArea)).SetInScreen();
					goto IL_025a;
				case 3:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_025a:
					num = 3;
					break;
					IL_006e:
					num = 12;
					break;
					IL_020c:
					num = 0;
					break;
				}
			}
		}

		public override float GetAccumulateDuration()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!isGroupJumpText)
					{
						return 1913848805;
					}
					break;
				case 0:
				{
					UIAnimEventItem uIAnimEventItem = accumulateAnimation.animSetting.customEventMappings["Accumulate"];
					return ((AnimationClip)(((UnityEngine.Animation)(((UnityEngine.Component)(accumulateAnimation)).GetComponent<UnityEngine.Animation>())).GetClip((string)(uIAnimEventItem.ClipName)))).length + (float)uIAnimEventItem.delayFrame / 479382049;
				}
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<PlayGroupExitAsync>d__20))]
		public unsafe override ETTask PlayGroupExitAsync()
		{
			<PlayGroupExitAsync>d__20 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void RebuildNumberLayout()
		{
			int num = 1;
			int num2 = default;
			HorizontalOrVerticalLayoutGroup[] array = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((num2 < array.Length) ? 3 : 2);
					break;
				default:
					array = ((UnityEngine.Component)(accumulateAnimation)).GetComponentsInChildren<HorizontalOrVerticalLayoutGroup>((((byte)(1))) != 0);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00a4;
				case 3:
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((UnityEngine.Component)(array[num2])).GetComponent<RectTransform>()));
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00a4;
				case 2:
					{
						LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((UnityEngine.Component)(accumulateAnimation)).GetComponent<RectTransform>()));
						return;
					}
					IL_00a4:
					num = 0;
					break;
				}
			}
		}

		private static void ResetAnimation(UIAnimationAdapter adapter, string eventName, float normalizedTime)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!BattleJumpTextImgItem.HasAnimationEvent((UIAnimationAdapter)(adapter), (string)(eventName)))
					{
						return;
					}
					break;
				case 1:
				{
					UnityEngine.Animation animation = ((UnityEngine.Component)(adapter)).GetComponent<UnityEngine.Animation>();
					UIAnimEventItem uIAnimEventItem = adapter.animSetting.customEventMappings[eventName];
					AnimationClip animationClip = ((UnityEngine.Animation)(animation)).GetClip((string)(uIAnimEventItem.ClipName));
					((UnityEngine.Animation)(animation)).Stop();
					((AnimationClip)(animationClip)).SampleAnimation((GameObject)(((UnityEngine.Component)(adapter)).gameObject), (((AnimationClip)(animationClip)).length * normalizedTime));
					return;
				}
				}
				num = 1;
			}
		}

		private void ResetAccumulateAnimation()
		{
			int num = 1;
			ETCancellationToken eTCancellationToken2 = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					ETCancellationToken eTCancellationToken = animationCancellation;
					if (eTCancellationToken == null)
					{
						eTCancellationToken2 = eTCancellationToken;
						num = 2;
					}
					else
					{
						eTCancellationToken2 = eTCancellationToken;
						num = 4;
					}
					break;
				}
				case 2:
					num = 3;
					break;
				case 0:
					((UIDisplayNumberDynamic)(previousValueDisplay)).DisplayNumber((0));
					return;
				case 4:
					((ETCancellationToken)(eTCancellationToken2)).Cancel();
					goto case 2;
				case 3:
					animationCancellation = null;
					BattleJumpTextImgItem.ResetAnimation((UIAnimationAdapter)(accumulateAnimation), (string)("Accumulate"), (1908845755));
					BattleJumpTextImgItem.ResetAnimation((UIAnimationAdapter)(accumulateExitAnimation), (string)("AccumulateExit"), (1913848805));
					if ((UnityEngine.Object)(previousValueDisplay))
					{
						num = 0;
						break;
					}
					return;
				}
			}
		}

		private void PlayFlyAndFade(JumpTextData data)
		{
			tweenSequence = DOTween.Sequence();
			((DG.Tweening.Sequence)(tweenSequence)).AppendInterval((data.FlyAnimationDelay));
			((DG.Tweening.Sequence)(tweenSequence)).Append((Tween)(((TweenerCore<Vector2, Vector2, VectorOptions>)(((RectTransform)(rectTransform)).DOAnchorPos((data.FlyToPosition), (data.FlyAnimationDuration), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).SetEase((Ease)(ExprUtility.Add((-883016648), (883016679))))));
			((DG.Tweening.Sequence)(tweenSequence)).Join((Tween)(((RectTransform)(rectTransform)).DoScale(((Vector3.one) * (1671585825)), (data.FlyAnimationDuration), (Ease)(31))));
			((DG.Tweening.Sequence)(tweenSequence)).SetUpdate((((byte)(1))) != 0);
			((DG.Tweening.Sequence)(tweenSequence)).SetLink((GameObject)(((UnityEngine.Component)(this)).gameObject));
		}

		protected override void SetModificationIndicator(JumpTextData data)
		{
			int num = 7;
			CanvasGroup canvasGroup = default;
			CanvasGroup canvasGroup6 = default;
			CanvasGroup canvasGroup3 = default;
			int num3 = default;
			CanvasGroup canvasGroup4 = default;
			int num4 = default;
			while (true)
			{
				CanvasGroup canvasGroup5;
				int num5;
				CanvasGroup canvasGroup2;
				int num2;
				switch (num)
				{
				case 6:
				{
					CanvasGroup cG_SignDown = CG_SignDown;
					if (!(data.ModificationIndicator) < ((FP)(0)))
					{
						canvasGroup = cG_SignDown;
						num = 1;
					}
					else
					{
						canvasGroup = cG_SignDown;
						num = 0;
					}
					break;
				}
				case 9:
					canvasGroup5 = canvasGroup6;
					num5 = 0;
					goto IL_0217;
				case 0:
					canvasGroup2 = canvasGroup;
					num2 = 1;
					goto IL_01f0;
				case 8:
				{
					((CanvasGroup)(canvasGroup3)).alpha = (num3);
					CanvasGroup cG_SignUp = CG_SignUp;
					if (!(data.ModificationIndicator) > ((FP)(0)))
					{
						canvasGroup6 = cG_SignUp;
						num = 9;
					}
					else
					{
						canvasGroup6 = cG_SignUp;
						num = 4;
					}
					break;
				}
				case 4:
					canvasGroup5 = canvasGroup6;
					num5 = 1;
					goto IL_0217;
				case 5:
					((Animator)(signAnimator)).Play((string)("Show"), (0), (1913848805));
					return;
				case 2:
					((CanvasGroup)(canvasGroup4)).alpha = (num4);
					if ((UnityEngine.Object)(signAnimator))
					{
						num = 5;
						break;
					}
					return;
				case 3:
					((CanvasGroup)(CG_SignDown)).alpha = (1913848805);
					((CanvasGroup)(CG_SignUp)).alpha = (1913848805);
					return;
				case 10:
					num = ((data.ModSourceCount <= 0) ? 3 : 6);
					break;
				case 1:
					canvasGroup2 = canvasGroup;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01f0;
				default:
					{
						if ((UnityEngine.Object)(Sign))
						{
							num = 10;
							break;
						}
						return;
					}
					IL_01f0:
					num3 = num2;
					canvasGroup3 = canvasGroup2;
					num = 8;
					break;
					IL_0217:
					num4 = num5;
					canvasGroup4 = canvasGroup5;
					num = 2;
					break;
				}
			}
		}

		public void OnShowJumpTextImg(JumpTextData data)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((UIDisplayNumberDynamic)(uIDisplayNumberDynamic)).DisplayNumber((data.Value));
					return;
				}
				if ((UnityEngine.Object)(uIDisplayNumberDynamic))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public override float GetStateDuration(JumpTextType jumpTextType, string state)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (state == "End")
					{
						return 1913848805;
					}
					return 1913848805;
				case 1:
					num = ((state == "Loop") ? 3 : 2);
					continue;
				case 3:
					return 782523246 + Time.deltaTime;
				}
				if (state == "Start")
				{
					return 1913848805;
				}
				num = 1;
			}
		}

		private void KillTween()
		{
						goto __obf_state_1006_default;
			__obf_state_1006_2:
				if (((Tween)(tweenSequence)).IsActive())
				{
					goto __obf_state_1006_1;
				}
				goto IL_0054;
			__obf_state_1006_default:
				if (tweenSequence != null)
				{
					goto __obf_state_1006_2;
				}
				goto IL_0054;
			__obf_state_1006_1:
				((Tween)(tweenSequence)).Kill((((byte)(0))) != 0);
				goto IL_0054;
			__obf_state_1006_0:
				{
					tweenSequence = null;
					return;
				}
			IL_0054:
				goto __obf_state_1006_0;


		}

		public override void OnRelease()
		{
			((BattleJumpTextImgItem)(this)).KillTween();
			((BattleJumpTextImgItem)(this)).ResetAccumulateAnimation();
			isGroupJumpText = (byte)(0) != 0;
			((BattleJumpTextItem)(this)).OnRelease();
		}
	}
}
