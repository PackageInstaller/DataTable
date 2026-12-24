namespace VGame.Function
{
	[FriendOf(typeof(BackpackComponent))]
	public static class BackpackComponentSystem
	{
		[EntitySystem]
		public class VGame_Model_BackpackComponent_ResetSystem : ResetSystem<BackpackComponent>
		{
			protected override void Reset(BackpackComponent self)
			{
				BackpackComponentSystem.Reset((BackpackComponent)(self));
			}
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<ItemData, int> <>9__1_0;

			public static Comparison<ItemData> <>9__8_0;

			public static Comparison<ItemData> <>9__12_0;

			internal int <SyncItemList>b__1_0(ItemData x)
			{
				return ((ItemData)(x)).ItemID;
			}

			internal int <GetBagItemsGroupedByItemID>b__8_0(ItemData a, ItemData b)
			{
				return ((ItemData)(a)).ItemID.CompareTo(((ItemData)(b)).ItemID);
			}

			internal int <GetBagItemsAndCountByItemID>b__12_0(ItemData a, ItemData b)
			{
				return ((ItemData)(a)).Pos.CompareTo(((ItemData)(b)).Pos);
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass22_0
		{
			public int itemID;

			internal bool <GetBagItemFirstPos>b__0(ItemData x)
			{
				return ((ItemData)(x)).ItemID == itemID;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestItemUse>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ItemData item;

			public int count;

			public BackpackComponent self;

			private NetLogContext <log>5__2;

			private long <energyCount>5__3;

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
					int num2 = ((num == 0) ? 11 : 5);
					EventSystem eventSystem4 = default;
					Scene scene4 = default;
					ref Evt_BackpackItemUsed reference2 = default;
					ZoneItemUseResp zoneItemUseResp4 = default;
					int num4 = default;
					Evt_BackpackItemUsed evt_BackpackItemUsed = default;
					NetworkResult<ZoneItemUseResp> networkResult = default;
					ETTask<NetworkResult<ZoneItemUseResp>> eTTask = default;
					ZoneItemUseResp zoneItemUseResp = default;
					EventSystem eventSystem2 = default;
					Scene scene2 = default;
					ref Evt_BackpackItemUsed reference = default;
					object awardNotify = default;
					while (true)
					{
						EventSystem eventSystem5;
						Scene scene5;
						ref Evt_BackpackItemUsed reference3;
						object obj;
						int num3;
						switch (num2)
						{
						case 8:
							eventSystem5 = eventSystem4;
							scene5 = scene4;
							reference3 = ref reference2;
							obj = ((ZoneItemUseResp)(zoneItemUseResp4)).AwardNotify;
							goto IL_03b3;
						case 10:
						{
							int useCount = num4;
							EventSystem eventSystem3 = Singleton<EventSystem>.Instance;
							Scene scene3 = ((Entity)(self)).ClientScene();
							evt_BackpackItemUsed = new Evt_BackpackItemUsed
							{
								ItemID = ((ItemData)(item)).ItemID,
								UseCount = useCount
							};
							ZoneItemUseResp zoneItemUseResp3 = ((NetworkResult<ZoneItemUseResp>*)((nint)(&networkResult)))->Data;
							if (zoneItemUseResp3 == null)
							{
								zoneItemUseResp4 = zoneItemUseResp3;
								reference2 = ref evt_BackpackItemUsed;
								scene4 = scene3;
								eventSystem4 = eventSystem3;
								num2 = 3;
							}
							else
							{
								zoneItemUseResp4 = zoneItemUseResp3;
								reference2 = ref evt_BackpackItemUsed;
								scene4 = scene3;
								eventSystem4 = eventSystem3;
								num2 = 8;
							}
							continue;
						}
						case 11:
							eTTask = (ETTask<NetworkResult<ZoneItemUseResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0147;
						case 3:
							eventSystem5 = eventSystem4;
							scene5 = scene4;
							reference3 = ref reference2;
							obj = null;
							goto IL_03b3;
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneItemUseResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
						{
							<log>5__2 = NetLogContext.For((string)("Backpack"), (ZoneClientCmd)(51392514));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("Pos={0}, UseCount={1}"), (((ItemData)(item)).Pos), (count));
							<energyCount>5__3 = ((PlayerComponent)(((Entity)(self)).PlayerComp())).GetCurrentEnergyCount();
							ZoneItemUseReq zoneItemUseReq = new ZoneItemUseReq();
							((ZoneItemUseReq)(zoneItemUseReq)).Pos = (((ItemData)(item)).Pos);
							((ZoneItemUseReq)(zoneItemUseReq)).UseCount = (count);
							ZoneItemUseReq zoneItemUseReq2 = zoneItemUseReq;
							eTTask = ((ETTask<NetworkResult<ZoneItemUseResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneItemUseResp>(((uint)ExprUtility.Multiply((281923349), (-1746042758))), (IMsg)(zoneItemUseReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneItemUseResp>>)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0147;
						}
						case 1:
						{
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
							ZoneItemUseResp zoneItemUseResp2 = ((NetworkResult<ZoneItemUseResp>*)((nint)(&networkResult)))->Data;
							if (zoneItemUseResp2 == null)
							{
								zoneItemUseResp = zoneItemUseResp2;
								num2 = 9;
							}
							else
							{
								zoneItemUseResp = zoneItemUseResp2;
								num2 = 6;
							}
							continue;
						}
						case 2:
						{
							EventSystem eventSystem = eventSystem2;
							Scene scene = scene2;
							reference.AwardNotify = (AwardNotify)awardNotify;
							evt_BackpackItemUsed.PrevEnergyCount = <energyCount>5__3;
							Evt_BackpackItemUsed evt_BackpackItemUsed2 = evt_BackpackItemUsed;
							TraceRt.ViewEnter((98739535));
							((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_BackpackItemUsed2));
							TraceRt.ViewExit();
							flag = (byte)(1) != 0;
							break;
						}
						case 9:
							num3 = 0;
							goto IL_037d;
						case 0:
							networkResult = ((ETTask<NetworkResult<ZoneItemUseResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneItemUseResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 4 : 1);
							continue;
						case 6:
							num3 = ((ZoneItemUseResp)(zoneItemUseResp)).UseCount;
							goto IL_037d;
						case 4:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
								flag = (byte)(0) != 0;
								break;
							}
							IL_0147:
							num2 = 0;
							continue;
							IL_037d:
							num4 = num3;
							num2 = 10;
							continue;
							IL_03b3:
							awardNotify = obj;
							reference = ref reference3;
							scene2 = scene5;
							eventSystem2 = eventSystem5;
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
					<log>5__2 = default;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<log>5__2 = default;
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

		[EntitySystem]
		private static void Reset(this BackpackComponent self)
		{
		}

		public static void SyncItemList(this BackpackComponent self, RepeatedField<ItemMsg> virtualItems, RepeatedField<ItemMsg> mainBagItemList)
		{
			int num = 2;
			Func<ItemData, int> func2 = default;
			Func<ItemMsg, ItemData> func = default;
			RepeatedField<ItemMsg> repeatedField = default;
			BackpackComponent backpackComponent = default;
			while (true)
			{
				BackpackComponent backpackComponent2;
				RepeatedField<ItemMsg> repeatedField2;
				Func<ItemMsg, ItemData> func3;
				Func<ItemData, int> func4;
				switch (num)
				{
				default:
					backpackComponent2 = self;
					repeatedField2 = virtualItems;
					func3 = ServerDataConverter.GetItemData;
					func4 = <>c.<>9__1_0;
					if (func4 == null)
					{
						func2 = func4;
						func = func3;
						repeatedField = repeatedField2;
						backpackComponent = backpackComponent2;
						num = 1;
						break;
					}
					goto IL_0065;
				case 1:
					backpackComponent2 = backpackComponent;
					repeatedField2 = repeatedField;
					func3 = func;
					func4 = (<>c.<>9__1_0 = (ItemData x) => ((ItemData)(x)).ItemID);
					goto IL_0065;
				case 0:
					{
						((BackpackComponent)(backpackComponent)).VirtualItems = (Dictionary<int, ItemData>)(ServerDataConverter.ToMap((IEnumerable<ItemMsg>)(repeatedField), (Func<ItemMsg, ItemData>)(func), (Func<ItemData, int>)(func2)));
						((BackpackComponent)(self)).BagItemsList = (List<ItemData>)(ServerDataConverter.ToList((IEnumerable<ItemMsg>)(mainBagItemList), (Func<ItemMsg, ItemData>)(new Func<ItemMsg, ItemData>(ServerDataConverter.GetItemData))));
						return;
					}
					IL_0065:
					func2 = func4;
					func = func3;
					repeatedField = repeatedField2;
					backpackComponent = backpackComponent2;
					num = 0;
					break;
				}
			}
		}

		public static void UpdateItemList(this BackpackComponent self, RepeatedField<ItemMsg> items)
		{
			if (items == null)
			{
				return;
			}
			int num = 1;
			BackpackComponent backpackComponent = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					backpackComponent = self;
					if (((BackpackComponent)(backpackComponent)).BagItemsList == null)
					{
						num = 0;
						break;
					}
					goto IL_0027;
				case 0:
				{
					List<ItemData> list;
					((BackpackComponent)(backpackComponent)).BagItemsList = (List<ItemData>)(list = new List<ItemData>());
					goto IL_0027;
				}
				case 2:
					{
						HashSet<int> hashSet = new HashSet<int>();
						long num2 = ((BackpackComponent)(self)).GetBagItemCountByItemID((1003000001));
						long num3 = ((BackpackComponent)(self)).GetBagItemCountByItemID((1003000002));
						using (IEnumerator<ItemMsg> enumerator = items.GetEnumerator())
						{
							while (true)
							{
								IL_00b5:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_00a4;
									}
									ItemMsg current = enumerator.Current;
									((HashSet<int>)(hashSet)).Add((((ItemMsg)(current)).Id));
									BackpackComponentSystem.UpdateItem((BackpackComponent)(self), (ItemMsg)(current));
									goto IL_00b5;
									continue;
									end_IL_00a4:
									break;
								}
								break;
							}
						}
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 5:
								if (((HashSet<int>)(hashSet)).Contains((1003000002)))
								{
									num = 3;
									continue;
								}
								return;
							case 3:
								BackpackComponentSystem.NotifyCultivationFansChanged((BackpackComponent)(self), (num3));
								return;
							case 2:
								BackpackComponentSystem.NotifyCultivationPointsChanged((BackpackComponent)(self), (num2));
								goto IL_0145;
							case 6:
								((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((new Evt_BackpackDataUpdated
								{
									UpdatedItemIds = hashSet
								}));
								goto case 4;
							case 4:
								num = 0;
								continue;
							case 0:
								{
									if (((HashSet<int>)(hashSet)).Contains((1003000001)))
									{
										num = 2;
										continue;
									}
									goto IL_0145;
								}
								IL_0145:
								num = 5;
								continue;
							}
							EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>();
							if (eventDispatcherComponent2 == null)
							{
								eventDispatcherComponent = eventDispatcherComponent2;
								num = 4;
							}
							else
							{
								eventDispatcherComponent = eventDispatcherComponent2;
								num = 6;
							}
						}
					}
					IL_0027:
					num = 2;
					break;
				}
			}
		}

		public static void ClearRecentState(this BackpackComponent self, ICollection<int> posList = null)
		{
			int num = 0;
			int num2 = default;
			ItemData current = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 3:
					num3 = ((posList.Count == 0) ? 1 : 0);
					goto IL_0076;
				default:
					if (((BackpackComponent)(self)).BagItemsList == null)
					{
						return;
					}
					num = ((posList != null) ? 3 : 1);
					break;
				case 1:
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0076;
				case 2:
					{
						bool flag = (byte)num2 != 0;
						List<ItemData>.Enumerator enumerator = ((BackpackComponent)(self)).BagItemsList.GetEnumerator();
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
										current = enumerator.Current;
										if (current == null)
										{
											break;
										}
										if (!flag)
										{
											num = 2;
											continue;
										}
										goto IL_0119;
									case 3:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 4;
										continue;
									case 0:
										if (BitwiseOpHelper.IsBitSet((((ItemData)(current)).State), (1)))
										{
											num = 1;
											continue;
										}
										break;
									case 2:
										if (!posList.Contains(((ItemData)(current)).Pos))
										{
											break;
										}
										goto IL_0119;
									case 1:
										{
											((ItemData)(current)).State = (BitwiseOpHelper.ClearBit((((ItemData)(current)).State), (1)));
											break;
										}
										IL_0119:
										num = 0;
										continue;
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
					IL_0076:
					num2 = num3;
					num = 2;
					break;
				}
			}
		}

		private unsafe static void NotifyCultivationPointsChanged(this BackpackComponent self, long prevCount)
		{
			ReflectionCardShopComponent reflectionCardShopComponent = default;
			CultivationComponent cultivationComponent = default;
			long num2 = default;
						goto __obf_state_10_default;
			__obf_state_10_2:
				reflectionCardShopComponent = ((CultivationComponent)(cultivationComponent)).ReflectionCardShopComp();
				if (reflectionCardShopComponent != null)
				{
					goto __obf_state_10_4;
				}
				return;
			__obf_state_10_default:
				num2 = ((BackpackComponent)(self)).GetBagItemCountByItemID((1003000001));
				if (prevCount != num2)
				{
					goto __obf_state_10_1;
				}
				return;
			__obf_state_10_4:
				((ReflectionCardShopComponent)(reflectionCardShopComponent)).SetShopPoints(((int)num2));
				return;
			__obf_state_10_1:
				cultivationComponent = ((Entity)(self)).CultivationComp();
				if (((CultivationComponent)(cultivationComponent)).ScriptComp() != null)
				{
					goto __obf_state_10_0;
				}
				goto IL_0037;
			__obf_state_10_0:
				{
					((CultivationComponent)(cultivationComponent)).SetPoints(((int)num2));
					EventDispatcherComponent eventDispatcherComponent = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>();
					Evt_CultivationPointsChanged evt_CultivationPointsChanged = default;
					((Evt_CultivationPointsChanged*)((nint)(&evt_CultivationPointsChanged)))->ChangeInfo = (new CultivationPointsChangeInfo
					{
						PrevPoints = (int)prevCount,
						NextPoints = (int)num2
					});
					((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((evt_CultivationPointsChanged));
					goto IL_0037;
				}
			IL_0037:
				goto __obf_state_10_2;


		}

		private unsafe static void NotifyCultivationFansChanged(this BackpackComponent self, long prevCount)
		{
			CultivationComponent cultivationComponent = default;
			long num2 = default;
						goto __obf_state_11_default;
			__obf_state_11_2:
				cultivationComponent = ((Entity)(self)).CultivationComp();
				if (((CultivationComponent)(cultivationComponent)).ScriptComp() != null)
				{
					goto __obf_state_11_0;
				}
				return;
			__obf_state_11_0:
				{
					((CultivationComponent)(cultivationComponent)).SetFans(((int)num2));
					EventDispatcherComponent eventDispatcherComponent = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>();
					Evt_CultivationFansChanged evt_CultivationFansChanged = default;
					((Evt_CultivationFansChanged*)((nint)(&evt_CultivationFansChanged)))->ChangeInfo = (new CultivationFansChangeInfo
					{
						PrevFans = (int)prevCount,
						NextFans = (int)num2
					});
					((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((evt_CultivationFansChanged));
					return;
				}
			__obf_state_11_default:
				num2 = ((BackpackComponent)(self)).GetBagItemCountByItemID((1003000002));
				if (prevCount == num2)
				{
					return;
				}
				goto __obf_state_11_2;


		}

		public static List<ItemData> GetBagItems(this BackpackComponent self)
		{
			return ((BackpackComponent)(self)).BagItemsList;
		}

		public static List<int> GetBagItemIDs(this BackpackComponent self)
		{
			int num = 2;
			List<int> list = default;
			ItemData current = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((BackpackComponent)(self)).BagItemsList.Count == 0)
					{
						goto IL_004b;
					}
					num = 1;
					break;
				default:
					list = new List<int>();
					if (((BackpackComponent)(self)).BagItemsList != null)
					{
						num = 0;
						break;
					}
					goto IL_004b;
				case 1:
					{
						HashSet<int> hashSet = new HashSet<int>();
						List<ItemData>.Enumerator enumerator = ((BackpackComponent)(self)).BagItemsList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00b5:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 3:
										list.Add(((ItemData)(current)).ItemID);
										break;
									case 1:
										if (((HashSet<int>)(hashSet)).Add((((ItemData)(current)).ItemID)))
										{
											num = 3;
											continue;
										}
										break;
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0085;
										}
										num = 2;
										continue;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 4;
											continue;
										}
										break;
									case 4:
										if (((ItemData)(current)).Count > 0)
										{
											num = 1;
											continue;
										}
										break;
									}
									goto IL_00b5;
									continue;
									end_IL_0085:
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
							list.Sort();
							return list;
						}
					}
					IL_004b:
					return list;
				}
			}
		}

		public static List<ItemData> GetBagItemsGroupedByItemID(this BackpackComponent self)
		{
			int num = 0;
			List<ItemData> list = default;
			ItemData current = default;
			ItemData value = default;
			List<ItemData> list2 = default;
			Comparison<ItemData> comparison = default;
			while (true)
			{
				switch (num)
				{
				default:
					list = new List<ItemData>();
					if (((BackpackComponent)(self)).BagItemsList != null)
					{
						num = 2;
						break;
					}
					goto IL_0060;
				case 2:
					if (((BackpackComponent)(self)).BagItemsList.Count != 0)
					{
						num = 1;
						break;
					}
					goto IL_0060;
				case 1:
					{
						Dictionary<int, ItemData> dictionary = new Dictionary<int, ItemData>();
						List<ItemData>.Enumerator enumerator = ((BackpackComponent)(self)).BagItemsList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0116:
								num = 6;
								while (true)
								{
									switch (num)
									{
									case 1:
										dictionary[((ItemData)(current)).ItemID] = current;
										break;
									case 2:
										num = (dictionary.TryGetValue(((ItemData)(current)).ItemID, out value) ? 0 : 7);
										continue;
									case 7:
										dictionary[((ItemData)(current)).ItemID] = current;
										break;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 3;
											continue;
										}
										break;
									case 4:
										if (((ItemData)(current)).Count > 0)
										{
											num = 2;
											continue;
										}
										break;
									case 0:
										if (((ItemData)(current)).Pos < ((ItemData)(value)).Pos)
										{
											num = 1;
											continue;
										}
										break;
									case 3:
										if (((ItemData)(current)).ItemID > 0)
										{
											num = 4;
											continue;
										}
										break;
									case 6:
										if (enumerator.MoveNext())
										{
											num = 5;
											continue;
										}
										goto end_IL_0082;
									}
									goto IL_0116;
									continue;
									end_IL_0082:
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
						{
							Dictionary<int, ItemData>.ValueCollection.Enumerator enumerator2 = dictionary.Values.GetEnumerator();
							try
							{
								while (true)
								{
									IL_0230:
									num = 0;
									while (true)
									{
										switch (num)
										{
										case 0:
											if (!enumerator2.MoveNext())
											{
												goto end_IL_0214;
											}
											num = 1;
											continue;
										}
										ItemData current2 = enumerator2.Current;
										list.Add(current2);
										goto IL_0230;
										continue;
										end_IL_0214:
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
							num = 1;
							while (true)
							{
								List<ItemData> list3;
								Comparison<ItemData> comparison2;
								switch (num)
								{
								case 0:
									list3 = list2;
									comparison2 = (<>c.<>9__8_0 = (ItemData a, ItemData b) => ((ItemData)(a)).ItemID.CompareTo(((ItemData)(b)).ItemID));
									goto IL_02de;
								default:
									list3 = list;
									comparison2 = <>c.<>9__8_0;
									if (comparison2 == null)
									{
										comparison = comparison2;
										list2 = list3;
										num = 0;
										break;
									}
									goto IL_02de;
								case 2:
									{
										list2.Sort(comparison);
										return list;
									}
									IL_02de:
									comparison = comparison2;
									list2 = list3;
									num = 2;
									break;
								}
							}
						}
						}
					}
					IL_0060:
					return list;
				}
			}
		}

		[AsyncStateMachine(typeof(<RequestItemUse>d__9))]
		public unsafe static ETTask<bool> RequestItemUse(this BackpackComponent self, ItemData item, int count)
		{
			<RequestItemUse>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.item = item;
			obj.count = count;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(BackpackComponentSystem.<RequestItemUse>d__9*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static List<ItemData> GetBagItemsByItemID(this BackpackComponent self, int itemID)
		{
			return ((BackpackComponent)(self)).GetBagItemsAndCountByItemID((itemID)).Item1;
		}

		public static long GetBagItemCountByItemID(this BackpackComponent self, int itemID)
		{
			int num = 5;
			cfg.item.CItemConf cItemConf = default;
			ItemData current = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((((BackpackComponent)(self)).BagItemsList == null) ? 4 : 3);
					break;
				case 4:
					return 0;
				case 0:
					if (((cfg.item.CItemConf)(cItemConf)).IsVirtualItem())
					{
						num = 1;
						break;
					}
					goto IL_0049;
				case 1:
					return BackpackComponentSystem.GetVirtualItemCount((BackpackComponent)(self), (itemID));
				default:
					cItemConf = ((cfg.item.TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((itemID));
					if (cItemConf != null)
					{
						num = 0;
						break;
					}
					goto IL_0049;
				case 3:
					{
						long num2 = ExprUtility.Multiply((-1691519837), (0));
						List<ItemData>.Enumerator enumerator = ((BackpackComponent)(self)).BagItemsList.GetEnumerator();
						try
						{
							while (true)
							{
								num = 0;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 3;
											continue;
										}
										break;
									case 1:
										if (((ItemData)(current)).Count > 0)
										{
											num = 4;
											continue;
										}
										break;
									case 0:
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										return num2;
									case 3:
										if (((ItemData)(current)).ItemID == itemID)
										{
											num = 1;
											continue;
										}
										break;
									case 4:
										num2 += ((ItemData)(current)).Count;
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
					IL_0049:
					num = 2;
					break;
				}
			}
		}

		public static (List<ItemData> items, long totalCount) GetBagItemsAndCountByItemID(this BackpackComponent self, int itemID)
		{
			int num = 2;
			List<ItemData> list = default;
			cfg.item.CItemConf cItemConf = default;
			long num2 = default;
			ItemData current = default;
			Comparison<ItemData> comparison = default;
			List<ItemData> list2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((((BackpackComponent)(self)).BagItemsList == null) ? 4 : 5);
					break;
				default:
					list = new List<ItemData>();
					num2 = 0;
					cItemConf = ((cfg.item.TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((itemID));
					if (cItemConf != null)
					{
						num = 3;
						break;
					}
					goto IL_00a7;
				case 0:
					num2 = BackpackComponentSystem.GetVirtualItemCount((BackpackComponent)(self), (itemID));
					return (items: list, totalCount: num2);
				case 4:
					return (items: list, totalCount: num2);
				case 3:
					if (((cfg.item.CItemConf)(cItemConf)).IsVirtualItem())
					{
						num = 0;
						break;
					}
					goto IL_00a7;
				case 5:
					{
						List<ItemData>.Enumerator enumerator = ((BackpackComponent)(self)).BagItemsList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0142:
								num = 3;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (((ItemData)(current)).Count > 0)
										{
											num = 2;
											continue;
										}
										break;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 1;
											continue;
										}
										break;
									case 3:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0100;
										}
										num = 4;
										continue;
									case 2:
										list.Add(current);
										num2 += ((ItemData)(current)).Count;
										break;
									case 1:
										if (((ItemData)(current)).ItemID == itemID)
										{
											num = 0;
											continue;
										}
										break;
									}
									goto IL_0142;
									continue;
									end_IL_0100:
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
							List<ItemData> list3;
							Comparison<ItemData> comparison2;
							switch (num)
							{
							default:
								list3 = list;
								comparison2 = <>c.<>9__12_0;
								if (comparison2 == null)
								{
									comparison = comparison2;
									list2 = list3;
									num = 0;
									break;
								}
								goto IL_0239;
							case 0:
								list3 = list2;
								comparison2 = (<>c.<>9__12_0 = (ItemData a, ItemData b) => ((ItemData)(a)).Pos.CompareTo(((ItemData)(b)).Pos));
								goto IL_0239;
							case 1:
								{
									list2.Sort(comparison);
									return (items: list, totalCount: num2);
								}
								IL_0239:
								comparison = comparison2;
								list2 = list3;
								num = 1;
								break;
							}
						}
					}
					IL_00a7:
					num = 1;
					break;
				}
			}
		}

		public static ItemData GetFirstBagItemByItemID(this BackpackComponent self, int itemID)
		{
			int num = 1;
			ItemData current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((BackpackComponent)(self)).BagItemsList == null)
					{
						return null;
					}
					break;
				case 0:
				{
					List<ItemData>.Enumerator enumerator = ((BackpackComponent)(self)).BagItemsList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00c8:
							num = 4;
							while (true)
							{
								switch (num)
								{
								case 4:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									goto end_IL_0050;
								case 3:
									if (((ItemData)(current)).ItemID == itemID)
									{
										num = 2;
										continue;
									}
									break;
								case 2:
									if (((ItemData)(current)).Count > 0)
									{
										num = 0;
										continue;
									}
									break;
								case 0:
									return current;
								default:
									current = enumerator.Current;
									if (current != null)
									{
										num = 3;
										continue;
									}
									break;
								}
								goto IL_00c8;
								continue;
								end_IL_0050:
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
					return null;
				}
				}
				num = 0;
			}
		}

		public static ItemData GetBagItemByPos(this BackpackComponent self, int pos)
		{
			int num = 1;
			ItemData current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((BackpackComponent)(self)).BagItemsList == null)
					{
						return null;
					}
					break;
				case 0:
				{
					List<ItemData>.Enumerator enumerator = ((BackpackComponent)(self)).BagItemsList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0093:
							num = 3;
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
								case 2:
									if (((ItemData)(current)).Pos == pos)
									{
										num = 1;
										continue;
									}
									break;
								case 1:
									return current;
								case 3:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									goto end_IL_0050;
								}
								goto IL_0093;
								continue;
								end_IL_0050:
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
					return null;
				}
				}
				num = 0;
			}
		}

		public static void SetItemCount(this BackpackComponent self, int itemID, long itemCount)
		{
			int num = 3;
			ItemData itemData2 = default;
			long arg = default;
			Action<int, long, long> action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				default:
					itemData2 = BackpackComponentSystem.GetVirtualItem((BackpackComponent)(self), (itemID));
					if (itemData2 == null)
					{
						num = 4;
						break;
					}
					goto IL_0027;
				case 2:
				{
					arg = ((ItemData)(itemData2)).Count;
					((ItemData)(itemData2)).Count = (itemCount);
					Action<int, long, long> action2 = ((BackpackComponent)(self)).OnVirtualItemCountChanged;
					if (action2 == null)
					{
						action = action2;
						num = 1;
					}
					else
					{
						action = action2;
						num = 5;
					}
					break;
				}
				case 4:
					if (!ItemHelper.IsVirtualItem((itemID)))
					{
						return;
					}
					num = 0;
					break;
				case 0:
				{
					ItemData itemData = new ItemData();
					((ItemData)(itemData)).ItemID = (itemID);
					((ItemData)(itemData)).Count = (0);
					itemData2 = itemData;
					((BackpackComponent)(self)).VirtualItems[itemID] = itemData2;
					goto IL_0027;
				}
				case 5:
					{
						action(itemID, arg, itemCount);
						return;
					}
					IL_0027:
					num = 2;
					break;
				}
			}
		}

		public static void RegisterVirtualItemCountChanged(this BackpackComponent self, Action<int, long, long> callback)
		{
			switch ((callback == null) ? 1 : 0)
			{
			default:
				Log.LogError((string)("[Backpack] 注册的回调不能为空"));
				break;
			case 0:
				((BackpackComponent)(self)).OnVirtualItemCountChanged = (Action<int, long, long>)((Action<int, long, long>)Delegate.Combine(((BackpackComponent)(self)).OnVirtualItemCountChanged, callback));
				break;
			}
		}

		public static void UnregisterVirtualItemCountChanged(this BackpackComponent self, Action<int, long, long> callback)
		{
			switch ((callback == null) ? 0 : 1)
			{
			default:
				Log.LogError((string)("[Backpack] 注销的回调不能为空"));
				break;
			case 1:
				((BackpackComponent)(self)).OnVirtualItemCountChanged = (Action<int, long, long>)((Action<int, long, long>)Delegate.Remove(((BackpackComponent)(self)).OnVirtualItemCountChanged, callback));
				break;
			}
		}

		public static long GetWeiBiCount(this BackpackComponent self)
		{
			return BackpackComponentSystem.GetVirtualItemCount((BackpackComponent)(self), (1001000002));
		}

		public static long GetZhiZhenCount(this BackpackComponent self)
		{
			return BackpackComponentSystem.GetVirtualItemCount((BackpackComponent)(self), (1001000001));
		}

		public static long GetDurabilityCount(this BackpackComponent self)
		{
			return BackpackComponentSystem.GetVirtualItemCount((BackpackComponent)(self), (1002000003));
		}

		private static void UpdateItem(this BackpackComponent self, ItemMsg itemMsg)
		{
			if (itemMsg == null)
			{
				return;
			}
			int num = 3;
			cfg.item.CItemConf cItemConf = default;
			ItemData itemData = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					if (!ItemHelper.IsBagShowType((cfg.item.EItemShowType)((int)((cfg.item.CItemConf)(cItemConf)).ShowType)))
					{
						return;
					}
					num = 8;
					break;
				case 2:
					if (((ItemData)(itemData)).Pos == ((ItemMsg)(itemMsg)).Pos)
					{
						num = 14;
						break;
					}
					goto IL_019c;
				case 5:
					itemData = ((BackpackComponent)(self)).BagItemsList[num3];
					if (itemData != null)
					{
						num = 2;
						break;
					}
					goto IL_019c;
				case 1:
					cItemConf = ((cfg.item.TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((((ItemMsg)(itemMsg)).Id));
					num = (((cfg.item.CItemConf)(cItemConf)).IsVirtualItem() ? 7 : 12);
					break;
				case 7:
					((BackpackComponent)(self)).SetItemCount((((ItemMsg)(itemMsg)).Id), (((ItemMsg)(itemMsg)).Count));
					return;
				case 15:
					ServerDataConverter.FillItemData((ItemMsg)(itemMsg), (ItemData)(((BackpackComponent)(self)).BagItemsList[num2]));
					return;
				case 0:
					if (num3 >= ((BackpackComponent)(self)).BagItemsList.Count)
					{
						goto IL_02a5;
					}
					num = 5;
					break;
				case 6:
					if (((ItemMsg)(itemMsg)).Count > 0)
					{
						num = 13;
						break;
					}
					return;
				case 9:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0233;
				default:
					if (((ItemMsg)(itemMsg)).Id <= 0)
					{
						return;
					}
					num = 1;
					break;
				case 11:
					num = ((((ItemMsg)(itemMsg)).Count <= 0) ? 4 : 15);
					break;
				case 14:
					num2 = num3;
					goto IL_02a5;
				case 4:
					((BackpackComponent)(self)).BagItemsList.RemoveAt(num2);
					return;
				case 10:
					num = ((num2 < 0) ? 6 : 11);
					break;
				case 13:
					((BackpackComponent)(self)).BagItemsList.Add(ServerDataConverter.GetItemData((ItemMsg)(itemMsg)));
					return;
				case 8:
					{
						num2 = -1;
						num3 = 0;
						goto IL_0233;
					}
					IL_0233:
					num = 0;
					break;
					IL_02a5:
					num = 10;
					break;
					IL_019c:
					num = 9;
					break;
				}
			}
		}

		private static int? GetBagItemFirstPos(this BackpackComponent self, int itemID)
		{
			int num = 2;
			List<ItemData> list = default;
			<>c__DisplayClass22_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return null;
				case 1:
					return ((ItemData)(list.Find(obj.<GetBagItemFirstPos>b__0))).Pos;
				}
				obj = new <>c__DisplayClass22_0();
				obj.itemID = itemID;
				List<ItemData> list2 = ((BackpackComponent)(self)).BagItemsList;
				if (list2 == null)
				{
					list = list2;
					num = 0;
				}
				else
				{
					list = list2;
					num = 1;
				}
			}
		}

		private static ItemData GetVirtualItem(this BackpackComponent self, int itemID)
		{
			BackpackComponent backpackComponent = default;
						goto __obf_state_12_default;
			__obf_state_12_default:
				backpackComponent = self;
				if (((BackpackComponent)(backpackComponent)).VirtualItems == null)
				{
					goto __obf_state_12_1;
				}
				goto IL_002b;
			__obf_state_12_1:
				{
					Dictionary<int, ItemData> dictionary;
					((BackpackComponent)(backpackComponent)).VirtualItems = (Dictionary<int, ItemData>)(dictionary = new Dictionary<int, ItemData>());
					goto IL_002b;
				}
			__obf_state_12_0:
				{
					return ((BackpackComponent)(self)).VirtualItems.GetValueOrDefault(itemID);
				}
			IL_002b:
				goto __obf_state_12_0;


		}

		private static ItemData GetVirtualItem(this BackpackComponent self, Func<ItemData, bool> predicate = null)
		{
			int num = 1;
			ItemData itemData = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((BackpackComponent)(self)).VirtualItems == null)
					{
						return null;
					}
					break;
				case 0:
				{
					Dictionary<int, ItemData>.Enumerator enumerator = ((BackpackComponent)(self)).VirtualItems.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00af:
							num = 3;
							while (true)
							{
								switch (num)
								{
								case 2:
									if (!predicate(itemData))
									{
										goto IL_00af;
									}
									goto IL_00b8;
								default:
									(_, itemData) = enumerator.Current;
									if (predicate != null)
									{
										num = 2;
										continue;
									}
									goto IL_00b8;
								case 1:
									return itemData;
								case 3:
									{
										if (!enumerator.MoveNext())
										{
											break;
										}
										num = 0;
										continue;
									}
									IL_00b8:
									num = 1;
									continue;
								}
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
					return null;
				}
				}
				num = 0;
			}
		}

		private static long GetVirtualItemCount(this BackpackComponent self, int itemID)
		{
			int num = 1;
			ItemData itemData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return 0;
				case 2:
					return ((ItemData)(itemData)).Count;
				}
				itemData = BackpackComponentSystem.GetVirtualItem((BackpackComponent)(self), (itemID));
				num = ((itemData != null) ? 2 : 0);
			}
		}

		public static BackpackComponent BackpackComp(this Entity self)
		{
			return ((Entity)(((Entity)(self)).SystemDomainComp())).GetComponent<BackpackComponent>();
		}

		public static void AssembleDomainComponents(this BackpackComponent self)
		{
		}

		public static void DisassembleDomainComponents(this BackpackComponent self)
		{
		}
	}
}
