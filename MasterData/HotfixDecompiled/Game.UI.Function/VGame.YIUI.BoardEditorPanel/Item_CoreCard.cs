namespace VGame.YIUI.BoardEditorPanel
{
	public sealed class Item_CoreCard : Item_CoreCardBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <AsyncOnClickRefresh>d__24 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_CoreCard <>4__this;

			private ReflectionCardShopComponent <shopComp>5__2;

			private int <instanceID>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_CoreCard item_CoreCard = <>4__this;
				try
				{
					int num2 = 0;
					ETTask<bool> eTTask2 = default;
					int num3 = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							item_CoreCard._refreshing = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							break;
						case 3:
							if ((UnityEngine.Object)(((Item_CoreCardBase)(item_CoreCard)).u_ComItem_CoreCardChessSlot.chess) == (UnityEngine.Object)(null))
							{
								goto end_IL_0032;
							}
							num2 = 2;
							continue;
						case 1:
							if (item_CoreCard._refreshing)
							{
								goto end_IL_0032;
							}
							num2 = 3;
							continue;
						default:
							if ((uint)num > (uint)(1))
							{
								num2 = 1;
								continue;
							}
							break;
						}
						try
						{
							num2 = ((num == 0) ? 5 : 14);
							while (true)
							{
								switch (num2)
								{
								case 9:
									<shopComp>5__2 = ((Entity)(YIUIComponent.ClientScene)).ReflectionCardShopComp();
									<instanceID>5__3 = ((ChessPiece)(((Item_CoreCardBase)(item_CoreCard)).u_ComItem_CoreCardChessSlot.chess)).confInfo.instanceID;
									eTTask2 = ((ETTask<bool>)(((ReflectionCardShopComponent)(<shopComp>5__2)).RequestReflectionCardRefresh((<instanceID>5__3)))).GetAwaiter();
									if (!((ETTask<bool>)(eTTask2)).IsCompleted)
									{
										num2 = 6;
										continue;
									}
									goto IL_02fd;
								case 2:
									if (num3 >= <shopComp>5__2.ShopCards.Count)
									{
										goto IL_03a3;
									}
									num2 = 0;
									continue;
								case 5:
									eTTask2 = (ETTask<bool>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_02fd;
								case 13:
									num3 += 1;
									goto IL_0268;
								default:
									num2 = ((num == (1)) ? 3 : 9);
									continue;
								case 10:
								{
									ChessSaveInfo chessSaveInfo = ReflectionCardShopComponentSystem.GetChessSaveInfo((ReflectionShopCardData)(<shopComp>5__2.ShopCards[num3]));
									((ChessSlot)(((Item_CoreCardBase)(item_CoreCard)).u_ComItem_CoreCardChessSlot)).SetChess((((Item_CoreCardBase)(item_CoreCard)).u_ComItem_CoreCardChessSlot.slotIdx), (chessSaveInfo), (((byte)(0))) != 0);
									goto IL_03a3;
								}
								case 3:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_03b4;
								case 4:
									num = (<>1__state = 1);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 6:
									num = (<>1__state = 0);
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
									return;
								case 8:
									if (<shopComp>5__2.ShopCards == null)
									{
										break;
									}
									num2 = 11;
									continue;
								case 0:
									num2 = ((<shopComp>5__2.ShopCards[num3].InstanceID == <instanceID>5__3) ? 10 : 13);
									continue;
								case 12:
									if (((ETTask<bool>)(eTTask2)).GetResult())
									{
										num2 = 8;
										continue;
									}
									break;
								case 11:
									num3 = 0;
									goto IL_0268;
								case 1:
									eTTask = ((ETTask)(((Item_CoreCard)(item_CoreCard)).PlayRefreshAnim())).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 4;
										continue;
									}
									goto IL_03b4;
								case 7:
									{
										((ETTask)(eTTask)).GetResult();
										<shopComp>5__2 = null;
										break;
									}
									IL_0268:
									num2 = 2;
									continue;
									IL_03a3:
									num2 = 1;
									continue;
									IL_03b4:
									num2 = 7;
									continue;
									IL_02fd:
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
									item_CoreCard._refreshing = (byte)(0) != 0;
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
		private struct <PlayRefreshAnim>d__25 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_CoreCard <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_CoreCard item_CoreCard = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 7 : 6);
					ETTask eTTask = default;
					string text = default;
					cfg.Board.ERarityType eRarityType = default;
					cfg.Board.CChess cChess = default;
					ChessPiece chess = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((Item_CoreCardBase)(item_CoreCard)).u_ComUIAnimationAdapter)).PlayByCustomAnimEvent((string)(text)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0137;
						case 8:
							eRarityType = ((cfg.Board.CChess)(cChess)).Rarity;
							num2 = ((eRarityType == (cfg.Board.ERarityType)3) ? 5 : 4);
							continue;
						case 4:
							if (eRarityType == (cfg.Board.ERarityType)(4))
							{
								text = "YellowRefesh";
							}
							goto IL_00a2;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							text = "DefaultRefesh";
							cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((((ChessPiece)(chess)).confInfo.id));
							if (cChess != null)
							{
								num2 = 8;
								continue;
							}
							goto IL_00a2;
						case 5:
							text = "PurpleRefesh";
							goto IL_00a2;
						default:
							chess = ((Item_CoreCardBase)(item_CoreCard)).u_ComItem_CoreCardChessSlot.chess;
							if (!(UnityEngine.Object)(chess) == (UnityEngine.Object)(null))
							{
								num2 = 9;
								continue;
							}
							break;
						case 9:
							if (!(UnityEngine.Object)(((Item_CoreCardBase)(item_CoreCard)).u_ComUIAnimationAdapter) == (UnityEngine.Object)(null))
							{
								num2 = 1;
								continue;
							}
							break;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0137;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00a2:
							num2 = 3;
							continue;
							IL_0137:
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

		private const string DefaultRefresh = "DefaultRefesh";

		private const string PurpleRefresh = "PurpleRefesh";

		private const string YellowRefresh = "YellowRefesh";

		private const int ShopPriceTextId = 303090;

		private const int ShopFreeTextId = 303091;

		private const int FreeBlueCardPool = 90003;

		private const int FreePurpleCardPool = 90004;

		private const int FreeMixedCardPool = 90005;

		protected bool buy;

		protected SkillBoard board;

		private bool _refreshing;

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
		}

		protected override void OnDestroy()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (buy)
					{
						break;
					}
					return;
				case 1:
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent<Evt_ReflectionShopCardRefreshed>((System.Action)(new System.Action(OnShopFresh)));
					return;
				}
				num = 1;
			}
		}

		public void ClearData()
		{
			((ChessSlot)(((Item_CoreCardBase)(this)).u_ComItem_CoreCardChessSlot)).ClearChess();
			((UnityEventBase)(((ChessSlot)(((Item_CoreCardBase)(this)).u_ComItem_CoreCardChessSlot)).OnHoldCheseChange)).RemoveAllListeners();
			((GameObject)(OwnerGameObject)).SetActive((((byte)(0))) != 0);
		}

		public void InitOnlyInfo(ChessSaveInfo info, bool bBuy, TeamSaveData saveData)
		{
			bool flag = default;
						goto __obf_state_920_default;
			__obf_state_920_default:
				buy = bBuy;
				board = null;
				((GameObject)(((UnityEngine.Component)(((Item_CoreCardBase)(this)).u_ComBtn_RefreshUIButton)).gameObject)).SetActive((((byte)(0))) != 0);
				((GameObject)(((UnityEngine.Component)(((Item_CoreCardBase)(this)).u_ComUI_VFX_RefreshRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				((Behaviour)(((Item_CoreCardBase)(this)).u_ComItem_CoreCardChessSlot)).enabled = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
				flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				if (saveData != null)
				{
					goto __obf_state_920_0;
				}
				goto IL_00e2;
			__obf_state_920_0:
				if (buy)
				{
					goto __obf_state_920_2;
				}
				goto IL_00e2;
			__obf_state_920_2:
				flag = ((TeamSaveData)(saveData)).AlreadyHasChess((info.id));
				goto IL_00e2;
			__obf_state_920_3:
				{
					((Item_CoreCard)(this)).SetShowInfo((info), ((flag ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			IL_00e2:
				goto __obf_state_920_3;


		}

		public void Init(bool bBuy, SkillBoard _board)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					buy = bBuy;
					board = _board;
					((GameObject)(((UnityEngine.Component)(((Item_CoreCardBase)(this)).u_ComBtn_RefreshUIButton)).gameObject)).SetActive(((bBuy ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_CoreCardBase)(this)).u_ComUI_VFX_RefreshRectTransform)).gameObject)).SetActive(((bBuy ? ((byte)1) : ((byte)0))) != 0);
					num = ((!bBuy) ? 2 : 1);
					break;
				case 1:
					((UnityEngine.Events.UnityEvent)(((Button)(((Item_CoreCardBase)(this)).u_ComBtn_RefreshUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickRefresh)));
					((Item_CoreCardBase)(this)).u_ComItem_CoreCardChessSlot.type = (EChessSlotType)ExprUtility.Xor((-2097817526), (-2097817525));
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent<Evt_ReflectionShopCardRefreshed>((System.Action)(new System.Action(OnShopFresh)), (((byte)(0))) != 0);
					((Item_CoreCard)(this)).OnShopFresh();
					return;
				case 2:
					((Item_CoreCardBase)(this)).u_ComItem_CoreCardChessSlot.type = (EChessSlotType)2;
					return;
				}
			}
		}

		public void OnShopFresh()
		{
			ReflectionCardShopComponent reflectionCardShopComponent = ((Entity)(YIUIComponent.ClientScene)).ReflectionCardShopComp();
			((Behaviour)(((Item_CoreCardBase)(this)).u_ComBtn_RefreshUIButton)).enabled = (((reflectionCardShopComponent.MaxRefreshCount > reflectionCardShopComponent.RefreshedCount) ? ((byte)1) : ((byte)0))) != 0;
			((UIStateBinder)(((Item_CoreCardBase)(this)).u_ComRefresh)).ApplyState(((((((Behaviour)(((Item_CoreCardBase)(this)).u_ComBtn_RefreshUIButton)).enabled ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
		}

		public void SetData(ChessSaveInfo _info, int idx)
		{
			((GameObject)(OwnerGameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			((UnityEventBase)(((ChessSlot)(((Item_CoreCardBase)(this)).u_ComItem_CoreCardChessSlot)).OnHoldCheseChange)).RemoveAllListeners();
			((Item_CoreCardBase)(this)).u_ComItem_CoreCardChessSlot.board = board;
			((UnityEvent<ChessPiece>)(((ChessSlot)(((Item_CoreCardBase)(this)).u_ComItem_CoreCardChessSlot)).OnHoldCheseChange)).AddListener((UnityAction<ChessPiece>)(new UnityAction<ChessPiece>(OnChessChanged)));
			((ChessSlot)(((Item_CoreCardBase)(this)).u_ComItem_CoreCardChessSlot)).SetChess((idx), (_info), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		public void OnChessChanged(ChessPiece chess)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(chess) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					((Item_CoreCard)(this)).SetShowInfo((((ChessPiece)(chess)).confInfo), (((byte)(0))) != 0);
					return;
				}
				num = 1;
			}
		}

		public unsafe void SetShowInfo(ChessSaveInfo info, bool bAlreadyHas = false)
		{
			int num = 12;
			ReflectionShopCardData reflectionShopCardData = default;
			ReflectionCardShopComponent reflectionCardShopComponent = default;
			object obj3 = default;
			TextMeshProUGUI textMeshProUGUI3 = default;
			cfg.Board.CChess cChess = default;
			Color color = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			int num2 = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				object obj2;
				int num3;
				switch (num)
				{
				case 3:
					reflectionShopCardData = ((ReflectionCardShopComponent)(reflectionCardShopComponent)).GetShopCardByInstanceID((info.instanceID));
					if (reflectionShopCardData != null)
					{
						num = 17;
						break;
					}
					goto IL_0590;
				case 14:
				{
					TextMeshProUGUI textMeshProUGUI4 = ((Item_CoreCardBase)(this)).u_ComText_PtTextMeshProUGUI;
					string text = Lang.GetText((ExprUtility.Add((1924524645), (-1924221555))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					if (reflectionShopCardData == null)
					{
						obj3 = text;
						textMeshProUGUI3 = textMeshProUGUI4;
						num = 9;
					}
					else
					{
						obj3 = text;
						textMeshProUGUI3 = textMeshProUGUI4;
						num = 16;
					}
					break;
				}
				case 2:
					num = ((UnityEngine.Object)(board) != (UnityEngine.Object)(null) ? 13 : 1);
					break;
				case 0:
					((TMP_Text)(((Item_CoreCardBase)(this)).u_ComText_PtTextMeshProUGUI)).SetText((string)(ZString.Format((string)("<size=25><cspace=-1.25>{0}|{1}</cspace></size>"), (string)(Lang.GetText((400028), (((byte)(0))) != 0).Replace("Lv.1", "")), (string)(Lang.GetText((303091), (((byte)(0))) != 0)))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_01d4;
				case 16:
					textMeshProUGUI2 = textMeshProUGUI3;
					obj2 = obj3;
					num3 = reflectionShopCardData.Price;
					goto IL_061e;
				case 6:
					((GameObject)(((Item_CoreCardBase)(this)).u_UIItem_RefCardIcon_1.OwnerGameObject)).SetActive((((byte)(0))) != 0);
					goto IL_00a4;
				case 20:
					if (reflectionShopCardData.CardPoolID != 90004)
					{
						num = 4;
						break;
					}
					goto IL_0265;
				case 4:
					if (reflectionShopCardData.CardPoolID == 90005)
					{
						goto IL_0265;
					}
					goto IL_0590;
				case 9:
					textMeshProUGUI2 = textMeshProUGUI3;
					obj2 = obj3;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_061e;
				case 8:
					UnityEngine.ColorUtility.TryParseHtmlString((string)(((CRarityColor)(((TbRarityColor)(((Tables)(CfgManager.tables)).TbRarityColor)).Get((cfg.Board.ERarityType)((int)((cfg.Board.CChess)(cChess)).Rarity)))).Color), out color);
					((Graphic)(((Item_CoreCardBase)(this)).u_ComImg_ItemRankImage)).color = (color);
					reflectionCardShopComponent = ((Entity)(YIUIComponent.ClientScene)).ReflectionCardShopComp();
					num = (buy ? 3 : 7);
					break;
				case 17:
					if (reflectionShopCardData.Price == 0)
					{
						num = 18;
						break;
					}
					goto IL_0590;
				case 19:
					((GameObject)(((UnityEngine.Component)(((Item_CoreCardBase)(this)).u_ComContentRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_CoreCardBase)(this)).u_ComEmptyRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((info.id));
					((Image)(((Item_CoreCardBase)(this)).u_ComIconImage)).SetImageSpriteByIconStr((string)(((cfg.Board.CChess)(cChess)).Icon), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0);
					((TMP_Text)(((Item_CoreCardBase)(this)).u_ComText_NameTextMeshProUGUI)).SetText((string)(((cfg.Board.CChess)(cChess)).Name), (((byte)(1))) != 0);
					num = ((((cfg.Board.CChess)(cChess)).Tags.Count > 0) ? 10 : 6);
					break;
				default:
					num = ((info.id == -1) ? 11 : 19);
					break;
				case 15:
					((TMP_Text)(textMeshProUGUI)).SetText((string)(ZString.Format((string)(obj), (num2))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_01d4;
				case 10:
				{
					((GameObject)(((Item_CoreCardBase)(this)).u_UIItem_RefCardIcon_1.OwnerGameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					cfg.Board.CChessTag cChessTag = ((cfg.Board.CChess)(cChess)).Tags[ExprUtility.Multiply((-1691519837), (0))];
					((Item_RefCardIcon_1)(((Item_CoreCardBase)(this)).u_UIItem_RefCardIcon_1)).SetTag((cfg.Board.EChessTag)((int)((cfg.Board.CChessTag)(cChessTag)).Tag));
					goto IL_00a4;
				}
				case 11:
					((GameObject)(((UnityEngine.Component)(((Item_CoreCardBase)(this)).u_ComContentRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_CoreCardBase)(this)).u_ComEmptyRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					return;
				case 13:
					((GameObject)(((UnityEngine.Component)(((Item_CoreCardBase)(this)).u_ComTapAlreadyRectTransform)).gameObject)).SetActive(((((TeamSaveData)(board.boardData.parent)).AlreadyHasChess((info.id)) ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 5:
					if (reflectionShopCardData.CardPoolID != ExprUtility.Multiply((1069828269), (-1184886465)))
					{
						num = 20;
						break;
					}
					goto IL_0265;
				case 18:
					if (((ReflectionCardShopComponent)(reflectionCardShopComponent)).GetShopType() == (EReflectionCardShopType)(1))
					{
						num = 5;
						break;
					}
					goto IL_0590;
				case 1:
					((GameObject)(((UnityEngine.Component)(((Item_CoreCardBase)(this)).u_ComTapAlreadyRectTransform)).gameObject)).SetActive(((bAlreadyHas ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 7:
					{
						((TMP_Text)(((Item_CoreCardBase)(this)).u_ComText_PtTextMeshProUGUI)).SetText((string)(ZString.Format((string)("+{0}PT"), (((ReflectionCardShopComponent)(reflectionCardShopComponent)).GetSellPrice((info.instanceID))))), (((byte)(1))) != 0);
						((GameObject)(((UnityEngine.Component)(((Item_CoreCardBase)(this)).u_ComTapAlreadyRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
						return;
					}
					IL_00a4:
					num = 8;
					break;
					IL_061e:
					num2 = num3;
					obj = obj2;
					textMeshProUGUI = textMeshProUGUI2;
					num = 15;
					break;
					IL_01d4:
					num = 2;
					break;
					IL_0590:
					num = 14;
					break;
					IL_0265:
					num = 0;
					break;
				}
			}
		}

		public void OnClickRefresh()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_refreshing)
					{
						return;
					}
					break;
				case 0:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((9999), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
					((ETTask)(((Item_CoreCard)(this)).AsyncOnClickRefresh())).Coroutine();
					return;
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<AsyncOnClickRefresh>d__24))]
		public unsafe ETTask AsyncOnClickRefresh()
		{
			<AsyncOnClickRefresh>d__24 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayRefreshAnim>d__25))]
		private unsafe ETTask PlayRefreshAnim()
		{
			<PlayRefreshAnim>d__25 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
