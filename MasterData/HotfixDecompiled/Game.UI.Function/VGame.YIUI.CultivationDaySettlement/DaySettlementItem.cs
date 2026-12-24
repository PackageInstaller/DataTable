namespace VGame.YIUI.CultivationDaySettlement
{
	public sealed class DaySettlementItem : DaySettlementItemBase, IUIBasePoolable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayArrangeEntranceAsync>d__26 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DaySettlementItem <>4__this;

			private int <version>5__2;

			private int <intervalFrame>5__3;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__taskList>5__4;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DaySettlementItem daySettlementItem = <>4__this;
				try
				{
					int num2 = 2;
					int num3 = default;
					RectTransform rectTransform = default;
					float num4 = default;
					float num5 = default;
					List<ETTask> list = default;
					ETTask eTTask = default;
					float num9 = default;
					DaySettlementArrangeItem daySettlementArrangeItem = default;
					int num6 = default;
					int num7 = default;
					float num8 = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							((DaySettlementItem)(daySettlementItem)).FinishArrangeEntrance();
							goto end_IL_0032;
						case 0:
						{
							<version>5__2 = daySettlementItem._arrangeEntranceVersion;
							((DaySettlementItem)(daySettlementItem)).GetArrangeShowSetting(out num3, out <intervalFrame>5__3);
							rectTransform = ((DaySettlementItem)(daySettlementItem)).GetArrangeViewRect();
							Rect rect = ((RectTransform)(rectTransform)).rect;
							num4 = ((Rect*)((nint)(&rect)))->yMin;
							rect = ((RectTransform)(rectTransform)).rect;
							num5 = ((Rect*)((nint)(&rect)))->yMax;
							<__taskList>5__4 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
							break;
						}
						default:
							if ((uint)num > (uint)(1))
							{
								num2 = 1;
								continue;
							}
							break;
						case 3:
							if (daySettlementItem._arrangeData.Count != 0)
							{
								num2 = 0;
								continue;
							}
							goto IL_0112;
						case 4:
							if (daySettlementItem._arrangeData != null)
							{
								num2 = 3;
								continue;
							}
							goto IL_0112;
						case 1:
							{
								if (daySettlementItem._arrangeEntranceActive)
								{
									num2 = 4;
									continue;
								}
								goto IL_0112;
							}
							IL_0112:
							num2 = 5;
							continue;
						}
						try
						{
							num2 = ((num != 0) ? 16 : 2);
							while (true)
							{
								switch (num2)
								{
								case 14:
									num2 = ((((HashSet<int>)(daySettlementItem._arrangeShownIndexes)).Count < daySettlementItem._arrangeData.Count) ? 11 : 9);
									continue;
								case 15:
									eTTask = ((ETTask)(((DaySettlementItem)(daySettlementItem)).ScrollArrangeToEndAsync((<intervalFrame>5__3), (<version>5__2)))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 18;
										continue;
									}
									goto IL_036a;
								case 2:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_038e;
								case 4:
									if (num9 <= num5 + 1908845755)
									{
										num2 = 10;
										continue;
									}
									goto IL_01f5;
								case 3:
									daySettlementArrangeItem = ((YIUILoopScroll<DaySettlementArrangeItemData, DaySettlementArrangeItem>)(daySettlementItem._arrangeScroll)).GetItemByIndex((num6), (((byte)(0))) != 0);
									if (daySettlementArrangeItem != null)
									{
										num2 = 17;
										continue;
									}
									goto IL_01f5;
								case 0:
									num6 = ExprUtility.Add((num6), (ExprUtility.Xor((-2097817526), (-2097817525))));
									goto IL_0382;
								case 8:
									((ETTask)(eTTask)).GetResult();
									if (<version>5__2 != daySettlementItem._arrangeEntranceVersion)
									{
										break;
									}
									num2 = 5;
									continue;
								case 9:
									DaySettlementItem.RunArrangeShowTasks((List<ETTask>)(list));
									((DaySettlementItem)(daySettlementItem)).FinishArrangeEntrance();
									break;
								case 6:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_036a;
								case 12:
									num2 = ((num6 < ((YIUILoopScroll<DaySettlementArrangeItemData, DaySettlementArrangeItem>)(daySettlementItem._arrangeScroll)).ItemEnd) ? 3 : 14);
									continue;
								case 1:
									num7 = ExprUtility.Multiply((-1691519837), (0));
									num6 = ((YIUILoopScroll<DaySettlementArrangeItemData, DaySettlementArrangeItem>)(daySettlementItem._arrangeScroll)).ItemStart;
									goto IL_0382;
								case 18:
									num = (<>1__state = 1);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 13:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 11:
									eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 13;
										continue;
									}
									goto IL_038e;
								default:
									num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 6 : 1);
									continue;
								case 17:
									((DaySettlementItem)(daySettlementItem)).GetArrangeItemRangeInView((DaySettlementArrangeItem)(daySettlementArrangeItem), (RectTransform)(rectTransform), out num8, out num9);
									if (num8 >= ExprUtility.Subtract((num4), (1908845755)))
									{
										num2 = 4;
										continue;
									}
									goto IL_01f5;
								case 10:
									list.Add(((DaySettlementItem)(daySettlementItem)).PlayArrangeItemShow((num6), (DaySettlementArrangeItem)(daySettlementArrangeItem), (num3 + num7 * <intervalFrame>5__3)));
									num7 = ExprUtility.Add((num7), (1));
									goto IL_01f5;
								case 5:
									if (!(UnityEngine.Object)(daySettlementItem.OwnerGameObject) == (UnityEngine.Object)(null))
									{
										num2 = 15;
										continue;
									}
									break;
								case 7:
									{
										((ETTask)(eTTask)).GetResult();
										break;
									}
									IL_036a:
									num2 = 7;
									continue;
									IL_01f5:
									num2 = 0;
									continue;
									IL_038e:
									num2 = 8;
									continue;
									IL_0382:
									num2 = 12;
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
								case 0:
									((IDisposable)<__taskList>5__4/*cast due to constrained. prefix*/).Dispose();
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
						break;
						continue;
						end_IL_0032:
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
					<__taskList>5__4 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<__taskList>5__4 = default;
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
		private struct <ScrollArrangeToEndAsync>d__29 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DaySettlementItem <>4__this;

			public int intervalFrame;

			public int version;

			private UnityEngine.UI.YIUILoopScrollRect.LoopScrollRect <scrollRect>5__2;

			private RectTransform <content>5__3;

			private float <distance>5__4;

			private float <scrollTime>5__5;

			private float <elapsed>5__6;

			private float <moved>5__7;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DaySettlementItem daySettlementItem = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 9 : 10);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
						{
							<elapsed>5__6 += Mathf.Min((Time.deltaTime), (-311718313));
							float num3 = ExprUtility.Multiply((<distance>5__4), (Mathf.Clamp01((ExprUtility.Divide((<elapsed>5__6), (<scrollTime>5__5))))));
							float y = num3 - <moved>5__7;
							<moved>5__7 = num3;
							RectTransform rectTransform = <content>5__3;
							((RectTransform)(rectTransform)).anchoredPosition = ((((RectTransform)(rectTransform)).anchoredPosition) + (new Vector2(1913848805, y)));
							((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(<scrollRect>5__2)).UpdateBounds((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							((DaySettlementItem)(daySettlementItem)).PlayArrangeItemsEnteredView();
							goto IL_022a;
						}
						case 8:
							((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(<scrollRect>5__2)).StopMovement();
							<elapsed>5__6 = 1913848805;
							<moved>5__7 = 1913848805;
							goto IL_022a;
						default:
							<scrollRect>5__2 = ((YIUILoopScroll<DaySettlementArrangeItemData, DaySettlementArrangeItem>)(daySettlementItem._arrangeScroll)).GetScrollRect();
							<content>5__3 = ((YIUILoopScroll<DaySettlementArrangeItemData, DaySettlementArrangeItem>)(daySettlementItem._arrangeScroll)).Content;
							<distance>5__4 = ((DaySettlementItem)(daySettlementItem)).GetArrangeScrollDistanceToEnd();
							num2 = ((<distance>5__4 <= 1913848805) ? 4 : 6);
							continue;
						case 6:
						{
							int num4 = daySettlementItem._arrangeData.Count - ((HashSet<int>)(daySettlementItem._arrangeShownIndexes)).Count;
							<scrollTime>5__5 = (float)(num4 * intervalFrame) / 479382049;
							if (<scrollTime>5__5 <= 1913848805)
							{
								num2 = 12;
								continue;
							}
							goto IL_0236;
						}
						case 12:
							<scrollTime>5__5 = -950000248;
							goto IL_0236;
						case 4:
							((DaySettlementItem)(daySettlementItem)).PlayArrangeItemsEnteredView();
							((DaySettlementItem)(daySettlementItem)).FinishArrangeEntrance();
							break;
						case 3:
							((ETTask)(eTTask)).GetResult();
							if (version == daySettlementItem._arrangeEntranceVersion)
							{
								num2 = 1;
								continue;
							}
							break;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_035c;
						case 5:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_035c;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							if ((UnityEngine.Object)(daySettlementItem.OwnerGameObject) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 7;
							continue;
						case 0:
							num2 = ((!(<moved>5__7 < <distance>5__4)) ? 11 : 5);
							continue;
						case 11:
							{
								((DaySettlementItem)(daySettlementItem)).FinishArrangeEntrance();
								break;
							}
							IL_0236:
							num2 = 8;
							continue;
							IL_035c:
							num2 = 3;
							continue;
							IL_022a:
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
					<scrollRect>5__2 = null;
					<content>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<scrollRect>5__2 = null;
				<content>5__3 = null;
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

		[CompilerGenerated]
		private sealed class <Wait>d__42 : IEnumerator<float>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private float <>2__current;

			public float time;

			public DaySettlementItem <>4__this;

			float IEnumerator<float>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <Wait>d__42(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 3;
				DaySettlementItem daySettlementItem = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						<>1__state = -1;
						((CanvasGroup)(((DaySettlementItemBase)(daySettlementItem)).u_ComDaySettlementItemCanvasGroup)).alpha = (1908845755);
						<>2__current = Timing.WaitForSeconds((daySettlementItem.animTime));
						<>1__state = 3;
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					case 5:
						<>1__state = -1;
						<>2__current = Timing.WaitForSeconds((time));
						<>1__state = 1;
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					default:
					{
						int num2 = <>1__state;
						daySettlementItem = <>4__this;
						num = num2 switch
						{
							0 => 5, 
							1 => 1, 
							2 => 0, 
							3 => 2, 
							_ => 4, 
						};
						break;
					}
					case 4:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					case 1:
						<>1__state = -1;
						((ETTask)(((UIAnimationAdapter)(((DaySettlementItemBase)(daySettlementItem)).u_ComDaySettlementItemUIAnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (0)))).Coroutine();
						<>2__current = 338362722;
						<>1__state = 2;
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					case 2:
						<>1__state = -1;
						((CultivationPressure)(((DaySettlementItemBase)(daySettlementItem)).u_UICultivationPressure)).UpdateModified((daySettlementItem.data.pressureAfter - daySettlementItem.data.pressureBefore));
						((CultivationAttribute)(daySettlementItem._attributeComponents[ExprUtility.Multiply((-1691519837), (0))])).UpdateGrowth((daySettlementItem.data.willpowerGrowth), (((byte)(0))) != 0);
						((CultivationAttribute)(daySettlementItem._attributeComponents[1])).UpdateGrowth((daySettlementItem.data.logicGrowth), (((byte)(0))) != 0);
						((CultivationAttribute)(daySettlementItem._attributeComponents[2])).UpdateGrowth((daySettlementItem.data.perceptionGrowth), (((byte)(0))) != 0);
						((ETTask)(((DaySettlementItem)(daySettlementItem)).PlayArrangeEntranceAsync())).Coroutine();
						return (byte)(0) != 0;
					}
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <WaitArrangeFramesAsync>d__28 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int frameCount;

			private float <target>5__2;

			private float <elapsed>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 0 : 5);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							if (!(<elapsed>5__3 < <target>5__2))
							{
								goto end_IL_002c;
							}
							num2 = 2;
							continue;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_004f;
						case 2:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_004f;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							<target>5__2 = ExprUtility.Divide((frameCount), (479382049));
							<elapsed>5__3 = 1913848805;
							break;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								<elapsed>5__3 += Mathf.Min((Time.deltaTime), (-311718313));
								break;
							}
							IL_004f:
							num2 = 1;
							continue;
						}
						num2 = 4;
						continue;
						end_IL_002c:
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

		private Dictionary<int, CultivationAttribute> _attributeComponents = new Dictionary<int, CultivationAttribute>();

		private float animTime = -1116974225;

		private float animRate = 1852678144;

		private YIUILoopScroll<DaySettlementArrangeItemData, DaySettlementArrangeItem> _arrangeScroll;

		private List<DaySettlementArrangeItemData> _arrangeData;

		private const int Play_ui_system_loading_schedule_account_charsheet = 30087;

		private const int Play_ui_system_loading_schedule_account_attribute_up = 30088;

		private const float ArrangeScrollTimeFallback = 0.15f;

		private const float ArrangeViewEpsilon = 1f;

		private static readonly Vector3[] ArrangeCorners = new Vector3[4];

		private bool _arrangeEntranceActive;

		private int _arrangeEntranceVersion;

		private readonly HashSet<int> _arrangeShownIndexes = new HashSet<int>();

		private readonly HashSet<DaySettlementArrangeItem> _arrangeHiddenItems = new HashSet<DaySettlementArrangeItem>();

		private DaySettlementData data;

		private ETTask _entranceTask;

		protected override void Initialize()
		{
			_attributeComponents = new Dictionary<int, CultivationAttribute>
			{
				{
					0,
					((DaySettlementItemBase)(this)).u_UIAttribute_0
				},
				{
					ExprUtility.Xor((-2097817526), (-2097817525)),
					((DaySettlementItemBase)(this)).u_UIAttribute_1
				},
				{
					2,
					((DaySettlementItemBase)(this)).u_UIAttribute_2
				}
			};
			_arrangeScroll = new YIUILoopScroll<DaySettlementArrangeItemData, DaySettlementArrangeItem>(((DaySettlementItemBase)(this)).u_ComArrangeLoopVerticalScrollRect, ArrangeItemRenderer);
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_NewbieGuideFindTargetUI>)(new Action<Evt_NewbieGuideFindTargetUI>(OnFindGuideTarget)), (((byte)(0))) != 0);
		}

		protected override void OnDisable()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_NewbieGuideFindTargetUI>)(new Action<Evt_NewbieGuideFindTargetUI>(OnFindGuideTarget)));
		}

		protected override void OnDestroy()
		{
		}

		private void OnFindGuideTarget(Evt_NewbieGuideFindTargetUI evt)
		{
			int result = default;
			cfg.ip_character.IPCharacterEnum iPCharacterEnum = default;
			IStoryDataProvider storyDataProvider = default;
						goto __obf_state_993_default;
			__obf_state_993_6:
				if (evt.Type != (EGuideSpecialTargetType)(2010))
				{
					return;
				}
				goto __obf_state_993_5;
			__obf_state_993_5:
				if (!int.TryParse(evt.Param, out result))
				{
					return;
				}
				goto __obf_state_993_4;
			__obf_state_993_2:
				if (data.ip != iPCharacterEnum)
				{
					return;
				}
				goto __obf_state_993_3;
			__obf_state_993_4:
				storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
				if (storyDataProvider == null)
				{
					return;
				}
				goto __obf_state_993_0;
			__obf_state_993_0:
				iPCharacterEnum = ((IStoryDataProvider)(storyDataProvider)).GetCharacterIpIdByPosition((result));
				if (data != null)
				{
					goto __obf_state_993_2;
				}
				return;
			__obf_state_993_default:
				if ((UnityEngine.Object)(evt.Result) != (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_993_6;
			__obf_state_993_3:
				evt.Result = ((GameObject)(((UnityEngine.Component)(((DaySettlementItemBase)(this)).u_ComArrangeLoopVerticalScrollRect)).gameObject)).transform as RectTransform;
				return;


		}

		public void UpdateData(DaySettlementData data)
		{
			if (data != null)
			{
				switch (0)
				{
				}
				this.data = data;
				Log.LogInfo((string)("[Cultivation] 养成白天结算显示角色 {0} 数据"), (string)(data.name));
				((TMP_Text)(((DaySettlementItemBase)(this)).u_ComText_CharacterNameTextMeshProUGUI)).text = (string)(data.name);
				((HeadItem)(((DaySettlementItemBase)(this)).u_UIHeadItem)).SetIcon((cfg.ip_character.IPCharacterEnum)((int)data.ip), (((byte)(0))) != 0);
				((CultivationPressure)(((DaySettlementItemBase)(this)).u_UICultivationPressure)).UpdateOrigin((data.pressureBefore), (data.pressureLimitAfter));
				((CultivationAttribute)(_attributeComponents[ExprUtility.Multiply((-1691519837), (0))])).Update((cfg.Cultivation.EAttributeType)(0), (data.willpower - data.willpowerGrowth));
				((CultivationAttribute)(_attributeComponents[1])).Update((cfg.Cultivation.EAttributeType)(1), (ExprUtility.Subtract((data.logic), (data.logicGrowth))));
				((CultivationAttribute)(_attributeComponents[2])).Update((cfg.Cultivation.EAttributeType)(2), (data.perception - data.perceptionGrowth));
				((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30088), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
				((DaySettlementItem)(this)).ConstructorArrangeData();
				((DaySettlementItem)(this)).BeginArrangeEntrance();
				((YIUILoopScroll<DaySettlementArrangeItemData, DaySettlementArrangeItem>)(_arrangeScroll)).SetDataRefresh((IList<DaySettlementArrangeItemData>)(_arrangeData));
			}
		}

		private void BeginArrangeEntrance()
		{
			((DaySettlementItem)(this)).StopArrangeEntrance();
			_arrangeEntranceActive = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			((YIUILoopScroll<DaySettlementArrangeItemData, DaySettlementArrangeItem>)(_arrangeScroll)).GetScrollRect().canDrag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		private void StopArrangeEntrance()
		{
			_arrangeEntranceVersion = ExprUtility.Add((_arrangeEntranceVersion), (ExprUtility.Xor((-2097817526), (-2097817525))));
			((HashSet<int>)(_arrangeShownIndexes)).Clear();
			((DaySettlementItem)(this)).FinishArrangeEntrance();
		}

		private void FinishArrangeEntrance()
		{
			_arrangeEntranceActive = (byte)(0) != 0;
			((YIUILoopScroll<DaySettlementArrangeItemData, DaySettlementArrangeItem>)(_arrangeScroll)).GetScrollRect().canDrag = (byte)(1) != 0;
			((DaySettlementItem)(this)).CompleteEntranceTask();
		}

		private void CompleteEntranceTask()
		{
			int num = 1;
			ETTask entranceTask = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!((ETTask)(entranceTask)).IsCompleted)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					((ETTask)(entranceTask)).SetResult();
					return;
				}
				entranceTask = _entranceTask;
				_entranceTask = null;
				if (entranceTask != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		[AsyncStateMachine(typeof(<PlayArrangeEntranceAsync>d__26))]
		private unsafe ETTask PlayArrangeEntranceAsync()
		{
			<PlayArrangeEntranceAsync>d__26 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void RunArrangeShowTasks(List<ETTask> taskList)
		{
			switch (0)
			{
			default:
			{
				List<ETTask>.Enumerator enumerator = taskList.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return;
							}
							break;
						}
						((ETTask)(enumerator.Current)).Coroutine();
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
			}
		}

		[AsyncStateMachine(typeof(<WaitArrangeFramesAsync>d__28))]
		private unsafe ETTask WaitArrangeFramesAsync(int frameCount)
		{
			<WaitArrangeFramesAsync>d__28 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.frameCount = frameCount;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ScrollArrangeToEndAsync>d__29))]
		private unsafe ETTask ScrollArrangeToEndAsync(int intervalFrame, int version)
		{
			<ScrollArrangeToEndAsync>d__29 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.intervalFrame = intervalFrame;
			obj.version = version;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private unsafe float GetArrangeScrollDistanceToEnd()
		{
			int num = 14;
			float num4 = default;
			int num19 = default;
			float num5 = default;
			int num10 = default;
			int num16 = default;
			int num18 = default;
			float num3 = default;
			RectTransform rectTransform = default;
			int num9 = default;
			HorizontalOrVerticalLayoutGroup horizontalOrVerticalLayoutGroup = default;
			float num14 = default;
			int num8 = default;
			while (true)
			{
				int num6;
				int num12;
				int num13;
				float num11;
				switch (num)
				{
				case 3:
					num4 = ExprUtility.Add((num4), (((DaySettlementItem)(this)).GetArrangeItemHeight((EDaySettlementArrange)((int)_arrangeData[num19].type)) + num5));
					num19 = ExprUtility.Add((num19), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_01ba;
				case 5:
					num10 += 1;
					goto IL_0296;
				case 9:
					num = ((num19 >= ((YIUILoopScroll<DaySettlementArrangeItemData, DaySettlementArrangeItem>)(_arrangeScroll)).ItemStart) ? 8 : 3);
					break;
				case 11:
				{
					int num15 = num16;
					int num17 = num18;
					num3 = num15 + num17;
					num10 = 0;
					goto IL_0296;
				}
				case 6:
					num3 += ((DaySettlementItem)(this)).GetArrangeItemHeight((EDaySettlementArrange)((int)_arrangeData[num10].type));
					if (num10 > 0)
					{
						num = 12;
						break;
					}
					goto IL_0069;
				case 13:
					num4 = ((RectTransform)(rectTransform)).anchoredPosition.y;
					num19 = 0;
					goto IL_01ba;
				case 1:
					num6 = 0;
					goto IL_02c7;
				case 7:
					num12 = num9;
					num13 = ((RectOffset)(((LayoutGroup)(horizontalOrVerticalLayoutGroup)).padding)).bottom;
					goto IL_02f1;
				case 2:
					num = ((num10 < _arrangeData.Count) ? 6 : 13);
					break;
				default:
					rectTransform = ((YIUILoopScroll<DaySettlementArrangeItemData, DaySettlementArrangeItem>)(_arrangeScroll)).Content;
					horizontalOrVerticalLayoutGroup = ((UnityEngine.Component)(rectTransform)).GetComponent<HorizontalOrVerticalLayoutGroup>();
					if ((UnityEngine.Object)(horizontalOrVerticalLayoutGroup) != (UnityEngine.Object)(null))
					{
						num = 16;
						break;
					}
					num11 = 1913848805;
					goto IL_02b9;
				case 4:
					num5 = num14;
					num = ((!(UnityEngine.Object)(horizontalOrVerticalLayoutGroup) != (UnityEngine.Object)(null)) ? 1 : 15);
					break;
				case 0:
					num12 = num9;
					num13 = 0;
					goto IL_02f1;
				case 16:
					num11 = ((HorizontalOrVerticalLayoutGroup)(horizontalOrVerticalLayoutGroup)).spacing;
					goto IL_02b9;
				case 10:
				{
					int num7 = num8;
					if (!(UnityEngine.Object)(horizontalOrVerticalLayoutGroup) != (UnityEngine.Object)(null))
					{
						num9 = num7;
						num = 0;
					}
					else
					{
						num9 = num7;
						num = 7;
					}
					break;
				}
				case 15:
					num6 = ((RectOffset)(((LayoutGroup)(horizontalOrVerticalLayoutGroup)).padding)).top;
					goto IL_02c7;
				case 12:
					num3 += num5;
					goto IL_0069;
				case 8:
					{
						float num2 = num3;
						Rect rect = ((RectTransform)(((DaySettlementItem)(this)).GetArrangeViewRect())).rect;
						return num2 - ((Rect*)((nint)(&rect)))->height - num4;
					}
					IL_0296:
					num = 2;
					break;
					IL_0069:
					num = 5;
					break;
					IL_02b9:
					num14 = num11;
					num = 4;
					break;
					IL_01ba:
					num = 9;
					break;
					IL_02f1:
					num18 = num13;
					num16 = num12;
					num = 11;
					break;
					IL_02c7:
					num8 = num6;
					num = 10;
					break;
				}
			}
		}

		private unsafe void PlayArrangeItemsEnteredView()
		{
			DaySettlementArrangeItem daySettlementArrangeItem = default;
			int num2 = default;
			RectTransform rectTransform = default;
			float num5 = default;
			float num6 = default;
			float num3 = default;
			float num4 = default;
						goto __obf_state_994_default;
			__obf_state_994_4:
				daySettlementArrangeItem = ((YIUILoopScroll<DaySettlementArrangeItemData, DaySettlementArrangeItem>)(_arrangeScroll)).GetItemByIndex((num2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				if (daySettlementArrangeItem != null)
				{
					goto __obf_state_994_6;
				}
				goto IL_0106;
			__obf_state_994_6:
				((DaySettlementItem)(this)).GetArrangeItemRangeInView((DaySettlementArrangeItem)(daySettlementArrangeItem), (RectTransform)(rectTransform), out num5, out num6);
				if (num6 > num3)
				{
					goto __obf_state_994_7;
				}
				goto IL_0106;
			__obf_state_994_2:
				((ETTask)(((DaySettlementItem)(this)).PlayArrangeItemShow((num2), (DaySettlementArrangeItem)(daySettlementArrangeItem), (0)))).Coroutine();
				goto IL_0106;
			__obf_state_994_7:
				if (num5 < num4)
				{
					goto __obf_state_994_2;
				}
				goto IL_0106;
			__obf_state_994_5:
				if (!((HashSet<int>)(_arrangeShownIndexes)).Contains((num2)))
				{
					goto __obf_state_994_4;
				}
				goto IL_0106;
			__obf_state_994_0:
				if (num2 >= ((YIUILoopScroll<DaySettlementArrangeItemData, DaySettlementArrangeItem>)(_arrangeScroll)).ItemEnd)
				{
					return;
				}
				goto __obf_state_994_5;
			__obf_state_994_default:
				{
					rectTransform = ((DaySettlementItem)(this)).GetArrangeViewRect();
					Rect rect = ((RectTransform)(rectTransform)).rect;
					num3 = ((Rect*)((nint)(&rect)))->yMin;
					rect = ((RectTransform)(rectTransform)).rect;
					num4 = ((Rect*)((nint)(&rect)))->yMax;
					num2 = ((YIUILoopScroll<DaySettlementArrangeItemData, DaySettlementArrangeItem>)(_arrangeScroll)).ItemStart;
					goto IL_00fa;
				}
			__obf_state_994_1:
				{
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00fa;
				}
			IL_00fa:
				goto __obf_state_994_0;
			IL_0106:
				goto __obf_state_994_1;


		}

		private ETTask PlayArrangeItemShow(int index, DaySettlementArrangeItem item, int delayFrame)
		{
			((HashSet<int>)(_arrangeShownIndexes)).Add((index));
			((HashSet<DaySettlementArrangeItem>)(_arrangeHiddenItems)).Remove((DaySettlementArrangeItem)(item));
			((UIBase)(item)).SetAnimEventOverrideDelayFrame((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0))), (delayFrame));
			return ((UIBase)(item)).PlayAllAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (ExprUtility.Multiply((-1691519837), (0))));
		}

		private unsafe void GetArrangeShowSetting(out int delayFrame, out int intervalFrame)
		{
			int num = 1;
			YIUIMultipleElementAnimEvent yIUIMultipleElementAnimEvent = default;
			YIUIMultipleElementAnimEventSetting yIUIMultipleElementAnimEventSetting = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((YIUISerializedDictionary<UIAnimationAdapter.UIAnimEvent, YIUIMultipleElementAnimEventSetting>)(yIUIMultipleElementAnimEvent.MultipleElementAnimEventSetting)).TryGetValue((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0))), out yIUIMultipleElementAnimEventSetting))
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					delayFrame = yIUIMultipleElementAnimEventSetting.DelayFrame;
					intervalFrame = yIUIMultipleElementAnimEventSetting.IntervalFrame;
					return;
				}
				delayFrame = ExprUtility.Multiply((-1691519837), (0));
				intervalFrame = 0;
				yIUIMultipleElementAnimEvent = ((UnityEngine.Component)(((YIUILoopScroll<DaySettlementArrangeItemData, DaySettlementArrangeItem>)(_arrangeScroll)).GetScrollRect())).GetComponent<YIUIMultipleElementAnimEvent>();
				if ((UnityEngine.Object)(yIUIMultipleElementAnimEvent) == (UnityEngine.Object)(null))
				{
					return;
				}
				num = 0;
			}
		}

		private RectTransform GetArrangeViewRect()
		{
			int num = 0;
			UnityEngine.UI.YIUILoopScrollRect.LoopScrollRect loopScrollRect = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(loopScrollRect)).viewport;
				case 1:
					return ((UnityEngine.Component)(loopScrollRect)).transform as RectTransform;
				}
				loopScrollRect = ((YIUILoopScroll<DaySettlementArrangeItemData, DaySettlementArrangeItem>)(_arrangeScroll)).GetScrollRect();
				num = ((UnityEngine.Object)(((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(loopScrollRect)).viewport) != (UnityEngine.Object)(null) ? 2 : 1);
			}
		}

		private void GetArrangeItemRangeInView(DaySettlementArrangeItem item, RectTransform viewRect, out float minY, out float maxY)
		{
			int num2 = default;
						goto __obf_state_995_default;
			__obf_state_995_0:
				{
					float y = ((Transform)(viewRect)).InverseTransformPoint((ArrangeCorners[num2])).y;
					minY = Mathf.Min((minY), (y));
					maxY = Mathf.Max((maxY), (y));
					num2 = ExprUtility.Add((num2), (1));
					goto IL_007f;
				}
			__obf_state_995_default:
				((RectTransform)(item.OwnerRectTransform)).GetWorldCorners((ArrangeCorners));
				minY = 198212703;
				maxY = -1069793968;
				num2 = 0;
				goto IL_007f;
			__obf_state_995_1:
				{
					if (num2 < ArrangeCorners.Length)
					{
						goto __obf_state_995_0;
					}
					return;
				}
			IL_007f:
				goto __obf_state_995_1;


		}

		private float GetArrangeItemHeight(EDaySettlementArrange type)
		{
			int num = 1;
			DaySettlementArrangeItem daySettlementArrangeItem = default;
			while (true)
			{
				switch (num)
				{
				default:
					daySettlementArrangeItem = ((YIUILoopScroll<DaySettlementArrangeItemData, DaySettlementArrangeItem>)(_arrangeScroll)).GetItemByIndex((((YIUILoopScroll<DaySettlementArrangeItemData, DaySettlementArrangeItem>)(_arrangeScroll)).ItemStart), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					if (daySettlementArrangeItem == null)
					{
						return 1913848805;
					}
					break;
				case 0:
					return ((DaySettlementArrangeItem)(daySettlementArrangeItem)).GetNodeHeight((EDaySettlementArrange)((int)type));
				}
				num = 0;
			}
		}

		private void ConstructorArrangeData()
		{
			int num = 8;
			while (true)
			{
				switch (num)
				{
				case 9:
					_arrangeData = new List<DaySettlementArrangeItemData>();
					if (data.liveId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0130;
				case 6:
					_arrangeData.Add(new DaySettlementArrangeItemData
					{
						type = (EDaySettlementArrange)3,
						scheduleId = data.dateId
					});
					goto IL_00c1;
				case 1:
					_arrangeData.Add(new DaySettlementArrangeItemData
					{
						type = (EDaySettlementArrange)(0),
						scheduleId = data.liveId,
						greatSuccess = data.liveGreatSuccess
					});
					goto IL_0130;
				case 2:
					if (data.dateId != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00c1;
				case 4:
					_arrangeData.Add(new DaySettlementArrangeItemData
					{
						type = (EDaySettlementArrange)2,
						scheduleId = data.restId
					});
					goto IL_003f;
				default:
					if (data != null)
					{
						num = 9;
						continue;
					}
					return;
				case 5:
					if (data.restId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_003f;
				case 7:
					if (data.trainingId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00b4;
				case 3:
					_arrangeData.Add(new DaySettlementArrangeItemData
					{
						type = (EDaySettlementArrange)(1),
						scheduleId = data.trainingId,
						greatSuccess = data.trainingGreatSuccess
					});
					goto IL_00b4;
				case 0:
					if (data.NewSkills != null)
					{
						num = 10;
						continue;
					}
					break;
				case 10:
					{
						List<CNumericSkill>.Enumerator enumerator = data.NewSkills.GetEnumerator();
						try
						{
							while (true)
							{
								IL_029a:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_023f;
										}
										num = 1;
										continue;
									}
									CNumericSkill current = enumerator.Current;
									_arrangeData.Add(new DaySettlementArrangeItemData
									{
										type = (EDaySettlementArrange)5,
										skillData = current,
										willpower = data.willpower
									});
									goto IL_029a;
									continue;
									end_IL_023f:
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
						break;
					}
					IL_00b4:
					num = 5;
					continue;
					IL_00c1:
					num = 0;
					continue;
					IL_003f:
					num = 2;
					continue;
					IL_0130:
					num = 7;
					continue;
				}
				break;
			}
			num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (data.NewStatuses != null)
					{
						break;
					}
					return;
				case 1:
				{
					List<CultivationCharacterStatusData>.Enumerator enumerator2 = data.NewStatuses.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (enumerator2.MoveNext())
									{
										num = 1;
										continue;
									}
									return;
								}
								break;
							}
							CultivationCharacterStatusData current2 = enumerator2.Current;
							_arrangeData.Add(new DaySettlementArrangeItemData
							{
								type = (EDaySettlementArrange)(4),
								statusData = current2
							});
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
				num = 1;
			}
		}

		private void ArrangeItemRenderer(int index, DaySettlementArrangeItemData arrangeData, DaySettlementArrangeItem item, bool select)
		{
						goto __obf_state_996_default;
			__obf_state_996_3:
				if (((HashSet<DaySettlementArrangeItem>)(_arrangeHiddenItems)).Contains((DaySettlementArrangeItem)(item)))
				{
					goto __obf_state_996_2;
				}
				return;
			__obf_state_996_default:
				((DaySettlementArrangeItem)(item)).UpdateData((DaySettlementArrangeItemData)(arrangeData));
				if (_arrangeEntranceActive)
				{
					goto __obf_state_996_1;
				}
				goto IL_0022;
			__obf_state_996_4:
				((UIAnimationAdapter)(((DaySettlementArrangeItemBase)(item)).u_ComDaySettlementArrangeItemUIAnimationAdapter)).SampleInitHide();
				((HashSet<DaySettlementArrangeItem>)(_arrangeHiddenItems)).Add((DaySettlementArrangeItem)(item));
				return;
			__obf_state_996_2:
				((ETTask)(((DaySettlementItem)(this)).PlayArrangeItemShow((index), (DaySettlementArrangeItem)(item), (0)))).Coroutine();
				return;
			__obf_state_996_1:
				{
					if (!((HashSet<int>)(_arrangeShownIndexes)).Contains((index)))
					{
						goto __obf_state_996_4;
					}
					goto IL_0022;
				}
			IL_0022:
				goto __obf_state_996_3;


		}

		public ETTask WaitEntranceAsync()
		{
						goto __obf_state_997_default;
			__obf_state_997_1:
				return ETTask.CompletedTask;
			__obf_state_997_default:
				if (_entranceTask != null)
				{
					goto __obf_state_997_0;
				}
				goto IL_001e;
			__obf_state_997_0:
				if (!((ETTask)(_entranceTask)).IsCompleted)
				{
					goto __obf_state_997_3;
				}
				goto IL_001e;
			__obf_state_997_3:
				{
					return _entranceTask;
				}
			IL_001e:
				goto __obf_state_997_1;


		}

		public void Show(int idx)
		{
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30087), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
			((CanvasGroup)(((DaySettlementItemBase)(this)).u_ComDaySettlementItemCanvasGroup)).alpha = (1913848805);
			float num = ExprUtility.Multiply((idx), (animTime)) * animRate;
			((DaySettlementItem)(this)).CompleteEntranceTask();
			_entranceTask = ETTask.Create((((byte)(0))) != 0);
			Timing.RunCoroutine((IEnumerator<float>)(((DaySettlementItem)(this)).Wait((num))), (GameObject)(OwnerGameObject));
		}

		[IteratorStateMachine(typeof(<Wait>d__42))]
		private IEnumerator<float> Wait(float time)
		{
			return new <Wait>d__42(ExprUtility.Multiply((-1691519837), (0)))
			{
				<>4__this = this,
				time = time
			};
		}

		public void Hide()
		{
			((ETTask)(((UIAnimationAdapter)(((DaySettlementItemBase)(this)).u_ComDaySettlementItemUIAnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(1), (ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
		}

		public void OnRelease()
		{
			Timing.KillCoroutines((GameObject)(OwnerGameObject));
			((CanvasGroup)(((DaySettlementItemBase)(this)).u_ComDaySettlementItemCanvasGroup)).alpha = (1908845755);
			((DaySettlementItem)(this)).StopArrangeEntrance();
		}
	}
}
