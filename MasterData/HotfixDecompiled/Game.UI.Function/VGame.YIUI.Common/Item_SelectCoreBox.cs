namespace VGame.YIUI.Common
{
	public sealed class Item_SelectCoreBox : Item_SelectCoreBoxBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RefershExpCardList>d__21 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_SelectCoreBox <>4__this;

			public List<SelectCoreBoxChessData> chessCards;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_SelectCoreBox item_SelectCoreBox = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 11 : 17);
					List<Item_ExpCard_OriginData> list = default;
					Item_ExpCard_OriginData item_ExpCard_OriginData3 = default;
					Item_ExpCard_OriginData item_ExpCard_OriginData2 = default;
					PooledUIElementCollection<Item_ExpCard_Origin> pooledUIElementCollection = default;
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					SelectCoreBoxChessData selectCoreBoxChessData = default;
					int num3 = default;
					cfg.Board.CChess cChess = default;
					int num5 = default;
					List<Item_ExpCard_OriginData> list3 = default;
					Item_ExpCard_OriginData item_ExpCard_OriginData7 = default;
					Item_ExpCard_OriginData item_ExpCard_OriginData6 = default;
					int lv = default;
					while (true)
					{
						List<Item_ExpCard_OriginData> list2;
						Item_ExpCard_OriginData item_ExpCard_OriginData4;
						Item_ExpCard_OriginData item_ExpCard_OriginData5;
						int num4;
						int num6;
						switch (num2)
						{
						case 6:
							list2 = list;
							item_ExpCard_OriginData4 = item_ExpCard_OriginData3;
							item_ExpCard_OriginData5 = item_ExpCard_OriginData2;
							num4 = 1;
							goto IL_03ef;
						case 12:
							((PooledUIElementCollection<Item_ExpCard_Origin>)(pooledUIElementCollection)).Clear();
							break;
						case 9:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							num6 = 0;
							goto IL_03a1;
						default:
							item_SelectCoreBox.expCardDatas.Clear();
							num2 = ((chessCards != null) ? 0 : 8);
							continue;
						case 13:
							selectCoreBoxChessData = chessCards[num3];
							cChess = ItemHelper.GetChessCfgByItemID((selectCoreBoxChessData.ItemId));
							if (cChess != null)
							{
								num2 = 15;
								continue;
							}
							goto IL_0183;
						case 5:
							break;
						case 0:
							num6 = ((chessCards.Count > 0) ? 1 : 0);
							goto IL_03a1;
						case 7:
							if (num3 < chessCards.Count)
							{
								num2 = 4;
								continue;
							}
							goto IL_00b2;
						case 2:
							num3 = 0;
							goto IL_0241;
						case 18:
						{
							bool flag = (byte)num5 != 0;
							((GameObject)(((UnityEngine.Component)(((Item_SelectCoreBoxBase)(item_SelectCoreBox)).u_ComExpCardListYIUIMatchUIElementSlot.rectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
							num2 = ((!flag) ? 10 : 2);
							continue;
						}
						case 1:
						{
							List<Item_ExpCard_OriginData> list4 = list3;
							Item_ExpCard_OriginData item_ExpCard_OriginData8 = item_ExpCard_OriginData7;
							item_ExpCard_OriginData6.lv = lv;
							item_ExpCard_OriginData8.rarity = (int)((cfg.Board.CChess)(cChess)).Rarity;
							list4.Add(item_ExpCard_OriginData8);
							goto IL_0183;
						}
						case 3:
							list2 = list;
							item_ExpCard_OriginData4 = item_ExpCard_OriginData3;
							item_ExpCard_OriginData5 = item_ExpCard_OriginData2;
							num4 = selectCoreBoxChessData.Level;
							goto IL_03ef;
						case 4:
							if (item_SelectCoreBox.expCardDatas.Count < 3)
							{
								num2 = 13;
								continue;
							}
							goto IL_00b2;
						case 15:
						{
							List<Item_ExpCard_OriginData> expCardDatas = item_SelectCoreBox.expCardDatas;
							Item_ExpCard_OriginData item_ExpCard_OriginData = new Item_ExpCard_OriginData
							{
								confID = ((cfg.Board.CChess)(cChess)).Id
							};
							if (selectCoreBoxChessData.Level <= 0)
							{
								item_ExpCard_OriginData2 = item_ExpCard_OriginData;
								item_ExpCard_OriginData3 = item_ExpCard_OriginData;
								list = expCardDatas;
								num2 = 6;
							}
							else
							{
								item_ExpCard_OriginData2 = item_ExpCard_OriginData;
								item_ExpCard_OriginData3 = item_ExpCard_OriginData;
								list = expCardDatas;
								num2 = 3;
							}
							continue;
						}
						case 10:
						{
							PooledUIElementCollection<Item_ExpCard_Origin> expCardList = item_SelectCoreBox.expCardList;
							if (expCardList == null)
							{
								pooledUIElementCollection = expCardList;
								num2 = 5;
							}
							else
							{
								pooledUIElementCollection = expCardList;
								num2 = 12;
							}
							continue;
						}
						case 16:
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<Item_ExpCard_OriginData>)(item_SelectCoreBox.expCardDatas), (PooledUIElementCollection<Item_ExpCard_Origin>)(item_SelectCoreBox.expCardList), (Action<Item_ExpCard_OriginData, Item_ExpCard_Origin, int>)(new Action<Item_ExpCard_OriginData, Item_ExpCard_Origin, int>(item_SelectCoreBox.SetExpCardItemData)), (RectTransform)(((Item_SelectCoreBoxBase)(item_SelectCoreBox)).u_ComExpCardListYIUIMatchUIElementSlot.rectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_02e8;
						case 17:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02e8;
						case 14:
							num3 += 1;
							goto IL_0241;
						case 19:
							{
								((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
								break;
							}
							IL_02e8:
							num2 = 19;
							continue;
							IL_0183:
							num2 = 14;
							continue;
							IL_03ef:
							lv = num4;
							item_ExpCard_OriginData6 = item_ExpCard_OriginData5;
							item_ExpCard_OriginData7 = item_ExpCard_OriginData4;
							list3 = list2;
							num2 = 1;
							continue;
							IL_03a1:
							num5 = num6;
							num2 = 18;
							continue;
							IL_0241:
							num2 = 7;
							continue;
							IL_00b2:
							num2 = 16;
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
		private struct <RefreshCoreLogicList>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_SelectCoreBox <>4__this;

			public List<int> features;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_SelectCoreBox item_SelectCoreBox = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 5);
					PooledUIElementCollection<Item_CoreLogic_Small> pooledUIElementCollection = default;
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					int num3 = default;
					Item_CoreLogic item_CoreLogic = default;
					int num4 = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
						{
							PooledUIElementCollection<Item_CoreLogic_Small> coreLogicList = item_SelectCoreBox.coreLogicList;
							if (coreLogicList == null)
							{
								pooledUIElementCollection = coreLogicList;
								num2 = 6;
							}
							else
							{
								pooledUIElementCollection = coreLogicList;
								num2 = 8;
							}
							break;
						}
						case 5:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0215;
						case 3:
							num3 = 0;
							goto IL_01be;
						case 16:
							((Item_CoreLogic)(item_CoreLogic)).SetClickCallback((Action<Item_CoreLogic>)(null));
							((GameObject)(item_CoreLogic.OwnerGameObject)).SetActive((((byte)(0))) != 0);
							goto IL_0455;
						case 18:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							item_CoreLogic = item_SelectCoreBox.coreLogicItemList[num4];
							if (features != null)
							{
								num2 = 17;
								break;
							}
							goto IL_0221;
						case 17:
							if (num4 < features.Count)
							{
								num2 = 7;
								break;
							}
							goto IL_0221;
						case 10:
							if (features[num3] > 0)
							{
								num2 = 15;
								break;
							}
							goto IL_00fb;
						case 12:
							num4 = 0;
							goto IL_0118;
						case 8:
							((PooledUIElementCollection<Item_CoreLogic_Small>)(pooledUIElementCollection)).Clear();
							goto case 6;
						case 21:
							num3 += 1;
							goto IL_01be;
						default:
							item_SelectCoreBox.coreLogicIdList.Clear();
							if (features != null)
							{
								num2 = 3;
								break;
							}
							goto IL_00b5;
						case 7:
							if (features[num4] > 0)
							{
								num2 = 20;
								break;
							}
							goto IL_0221;
						case 20:
							((GameObject)(item_CoreLogic.OwnerGameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							((Item_CoreLogic)(item_CoreLogic)).SetData((features[num4]));
							((Item_CoreLogic)(item_CoreLogic)).SetClickCallback((Action<Item_CoreLogic>)(new Action<Item_CoreLogic>(item_SelectCoreBox.OnCoreLogicClick)));
							goto IL_0455;
						case 6:
							num2 = 12;
							break;
						case 11:
						{
							bool flag = item_SelectCoreBox.coreLogicIdList.Count > ExprUtility.Multiply((-1691519837), (0));
							((GameObject)(((UnityEngine.Component)(((Item_SelectCoreBoxBase)(item_SelectCoreBox)).u_ComCoreLogicListYIUIMatchUIElementSlot.rectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
							num2 = ((!flag) ? 0 : 13);
							break;
						}
						case 13:
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<int>)(item_SelectCoreBox.coreLogicIdList), (PooledUIElementCollection<Item_CoreLogic_Small>)(item_SelectCoreBox.coreLogicList), (Action<int, Item_CoreLogic_Small, int>)(new Action<int, Item_CoreLogic_Small, int>(item_SelectCoreBox.SetCoreLogicItemData)), (RectTransform)(((Item_SelectCoreBoxBase)(item_SelectCoreBox)).u_ComCoreLogicListYIUIMatchUIElementSlot.rectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 18;
								break;
							}
							goto IL_0215;
						case 4:
							if (num4 < item_SelectCoreBox.coreLogicItemList.Count)
							{
								num2 = 1;
								break;
							}
							goto end_IL_0037;
						case 19:
							((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
							goto case 6;
						case 15:
							item_SelectCoreBox.coreLogicIdList.Add(features[num3]);
							goto IL_00fb;
						case 9:
							num4 = ExprUtility.Add((num4), (1));
							goto IL_0118;
						case 14:
							{
								if (num3 < features.Count)
								{
									num2 = 10;
									break;
								}
								goto IL_00b5;
							}
							IL_0221:
							num2 = 16;
							break;
							IL_0455:
							num2 = 9;
							break;
							IL_01be:
							num2 = 14;
							break;
							IL_00b5:
							num2 = 11;
							break;
							IL_0118:
							num2 = 4;
							break;
							IL_00fb:
							num2 = 21;
							break;
							IL_0215:
							num2 = 19;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RefreshPooledLists>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_SelectCoreBox <>4__this;

			public SelectCoreBoxItemData data;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_SelectCoreBox item_SelectCoreBox = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 11);
					ETTask eTTask = default;
					cfg.Board.CBoard cBoard = default;
					Item_SelectCoreBox item_SelectCoreBox4 = default;
					Item_SelectCoreBox item_SelectCoreBox2 = default;
					object obj = default;
					while (true)
					{
						Item_SelectCoreBox item_SelectCoreBox3;
						object obj2;
						switch (num2)
						{
						case 8:
							eTTask = ((ETTask)(((Item_SelectCoreBox)(item_SelectCoreBox)).RefershExpCardList((List<SelectCoreBoxChessData>)(data.ChessCards)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_00a8;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_011e;
						case 4:
						{
							int num3 = Item_SelectCoreBox.ResolveBoardId((data.CoreBoxId));
							cBoard = ((cfg.Board.TbBoard)(((Tables)(CfgManager.tables)).TbBoard)).GetOrDefault((num3));
							if (cBoard == null)
							{
								item_SelectCoreBox4 = item_SelectCoreBox;
								num2 = 3;
							}
							else
							{
								item_SelectCoreBox4 = item_SelectCoreBox;
								num2 = 0;
							}
							continue;
						}
						case 3:
							item_SelectCoreBox3 = item_SelectCoreBox4;
							obj2 = null;
							goto IL_02ac;
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 10:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							item_SelectCoreBox3 = item_SelectCoreBox4;
							obj2 = ((cfg.Board.CBoard)(cBoard)).BoardFeatures;
							goto IL_02ac;
						default:
							num2 = ((num != (1)) ? 8 : 5);
							continue;
						case 11:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a8;
						case 2:
							((ETTask)(eTTask)).GetResult();
							if ((UnityEngine.Object)(item_SelectCoreBox.OwnerGameObject) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 4;
							continue;
						case 9:
							eTTask = ((ETTask)(((Item_SelectCoreBox)(item_SelectCoreBox2)).RefreshCoreLogicList((List<int>)(obj)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_011e;
						case 6:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00a8:
							num2 = 2;
							continue;
							IL_011e:
							num2 = 6;
							continue;
							IL_02ac:
							obj = obj2;
							item_SelectCoreBox2 = item_SelectCoreBox3;
							num2 = 9;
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

		private const string TextBtn = "确认选择";

		private const int SoundConfirm = 30213;

		private const int SoundSwitch = 30214;

		private const int SoundClickCard = 30061;

		private const int SoundCardPopup = 30077;

		private List<Item_ExpCard_OriginData> expCardDatas = new List<Item_ExpCard_OriginData>(3);

		private PooledUIElementCollection<Item_ExpCard_Origin> expCardList;

		private PooledUIElementCollection<Item_CoreLogic_Small> coreLogicList;

		private List<int> coreLogicIdList = new List<int>();

		private List<Item_CoreLogic> coreLogicItemList = new List<Item_CoreLogic>();

		protected override void Initialize()
		{
			coreLogicList = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_CoreLogic_Small>((UIBase)(this));
			expCardList = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_ExpCard_Origin>((UIBase)(this));
			coreLogicItemList = new List<Item_CoreLogic>
			{
				((Item_SelectCoreBoxBase)(this)).u_UIItem_CoreLogic,
				((Item_SelectCoreBoxBase)(this)).u_UIItem_CoreLogic_1,
				((Item_SelectCoreBoxBase)(this)).u_UIItem_CoreLogic_2
			};
			((Btn_Battle_CommonBig)(((Item_SelectCoreBoxBase)(this)).u_UIBtn_Battle_CommonBig)).SetText((string)("确认选择"));
			((Btn_Battle_CommonBigBase)(((Item_SelectCoreBoxBase)(this)).u_UIBtn_Battle_CommonBig)).ApplyStatetype((Btn_Battle_CommonBigBase.Etype)(0));
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
			int num = 4;
			PooledUIElementCollection<Item_ExpCard_Origin> pooledUIElementCollection = default;
			PooledUIElementCollection<Item_CoreLogic_Small> pooledUIElementCollection3 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return;
				case 5:
				{
					PooledUIElementCollection<Item_ExpCard_Origin> pooledUIElementCollection4 = expCardList;
					if (pooledUIElementCollection4 == null)
					{
						pooledUIElementCollection = pooledUIElementCollection4;
						num = 3;
					}
					else
					{
						pooledUIElementCollection = pooledUIElementCollection4;
						num = 0;
					}
					break;
				}
				case 1:
					((PooledUIElementCollection<Item_CoreLogic_Small>)(pooledUIElementCollection3)).Clear();
					goto case 2;
				default:
				{
					PooledUIElementCollection<Item_CoreLogic_Small> pooledUIElementCollection2 = coreLogicList;
					if (pooledUIElementCollection2 == null)
					{
						pooledUIElementCollection3 = pooledUIElementCollection2;
						num = 2;
					}
					else
					{
						pooledUIElementCollection3 = pooledUIElementCollection2;
						num = 1;
					}
					break;
				}
				case 2:
					num = 5;
					break;
				case 0:
					((PooledUIElementCollection<Item_ExpCard_Origin>)(pooledUIElementCollection)).Clear();
					return;
				}
			}
		}

		protected override void OnDestroy()
		{
			int num = 3;
			PooledUIElementCollection<Item_CoreLogic_Small> pooledUIElementCollection2 = default;
			PooledUIElementCollection<Item_ExpCard_Origin> pooledUIElementCollection3 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					((PooledUIElementCollection<Item_CoreLogic_Small>)(pooledUIElementCollection2)).Dispose();
					goto case 2;
				case 4:
					num = 1;
					break;
				case 0:
					((PooledUIElementCollection<Item_ExpCard_Origin>)(pooledUIElementCollection3)).Dispose();
					goto case 4;
				case 2:
					num = 5;
					break;
				case 5:
				{
					coreLogicList = null;
					PooledUIElementCollection<Item_ExpCard_Origin> pooledUIElementCollection4 = expCardList;
					if (pooledUIElementCollection4 == null)
					{
						pooledUIElementCollection3 = pooledUIElementCollection4;
						num = 4;
					}
					else
					{
						pooledUIElementCollection3 = pooledUIElementCollection4;
						num = 0;
					}
					break;
				}
				default:
				{
					PooledUIElementCollection<Item_CoreLogic_Small> pooledUIElementCollection = coreLogicList;
					if (pooledUIElementCollection == null)
					{
						pooledUIElementCollection2 = pooledUIElementCollection;
						num = 2;
					}
					else
					{
						pooledUIElementCollection2 = pooledUIElementCollection;
						num = 6;
					}
					break;
				}
				case 1:
					expCardList = null;
					return;
				}
			}
		}

		public void SetData(SelectCoreBoxItemData data)
		{
			int num = 1;
			cfg.Board.CBoard cBoard = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					((Btn_Battle_CommonBig)(((Item_SelectCoreBoxBase)(this)).u_UIBtn_Battle_CommonBig)).SetOnClick((System.Action)(data.OnConfirm));
					((ETTask)(((Item_SelectCoreBox)(this)).RefreshPooledLists((data)))).Coroutine();
					int num2 = Item_SelectCoreBox.ResolveBoardId((data.CoreBoxId));
					cBoard = ((cfg.Board.TbBoard)(((Tables)(CfgManager.tables)).TbBoard)).GetOrDefault((num2));
					if (cBoard == null)
					{
						return;
					}
					break;
				}
				case 0:
					((TMP_Text)(((Item_SelectCoreBoxBase)(this)).u_ComTxt_NameTextMeshProUGUI)).SetText((string)(((cfg.Board.CBoard)(cBoard)).BoardDisplayName), (((byte)(1))) != 0);
					((ETTask)(((Image)(((Item_SelectCoreBoxBase)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(((cfg.Board.CBoard)(cBoard)).BoardIcon), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
					((UIStateBinder)(((Item_SelectCoreBoxBase)(this)).u_ComRarity)).ApplyState(((int)((cfg.Board.CBoard)(cBoard)).Rarity));
					return;
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<RefreshPooledLists>d__16))]
		private unsafe ETTask RefreshPooledLists(SelectCoreBoxItemData data)
		{
			<RefreshPooledLists>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static int ResolveBoardId(int cellBoxId)
		{
			int num = 2;
			CRandomCellBox cRandomCellBox = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((CRandomCellBox)(cRandomCellBox)).CellboxId;
				default:
					cRandomCellBox = ((TbRandomCellBox)(((Tables)(CfgManager.tables)).TbRandomCellBox)).GetOrDefault((cellBoxId));
					if (cRandomCellBox != null)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					if (((CRandomCellBox)(cRandomCellBox)).CellboxId > 0)
					{
						num = 1;
						continue;
					}
					break;
				}
				break;
			}
			return cellBoxId;
		}

		[AsyncStateMachine(typeof(<RefreshCoreLogicList>d__18))]
		private unsafe ETTask RefreshCoreLogicList(List<int> features)
		{
			<RefreshCoreLogicList>d__18 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.features = features;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetCoreLogicItemData(int featureId, Item_CoreLogic_Small item, int idx)
		{
			((Item_CoreLogic_Small)(item)).SetData((featureId));
		}

		private void OnCoreLogicClick(Item_CoreLogic item)
		{
			int num = 0;
			CFeature cFeature = default;
			while (true)
			{
				switch (num)
				{
				default:
					cFeature = ((TBFeature)(((Tables)(CfgManager.tables)).TBFeature)).GetOrDefault((((Item_CoreLogic)(item)).FeatureId));
					if (cFeature == null)
					{
						return;
					}
					break;
				case 1:
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Panel_SmallTipsPanel, RectTransform, string, string>((RectTransform)(item.OwnerRectTransform), (string)(FeatureDescription.GetTextWithLogicHint((CFeature)(cFeature), (string)(FeatureDescription.GetCoreBoxTipTemplate((CFeature)(cFeature))), (null))), (string)(((CFeature)(cFeature)).Name), (EWindowOpenOption)(0)))).Coroutine();
					return;
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<RefershExpCardList>d__21))]
		private unsafe ETTask RefershExpCardList(List<SelectCoreBoxChessData> chessCards)
		{
			<RefershExpCardList>d__21 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.chessCards = chessCards;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetExpCardItemData(Item_ExpCard_OriginData data, Item_ExpCard_Origin item, int idx)
		{
			((Item_ExpCard_Origin)(item)).UpdateData((Item_ExpCard_OriginData)(data));
			((Item_ExpCard_Origin)(item)).SetClickCallback((Action<Item_ExpCard_Origin, Item_ExpCard_OriginData>)(new Action<Item_ExpCard_Origin, Item_ExpCard_OriginData>(OnExpCardClick)));
		}

		private void OnExpCardClick(Item_ExpCard_Origin cardItem, Item_ExpCard_OriginData data)
		{
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30061), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Add((-1135347418), (1135377495))), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Popup_ExpCardPanel, Popup_ExpCardPanelData>((Popup_ExpCardPanelData)(new Popup_ExpCardPanelData
			{
				confID = data.confID,
				lv = data.lv,
				rarity = data.rarity,
				rt = cardItem.OwnerRectTransform,
				ShowStars = ((byte)(0) != 0)
			}), (EWindowOpenOption)(0)))).Coroutine();
		}

		public void SetSlotObjectName(int slotIndex)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(OwnerGameObject) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					((UnityEngine.Object)(OwnerGameObject)).name = (string)("Item_SelectCoreBox_" + (slotIndex + ExprUtility.Xor((-2097817526), (-2097817525))));
					return;
				}
				num = 0;
			}
		}

		public void SetSelected(bool isSelected)
		{
			((VGameToggle)(((Item_SelectCoreBoxBase)(this)).u_ComPnl_BoxVGameToggle)).isOn = ((isSelected ? ((byte)1) : ((byte)0))) != 0;
		}

		public void PlaySelectionAnim(bool selected)
		{
			int num;
			if (selected)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_002f;
			IL_002f:
			num = 3;
			goto IL_0008;
			IL_0008:
			Item_SelectCoreBox item_SelectCoreBox3 = default;
			Item_SelectCoreBox item_SelectCoreBox = default;
			object obj = default;
			while (true)
			{
				Item_SelectCoreBox item_SelectCoreBox2;
				string text;
				switch (num)
				{
				case 3:
					if (!selected)
					{
						item_SelectCoreBox3 = this;
						num = 1;
					}
					else
					{
						item_SelectCoreBox3 = this;
						num = 2;
					}
					continue;
				case 1:
					item_SelectCoreBox2 = item_SelectCoreBox3;
					text = "UI_Item_SelectCoreBox_Selected";
					goto IL_00af;
				case 2:
					item_SelectCoreBox2 = item_SelectCoreBox3;
					text = "UI_Item_SelectCoreBox_Pressed";
					goto IL_00af;
				case 0:
					{
						((ETTask)(((UIBase)(item_SelectCoreBox)).PlayByCustomAnimEvent((string)(obj)))).Coroutine();
						return;
					}
					IL_00af:
					obj = text;
					item_SelectCoreBox = item_SelectCoreBox2;
					num = 0;
					continue;
				}
				break;
			}
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Add((287663801), (-287633587))), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
			goto IL_002f;
		}

		public ETTask PlayConfirmAnim()
		{
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30213), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
			return ((UIBase)(this)).PlayByCustomAnimEvent((string)("UI_Item_SelectCoreBox_confirm"));
		}
	}
}
