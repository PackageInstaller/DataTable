namespace VGame.YIUI.BoardEditorPanel
{
	public sealed class ChessBackUp : ChessBackUpBase, IYIUIUpdate
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass32_0
		{
			public IReadOnlyList<ChessSaveInfo> cards;

			internal cfg.Board.ERarityType <RefreshFeatureSlotOrder>b__0(int index)
			{
				return ((cfg.Board.CChess)(((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).Get((cards[index].id)))).Rarity;
			}

			internal int <RefreshFeatureSlotOrder>b__1(int index)
			{
				return cards[index].level;
			}

			internal int <RefreshFeatureSlotOrder>b__2(int index)
			{
				return cards[index].id;
			}

			internal (int id, int level, int instanceID) <RefreshFeatureSlotOrder>b__4(int index)
			{
				return ChessBackUp.CardKey((cards[index]));
			}

			internal ChessSaveInfo <RefreshFeatureSlotOrder>b__3(int index)
			{
				return cards[index];
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CloseAnime>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ChessBackUp <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ChessBackUp chessBackUp = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							((Behaviour)(((ChessBackUpBase)(chessBackUp)).u_ComChessBackUpAnimator)).enabled = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
							eTTask = ((ETTask)(((Animator)(((ChessBackUpBase)(chessBackUp)).u_ComChessBackUpAnimator)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("Hide"))), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0064;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0064;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								((Behaviour)(((ChessBackUpBase)(chessBackUp)).u_ComChessBackUpAnimator)).enabled = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
								break;
							}
							IL_0064:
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
		private struct <ShowAnime>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ChessBackUp <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ChessBackUp chessBackUp = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							((Behaviour)(((ChessBackUpBase)(chessBackUp)).u_ComChessBackUpAnimator)).enabled = (((byte)(1))) != 0;
							eTTask = ((ETTask)(((Animator)(((ChessBackUpBase)(chessBackUp)).u_ComChessBackUpAnimator)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("Show"))), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_011a;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_011a;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								((Behaviour)(((ChessBackUpBase)(chessBackUp)).u_ComChessBackUpAnimator)).enabled = (((byte)(0))) != 0;
								break;
							}
							IL_011a:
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

		public int HelpTextID = 300061;

		private string defaultEmptyText;

		private PooledUIElementCollection<Item_Info_Content> _contentItems;

		public SkillBoard curBoard;

		public Button tipsRoot;

		public Image tipsStyleMask;

		public cfg.Board.ECellType curType;

		public cfg.Board.EChessTag[] allType;

		public HashSet<cfg.Board.EChessTag> FilterSet;

		private int? pendingChessTypeIndex;

		private int? pendingFilterIndex;

		private bool backUpListNeedsRefresh;

		private int freshIdx;

		private int[] featureSlotOrder;

		private ChessSaveInfo[] featureCardsInDisplayOrder;

		private readonly HashSet<(int id, int level, int instanceID)> equippedCards;

		private List<ChessSaveInfo> featureBackUp;

		private bool showingFeatures;

		protected override void Initialize()
		{
			switch (0)
			{
			}
			VGameToggleGroup vGameToggleGroup = ((ChessBackUpBase)(this)).u_ComSwitchToggleGruopVGameToggleGroup;
			((TMP_Text)(((ChessBackUpBase)(this)).u_ComTxt_FeatureTabTitleTextMeshProUGUI)).SetText((string)(Lang.GetText((201031), (((byte)(0))) != 0)), (((byte)(1))) != 0);
			((TMP_Text)(((ChessBackUpBase)(this)).u_ComTxt_CharacterTabTitleTextMeshProUGUI)).SetText((string)(Lang.GetText((201032), (((byte)(0))) != 0)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			((VGameToggleGroup)(vGameToggleGroup)).SetSelectedIndex((0));
			((VGameToggleGroup)(vGameToggleGroup)).OnSelectionChanged((Action<int>)(new Action<int>(OnChessTypeChange)));
			VGameToggleGroup filterGroup = ((ChessBackUpBase)(this)).u_ComRefCardIconToggleGruopVGameToggleGroup;
			List<VGameToggle>.Enumerator enumerator = ((VGameToggleGroup)(filterGroup)).VGameToggles.GetEnumerator();
			try
			{
				UnityAction unityAction2 = default;
				UnityAction unityAction3 = default;
				Button.ButtonClickedEvent buttonClickedEvent2 = default;
				while (true)
				{
					IL_018b:
					int num = 2;
					while (true)
					{
						Button.ButtonClickedEvent buttonClickedEvent;
						UnityAction unityAction;
						switch (num)
						{
						case 3:
							goto IL_0136;
						case 2:
							if (enumerator.MoveNext())
							{
								num = 0;
								continue;
							}
							goto end_IL_0116;
						default:
							buttonClickedEvent = ((Button)(enumerator.Current)).onClick;
							unityAction = unityAction2;
							if (unityAction == null)
							{
								unityAction3 = unityAction;
								buttonClickedEvent2 = buttonClickedEvent;
								num = 1;
								continue;
							}
							break;
						case 1:
							buttonClickedEvent = buttonClickedEvent2;
							unityAction = (unityAction2 = () =>
							{
								((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30061), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
								pendingFilterIndex = ((VGameToggleGroup)(filterGroup)).SelectedIndex;
							});
							break;
						}
						unityAction3 = unityAction;
						buttonClickedEvent2 = buttonClickedEvent;
						num = 3;
						continue;
						IL_0136:
						((UnityEngine.Events.UnityEvent)(buttonClickedEvent2)).AddListener((UnityAction)(unityAction3));
						goto IL_018b;
						continue;
						end_IL_0116:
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
			_contentItems = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_Info_Content>((UIBase)(this));
			((ETTask)(((ChessBackUp)(this)).RefreshHelpContent())).Coroutine();
			((UnityEngine.Events.UnityEvent)(((Button)(((ChessBackUpBase)(this)).u_ComBtn_HelpYIUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OpenHelp)));
			((VGameToggleGroup)(filterGroup)).SetSelectedIndex((0));
			((ChessBackUp)(this)).OnChessFilterChange((0));
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			int num = 4;
			TextMeshProUGUI textMeshProUGUI3 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				string text;
				switch (num)
				{
				case 5:
				{
					TextMeshProUGUI textMeshProUGUI4 = ((ChessBackUpBase)(this)).u_ComTxt_EmptyTextMeshProUGUI;
					if (!ChessBackUp.IsPvpShop())
					{
						textMeshProUGUI3 = textMeshProUGUI4;
						num = 2;
					}
					else
					{
						textMeshProUGUI3 = textMeshProUGUI4;
						num = 0;
					}
					break;
				}
				case 0:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = Lang.GetText((59971364 ^ 0x3978B6F), (((byte)(0))) != 0);
					goto IL_00c2;
				default:
					if (defaultEmptyText == null)
					{
						num = 1;
						break;
					}
					goto IL_0047;
				case 2:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = defaultEmptyText;
					goto IL_00c2;
				case 1:
					defaultEmptyText = ((TMP_Text)(((ChessBackUpBase)(this)).u_ComTxt_EmptyTextMeshProUGUI)).text;
					goto IL_0047;
				case 3:
					{
						((TMP_Text)(textMeshProUGUI)).SetText((string)(obj), (((byte)(1))) != 0);
						((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_NewbieGuideFindTargetUI>)(new Action<Evt_NewbieGuideFindTargetUI>(OnFindGuideTarget)), (((byte)(0))) != 0);
						return;
					}
					IL_0047:
					num = 5;
					break;
					IL_00c2:
					obj = text;
					textMeshProUGUI = textMeshProUGUI2;
					num = 3;
					break;
				}
			}
		}

		protected override void OnDisable()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_NewbieGuideFindTargetUI>)(new Action<Evt_NewbieGuideFindTargetUI>(OnFindGuideTarget)));
		}

		protected override void OnDestroy()
		{
			int num = 0;
			PooledUIElementCollection<Item_Info_Content> pooledUIElementCollection = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((PooledUIElementCollection<Item_Info_Content>)(pooledUIElementCollection)).Dispose();
					goto case 2;
				case 2:
					num = 3;
					continue;
				case 3:
					_contentItems = null;
					return;
				}
				PooledUIElementCollection<Item_Info_Content> contentItems = _contentItems;
				if (contentItems == null)
				{
					pooledUIElementCollection = contentItems;
					num = 2;
				}
				else
				{
					pooledUIElementCollection = contentItems;
					num = 1;
				}
			}
		}

		private void OnFindGuideTarget(Evt_NewbieGuideFindTargetUI evt)
		{
			int result = default;
						goto __obf_state_914_default;
			__obf_state_914_0:
				if (evt.Type != (EGuideSpecialTargetType)2)
				{
					return;
				}
				goto __obf_state_914_2;
			__obf_state_914_2:
				if (!int.TryParse(evt.Param, out result))
				{
					return;
				}
				goto __obf_state_914_3;
			__obf_state_914_default:
				if ((UnityEngine.Object)(evt.Result) != (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_914_0;
			__obf_state_914_3:
				evt.Result = ((ChessBackUp)(this)).FindChessPieceRect((result));
				return;


		}

		private RectTransform FindChessPieceRect(int chessId)
		{
			int num2 = default;
			ChessPiece[] array = default;
			ChessPiece chessPiece = default;
						goto __obf_state_915_default;
			__obf_state_915_4:
				num2 += 1;
				goto IL_010a;
			__obf_state_915_3:
				if (num2 < array.Length)
				{
					goto __obf_state_915_6;
				}
				return null;
			__obf_state_915_5:
				return ((Graphic)(chessPiece)).rectTransform;
			__obf_state_915_1:
				if (((UIBehaviour)(chessPiece)).IsActive())
				{
					goto __obf_state_915_7;
				}
				goto IL_00c3;
			__obf_state_915_7:
				if (((ChessPiece)(chessPiece)).confID == chessId)
				{
					goto __obf_state_915_5;
				}
				goto IL_00c3;
			__obf_state_915_6:
				chessPiece = array[num2];
				if (!(UnityEngine.Object)(chessPiece) == (UnityEngine.Object)(null))
				{
					goto __obf_state_915_1;
				}
				goto IL_00c3;
			__obf_state_915_default:
				if ((UnityEngine.Object)(((ChessBackUpBase)(this)).u_ComChessRootRectTransform) == (UnityEngine.Object)(null))
				{
					return null;
				}
				goto __obf_state_915_2;
			__obf_state_915_2:
				{
					array = ((UnityEngine.Component)(((ChessBackUpBase)(this)).u_ComChessRootRectTransform)).GetComponentsInChildren<ChessPiece>((((byte)(0))) != 0);
					num2 = 0;
					goto IL_010a;
				}
			IL_00c3:
				goto __obf_state_915_4;
			IL_010a:
				goto __obf_state_915_3;


		}

		[AsyncStateMachine(typeof(<ShowAnime>d__16))]
		public unsafe ETTask ShowAnime()
		{
			<ShowAnime>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<CloseAnime>d__17))]
		public unsafe ETTask CloseAnime()
		{
			<CloseAnime>d__17 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void OnChessTypeChange(int idx)
		{
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30054), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
			pendingChessTypeIndex = idx;
		}

		private void ApplyChessTypeChange(int idx)
		{
			int num = 0;
			NewbieGuideComponent newbieGuideComponent2 = default;
			Scene scene = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((NewbieGuideComponent)(newbieGuideComponent2)).FireWait((string)("ClickChangeCharacter"));
					goto case 3;
				case 4:
				{
					curType = (cfg.Board.ECellType)(1);
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 3;
					}
					else
					{
						scene = clientScene;
						num = 6;
					}
					break;
				}
				default:
					((GameObject)(((UnityEngine.Component)(((ChessBackUpBase)(this)).u_ComFliterGroupRootRectTransform)).gameObject)).SetActive((((idx == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
					num = ((idx == 0) ? 5 : 4);
					break;
				case 6:
				{
					NewbieGuideComponent newbieGuideComponent = ((Entity)(scene)).NewbieGuideComp();
					if (newbieGuideComponent == null)
					{
						newbieGuideComponent2 = newbieGuideComponent;
						num = 7;
					}
					else
					{
						newbieGuideComponent2 = newbieGuideComponent;
						num = 1;
					}
					break;
				}
				case 5:
					curType = (cfg.Board.ECellType)(0);
					goto case 3;
				case 3:
				case 7:
					num = 2;
					break;
				case 2:
					((SkillBoard)(curBoard)).SetEditeChessType((cfg.Board.ECellType)((int)curType));
					((ChessBackUp)(this)).FreshBackUpList((((byte)(0))) != 0);
					((ScrollRect)(((ChessBackUpBase)(this)).u_ComList_SlotRootScrollRect)).verticalNormalizedPosition = (1908845755);
					return;
				}
			}
		}

		public void OnChessFilterChange(int idx)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					((HashSet<cfg.Board.EChessTag>)(FilterSet)).AddRange((IEnumerable<cfg.Board.EChessTag>)(allType));
					goto IL_002a;
				case 3:
					((HashSet<cfg.Board.EChessTag>)(FilterSet)).Add((cfg.Board.EChessTag)((int)allType[idx - (1)]));
					goto IL_002a;
				case 0:
					if ((UnityEngine.Object)(curBoard) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					return;
				default:
					((HashSet<cfg.Board.EChessTag>)(FilterSet)).Clear();
					num = ((idx == 0) ? 2 : 3);
					break;
				case 4:
					{
						((ChessBackUp)(this)).FreshBackUpList((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						((ScrollRect)(((ChessBackUpBase)(this)).u_ComList_SlotRootScrollRect)).verticalNormalizedPosition = (1908845755);
						return;
					}
					IL_002a:
					num = 0;
					break;
				}
			}
		}

		public void OnUpdate()
		{
			int num = 11;
			int? num10 = default;
			int num3 = default;
			bool flag2 = default;
			List<ChessSaveInfo> value = default;
			bool flag = default;
			int num9 = default;
			int num4 = default;
			ChessSlotItem chessSlotItem4 = default;
			int num2 = default;
			ChessSlotItem chessSlotItem2 = default;
			int num6 = default;
			while (true)
			{
				int num8;
				switch (num)
				{
				case 1:
				{
					int valueOrDefault2 = num10.GetValueOrDefault();
					pendingFilterIndex = null;
					((ChessBackUp)(this)).OnChessFilterChange((valueOrDefault2));
					goto IL_00e9;
				}
				case 10:
					num3 = ((SkillBoard)(curBoard)).GetBackUpCnt();
					if (backUpListNeedsRefresh)
					{
						num = 20;
						break;
					}
					goto IL_01d4;
				case 20:
					backUpListNeedsRefresh = (byte)(0) != 0;
					freshIdx = 0;
					if (showingFeatures && !flag2)
					{
						num = 3;
						break;
					}
					goto IL_00f5;
				case 9:
					featureBackUp = value;
					((HashSet<(int, int, int)>)(equippedCards)).Clear();
					goto IL_026c;
				case 0:
					num = ((curBoard.EditeChessType == (cfg.Board.ECellType)(1)) ? 15 : 8);
					break;
				case 14:
					num8 = (pendingFilterIndex.HasValue ? 1 : 0);
					goto IL_0381;
				default:
					if (!(UnityEngine.Object)(curBoard) == (UnityEngine.Object)(null))
					{
						num = 18;
						break;
					}
					return;
				case 3:
					((ChessBackUp)(this)).RememberFeatureSlotChanges();
					goto IL_00f5;
				case 6:
					((ChessBackUp)(this)).RefreshFeatureSlotOrder((IReadOnlyList<ChessSaveInfo>)(value), ((flag2 ? ((byte)1) : ((byte)0))) != 0);
					showingFeatures = flag;
					goto IL_01d4;
				case 2:
					num10 = pendingChessTypeIndex;
					if (num10.HasValue)
					{
						num = 19;
						break;
					}
					goto IL_008b;
				case 18:
					if (!curBoard.bInEdite)
					{
						num = 5;
						break;
					}
					return;
				case 19:
				{
					int valueOrDefault = num10.GetValueOrDefault();
					pendingChessTypeIndex = null;
					((ChessBackUp)(this)).ApplyChessTypeChange((valueOrDefault));
					goto IL_008b;
				}
				case 12:
					flag2 = (byte)num9 != 0;
					if (flag)
					{
						num = 4;
						break;
					}
					goto IL_00e9;
				case 4:
					num10 = pendingFilterIndex;
					if (num10.HasValue)
					{
						num = 1;
						break;
					}
					goto IL_00e9;
				case 8:
					((ChessBackUp)(this)).FreshFeatureList();
					goto IL_023b;
				case 17:
					((SkillBoard)(curBoard)).GetBackUpData().TryGetValue((cfg.Board.ECellType)ExprUtility.Multiply((-1691519837), (0)), out value);
					if (featureBackUp != value)
					{
						num = 9;
						break;
					}
					goto IL_026c;
				case 13:
					flag = curBoard.EditeChessType == (cfg.Board.ECellType)(0);
					num = ((!flag) ? 7 : 14);
					break;
				case 5:
					if (curBoard.bLockFreshBackUp <= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 2;
						break;
					}
					return;
				case 15:
					((ChessBackUp)(this)).FreshCharacterList();
					goto IL_023b;
				case 7:
					num8 = 0;
					goto IL_0381;
				case 16:
					{
						((HashSet<(int, int, int)>)(equippedCards)).Clear();
						List<ChessBoardData>.Enumerator enumerator = curBoard.ChessData.GetEnumerator();
						try
						{
							while (true)
							{
								IL_040c:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_03ba;
										}
										num = 0;
										continue;
									}
									ChessBoardData current = enumerator.Current;
									((HashSet<(int, int, int)>)(equippedCards)).Add((ChessBackUp.CardKey((current.info))));
									goto IL_040c;
									continue;
									end_IL_03ba:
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
						num = 8;
						while (true)
						{
							ChessSlotItem chessSlotItem5;
							int num7;
							switch (num)
							{
							case 2:
								num = ((num4 < ((Transform)(((ChessBackUpBase)(this)).u_ComChessRootRectTransform)).childCount) ? 7 : 3);
								break;
							case 1:
							{
								ChessSlotItem chessSlotItem3 = YIUIFactory.GetOrCreateCommon<ChessSlotItem>((GameObject)(((UnityEngine.Component)(((Transform)(((ChessBackUpBase)(this)).u_ComChessRootRectTransform)).GetChild((freshIdx)))).gameObject));
								if (!flag)
								{
									chessSlotItem4 = chessSlotItem3;
									num = 10;
								}
								else
								{
									chessSlotItem4 = chessSlotItem3;
									num = 6;
								}
								break;
							}
							case 12:
								if (num2 <= 8)
								{
									goto IL_0565;
								}
								return;
							case 9:
								if (freshIdx >= ((Transform)(((ChessBackUpBase)(this)).u_ComChessRootRectTransform)).childCount)
								{
									num = 5;
									break;
								}
								goto IL_0497;
							case 10:
								chessSlotItem5 = chessSlotItem4;
								num7 = freshIdx;
								goto IL_0744;
							case 3:
								num2 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_0565;
							case 7:
								((ChessSlotItem)(YIUIFactory.GetOrCreateCommon<ChessSlotItem>((GameObject)(((UnityEngine.Component)(((Transform)(((ChessBackUpBase)(this)).u_ComChessRootRectTransform)).GetChild((num4)))).gameObject)))).ClearData();
								num4 += 1;
								goto IL_04c7;
							case 6:
								chessSlotItem5 = chessSlotItem4;
								num7 = featureSlotOrder[freshIdx];
								goto IL_0744;
							case 4:
								if (freshIdx >= num3)
								{
									return;
								}
								num = 9;
								break;
							case 5:
								YIUIFactory.Instantiate<ChessSlotItem>((RectTransform)(((ChessBackUpBase)(this)).u_ComChessRootRectTransform));
								num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
								goto IL_0497;
							case 0:
							{
								ChessSlotItem chessSlotItem = chessSlotItem2;
								int num5 = num6;
								((ChessSlotItem)(chessSlotItem)).UpdateData((num5), (SkillBoard)(curBoard), (HashSet<cfg.Board.EChessTag>)(FilterSet));
								freshIdx = ExprUtility.Add((freshIdx), (ExprUtility.Xor((-2097817526), (-2097817525))));
								if (num2 < 10)
								{
									num = 11;
									break;
								}
								return;
							}
							default:
								((GameObject)(((UnityEngine.Component)(((ChessBackUpBase)(this)).u_ComTxt_EmptyTextMeshProUGUI)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
								((GameObject)(((UnityEngine.Component)(((ChessBackUpBase)(this)).u_ComEmptyBackUpRectTransform)).gameObject)).SetActive((((num3 == 0) ? ((byte)1) : ((byte)0))) != 0);
								num4 = num3;
								goto IL_04c7;
							case 11:
								{
									if (freshIdx > 20)
									{
										num = 12;
										break;
									}
									goto IL_0565;
								}
								IL_0565:
								num = 4;
								break;
								IL_04c7:
								num = 2;
								break;
								IL_0744:
								num6 = num7;
								chessSlotItem2 = chessSlotItem5;
								num = 0;
								break;
								IL_0497:
								num = 1;
								break;
							}
						}
					}
					IL_0381:
					num9 = num8;
					num = 12;
					break;
					IL_00e9:
					num = 0;
					break;
					IL_023b:
					num = 10;
					break;
					IL_026c:
					num = 13;
					break;
					IL_01d4:
					num = 16;
					break;
					IL_008b:
					num = 17;
					break;
					IL_00f5:
					num = 6;
					break;
				}
			}
		}

		private void RememberFeatureSlotChanges()
		{
			int num2 = default;
			int num3 = default;
			ChessPiece chess = default;
						goto __obf_state_916_default;
			__obf_state_916_1:
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_00cf;
			__obf_state_916_default:
				num3 = Math.Min(featureCardsInDisplayOrder.Length, ((Transform)(((ChessBackUpBase)(this)).u_ComChessRootRectTransform)).childCount);
				num2 = 0;
				goto IL_00cf;
			__obf_state_916_0:
				chess = ((ChessSlotItemBase)(YIUIFactory.GetOrCreateCommon<ChessSlotItem>((GameObject)(((UnityEngine.Component)(((Transform)(((ChessBackUpBase)(this)).u_ComChessRootRectTransform)).GetChild((num2)))).gameObject)))).u_ComChessSlotItemChessSlot.chess;
				if ((UnityEngine.Object)(chess) != (UnityEngine.Object)(null))
				{
					goto __obf_state_916_2;
				}
				goto IL_00da;
			__obf_state_916_3:
				if (num2 >= num3)
				{
					return;
				}
				goto __obf_state_916_0;
			__obf_state_916_2:
				{
					featureCardsInDisplayOrder[num2] = ((ChessPiece)(chess)).confInfo;
					goto IL_00da;
				}
			IL_00cf:
				goto __obf_state_916_3;
			IL_00da:
				goto __obf_state_916_1;


		}

		private void RefreshFeatureSlotOrder(IReadOnlyList<ChessSaveInfo> cards, bool sort)
		{
			int num = 6;
			<>c__DisplayClass32_0 obj = default;
			IEnumerable<int> enumerable = default;
			ILookup<(int, int, int), int> lookup = default;
			HashSet<int> hashSet = default;
			List<int> list = default;
			ChessSaveInfo[] array = default;
			int num2 = default;
			int current = default;
			List<int> list2 = default;
			int current2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					obj = new <>c__DisplayClass32_0();
					obj.cards = cards;
					if (obj.cards != null)
					{
						num = 2;
						continue;
					}
					break;
				case 5:
					featureSlotOrder = ((IEnumerable<int>)(((IOrderedEnumerable<int>)(((IOrderedEnumerable<int>)(((IEnumerable<int>)(enumerable)).OrderByDescending((Func<int, cfg.Board.ERarityType>)(new Func<int, cfg.Board.ERarityType>(obj.<RefreshFeatureSlotOrder>b__0))))).ThenByDescending((Func<int, int>)(new Func<int, int>(obj.<RefreshFeatureSlotOrder>b__1))))).ThenByDescending((Func<int, int>)(new Func<int, int>(obj.<RefreshFeatureSlotOrder>b__2))))).ToArray();
					goto IL_03b4;
				case 4:
					lookup = ((IEnumerable<int>)(enumerable)).ToLookup((Func<int, (int, int, int)>)(new Func<int, (int, int, int)>(obj.<RefreshFeatureSlotOrder>b__4)));
					hashSet = new HashSet<int>(enumerable);
					list = new List<int>(obj.cards.Count);
					array = featureCardsInDisplayOrder;
					num2 = 0;
					goto IL_0279;
				case 1:
					enumerable = Enumerable.Range((0), (obj.cards.Count));
					num = (sort ? 5 : 4);
					continue;
				case 2:
					if (obj.cards.Count != 0)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					featureSlotOrder = Array.Empty<int>();
					featureCardsInDisplayOrder = Array.Empty<ChessSaveInfo>();
					return;
				case 0:
					{
						ChessSaveInfo chessSaveInfo = array[num2];
						using (IEnumerator<int> enumerator = ((ILookup<(int, int, int), int>)(lookup))[(ChessBackUp.CardKey((chessSaveInfo)))].GetEnumerator())
						{
							while (true)
							{
								IL_01e7:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_01b8;
										}
										num = 0;
										continue;
									case 2:
										list.Add(current);
										goto end_IL_01b8;
									}
									current = enumerator.Current;
									if (((HashSet<int>)(hashSet)).Remove((current)))
									{
										num = 2;
										continue;
									}
									goto IL_01e7;
									continue;
									end_IL_01b8:
									break;
								}
								break;
							}
						}
						num = 0;
						goto IL_0233;
					}
					IL_0377:
					switch (num)
					{
					case 1:
						featureCardsInDisplayOrder = ((IEnumerable<ChessSaveInfo>)(((IEnumerable<int>)(featureSlotOrder)).Select((Func<int, ChessSaveInfo>)(new Func<int, ChessSaveInfo>(obj.<RefreshFeatureSlotOrder>b__3))))).ToArray();
						return;
					}
					list.InsertRange(ExprUtility.Multiply((-1691519837), (0)), list2);
					featureSlotOrder = list.ToArray();
					goto IL_03b4;
					IL_00ce:
					num = 0;
					continue;
					IL_03b4:
					num = 1;
					goto IL_0377;
					IL_0279:
					num = 1;
					goto IL_0233;
					IL_0233:
					while (true)
					{
						switch (num)
						{
						case 1:
							break;
						default:
							goto end_IL_0233;
						case 2:
							goto IL_028b;
						}
						if (num2 >= array.Length)
						{
							num = 2;
							continue;
						}
						goto IL_00ce;
						continue;
						end_IL_0233:
						break;
					}
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0279;
					IL_028b:
					list2 = new List<int>();
					using (IEnumerator<int> enumerator = enumerable.GetEnumerator())
					{
						while (true)
						{
							IL_02ef:
							num = 4;
							while (true)
							{
								switch (num)
								{
								default:
									current2 = enumerator.Current;
									if (((HashSet<int>)(hashSet)).Contains((current2)))
									{
										num = 2;
										continue;
									}
									break;
								case 2:
									num = ((!((HashSet<(int, int, int)>)(equippedCards)).Contains((ChessBackUp.CardKey((obj.cards[current2]))))) ? 1 : 3);
									continue;
								case 4:
									if (!enumerator.MoveNext())
									{
										goto end_IL_02a6;
									}
									num = 0;
									continue;
								case 3:
									list2.Add(current2);
									break;
								case 1:
									list.Add(current2);
									break;
								}
								goto IL_02ef;
								continue;
								end_IL_02a6:
								break;
							}
							break;
						}
					}
					num = 0;
					goto IL_0377;
				}
				num = 3;
			}
		}

		private static (int id, int level, int instanceID) CardKey(ChessSaveInfo card)
		{
			return (id: card.id, level: card.level, instanceID: card.instanceID);
		}

		public void FreshBackUpList(bool bInOpen = false)
		{
			backUpListNeedsRefresh = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}

		public void FreshCharacterList()
		{
			((GridLayoutGroup)(((ChessBackUpBase)(this)).u_ComChessRootGridLayoutGroup)).cellSize = (new Vector2(1464096214, -1522214));
			((GridLayoutGroup)(((ChessBackUpBase)(this)).u_ComChessRootGridLayoutGroup)).constraintCount = (2);
		}

		public void FreshFeatureList()
		{
			((GridLayoutGroup)(((ChessBackUpBase)(this)).u_ComChessRootGridLayoutGroup)).cellSize = (new Vector2(711114032, -285460266));
			((GridLayoutGroup)(((ChessBackUpBase)(this)).u_ComChessRootGridLayoutGroup)).constraintCount = (3);
		}

		public void OpenHelp()
		{
			((GameObject)(((UnityEngine.Component)(((ChessBackUpBase)(this)).u_ComTips_HlepDetailRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
			((Transform)(((GameObject)(((UnityEngine.Component)(((ChessBackUpBase)(this)).u_ComTips_HlepDetailRectTransform)).gameObject)).transform)).SetParent((Transform)(((UnityEngine.Component)(tipsRoot)).transform));
			((GameObject)(((UnityEngine.Component)(tipsRoot)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			((UnityEventBase)(((Button)(tipsRoot)).onClick)).RemoveAllListeners();
			((UnityEngine.Events.UnityEvent)(((Button)(tipsRoot)).onClick)).AddListener((UnityAction)(new UnityAction(CloseHelp)));
			((Behaviour)(tipsStyleMask)).enabled = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
			((ETTask)(((ChessBackUp)(this)).RefreshHelpContent())).Coroutine();
		}

		public void CloseHelp()
		{
			((Transform)(((GameObject)(((UnityEngine.Component)(((ChessBackUpBase)(this)).u_ComTips_HlepDetailRectTransform)).gameObject)).transform)).SetParent((Transform)(((Transform)(((UnityEngine.Component)(((ChessBackUpBase)(this)).u_ComBtn_HelpYIUIButton)).transform)).parent));
			((GameObject)(((UnityEngine.Component)(((ChessBackUpBase)(this)).u_ComTips_HlepDetailRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
			((GameObject)(((UnityEngine.Component)(tipsRoot)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((UnityEventBase)(((Button)(tipsRoot)).onClick)).RemoveAllListeners();
			((Behaviour)(tipsStyleMask)).enabled = (((byte)(1))) != 0;
		}

		private static bool IsPvpShop()
		{
			int num = 5;
			ReflectionCardShopComponent reflectionCardShopComponent = default;
			object obj = default;
			Scene scene = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 0:
					reflectionCardShopComponent = (ReflectionCardShopComponent)obj;
					num = ((reflectionCardShopComponent == null) ? 3 : 4);
					continue;
				case 1:
					obj2 = ((Entity)(scene)).ReflectionCardShopComp();
					goto IL_0086;
				case 4:
					return ((ReflectionCardShopComponent)(reflectionCardShopComponent)).GetShopType() == (EReflectionCardShopType)2;
				case 2:
					obj2 = null;
					goto IL_0086;
				case 3:
					{
						return (byte)(0) != 0;
					}
					IL_0086:
					obj = obj2;
					num = 0;
					continue;
				}
				Scene clientScene = YIUIComponent.ClientScene;
				if (clientScene == null)
				{
					scene = clientScene;
					num = 2;
				}
				else
				{
					scene = clientScene;
					num = 1;
				}
			}
		}

		private ETTask RefreshHelpContent()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				default:
					if (ChessBackUp.IsPvpShop())
					{
						num3 = 302128;
						goto IL_0047;
					}
					num = 2;
					break;
				case 2:
					num3 = HelpTextID;
					goto IL_0047;
				case 1:
					{
						return FeatureList.RefreshHelpContent((num2), (PooledUIElementCollection<Item_Info_Content>)(_contentItems), (RectTransform)(((ChessBackUpBase)(this)).u_ComPanel_ListRectTransform), (RectTransform)(((ChessBackUpBase)(this)).u_ComTips_HlepDetailRectTransform), (ETextStyle)(2));
					}
					IL_0047:
					num2 = num3;
					num = 1;
					break;
				}
			}
		}

		public ChessBackUp()
		{
			cfg.Board.EChessTag[] arr = new cfg.Board.EChessTag[4];
			EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(arr, __ldtoken(<PrivateImplementationDetails>.C6F69B8DFEC94549C6EF3C7D80BE955D46E3867BD6C1C805241B38BE8D0B036E), 16, 165, -1158067262);
			allType = arr;
			FilterSet = new HashSet<cfg.Board.EChessTag>();
			backUpListNeedsRefresh = (byte)(1) != 0;
			featureSlotOrder = Array.Empty<int>();
			featureCardsInDisplayOrder = Array.Empty<ChessSaveInfo>();
			equippedCards = new HashSet<(int, int, int)>();
			base..ctor();
		}
	}
}
