namespace VGame.YIUI.DungeonPrep
{
	public sealed class RecordView : RecordViewBase, IYIUIOpen<RecordViewOpenArgs>, IYIUIOpen
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass38_0
		{
			public int slotIndex;

			public RecordView <>4__this;

			internal void <RefreshSlots>b__0()
			{
				((RecordView)(<>4__this)).OpenSelectPanel((slotIndex));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <EnsureRecordSlotsAsync>d__32 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public RecordView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				RecordView CS$<>8__locals6 = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 9 : 2);
					int num3 = default;
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					int[] array = default;
					YIUIAsyncMatchResult yIUIAsyncMatchResult = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num2 = ((num3 >= 4) ? 3 : 8);
							continue;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<int>)(array), (PooledUIElementCollection<Item_Dungeon_MatchRecord>)(CS$<>8__locals6._recordItems), (Action<int, Item_Dungeon_MatchRecord, int>)((Action<int, Item_Dungeon_MatchRecord, int>)((int idx, Item_Dungeon_MatchRecord item, int i) =>
							{
								((UnityEngine.Object)(item.OwnerGameObject)).name = (string)("Item_MatchRecord_" + ExprUtility.Add((i), (ExprUtility.Xor((-2097817526), (-2097817525)))));
								((UIBase)(CS$<>8__locals6)).AddUIBase((string)(((UnityEngine.Object)(item.OwnerGameObject)).name), (UIBase)(item));
								((UIBase)(item)).SetAnimEventOverrideDelayFrame((UIAnimationAdapter.UIAnimEvent)(0), (ShowDelayFrames[i]));
								((UIBase)(item)).SetAnimEventOverrideDelayFrame((UIAnimationAdapter.UIAnimEvent)(1), (HideDelayFrames[i]));
								((Item_Dungeon_MatchRecord)(item)).SetUpperRow((((ExprUtility.Rem((i), (2)) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
							})), (RectTransform)(((RecordViewBase)(CS$<>8__locals6)).u_ComSlot_RecordListYIUIMatchUIElementSlot.rectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_01ca;
						default:
							if (CS$<>8__locals6._recordSlotsReady)
							{
								break;
							}
							num2 = 5;
							continue;
						case 8:
							array[num3] = num3;
							num3 = ExprUtility.Add((num3), (1));
							goto IL_01be;
						case 6:
							Log.Warning((string)("[RecordView] 参赛记录槽位创建未完成：" + yIUIAsyncMatchResult));
							break;
						case 2:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01ca;
						case 5:
							array = new int[4];
							num3 = 0;
							goto IL_01be;
						case 7:
							yIUIAsyncMatchResult = ((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
							num2 = ((yIUIAsyncMatchResult != YIUIAsyncMatchResult.Committed) ? 6 : 1);
							continue;
						case 1:
							{
								CS$<>8__locals6._recordSlotsReady = (byte)(1) != 0;
								((RecordView)(CS$<>8__locals6)).RefreshAll();
								break;
							}
							IL_01ca:
							num2 = 7;
							continue;
							IL_01be:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__19 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public RecordViewOpenArgs args;

			public RecordView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				RecordView recordView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 2 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							recordView.OnCardsChanged = args.OnCardsChanged;
							((RecordView)(recordView)).SetEditable(((args.Editable ? ((byte)1) : ((byte)0))) != 0);
							((RecordView)(recordView)).SetSlotRules((List<RecordSlotRule>)(args.SlotRules));
							((RecordView)(recordView)).SetCards((List<MemoryCardBriefData>)(args.Cards));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0112;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0112;
						default:
							num2 = ((args == null) ? 5 : 4);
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
							IL_0112:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpenTween>d__20 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public RecordView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				RecordView recordView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 4);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01d8;
						case 7:
							((VGameAudioManager)(VGameAudioManager.Instance)).Play((SoundType)(0), (string)("Play_ui_system_gamerecord_switch"), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (null), (-1), (-1), (GameObject)(null), (string)(null), (((byte)(1))) != 0);
							eTTask = ((ETTask)(((RecordView)(recordView)).EnsureRecordSlotsAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_01f0;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01f0;
						case 2:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((RecordView)(recordView)).<>n__0())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_01d8;
						default:
							num2 = ((num != (1)) ? 7 : 0);
							continue;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_01d8:
							num2 = 3;
							continue;
							IL_01f0:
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

		private const int SlotCount = 4;

		private const int HelpTitleTextID = 300869;

		private const int HelpContentTextID = 300870;

		private const int EmptyTextID_Prepare = 300734;

		private const int EmptyTextID_Display = 300735;

		private const int LockedSlotTipsTextID = 300763;

		private const string SfxOpen = "Play_ui_system_gamerecord_switch";

		private readonly List<RecordSlotRule> _slotRules = new List<RecordSlotRule>();

		private readonly MemoryCardBriefData[] _cards = new MemoryCardBriefData[4];

		private int _pendingSlotIndex = -1;

		private PooledUIElementCollection<Item_Dungeon_MatchRecord> _recordItems;

		private bool _recordSlotsReady;

		private RectTransform _guideSlotBounds;

		private static readonly int[] ShowDelayFrames;

		private static readonly int[] HideDelayFrames;

		public Action<List<MemoryCardBriefData>> OnCardsChanged;

		private bool _editable = (byte)(1) != 0;

		public RectTransform GuideNextEmptySlotRect
		{
			get
			{
				Item_Dungeon_MatchRecord item_Dungeon_MatchRecord = default;
				int num2 = default;
								goto __obf_state_671_default;
				__obf_state_671_1:
					return item_Dungeon_MatchRecord.OwnerRectTransform;
				__obf_state_671_3:
					num2 = 0;
					goto IL_004e;
				__obf_state_671_9:
					if (_recordItems != null)
					{
						goto __obf_state_671_11;
					}
					goto IL_0090;
				__obf_state_671_0:
					if (_cards[num2] == null)
					{
						goto __obf_state_671_9;
					}
					goto IL_00f4;
				__obf_state_671_default:
					if (_editable)
					{
						goto __obf_state_671_7;
					}
					goto IL_00e7;
				__obf_state_671_6:
					if (!((GameObject)(item_Dungeon_MatchRecord.OwnerGameObject)).activeInHierarchy)
					{
						goto IL_005d;
					}
					goto __obf_state_671_1;
				__obf_state_671_4:
					if (!_slotRules[num2].Locked)
					{
						goto __obf_state_671_0;
					}
					goto IL_00f4;
				__obf_state_671_8:
					item_Dungeon_MatchRecord = ((PooledUIElementCollection<Item_Dungeon_MatchRecord>)(_recordItems))[(num2)];
					if (item_Dungeon_MatchRecord != null)
					{
						goto __obf_state_671_6;
					}
					goto IL_005d;
				__obf_state_671_11:
					if (num2 >= ((PooledUIElementCollection<Item_Dungeon_MatchRecord>)(_recordItems)).Count)
					{
						goto IL_0090;
					}
					goto __obf_state_671_8;
				__obf_state_671_7:
					if (!CommissionPrepUtil.IsRunning())
					{
						goto __obf_state_671_3;
					}
					goto IL_00e7;
				__obf_state_671_2:
					if (num2 < ExprUtility.Add((2018297415), (-2018297411)))
					{
						goto __obf_state_671_4;
					}
					return null;
				__obf_state_671_5:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_004e;
					}
				IL_00e7:
					return null;
				IL_004e:
					goto __obf_state_671_2;
				IL_00f4:
					goto __obf_state_671_5;
				IL_005d:
					return null;
				IL_0090:
					return null;


			}
		}

		protected override void Initialize()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0088;
				case 2:
					_slotRules.Add(new RecordSlotRule
					{
						Locked = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
					});
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0088;
				case 3:
					num = ((num2 < 4) ? 2 : 1);
					break;
				case 1:
					{
						_recordItems = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_Dungeon_MatchRecord>((UIBase)(this));
						return;
					}
					IL_0088:
					num = 3;
					break;
				}
			}
		}

		protected override void OnDestroy()
		{
			OnCardsChanged = null;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__19))]
		public unsafe ETTask<bool> OnOpen(RecordViewOpenArgs args)
		{
			<OnOpen>d__19 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.args = args;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__20))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__20 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventBtnHelpAction()
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Panel_SmallTipsPanel, Panel_SmallTipsPanelData>((Panel_SmallTipsPanelData)(new Panel_SmallTipsPanelData
			{
				target = ((UnityEngine.Component)(((RecordViewBase)(this)).u_ComBtn_HelpUIButton)).GetComponent<RectTransform>(),
				title = YIUIL10N.GetText((ExprUtility.Xor((-424571858), (-424338581)))),
				desc = YIUIL10N.GetText((300870)),
				corner = (TipsAlignCorner)(1),
				dir = (TipsAlignDir)ExprUtility.Add((2018297415), (-2018297411))
			}), (EWindowOpenOption)(0)))).Coroutine();
		}

		public void SetEditable(bool editable)
		{
			_editable = editable;
			((RecordView)(this)).RefreshAll();
		}

		public void SetSlotRules(List<RecordSlotRule> rules)
		{
			int num = 1;
			List<RecordSlotRule> list6 = default;
			int num12 = default;
			int num11 = default;
			List<RecordSlotRule> list3 = default;
			int index = default;
			RecordSlotRule value = default;
			int num2 = default;
			List<RecordSlotRule> list2 = default;
			int num4 = default;
			List<RecordSlotRule> list5 = default;
			int num6 = default;
			int num7 = default;
			int? num8 = default;
			while (true)
			{
				List<RecordSlotRule> list7;
				int num13;
				int num14;
				int? num15;
				List<RecordSlotRule> list;
				int num3;
				RecordSlotRule recordSlotRule;
				List<RecordSlotRule> list4;
				int num5;
				switch (num)
				{
				case 3:
					list7 = list6;
					num13 = num12;
					num14 = num11;
					num15 = rules.Count;
					goto IL_015a;
				case 8:
					list3[index] = value;
					num2 += 1;
					goto IL_005b;
				case 10:
					list = list2;
					num3 = num4;
					recordSlotRule = new RecordSlotRule
					{
						Locked = ((byte)(1) != 0)
					};
					goto IL_019a;
				case 4:
					list7 = list6;
					num13 = num12;
					num14 = num11;
					num15 = null;
					goto IL_015a;
				case 0:
					list = list2;
					num3 = num4;
					recordSlotRule = rules[num2];
					goto IL_019a;
				default:
					num2 = 0;
					goto IL_005b;
				case 7:
				{
					List<RecordSlotRule> slotRules = _slotRules;
					int num9 = num2;
					int num10 = num2;
					if (rules == null)
					{
						num11 = num10;
						num12 = num9;
						list6 = slotRules;
						num = 4;
					}
					else
					{
						num11 = num10;
						num12 = num9;
						list6 = slotRules;
						num = 3;
					}
					break;
				}
				case 6:
					list4 = list2;
					num5 = num4;
					if (rules[num2] == null)
					{
						goto IL_017c;
					}
					num4 = num5;
					list2 = list4;
					num = 0;
					break;
				case 5:
					list4 = list5;
					num5 = num6;
					if (num7 < num8)
					{
						num4 = num5;
						list2 = list4;
						num = 6;
						break;
					}
					goto IL_017c;
				case 9:
					num = ((num2 >= 4) ? 2 : 7);
					break;
				case 2:
					{
						((RecordView)(this)).RefreshSlots();
						return;
					}
					IL_019a:
					value = recordSlotRule;
					index = num3;
					list3 = list;
					num = 8;
					break;
					IL_017c:
					num4 = num5;
					list2 = list4;
					num = 10;
					break;
					IL_005b:
					num = 9;
					break;
					IL_015a:
					num8 = num15;
					num7 = num14;
					num6 = num13;
					list5 = list7;
					num = 5;
					break;
				}
			}
		}

		public void SetCards(List<MemoryCardBriefData> cards)
		{
			int num = 2;
			int num4 = default;
			int num2 = default;
			MemoryCardBriefData current = default;
			List<MemoryCardBriefData> list2 = default;
			MemoryCardBriefData current2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num4 = 0;
					goto IL_0068;
				case 1:
					_cards[num4] = null;
					num4 += 1;
					goto IL_0068;
				case 0:
					if (num4 >= 4)
					{
						if (cards != null)
						{
							num = 3;
							continue;
						}
						break;
					}
					num = 1;
					continue;
				case 3:
					{
						List<MemoryCardBriefData> list = null;
						List<MemoryCardBriefData>.Enumerator enumerator = cards.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0109:
								num = 5;
								while (true)
								{
									List<MemoryCardBriefData> list3;
									switch (num)
									{
									case 6:
										list3 = (list = new List<MemoryCardBriefData>());
										goto IL_015f;
									case 1:
										num2 = ((RecordView)(this)).FindMatchedSlot((MemoryCardBriefData)(current));
										num = ((num2 >= 0) ? 4 : 2);
										continue;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 1;
											continue;
										}
										break;
									case 2:
										list3 = list;
										if (list3 == null)
										{
											list2 = list3;
											num = 6;
											continue;
										}
										goto IL_015f;
									case 4:
										_cards[num2] = current;
										break;
									case 5:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_0095;
									case 3:
										{
											list2.Add(current);
											break;
										}
										IL_015f:
										list2 = list3;
										num = 3;
										continue;
									}
									goto IL_0109;
									continue;
									end_IL_0095:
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
						if (list == null)
						{
							break;
						}
						switch (0)
						{
						}
						enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0230:
								num = 2;
								while (true)
								{
									switch (num)
									{
									default:
										current2 = enumerator.Current;
										num3 = ((RecordView)(this)).FindFallbackSlot();
										if (num3 < 0)
										{
											goto end_IL_01d1;
										}
										num = 0;
										continue;
									case 0:
										break;
									case 2:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_01d1;
									}
									_cards[num3] = current2;
									goto IL_0230;
									continue;
									end_IL_01d1:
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
					IL_0068:
					num = 0;
					continue;
				}
				break;
			}
			switch (0)
			{
			}
			((RecordView)(this)).RefreshAll();
		}

		private int FindMatchedSlot(MemoryCardBriefData card)
		{
			int num = 1;
			HashSet<int> allowedScriptIds = default;
			int num2 = default;
			int num3 = default;
			int num7 = default;
			int num6 = default;
			int num4 = default;
			while (true)
			{
				int num5;
				switch (num)
				{
				case 8:
					allowedScriptIds = _slotRules[num2].AllowedScriptIds;
					if (allowedScriptIds != null)
					{
						num = 4;
						break;
					}
					goto IL_018a;
				case 6:
					num2 += 1;
					goto IL_012f;
				case 2:
					num5 = ExprUtility.Multiply((1818923289), (1456587991));
					goto IL_01ca;
				case 7:
					if (!_slotRules[num2].Locked)
					{
						num = 8;
						break;
					}
					goto IL_00bc;
				case 4:
					if (!((HashSet<int>)(allowedScriptIds)).Contains((((MemoryCardBriefData)(card)).ScriptID)))
					{
						goto IL_00bc;
					}
					goto IL_018a;
				default:
					num3 = -1;
					num7 = 2147483647;
					num2 = 0;
					goto IL_012f;
				case 5:
					num3 = num2;
					num7 = num6;
					goto IL_00bc;
				case 11:
					num6 = num4;
					if (num3 >= 0)
					{
						num = 0;
						break;
					}
					goto IL_0159;
				case 3:
					if (_cards[num2] == null)
					{
						num = 7;
						break;
					}
					goto IL_00bc;
				case 10:
					num5 = ((HashSet<int>)(allowedScriptIds)).Count;
					goto IL_01ca;
				case 0:
					if (num6 >= num7)
					{
						goto IL_00bc;
					}
					goto IL_0159;
				case 9:
					{
						if (num2 < ExprUtility.Add((2018297415), (-2018297411)))
						{
							num = 3;
							break;
						}
						return num3;
					}
					IL_01ca:
					num4 = num5;
					num = 11;
					break;
					IL_012f:
					num = 9;
					break;
					IL_0159:
					num = 5;
					break;
					IL_018a:
					num = ((allowedScriptIds == null) ? 2 : 10);
					break;
					IL_00bc:
					num = 6;
					break;
				}
			}
		}

		private int FindFallbackSlot()
		{
			int num = 5;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (_cards[num3] != null)
					{
						num = 7;
						break;
					}
					return num3;
				case 7:
					num3 += 1;
					goto IL_0137;
				case 4:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0137;
				case 0:
					if (num3 < 4)
					{
						num = 1;
						break;
					}
					return -1;
				case 8:
					if (_cards[num2] == null)
					{
						num = 6;
						break;
					}
					goto IL_0062;
				default:
					num2 = 0;
					goto IL_009c;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_009c;
				case 3:
					num = ((num2 < ExprUtility.Add((2018297415), (-2018297411))) ? 8 : 4);
					break;
				case 6:
					{
						if (!_slotRules[num2].Locked)
						{
							return num2;
						}
						goto IL_0062;
					}
					IL_0137:
					num = 0;
					break;
					IL_009c:
					num = 3;
					break;
					IL_0062:
					num = 2;
					break;
				}
			}
		}

		public List<MemoryCardBriefData> GetCards()
		{
			List<MemoryCardBriefData> list = default;
			MemoryCardBriefData memoryCardBriefData = default;
			MemoryCardBriefData[] cards = default;
			int num2 = default;
						goto __obf_state_672_default;
			__obf_state_672_3:
				list.Add(memoryCardBriefData);
				goto IL_002d;
			__obf_state_672_default:
				list = new List<MemoryCardBriefData>();
				cards = _cards;
				num2 = 0;
				goto IL_0085;
			__obf_state_672_4:
				num2 = ExprUtility.Add((num2), (1));
				goto IL_0085;
			__obf_state_672_0:
				memoryCardBriefData = cards[num2];
				if (memoryCardBriefData != null)
				{
					goto __obf_state_672_3;
				}
				goto IL_002d;
			__obf_state_672_1:
				{
					if (num2 < cards.Length)
					{
						goto __obf_state_672_0;
					}
					return list;
				}
			IL_0085:
				goto __obf_state_672_1;
			IL_002d:
				goto __obf_state_672_4;


		}

		public RectTransform GetGuideSlotRect(string param)
		{
			int num = 19;
			Item_Dungeon_MatchRecord item_Dungeon_MatchRecord = default;
			int result = default;
			YIUIMatchUIElementSlot yIUIMatchUIElementSlot = default;
			RectTransform rectTransform2 = default;
			string text = default;
			List<RectTransform> list = default;
			string[] array = default;
			int num2 = default;
			int num3 = default;
			RectTransform rectTransform = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (_recordItems != null)
					{
						num = 14;
						break;
					}
					goto IL_0083;
				case 1:
					item_Dungeon_MatchRecord = ((PooledUIElementCollection<Item_Dungeon_MatchRecord>)(_recordItems))[(ExprUtility.Subtract((result), (1)))];
					if (item_Dungeon_MatchRecord != null)
					{
						num = 11;
						break;
					}
					goto IL_0299;
				case 16:
					if ((UnityEngine.Object)(yIUIMatchUIElementSlot.rectTransform) == (UnityEngine.Object)(null))
					{
						goto IL_00ed;
					}
					num = 17;
					break;
				case 8:
					rectTransform2 = item_Dungeon_MatchRecord.OwnerRectTransform;
					if (!string.IsNullOrEmpty(text))
					{
						num = 18;
						break;
					}
					goto IL_016f;
				case 9:
					if (result > ((PooledUIElementCollection<Item_Dungeon_MatchRecord>)(_recordItems)).Count)
					{
						goto IL_0297;
					}
					num = 1;
					break;
				case 20:
					return list[0];
				case 13:
					if (list.Count != 0)
					{
						num = 5;
						break;
					}
					return null;
				case 5:
					num = ((list.Count == (1)) ? 20 : 3);
					break;
				case 11:
					if (!((GameObject)(item_Dungeon_MatchRecord.OwnerGameObject)).activeInHierarchy)
					{
						goto IL_0299;
					}
					num = 8;
					break;
				case 6:
					yIUIMatchUIElementSlot = ((RecordViewBase)(this)).u_ComSlot_RecordListYIUIMatchUIElementSlot;
					if (!(UnityEngine.Object)(yIUIMatchUIElementSlot) == (UnityEngine.Object)(null))
					{
						num = 16;
						break;
					}
					goto IL_00ed;
				case 4:
					if (int.TryParse(array[num2].Trim(), out result))
					{
						num = 0;
						break;
					}
					goto IL_0297;
				case 15:
					if (string.IsNullOrEmpty(param))
					{
						goto IL_0083;
					}
					num = 6;
					break;
				case 10:
					text = param.Substring(num3 + (1));
					param = param.Substring(0, num3);
					goto IL_01b8;
				case 17:
					rectTransform = yIUIMatchUIElementSlot.rectTransform;
					text = null;
					num3 = param.IndexOf((char)(58));
					if (num3 >= 0)
					{
						num = 10;
						break;
					}
					goto IL_01b8;
				case 12:
					list.Add(rectTransform2);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0163;
				case 2:
				{
					string[] array2 = param.Split((char)(44), (StringSplitOptions)ExprUtility.Multiply((-1691519837), (0)));
					list = new List<RectTransform>(array2.Length);
					array = array2;
					num2 = 0;
					goto IL_0163;
				}
				case 7:
					num = ((num2 < array.Length) ? 4 : 13);
					break;
				case 0:
					if (result >= (1))
					{
						num = 9;
						break;
					}
					goto IL_0297;
				case 14:
					if (_recordSlotsReady)
					{
						num = 15;
						break;
					}
					goto IL_0083;
				case 18:
					rectTransform2 = ((Transform)(rectTransform2)).Find((string)(text)) as RectTransform;
					if ((UnityEngine.Object)(rectTransform2) == (UnityEngine.Object)(null))
					{
						return null;
					}
					goto IL_016f;
				case 3:
					{
						return ((RecordView)(this)).FitGuideBoundsRect((RectTransform)(rectTransform), (List<RectTransform>)(list));
					}
					IL_0163:
					num = 7;
					break;
					IL_0297:
					return null;
					IL_01b8:
					num = 2;
					break;
					IL_0083:
					return null;
					IL_0299:
					return null;
					IL_016f:
					num = 12;
					break;
					IL_00ed:
					return null;
				}
			}
		}

		private RectTransform FitGuideBoundsRect(RectTransform slotRt, List<RectTransform> targets)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(_guideSlotBounds) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_0031;
				case 1:
				{
					System.Type[] array2 = new System.Type[ExprUtility.Xor((-2097817526), (-2097817525))];
					array2[0] = typeof(RectTransform);
					GameObject gameObject = new GameObject("GuideSlotBounds", array2);
					RectTransform rectTransform = (RectTransform)((GameObject)(gameObject)).transform;
					((Transform)(rectTransform)).SetParent((Transform)(slotRt), (((byte)(0))) != 0);
					((RectTransform)(rectTransform)).anchorMin = (new Vector2(1671585825, 1671585825));
					((RectTransform)(rectTransform)).anchorMax = (new Vector2(1671585825, 1671585825));
					((RectTransform)(rectTransform)).pivot = (new Vector2(1671585825, 1671585825));
					((LayoutElement)(((GameObject)(gameObject)).AddComponent<LayoutElement>())).ignoreLayout = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					_guideSlotBounds = rectTransform;
					goto IL_0031;
				}
				case 2:
					{
						Vector3[] array = new Vector3[4];
						Vector2 vector = new Vector2(198212703, 198212703);
						Vector2 vector2 = new Vector2(-1069793968, -1069793968);
						List<RectTransform>.Enumerator enumerator = targets.GetEnumerator();
						try
						{
							while (true)
							{
								IL_01c3:
								num = 3;
								while (true)
								{
									switch (num)
									{
									default:
										((RectTransform)(enumerator.Current)).GetWorldCorners((array));
										num2 = ExprUtility.Multiply((-1691519837), (0));
										goto IL_01e8;
									case 0:
										break;
									case 3:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0177;
										}
										num = 2;
										continue;
									case 1:
										{
											Vector3 vector3 = ((Transform)(slotRt)).InverseTransformPoint((array[num2]));
											vector = Vector2.Min((vector), (new Vector2(vector3.x, vector3.y)));
											vector2 = Vector2.Max((vector2), (new Vector2(vector3.x, vector3.y)));
											num2 += 1;
											goto IL_01e8;
										}
										IL_01e8:
										num = 0;
										continue;
									}
									if (num2 < 4)
									{
										num = 1;
										continue;
									}
									goto IL_01c3;
									continue;
									end_IL_0177:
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
						default:
							((RectTransform)(_guideSlotBounds)).anchoredPosition = (((vector) + (vector2)) * (1671585825));
							((RectTransform)(_guideSlotBounds)).sizeDelta = ((vector2) - (vector));
							return _guideSlotBounds;
						}
					}
					IL_0031:
					num = 2;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<EnsureRecordSlotsAsync>d__32))]
		private unsafe ETTask EnsureRecordSlotsAsync()
		{
			<EnsureRecordSlotsAsync>d__32 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OpenSelectPanel(int slotIndex)
		{
			int num = 12;
			MemoryCardBriefData memoryCardBriefData = default;
			int num2 = default;
			PanelMgr panelMgr4 = default;
			MatchRecordSelectParam matchRecordSelectParam5 = default;
			MatchRecordSelectParam matchRecordSelectParam7 = default;
			RecordSlotRule recordSlotRule = default;
			HashSet<int> hashSet = default;
			List<MemoryCardBriefData> list2 = default;
			List<MemoryCardBriefData> list = default;
			PanelMgr panelMgr2 = default;
			MatchRecordSelectParam matchRecordSelectParam2 = default;
			MatchRecordSelectParam matchRecordSelectParam3 = default;
			object scriptIDs = default;
			while (true)
			{
				PanelMgr panelMgr3;
				MatchRecordSelectParam matchRecordSelectParam4;
				MatchRecordSelectParam matchRecordSelectParam6;
				object obj;
				switch (num)
				{
				case 1:
					if (CommissionPrepUtil.IsRunning())
					{
						return;
					}
					num = 3;
					break;
				case 10:
					memoryCardBriefData = _cards[num2];
					if (memoryCardBriefData != null)
					{
						num = 0;
						break;
					}
					goto IL_01b9;
				case 4:
					panelMgr3 = panelMgr4;
					matchRecordSelectParam4 = matchRecordSelectParam5;
					matchRecordSelectParam6 = matchRecordSelectParam7;
					obj = new List<int>(recordSlotRule.AllowedScriptIds);
					goto IL_026d;
				case 8:
					((HashSet<int>)(hashSet)).Add((((MemoryCardBriefData)(memoryCardBriefData)).CardID));
					list2.Add(memoryCardBriefData);
					goto IL_01b9;
				default:
					if (_editable)
					{
						num = 1;
						break;
					}
					return;
				case 7:
					list.Add(memoryCardBriefData);
					goto IL_01b9;
				case 11:
					num = ((num2 < 4) ? 10 : 2);
					break;
				case 2:
				{
					PanelMgr panelMgr5 = YIUIFramework.Singleton<PanelMgr>.Inst;
					MatchRecordSelectParam matchRecordSelectParam8 = new MatchRecordSelectParam
					{
						Mode = (MatchRecordPanelMode)(1)
					};
					if (recordSlotRule.AllowedScriptIds == null)
					{
						matchRecordSelectParam7 = matchRecordSelectParam8;
						matchRecordSelectParam5 = matchRecordSelectParam8;
						panelMgr4 = panelMgr5;
						num = 5;
					}
					else
					{
						matchRecordSelectParam7 = matchRecordSelectParam8;
						matchRecordSelectParam5 = matchRecordSelectParam8;
						panelMgr4 = panelMgr5;
						num = 4;
					}
					break;
				}
				case 6:
					num2 += 1;
					goto IL_00e4;
				case 5:
					panelMgr3 = panelMgr4;
					matchRecordSelectParam4 = matchRecordSelectParam5;
					matchRecordSelectParam6 = matchRecordSelectParam7;
					obj = null;
					goto IL_026d;
				case 0:
					num = (RecordView.SameScope((HashSet<int>)(_slotRules[num2].AllowedScriptIds), (HashSet<int>)(recordSlotRule.AllowedScriptIds)) ? 7 : 8);
					break;
				case 3:
					recordSlotRule = _slotRules[slotIndex];
					_pendingSlotIndex = slotIndex;
					DungeonNewbieGuide.FireComplete((string)("DungeonPrep_recordSlot" + ExprUtility.Add((slotIndex), (1))));
					DungeonNewbieGuide.FireComplete((string)("DungeonPrep_recordSlot_open"));
					list = new List<MemoryCardBriefData>();
					list2 = new List<MemoryCardBriefData>();
					hashSet = new HashSet<int>();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00e4;
				case 9:
					{
						PanelMgr panelMgr = panelMgr2;
						MatchRecordSelectParam matchRecordSelectParam = matchRecordSelectParam2;
						matchRecordSelectParam3.ScriptIDs = (List<int>)scriptIDs;
						matchRecordSelectParam.SelectedDatas = list;
						matchRecordSelectParam.ExcludeCardIDs = hashSet;
						matchRecordSelectParam.ExternalSelectedDatas = list2;
						matchRecordSelectParam.SelectCount = recordSlotRule.SelectCount;
						matchRecordSelectParam.MaxSelectCount = recordSlotRule.MaxSelectCount;
						matchRecordSelectParam.OnComplete = OnSelectComplete;
						((ETTask)(((PanelMgr)(panelMgr)).OpenPanelAsync<MatchRecordPanel, MatchRecordSelectParam>((MatchRecordSelectParam)(matchRecordSelectParam), (EWindowOpenOption)(0)))).Coroutine();
						return;
					}
					IL_01b9:
					num = 6;
					break;
					IL_00e4:
					num = 11;
					break;
					IL_026d:
					scriptIDs = obj;
					matchRecordSelectParam3 = matchRecordSelectParam6;
					matchRecordSelectParam2 = matchRecordSelectParam4;
					panelMgr2 = panelMgr3;
					num = 9;
					break;
				}
			}
		}

		private void OnSelectComplete(List<MemoryCardBriefData> selection)
		{
			int num = 13;
			RecordSlotRule recordSlotRule = default;
			int num4 = default;
			object obj2 = default;
			MemoryCardBriefData current = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 12:
					if (!recordSlotRule.Locked)
					{
						num = 8;
						continue;
					}
					goto IL_0099;
				case 7:
					_cards[num4] = null;
					goto IL_01cb;
				case 10:
					if (_slotRules[num4].Locked)
					{
						goto IL_01cb;
					}
					if (recordSlotRule != null)
					{
						num = 3;
						continue;
					}
					goto IL_0257;
				case 2:
					if (selection.Count == (1) && recordSlotRule != null)
					{
						num = 12;
						continue;
					}
					goto IL_0099;
				case 0:
					if (_pendingSlotIndex >= ExprUtility.Add((2018297415), (-2018297411)))
					{
						goto IL_0254;
					}
					num = 9;
					continue;
				case 8:
					_cards[_pendingSlotIndex] = selection[ExprUtility.Multiply((-1691519837), (0))];
					break;
				case 6:
					if (num4 >= ExprUtility.Add((2018297415), (-2018297411)))
					{
						if (selection != null)
						{
							num = 4;
							continue;
						}
						break;
					}
					num = 10;
					continue;
				case 5:
					recordSlotRule = (RecordSlotRule)obj2;
					num4 = 0;
					goto IL_00e9;
				case 9:
					obj = _slotRules[_pendingSlotIndex];
					goto IL_0263;
				case 11:
					num4 = ExprUtility.Add((num4), (1));
					goto IL_00e9;
				case 3:
					if (!RecordView.SameScope((HashSet<int>)(_slotRules[num4].AllowedScriptIds), (HashSet<int>)(recordSlotRule.AllowedScriptIds)))
					{
						goto IL_01cb;
					}
					goto IL_0257;
				case 4:
					if (selection.Count > 0)
					{
						num = 2;
						continue;
					}
					break;
				default:
					if (_pendingSlotIndex >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 0;
						continue;
					}
					goto IL_0254;
				case 1:
					{
						int num2 = 0;
						List<MemoryCardBriefData>.Enumerator enumerator = selection.GetEnumerator();
						try
						{
							while (true)
							{
								IL_02db:
								num = 0;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										goto IL_032e;
									case 6:
										if (num2 < ExprUtility.Add((2018297415), (-2018297411)))
										{
											num = 3;
											continue;
										}
										goto end_IL_0290;
									case 4:
										if (!RecordView.SameScope((HashSet<int>)(_slotRules[num2].AllowedScriptIds), (HashSet<int>)(recordSlotRule.AllowedScriptIds)))
										{
											break;
										}
										goto IL_02b9;
									case 2:
										if (num2 < ExprUtility.Add((2018297415), (-2018297411)))
										{
											num = 7;
											continue;
										}
										goto IL_02b9;
									case 7:
										if (_slotRules[num2].Locked)
										{
											break;
										}
										if (recordSlotRule != null)
										{
											num = 4;
											continue;
										}
										goto IL_02b9;
									case 0:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_0290;
									case 3:
										goto IL_03a4;
									case 5:
										{
											num2 = ExprUtility.Add((num2), (1));
											goto IL_032e;
										}
										IL_02b9:
										num = 6;
										continue;
										IL_032e:
										num = 2;
										continue;
									}
									num = 5;
									continue;
									IL_03a4:
									MemoryCardBriefData[] cards = _cards;
									int num3 = num2;
									num2 = num3 + ExprUtility.Xor((-2097817526), (-2097817525));
									cards[num3] = current;
									goto IL_02db;
									continue;
									end_IL_0290:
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
					IL_01cb:
					num = 11;
					continue;
					IL_00e9:
					num = 6;
					continue;
					IL_0099:
					num = 1;
					continue;
					IL_0254:
					obj = null;
					goto IL_0263;
					IL_0263:
					obj2 = obj;
					num = 5;
					continue;
					IL_0257:
					num = 7;
					continue;
				}
				break;
			}
			num = 0;
			Action<List<MemoryCardBriefData>> action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					action(((RecordView)(this)).GetCards());
					return;
				}
				_pendingSlotIndex = -1;
				((RecordView)(this)).RefreshAll();
				Action<List<MemoryCardBriefData>> onCardsChanged = OnCardsChanged;
				if (onCardsChanged == null)
				{
					action = onCardsChanged;
					num = 2;
				}
				else
				{
					action = onCardsChanged;
					num = 1;
				}
			}
		}

		private static bool SameScope(HashSet<int> a, HashSet<int> b)
		{
			return ((a == null && b == null) ? 0 : ((a != null && b != null) ? 2 : 1)) switch
			{
				1 => (byte)(0) != 0, 
				2 => ((HashSet<int>)(a)).SetEquals((IEnumerable<int>)(b)), 
				_ => (byte)(1) != 0, 
			};
		}

		private void RefreshAll()
		{
			int num = 6;
			bool flag = default;
			MemoryCardBriefData[] cards = default;
			int num2 = default;
			TextMeshProUGUI textMeshProUGUI4 = default;
			int num4 = default;
			TextMeshProUGUI textMeshProUGUI2 = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI3;
				int num3;
				switch (num)
				{
				default:
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					cards = _cards;
					num2 = 0;
					goto IL_0112;
				case 2:
					if (num2 >= cards.Length)
					{
						goto IL_011d;
					}
					num = 3;
					break;
				case 9:
					((GameObject)(((UnityEngine.Component)(((RecordViewBase)(this)).u_ComNormalRectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((RecordViewBase)(this)).u_ComEmptyRectTransform)).gameObject)).SetActive(((((flag ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
					if (!flag)
					{
						num = 7;
						break;
					}
					goto IL_018c;
				case 8:
					((TMP_Text)(textMeshProUGUI4)).text = (string)(YIUIL10N.GetText((num4)));
					goto IL_018c;
				case 0:
					textMeshProUGUI3 = textMeshProUGUI2;
					num3 = 300735;
					goto IL_01b1;
				case 3:
					num = ((cards[num2] == null) ? 10 : 4);
					break;
				case 5:
					textMeshProUGUI3 = textMeshProUGUI2;
					num3 = 300734;
					goto IL_01b1;
				case 7:
				{
					TextMeshProUGUI textMeshProUGUI = ((RecordViewBase)(this)).u_ComTxt_EmptyTextMeshProUGUI;
					if (!_editable)
					{
						textMeshProUGUI2 = textMeshProUGUI;
						num = 0;
					}
					else
					{
						textMeshProUGUI2 = textMeshProUGUI;
						num = 5;
					}
					break;
				}
				case 10:
					num2 += 1;
					goto IL_0112;
				case 4:
					flag = (byte)(1) != 0;
					goto IL_011d;
				case 1:
					{
						((RecordView)(this)).RefreshCommissionRunningTips();
						((RecordView)(this)).RefreshRewardGroup();
						return;
					}
					IL_018c:
					num = 1;
					break;
					IL_011d:
					num = 9;
					break;
					IL_0112:
					num = 2;
					break;
					IL_01b1:
					num4 = num3;
					textMeshProUGUI4 = textMeshProUGUI3;
					num = 8;
					break;
				}
			}
		}

		public void RefreshCommissionRunningTips()
		{
			((RecordView)(this)).RefreshSlots();
			CommissionPrepUtil.ApplyCountDown((RectTransform)(((RecordViewBase)(this)).u_ComCountDownTipsRectTransform), (Tips_Commission_CountDown)(((RecordViewBase)(this)).u_UITips_Commission_CountDown));
		}

		private void RefreshSlots()
		{
			int num = 24;
			Item_Dungeon_MatchRecord item_Dungeon_MatchRecord7 = default;
			int num2 = default;
			Item_Dungeon_MatchRecord item_Dungeon_MatchRecord11 = default;
			bool flag = default;
			<>c__DisplayClass38_0 obj = default;
			Item_Dungeon_MatchRecord item_Dungeon_MatchRecord6 = default;
			RecordSlotRule recordSlotRule = default;
			Item_Dungeon_MatchRecord item_Dungeon_MatchRecord2 = default;
			int num4 = default;
			bool flag2 = default;
			int num7 = default;
			int num5 = default;
			Item_Dungeon_MatchRecord item_Dungeon_MatchRecord9 = default;
			object obj5 = default;
			Item_Dungeon_MatchRecord item_Dungeon_MatchRecord4 = default;
			object obj3 = default;
			Item_Dungeon_MatchRecord item_Dungeon_MatchRecord3 = default;
			int num3 = default;
			while (true)
			{
				Item_Dungeon_MatchRecord item_Dungeon_MatchRecord8;
				object obj4;
				Item_Dungeon_MatchRecord item_Dungeon_MatchRecord13;
				bool flag3;
				Item_Dungeon_MatchRecord item_Dungeon_MatchRecord;
				object obj2;
				int num6;
				int num8;
				switch (num)
				{
				case 9:
					item_Dungeon_MatchRecord8 = item_Dungeon_MatchRecord7;
					obj4 = null;
					goto IL_03fc;
				case 17:
					num2 += 1;
					goto IL_0133;
				case 3:
					item_Dungeon_MatchRecord13 = item_Dungeon_MatchRecord11;
					flag3 = flag;
					break;
				case 21:
					obj = new <>c__DisplayClass38_0();
					obj.<>4__this = this;
					item_Dungeon_MatchRecord6 = ((PooledUIElementCollection<Item_Dungeon_MatchRecord>)(_recordItems))[(num2)];
					if (item_Dungeon_MatchRecord6 != null)
					{
						num = 22;
						continue;
					}
					goto IL_0252;
				case 20:
					if (!recordSlotRule.Locked)
					{
						num = 14;
						continue;
					}
					goto IL_00e9;
				case 15:
					item_Dungeon_MatchRecord8 = item_Dungeon_MatchRecord7;
					obj4 = new System.Action(ShowLockedSlotTips);
					goto IL_03fc;
				case 16:
					item_Dungeon_MatchRecord = item_Dungeon_MatchRecord2;
					obj2 = new System.Action(obj.<RefreshSlots>b__0);
					goto IL_03d0;
				case 13:
					if (num2 >= num4)
					{
						return;
					}
					num = 21;
					continue;
				case 23:
					if (!recordSlotRule.Locked)
					{
						num = 6;
						continue;
					}
					goto IL_02e6;
				case 14:
					num6 = (((CommissionPrepUtil.IsRunning() ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_0398;
				case 7:
					num8 = (((recordSlotRule.Locked ? 1 : 0) == 0) ? 1 : 0);
					goto IL_03a6;
				case 11:
					num8 = 0;
					goto IL_03a6;
				case 22:
					recordSlotRule = _slotRules[num2];
					if (_editable)
					{
						num = 20;
						continue;
					}
					goto IL_00e9;
				case 10:
					item_Dungeon_MatchRecord13 = item_Dungeon_MatchRecord11;
					flag3 = (CommissionPrepUtil.IsRunning() ? 1 : 0) == 0;
					break;
				case 8:
					flag2 = (byte)num7 != 0;
					((Item_Dungeon_MatchRecord)(item_Dungeon_MatchRecord6)).SetEditable(((_editable ? ((byte)1) : ((byte)0))) != 0);
					((Item_Dungeon_MatchRecord)(item_Dungeon_MatchRecord6)).SetUpperRow((((num2 % 2 == 0) ? ((byte)1) : ((byte)0))) != 0);
					((Item_Dungeon_MatchRecord)(item_Dungeon_MatchRecord6)).SetData((MemoryCardBriefData)(_cards[num2]), ((recordSlotRule.Locked ? ((byte)1) : ((byte)0))) != 0);
					if (_cards[num2] == null)
					{
						num = 23;
						continue;
					}
					goto IL_02e6;
				case 4:
					item_Dungeon_MatchRecord = item_Dungeon_MatchRecord2;
					obj2 = null;
					goto IL_03d0;
				case 0:
					num6 = 0;
					goto IL_0398;
				default:
					if (_recordItems == null)
					{
						return;
					}
					num = 18;
					continue;
				case 12:
				{
					flag = (byte)num5 != 0;
					Item_Dungeon_MatchRecord item_Dungeon_MatchRecord12 = item_Dungeon_MatchRecord6;
					if (!flag2)
					{
						item_Dungeon_MatchRecord2 = item_Dungeon_MatchRecord12;
						num = 4;
					}
					else
					{
						item_Dungeon_MatchRecord2 = item_Dungeon_MatchRecord12;
						num = 16;
					}
					continue;
				}
				case 19:
				{
					((Item_Dungeon_MatchRecord)(item_Dungeon_MatchRecord9)).SetLockedClickAction((System.Action)(obj5));
					Item_Dungeon_MatchRecord item_Dungeon_MatchRecord10 = item_Dungeon_MatchRecord6;
					if (!_editable)
					{
						item_Dungeon_MatchRecord11 = item_Dungeon_MatchRecord10;
						num = 3;
					}
					else
					{
						item_Dungeon_MatchRecord11 = item_Dungeon_MatchRecord10;
						num = 10;
					}
					continue;
				}
				case 6:
					((Item_Dungeon_MatchRecord)(item_Dungeon_MatchRecord6)).SetEmptyText((string)(recordSlotRule.EmptyText));
					goto IL_02e6;
				case 18:
					num4 = Math.Min(ExprUtility.Add((2018297415), (-2018297411)), ((PooledUIElementCollection<Item_Dungeon_MatchRecord>)(_recordItems)).Count);
					num2 = 0;
					goto IL_0133;
				case 2:
				{
					((Item_Dungeon_MatchRecord)(item_Dungeon_MatchRecord4)).SetAddAction((System.Action)(obj3));
					Item_Dungeon_MatchRecord item_Dungeon_MatchRecord5 = item_Dungeon_MatchRecord6;
					if (!_editable)
					{
						item_Dungeon_MatchRecord7 = item_Dungeon_MatchRecord5;
						num = 9;
					}
					else
					{
						item_Dungeon_MatchRecord7 = item_Dungeon_MatchRecord5;
						num = 15;
					}
					continue;
				}
				case 5:
					((Item_Dungeon_MatchRecord)(item_Dungeon_MatchRecord3)).SetDetailEnabled((((byte)num3)) != 0);
					goto IL_0252;
				case 1:
					{
						obj.slotIndex = num2;
						num = ((_cards[num2] != null) ? 7 : 11);
						continue;
					}
					IL_0133:
					num = 13;
					continue;
					IL_03d0:
					obj3 = obj2;
					item_Dungeon_MatchRecord4 = item_Dungeon_MatchRecord;
					num = 2;
					continue;
					IL_00e9:
					num = 0;
					continue;
					IL_03fc:
					obj5 = obj4;
					item_Dungeon_MatchRecord9 = item_Dungeon_MatchRecord8;
					num = 19;
					continue;
					IL_0252:
					num = 17;
					continue;
					IL_03a6:
					num5 = num8;
					num = 12;
					continue;
					IL_0398:
					num7 = num6;
					num = 8;
					continue;
					IL_02e6:
					num = 1;
					continue;
				}
				num3 = (flag3 ? 1 : 0);
				item_Dungeon_MatchRecord3 = item_Dungeon_MatchRecord13;
				num = 5;
			}
		}

		private static void ShowLockedSlotTips()
		{
			string text = YIUIL10N.GetText((300763));
			int num = 0;
			int num2 = 0;
			TraceRt.ViewEnter((333434320));
			UIHelper.ShowTips((string)(text), (TipsMode)(num), (num2));
			TraceRt.ViewExit();
		}

		private void RefreshRewardGroup()
		{
			int num = 1;
			RewardTextData item3 = default;
			int num4 = default;
			string title = default;
			string value = default;
			int item = default;
			int item2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((RecordViewBase)(this)).u_UIGroup_RecordText == null)
					{
						return;
					}
					break;
				case 0:
				{
					List<(int, int)> list = CultivationViewUtil.GetMemoryCardSumValues((IEnumerable<MemoryCardBriefData>)(((RecordView)(this)).GetCards()));
					List<RewardTextData> list2 = new List<RewardTextData>();
					List<RewardTextData> list3 = new List<RewardTextData>();
					List<(int, int)>.Enumerator enumerator = list.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00b7:
							num = 3;
							while (true)
							{
								int num2;
								switch (num)
								{
								case 2:
									list3.Add(item3);
									break;
								case 3:
									if (enumerator.MoveNext())
									{
										num = 6;
										continue;
									}
									goto end_IL_006d;
								case 5:
								{
									Item_Reward_TextBase.ETextColot state = (Item_Reward_TextBase.ETextColot)num4;
									item3 = new RewardTextData(title, value, state);
									num = ((item > 5) ? 2 : 7);
									continue;
								}
								case 0:
									if (item2 >= 0)
									{
										num = 4;
										continue;
									}
									num2 = 2;
									goto IL_01a5;
								case 7:
									list2.Add(item3);
									break;
								default:
								{
									(int, int) current = enumerator.Current;
									item = current.Item1;
									item2 = current.Item2;
									int num3 = item;
									title = CultivationViewUtil.GetMemoryCardEffectName((Cfg.Memorycard.StateEffectType)(num3));
									value = CultivationViewUtil.GetMemoryCardEffectSignedValue((Cfg.Memorycard.StateEffectType)(num3), (item2), (((byte)(0))) != 0);
									num = ((item2 > 0) ? 1 : 0);
									continue;
								}
								case 4:
									num2 = 0;
									goto IL_01a5;
								case 1:
									{
										num2 = 1;
										goto IL_01a5;
									}
									IL_01a5:
									num4 = num2;
									num = 5;
									continue;
								}
								goto IL_00b7;
								continue;
								end_IL_006d:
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
					((Group_RecordText)(((RecordViewBase)(this)).u_UIGroup_RecordText)).SetData((List<RewardTextData>)(list2), (List<RewardTextData>)(list3));
					return;
				}
				}
				num = 0;
			}
		}

		static RecordView()
		{
			int[] array = new int[ExprUtility.Add((2018297415), (-2018297411))];
			EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array, __ldtoken(<PrivateImplementationDetails>.A061CE9139336130067EEC95F8D06A30D43D5786D46FC9FC4074B6FD2988765E), 16, 178, -1851061685);
			ShowDelayFrames = array;
			int[] array2 = new int[ExprUtility.Add((2018297415), (-2018297411))];
			EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array2, __ldtoken(<PrivateImplementationDetails>.FBAA5C83C090787B6FC6378FA040BB03AC8F69DB274D14973A6A66A51CE9E543), 16, 16, -525862971);
			HideDelayFrames = array2;
		}
	}
}
