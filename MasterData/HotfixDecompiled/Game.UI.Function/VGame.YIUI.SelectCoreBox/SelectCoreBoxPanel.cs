namespace VGame.YIUI.SelectCoreBox
{
	[PanelEvent]
	public sealed class SelectCoreBoxPanel : SelectCoreBoxPanelBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ConfirmAsync>d__20 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SelectCoreBoxPanel <>4__this;

			public int itemIndex;

			private object <>7__wrap1;

			private int <>7__wrap2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SelectCoreBoxPanel selectCoreBoxPanel = <>4__this;
				try
				{
					int index = default;
					PVPArenaComponent pVPArenaComponent = default;
					int num2;
					if (num != 0)
					{
						num2 = 0;
						while (true)
						{
							switch (num2)
							{
							case 3:
								if (!selectCoreBoxPanel._confirming)
								{
									num2 = 5;
									continue;
								}
								goto end_IL_002b;
							case 1:
								break;
							case 2:
								selectCoreBoxPanel._confirming = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								if (itemIndex < ((PooledUIElementCollection<Item_SelectCoreBox>)(selectCoreBoxPanel.itemList)).Count)
								{
									num2 = 4;
									continue;
								}
								goto IL_01a6;
							case 6:
								if (itemIndex < selectCoreBoxPanel.dataList.Count)
								{
									num2 = 2;
									continue;
								}
								goto end_IL_002b;
							default:
								goto IL_0158;
							case 5:
								if (itemIndex >= ExprUtility.Multiply((-1691519837), (0)))
								{
									num2 = 6;
									continue;
								}
								goto end_IL_002b;
							case 4:
								{
									((ETTask)(((Item_SelectCoreBox)(((PooledUIElementCollection<Item_SelectCoreBox>)(selectCoreBoxPanel.itemList))[(itemIndex)])).PlayConfirmAnim())).Coroutine();
									goto IL_01a6;
								}
								IL_01a6:
								num2 = 1;
								continue;
							}
							break;
							IL_0158:
							if (num != (1))
							{
								num2 = 3;
								continue;
							}
							goto IL_045a;
						}
						((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideWaitEventNotify
						{
							Key = "SelectCoreBox_confirm_click"
						}));
						index = selectCoreBoxPanel.dataList[itemIndex].Index;
						pVPArenaComponent = ((Entity)(YIUIComponent.ClientScene)).PVPArenaComp();
						<>7__wrap1 = null;
						<>7__wrap2 = ExprUtility.Multiply((-1691519837), (0));
					}
					ETTask eTTask = default;
					object obj2 = default;
					try
					{
						num2 = ((num != 0) ? 1 : 2);
						while (true)
						{
							switch (num2)
							{
							case 0:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 2:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_028c;
							default:
								eTTask = ((ETTask)(((PVPArenaComponent)(pVPArenaComponent)).OnCoreBoxSelected((index)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_028c;
							case 3:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_028c:
								num2 = 3;
								continue;
							}
							break;
						}
					}
					catch (object obj)
					{
						obj2 = 0 switch
						{
							_ => <>7__wrap1 = obj, 
						};
					}
					num2 = 0;
					goto IL_0312;
					IL_0312:
					Exception source = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							ExceptionDispatchInfo.Capture(source).Throw();
							goto IL_03e6;
						default:
							eTTask = ((ETTask)(((BasePanel)(selectCoreBoxPanel)).CloseAsync((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_03da;
						case 7:
						{
							Exception obj3 = obj2 as Exception;
							if (obj3 == null)
							{
								source = obj3;
								num2 = 5;
							}
							else
							{
								source = obj3;
								num2 = 6;
							}
							continue;
						}
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03da;
						case 5:
							throw obj2;
						case 2:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							((ETTask)(eTTask)).GetResult();
							obj2 = <>7__wrap1;
							if (obj2 != null)
							{
								num2 = 7;
								continue;
							}
							goto IL_03e6;
						case 1:
							{
								<>7__wrap1 = null;
								break;
							}
							IL_03e6:
							num2 = 1;
							continue;
							IL_03da:
							num2 = 4;
							continue;
						}
						break;
					}
					goto end_IL_002b;
					IL_045a:
					num2 = 3;
					goto IL_0312;
					end_IL_002b:;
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
		private struct <EnterMainEntranceAsync>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SelectCoreBoxPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SelectCoreBoxPanel selectCoreBoxPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 5 : 4);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(PVPSettlePresentation.BackToEntranceAsync((0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0145;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0145;
						default:
							num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 6);
							continue;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ef;
						case 1:
							eTTask = ((ETTask)(((BasePanel)(selectCoreBoxPanel)).CloseAsync((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00ef;
						case 2:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00ef:
							num2 = 3;
							continue;
							IL_0145:
							num2 = 7;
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
		private struct <OnOpen>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public SelectCoreBoxPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SelectCoreBoxPanel selectCoreBoxPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 10 : 9);
					ETTask<YIUIAsyncMatchResult> eTTask2 = default;
					ETTask eTTask = default;
					ZoneArenaMainInfo zoneArenaMainInfo = default;
					PVPArenaComponent pVPArenaComponent = default;
					object obj2 = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 10:
							eTTask2 = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01dd;
						case 13:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 1:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 11:
							flag = (byte)(0) != 0;
							break;
						case 0:
							if (((RepeatedField<ZoneArenaRandomCellBoxItem>)(((ZoneArenaMainInfo)(zoneArenaMainInfo)).RandomCellBoxList)).Count > ExprUtility.Multiply((-1691519837), (0)))
							{
								num2 = 2;
								continue;
							}
							goto IL_01ae;
						case 5:
							num2 = ((((ETTask<YIUIAsyncMatchResult>)(eTTask2)).GetResult() != YIUIAsyncMatchResult.Committed) ? 11 : 8);
							continue;
						case 14:
						{
							List<PVPRandomCoreBoxOption> randomCoreBoxOptions = ((PVPArenaComponent)(pVPArenaComponent)).BalanceComp().RandomCoreBoxOptions;
							selectCoreBoxPanel.selectedIndex = -1;
							selectCoreBoxPanel._confirming = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							((SelectCoreBoxPanel)(selectCoreBoxPanel)).BuildDataList((List<PVPRandomCoreBoxOption>)(randomCoreBoxOptions));
							eTTask2 = ((ETTask<YIUIAsyncMatchResult>)(((SelectCoreBoxPanel)(selectCoreBoxPanel)).RefreshItemList())).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask2)).IsCompleted)
							{
								num2 = 13;
								continue;
							}
							goto IL_01dd;
						}
						default:
							num2 = ((num == (1)) ? 6 : 3);
							continue;
						case 12:
							if (obj2 != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_01ae;
						case 2:
							((PVPArenaComponent)(pVPArenaComponent)).GetRandomCoreBoxList((ZoneArenaMainInfo)(zoneArenaMainInfo));
							goto IL_01ae;
						case 7:
							obj = ((ZoneArenaMainInfo)(zoneArenaMainInfo)).RandomCellBoxList;
							goto IL_0456;
						case 8:
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((0x38EDCA40 ^ 955104327), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
							YIUIMatchUIElementHelper.PlayElementsAnim((IReadOnlyList<Item_SelectCoreBox>)(selectCoreBoxPanel.itemList), (RectTransform)(((SelectCoreBoxPanelBase)(selectCoreBoxPanel)).u_ComSelectCoreBoxListYIUIMatchUIElementSlot.rectTransform), (UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0))));
							((VGameToggleGroup)(((SelectCoreBoxPanelBase)(selectCoreBoxPanel)).u_ComSelectCoreBoxListVGameToggleGroup)).RefreshButtons();
							((TMP_Text)(((SelectCoreBoxPanelBase)(selectCoreBoxPanel)).u_ComText_TitleTextMeshProUGUI)).SetText((string)(Lang.GetText((302147), (((byte)(0))) != 0)), (((byte)(1))) != 0);
							((TMP_Text)(((SelectCoreBoxPanelBase)(selectCoreBoxPanel)).u_ComText_TipTextMeshProUGUI)).SetText((string)(Lang.GetText((302129), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0149;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0149;
						case 3:
							pVPArenaComponent = ((Entity)(YIUIComponent.ClientScene)).PVPArenaComp();
							zoneArenaMainInfo = ((PVPArenaComponent)(pVPArenaComponent)).ArenaMainInfo;
							if (zoneArenaMainInfo == null)
							{
								obj = null;
								goto IL_0456;
							}
							num2 = 7;
							continue;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0149:
							num2 = 4;
							continue;
							IL_0456:
							obj2 = obj;
							num2 = 12;
							continue;
							IL_01dd:
							num2 = 5;
							continue;
							IL_01ae:
							num2 = 14;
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

		private const string GuideKeySelectItem = "SelectCoreBox_item_click";

		private const string GuideKeyConfirm = "SelectCoreBox_confirm_click";

		private const int SoundPopup = 30215;

		private const int SoundConfirmClick = 30063;

		private const int SoundSelectBox = 30059;

		private PooledUIElementCollection<Item_SelectCoreBox> itemList;

		private List<SelectCoreBoxItemData> dataList = new List<SelectCoreBoxItemData>();

		private int selectedIndex = -1;

		private bool _confirming;

		protected override void Initialize()
		{
			itemList = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_SelectCoreBox>((UIBase)(this));
			((VGameToggleGroup)(((SelectCoreBoxPanelBase)(this)).u_ComSelectCoreBoxListVGameToggleGroup)).allowSwitchOff = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
			((VGameToggleGroup)(((SelectCoreBoxPanelBase)(this)).u_ComSelectCoreBoxListVGameToggleGroup)).OnSelectionChanged((Action<int>)(new Action<int>(OnToggleSelectionChanged)));
			((Btn_Battle_Back)(((SelectCoreBoxPanelBase)(this)).u_UIBtn_Battle_Back)).SetClickBack((System.Action)(new System.Action(OnBackAction)));
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
			int num = 2;
			PooledUIElementCollection<Item_SelectCoreBox> pooledUIElementCollection = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					((PooledUIElementCollection<Item_SelectCoreBox>)(pooledUIElementCollection)).Clear();
					return;
				}
				PooledUIElementCollection<Item_SelectCoreBox> pooledUIElementCollection2 = itemList;
				if (pooledUIElementCollection2 == null)
				{
					pooledUIElementCollection = pooledUIElementCollection2;
					num = 1;
				}
				else
				{
					pooledUIElementCollection = pooledUIElementCollection2;
					num = 0;
				}
			}
		}

		protected override void OnDestroy()
		{
			int num = 2;
			PooledUIElementCollection<Item_SelectCoreBox> pooledUIElementCollection = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = 1;
					continue;
				case 3:
					((PooledUIElementCollection<Item_SelectCoreBox>)(pooledUIElementCollection)).Dispose();
					goto case 0;
				case 1:
					itemList = null;
					return;
				}
				PooledUIElementCollection<Item_SelectCoreBox> pooledUIElementCollection2 = itemList;
				if (pooledUIElementCollection2 == null)
				{
					pooledUIElementCollection = pooledUIElementCollection2;
					num = 0;
				}
				else
				{
					pooledUIElementCollection = pooledUIElementCollection2;
					num = 3;
				}
			}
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

		private void OnBackAction()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_confirming)
					{
						return;
					}
					break;
				case 0:
					((ETTask)(((SelectCoreBoxPanel)(this)).EnterMainEntranceAsync())).Coroutine();
					return;
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<EnterMainEntranceAsync>d__16))]
		private unsafe ETTask EnterMainEntranceAsync()
		{
			<EnterMainEntranceAsync>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void BuildDataList(List<PVPRandomCoreBoxOption> options)
		{
			int num2 = default;
			PVPRandomCoreBoxOption pVPRandomCoreBoxOption = default;
						goto __obf_state_260_default;
			__obf_state_260_0:
				if (num2 >= options.Count)
				{
					return;
				}
				goto __obf_state_260_3;
			__obf_state_260_1:
				num2 = 0;
				goto IL_0069;
			__obf_state_260_default:
				dataList.Clear();
				if (options == null)
				{
					return;
				}
				goto __obf_state_260_1;
			__obf_state_260_4:
				if (pVPRandomCoreBoxOption.CellBoxId > 0)
				{
					goto __obf_state_260_2;
				}
				goto IL_0071;
			__obf_state_260_2:
				dataList.Add(new SelectCoreBoxItemData
				{
					Index = num2,
					CoreBoxId = pVPRandomCoreBoxOption.CellBoxId,
					ChessCards = SelectCoreBoxPanel.BuildChessCards((List<PVPRandomCoreBoxChess>)(pVPRandomCoreBoxOption.ChessCards)),
					OnConfirm = OnItemConfirm
				});
				goto IL_0071;
			__obf_state_260_5:
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0069;
			__obf_state_260_3:
				{
					pVPRandomCoreBoxOption = options[num2];
					if (pVPRandomCoreBoxOption != null)
					{
						goto __obf_state_260_4;
					}
					goto IL_0071;
				}
			IL_0069:
				goto __obf_state_260_0;
			IL_0071:
				goto __obf_state_260_5;


		}

		private static List<SelectCoreBoxChessData> BuildChessCards(List<PVPRandomCoreBoxChess> cards)
		{
			int num = 2;
			List<SelectCoreBoxChessData> list3 = default;
			SelectCoreBoxChessData item = default;
			PVPRandomCoreBoxChess pVPRandomCoreBoxChess = default;
			ref SelectCoreBoxChessData reference2 = default;
			List<SelectCoreBoxChessData> list2 = default;
			int num3 = default;
			List<SelectCoreBoxChessData> list6 = default;
			ref SelectCoreBoxChessData reference3 = default;
			int level = default;
			while (true)
			{
				List<SelectCoreBoxChessData> list;
				ref SelectCoreBoxChessData reference;
				int num2;
				switch (num)
				{
				case 4:
				{
					List<SelectCoreBoxChessData> list4 = list3;
					item = new SelectCoreBoxChessData
					{
						ItemId = pVPRandomCoreBoxChess.ItemId
					};
					if (pVPRandomCoreBoxChess.Level <= ExprUtility.Multiply((-1691519837), (0)))
					{
						reference2 = ref item;
						list2 = list4;
						num = 5;
					}
					else
					{
						reference2 = ref item;
						list2 = list4;
						num = 9;
					}
					continue;
				}
				case 3:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0090;
				case 0:
				{
					List<SelectCoreBoxChessData> list5 = list6;
					reference3.Level = level;
					list5.Add(item);
					goto IL_0149;
				}
				default:
					list3 = new List<SelectCoreBoxChessData>();
					if (cards != null)
					{
						num = 3;
						continue;
					}
					return list3;
				case 1:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0090;
				case 6:
					pVPRandomCoreBoxChess = cards[num3];
					if (pVPRandomCoreBoxChess != null)
					{
						num = 10;
						continue;
					}
					goto IL_0149;
				case 8:
					if (num3 < cards.Count)
					{
						num = 7;
						continue;
					}
					break;
				case 9:
					list = list2;
					reference = ref reference2;
					num2 = pVPRandomCoreBoxChess.Level;
					goto IL_01b6;
				case 10:
					if (pVPRandomCoreBoxChess.ItemId > 0)
					{
						num = 4;
						continue;
					}
					goto IL_0149;
				case 7:
					if (list3.Count >= 3)
					{
						break;
					}
					num = 6;
					continue;
				case 5:
					{
						list = list2;
						reference = ref reference2;
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_01b6;
					}
					IL_01b6:
					level = num2;
					reference3 = ref reference;
					list6 = list;
					num = 0;
					continue;
					IL_0149:
					num = 1;
					continue;
					IL_0090:
					num = 8;
					continue;
				}
				break;
			}
			return list3;
		}

		private void OnItemConfirm()
		{
						goto __obf_state_261_default;
			__obf_state_261_default:
				if (selectedIndex >= 0)
				{
					goto __obf_state_261_2;
				}
				return;
			__obf_state_261_2:
				if (selectedIndex >= dataList.Count)
				{
					return;
				}
				goto __obf_state_261_1;
			__obf_state_261_1:
				((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30063), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
				((ETTask)(((SelectCoreBoxPanel)(this)).ConfirmAsync((selectedIndex)))).Coroutine();
				return;


		}

		[AsyncStateMachine(typeof(<ConfirmAsync>d__20))]
		private unsafe ETTask ConfirmAsync(int itemIndex)
		{
			<ConfirmAsync>d__20 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.itemIndex = itemIndex;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private ETTask<YIUIAsyncMatchResult> RefreshItemList()
		{
			return YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<SelectCoreBoxItemData>)(dataList), (PooledUIElementCollection<Item_SelectCoreBox>)(itemList), (Action<SelectCoreBoxItemData, Item_SelectCoreBox, int>)(new Action<SelectCoreBoxItemData, Item_SelectCoreBox, int>(SetSelectCoreBoxItemData)), (RectTransform)(((SelectCoreBoxPanelBase)(this)).u_ComSelectCoreBoxListYIUIMatchUIElementSlot.rectTransform), (default));
		}

		private void SetSelectCoreBoxItemData(SelectCoreBoxItemData data, Item_SelectCoreBox item, int idx)
		{
			((Item_SelectCoreBox)(item)).SetSlotObjectName((idx));
			((Item_SelectCoreBox)(item)).SetData((data));
			((Item_SelectCoreBox)(item)).SetSelected((((byte)(0))) != 0);
		}

		private void OnToggleSelectionChanged(int index)
		{
			int num = 1;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num3 = selectedIndex;
					selectedIndex = index;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_02c2;
				case 10:
					if (num3 < ((PooledUIElementCollection<Item_SelectCoreBox>)(itemList)).Count)
					{
						num = 11;
						break;
					}
					goto IL_0127;
				case 3:
					if (index < ((PooledUIElementCollection<Item_SelectCoreBox>)(itemList)).Count)
					{
						num = 12;
						break;
					}
					goto IL_0150;
				case 5:
					((Item_SelectCoreBox)(((PooledUIElementCollection<Item_SelectCoreBox>)(itemList))[(num3)])).PlaySelectionAnim((((byte)(0))) != 0);
					goto IL_0127;
				case 4:
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideWaitEventNotify
					{
						Key = "SelectCoreBox_item_click"
					}));
					return;
				case 0:
					if (index >= 0)
					{
						num = 3;
						break;
					}
					goto IL_0150;
				case 11:
					if (num3 != index)
					{
						num = 5;
						break;
					}
					goto IL_0127;
				case 2:
					((Item_SelectCoreBox)(((PooledUIElementCollection<Item_SelectCoreBox>)(itemList))[(num2)])).SetSelected((((num2 == index) ? ((byte)1) : ((byte)0))) != 0);
					((Item_SelectCoreBox)(((PooledUIElementCollection<Item_SelectCoreBox>)(itemList))[(num2)])).SetSlotObjectName((num2));
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_02c2;
				case 12:
					if (index != num3)
					{
						num = 7;
						break;
					}
					goto IL_0150;
				case 6:
					if (index >= ExprUtility.Multiply((-1691519837), (0)) && index == 0)
					{
						num = 4;
						break;
					}
					return;
				case 9:
					if (num3 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 10;
						break;
					}
					goto IL_0127;
				case 8:
					num = ((num2 >= ((PooledUIElementCollection<Item_SelectCoreBox>)(itemList)).Count) ? 0 : 2);
					break;
				case 7:
					{
						((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30059), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
						((Item_SelectCoreBox)(((PooledUIElementCollection<Item_SelectCoreBox>)(itemList))[(index)])).PlaySelectionAnim((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						goto IL_0150;
					}
					IL_0150:
					num = 9;
					break;
					IL_02c2:
					num = 8;
					break;
					IL_0127:
					num = 6;
					break;
				}
			}
		}
	}
}
