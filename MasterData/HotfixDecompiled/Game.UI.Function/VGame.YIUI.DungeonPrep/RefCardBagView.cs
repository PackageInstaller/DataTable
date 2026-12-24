namespace VGame.YIUI.DungeonPrep
{
	public sealed class RefCardBagView : RefCardBagViewBase, IYIUIOpen<RefCardBagViewOpenArgs>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public RefCardBagViewOpenArgs args;

			public RefCardBagView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				RefCardBagView refCardBagView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 3 : 4);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0086;
						case 1:
							refCardBagView.OnCardsChanged = args.OnCardsChanged;
							refCardBagView._bagList = args.BagList;
							((RefCardBagView)(refCardBagView)).SetEditable(((args.Editable ? ((byte)1) : ((byte)0))) != 0);
							((RefCardBagView)(refCardBagView)).SetData((ReflectionBagData)(args.Bag), (List<ReflectionBagCardData>)(args.SelectedCards), (args.MaxPoint));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0086;
						case 0:
							flag = (byte)(0) != 0;
							break;
						default:
							num2 = ((args == null) ? 0 : 1);
							continue;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0086:
							num2 = 5;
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
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		private const int CardHelpTextID = 300800;

		private const int RecordHelpTextID = 300801;

		private const int CardHelpTitleTextID = 300871;

		private const int RecordHelpTitleTextID = 300872;

		private ReflectionBagData _bag;

		private List<ReflectionBagCardData> _selectedCards = new List<ReflectionBagCardData>();

		private List<ReflectionBagData> _bagList;

		private int _maxPoint;

		public Action<ReflectionBagData, List<ReflectionBagCardData>> OnCardsChanged;

		private bool _editable = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public RectTransform GuideBagGroupRect
		{
			get
			{
				int num = 0;
				Item_ReflectionCardBlueBagGroup item_ReflectionCardBlueBagGroup = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return null;
					case 2:
						return item_ReflectionCardBlueBagGroup.OwnerRectTransform;
					}
					Item_ReflectionCardBlueBagGroup item_ReflectionCardBlueBagGroup2 = ((RefCardBagViewBase)(this)).u_UIItem_ReflectionCardBlueBagGroup;
					if (item_ReflectionCardBlueBagGroup2 == null)
					{
						item_ReflectionCardBlueBagGroup = item_ReflectionCardBlueBagGroup2;
						num = 1;
					}
					else
					{
						item_ReflectionCardBlueBagGroup = item_ReflectionCardBlueBagGroup2;
						num = 2;
					}
				}
			}
		}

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
			OnCardsChanged = null;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__15))]
		public unsafe ETTask<bool> OnOpen(RefCardBagViewOpenArgs args)
		{
			<OnOpen>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.args = args;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventBtnCardHelpAction()
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Panel_SmallTipsPanel, Panel_SmallTipsPanelData>((Panel_SmallTipsPanelData)(new Panel_SmallTipsPanelData
			{
				target = (((UnityEngine.Component)(((RefCardBagViewBase)(this)).u_ComBtn_HelpUIButton)).transform as RectTransform),
				desc = Lang.GetText((300800), (((byte)(0))) != 0),
				title = Lang.GetText((300871), (((byte)(0))) != 0),
				corner = (TipsAlignCorner)ExprUtility.Xor((-2097817526), (-2097817525)),
				dir = (TipsAlignDir)ExprUtility.Add((2018297415), (-2018297411))
			}), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
		}

		protected override void OnEventBtnRecordHelpAction()
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Panel_SmallTipsPanel, Panel_SmallTipsPanelData>((Panel_SmallTipsPanelData)(new Panel_SmallTipsPanelData
			{
				target = (((UnityEngine.Component)(((RefCardBagViewBase)(this)).u_ComBtn_HelpUIButton_1)).transform as RectTransform),
				desc = Lang.GetText((300801), (((byte)(0))) != 0),
				title = Lang.GetText((ExprUtility.Add((1544075819), (-1543774947))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0),
				corner = (TipsAlignCorner)(1),
				dir = (TipsAlignDir)(4)
			}), (EWindowOpenOption)(0)))).Coroutine();
		}

		public void SetData(ReflectionBagData bag, List<ReflectionBagCardData> selectedCards, int maxPoint)
		{
			int num = 1;
			RefCardBagView refCardBagView3 = default;
			RefCardBagView refCardBagView = default;
			List<ReflectionBagCardData> selectedCards2 = default;
			while (true)
			{
				RefCardBagView refCardBagView2;
				List<ReflectionBagCardData> list;
				switch (num)
				{
				case 0:
					refCardBagView2 = refCardBagView3;
					list = new List<ReflectionBagCardData>();
					goto IL_0056;
				case 2:
					refCardBagView2 = refCardBagView3;
					list = new List<ReflectionBagCardData>(selectedCards);
					goto IL_0056;
				case 3:
					{
						refCardBagView._selectedCards = selectedCards2;
						_maxPoint = maxPoint;
						((RefCardBagView)(this)).Refresh();
						return;
					}
					IL_0056:
					selectedCards2 = list;
					refCardBagView = refCardBagView2;
					num = 3;
					continue;
				}
				_bag = bag;
				if (selectedCards == null)
				{
					refCardBagView3 = this;
					num = 0;
				}
				else
				{
					refCardBagView3 = this;
					num = 2;
				}
			}
		}

		public void SetEditable(bool editable)
		{
			_editable = editable;
			((RefCardBagView)(this)).Refresh();
		}

		private void OpenSelectPanel()
		{
						goto __obf_state_673_default;
			__obf_state_673_default:
				if (_editable)
				{
					goto __obf_state_673_0;
				}
				return;
			__obf_state_673_0:
				if (!CommissionPrepUtil.IsRunning())
				{
					goto __obf_state_673_1;
				}
				return;
			__obf_state_673_1:
				DungeonNewbieGuide.FireComplete((string)("DungeonPrep_refCardBag_openSelect"));
				((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<ReflectionCardBagSelectPanel, ReflectionCardBagSelectParam>((ReflectionCardBagSelectParam)(new ReflectionCardBagSelectParam
				{
					OnComplete = OnSelectComplete
				}), (EWindowOpenOption)(0)))).Coroutine();
				return;


		}

		private void OnCardClick(ReflectionBagCardData card)
		{
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((9999), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
			((RefCardBagView)(this)).OpenSelectPanel();
		}

		private void OnSelectComplete(ReflectionBagData bag, List<ReflectionBagCardData> selected)
		{
			int num = 8;
			RefCardBagView refCardBagView3 = default;
			List<ReflectionBagCardData> selectedCards = default;
			RefCardBagView refCardBagView7 = default;
			RefCardBagView refCardBagView2 = default;
			RefCardBagView refCardBagView5 = default;
			object bag2 = default;
			Action<ReflectionBagData, List<ReflectionBagCardData>> action = default;
			while (true)
			{
				RefCardBagView refCardBagView6;
				object obj;
				RefCardBagView refCardBagView4;
				List<ReflectionBagCardData> list;
				RefCardBagView refCardBagView;
				switch (num)
				{
				case 9:
					refCardBagView3._selectedCards = selectedCards;
					if (_selectedCards.Count <= 0)
					{
						refCardBagView7 = this;
						num = 0;
					}
					else
					{
						refCardBagView7 = this;
						num = 6;
					}
					break;
				case 0:
					refCardBagView6 = refCardBagView7;
					obj = null;
					goto IL_0114;
				case 3:
					refCardBagView4 = refCardBagView2;
					list = new List<ReflectionBagCardData>();
					goto IL_00ed;
				case 2:
					refCardBagView4 = refCardBagView2;
					list = new List<ReflectionBagCardData>(selected);
					goto IL_00ed;
				case 7:
					refCardBagView = refCardBagView2;
					if (selected.Count <= 0)
					{
						goto IL_00d5;
					}
					refCardBagView2 = refCardBagView;
					num = 2;
					break;
				case 5:
					return;
				case 6:
					refCardBagView6 = refCardBagView7;
					obj = bag;
					goto IL_0114;
				case 1:
				{
					refCardBagView5._bag = (ReflectionBagData)bag2;
					((RefCardBagView)(this)).Refresh();
					Action<ReflectionBagData, List<ReflectionBagCardData>> onCardsChanged = OnCardsChanged;
					if (onCardsChanged == null)
					{
						action = onCardsChanged;
						num = 5;
					}
					else
					{
						action = onCardsChanged;
						num = 4;
					}
					break;
				}
				default:
					refCardBagView = this;
					if (selected != null)
					{
						refCardBagView2 = refCardBagView;
						num = 7;
						break;
					}
					goto IL_00d5;
				case 4:
					{
						action(_bag, new List<ReflectionBagCardData>(_selectedCards));
						return;
					}
					IL_00ed:
					selectedCards = list;
					refCardBagView3 = refCardBagView4;
					num = 9;
					break;
					IL_0114:
					bag2 = obj;
					refCardBagView5 = refCardBagView6;
					num = 1;
					break;
					IL_00d5:
					refCardBagView2 = refCardBagView;
					num = 3;
					break;
				}
			}
		}

		private void Refresh()
		{
						goto __obf_state_674_default;
			__obf_state_674_default:
				if ((UnityEngine.Object)(((RefCardBagViewBase)(this)).u_ComTitleRectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_674_1;
				}
				goto IL_0063;
			__obf_state_674_1:
				((GameObject)(((UnityEngine.Component)(((RefCardBagViewBase)(this)).u_ComTitleRectTransform)).gameObject)).SetActive(((_editable ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0063;
			__obf_state_674_0:
				{
					((RefCardBagView)(this)).RefreshCommissionRunningTips();
					return;
				}
			IL_0063:
				goto __obf_state_674_0;


		}

		public void RefreshCommissionRunningTips()
		{
			int num = 13;
			bool flag = default;
			int num9 = default;
			HashSet<int> hashSet3 = default;
			int num7 = default;
			ReflectionBagData reflectionBagData3 = default;
			Item_ReflectionCardBlueBagGroup item_ReflectionCardBlueBagGroup3 = default;
			bool flag2 = default;
			bool flag3 = default;
			Item_ReflectionCardBlueBagGroup item_ReflectionCardBlueBagGroup = default;
			ReflectionBagData reflectionBagData = default;
			int num3 = default;
			HashSet<int> hashSet = default;
			int num4 = default;
			object obj = default;
			int num2 = default;
			while (true)
			{
				int num5;
				Item_ReflectionCardBlueBagGroup item_ReflectionCardBlueBagGroup2;
				ReflectionBagData reflectionBagData2;
				int num6;
				HashSet<int> hashSet2;
				int num8;
				object obj2;
				switch (num)
				{
				case 12:
					if (_editable)
					{
						num = 4;
						break;
					}
					goto IL_0118;
				case 4:
				{
					Item_ReflectionCardBlueBagGroup item_ReflectionCardBlueBagGroup4 = ((RefCardBagViewBase)(this)).u_UIItem_ReflectionCardBlueBagGroup;
					ReflectionBagData bag = _bag;
					int num10 = ((RefCardBagView)(this)).GetBagIndex();
					HashSet<int> hashSet4 = ((RefCardBagView)(this)).BuildSelectedIds();
					int num11 = _maxPoint - ((RefCardBagView)(this)).CalcUsedCost();
					if (!flag)
					{
						num9 = num11;
						hashSet3 = hashSet4;
						num7 = num10;
						reflectionBagData3 = bag;
						item_ReflectionCardBlueBagGroup3 = item_ReflectionCardBlueBagGroup4;
						num = 10;
					}
					else
					{
						num9 = num11;
						hashSet3 = hashSet4;
						num7 = num10;
						reflectionBagData3 = bag;
						item_ReflectionCardBlueBagGroup3 = item_ReflectionCardBlueBagGroup4;
						num = 7;
					}
					break;
				}
				case 2:
					num5 = (((CommissionPrepUtil.IsRunning() ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_025f;
				case 5:
					((Item_ReflectionCardBlueBagGroup)(((RefCardBagViewBase)(this)).u_UIItem_ReflectionCardBlueBagGroup)).SetAddCard((System.Action)(new System.Action(OpenSelectPanel)));
					goto IL_010d;
				case 9:
					if (flag2 | flag3)
					{
						num = 11;
					}
					else
					{
						num = (flag ? 5 : 0);
					}
					break;
				case 10:
					item_ReflectionCardBlueBagGroup2 = item_ReflectionCardBlueBagGroup3;
					reflectionBagData2 = reflectionBagData3;
					num6 = num7;
					hashSet2 = hashSet3;
					num8 = num9;
					obj2 = null;
					goto IL_0296;
				case 8:
					num5 = 0;
					goto IL_025f;
				case 7:
					item_ReflectionCardBlueBagGroup2 = item_ReflectionCardBlueBagGroup3;
					reflectionBagData2 = reflectionBagData3;
					num6 = num7;
					hashSet2 = hashSet3;
					num8 = num9;
					obj2 = new Action<ReflectionBagCardData>(OnCardClick);
					goto IL_0296;
				case 11:
					((Item_ReflectionCardBlueBagGroup)(((RefCardBagViewBase)(this)).u_UIItem_ReflectionCardBlueBagGroup)).SetSelectedCards((ReflectionBagData)(_bag), (((RefCardBagView)(this)).GetBagIndex()), (List<ReflectionBagCardData>)(_selectedCards), (Action<ReflectionBagCardData>)(null), (Action<ReflectionBagCardData, RectTransform>)(null));
					goto IL_010d;
				default:
					num = (_editable ? 2 : 8);
					break;
				case 1:
					((Item_ReflectionCardBlueBagGroup)(item_ReflectionCardBlueBagGroup)).SetData((ReflectionBagData)(reflectionBagData), (num3), (HashSet<int>)(hashSet), (num4), (Action<ReflectionBagCardData>)(obj), (Action<ReflectionBagCardData, RectTransform>)(null), (Action<int>)(null), (Action<ReflectionBagData>)(null), (((byte)(0))) != 0);
					goto IL_010d;
				case 0:
					((Item_ReflectionCardBlueBagGroup)(((RefCardBagViewBase)(this)).u_UIItem_ReflectionCardBlueBagGroup)).SetSelectedCards((ReflectionBagData)(null), (0), (List<ReflectionBagCardData>)(null), (Action<ReflectionBagCardData>)(null), (Action<ReflectionBagCardData, RectTransform>)(null));
					goto IL_010d;
				case 3:
					flag = (byte)num2 != 0;
					flag2 = RefCardBagView.HasRealCard((ReflectionBagData)(_bag));
					flag3 = RefCardBagView.HasRealCard((List<ReflectionBagCardData>)(_selectedCards));
					if (flag2)
					{
						num = 12;
						break;
					}
					goto IL_0118;
				case 6:
					{
						((RefCardBagView)(this)).RefreshValueText();
						((RefCardBagView)(this)).RefreshTitleText();
						((GameObject)(((UnityEngine.Component)(((RefCardBagViewBase)(this)).u_ComImg_MaskRectTransform)).gameObject)).SetActive(((CommissionPrepUtil.IsRunning() ? ((byte)1) : ((byte)0))) != 0);
						CommissionPrepUtil.ApplyCountDown((RectTransform)(((RefCardBagViewBase)(this)).u_ComCountDownTipsRectTransform), (Tips_Commission_CountDown)(((RefCardBagViewBase)(this)).u_UITips_Commission_CountDown));
						return;
					}
					IL_010d:
					num = 6;
					break;
					IL_0296:
					obj = obj2;
					num4 = num8;
					hashSet = hashSet2;
					num3 = num6;
					reflectionBagData = reflectionBagData2;
					item_ReflectionCardBlueBagGroup = item_ReflectionCardBlueBagGroup2;
					num = 1;
					break;
					IL_025f:
					num2 = num5;
					num = 3;
					break;
					IL_0118:
					num = 9;
					break;
				}
			}
		}

		private void RefreshTitleText()
		{
			int num = 3;
			TextMeshProUGUI textMeshProUGUI3 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				string text;
				switch (num)
				{
				case 2:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = "已继承的心得卡";
					goto IL_00b0;
				case 4:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = "继承心得卡";
					goto IL_00b0;
				case 0:
				{
					TextMeshProUGUI textMeshProUGUI4 = ((RefCardBagViewBase)(this)).u_ComTxt_TitleTextMeshProUGUI;
					if (((HashSet<int>)(((RefCardBagView)(this)).BuildSelectedIds())).Count <= ExprUtility.Multiply((-1691519837), (0)))
					{
						textMeshProUGUI3 = textMeshProUGUI4;
						num = 4;
					}
					else
					{
						textMeshProUGUI3 = textMeshProUGUI4;
						num = 2;
					}
					break;
				}
				default:
					if (!(UnityEngine.Object)(((RefCardBagViewBase)(this)).u_ComTxt_TitleTextMeshProUGUI) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return;
				case 1:
					{
						((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
						return;
					}
					IL_00b0:
					obj = text;
					textMeshProUGUI = textMeshProUGUI2;
					num = 1;
					break;
				}
			}
		}

		private int GetBagIndex()
		{
						goto __obf_state_675_default;
			__obf_state_675_4:
				return ExprUtility.Multiply((-1691519837), (0));
			__obf_state_675_default:
				if (_bag != null)
				{
					goto __obf_state_675_2;
				}
				goto IL_0059;
			__obf_state_675_0:
				{
					int num2 = _bagList.FindIndex((ReflectionBagData x) => ((x != null) ? 0 : 1) switch
					{
						1 => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
						_ => x.BagID == _bag.BagID, 
					});
					if (num2 >= 0)
					{
						return num2;
					}
					goto __obf_state_675_3;
				}
			__obf_state_675_2:
				if (_bagList != null)
				{
					goto __obf_state_675_0;
				}
				goto IL_0059;
			__obf_state_675_3:
				{
					return 0;
				}
			IL_0059:
				goto __obf_state_675_4;


		}

		private static bool HasRealCard(ReflectionBagData bag)
		{
			object obj = bag?.ChessInfoList;
			int num = 0;
			ReflectionBagCardData current = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((obj != null) ? 1 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
				case 1:
				{
					List<ReflectionBagCardData>.Enumerator enumerator = bag.ChessInfoList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_009f:
							num = 3;
							while (true)
							{
								switch (num)
								{
								case 3:
									if (!enumerator.MoveNext())
									{
										goto end_IL_006c;
									}
									num = 1;
									continue;
								case 2:
									return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								default:
									current = enumerator.Current;
									if (current != null)
									{
										num = 0;
										continue;
									}
									break;
								case 0:
									if (current.ChessID != 0)
									{
										num = 2;
										continue;
									}
									break;
								}
								goto IL_009f;
								continue;
								end_IL_006c:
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
						_ => (byte)(0) != 0, 
					};
				}
				}
			}
		}

		private static bool HasRealCard(List<ReflectionBagCardData> cards)
		{
			switch ((cards != null) ? 1 : 0)
			{
			default:
				return (byte)(0) != 0;
			case 1:
			{
				List<ReflectionBagCardData>.Enumerator enumerator = cards.GetEnumerator();
				try
				{
					ReflectionBagCardData current = default;
					while (true)
					{
						IL_0078:
						int num = 1;
						while (true)
						{
							switch (num)
							{
							default:
								current = enumerator.Current;
								if (current != null)
								{
									num = 2;
									continue;
								}
								break;
							case 0:
								return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							case 1:
								if (enumerator.MoveNext())
								{
									num = 3;
									continue;
								}
								goto end_IL_0048;
							case 2:
								if (current.ChessID != 0)
								{
									num = 0;
									continue;
								}
								break;
							}
							goto IL_0078;
							continue;
							end_IL_0048:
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
					_ => (byte)(0) != 0, 
				};
			}
			}
		}

		private HashSet<int> BuildSelectedIds()
		{
			switch (0)
			{
			default:
			{
				HashSet<int> hashSet = new HashSet<int>();
				List<ReflectionBagCardData>.Enumerator enumerator = _selectedCards.GetEnumerator();
				try
				{
					ReflectionBagCardData current = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								return hashSet;
							case 3:
								if (current.ChessID > ExprUtility.Multiply((-1691519837), (0)))
								{
									num = 1;
									continue;
								}
								break;
							default:
								current = enumerator.Current;
								if (current != null)
								{
									num = 3;
									continue;
								}
								break;
							case 1:
								((HashSet<int>)(hashSet)).Add((current.ChessID));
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

		private int CalcUsedCost()
		{
			switch (0)
			{
			default:
			{
				int num = ExprUtility.Multiply((-1691519837), (0));
				List<ReflectionBagCardData>.Enumerator enumerator = _selectedCards.GetEnumerator();
				try
				{
					ReflectionBagCardData current = default;
					while (true)
					{
						int num2 = 1;
						while (true)
						{
							switch (num2)
							{
							case 2:
								num += current.Cost;
								break;
							case 1:
								if (enumerator.MoveNext())
								{
									num2 = 0;
									continue;
								}
								return num;
							default:
								current = enumerator.Current;
								if (current != null)
								{
									num2 = 2;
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

		private void RefreshValueText()
		{
			((TMP_Text)(((RefCardBagViewBase)(this)).u_ComTxt_ValueTextMeshProUGUI)).text = (string)(ZString.Format((string)("( {0}/{1} )"), (((RefCardBagView)(this)).CalcUsedCost()), (_maxPoint)));
		}
	}
}
