namespace VGame.YIUI.ReflectionCardBagSelect
{
	public sealed class Item_SelectCard : Item_SelectCardBase
	{
		private class LongPressInfo
		{
			public bool IsPressing { get; set; }

			public float PressStartTime { get; set; }

			public bool IsLongPress { get; set; }

			public ReflectionBagCardData ChessInfo { get; set; }

			public RectTransform CardRect { get; set; }

			public Item_Excard_6 Excard { get; set; }

			public Vector2 PressStartPos { get; set; }
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass28_0
		{
			public Item_SelectCard <>4__this;

			public Item_ExpCard_5 cardItem;

			internal void <BindLongPressEvent>b__0(BaseEventData data)
			{
				PointerEventData pointerEventData = default;
				LongPressInfo value = default;
								goto __obf_state_292_default;
				__obf_state_292_2:
					pointerEventData = data as PointerEventData;
					if (pointerEventData != null)
					{
						goto __obf_state_292_3;
					}
					return;
				__obf_state_292_1:
					((Item_SelectCard.LongPressInfo)(value)).IsPressing = (((byte)(0))) != 0;
					return;
				__obf_state_292_3:
					if (Vector2.Distance((((PointerEventData)(pointerEventData)).position), (((Item_SelectCard.LongPressInfo)(value)).PressStartPos)) > 479382049)
					{
						goto __obf_state_292_1;
					}
					return;
				__obf_state_292_default:
					if (<>4__this._longPressInfos.TryGetValue(cardItem, out value))
					{
						goto __obf_state_292_4;
					}
					return;
				__obf_state_292_4:
					if (((Item_SelectCard.LongPressInfo)(value)).IsPressing)
					{
						goto __obf_state_292_2;
					}
					return;


			}

			internal void <BindLongPressEvent>b__1(BaseEventData data)
			{
				PointerEventData pointerEventData = data as PointerEventData;
				((Item_SelectCard)(<>4__this)).OnCardLongPressDown((Item_ExpCard_5)(cardItem), (PointerEventData)(pointerEventData));
			}

			internal void <BindLongPressEvent>b__2(BaseEventData data)
			{
				((Item_SelectCard)(<>4__this)).OnCardLongPressUp((Item_ExpCard_5)(cardItem));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass31_0
		{
			public LongPressInfo longPressInfo;

			public float start;

			internal bool <CheckLongPress>b__0()
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ((!(Time.unscaledTime - start >= -1116974225)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					case 0:
						return (byte)(1) != 0;
					}
					num = (((Item_SelectCard.LongPressInfo)(longPressInfo)).IsPressing ? 2 : 0);
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CheckLongPress>d__31 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LongPressInfo longPressInfo;

			private <>c__DisplayClass31_0 <>8__1;

			public Item_SelectCard <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_SelectCard item_SelectCard = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 7 : 5);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							((ETTask)(eTTask)).GetResult();
							if (((Item_SelectCard.LongPressInfo)(<>8__1.longPressInfo)).IsPressing)
							{
								num2 = 0;
								break;
							}
							goto IL_00d2;
						case 4:
							((Item_SelectCard)(item_SelectCard)).OnCardPressDown((Item_Excard_6)(((Item_SelectCard.LongPressInfo)(<>8__1.longPressInfo)).Excard));
							goto end_IL_0037;
						case 8:
							if (!((Item_SelectCard.LongPressInfo)(<>8__1.longPressInfo)).IsLongPress)
							{
								num2 = 4;
								break;
							}
							goto end_IL_0037;
						case 3:
							if (!((Item_SelectCard.LongPressInfo)(<>8__1.longPressInfo)).IsPressing)
							{
								num2 = 8;
								break;
							}
							goto end_IL_0037;
						case 0:
							if (Time.unscaledTime - <>8__1.start >= -1116974225)
							{
								num2 = 2;
								break;
							}
							goto IL_00d2;
						case 2:
							((Item_SelectCard.LongPressInfo)(<>8__1.longPressInfo)).IsLongPress = (((byte)(1))) != 0;
							((Item_SelectCard.LongPressInfo)(<>8__1.longPressInfo)).IsPressing = (((byte)(0))) != 0;
							((Item_SelectCard)(item_SelectCard)).OnCardItemLongPress((ReflectionBagCardData)(((Item_SelectCard.LongPressInfo)(<>8__1.longPressInfo)).ChessInfo), (RectTransform)(((Item_SelectCard.LongPressInfo)(<>8__1.longPressInfo)).CardRect));
							goto end_IL_0037;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01b9;
						default:
							<>8__1 = new <>c__DisplayClass31_0();
							<>8__1.longPressInfo = longPressInfo;
							<>8__1.start = ((Item_SelectCard.LongPressInfo)(<>8__1.longPressInfo)).PressStartTime;
							eTTask = ((ETTask)(ETTaskWaitUntil.WaitUntil((Func<bool>)((Func<bool>)(() =>
							{
								int num3 = 1;
								while (true)
								{
									switch (num3)
									{
									case 2:
										return ((!(Time.unscaledTime - <>8__1.start >= -1116974225)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
									default:
										num3 = (((Item_SelectCard.LongPressInfo)(<>8__1.longPressInfo)).IsPressing ? 2 : 0);
										break;
									case 0:
										return (byte)(1) != 0;
									}
								}
							})), (ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								break;
							}
							goto IL_01b9;
						case 6:
							{
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							}
							IL_00d2:
							num2 = 3;
							break;
							IL_01b9:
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
					<>8__1 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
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

		private List<ReflectionBagCardData> originChessInfoList;

		private Action<int, Item_Excard_6> _onClickAction;

		private Action<int, string> _onNameChangedAction;

		private Action<ReflectionBagCardData, RectTransform> _onCardClickAction;

		private List<RectTransform> expendMemoryCardRect;

		private List<TextMeshProUGUI> expendMemoryCardTxt;

		private Dictionary<Item_ExpCard_5, LongPressInfo> _longPressInfos = new Dictionary<Item_ExpCard_5, LongPressInfo>();

		private const float LongPressThreshold = 0.4f;

		private const float DragCancelDistance = 30f;

		private int m_LastCountDownGuid;

		private double waitAnimTimer = 1585020185;

		public ReflectionBagData ItemData { get; private set; }

		public int BagID { get; private set; }

		protected override void Initialize()
		{
			((Item_SelectCard)(this)).GetExpendMemoryCardRectAndTxt();
		}

		private void OnCountDown(double residueTime, double elapseTime, double totalTime)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (residueTime <= 1124146265)
					{
						break;
					}
					return;
				case 1:
					((GameObject)(OwnerGameObject)).SetActive((((byte)(1))) != 0);
					return;
				}
				num = 1;
			}
		}

		private void GetExpendMemoryCardRectAndTxt()
		{
			expendMemoryCardRect = new List<RectTransform>
			{
				((Item_SelectCardBase)(this)).u_ComPoint_1RectTransform,
				((Item_SelectCardBase)(this)).u_ComPoint_2RectTransform,
				((Item_SelectCardBase)(this)).u_ComPoint_3RectTransform,
				((Item_SelectCardBase)(this)).u_ComPoint_4RectTransform,
				((Item_SelectCardBase)(this)).u_ComPoint_5RectTransform
			};
			expendMemoryCardTxt = new List<TextMeshProUGUI>
			{
				((Item_SelectCardBase)(this)).u_ComTxt_NumTextMeshProUGUI,
				((Item_SelectCardBase)(this)).u_ComTxt_NumTextMeshProUGUI_1,
				((Item_SelectCardBase)(this)).u_ComTxt_NumTextMeshProUGUI_2,
				((Item_SelectCardBase)(this)).u_ComTxt_NumTextMeshProUGUI_3,
				((Item_SelectCardBase)(this)).u_ComTxt_NumTextMeshProUGUI_4
			};
		}

		protected override void Start()
		{
		}

		protected unsafe override void OnEnable()
		{
			CountDownMgr countDownMgr = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					((CountDownMgr)(countDownMgr)).Add(ref m_LastCountDownGuid, (waitAnimTimer), (CountDownMgr.TimerCallback)(new CountDownMgr.TimerCallback(OnCountDown)), (((byte)(0))) != 0);
					return;
				}
				CountDownMgr countDownMgr2 = YIUIFramework.Singleton<CountDownMgr>.Inst;
				if (countDownMgr2 == null)
				{
					countDownMgr = countDownMgr2;
					num = 1;
				}
				else
				{
					countDownMgr = countDownMgr2;
					num = 0;
				}
			}
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		public void InstantiateCardItem(HashSet<int> selectedIds)
		{
			switch (0)
			{
			default:
			{
				Dictionary<Item_ExpCard_5, LongPressInfo>.Enumerator enumerator = _longPressInfos.GetEnumerator();
				int num;
				try
				{
					Item_ExpCard_5 key = default;
					EventTrigger eventTrigger = default;
					while (true)
					{
						IL_008d:
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 1:
								if ((UnityEngine.Object)(key.OwnerGameObject) != (UnityEngine.Object)(null))
								{
									num = 4;
									continue;
								}
								break;
							default:
								key = enumerator.Current.Key;
								if (key != null)
								{
									num = 1;
									continue;
								}
								break;
							case 4:
								eventTrigger = ((GameObject)(key.OwnerGameObject)).GetComponent<EventTrigger>();
								if ((UnityEngine.Object)(eventTrigger) != (UnityEngine.Object)(null))
								{
									num = 2;
									continue;
								}
								break;
							case 0:
								if (enumerator.MoveNext())
								{
									num = 3;
									continue;
								}
								goto end_IL_0032;
							case 2:
								((EventTrigger)(eventTrigger)).triggers.Clear();
								break;
							}
							goto IL_008d;
							continue;
							end_IL_0032:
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
				num = 5;
				int num2 = default;
				Item_Excard_6 item_Excard_ = default;
				int count = default;
								goto __obf_state_293_2;
				__obf_state_293_2:
					{
						ReflectionBagCardData reflectionBagCardData = originChessInfoList[num2];
						((Item_SelectCard)(this)).SetItemData((ReflectionBagCardData)(reflectionBagCardData), (Item_Excard_6)(item_Excard_), (num2), ((((HashSet<int>)(selectedIds)).Contains((reflectionBagCardData.ChessID)) ? ((byte)1) : ((byte)0))) != 0);
						goto IL_0205;
					}
				__obf_state_293_4:
					if (num2 >= count)
					{
						return;
					}
					goto __obf_state_293_8;
				__obf_state_293_6:
					num2 += 1;
					goto IL_0292;
				__obf_state_293_3:
					if (originChessInfoList != null)
					{
						goto __obf_state_293_0;
					}
					goto IL_01b2;
				__obf_state_293_7:
					((GameObject)(((UnityEngine.Component)(expendMemoryCardRect[num2])).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_0205;
				__obf_state_293_8:
					{
						int index = ExprUtility.Subtract((count), (1)) - num2;
						item_Excard_ = ((Item_SelectCardBase)(this)).Item_Excard_6List[index];
						if (item_Excard_ != null)
						{
							goto __obf_state_293_3;
						}
						goto IL_0205;
					}
				__obf_state_293_default:
					_longPressInfos.Clear();
					count = ((Item_SelectCardBase)(this)).Item_Excard_6List.Count;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0292;
				__obf_state_293_1:
					((Item_Excard_6)(item_Excard_)).SetCardState((1));
					if (num2 < expendMemoryCardRect.Count)
					{
						goto __obf_state_293_7;
					}
					goto IL_0205;
				__obf_state_293_0:
					{
						if (num2 < originChessInfoList.Count)
						{
							goto __obf_state_293_2;
						}
						goto IL_01b2;
					}
				IL_0292:
					goto __obf_state_293_4;
				IL_0205:
					goto __obf_state_293_6;
				IL_01b2:
					goto __obf_state_293_1;


			}
			}
		}

		private void SetItemData(ReflectionBagCardData chessInfo, Item_Excard_6 item_Excard_6, int idx, bool selected)
		{
			int num;
			if (chessInfo != null)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_002e;
			IL_002e:
			num = 1;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 1:
					((Item_Excard_6)(item_Excard_6)).SetCardState((1));
					if (idx < expendMemoryCardRect.Count)
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					((GameObject)(((UnityEngine.Component)(expendMemoryCardRect[idx])).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				case 2:
					((Item_Excard_6)(item_Excard_6)).SetCardState((0));
					((Item_Excard_6)(item_Excard_6)).SetSelected(((selected ? ((byte)1) : ((byte)0))) != 0);
					((Item_ExpCard_5)(((Item_Excard_6Base)(item_Excard_6)).u_UIItem_ExpCard_5)).SetData((ReflectionBagCardData)(chessInfo));
					((UIStateBinder)(((Item_ExpCard_5Base)(((Item_Excard_6Base)(item_Excard_6)).u_UIItem_ExpCard_5)).u_ComCardStates)).ApplyState((3));
					if (idx < expendMemoryCardRect.Count)
					{
						num = 5;
						continue;
					}
					goto IL_0174;
				case 0:
					((Item_SelectCard)(this)).BindLongPressEvent((Item_Excard_6)(item_Excard_6), (ReflectionBagCardData)(chessInfo), (idx));
					return;
				case 5:
					{
						((GameObject)(((UnityEngine.Component)(expendMemoryCardRect[idx])).gameObject)).SetActive((((byte)(1))) != 0);
						((TMP_Text)(expendMemoryCardTxt[idx])).text = (string)(chessInfo.Cost.ToString());
						goto IL_0174;
					}
					IL_0174:
					num = 0;
					continue;
				}
				if (chessInfo.ChessID <= ExprUtility.Multiply((-1691519837), (0)))
				{
					break;
				}
				num = 2;
			}
			goto IL_002e;
		}

		private void BindLongPressEvent(Item_Excard_6 excard, ReflectionBagCardData chessInfo, int idx)
		{
			<>c__DisplayClass28_0 obj = default;
			EventTrigger eventTrigger = default;
						goto __obf_state_294_default;
			__obf_state_294_default:
				{
					obj = new <>c__DisplayClass28_0();
					obj.<>4__this = this;
					obj.cardItem = ((Item_Excard_6Base)(excard)).u_UIItem_ExpCard_5;
					RectTransform rectTransform = ((GameObject)(obj.cardItem.OwnerGameObject)).GetComponent<RectTransform>();
					LongPressInfo longPressInfo = new LongPressInfo();
					((Item_SelectCard.LongPressInfo)(longPressInfo)).ChessInfo = (ReflectionBagCardData)(chessInfo);
					((Item_SelectCard.LongPressInfo)(longPressInfo)).CardRect = (RectTransform)(rectTransform);
					((Item_SelectCard.LongPressInfo)(longPressInfo)).Excard = (Item_Excard_6)(excard);
					LongPressInfo value = longPressInfo;
					_longPressInfos[obj.cardItem] = value;
					eventTrigger = ((GameObject)(obj.cardItem.OwnerGameObject)).GetComponent<EventTrigger>();
					if ((UnityEngine.Object)(eventTrigger) == (UnityEngine.Object)(null))
					{
						goto __obf_state_294_0;
					}
					goto IL_00e2;
				}
			__obf_state_294_0:
				eventTrigger = ((GameObject)(obj.cardItem.OwnerGameObject)).AddComponent<EventTrigger>();
				goto IL_00e2;
			__obf_state_294_1:
				{
					((EventTrigger)(eventTrigger)).triggers.Clear();
					EventTrigger.Entry entry = new EventTrigger.Entry
					{
						eventID = (EventTriggerType)5
					};
					((UnityEvent<BaseEventData>)(entry.callback)).AddListener((UnityAction<BaseEventData>)(new UnityAction<BaseEventData>(obj.<BindLongPressEvent>b__0)));
					((EventTrigger)(eventTrigger)).triggers.Add(entry);
					EventTrigger.Entry entry2 = new EventTrigger.Entry
					{
						eventID = (EventTriggerType)2
					};
					((UnityEvent<BaseEventData>)(entry2.callback)).AddListener((UnityAction<BaseEventData>)(new UnityAction<BaseEventData>(obj.<BindLongPressEvent>b__1)));
					((EventTrigger)(eventTrigger)).triggers.Add(entry2);
					EventTrigger.Entry entry3 = new EventTrigger.Entry
					{
						eventID = (EventTriggerType)3
					};
					((UnityEvent<BaseEventData>)(entry3.callback)).AddListener((UnityAction<BaseEventData>)(new UnityAction<BaseEventData>(obj.<BindLongPressEvent>b__2)));
					((EventTrigger)(eventTrigger)).triggers.Add(entry3);
					return;
				}
			IL_00e2:
				goto __obf_state_294_1;


		}

		private void OnCardLongPressDown(Item_ExpCard_5 cardItem, PointerEventData pointerData = null)
		{
			int num = 3;
			LongPressInfo longPressInfo3 = default;
			LongPressInfo value = default;
			LongPressInfo longPressInfo = default;
			Vector2 vector = default;
			while (true)
			{
				LongPressInfo longPressInfo2;
				Vector2 vector2;
				switch (num)
				{
				case 4:
					longPressInfo2 = longPressInfo3;
					vector2 = Vector2.zero;
					goto IL_00d1;
				case 2:
					longPressInfo2 = longPressInfo3;
					vector2 = ((PointerEventData)(pointerData)).position;
					goto IL_00d1;
				case 0:
				{
					((Item_SelectCard.LongPressInfo)(value)).IsPressing = (((byte)(1))) != 0;
					((Item_SelectCard.LongPressInfo)(value)).PressStartTime = (Time.unscaledTime);
					((Item_SelectCard.LongPressInfo)(value)).IsLongPress = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					LongPressInfo longPressInfo4 = value;
					if (pointerData == null)
					{
						longPressInfo3 = longPressInfo4;
						num = 4;
					}
					else
					{
						longPressInfo3 = longPressInfo4;
						num = 2;
					}
					break;
				}
				default:
					if (!_longPressInfos.TryGetValue(cardItem, out value))
					{
						return;
					}
					num = 0;
					break;
				case 1:
					{
						((Item_SelectCard.LongPressInfo)(longPressInfo)).PressStartPos = (vector);
						((ETTask)(((Item_SelectCard)(this)).CheckLongPress((Item_ExpCard_5)(cardItem), (Item_SelectCard.LongPressInfo)(value)))).Coroutine();
						return;
					}
					IL_00d1:
					vector = vector2;
					longPressInfo = longPressInfo2;
					num = 1;
					break;
				}
			}
		}

		private void OnCardLongPressUp(Item_ExpCard_5 cardItem)
		{
			int num = 0;
			LongPressInfo value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!_longPressInfos.TryGetValue(cardItem, out value))
					{
						return;
					}
					break;
				case 1:
					((Item_SelectCard.LongPressInfo)(value)).IsPressing = (((byte)(0))) != 0;
					return;
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<CheckLongPress>d__31))]
		private unsafe ETTask CheckLongPress(Item_ExpCard_5 cardItem, LongPressInfo longPressInfo)
		{
			<CheckLongPress>d__31 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.longPressInfo = longPressInfo;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnCardItemLongPress(ReflectionBagCardData chessInfo, RectTransform cardRect)
		{
			if (chessInfo == null)
			{
				return;
			}
						goto __obf_state_295_default;
			__obf_state_295_2:
				if ((UnityEngine.Object)(cardRect) != (UnityEngine.Object)(null))
				{
					goto __obf_state_295_0;
				}
				return;
			__obf_state_295_3:
				if (_onCardClickAction != null)
				{
					goto __obf_state_295_2;
				}
				return;
			__obf_state_295_0:
				_onCardClickAction(chessInfo, cardRect);
				return;
			__obf_state_295_default:
				if (chessInfo.ChessID > 0)
				{
					goto __obf_state_295_3;
				}
				return;


		}

		public void SetData(ReflectionBagData itemReflectionCardBagData, int idx, int bagUnlockNum, HashSet<int> selectedIds)
		{
			int num = 4;
			string text3 = default;
			string text2 = default;
			object obj = default;
			while (true)
			{
				string text;
				switch (num)
				{
				case 2:
					((TMP_Text)(((Item_SelectCardBase)(this)).u_ComTxt_NumTextMeshProUGUI_5)).text = (string)(text3);
					goto IL_008f;
				case 5:
					((TMP_Text)(((Item_SelectCardBase)(this)).u_ComTxt_NameTextMeshProUGUI)).text = (string)(text2);
					goto IL_0032;
				case 3:
					text = ZString.Format((string)("中继空间{0}"), (string)(text3));
					goto IL_01be;
				default:
					((Item_SelectCard)(this)).ItemData = (ReflectionBagData)(itemReflectionCardBagData);
					((Item_SelectCard)(this)).BagID = (((Item_SelectCard)(this)).ItemData.BagID);
					originChessInfoList = itemReflectionCardBagData.ChessInfoList;
					text3 = (idx + (1)).ToString("D2");
					num = ((!string.IsNullOrEmpty(itemReflectionCardBagData.BagName)) ? 1 : 3);
					break;
				case 0:
					((UIStateBinder)(((Item_SelectCardBase)(this)).u_ComItem_ReflectionCardBlueBagUIStateBinder)).ApplyState((0));
					return;
				case 8:
					((Item_SelectCard)(this)).InstantiateCardItem((HashSet<int>)(selectedIds));
					if (idx <= bagUnlockNum - ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 0;
						break;
					}
					return;
				case 7:
					if ((UnityEngine.Object)(((Item_SelectCardBase)(this)).u_ComTxt_NumTextMeshProUGUI_5) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_008f;
				case 6:
					text2 = (string)obj;
					if ((UnityEngine.Object)(((Item_SelectCardBase)(this)).u_ComTxt_NameTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_0032;
				case 1:
					{
						text = itemReflectionCardBagData.BagName;
						goto IL_01be;
					}
					IL_01be:
					obj = text;
					num = 6;
					break;
					IL_0032:
					num = 7;
					break;
					IL_008f:
					num = 8;
					break;
				}
			}
		}

		public void SetAction(Action<int, Item_Excard_6> onClickAction, Action<int, string> onNameChangedAction = null, Action<ReflectionBagCardData, RectTransform> onCardClickAction = null)
		{
			_onClickAction = onClickAction;
			_onNameChangedAction = onNameChangedAction;
			_onCardClickAction = onCardClickAction;
		}

		private void OnCardPressDown(Item_Excard_6 itemExcard6)
		{
			int num = 2;
			Action<int, Item_Excard_6> action = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((Item_ExpCard_5)(((Item_Excard_6Base)(itemExcard6)).u_UIItem_ExpCard_5)).ItemData.ChessID != 0)
					{
						num = 3;
						break;
					}
					return;
				case 0:
					return;
				case 3:
				{
					((Item_Excard_6)(itemExcard6)).ToggleSelected();
					Action<int, Item_Excard_6> onClickAction = _onClickAction;
					if (onClickAction == null)
					{
						action = onClickAction;
						num = 0;
					}
					else
					{
						action = onClickAction;
						num = 1;
					}
					break;
				}
				case 1:
					action(((Item_SelectCard)(this)).BagID, itemExcard6);
					return;
				}
			}
		}

		public void SetSelect(List<ReflectionBagCardData> selectCardDatas)
		{
			switch (0)
			{
			default:
			{
				List<Item_Excard_6>.Enumerator enumerator = ((Item_SelectCardBase)(this)).Item_Excard_6List.GetEnumerator();
				try
				{
					while (true)
					{
						switch (0)
						{
						}
						if (!enumerator.MoveNext())
						{
							return;
						}
						switch (0)
						{
						}
						Item_Excard_6 current = enumerator.Current;
						List<ReflectionBagCardData>.Enumerator enumerator2 = selectCardDatas.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00d9:
								int num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator2.MoveNext())
										{
											goto end_IL_006a;
										}
										num = 0;
										continue;
									case 2:
										((Item_Excard_6)(current)).SetSelected((((byte)(1))) != 0);
										break;
									default:
									{
										ReflectionBagCardData current2 = enumerator2.Current;
										if (((Item_ExpCard_5)(((Item_Excard_6Base)(current)).u_UIItem_ExpCard_5)).ItemData.ChessID == current2.ChessID)
										{
											num = 2;
											continue;
										}
										break;
									}
									}
									goto IL_00d9;
									continue;
									end_IL_006a:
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
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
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
			}
		}

		public void AddOpenTweenTasks(List<ETTask> taskList)
		{
			taskList.Add(((Animator)(((Item_SelectCardBase)(this)).u_ComNode_NormalLeftAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.ShowHash), (1913848805), (1908845755), (0), (0), (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0));
			taskList.Add(((Animator)(((Item_SelectCardBase)(this)).u_ComItem_ReflectionCardBlueBagAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.ShowHash), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (0), (0), (((byte)(0))) != 0));
		}

		public void AddCloseTweenTasks(List<ETTask> taskList)
		{
			taskList.Add(((Animator)(((Item_SelectCardBase)(this)).u_ComNode_NormalLeftAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.HideHash), (1913848805), (1908845755), (0), (0), (ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
			taskList.Add(((Animator)(((Item_SelectCardBase)(this)).u_ComItem_ReflectionCardBlueBagAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.HideHash), (1913848805), (1908845755), (0), (ExprUtility.Multiply((-1691519837), (0))), (0), (((byte)(0))) != 0));
		}
	}
}
