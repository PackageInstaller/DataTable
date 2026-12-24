namespace VGame.YIUI.MyIdolReceiveSuppportLatter
{
	[PanelEvent]
	public sealed class MyIdolReceiveSuppportLatterPanel : MyIdolReceiveSuppportLatterPanelBase, IYIUIOpen<StreamerGetLetterResult>, IYIUIOpen
	{
		private struct FlyingItem
		{
			public MyIdolSupportLetterItem Item;

			public RectTransform Rect;

			public int TrackIdx;

			public float PlaceTime;

			public float StartX;
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<SupportLetterData> <>9__18_0;

			internal int <OnOpen>b__18_0(SupportLetterData a, SupportLetterData b)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return b.Num.CompareTo(a.Num);
					case 0:
						return a.ID.CompareTo(b.ID);
					}
					num = ((a.Num != b.Num) ? 2 : 0);
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <DanmakuCoroutine>d__20 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public List<SupportLetterData> letters;

			public MyIdolReceiveSuppportLatterPanel <>4__this;

			public CancellationToken token;

			private int <totalCount>5__2;

			private float <startX>5__3;

			private float <endX>5__4;

			private float <safeDistance>5__5;

			private int <i>5__6;

			private int <trackIdx>5__7;

			private TaskAwaiter <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MyIdolReceiveSuppportLatterPanel myIdolReceiveSuppportLatterPanel = <>4__this;
				try
				{
					int num2 = num switch
					{
						1 => 4, 
						0 => 18, 
						2 => 16, 
						_ => 5, 
					};
					TaskAwaiter taskAwaiter = default;
					MyIdolSupportLetterItem myIdolSupportLetterItem = default;
					while (true)
					{
						switch (num2)
						{
						case 16:
							taskAwaiter = <>u__1;
							<>u__1 = default;
							num = (<>1__state = -1);
							goto IL_0130;
						default:
						{
							<totalCount>5__2 = letters.Count;
							float num4 = myIdolReceiveSuppportLatterPanel._itemWidth / -1492999995;
							float num5 = myIdolReceiveSuppportLatterPanel._panelWidth / -1492999995;
							<startX>5__3 = num5 + num4;
							myIdolReceiveSuppportLatterPanel._endX = 0f - (num5 + num4);
							<endX>5__4 = myIdolReceiveSuppportLatterPanel._endX;
							<safeDistance>5__5 = myIdolReceiveSuppportLatterPanel._itemWidth;
							<i>5__6 = 0;
							goto IL_05e1;
						}
						case 4:
							taskAwaiter = <>u__1;
							<>u__1 = default;
							num = (<>1__state = -1);
							goto IL_04e7;
						case 11:
							if (<trackIdx>5__7 >= 0)
							{
								num2 = 19;
								continue;
							}
							goto IL_05c9;
						case 8:
							taskAwaiter = System.Threading.Tasks.Task.Delay(16, token).GetAwaiter();
							if (!taskAwaiter.IsCompleted)
							{
								num2 = 20;
								continue;
							}
							goto IL_063a;
						case 9:
							if (token.IsCancellationRequested)
							{
								goto IL_01f6;
							}
							num2 = 15;
							continue;
						case 12:
							if (token.IsCancellationRequested)
							{
								goto IL_0202;
							}
							num2 = 17;
							continue;
						case 14:
							token.ThrowIfCancellationRequested();
							((MyIdolReceiveSuppportLatterPanel)(myIdolReceiveSuppportLatterPanel)).CleanFinishedItems();
							<trackIdx>5__7 = -1;
							goto IL_02aa;
						case 17:
							<trackIdx>5__7 = ((MyIdolReceiveSuppportLatterPanel)(myIdolReceiveSuppportLatterPanel)).SelectAvailableTrack((<startX>5__3), (<safeDistance>5__5));
							if (<trackIdx>5__7 < 0)
							{
								num2 = 8;
								continue;
							}
							goto IL_02aa;
						case 15:
							((MyIdolReceiveSuppportLatterPanel)(myIdolReceiveSuppportLatterPanel)).CleanFinishedItems();
							taskAwaiter = System.Threading.Tasks.Task.Delay(16, token).GetAwaiter();
							if (!taskAwaiter.IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_0130;
						case 3:
							taskAwaiter = System.Threading.Tasks.Task.Delay(80, token).GetAwaiter();
							if (!taskAwaiter.IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_04e7;
						case 19:
							myIdolSupportLetterItem = ((MyIdolReceiveSuppportLatterPanel)(myIdolReceiveSuppportLatterPanel)).GetItemFromPool((<trackIdx>5__7));
							if (myIdolSupportLetterItem != null)
							{
								num2 = 13;
								continue;
							}
							goto IL_0312;
						case 6:
							num = (<>1__state = 2);
							<>u__1 = taskAwaiter;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref taskAwaiter, ref this);
							return;
						case 13:
						{
							RectTransform ownerRectTransform = myIdolSupportLetterItem.OwnerRectTransform;
							((Transform)(((GameObject)(myIdolSupportLetterItem.OwnerGameObject)).transform)).SetParent((Transform)(myIdolReceiveSuppportLatterPanel._tracks[<trackIdx>5__7]), (((byte)(1))) != 0);
							((GameObject)(myIdolSupportLetterItem.OwnerGameObject)).SetActive((((byte)(1))) != 0);
							((MyIdolSupportLetterItem)(myIdolSupportLetterItem)).SetSupportLetterData((SupportLetterData)(letters[<i>5__6]), (<i>5__6));
							((Transform)(ownerRectTransform)).localPosition = (new Vector3(<startX>5__3, 1913848805, 1913848805));
							FlyingItem item = new FlyingItem
							{
								Item = myIdolSupportLetterItem,
								Rect = ownerRectTransform,
								TrackIdx = <trackIdx>5__7,
								PlaceTime = Time.realtimeSinceStartup,
								StartX = <startX>5__3
							};
							myIdolReceiveSuppportLatterPanel._trackItems[<trackIdx>5__7].Add(item);
							((TweenerCore<Vector3, Vector3, VectorOptions>)(((Transform)(ownerRectTransform)).DOLocalMove((new Vector3(<endX>5__4, 1913848805, 1913848805)), (-1492999995), (((byte)(0))) != 0))).SetEase((Ease)(ExprUtility.Xor((-2097817526), (-2097817525))));
							if (<i>5__6 < 3)
							{
								num2 = 3;
								continue;
							}
							goto IL_0312;
						}
						case 0:
							if (<trackIdx>5__7 < 0)
							{
								num2 = 12;
								continue;
							}
							goto IL_0202;
						case 20:
							num = (<>1__state = 0);
							<>u__1 = taskAwaiter;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref taskAwaiter, ref this);
							return;
						case 21:
						{
							int num3 = <i>5__6;
							<i>5__6 = num3 + ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_05e1;
						}
						case 7:
							if (<i>5__6 >= <totalCount>5__2)
							{
								goto IL_05c9;
							}
							num2 = 14;
							continue;
						case 1:
							num = (<>1__state = 1);
							<>u__1 = taskAwaiter;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref taskAwaiter, ref this);
							return;
						case 18:
							taskAwaiter = <>u__1;
							<>u__1 = default;
							num = (<>1__state = -1);
							goto IL_063a;
						case 2:
							if (!((MyIdolReceiveSuppportLatterPanel)(myIdolReceiveSuppportLatterPanel)).AllItemsFinished())
							{
								num2 = 9;
								continue;
							}
							goto IL_01f6;
						case 10:
							{
								((MyIdolReceiveSuppportLatterPanel)(myIdolReceiveSuppportLatterPanel)).OnAllDanmakuComplete();
								break;
							}
							IL_063a:
							taskAwaiter.GetResult();
							goto IL_02aa;
							IL_02aa:
							num2 = 0;
							continue;
							IL_05c9:
							num2 = 2;
							continue;
							IL_04e7:
							taskAwaiter.GetResult();
							goto IL_0312;
							IL_0312:
							num2 = 21;
							continue;
							IL_0202:
							num2 = 11;
							continue;
							IL_05e1:
							num2 = 7;
							continue;
							IL_01f6:
							num2 = 10;
							continue;
							IL_0130:
							taskAwaiter.GetResult();
							goto IL_05c9;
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
		private struct <OnOpen>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public StreamerGetLetterResult result;

			public MyIdolReceiveSuppportLatterPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MyIdolReceiveSuppportLatterPanel myIdolReceiveSuppportLatterPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 10 : 5);
					ETTask eTTask = default;
					List<SupportLetterData> list = default;
					List<SupportLetterData> list3 = default;
					Comparison<SupportLetterData> comparison2 = default;
					while (true)
					{
						List<SupportLetterData> list2;
						Comparison<SupportLetterData> comparison;
						switch (num2)
						{
						case 9:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							num2 = ((num == (1)) ? 1 : 12);
							continue;
						case 2:
						{
							((ETTask)(eTTask)).GetResult();
							List<SupportLetterData> letters = result.Letters;
							if (letters == null)
							{
								list = letters;
								num2 = 4;
							}
							else
							{
								list = letters;
								num2 = 7;
							}
							continue;
						}
						case 4:
							num2 = 0;
							continue;
						case 11:
							list3.Sort(comparison2);
							goto case 4;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ce;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01b6;
						case 8:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							list2 = list3;
							comparison = (<>c.<>9__18_0 = (SupportLetterData a, SupportLetterData b) =>
							{
								int num3 = 1;
								while (true)
								{
									switch (num3)
									{
									case 2:
										return b.Num.CompareTo(a.Num);
									default:
										num3 = ((a.Num != b.Num) ? 2 : 0);
										break;
									case 0:
										return a.ID.CompareTo(b.ID);
									}
								}
							});
							goto IL_02b3;
						case 12:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_01b6;
						case 7:
							list2 = list;
							comparison = <>c.<>9__18_0;
							if (comparison == null)
							{
								comparison2 = comparison;
								list3 = list2;
								num2 = 3;
								continue;
							}
							goto IL_02b3;
						case 0:
							myIdolReceiveSuppportLatterPanel._getLetterResult = result;
							eTTask = ((ETTask)(((UIAnimationAdapter)(((MyIdolReceiveSuppportLatterPanelBase)(myIdolReceiveSuppportLatterPanel)).u_ComUIAnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_00ce;
						case 6:
							{
								((ETTask)(eTTask)).GetResult();
								((MyIdolReceiveSuppportLatterPanel)(myIdolReceiveSuppportLatterPanel)).StartDanmaku((result));
								flag = (byte)(1) != 0;
								break;
							}
							IL_02b3:
							comparison2 = comparison;
							list3 = list2;
							num2 = 11;
							continue;
							IL_01b6:
							num2 = 2;
							continue;
							IL_00ce:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		private StreamerGetLetterResult _getLetterResult;

		private const float DANMAKU_FLY_DURATION = 2f;

		private const float STAGGER_DELAY = 0.08f;

		private const float WAVE_POLL_INTERVAL = 0.016f;

		private float _itemWidth;

		private const int TRACK_COUNT = 4;

		private RectTransform[] _tracks = new RectTransform[4];

		private Stack<MyIdolSupportLetterItem> _itemPool = new Stack<MyIdolSupportLetterItem>();

		private CancellationTokenSource _cts;

		private float _panelWidth;

		private float _endX;

		private List<FlyingItem>[] _trackItems = new List<FlyingItem>[4];

		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
			((MyIdolReceiveSuppportLatterPanel)(this)).StopDanmaku();
		}

		protected override void OnDestroy()
		{
			((MyIdolReceiveSuppportLatterPanel)(this)).ClearAllItems();
		}

		protected override void OnOpenTweenStart()
		{
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30192), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
			((BasePanel)(this)).OnOpenTweenStart();
		}

		[AsyncStateMachine(typeof(<OnOpen>d__18))]
		public unsafe ETTask<bool> OnOpen(StreamerGetLetterResult result)
		{
			<OnOpen>d__18 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.result = result;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private unsafe void StartDanmaku(StreamerGetLetterResult result)
		{
			int num = 13;
			int num3 = default;
			MyIdolSupportLetterItem myIdolSupportLetterItem = default;
			int num2 = default;
			List<SupportLetterData> letters = default;
			while (true)
			{
				Rect rect;
				switch (num)
				{
				case 3:
					num = ((num3 >= 4) ? 0 : 6);
					break;
				case 9:
					((MyIdolReceiveSuppportLatterPanel)(this)).OnAllDanmakuComplete();
					return;
				case 15:
					rect = ((RectTransform)(myIdolSupportLetterItem.OwnerRectTransform)).rect;
					_itemWidth = ((Rect*)((nint)(&rect)))->width;
					if (_itemWidth <= 1913848805)
					{
						num = 18;
						break;
					}
					goto IL_00d1;
				case 16:
					UnityEngine.Debug.Log(($"[Danmaku] panelWidth={_panelWidth}, sizeDelta={((RectTransform)(((MyIdolReceiveSuppportLatterPanelBase)(this)).u_ComLatterList_NewRectTransform)).sizeDelta}"));
					myIdolSupportLetterItem = YIUIFactory.Instantiate<MyIdolSupportLetterItem>((RectTransform)(_tracks[ExprUtility.Multiply((-1691519837), (0))]));
					if (myIdolSupportLetterItem != null)
					{
						num = 12;
						break;
					}
					goto IL_0087;
				case 4:
					_itemWidth = -2114943062;
					goto IL_030f;
				case 0:
					rect = ((RectTransform)(((MyIdolReceiveSuppportLatterPanelBase)(this)).u_ComLatterList_NewRectTransform)).rect;
					_panelWidth = ((Rect*)((nint)(&rect)))->width;
					if (_panelWidth <= 1913848805)
					{
						num = 14;
						break;
					}
					goto IL_0384;
				case 6:
					_tracks[num3] = ((Transform)(((MyIdolReceiveSuppportLatterPanelBase)(this)).u_ComLatterList_NewRectTransform)).GetChild((num3)) as RectTransform;
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_02a8;
				case 1:
					num2 = 0;
					goto IL_007e;
				case 18:
					_itemWidth = ((RectTransform)(myIdolSupportLetterItem.OwnerRectTransform)).sizeDelta.x;
					goto IL_00d1;
				case 2:
					if (_itemWidth <= 1913848805)
					{
						num = 4;
						break;
					}
					goto IL_030f;
				case 12:
					if ((UnityEngine.Object)(myIdolSupportLetterItem.OwnerRectTransform) != (UnityEngine.Object)(null))
					{
						num = 15;
						break;
					}
					goto IL_0087;
				case 14:
					_panelWidth = ((RectTransform)(((MyIdolReceiveSuppportLatterPanelBase)(this)).u_ComLatterList_NewRectTransform)).sizeDelta.x;
					goto IL_0384;
				case 11:
					_trackItems[num2] = new List<FlyingItem>();
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_007e;
				default:
					num3 = 0;
					goto IL_02a8;
				case 10:
					letters = result.Letters;
					if (letters != null)
					{
						num = 5;
						break;
					}
					goto IL_02f7;
				case 8:
					num = ((num2 >= 4) ? 10 : 11);
					break;
				case 5:
					if (letters.Count != 0)
					{
						num = 7;
						break;
					}
					goto IL_02f7;
				case 17:
					UnityEngine.Object.Destroy((UnityEngine.Object)(myIdolSupportLetterItem.OwnerGameObject));
					goto IL_0087;
				case 7:
					{
						_cts = new CancellationTokenSource();
						((ETTask)(((MyIdolReceiveSuppportLatterPanel)(this)).DanmakuCoroutine((List<SupportLetterData>)(letters), (_cts.Token)))).Coroutine();
						return;
					}
					IL_030f:
					num = 1;
					break;
					IL_0087:
					num = 2;
					break;
					IL_02f7:
					num = 9;
					break;
					IL_007e:
					num = 8;
					break;
					IL_02a8:
					num = 3;
					break;
					IL_00d1:
					num = 17;
					break;
					IL_0384:
					num = 16;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<DanmakuCoroutine>d__20))]
		private unsafe ETTask DanmakuCoroutine(List<SupportLetterData> letters, CancellationToken token)
		{
			<DanmakuCoroutine>d__20 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.letters = letters;
			obj.token = token;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private int SelectAvailableTrack(float startX, float safeDistance)
		{
			List<FlyingItem> list = default;
			int num4 = default;
			float num2 = default;
			float num3 = default;
						goto __obf_state_508_default;
			__obf_state_508_0:
				list = _trackItems[num4];
				if (list.Count == 0)
				{
					return num4;
				}
				goto __obf_state_508_1;
			__obf_state_508_2:
				num4 += 1;
				goto IL_003d;
			__obf_state_508_4:
				if (num4 < 4)
				{
					goto __obf_state_508_0;
				}
				return -1;
			__obf_state_508_1:
				{
					FlyingItem flyingItem = list[list.Count - (1)];
					float num5 = num2 - flyingItem.PlaceTime;
					if (!(ExprUtility.Add((flyingItem.StartX - num3 * num5), (ExprUtility.Divide((_itemWidth), (-1492999995)))) <= startX - safeDistance))
					{
						goto __obf_state_508_2;
					}
					return num4;
				}
			__obf_state_508_default:
				{
					num2 = Time.realtimeSinceStartup;
					num3 = ExprUtility.Divide((startX - _endX), (-1492999995));
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_003d;
				}
			IL_003d:
				goto __obf_state_508_4;


		}

		private void CleanFinishedItems()
		{
			int num = 3;
			int num3 = default;
			float num4 = default;
			FlyingItem flyingItem = default;
			float num5 = default;
			List<FlyingItem> list = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num3 += 1;
					break;
				case 1:
				{
					float num6 = num4 - flyingItem.PlaceTime;
					if (ExprUtility.Subtract((flyingItem.StartX), (num5 * num6)) <= _endX)
					{
						num = 6;
						continue;
					}
					goto IL_00a3;
				}
				case 0:
					flyingItem = list[num2];
					if (flyingItem.Item != null)
					{
						num = 8;
						continue;
					}
					goto IL_019f;
				case 8:
					if ((UnityEngine.Object)(flyingItem.Rect) == (UnityEngine.Object)(null))
					{
						goto IL_019f;
					}
					num = 1;
					continue;
				case 10:
					num = ((num2 >= 0) ? 0 : 5);
					continue;
				case 7:
					if (num3 >= ExprUtility.Add((2018297415), (-2018297411)))
					{
						return;
					}
					num = 2;
					continue;
				default:
					num4 = Time.realtimeSinceStartup;
					num5 = (_panelWidth / -1492999995 + _itemWidth / -1492999995 - _endX) / -1492999995;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 4:
					list.RemoveAt(num2);
					goto IL_00a3;
				case 2:
					list = _trackItems[num3];
					num2 = list.Count - ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0187;
				case 6:
					((MyIdolReceiveSuppportLatterPanel)(this)).RecycleItem((MyIdolSupportLetterItem)(flyingItem.Item));
					list.RemoveAt(num2);
					goto IL_00a3;
				case 9:
					{
						num2 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
						goto IL_0187;
					}
					IL_0187:
					num = 10;
					continue;
					IL_00a3:
					num = 9;
					continue;
					IL_019f:
					num = 4;
					continue;
				}
				num = 7;
			}
		}

		private bool AllItemsFinished()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					goto IL_008c;
				case 4:
					return (byte)(0) != 0;
				case 0:
					num = ((_trackItems[num2].Count > 0) ? 4 : 2);
					break;
				case 1:
					num = ((num2 < 4) ? 0 : 3);
					break;
				case 2:
					num2 += 1;
					goto IL_008c;
				case 3:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_008c:
					num = 1;
					break;
				}
			}
		}

		private MyIdolSupportLetterItem GetItemFromPool(int trackIdx)
		{
			int num = 1;
			while (true)
			{
				MyIdolSupportLetterItem myIdolSupportLetterItem;
				switch (num)
				{
				case 0:
					myIdolSupportLetterItem = YIUIFactory.Instantiate<MyIdolSupportLetterItem>((RectTransform)(_tracks[trackIdx]));
					goto IL_0049;
				case 3:
					myIdolSupportLetterItem = _itemPool.Pop();
					goto IL_0049;
				case 2:
					UnityEngine.Debug.LogError(("[MyIdolReceiveSuppportLatterPanel] 创建 item 失败"));
					return null;
				default:
					{
						num = ((_itemPool.Count <= ExprUtility.Multiply((-1691519837), (0))) ? 0 : 3);
						break;
					}
					IL_0049:
					if (myIdolSupportLetterItem == null)
					{
						num = 2;
						break;
					}
					return myIdolSupportLetterItem;
				}
			}
		}

		private void RecycleItem(MyIdolSupportLetterItem item)
		{
			if (item == null)
			{
				return;
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(item.OwnerGameObject) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					DOTween.Kill((item.OwnerRectTransform), (((byte)(0))) != 0);
					((MyIdolSupportLetterItem)(item)).ResetState();
					((Transform)(((GameObject)(item.OwnerGameObject)).transform)).SetParent((Transform)(((MyIdolReceiveSuppportLatterPanelBase)(this)).u_ComItemPoolRectTransform), (((byte)(0))) != 0);
					((Transform)(((GameObject)(item.OwnerGameObject)).transform)).localPosition = (Vector3.zero);
					((GameObject)(item.OwnerGameObject)).SetActive((((byte)(0))) != 0);
					_itemPool.Push(item);
					return;
				}
				num = 0;
			}
		}

		private void StopDanmaku()
		{
			int num = 2;
			MyIdolSupportLetterItem current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (_cts != null)
					{
						num = 0;
						break;
					}
					goto IL_002c;
				case 0:
					_cts.Cancel();
					_cts.Dispose();
					_cts = null;
					goto IL_002c;
				case 1:
					{
						Stack<MyIdolSupportLetterItem>.Enumerator enumerator = _itemPool.GetEnumerator();
						try
						{
							while (true)
							{
								num = 1;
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
									case 1:
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										return;
									case 0:
										DOTween.Kill((((UnityEngine.Component)(current.OwnerRectTransform)).GetComponent<RectTransform>()), (((byte)(0))) != 0);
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
					IL_002c:
					num = 1;
					break;
				}
			}
		}

		private void ClearAllItems()
		{
			MyIdolSupportLetterItem myIdolSupportLetterItem = default;
						goto __obf_state_509_default;
			__obf_state_509_2:
				UnityEngine.Object.Destroy((UnityEngine.Object)(myIdolSupportLetterItem.OwnerGameObject));
				goto IL_0056;
			__obf_state_509_default:
				((MyIdolReceiveSuppportLatterPanel)(this)).StopDanmaku();
				goto IL_0056;
			__obf_state_509_1:
				myIdolSupportLetterItem = _itemPool.Pop();
				if (myIdolSupportLetterItem != null)
				{
					goto __obf_state_509_2;
				}
				goto IL_0056;
			__obf_state_509_3:
				{
					if (_itemPool.Count <= 0)
					{
						return;
					}
					goto __obf_state_509_1;
				}
			IL_0056:
				goto __obf_state_509_3;


		}

		private void OnAllDanmakuComplete()
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<MyIdolMessagePanel, List<SupportLetterData>>((List<SupportLetterData>)(_getLetterResult.Letters), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
			((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
		}
	}
}
