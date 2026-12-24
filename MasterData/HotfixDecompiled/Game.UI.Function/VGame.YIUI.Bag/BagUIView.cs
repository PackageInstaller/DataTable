namespace VGame.YIUI.Bag
{
	public sealed class BagUIView : BagUIViewBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0088;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0088;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0088:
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

		private YIUILoopScroll<BagItemData, Item_CommonItem_1> _loopScroll;

		private readonly List<BagItemData> _bagItemDataList = new List<BagItemData>();

		private BackpackComponent _backpackComponent;

		private readonly HashSet<Item_CommonItem_1> _activeItems = new HashSet<Item_CommonItem_1>();

		private int _selectedItemId;

		private bool _isRefilling;

		protected override void Initialize()
		{
			_backpackComponent = ((Entity)(YIUIComponent.ClientScene)).BackpackComp();
			_loopScroll = new YIUILoopScroll<BagItemData, Item_CommonItem_1>(((BagUIViewBase)(this)).u_ComU_BagTransform, BagItemRenderer);
			((YIUILoopScroll<BagItemData, Item_CommonItem_1>)(_loopScroll)).AddItemReleaseListener((YIUILoopScroll<BagItemData, Item_CommonItem_1>.ListItemRelease)(new YIUILoopScroll<BagItemData, Item_CommonItem_1>.ListItemRelease(OnItemReleased)));
		}

		protected override void Start()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					_isRefilling = (byte)(1) != 0;
					((YIUILoopScroll<BagItemData, Item_CommonItem_1>)(_loopScroll)).SetDataRefresh((IList<BagItemData>)(_bagItemDataList));
					_isRefilling = (byte)(0) != 0;
					return;
				}
				if (_bagItemDataList.Count > 0)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		protected override void OnDisable()
		{
			_selectedItemId = 0;
			((HashSet<Item_CommonItem_1>)(_activeItems)).Clear();
		}

		protected override void OnDestroy()
		{
			_loopScroll = null;
			_bagItemDataList.Clear();
		}

		[AsyncStateMachine(typeof(<OnOpen>d__10))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public bool SetBagData(List<CItemConf> itemConfs)
		{
			int num;
			if (itemConfs != null)
			{
				num = 9;
				goto IL_000c;
			}
			goto IL_029c;
			IL_0385:
			object obj2;
			object obj = obj2;
			num = 3;
			goto IL_000c;
			IL_000c:
			int num2 = default;
			List<BagItemData> list = default;
			int selectedItemId = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((GameObject)(((UnityEngine.Component)(((BagUIViewBase)(this)).u_ComU_BagTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_026b;
				case 11:
				{
					BagItemData bagItemData = _bagItemDataList[num2];
					BagItemData bagItemData2 = list[num2];
					((BagItemData)(bagItemData)).ItemConf = (CItemConf)(((BagItemData)(bagItemData2)).ItemConf);
					((BagItemData)(bagItemData)).DisplayCount = (((BagItemData)(bagItemData2)).DisplayCount);
					((BagItemData)(bagItemData)).ExpiredTime = (((BagItemData)(bagItemData2)).ExpiredTime);
					num2 += 1;
					goto IL_0324;
				}
				case 2:
					break;
				case 12:
					if (_loopScroll != null)
					{
						num = 0;
						continue;
					}
					goto IL_025f;
				case 16:
					return (byte)(0) != 0;
				case 14:
					((YIUILoopScroll<BagItemData, Item_CommonItem_1>)(_loopScroll)).UpdateDataOnly((IList<BagItemData>)(_bagItemDataList));
					((YIUILoopScroll<BagItemData, Item_CommonItem_1>)(_loopScroll)).RefreshCells();
					((BagUIView)(this)).RestoreSelectionVisual();
					goto IL_0171;
				case 3:
					goto IL_01b0;
				case 8:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0324;
				case 0:
					selectedItemId = _selectedItemId;
					_isRefilling = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					((YIUILoopScroll<BagItemData, Item_CommonItem_1>)(_loopScroll)).SetDataRefresh((IList<BagItemData>)(_bagItemDataList));
					_isRefilling = (byte)(0) != 0;
					if (selectedItemId != 0)
					{
						num = 15;
						continue;
					}
					goto IL_025f;
				case 13:
					((GameObject)(((UnityEngine.Component)(((BagUIViewBase)(this)).u_ComU_BagTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					if (_loopScroll != null)
					{
						num = 14;
						continue;
					}
					goto IL_0171;
				case 15:
					((BagUIView)(this)).SetItemSelected((selectedItemId), (((byte)(1))) != 0);
					goto IL_025f;
				default:
					goto IL_02a2;
				case 1:
					((GameObject)(((UnityEngine.Component)(((BagUIViewBase)(this)).u_ComU_BagTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					_bagItemDataList.AddRange(list);
					goto IL_026b;
				case 5:
					goto IL_02f5;
				case 10:
					goto end_IL_000c;
				case 6:
					goto IL_0353;
				case 7:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_0324:
					num = 6;
					continue;
					IL_0171:
					num = 16;
					continue;
					IL_026b:
					num = 12;
					continue;
					IL_025f:
					num = 7;
					continue;
				}
				_bagItemDataList.Clear();
				((HashSet<Item_CommonItem_1>)(_activeItems)).Clear();
				num = ((list == null) ? 4 : 1);
				continue;
				IL_0353:
				num = ((num2 >= list.Count) ? 13 : 11);
				continue;
				IL_01b0:
				list = (List<BagItemData>)obj;
				if (list != null)
				{
					num = 5;
					continue;
				}
				goto IL_036d;
				IL_036d:
				num = 2;
				continue;
				IL_02f5:
				if (BagUIView.IsSameSlots((List<BagItemData>)(_bagItemDataList), (List<BagItemData>)(list)))
				{
					num = 8;
					continue;
				}
				goto IL_036d;
				IL_02a2:
				if (itemConfs.Count > 0)
				{
					num = 10;
					continue;
				}
				goto IL_029c;
				continue;
				end_IL_000c:
				break;
			}
			obj2 = ((BagUIView)(this)).ConvertToBagItemDataList((List<CItemConf>)(itemConfs));
			goto IL_0385;
			IL_029c:
			obj2 = null;
			goto IL_0385;
		}

		private static bool IsSameSlots(List<BagItemData> oldList, List<BagItemData> newList)
		{
			int num = 0;
			int? num7 = default;
			int? num6 = default;
			int num3 = default;
			CItemConf cItemConf3 = default;
			int? num5 = default;
			BagItemData bagItemData2 = default;
			CItemConf cItemConf2 = default;
			BagItemData bagItemData = default;
			while (true)
			{
				int? num2;
				int? num4;
				switch (num)
				{
				case 3:
					if (num7 == num6)
					{
						num = 7;
						break;
					}
					goto IL_01cf;
				case 14:
					return (byte)(0) != 0;
				case 1:
					num3 += 1;
					goto IL_0090;
				case 4:
					num2 = ((CItemConf)(cItemConf3)).Id;
					goto IL_022d;
				case 5:
					num4 = null;
					goto IL_0203;
				case 11:
				{
					num7 = num5;
					CItemConf cItemConf4 = ((BagItemData)(bagItemData2)).ItemConf;
					if (cItemConf4 == null)
					{
						cItemConf3 = cItemConf4;
						num = 8;
					}
					else
					{
						cItemConf3 = cItemConf4;
						num = 4;
					}
					break;
				}
				case 13:
					num3 = 0;
					goto IL_0090;
				case 9:
					num4 = ((CItemConf)(cItemConf2)).Id;
					goto IL_0203;
				case 6:
					num = ((num3 < newList.Count) ? 10 : 12);
					break;
				case 7:
					if (((BagItemData)(bagItemData)).Pos != ((BagItemData)(bagItemData2)).Pos)
					{
						goto IL_01cf;
					}
					num = 1;
					break;
				default:
					num = ((oldList.Count == newList.Count) ? 13 : 2);
					break;
				case 10:
				{
					bagItemData = oldList[num3];
					bagItemData2 = newList[num3];
					CItemConf cItemConf = ((BagItemData)(bagItemData)).ItemConf;
					if (cItemConf == null)
					{
						cItemConf2 = cItemConf;
						num = 5;
					}
					else
					{
						cItemConf2 = cItemConf;
						num = 9;
					}
					break;
				}
				case 8:
					num2 = null;
					goto IL_022d;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 12:
					{
						return (byte)(1) != 0;
					}
					IL_0203:
					num5 = num4;
					num = 11;
					break;
					IL_022d:
					num6 = num2;
					num = 3;
					break;
					IL_0090:
					num = 6;
					break;
					IL_01cf:
					num = 14;
					break;
				}
			}
		}

		private void RestoreSelectionVisual()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((BagUIView)(this)).SetItemSelected((_selectedItemId), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				}
				if (_selectedItemId != 0)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void MarkItemSelected(int itemId)
		{
			_selectedItemId = itemId;
		}

		public unsafe void SetItemSelected(int itemId, bool selected)
		{
			int num = ((!selected) ? 1 : 0);
			Item_CommonItem_1 item_CommonItem_ = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					_selectedItemId = itemId;
					goto IL_0075;
				default:
					((BagUIView)(this)).ClearAllItemSelection();
					if (itemId != 0)
					{
						num = 2;
						break;
					}
					goto IL_0075;
				case 4:
					_selectedItemId = 0;
					goto IL_0075;
				case 1:
					if (_selectedItemId == itemId)
					{
						num = 4;
						break;
					}
					goto IL_0075;
				case 3:
					{
						HashSet<Item_CommonItem_1>.Enumerator enumerator = _activeItems.GetEnumerator();
						try
						{
							while (true)
							{
								num = 3;
								while (true)
								{
									switch (num)
									{
									default:
										item_CommonItem_ = ((HashSet<Item_CommonItem_1>.Enumerator*)((nint)(&enumerator)))->Current;
										if (item_CommonItem_ != null)
										{
											num = 0;
											continue;
										}
										break;
									case 3:
										if (((HashSet<Item_CommonItem_1>.Enumerator*)((nint)(&enumerator)))->MoveNext())
										{
											num = 1;
											continue;
										}
										return;
									case 2:
										((Item_CommonItem_1)(item_CommonItem_)).SetSelected(((selected ? ((byte)1) : ((byte)0))) != 0);
										return;
									case 0:
										if (((Item_CommonItem_1)(item_CommonItem_)).GetItemId() == itemId)
										{
											num = 2;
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
					IL_0075:
					num = 3;
					break;
				}
			}
		}

		public void ScrollToItemId(int itemId)
		{
			int num2 = default;
			CItemConf cItemConf = default;
						goto __obf_state_1058_default;
			__obf_state_1058_2:
				num2 = ExprUtility.Add((num2), (1));
				goto IL_0058;
			__obf_state_1058_default:
				if (_loopScroll == null)
				{
					return;
				}
				goto __obf_state_1058_6;
			__obf_state_1058_6:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0058;
			__obf_state_1058_0:
				((HashSet<Item_CommonItem_1>)(_activeItems)).Clear();
				((YIUILoopScroll<BagItemData, Item_CommonItem_1>)(_loopScroll)).ScrollToCellImmediately((num2));
				return;
			__obf_state_1058_5:
				if (num2 < _bagItemDataList.Count)
				{
					goto __obf_state_1058_1;
				}
				return;
			__obf_state_1058_4:
				if (((CItemConf)(cItemConf)).Id == itemId)
				{
					goto __obf_state_1058_0;
				}
				goto IL_0050;
			__obf_state_1058_1:
				{
					cItemConf = ((BagItemData)(_bagItemDataList[num2])).ItemConf;
					if (cItemConf != null)
					{
						goto __obf_state_1058_4;
					}
					goto IL_0050;
				}
			IL_0058:
				goto __obf_state_1058_5;
			IL_0050:
				goto __obf_state_1058_2;


		}

		public unsafe void ClearAllItemSelection()
		{
			switch (0)
			{
			default:
			{
				_selectedItemId = ExprUtility.Multiply((-1691519837), (0));
				HashSet<Item_CommonItem_1>.Enumerator enumerator = _activeItems.GetEnumerator();
				try
				{
					Item_CommonItem_1 item_CommonItem_2 = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 2:
								((Item_CommonItem_1)(item_CommonItem_2)).SetSelected((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								break;
							case 0:
								if (((HashSet<Item_CommonItem_1>.Enumerator*)((nint)(&enumerator)))->MoveNext())
								{
									num = 1;
									continue;
								}
								return;
							case 3:
								break;
							default:
							{
								Item_CommonItem_1 item_CommonItem_ = ((HashSet<Item_CommonItem_1>.Enumerator*)((nint)(&enumerator)))->Current;
								if (item_CommonItem_ == null)
								{
									item_CommonItem_2 = item_CommonItem_;
									num = 3;
								}
								else
								{
									item_CommonItem_2 = item_CommonItem_;
									num = 2;
								}
								continue;
							}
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

		private void OnItemReleased(int index, Item_CommonItem_1 item)
		{
			if (item != null)
			{
				switch (0)
				{
				}
				((HashSet<Item_CommonItem_1>)(_activeItems)).Remove((Item_CommonItem_1)(item));
			}
		}

		private void BagItemRenderer(int index, BagItemData data, Item_CommonItem_1 item, bool select)
		{
			if (item == null || data == null)
			{
				return;
			}
						goto __obf_state_1059_default;
			__obf_state_1059_default:
				if ((UnityEngine.Object)(item.OwnerGameObject) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1059_0;
				}
				goto IL_00c9;
			__obf_state_1059_0:
				if (!((GameObject)(item.OwnerGameObject)).activeSelf)
				{
					goto __obf_state_1059_2;
				}
				goto IL_00c9;
			__obf_state_1059_1:
				((HashSet<Item_CommonItem_1>)(_activeItems)).Add((Item_CommonItem_1)(item));
				((Item_CommonItem_1)(item)).UpdateBagData((BagItemData)(data), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				if (!_isRefilling)
				{
					goto __obf_state_1059_4;
				}
				return;
			__obf_state_1059_4:
				((Item_CommonItem_1)(item)).SnapShowAnimation();
				return;
			__obf_state_1059_2:
				{
					((GameObject)(item.OwnerGameObject)).SetActive((((byte)(1))) != 0);
					goto IL_00c9;
				}
			IL_00c9:
				goto __obf_state_1059_1;


		}

		private List<BagItemData> ConvertToBagItemDataList(List<CItemConf> itemConfs)
		{
			switch (0)
			{
			default:
			{
				List<BagItemData> list = new List<BagItemData>();
				List<CItemConf>.Enumerator enumerator = itemConfs.GetEnumerator();
				try
				{
					while (true)
					{
						switch (0)
						{
						}
						if (enumerator.MoveNext())
						{
							switch (0)
							{
							}
							CItemConf current = enumerator.Current;
							List<ItemData>.Enumerator enumerator2 = ((BackpackComponent)(_backpackComponent)).GetBagItemsAndCountByItemID((((CItemConf)(current)).Id)).Item1.GetEnumerator();
							try
							{
								while (true)
								{
									IL_00ad:
									int num = 1;
									while (true)
									{
										switch (num)
										{
										case 1:
											if (!enumerator2.MoveNext())
											{
												goto end_IL_0088;
											}
											num = 0;
											continue;
										}
										ItemData current2 = enumerator2.Current;
										BagItemData bagItemData = new BagItemData();
										((BagItemData)(bagItemData)).ItemConf = (CItemConf)(current);
										((BagItemData)(bagItemData)).Pos = (((ItemData)(current2)).Pos);
										((BagItemData)(bagItemData)).DisplayCount = ((int)((ItemData)(current2)).Count);
										((BagItemData)(bagItemData)).ExpiredTime = (((ItemData)(current2)).ExpiredTime);
										list.Add(bagItemData);
										goto IL_00ad;
										continue;
										end_IL_0088:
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
							continue;
						}
						return list;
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
	}
}
