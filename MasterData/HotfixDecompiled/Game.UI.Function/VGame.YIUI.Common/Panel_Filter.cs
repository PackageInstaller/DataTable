namespace VGame.YIUI.Common
{
	public sealed class Panel_Filter : Panel_FilterBase
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Predicate<FilterOptions> <>9__14_0;

			public static Predicate<FilterOptions> <>9__14_1;

			internal bool <Init>b__14_0(FilterOptions x)
			{
				return (BindableProperty<bool>)(x.isSelect);
			}

			internal bool <Init>b__14_1(FilterOptions x)
			{
				return (BindableProperty<bool>)(x.isSelect);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <MatchItemsAsync>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Panel_Filter <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Panel_Filter panel_Filter = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 0);
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							if (panel_Filter.items == null)
							{
								break;
							}
							num2 = 2;
							continue;
						case 2:
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<FilterOptions>)(panel_Filter.allOpts), (PooledUIElementCollection<Item_DropMenu>)(panel_Filter.items), (Action<FilterOptions, Item_DropMenu, int>)(new Action<FilterOptions, Item_DropMenu, int>(panel_Filter.SetItemData)), (RectTransform)(((Panel_FilterBase)(panel_Filter)).u_ComItemListRectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0086;
						case 1:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0086;
						case 4:
							{
								((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
								break;
							}
							IL_0086:
							num2 = 4;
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

		private PooledUIElementCollection<Item_DropMenu> items;

		private List<FilterOptions> allOpts = new List<FilterOptions>();

		private List<FilterOptions> selectOps = new List<FilterOptions>();

		private BindableProperty<List<FilterOptions>> _selectOptionsBP;

		private BindableProperty<int> _sortBy;

		private int labelMaxCount = 2;

		private int _maxSelectCount = 1;

		private int _minSelectCount = ExprUtility.Xor((-2097817526), (-2097817525));

		private const int Play_ui_system_common_entrance_tiny = 30015;

		protected override void Initialize()
		{
			items = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_DropMenu>((UIBase)(this));
			((UIBase)(((Panel_FilterBase)(this)).u_UIItem_DropMenu)).SetActive((((byte)(0))) != 0);
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
						goto __obf_state_1301_default;
			__obf_state_1301_1:
				if (((PooledUIElementCollection<Item_DropMenu>)(items)).Count <= 0)
				{
					goto __obf_state_1301_3;
				}
				return;
			__obf_state_1301_3:
				if (allOpts.Count == 0)
				{
					return;
				}
				goto __obf_state_1301_2;
			__obf_state_1301_default:
				if (items != null)
				{
					goto __obf_state_1301_1;
				}
				return;
			__obf_state_1301_2:
				((ETTask)(((Panel_Filter)(this)).MatchItemsAsync())).Coroutine();
				return;


		}

		protected override void OnDisable()
		{
			int num = 0;
			PooledUIElementCollection<Item_DropMenu> pooledUIElementCollection = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					((PooledUIElementCollection<Item_DropMenu>)(pooledUIElementCollection)).Clear();
					return;
				}
				PooledUIElementCollection<Item_DropMenu> pooledUIElementCollection2 = items;
				if (pooledUIElementCollection2 == null)
				{
					pooledUIElementCollection = pooledUIElementCollection2;
					num = 2;
				}
				else
				{
					pooledUIElementCollection = pooledUIElementCollection2;
					num = 1;
				}
			}
		}

		protected override void OnDestroy()
		{
			int num = 1;
			PooledUIElementCollection<Item_DropMenu> pooledUIElementCollection2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					PooledUIElementCollection<Item_DropMenu> pooledUIElementCollection = items;
					if (pooledUIElementCollection == null)
					{
						pooledUIElementCollection2 = pooledUIElementCollection;
						num = 5;
					}
					else
					{
						pooledUIElementCollection2 = pooledUIElementCollection;
						num = 4;
					}
					break;
				}
				case 4:
					((PooledUIElementCollection<Item_DropMenu>)(pooledUIElementCollection2)).Dispose();
					goto case 5;
				case 5:
					num = 0;
					break;
				default:
					if ((UnityEngine.Object)(((Panel_FilterBase)(this)).u_ComDropMenuUIClickOutside))
					{
						num = 2;
						break;
					}
					goto IL_0026;
				case 2:
					((UIClickOutside)(((Panel_FilterBase)(this)).u_ComDropMenuUIClickOutside)).StopClickOutside();
					goto IL_0026;
				case 0:
					{
						items = null;
						return;
					}
					IL_0026:
					num = 3;
					break;
				}
			}
		}

		public void Init(Panel_FilterData panel_FilterData)
		{
			int num = 8;
			TextMeshProUGUI textMeshProUGUI5 = default;
			object obj2 = default;
			List<FilterOptions> list6 = default;
			List<FilterOptions> list5 = default;
			TextMeshProUGUI textMeshProUGUI2 = default;
			List<FilterOptions> list2 = default;
			Predicate<FilterOptions> match = default;
			FilterOptions filterOptions = default;
			TextMeshProUGUI textMeshProUGUI4 = default;
			Predicate<FilterOptions> match2 = default;
			while (true)
			{
				List<FilterOptions> list3;
				List<FilterOptions> list4;
				Predicate<FilterOptions> predicate2;
				TextMeshProUGUI textMeshProUGUI3;
				object obj;
				TextMeshProUGUI textMeshProUGUI;
				List<FilterOptions> list;
				Predicate<FilterOptions> predicate;
				switch (num)
				{
				case 13:
					((TMP_Text)(textMeshProUGUI5)).text = (string)(obj2);
					goto IL_011a;
				case 12:
					((GameObject)(((UnityEngine.Component)(((Panel_FilterBase)(this)).u_ComImg_LineRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObject)(((UnityEngine.Component)(((Panel_FilterBase)(this)).u_ComBtn_ClearRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_0125;
				case 1:
					list3 = list6;
					list4 = list5;
					predicate2 = (<>c.<>9__14_0 = (FilterOptions x) => (BindableProperty<bool>)(x.isSelect));
					goto IL_029c;
				case 9:
					((UIClickOutside)(((Panel_FilterBase)(this)).u_ComDropMenuUIClickOutside)).StartClickOutside((System.Action)(new System.Action(OnEventClickFilterAction)));
					goto IL_010f;
				case 10:
				{
					TextMeshProUGUI textMeshProUGUI6 = textMeshProUGUI2;
					FilterOptions filterOptions2 = list2.Find(match);
					if (filterOptions2 == null)
					{
						filterOptions = filterOptions2;
						textMeshProUGUI4 = textMeshProUGUI6;
						num = 0;
					}
					else
					{
						filterOptions = filterOptions2;
						textMeshProUGUI4 = textMeshProUGUI6;
						num = 2;
					}
					break;
				}
				case 0:
					textMeshProUGUI3 = textMeshProUGUI4;
					obj = null;
					goto IL_02ea;
				case 7:
					((ETTask)(((Panel_Filter)(this)).MatchItemsAsync())).Coroutine();
					if ((UnityEngine.Object)(((Panel_FilterBase)(this)).u_ComDropMenuUIClickOutside))
					{
						num = 9;
						break;
					}
					goto IL_010f;
				case 5:
					textMeshProUGUI = textMeshProUGUI2;
					list = list2;
					predicate = (<>c.<>9__14_1 = (FilterOptions x) => (BindableProperty<bool>)(x.isSelect));
					goto IL_02bb;
				case 2:
					textMeshProUGUI3 = textMeshProUGUI4;
					obj = filterOptions.name;
					goto IL_02ea;
				case 4:
					if (_maxSelectCount == (1))
					{
						num = 3;
						break;
					}
					goto IL_011a;
				case 6:
					list6.AddRange(list5.FindAll(match2));
					_sortBy = panel_FilterData.SortBy;
					if (!panel_FilterData.NeedClearBtn)
					{
						num = 12;
						break;
					}
					goto IL_0125;
				default:
					_maxSelectCount = panel_FilterData.MaxSelectCount;
					_minSelectCount = panel_FilterData.MinSelectCount;
					_selectOptionsBP = panel_FilterData.SelectOptionsBP;
					selectOps = ((BindableProperty<List<FilterOptions>>)(_selectOptionsBP)).Value;
					allOpts = panel_FilterData.FilterOptionsBP;
					list3 = selectOps;
					list4 = allOpts;
					predicate2 = <>c.<>9__14_0;
					if (predicate2 == null)
					{
						match2 = predicate2;
						list5 = list4;
						list6 = list3;
						num = 1;
						break;
					}
					goto IL_029c;
				case 3:
					textMeshProUGUI = ((Panel_FilterBase)(this)).u_ComTxt_BtnTextMeshProUGUI;
					list = allOpts;
					predicate = <>c.<>9__14_1;
					if (predicate == null)
					{
						match = predicate;
						list2 = list;
						textMeshProUGUI2 = textMeshProUGUI;
						num = 5;
						break;
					}
					goto IL_02bb;
				case 11:
					{
						((Panel_Filter)(this)).RefreshLabel();
						return;
					}
					IL_010f:
					num = 11;
					break;
					IL_029c:
					match2 = predicate2;
					list5 = list4;
					list6 = list3;
					num = 6;
					break;
					IL_02bb:
					match = predicate;
					list2 = list;
					textMeshProUGUI2 = textMeshProUGUI;
					num = 10;
					break;
					IL_0125:
					num = 4;
					break;
					IL_02ea:
					obj2 = obj;
					textMeshProUGUI5 = textMeshProUGUI3;
					num = 13;
					break;
					IL_011a:
					num = 7;
					break;
				}
			}
		}

		public void InitSort()
		{
						goto __obf_state_1302_default;
			__obf_state_1302_1:
				if (_sortBy != null)
				{
					goto __obf_state_1302_2;
				}
				return;
			__obf_state_1302_2:
				((UIStateBinder)(((Panel_FilterBase)(this)).u_ComSortBy)).ApplyState((1));
				((BindableProperty<int>)(_sortBy)).SetValue((1));
				return;
			__obf_state_1302_default:
				if ((UnityEngine.Object)(((Panel_FilterBase)(this)).u_ComSortBy))
				{
					goto __obf_state_1302_1;
				}
				return;


		}

		[AsyncStateMachine(typeof(<MatchItemsAsync>d__16))]
		private unsafe ETTask MatchItemsAsync()
		{
			<MatchItemsAsync>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetItemData(FilterOptions data, Item_DropMenu item, int idx)
		{
			((Item_DropMenu)(item)).SetData((FilterOptions)(data));
			((Item_DropMenu)(item)).SetSelectAction((Action<FilterOptions>)(new Action<FilterOptions>(OnClickSelect)));
			((Item_DropMenu)(item)).SetLineVisible((((idx < allOpts.Count - (1)) ? ((byte)1) : ((byte)0))) != 0);
		}

		private void OnClickSelect(FilterOptions filterOptions)
		{
			bool flag = default;
						goto __obf_state_1303_default;
			__obf_state_1303_0:
				((BindableProperty<bool>)(selectOps[0].isSelect)).Value = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
				selectOps.RemoveAt(ExprUtility.Multiply((-1691519837), (0)));
				selectOps.Add(filterOptions);
				goto IL_00cb;
			__obf_state_1303_1:
				if (selectOps.Count >= _maxSelectCount)
				{
					goto __obf_state_1303_2;
				}
				goto IL_00cb;
			__obf_state_1303_2:
				if (selectOps.Count > 0)
				{
					goto __obf_state_1303_0;
				}
				goto IL_00cb;
			__obf_state_1303_4:
				if (selectOps.Count <= _minSelectCount)
				{
					return;
				}
				goto IL_00a3;
			__obf_state_1303_default:
				flag = (((BindableProperty<bool>)(filterOptions.isSelect)).Value ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				if (!flag)
				{
					goto __obf_state_1303_4;
				}
				goto IL_00a3;
			__obf_state_1303_3:
				{
					((BindableProperty<bool>)(filterOptions.isSelect)).Value = ((flag ? ((byte)1) : ((byte)0))) != 0;
					((Panel_Filter)(this)).DispatchSelectChange();
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30015), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
					return;
				}
			IL_00a3:
				if (flag)
				{
					goto __obf_state_1303_1;
				}
				goto IL_00cb;
			IL_00cb:
				goto __obf_state_1303_3;


		}

		public void DispatchSelectChange()
		{
			((BindableProperty<List<FilterOptions>>)(_selectOptionsBP)).SetValueAndForceNotify((List<FilterOptions>)(selectOps));
			((Panel_Filter)(this)).RefreshLabel();
		}

		private void RefreshLabel()
		{
			int num = 7;
			int num2 = default;
			PooledStringBuilder pooledStringBuilder = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((num2 >= labelMaxCount) ? 6 : 0);
					break;
				case 2:
					((PooledStringBuilder)(pooledStringBuilder)).Append((string)("|"));
					goto IL_0123;
				case 5:
					if (num2 < selectOps.Count)
					{
						num = 3;
						break;
					}
					goto IL_004f;
				case 6:
					((PooledStringBuilder)(pooledStringBuilder)).Append((string)("..."));
					goto IL_004f;
				case 0:
					((PooledStringBuilder)(pooledStringBuilder)).Append((string)(selectOps[num2].name));
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00f4;
				case 3:
					if (num2 > 0)
					{
						num = 2;
						break;
					}
					goto IL_0123;
				default:
					pooledStringBuilder = VGame.YIUI.StringBuilderPool.Get((256));
					num2 = 0;
					goto IL_00f4;
				case 1:
					{
						((TMP_Text)(((Panel_FilterBase)(this)).u_ComTxt_BtnTextMeshProUGUI)).text = (string)((PooledStringBuilder)(pooledStringBuilder));
						return;
					}
					IL_0123:
					num = 4;
					break;
					IL_00f4:
					num = 5;
					break;
					IL_004f:
					num = 1;
					break;
				}
			}
		}

		protected override void OnEventClickSortAction()
		{
			int num = 3;
			int num3 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 1:
					num4 = 0;
					goto IL_007d;
				case 0:
					num4 = 1;
					goto IL_007d;
				default:
					num = ((((UIStateBinder)(((Panel_FilterBase)(this)).u_ComSortBy)).CurrentState != ExprUtility.Xor((-2097817526), (-2097817525))) ? 0 : 1);
					break;
				case 2:
					{
						int num2 = num3;
						((UIStateBinder)(((Panel_FilterBase)(this)).u_ComSortBy)).ApplyState((num2));
						((BindableProperty<int>)(_sortBy)).SetValue((num2));
						return;
					}
					IL_007d:
					num3 = num4;
					num = 2;
					break;
				}
			}
		}

		protected override void OnEventClickFilterAction()
		{
			bool flag = ((GameObject)(((UnityEngine.Component)(((Panel_FilterBase)(this)).u_ComDropMenuRectTransform)).gameObject)).activeSelf;
			((GameObject)(((UnityEngine.Component)(((Panel_FilterBase)(this)).u_ComDropMenuRectTransform)).gameObject)).SetActive(((((flag ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
		}

		protected override void OnEventClickClearAction()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((BindableProperty<bool>)(selectOps[num2].isSelect)).Value = (((byte)(0))) != 0;
					num2 -= 1;
					goto IL_007e;
				case 1:
					num = ((num2 < 0) ? 3 : 0);
					break;
				default:
					num2 = selectOps.Count - (1);
					goto IL_007e;
				case 3:
					{
						((Panel_Filter)(this)).DispatchSelectChange();
						((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30015), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
						return;
					}
					IL_007e:
					num = 1;
					break;
				}
			}
		}
	}
}
