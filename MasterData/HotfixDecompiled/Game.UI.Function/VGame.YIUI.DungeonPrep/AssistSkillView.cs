namespace VGame.YIUI.DungeonPrep
{
	public sealed class AssistSkillView : AssistSkillViewBase, IYIUIOpen<AssistSkillViewOpenArgs>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public AssistSkillViewOpenArgs args;

			public AssistSkillView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				AssistSkillView assistSkillView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 2 : 4);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							assistSkillView.OnCardsChanged = args.OnCardsChanged;
							assistSkillView._onFixedCardClick = args.OnFixedCardClick;
							((AssistSkillView)(assistSkillView)).SetEditable(((args.Editable ? ((byte)1) : ((byte)0))) != 0);
							((AssistSkillView)(assistSkillView)).SetData((List<Item_AssistCardData>)(args.Cards));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00d6;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d6;
						default:
							num2 = ((args == null) ? 5 : 3);
							continue;
						case 5:
							flag = (byte)(0) != 0;
							break;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00d6:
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

		private readonly List<Item_AssistCardData> _cards = new List<Item_AssistCardData>();

		public Action<List<Item_AssistCardData>> OnCardsChanged;

		private bool _editable = (byte)(1) != 0;

		private System.Action _onFixedCardClick;

		protected override void Initialize()
		{
			int num2 = default;
			Scene scene = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			Item_Dungeon_AssistCard item_Dungeon_AssistCard = default;
			while (true)
			{
				int num = 9;
				while (true)
				{
					switch (num)
					{
					case 4:
						num2 += 1;
						goto IL_012c;
					case 10:
						return;
					case 6:
						return;
					case 1:
					{
						EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(scene)).GetComponent<EventDispatcherComponent>();
						if (eventDispatcherComponent2 == null)
						{
							eventDispatcherComponent = eventDispatcherComponent2;
							num = 6;
						}
						else
						{
							eventDispatcherComponent = eventDispatcherComponent2;
							num = 8;
						}
						continue;
					}
					case 7:
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_012c;
					case 0:
						((Item_Dungeon_AssistCard)(item_Dungeon_AssistCard)).SetClickAction((System.Action)(new System.Action(OpenSelectPanel)), (Action<Item_AssistCardData>)(new Action<Item_AssistCardData>(OpenDetail)));
						((Item_Dungeon_AssistCardBase)(item_Dungeon_AssistCard)).u_ComBtnUIButton.btnAudioId = 30014;
						goto IL_0121;
					case 5:
						num = ((num2 < ((AssistSkillViewBase)(this)).Item_Dungeon_AssistCardList.Count) ? 3 : 11);
						continue;
					case 11:
					{
						Scene clientScene = YIUIComponent.ClientScene;
						if (clientScene == null)
						{
							scene = clientScene;
							num = 10;
						}
						else
						{
							scene = clientScene;
							num = 1;
						}
						continue;
					}
					case 3:
						item_Dungeon_AssistCard = ((AssistSkillViewBase)(this)).Item_Dungeon_AssistCardList[num2];
						if (item_Dungeon_AssistCard != null)
						{
							num = 0;
							continue;
						}
						goto IL_0121;
					case 9:
						num = ((_cards.Count < ((AssistSkillViewBase)(this)).Item_Dungeon_AssistCardList.Count) ? 2 : 7);
						continue;
					case 8:
						{
							((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent<Evt_AssistCardChange>((System.Action)(new System.Action(OnAssistCardChange)), (((byte)(0))) != 0);
							return;
						}
						IL_012c:
						num = 5;
						continue;
						IL_0121:
						num = 4;
						continue;
					}
					break;
				}
				_cards.Add(null);
			}
		}

		protected override void OnDestroy()
		{
			int num = 1;
			Scene scene = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				case 3:
					num = 4;
					break;
				case 2:
				{
					EventDispatcherComponent eventDispatcherComponent = ((Entity)(scene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent == null)
					{
						eventDispatcherComponent2 = eventDispatcherComponent;
						num = 0;
					}
					else
					{
						eventDispatcherComponent2 = eventDispatcherComponent;
						num = 5;
					}
					break;
				}
				case 5:
					((EventDispatcherComponent)(eventDispatcherComponent2)).UnRegisterEvent<Evt_AssistCardChange>((System.Action)(new System.Action(OnAssistCardChange)));
					goto case 0;
				default:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 3;
					}
					else
					{
						scene = clientScene;
						num = 2;
					}
					break;
				}
				case 4:
					OnCardsChanged = null;
					_onFixedCardClick = null;
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__6))]
		public unsafe ETTask<bool> OnOpen(AssistSkillViewOpenArgs args)
		{
			<OnOpen>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.args = args;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void SetEditable(bool editable)
		{
			_editable = editable;
		}

		public void SetData(List<Item_AssistCardData> cards)
		{
			int num = 2;
			int num4 = default;
			int num3 = default;
			List<Item_AssistCardData> list2 = default;
			List<Item_AssistCardData> list3 = default;
			int index = default;
			object value = default;
			while (true)
			{
				List<Item_AssistCardData> list4;
				int num5;
				List<Item_AssistCardData> list;
				int num2;
				object obj;
				switch (num)
				{
				case 1:
					num = ((num4 < _cards.Count) ? 7 : 6);
					break;
				case 7:
					list4 = _cards;
					num5 = num4;
					if (cards != null)
					{
						num3 = num5;
						list2 = list4;
						num = 0;
						break;
					}
					goto IL_00d5;
				case 0:
					list4 = list2;
					num5 = num3;
					if (num4 >= cards.Count)
					{
						goto IL_00d5;
					}
					num3 = num5;
					list2 = list4;
					num = 4;
					break;
				default:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00b2;
				case 5:
					list3[index] = (Item_AssistCardData)value;
					num4 += 1;
					goto IL_00b2;
				case 3:
					list = list2;
					num2 = num3;
					obj = null;
					goto IL_00ef;
				case 4:
					list = list2;
					num2 = num3;
					obj = cards[num4];
					goto IL_00ef;
				case 6:
					{
						((AssistSkillView)(this)).Refresh();
						return;
					}
					IL_00ef:
					value = obj;
					index = num2;
					list3 = list;
					num = 5;
					break;
					IL_00b2:
					num = 1;
					break;
					IL_00d5:
					num3 = num5;
					list2 = list4;
					num = 3;
					break;
				}
			}
		}

		public List<Item_AssistCardData> GetCards()
		{
			switch (0)
			{
			default:
			{
				List<Item_AssistCardData> list = new List<Item_AssistCardData>();
				List<Item_AssistCardData>.Enumerator enumerator = _cards.GetEnumerator();
				try
				{
					Item_AssistCardData current = default;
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
									num = 2;
									continue;
								}
								return list;
							case 0:
								list.Add(current);
								break;
							default:
								current = enumerator.Current;
								if (current != null)
								{
									num = 0;
									continue;
								}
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
			}
		}

		private void OpenSelectPanel()
		{
			int num = 3;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
				{
					System.Action onFixedCardClick = _onFixedCardClick;
					if (onFixedCardClick == null)
					{
						action = onFixedCardClick;
						num = 2;
					}
					else
					{
						action = onFixedCardClick;
						num = 1;
					}
					break;
				}
				default:
					if (CommissionPrepUtil.IsRunning())
					{
						return;
					}
					num = 5;
					break;
				case 1:
					action();
					return;
				case 5:
					num = ((!_editable) ? 0 : 4);
					break;
				case 4:
					DungeonNewbieGuide.FireComplete((string)("AssistCard_prepSlot_click"));
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<AssistCardPanel, AssistCardPanelOpenArgs>((AssistCardPanelOpenArgs)(new AssistCardPanelOpenArgs
					{
						Mode = (AssistCardPanelMode)(1),
						SelectedCards = ((AssistSkillView)(this)).GetCards(),
						OnComplete = OnSelectComplete
					}), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
					return;
				}
			}
		}

		private void OpenDetail(Item_AssistCardData card)
		{
			if (card == null)
			{
				return;
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (CommissionPrepUtil.IsRunning())
					{
						return;
					}
					break;
				case 0:
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<AssistCardDetailPanel, AssistCardDetailOpenArgs>((AssistCardDetailOpenArgs)(new AssistCardDetailOpenArgs
					{
						Card = card,
						ReadOnly = ((_editable ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0)))
					}), (EWindowOpenOption)(0)))).Coroutine();
					return;
				}
				num = 0;
			}
		}

		private void OnAssistCardChange()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_editable)
					{
						break;
					}
					return;
				case 0:
					((AssistSkillView)(this)).Refresh();
					return;
				}
				num = 0;
			}
		}

		private void OnSelectComplete(List<Item_AssistCardData> selected)
		{
			int num = 3;
			int num2 = default;
			int num4 = default;
			List<Item_AssistCardData> list3 = default;
			Action<List<Item_AssistCardData>> action = default;
			List<Item_AssistCardData> list = default;
			int index = default;
			object value = default;
			while (true)
			{
				List<Item_AssistCardData> list2;
				int num3;
				List<Item_AssistCardData> list4;
				int num5;
				object obj;
				switch (num)
				{
				case 1:
					list2 = _cards;
					num3 = num2;
					if (selected != null)
					{
						num4 = num3;
						list3 = list2;
						num = 4;
						break;
					}
					goto IL_010f;
				case 0:
					list4 = list3;
					num5 = num4;
					obj = selected[num2];
					goto IL_0129;
				case 9:
					list4 = list3;
					num5 = num4;
					obj = null;
					goto IL_0129;
				case 6:
					num = ((num2 < _cards.Count) ? 1 : 5);
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00c4;
				case 5:
				{
					((AssistSkillView)(this)).Refresh();
					Action<List<Item_AssistCardData>> onCardsChanged = OnCardsChanged;
					if (onCardsChanged == null)
					{
						action = onCardsChanged;
						num = 8;
					}
					else
					{
						action = onCardsChanged;
						num = 2;
					}
					break;
				}
				case 4:
					list2 = list3;
					num3 = num4;
					if (num2 >= selected.Count)
					{
						goto IL_010f;
					}
					num4 = num3;
					list3 = list2;
					num = 0;
					break;
				case 7:
					list[index] = (Item_AssistCardData)value;
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00c4;
				case 8:
					return;
				case 2:
					{
						action(((AssistSkillView)(this)).GetCards());
						return;
					}
					IL_0129:
					value = obj;
					index = num5;
					list = list4;
					num = 7;
					break;
					IL_00c4:
					num = 6;
					break;
					IL_010f:
					num4 = num3;
					list3 = list2;
					num = 9;
					break;
				}
			}
		}

		private void Refresh()
		{
			((AssistSkillView)(this)).RefreshCommissionRunningTips();
		}

		public void RefreshCommissionRunningTips()
		{
			int num = 4;
			int num2 = default;
			Item_Dungeon_AssistCard item_Dungeon_AssistCard = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					goto IL_00aa;
				case 1:
					num = ((num2 >= ((AssistSkillViewBase)(this)).Item_Dungeon_AssistCardList.Count) ? 3 : 2);
					break;
				case 2:
					item_Dungeon_AssistCard = ((AssistSkillViewBase)(this)).Item_Dungeon_AssistCardList[num2];
					if (item_Dungeon_AssistCard != null)
					{
						num = 5;
						break;
					}
					goto IL_00c5;
				case 5:
					((Item_Dungeon_AssistCard)(item_Dungeon_AssistCard)).SetEditable(((_editable ? ((byte)1) : ((byte)0))) != 0);
					((Item_Dungeon_AssistCard)(item_Dungeon_AssistCard)).SetData((Item_AssistCardData)(_cards[num2]));
					goto IL_00c5;
				case 0:
					num2 += 1;
					goto IL_00aa;
				case 3:
					{
						CommissionPrepUtil.ApplyCountDown((RectTransform)(((AssistSkillViewBase)(this)).u_ComCountDownTipsRectTransform), (Tips_Commission_CountDown)(((AssistSkillViewBase)(this)).u_UITips_Commission_CountDown));
						return;
					}
					IL_00aa:
					num = 1;
					break;
					IL_00c5:
					num = 0;
					break;
				}
			}
		}
	}
}
