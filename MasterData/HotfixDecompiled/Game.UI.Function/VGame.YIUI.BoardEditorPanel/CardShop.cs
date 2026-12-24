namespace VGame.YIUI.BoardEditorPanel
{
	public sealed class CardShop : CardShopBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Close>d__26 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CardShop <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CardShop cardShop = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0062;
						default:
							eTTask = ((ETTask)(((BaseComponent)(cardShop)).PlayCloseAnim())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0062;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								((GameObject)(cardShop.OwnerGameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								break;
							}
							IL_0062:
							num2 = 1;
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
		private struct <OpenAsync>d__23 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CardShop <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CardShop cardShop = <>4__this;
				try
				{
					int num2 = num switch
					{
						1 => 13, 
						2 => 10, 
						0 => 14, 
						_ => 2, 
					};
					ETTask eTTask = default;
					NewbieGuideComponent newbieGuideComponent = default;
					ReflectionCardShopComponent reflectionCardShopComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 13:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0245;
						case 11:
							((NewbieGuideComponent)(newbieGuideComponent)).TryStartPvpShopGuide();
							goto end_IL_0037;
						case 0:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								break;
							}
							goto IL_02ca;
						case 10:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02ca;
						case 4:
							((NewbieGuideComponent)(newbieGuideComponent)).TryStartDay3ShopViewGuide();
							goto end_IL_0037;
						case 7:
							if (((ReflectionCardShopComponent)(reflectionCardShopComponent)).GetShopType() == (EReflectionCardShopType)(1))
							{
								if (newbieGuideComponent != null)
								{
									num2 = 5;
									break;
								}
								goto IL_0211;
							}
							goto end_IL_0037;
						case 14:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_021c;
						case 15:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 12;
								break;
							}
							goto IL_0245;
						case 8:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							((NewbieGuideComponent)(newbieGuideComponent)).TryStartScript10002ResetCellBoxGuide();
							goto IL_0211;
						case 6:
							((ETTask)(eTTask)).GetResult();
							reflectionCardShopComponent = cardShop.shopComp;
							if (reflectionCardShopComponent == null)
							{
								num2 = 9;
								break;
							}
							goto IL_042b;
						case 3:
							newbieGuideComponent = ((Entity)(YIUIComponent.ClientScene)).NewbieGuideComp();
							if (((ReflectionCardShopComponent)(reflectionCardShopComponent)).GetShopType() == (EReflectionCardShopType)2)
							{
								if (newbieGuideComponent == null)
								{
									goto end_IL_0037;
								}
								num2 = 11;
							}
							else
							{
								num2 = 7;
							}
							break;
						case 12:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 9:
							reflectionCardShopComponent = ((Entity)(YIUIComponent.ClientScene)).ReflectionCardShopComp();
							goto IL_042b;
						default:
							((GameObject)(cardShop.OwnerGameObject)).SetActive((((byte)(1))) != 0);
							((BoardViewItemBase)(cardShop.board)).u_ComBoardSkillBoard.ShopArea = ((CardShopBase)(cardShop)).u_ComCancelPurchaseRectTransform;
							((CardShop)(cardShop)).SwitchToBuy();
							((VGameToggleGroup)(((CardShopBase)(cardShop)).u_ComSwitchToggleGruopVGameToggleGroup)).SetSelectedIndex((0));
							eTTask = ((ETTask)(((BaseComponent)(cardShop)).PlayOpenAnim())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								break;
							}
							goto IL_021c;
						case 1:
							{
								num = (<>1__state = 2);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							}
							IL_0211:
							if (newbieGuideComponent != null)
							{
								num2 = 4;
								break;
							}
							goto end_IL_0037;
							IL_042b:
							if (reflectionCardShopComponent != null)
							{
								num2 = 3;
								break;
							}
							goto end_IL_0037;
							IL_0245:
							num2 = 0;
							break;
							IL_021c:
							num2 = 15;
							break;
							IL_02ca:
							num2 = 6;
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
		private struct <SyncSettlement>d__43 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CardShop <>4__this;

			public bool bExit;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CardShop cardShop = <>4__this;
				try
				{
					int num2;
					if (num != 0)
					{
						switch (0)
						{
						}
						cardShop.buyList.Clear();
						cardShop.sellList.Clear();
						TeamSaveData parent = ((BoardViewItemBase)(cardShop.board)).u_ComBoardSkillBoard.boardData.parent;
						List<int> buyList = cardShop.buyList;
						TraceRt.ViewEnter((235999132));
						((TeamSaveData)(parent)).GetAllCardNeedBuyInstanceID((List<int>)(buyList));
						TraceRt.ViewExit();
						List<ChessSaveInfo>.Enumerator enumerator = ((BoardViewItemBase)(cardShop.board)).u_ComBoardSkillBoard.sellList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00e6:
								num2 = 0;
								while (true)
								{
									switch (num2)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00d5;
										}
										num2 = 1;
										continue;
									}
									ChessSaveInfo current = enumerator.Current;
									cardShop.sellList.Add(current.instanceID);
									goto IL_00e6;
									continue;
									end_IL_00d5:
									break;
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
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
									break;
								default:
									if (num < ExprUtility.Multiply((-1691519837), (0)))
									{
										num2 = 0;
										continue;
									}
									break;
								}
								break;
							}
						}
						num2 = 6;
					}
					else
					{
						num2 = 0;
					}
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							if (bExit)
							{
								num2 = 4;
								continue;
							}
							break;
						case 3:
							if (((ETTask<bool>)(eTTask)).GetResult())
							{
								num2 = 1;
								continue;
							}
							goto IL_02a6;
						case 1:
							((CardShop)(cardShop)).AfterBuyAndSell();
							((NewbieGuideComponent)(((Entity)(YIUIComponent.ClientScene)).NewbieGuideComp())).TryStartDay3ExitCellBoxGuide();
							goto IL_02a6;
						case 0:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_028d;
						default:
							eTTask = ((ETTask<bool>)(((ReflectionCardShopComponent)(cardShop.shopComp)).RequestReflectionCardTrade((List<int>)(cardShop.buyList), (List<int>)(cardShop.sellList)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_028d;
						case 4:
							{
								cardShop.ExitAction();
								break;
							}
							IL_028d:
							num2 = 3;
							continue;
							IL_02a6:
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

		protected BoardViewItem board;

		protected ReflectionCardShopComponent shopComp;

		protected GameObject RedPoint;

		public Button tipsRoot;

		private Image tipsStyleMask;

		public UIStateBinder exitBtnState;

		private Transform tipsOldParent;

		private PooledUIElementCollection<Item_Info_Content> _helpItems;

		protected List<int> buyList = new List<int>();

		protected List<int> sellList = new List<int>();

		protected List<ChessSaveInfo> needBuyChessList = new List<ChessSaveInfo>();

		private string CardShopResetMsgBox = "CardShopResetMsgBox";

		protected bool bLogicOpen;

		private System.Action ExitAction;

		protected override void Initialize()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent<Evt_ReflectionShopCardRefreshed>((System.Action)(new System.Action(FreshNumText)), (((byte)(0))) != 0);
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
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent<Evt_ReflectionShopCardRefreshed>((System.Action)(new System.Action(FreshNumText)));
		}

		public void Init(BoardViewItem _board, GameObject _redPoint, Button _tipsRoot, UIStateBinder _exitBtnState, System.Action CloseCallBack, Image styleMask)
		{
			switch (0)
			{
			default:
			{
				board = _board;
				RedPoint = _redPoint;
				tipsRoot = _tipsRoot;
				tipsStyleMask = styleMask;
				exitBtnState = _exitBtnState;
				((Btn_Battle_CommonBig)(((CardShopBase)(this)).u_UIBtn_Battle_CommonBig)).InitState((0));
				((UnityEngine.Events.UnityEvent)(((Button)(((CardShopBase)(this)).u_ComBtn_CloseUIButton)).onClick)).AddListener((UnityAction)((UnityAction)(() =>
				{
					((CardShop)(this)).OnClickCloseBtn((System.Action)(CloseCallBack));
				})));
				((GameObject)(OwnerGameObject)).SetActive((((byte)(0))) != 0);
				((CardShop)(this)).SwitchToBuy();
				((VGameToggleGroup)(((CardShopBase)(this)).u_ComSwitchToggleGruopVGameToggleGroup)).OnSelectionChanged((Action<int>)(new Action<int>(OnToggleChange)));
				((Btn_Battle_CommonSmall)(((CardShopBase)(this)).u_UIBtn_Battle_CommonSmall)).SetText((string)("重置购买"));
				((Btn_Battle_CommonSmall)(((CardShopBase)(this)).u_UIBtn_Battle_CommonSmall)).InitState((3));
				((UnityEngine.Events.UnityEvent)(((Button)(((Btn_Battle_CommonSmallBase)(((CardShopBase)(this)).u_UIBtn_Battle_CommonSmall)).u_ComClickUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickResetBtn)));
				((UnityEngine.Events.UnityEvent)(((Button)(((Btn_Battle_CommonBigBase)(((CardShopBase)(this)).u_UIBtn_Battle_CommonBig)).u_ComClickUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickSettlement)));
				shopComp = ((Entity)(YIUIComponent.ClientScene)).ReflectionCardShopComp();
				((ReflectionCardShopComponent)(shopComp)).SortShopCards();
				((BoardViewItemBase)(board)).u_ComBoardSkillBoard.buyList.Clear();
				((BoardViewItemBase)(board)).u_ComBoardSkillBoard.sellList.Clear();
				((UnityEngine.Events.UnityEvent)(((SkillBoard)(((BoardViewItemBase)(board)).u_ComBoardSkillBoard)).OnBuyChessFreshed)).AddListener((UnityAction)(new UnityAction(FreshBuyList)));
				((UnityEvent<bool>)(((SkillBoard)(((BoardViewItemBase)(board)).u_ComBoardSkillBoard)).OnSellChessFreshed)).AddListener((UnityAction<bool>)(new UnityAction<bool>(FreshSellList)));
				List<ReflectionShopCardData>.Enumerator enumerator = shopComp.ShopCards.GetEnumerator();
				int num;
				try
				{
					while (true)
					{
						IL_0295:
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0256;
								}
								num = 0;
								continue;
							}
							ReflectionShopCardData current = enumerator.Current;
							((BoardViewItemBase)(board)).u_ComBoardSkillBoard.buyList.Add(ReflectionCardShopComponentSystem.GetChessSaveInfo((ReflectionShopCardData)(current)));
							goto IL_0295;
							continue;
							end_IL_0256:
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
				num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						_helpItems = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_Info_Content>((UIBase)(this));
						goto IL_0301;
					default:
						((CardShop)(this)).FreshBuyList();
						if (_helpItems == null)
						{
							num = 1;
							break;
						}
						goto IL_0301;
					case 0:
						{
							((ETTask)(((CardShop)(this)).RefreshHelpContent())).Coroutine();
							((UnityEngine.Events.UnityEvent)(((Button)(((CardShopBase)(this)).u_ComBtn_HelpUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OpenHelp)));
							return;
						}
						IL_0301:
						num = 0;
						break;
					}
				}
			}
			}
		}

		private ETTask RefreshHelpContent()
		{
			return FeatureList.RefreshHelpContent((((ReflectionCardShopComponent)(shopComp)).GetShopTipsTextID()), (PooledUIElementCollection<Item_Info_Content>)(_helpItems), (RectTransform)(((CardShopBase)(this)).u_ComHelpListRectTransform), (RectTransform)(((CardShopBase)(this)).u_ComTips_HlepDetailRectTransform), (ETextStyle)(4));
		}

		public void OpenHelp()
		{
			tipsOldParent = ((Transform)(((GameObject)(((UnityEngine.Component)(((CardShopBase)(this)).u_ComTips_HlepDetailRectTransform)).gameObject)).transform)).parent;
			((GameObject)(((UnityEngine.Component)(((CardShopBase)(this)).u_ComTips_HlepDetailRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
			((Transform)(((GameObject)(((UnityEngine.Component)(((CardShopBase)(this)).u_ComTips_HlepDetailRectTransform)).gameObject)).transform)).SetParent((Transform)(((UnityEngine.Component)(tipsRoot)).transform));
			((GameObject)(((UnityEngine.Component)(tipsRoot)).gameObject)).SetActive((((byte)(1))) != 0);
			((UnityEventBase)(((Button)(tipsRoot)).onClick)).RemoveAllListeners();
			((UnityEngine.Events.UnityEvent)(((Button)(tipsRoot)).onClick)).AddListener((UnityAction)(new UnityAction(CloseHelp)));
			((Behaviour)(tipsStyleMask)).enabled = (((byte)(0))) != 0;
			((ETTask)(((CardShop)(this)).RefreshHelpContent())).Coroutine();
		}

		public void CloseHelp()
		{
			((Transform)(((GameObject)(((UnityEngine.Component)(((CardShopBase)(this)).u_ComTips_HlepDetailRectTransform)).gameObject)).transform)).SetParent((Transform)(tipsOldParent));
			((GameObject)(((UnityEngine.Component)(((CardShopBase)(this)).u_ComTips_HlepDetailRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((GameObject)(((UnityEngine.Component)(tipsRoot)).gameObject)).SetActive((((byte)(0))) != 0);
			((UnityEventBase)(((Button)(tipsRoot)).onClick)).RemoveAllListeners();
			((Behaviour)(tipsStyleMask)).enabled = (((byte)(1))) != 0;
		}

		public void Open()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					bLogicOpen = (byte)(1) != 0;
					((ETTask)(((CardShop)(this)).OpenAsync())).Coroutine();
					return;
				}
				if (!bLogicOpen)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		[AsyncStateMachine(typeof(<OpenAsync>d__23))]
		private unsafe ETTask OpenAsync()
		{
			<OpenAsync>d__23 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void OnClickCloseBtn(System.Action CloseCallBack)
		{
			((CardShop)(this)).AsyncClose();
			CloseCallBack();
		}

		public void AsyncClose()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					bLogicOpen = (byte)(0) != 0;
					((BoardViewItemBase)(board)).u_ComBoardSkillBoard.ShopArea = null;
					((ETTask)(((CardShop)(this)).Close())).Coroutine();
					return;
				}
				if (bLogicOpen)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		[AsyncStateMachine(typeof(<Close>d__26))]
		public unsafe ETTask Close()
		{
			<Close>d__26 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void OnClickResetBtn()
		{
			int num = 0;
			object obj2 = default;
			while (true)
			{
				string text;
				switch (num)
				{
				case 2:
					if (!((CardShop)(this)).IsPvpShop())
					{
						text = "暂无内容变更，无法重置";
						goto IL_01f6;
					}
					num = 3;
					break;
				case 3:
					text = Lang.GetText((302127), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_01f6;
				case 5:
					((CardShop)(this)).ResetBoardData();
					return;
				case 4:
				{
					string text2 = Lang.GetText((ExprUtility.Xor((313923929), (313692159))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					Action<CommonPopupCallbackData> action = (CommonPopupCallbackData callbackData) =>
					{
						((CardShop)(this)).ResetBoardCallBack((CommonPopupCallbackData)(callbackData));
					};
					int num4 = 11;
					string cardShopResetMsgBox = CardShopResetMsgBox;
					int num5 = 0;
					int num6 = 0;
					TraceRt.ViewEnter((194548185));
					UIHelper.ShowBattleMessagePopup((string)(text2), (Action<CommonPopupCallbackData>)(action), (MessageBoxStyle)(num4), (string)("提示"), (string)("确定"), (string)("取消"), (string)(cardShopResetMsgBox), (((byte)num5)) != 0, (null), (CommonPopupState)(num6));
					TraceRt.ViewExit();
					return;
				}
				case 1:
					num = ((((LocalStorageComponent)(((Entity)(YIUIComponent.ClientScene)).LocalStorageComp())).GetIntAccountPref((string)(CardShopResetMsgBox), (0)) > ExprUtility.Multiply((-1691519837), (0))) ? 5 : 4);
					break;
				default:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30009), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
					num = ((!((BoardViewItem)(board)).HasDiffData()) ? 2 : 1);
					break;
				case 6:
					{
						object obj = obj2;
						int num2 = 0;
						int num3 = ExprUtility.Multiply((-1691519837), (0));
						TraceRt.ViewEnter((89862414));
						UIHelper.ShowTips((string)(obj), (TipsMode)(num2), (num3));
						TraceRt.ViewExit();
						return;
					}
					IL_01f6:
					obj2 = text;
					num = 6;
					break;
				}
			}
		}

		public void ResetBoardCallBack(CommonPopupCallbackData messageBoxCallbackData)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((CardShop)(this)).ResetBoardData();
					return;
				}
				if (messageBoxCallbackData.style == (MessageBoxStyle)(1))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void ResetBoardData()
		{
			switch (0)
			{
			}
			((BoardViewItemBase)(board)).u_ComBoardSkillBoard.buyList.Clear();
			((BoardViewItemBase)(board)).u_ComBoardSkillBoard.sellList.Clear();
			List<ReflectionShopCardData>.Enumerator enumerator = shopComp.ShopCards.GetEnumerator();
			try
			{
				while (true)
				{
					IL_007f:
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
							goto end_IL_0067;
						}
						ReflectionShopCardData current = enumerator.Current;
						((BoardViewItemBase)(board)).u_ComBoardSkillBoard.buyList.Add(ReflectionCardShopComponentSystem.GetChessSaveInfo((ReflectionShopCardData)(current)));
						goto IL_007f;
						continue;
						end_IL_0067:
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
			((BoardViewItem)(board)).ResetBoardData((((byte)(1))) != 0);
			((CardShop)(this)).FreshBuyList();
			((CardShop)(this)).FreshSellList((((byte)(0))) != 0);
		}

		public void FreshBuyList()
		{
			switch (0)
			{
			default:
			{
				int num = 0;
				List<ChessSaveInfo>.Enumerator enumerator = ((BoardViewItemBase)(board)).u_ComBoardSkillBoard.buyList.GetEnumerator();
				try
				{
					ChessSaveInfo current = default;
					while (true)
					{
						IL_00c7:
						int num2 = 3;
						while (true)
						{
							switch (num2)
							{
							case 0:
								break;
							case 3:
								if (enumerator.MoveNext())
								{
									num2 = 1;
									continue;
								}
								goto end_IL_0049;
							case 2:
								((Item_CoreCard)(YIUIFactory.Instantiate<Item_CoreCard>((RectTransform)(((CardShopBase)(this)).u_ComBuyContentRectTransform)))).Init((((byte)(1))) != 0, (SkillBoard)(((BoardViewItemBase)(board)).u_ComBoardSkillBoard));
								goto IL_00bf;
							default:
								{
									current = enumerator.Current;
									if (num >= ((Transform)(((CardShopBase)(this)).u_ComBuyContentRectTransform)).childCount)
									{
										num2 = 2;
										continue;
									}
									goto IL_00bf;
								}
								IL_00bf:
								num2 = 0;
								continue;
							}
							((Item_CoreCard)(YIUIFactory.GetOrCreateCommon<Item_CoreCard>((GameObject)(((UnityEngine.Component)(((Transform)(((CardShopBase)(this)).u_ComBuyContentRectTransform)).GetChild((num)))).gameObject)))).SetData((current), (num));
							num += 1;
							goto IL_00c7;
							continue;
							end_IL_0049:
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
				while (true)
				{
					int num2 = 0;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num2 = ((num < ((Transform)(((CardShopBase)(this)).u_ComBuyContentRectTransform)).childCount) ? 1 : 2);
							continue;
						case 2:
							((GameObject)(((UnityEngine.Component)(((CardShopBase)(this)).u_ComEmpty_BuyRectTransform)).gameObject)).SetActive((((((BoardViewItemBase)(board)).u_ComBoardSkillBoard.buyList.Count == 0) ? ((byte)1) : ((byte)0))) != 0);
							((CardShop)(this)).FreshNumText();
							return;
						}
						break;
					}
					((Item_CoreCard)(YIUIFactory.GetOrCreateCommon<Item_CoreCard>((GameObject)(((UnityEngine.Component)(((Transform)(((CardShopBase)(this)).u_ComBuyContentRectTransform)).GetChild((num)))).gameObject)))).ClearData();
					num += ExprUtility.Xor((-2097817526), (-2097817525));
				}
			}
			}
		}

		public void FreshSellList(bool bNeedChangeTog = false)
		{
			switch (0)
			{
			default:
			{
				int num = 0;
				List<ChessSaveInfo>.Enumerator enumerator = ((BoardViewItemBase)(board)).u_ComBoardSkillBoard.sellList.GetEnumerator();
				try
				{
					ChessSaveInfo current = default;
					while (true)
					{
						IL_010a:
						int num2 = 3;
						while (true)
						{
							switch (num2)
							{
							case 2:
								((Item_CoreCard)(YIUIFactory.Instantiate<Item_CoreCard>((RectTransform)(((CardShopBase)(this)).u_ComSellContentRectTransform)))).Init((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (SkillBoard)(((BoardViewItemBase)(board)).u_ComBoardSkillBoard));
								goto IL_0064;
							case 3:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0049;
								}
								num2 = 1;
								continue;
							case 0:
								break;
							default:
								{
									current = enumerator.Current;
									if (num >= ((Transform)(((CardShopBase)(this)).u_ComSellContentRectTransform)).childCount)
									{
										num2 = 2;
										continue;
									}
									goto IL_0064;
								}
								IL_0064:
								num2 = 0;
								continue;
							}
							((Item_CoreCard)(YIUIFactory.GetOrCreateCommon<Item_CoreCard>((GameObject)(((UnityEngine.Component)(((Transform)(((CardShopBase)(this)).u_ComSellContentRectTransform)).GetChild((num)))).gameObject)))).SetData((current), (num));
							num += 1;
							goto IL_010a;
							continue;
							end_IL_0049:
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
				while (true)
				{
					int num2 = 2;
					while (true)
					{
						switch (num2)
						{
						case 3:
							((VGameToggleGroup)(((CardShopBase)(this)).u_ComSwitchToggleGruopVGameToggleGroup)).SetSelectedIndex((1));
							return;
						case 0:
							((GameObject)(((UnityEngine.Component)(((CardShopBase)(this)).u_ComEmpty_RecycleRectTransform)).gameObject)).SetActive((((((BoardViewItemBase)(board)).u_ComBoardSkillBoard.sellList.Count == 0) ? ((byte)1) : ((byte)0))) != 0);
							((CardShop)(this)).FreshNumText();
							if (bNeedChangeTog)
							{
								num2 = 3;
								continue;
							}
							return;
						case 2:
							num2 = ((num >= ((Transform)(((CardShopBase)(this)).u_ComSellContentRectTransform)).childCount) ? 0 : 1);
							continue;
						}
						break;
					}
					((Item_CoreCard)(YIUIFactory.GetOrCreateCommon<Item_CoreCard>((GameObject)(((UnityEngine.Component)(((Transform)(((CardShopBase)(this)).u_ComSellContentRectTransform)).GetChild((num)))).gameObject)))).ClearData();
					num += 1;
				}
			}
			}
		}

		public void FreshNumText()
		{
			int num = 8;
			TextMeshProUGUI textMeshProUGUI3 = default;
			bool flag2 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				string text;
				switch (num)
				{
				case 4:
					((Btn_Battle_CommonBig)(((CardShopBase)(this)).u_UIBtn_Battle_CommonBig)).SetGray((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_0144;
				case 3:
					((UIStateBinder)(exitBtnState)).ApplyState((0));
					goto IL_0154;
				default:
				{
					((TMP_Text)(((CardShopBase)(this)).u_ComTxt_SellTitleTextMeshProUGUI)).SetText((string)(ZString.Format((string)("回收 [ {0} ]"), (((BoardViewItemBase)(board)).u_ComBoardSkillBoard.sellList.Count))), (((byte)(1))) != 0);
					TextMeshProUGUI textMeshProUGUI4 = ((CardShopBase)(this)).u_ComLevelTxtTextMeshProUGUI;
					if (!((CardShop)(this)).IsPvpShop())
					{
						textMeshProUGUI3 = textMeshProUGUI4;
						num = 1;
					}
					else
					{
						textMeshProUGUI3 = textMeshProUGUI4;
						num = 6;
					}
					break;
				}
				case 5:
					((UIStateBinder)(exitBtnState)).ApplyState((ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0154;
				case 0:
					((Btn_Battle_CommonBig)(((CardShopBase)(this)).u_UIBtn_Battle_CommonBig)).SetGray(((flag2 ? ((byte)1) : ((byte)0))) != 0, (((byte)(0))) != 0);
					goto IL_0144;
				case 1:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = ZString.Format((string)("等级{0}"), (shopComp.Level));
					goto IL_0327;
				case 6:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = ZString.Format((string)(Lang.GetText((302146), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (shopComp.Level));
					goto IL_0327;
				case 7:
				{
					((TMP_Text)(textMeshProUGUI)).SetText((string)(obj), (((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((CardShopBase)(this)).u_ComFreshNumTxtTextMeshProUGUI)).gameObject)).SetActive((((byte)(1))) != 0);
					((TMP_Text)(((CardShopBase)(this)).u_ComFreshNumTxtTextMeshProUGUI)).SetText((string)(ZString.Format((string)("[ 剩余刷新次数：{0} ]"), (Mathf.Max((shopComp.MaxRefreshCount - shopComp.RefreshedCount), (0))))), (((byte)(1))) != 0);
					int num2 = ((CardShop)(this)).GetPtCost();
					((Btn_Battle_CommonBig)(((CardShopBase)(this)).u_UIBtn_Battle_CommonBig)).SetPT((num2), (shopComp.Points));
					bool flag = ((SkillBoard)(((BoardViewItemBase)(board)).u_ComBoardSkillBoard)).HasChessNeedBuyOrSell();
					((GameObject)(RedPoint)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					flag2 = num2 + shopComp.Points < 0;
					num = ((!flag) ? 4 : 0);
					break;
				}
				case 2:
					{
						((Btn_Battle_CommonBig)(((CardShopBase)(this)).u_UIBtn_Battle_CommonBig)).SetShowPT((((byte)(1))) != 0);
						return;
					}
					IL_0154:
					num = 2;
					break;
					IL_0327:
					obj = text;
					textMeshProUGUI = textMeshProUGUI2;
					num = 7;
					break;
					IL_0144:
					num = ((!flag2) ? 3 : 5);
					break;
				}
			}
		}

		public void OnToggleChange(int idx)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((CardShop)(this)).SwitchToBuy();
					return;
				default:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30054), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
					num = ((idx != 0) ? 2 : 0);
					break;
				case 2:
					((CardShop)(this)).SwitchToSell();
					return;
				}
			}
		}

		public void SwitchToBuy()
		{
			((GameObject)(((UnityEngine.Component)(((CardShopBase)(this)).u_ComBuyRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
			((ScrollRect)(((CardShopBase)(this)).u_ComBuyScrollVerticalScrollRect)).verticalNormalizedPosition = (1908845755);
			((GameObject)(((UnityEngine.Component)(((CardShopBase)(this)).u_ComRecycleRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		public void SwitchToSell()
		{
			((GameObject)(((UnityEngine.Component)(((CardShopBase)(this)).u_ComBuyRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
			((GameObject)(((UnityEngine.Component)(((CardShopBase)(this)).u_ComRecycleRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
			((ScrollRect)(((CardShopBase)(this)).u_ComRecycleScrollVerticalScrollRect)).verticalNormalizedPosition = (1908845755);
		}

		public void OnExitWithSettlement(System.Action NoSaveAction, System.Action CloseAction, bool bForceOpen)
		{
			int num = 0;
			object obj2 = default;
			ShopPopupData shopPopupData11 = default;
			ShopPopupData shopPopupData12 = default;
			ShopPopupData shopPopupData8 = default;
			ShopPopupData shopPopupData7 = default;
			int num2 = default;
			ShopPopupData shopPopupData5 = default;
			ShopPopupData shopPopupData6 = default;
			object cancelText = default;
			ShopPopupData shopPopupData2 = default;
			ShopPopupData shopPopupData3 = default;
			object confirmText = default;
			while (true)
			{
				ShopPopupData shopPopupData10;
				ShopPopupData shopPopupData9;
				string text;
				ShopPopupData shopPopupData13;
				ShopPopupData shopPopupData14;
				string text3;
				string text2;
				switch (num)
				{
				case 7:
				{
					object obj = obj2;
					int num3 = 0;
					int num4 = 0;
					TraceRt.ViewEnter((342787335));
					UIHelper.ShowTips((string)(obj), (TipsMode)(num3), (num4));
					TraceRt.ViewExit();
					return;
				}
				case 1:
					shopPopupData10 = shopPopupData11;
					shopPopupData9 = shopPopupData12;
					text = Lang.GetText((302141), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_0233;
				case 6:
					shopPopupData13 = shopPopupData8;
					shopPopupData14 = shopPopupData7;
					text3 = Lang.GetText((302142), (((byte)(0))) != 0);
					goto IL_0262;
				default:
					ExitAction = CloseAction;
					num2 = ((CardShop)(this)).GetPtCost();
					num = ((num2 + shopComp.Points < 0 && !bForceOpen) ? 3 : 9);
					break;
				case 9:
				{
					TeamSaveData parent = ((BoardViewItemBase)(board)).u_ComBoardSkillBoard.boardData.parent;
					List<ChessSaveInfo> list = needBuyChessList;
					TraceRt.ViewEnter((491444204));
					((TeamSaveData)(parent)).GetAllCardNeedBuy((List<ChessSaveInfo>)(list));
					TraceRt.ViewExit();
					ShopPopupData shopPopupData15 = new ShopPopupData();
					if (!((CardShop)(this)).IsPvpShop())
					{
						shopPopupData12 = shopPopupData15;
						shopPopupData11 = shopPopupData15;
						num = 4;
					}
					else
					{
						shopPopupData12 = shopPopupData15;
						shopPopupData11 = shopPopupData15;
						num = 1;
					}
					break;
				}
				case 4:
					shopPopupData10 = shopPopupData11;
					shopPopupData9 = shopPopupData12;
					text = "放弃购买并退出";
					goto IL_0233;
				case 8:
					shopPopupData13 = shopPopupData8;
					shopPopupData14 = shopPopupData7;
					text3 = "交易并保存";
					goto IL_0262;
				case 3:
					if (((CardShop)(this)).IsPvpShop())
					{
						num = 10;
						break;
					}
					text2 = "余额不足无法保存";
					goto IL_0208;
				case 10:
					text2 = Lang.GetText((302125), (((byte)(0))) != 0);
					goto IL_0208;
				case 2:
				{
					ShopPopupData shopPopupData4 = shopPopupData5;
					shopPopupData6.CancelText = (string)cancelText;
					shopPopupData4.CancelCallback = NoSaveAction;
					if (!((CardShop)(this)).IsPvpShop())
					{
						shopPopupData7 = shopPopupData4;
						shopPopupData8 = shopPopupData4;
						num = 8;
					}
					else
					{
						shopPopupData7 = shopPopupData4;
						shopPopupData8 = shopPopupData4;
						num = 6;
					}
					break;
				}
				case 5:
					{
						ShopPopupData shopPopupData = shopPopupData2;
						shopPopupData3.ConfirmText = (string)confirmText;
						shopPopupData.ConfirmCallback = SettlementExit;
						shopPopupData.CheckFunc = board.CheckBoardData;
						shopPopupData.buyList = needBuyChessList;
						shopPopupData.sellList = ((BoardViewItemBase)(board)).u_ComBoardSkillBoard.sellList;
						shopPopupData.cost = num2;
						shopPopupData.totolPT = shopComp.Points;
						shopPopupData.savedata = ((BoardViewItemBase)(board)).u_ComBoardSkillBoard.boardData.parent;
						ShopPopupData p = shopPopupData;
						ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
						Scene scene = SceneUtil.FirstClientScene();
						Evt_ShowUIPanel<ShopPopupData> evt_ShowUIPanel = new Evt_ShowUIPanel<ShopPopupData>
						{
							PanelName = "Popup_BoardShopPanel",
							p1 = p
						};
						TraceRt.ViewEnter((ExprUtility.Xor((-339083127), (-276607233))));
						((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_ShowUIPanel));
						TraceRt.ViewExit();
						return;
					}
					IL_0233:
					cancelText = text;
					shopPopupData6 = shopPopupData9;
					shopPopupData5 = shopPopupData10;
					num = 2;
					break;
					IL_0208:
					obj2 = text2;
					num = 7;
					break;
					IL_0262:
					confirmText = text3;
					shopPopupData3 = shopPopupData14;
					shopPopupData2 = shopPopupData13;
					num = 5;
					break;
				}
			}
		}

		public void OnClickSettlement()
		{
			int num = 6;
			ShopPopupData shopPopupData5 = default;
			ShopPopupData shopPopupData7 = default;
			object obj = default;
			ShopPopupData shopPopupData14 = default;
			ShopPopupData shopPopupData13 = default;
			ShopPopupData shopPopupData10 = default;
			ShopPopupData shopPopupData8 = default;
			object cancelText = default;
			int num2 = default;
			ShopPopupData shopPopupData2 = default;
			ShopPopupData shopPopupData3 = default;
			object confirmText = default;
			while (true)
			{
				ShopPopupData shopPopupData4;
				ShopPopupData shopPopupData6;
				string text;
				string text3;
				ShopPopupData shopPopupData11;
				ShopPopupData shopPopupData9;
				string text2;
				switch (num)
				{
				case 2:
					shopPopupData4 = shopPopupData5;
					shopPopupData6 = shopPopupData7;
					text = "购买并保存芯盒";
					goto IL_02bc;
				case 0:
				{
					object obj2 = obj;
					int num3 = ExprUtility.Multiply((-1691519837), (0));
					int num4 = 0;
					TraceRt.ViewEnter((ExprUtility.Xor((-460206534), (-331530389))));
					UIHelper.ShowTips((string)(obj2), (TipsMode)(num3), (num4));
					TraceRt.ViewExit();
					return;
				}
				case 10:
					if (((CardShop)(this)).IsPvpShop())
					{
						num = 5;
						break;
					}
					text3 = "余额不足无法购买";
					goto IL_0262;
				case 8:
					shopPopupData11 = shopPopupData14;
					shopPopupData9 = shopPopupData13;
					text2 = Lang.GetText((302143), (((byte)(0))) != 0);
					goto IL_028d;
				case 7:
					shopPopupData11 = shopPopupData14;
					shopPopupData9 = shopPopupData13;
					text2 = "取消交易";
					goto IL_028d;
				case 5:
					text3 = Lang.GetText((302126), (((byte)(0))) != 0);
					goto IL_0262;
				case 4:
				{
					ShopPopupData shopPopupData15 = shopPopupData10;
					shopPopupData8.CancelText = (string)cancelText;
					if (!((CardShop)(this)).IsPvpShop())
					{
						shopPopupData7 = shopPopupData15;
						shopPopupData5 = shopPopupData15;
						num = 2;
					}
					else
					{
						shopPopupData7 = shopPopupData15;
						shopPopupData5 = shopPopupData15;
						num = 3;
					}
					break;
				}
				case 9:
				{
					TeamSaveData parent = ((BoardViewItemBase)(board)).u_ComBoardSkillBoard.boardData.parent;
					List<ChessSaveInfo> list = needBuyChessList;
					TraceRt.ViewEnter((571565953 ^ 0x263D412F));
					((TeamSaveData)(parent)).GetAllCardNeedBuy((List<ChessSaveInfo>)(list));
					TraceRt.ViewExit();
					ShopPopupData shopPopupData12 = new ShopPopupData();
					if (!((CardShop)(this)).IsPvpShop())
					{
						shopPopupData13 = shopPopupData12;
						shopPopupData14 = shopPopupData12;
						num = 7;
					}
					else
					{
						shopPopupData13 = shopPopupData12;
						shopPopupData14 = shopPopupData12;
						num = 8;
					}
					break;
				}
				default:
					num2 = ((CardShop)(this)).GetPtCost();
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30063), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
					num = ((ExprUtility.Add((num2), (shopComp.Points)) >= ExprUtility.Multiply((-1691519837), (0))) ? 9 : 10);
					break;
				case 3:
					shopPopupData4 = shopPopupData5;
					shopPopupData6 = shopPopupData7;
					text = Lang.GetText((302144), (((byte)(0))) != 0);
					goto IL_02bc;
				case 1:
					{
						ShopPopupData shopPopupData = shopPopupData2;
						shopPopupData3.ConfirmText = (string)confirmText;
						shopPopupData.ConfirmCallback = Settlement;
						shopPopupData.CheckFunc = board.CheckBoardData;
						shopPopupData.buyList = needBuyChessList;
						shopPopupData.sellList = ((BoardViewItemBase)(board)).u_ComBoardSkillBoard.sellList;
						shopPopupData.cost = num2;
						shopPopupData.totolPT = shopComp.Points;
						shopPopupData.savedata = ((BoardViewItemBase)(board)).u_ComBoardSkillBoard.boardData.parent;
						ShopPopupData p = shopPopupData;
						ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
						Scene scene = SceneUtil.FirstClientScene();
						Evt_ShowUIPanel<ShopPopupData> evt_ShowUIPanel = new Evt_ShowUIPanel<ShopPopupData>
						{
							PanelName = "Popup_BoardShopPanel",
							p1 = p
						};
						TraceRt.ViewEnter((509161558));
						((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_ShowUIPanel));
						TraceRt.ViewExit();
						return;
					}
					IL_028d:
					cancelText = text2;
					shopPopupData8 = shopPopupData9;
					shopPopupData10 = shopPopupData11;
					num = 4;
					break;
					IL_0262:
					obj = text3;
					num = 0;
					break;
					IL_02bc:
					confirmText = text;
					shopPopupData3 = shopPopupData6;
					shopPopupData2 = shopPopupData4;
					num = 1;
					break;
				}
			}
		}

		public void SettlementExit()
		{
			((ETTask)(((CardShop)(this)).SyncSettlement((((byte)(1))) != 0))).Coroutine();
		}

		public void Settlement()
		{
			((ETTask)(((CardShop)(this)).SyncSettlement((((byte)(0))) != 0))).Coroutine();
		}

		private bool IsPvpShop()
		{
			int num = 1;
			ReflectionCardShopComponent reflectionCardShopComponent = default;
			ReflectionCardShopComponent reflectionCardShopComponent3 = default;
			while (true)
			{
				ReflectionCardShopComponent reflectionCardShopComponent2;
				switch (num)
				{
				case 4:
					reflectionCardShopComponent = reflectionCardShopComponent3;
					num = ((reflectionCardShopComponent == null) ? 3 : 2);
					break;
				case 0:
					reflectionCardShopComponent2 = ((Entity)(YIUIComponent.ClientScene)).ReflectionCardShopComp();
					goto IL_007b;
				default:
					reflectionCardShopComponent2 = shopComp;
					if (reflectionCardShopComponent2 == null)
					{
						reflectionCardShopComponent3 = reflectionCardShopComponent2;
						num = 0;
						break;
					}
					goto IL_007b;
				case 2:
					return ((ReflectionCardShopComponent)(reflectionCardShopComponent)).GetShopType() == (EReflectionCardShopType)2;
				case 3:
					{
						return (byte)(0) != 0;
					}
					IL_007b:
					reflectionCardShopComponent3 = reflectionCardShopComponent2;
					num = 4;
					break;
				}
			}
		}

		public int GetPtCost()
		{
			switch (0)
			{
			default:
			{
				buyList.Clear();
				sellList.Clear();
				TeamSaveData parent = ((BoardViewItemBase)(board)).u_ComBoardSkillBoard.boardData.parent;
				List<int> list = buyList;
				TraceRt.ViewEnter((420356697));
				((TeamSaveData)(parent)).GetAllCardNeedBuyInstanceID((List<int>)(list));
				TraceRt.ViewExit();
				List<ChessSaveInfo>.Enumerator enumerator = ((BoardViewItemBase)(board)).u_ComBoardSkillBoard.sellList.GetEnumerator();
				try
				{
					while (true)
					{
						IL_00b6:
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
								goto end_IL_009c;
							}
							ChessSaveInfo current = enumerator.Current;
							sellList.Add(current.instanceID);
							goto IL_00b6;
							continue;
							end_IL_009c:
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
				return 0 switch
				{
					_ => ((ReflectionCardShopComponent)(shopComp)).GetTradePrice((List<int>)(buyList), (List<int>)(sellList)).Item2, 
				};
			}
			}
		}

		[AsyncStateMachine(typeof(<SyncSettlement>d__43))]
		public unsafe ETTask SyncSettlement(bool bExit)
		{
			<SyncSettlement>d__43 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.bExit = bExit;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void AfterBuyAndSell()
		{
			((BoardViewItemBase)(board)).u_ComBoardSkillBoard.sellList.Clear();
			BoardData boardData = ((BoardViewItemBase)(board)).u_ComBoardSkillBoard.boardData;
			TraceRt.ViewEnter((415987318));
			((BoardData)(boardData)).BuyAndSellCallBack();
			TraceRt.ViewExit();
			((CardShop)(this)).FreshSellList((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((BoardViewItem)(board)).SaveCurBoard();
			((BoardViewItem)(board)).FreshCurBoard();
			((CardShop)(this)).FreshNumText();
		}
	}
}
