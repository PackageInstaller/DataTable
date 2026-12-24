namespace VGame.Function
{
	[FriendOf(typeof(PVPCharacterSelectComponent))]
	[FriendOf(typeof(PVPArenaComponent))]
	[FriendOf(typeof(PVPBalanceComponent))]
	public static class PVPCharacterSelectComponentSystem
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ConfirmCurrentSelection>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPCharacterSelectComponent self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					if (num == 0)
					{
						goto IL_0122;
					}
					int num2 = 0;
					while (true)
					{
						switch (num2)
						{
						case 1:
							((PVPCharacterSelectComponent)(self)).IsWaitingServerResponse = (((byte)(1))) != 0;
							break;
						case 3:
							if (((PVPCharacterSelectComponent)(self)).PendingVtypeId > 0)
							{
								num2 = 1;
								continue;
							}
							goto IL_0074;
						default:
							num2 = (((PVPCharacterSelectComponent)(self)).IsWaitingServerResponse ? 5 : 4);
							continue;
						case 4:
							if (((PVPCharacterSelectComponent)(self)).PendingIpId > 0)
							{
								num2 = 3;
								continue;
							}
							goto IL_0074;
						case 5:
							Log.Warning((string)("[PVPCharacterSelect] Already waiting server response"));
							goto end_IL_002c;
						case 2:
							{
								Log.Warning((string)("[PVPCharacterSelect] No character selected, cannot confirm"));
								goto end_IL_002c;
							}
							IL_0074:
							num2 = 2;
							continue;
						}
						goto IL_0122;
						continue;
						end_IL_002c:
						break;
					}
					goto end_IL_0021;
					IL_0122:
					try
					{
						num2 = ((num != 0) ? 2 : 4);
						ETTask<bool> eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 4:
								eTTask = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0193;
							case 1:
								if (!((ETTask<bool>)(eTTask)).GetResult())
								{
									num2 = 0;
									break;
								}
								goto end_IL_012a;
							case 0:
								Log.Error((string)("[PVPCharacterSelect] SelectStyle request failed"));
								goto end_IL_012a;
							default:
								eTTask = ((ETTask<bool>)(((PVPArenaComponent)(((Entity)(((Entity)(self)).ClientScene())).PVPArenaComp())).PVPSelectStyleReq((((PVPCharacterSelectComponent)(self)).PendingIpId), (((PVPCharacterSelectComponent)(self)).PendingVtypeId), (((PVPCharacterSelectComponent)(self)).PendingStyleId)))).GetAwaiter();
								if (!((ETTask<bool>)(eTTask)).IsCompleted)
								{
									num2 = 3;
									break;
								}
								goto IL_0193;
							case 3:
								{
									num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
									return;
								}
								IL_0193:
								num2 = 1;
								break;
							}
							continue;
							end_IL_012a:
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
								((PVPCharacterSelectComponent)(self)).IsWaitingServerResponse = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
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
					end_IL_0021:;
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

		public static void StartSelect(this PVPCharacterSelectComponent self)
		{
			PVPBalanceComponent pVPBalanceComponent = default;
						goto __obf_state_129_default;
			__obf_state_129_2:
				PVPCharacterSelectComponentSystem.RestoreSelectedSlotsFromIPCharacters((PVPCharacterSelectComponent)(self), (PVPBalanceComponent)(pVPBalanceComponent));
				goto IL_0030;
			__obf_state_129_default:
				((PVPCharacterSelectComponent)(self)).SelectStartTime = (((TimeInfo)(Singleton<TimeInfo>.Instance)).ClientNow());
				pVPBalanceComponent = ((PVPArenaComponent)(((Entity)(((Entity)(self)).ClientScene())).PVPArenaComp())).BalanceComp();
				if (!PVPCharacterSelectComponentSystem.TryRestoreSelectedSlots((PVPCharacterSelectComponent)(self), (PVPBalanceComponent)(pVPBalanceComponent)))
				{
					goto __obf_state_129_2;
				}
				goto IL_0030;
			__obf_state_129_1:
				{
					PVPCharacterSelectComponentSystem.BroadcastUIData((PVPCharacterSelectComponent)(self));
					return;
				}
			IL_0030:
				goto __obf_state_129_1;


		}

		private static bool TryRestoreSelectedSlots(this PVPCharacterSelectComponent self, PVPBalanceComponent balance)
		{
			int num = 9;
			List<PVPCharacterSelectSlotData> selectedSlots = default;
			int num3 = default;
			int num5 = default;
			PVPCharacterSelectComponent pVPCharacterSelectComponent3 = default;
			PVPCharacterSelectComponent pVPCharacterSelectComponent = default;
			int num2 = default;
			while (true)
			{
				PVPCharacterSelectComponent pVPCharacterSelectComponent2;
				int num4;
				switch (num)
				{
				case 8:
					if (((PVPCharacterSelectSlotData)(selectedSlots[num3])).IsFilled)
					{
						num = 2;
						break;
					}
					goto IL_00c7;
				case 2:
					num5 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00c7;
				case 11:
					num5 = 0;
					num3 = 0;
					goto IL_007a;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					if (num3 < selectedSlots.Count)
					{
						num = 7;
					}
					else
					{
						num = ((num5 != 0) ? 12 : 10);
					}
					break;
				default:
					selectedSlots = balance.SelectedSlots;
					if (selectedSlots != null)
					{
						num = 6;
						break;
					}
					goto IL_00f1;
				case 1:
					return (byte)(0) != 0;
				case 0:
					pVPCharacterSelectComponent2 = pVPCharacterSelectComponent3;
					num4 = num5;
					goto IL_01c2;
				case 6:
					if (selectedSlots.Count == 0)
					{
						goto IL_00f1;
					}
					num = 11;
					break;
				case 12:
					((PVPCharacterSelectComponent)(self)).SelectedSlots = (List<PVPCharacterSelectSlotData>)(selectedSlots);
					if (balance.CurrentSelectSlotIndex >= num5)
					{
						pVPCharacterSelectComponent3 = self;
						num = 5;
					}
					else
					{
						pVPCharacterSelectComponent3 = self;
						num = 0;
					}
					break;
				case 5:
					pVPCharacterSelectComponent2 = pVPCharacterSelectComponent3;
					num4 = balance.CurrentSelectSlotIndex;
					goto IL_01c2;
				case 3:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_007a;
				case 7:
					if (selectedSlots[num3] != null)
					{
						num = 8;
						break;
					}
					goto IL_00c7;
				case 13:
					{
						((PVPCharacterSelectComponent)(pVPCharacterSelectComponent)).CurrentSlotIndex = (num2);
						balance.CurrentSelectSlotIndex = ((PVPCharacterSelectComponent)(self)).CurrentSlotIndex;
						return (byte)(1) != 0;
					}
					IL_00c7:
					num = 3;
					break;
					IL_01c2:
					num2 = num4;
					pVPCharacterSelectComponent = pVPCharacterSelectComponent2;
					num = 13;
					break;
					IL_00f1:
					num = 1;
					break;
					IL_007a:
					num = 4;
					break;
				}
			}
		}

		private static void RestoreSelectedSlotsFromIPCharacters(this PVPCharacterSelectComponent self, PVPBalanceComponent balance)
		{
			int num = 2;
			int num4 = default;
			int num2 = default;
			List<PVPCharacterSelectSlotData> list = default;
			PVPCharacterSelectSlotData pVPCharacterSelectSlotData = default;
			List<PVPIPCharacterData> iPCharacters = default;
			int num3 = default;
			while (true)
			{
				int num5;
				switch (num)
				{
				case 7:
					if (num4 >= num2)
					{
						goto IL_00ee;
					}
					num = 0;
					break;
				case 1:
					list.Add(pVPCharacterSelectSlotData);
					num4 += 1;
					goto IL_0030;
				case 4:
					if (iPCharacters.Count < ((PVPCharacterSelectComponent)(self)).TotalSlots)
					{
						num5 = iPCharacters.Count;
						goto IL_010e;
					}
					num = 6;
					break;
				default:
					list = new List<PVPCharacterSelectSlotData>();
					iPCharacters = balance.IPCharacters;
					if (iPCharacters != null)
					{
						num = 4;
						break;
					}
					goto IL_00ee;
				case 6:
					num5 = ((PVPCharacterSelectComponent)(self)).TotalSlots;
					goto IL_010e;
				case 0:
					pVPCharacterSelectSlotData = PVPCharacterSelectComponentSystem.ToSelectSlot((PVPIPCharacterData)(iPCharacters[num4]));
					if (pVPCharacterSelectSlotData != null)
					{
						num = 1;
						break;
					}
					goto IL_00ee;
				case 3:
					num2 = num3;
					num4 = 0;
					goto IL_0030;
				case 5:
					{
						((PVPCharacterSelectComponent)(self)).SelectedSlots = (List<PVPCharacterSelectSlotData>)(list);
						((PVPCharacterSelectComponent)(self)).CurrentSlotIndex = (list.Count);
						balance.SelectedSlots = list;
						balance.CurrentSelectSlotIndex = ((PVPCharacterSelectComponent)(self)).CurrentSlotIndex;
						return;
					}
					IL_0030:
					num = 7;
					break;
					IL_00ee:
					num = 5;
					break;
					IL_010e:
					num3 = num5;
					num = 3;
					break;
				}
			}
		}

		private static PVPCharacterSelectSlotData ToSelectSlot(PVPIPCharacterData ip)
		{
			if (ip != null)
			{
				int num = 0;
				int num3 = default;
				int num2 = default;
				PVPCharacterSelectSlotData pVPCharacterSelectSlotData6 = default;
				PVPCharacterSelectSlotData pVPCharacterSelectSlotData5 = default;
				PVPBattleCharacterData pVPBattleCharacterData = default;
				PVPCharacterSelectSlotData pVPCharacterSelectSlotData2 = default;
				PVPCharacterSelectSlotData pVPCharacterSelectSlotData3 = default;
				int styleId = default;
				while (true)
				{
					PVPCharacterSelectSlotData pVPCharacterSelectSlotData7;
					PVPCharacterSelectSlotData pVPCharacterSelectSlotData8;
					int num4;
					switch (num)
					{
					case 13:
						num3 += 1;
						goto IL_00c0;
					case 12:
						if (((PVPBattleCharacterData)(((PVPIPCharacterData)(ip)).BattleCharacters[num3])).CharacterID == num2)
						{
							num = 4;
							continue;
						}
						goto IL_0245;
					case 1:
						num3 = 0;
						goto IL_00c0;
					case 2:
						pVPCharacterSelectSlotData7 = pVPCharacterSelectSlotData6;
						pVPCharacterSelectSlotData8 = pVPCharacterSelectSlotData5;
						num4 = ((PVPBattleCharacterData)(pVPBattleCharacterData)).GetSelectedOrFirstUnlockedStyleId();
						goto IL_02ad;
					case 9:
						if (((PVPIPCharacterData)(ip)).BattleCharacters.Count > 0)
						{
							num = 5;
							continue;
						}
						goto IL_01e2;
					case 3:
						if (((PVPIPCharacterData)(ip)).BattleCharacters[num3] != null)
						{
							num = 12;
							continue;
						}
						goto IL_0245;
					case 15:
						if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
						{
							num = 9;
							continue;
						}
						goto IL_01e2;
					case 8:
						num2 = ((PVPIPCharacterData)(ip)).BattleCharacterID;
						pVPBattleCharacterData = null;
						if (((PVPIPCharacterData)(ip)).BattleCharacters != null)
						{
							num = 15;
							continue;
						}
						goto IL_0058;
					case 11:
						pVPCharacterSelectSlotData7 = pVPCharacterSelectSlotData6;
						pVPCharacterSelectSlotData8 = pVPCharacterSelectSlotData5;
						num4 = 0;
						goto IL_02ad;
					case 14:
						if (num2 <= 0)
						{
							return null;
						}
						num = 10;
						continue;
					case 10:
					{
						PVPCharacterSelectSlotData pVPCharacterSelectSlotData4 = new PVPCharacterSelectSlotData
						{
							IpId = (int)((PVPIPCharacterData)(ip)).IP,
							VtypeId = num2
						};
						if (pVPBattleCharacterData == null)
						{
							pVPCharacterSelectSlotData5 = pVPCharacterSelectSlotData4;
							pVPCharacterSelectSlotData6 = pVPCharacterSelectSlotData4;
							num = 11;
						}
						else
						{
							pVPCharacterSelectSlotData5 = pVPCharacterSelectSlotData4;
							pVPCharacterSelectSlotData6 = pVPCharacterSelectSlotData4;
							num = 2;
						}
						continue;
					}
					case 4:
						pVPBattleCharacterData = ((PVPIPCharacterData)(ip)).BattleCharacters[num3];
						goto IL_0058;
					case 7:
						if (num3 < ((PVPIPCharacterData)(ip)).BattleCharacters.Count)
						{
							num = 3;
							continue;
						}
						goto IL_0058;
					case 5:
						num2 = ((PVPBattleCharacterData)(((PVPIPCharacterData)(ip)).BattleCharacters[ExprUtility.Multiply((-1691519837), (0))])).CharacterID;
						goto IL_01e2;
					case 6:
						{
							PVPCharacterSelectSlotData pVPCharacterSelectSlotData = pVPCharacterSelectSlotData2;
							pVPCharacterSelectSlotData3.StyleId = styleId;
							pVPCharacterSelectSlotData.InitialCardIds = new List<int>();
							return pVPCharacterSelectSlotData;
						}
						IL_01e2:
						num = 1;
						continue;
						IL_02ad:
						styleId = num4;
						pVPCharacterSelectSlotData3 = pVPCharacterSelectSlotData8;
						pVPCharacterSelectSlotData2 = pVPCharacterSelectSlotData7;
						num = 6;
						continue;
						IL_0058:
						num = 14;
						continue;
						IL_00c0:
						num = 7;
						continue;
						IL_0245:
						num = 13;
						continue;
					}
					if ((int)((PVPIPCharacterData)(ip)).IP <= 0)
					{
						break;
					}
					num = 8;
				}
			}
			return null;
		}

		public static void SelectCurrentCharacter(this PVPCharacterSelectComponent self, int ipId, int vtypeId, int styleId, List<int> initialCardIds = null)
		{
			int num = 0;
			PVPCharacterSelectComponent pVPCharacterSelectComponent = default;
			List<int> list = default;
			while (true)
			{
				PVPCharacterSelectComponent pVPCharacterSelectComponent2;
				List<int> list2;
				switch (num)
				{
				case 4:
					pVPCharacterSelectComponent2 = pVPCharacterSelectComponent;
					list2 = new List<int>();
					goto IL_00a2;
				case 2:
					Log.Warning((string)("[PVPCharacterSelect] Cannot select while waiting server response"));
					return;
				case 1:
					((PVPCharacterSelectComponent)(self)).PendingIpId = (ipId);
					((PVPCharacterSelectComponent)(self)).PendingVtypeId = (vtypeId);
					((PVPCharacterSelectComponent)(self)).PendingStyleId = (styleId);
					pVPCharacterSelectComponent2 = self;
					list2 = initialCardIds;
					if (list2 == null)
					{
						list = list2;
						pVPCharacterSelectComponent = pVPCharacterSelectComponent2;
						num = 4;
						break;
					}
					goto IL_00a2;
				default:
					num = (((PVPCharacterSelectComponent)(self)).IsWaitingServerResponse ? 2 : 1);
					break;
				case 3:
					{
						((PVPCharacterSelectComponent)(pVPCharacterSelectComponent)).PendingInitialCardIds = (List<int>)(list);
						Log.Info((string)(ZString.Format((string)("[PVPCharacterSelect] Slot {0} pending: ip={1} vtype={2} style={3}"), (((PVPCharacterSelectComponent)(self)).CurrentSlotIndex), (ipId), (vtypeId), (styleId))));
						return;
					}
					IL_00a2:
					list = list2;
					pVPCharacterSelectComponent = pVPCharacterSelectComponent2;
					num = 3;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<ConfirmCurrentSelection>d__5))]
		public unsafe static ETTask ConfirmCurrentSelection(this PVPCharacterSelectComponent self)
		{
			<ConfirmCurrentSelection>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPCharacterSelectComponentSystem.<ConfirmCurrentSelection>d__5*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void OnSelectConfirmed(this PVPCharacterSelectComponent self)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					PVPArenaComponent pVPArenaComponent2 = ((Entity)(((Entity)(self)).ClientScene())).PVPArenaComp();
					((PVPArenaComponent)(pVPArenaComponent2)).BalanceComp().CurrentSelectSlotIndex = ((PVPCharacterSelectComponent)(self)).CurrentSlotIndex;
					((PVPArenaComponent)(pVPArenaComponent2)).BalanceComp().SelectedSlots = ((PVPCharacterSelectComponent)(self)).SelectedSlots;
					return;
				}
				case 2:
				{
					PVPArenaComponent pVPArenaComponent = ((Entity)(((Entity)(self)).ClientScene())).PVPArenaComp();
					((PVPArenaComponent)(pVPArenaComponent)).BalanceComp().CurrentSelectSlotIndex = ((PVPCharacterSelectComponent)(self)).CurrentSlotIndex;
					((PVPArenaComponent)(pVPArenaComponent)).BalanceComp().SelectedSlots = ((PVPCharacterSelectComponent)(self)).SelectedSlots;
					((PVPCharacterSelectComponent)(self)).SelectStartTime = (((TimeInfo)(Singleton<TimeInfo>.Instance)).ClientNow());
					return;
				}
				}
				((PVPCharacterSelectComponent)(self)).IsWaitingServerResponse = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
				PVPCharacterSelectSlotData pVPCharacterSelectSlotData = new PVPCharacterSelectSlotData
				{
					IpId = ((PVPCharacterSelectComponent)(self)).PendingIpId,
					VtypeId = ((PVPCharacterSelectComponent)(self)).PendingVtypeId,
					StyleId = ((PVPCharacterSelectComponent)(self)).PendingStyleId,
					InitialCardIds = new List<int>(((PVPCharacterSelectComponent)(self)).PendingInitialCardIds)
				};
				((PVPCharacterSelectComponent)(self)).SelectedSlots.Add(pVPCharacterSelectSlotData);
				((PVPCharacterSelectComponent)(self)).PendingIpId = (0);
				((PVPCharacterSelectComponent)(self)).PendingVtypeId = (0);
				((PVPCharacterSelectComponent)(self)).PendingStyleId = (0);
				((PVPCharacterSelectComponent)(self)).PendingInitialCardIds.Clear();
				Log.Info((string)(ZString.Format((string)("[PVPCharacterSelect] Slot {0} confirmed: ip={1} vtype={2} style={3}"), (((PVPCharacterSelectComponent)(self)).CurrentSlotIndex), (pVPCharacterSelectSlotData.IpId), (pVPCharacterSelectSlotData.VtypeId), (pVPCharacterSelectSlotData.StyleId))));
				((PVPCharacterSelectComponent)(self)).CurrentSlotIndex = (((PVPCharacterSelectComponent)(self)).CurrentSlotIndex + ExprUtility.Xor((-2097817526), (-2097817525)));
				num = ((((PVPCharacterSelectComponent)(self)).CurrentSlotIndex < ((PVPCharacterSelectComponent)(self)).TotalSlots) ? 2 : 1);
			}
		}

		private static void BroadcastUIData(this PVPCharacterSelectComponent self)
		{
			int num = 2;
			PVPCharacterSelectUIData pVPCharacterSelectUIData5 = default;
			PVPCharacterSelectUIData pVPCharacterSelectUIData7 = default;
			ZoneArenaMainInfo zoneArenaMainInfo = default;
			PVPCharacterSelectUIData pVPCharacterSelectUIData2 = default;
			PVPCharacterSelectUIData pVPCharacterSelectUIData3 = default;
			int remainRefreshCnt = default;
			while (true)
			{
				PVPCharacterSelectUIData pVPCharacterSelectUIData4;
				PVPCharacterSelectUIData pVPCharacterSelectUIData6;
				int num2;
				switch (num)
				{
				case 0:
					pVPCharacterSelectUIData4 = pVPCharacterSelectUIData5;
					pVPCharacterSelectUIData6 = pVPCharacterSelectUIData7;
					num2 = 0;
					goto IL_00e6;
				case 1:
					pVPCharacterSelectUIData4 = pVPCharacterSelectUIData5;
					pVPCharacterSelectUIData6 = pVPCharacterSelectUIData7;
					num2 = ((ZoneArenaMainInfo)(zoneArenaMainInfo)).RemainRefreshCnt;
					goto IL_00e6;
				case 3:
					{
						PVPCharacterSelectUIData pVPCharacterSelectUIData = pVPCharacterSelectUIData2;
						pVPCharacterSelectUIData3.RemainRefreshCnt = remainRefreshCnt;
						pVPCharacterSelectUIData.IsWaitingServerResponse = ((PVPCharacterSelectComponent)(self)).IsWaitingServerResponse;
						pVPCharacterSelectUIData.PendingIpId = ((PVPCharacterSelectComponent)(self)).PendingIpId;
						pVPCharacterSelectUIData.PendingVtypeId = ((PVPCharacterSelectComponent)(self)).PendingVtypeId;
						pVPCharacterSelectUIData.PendingStyleId = ((PVPCharacterSelectComponent)(self)).PendingStyleId;
						PVPCharacterSelectUIData uIData = pVPCharacterSelectUIData;
						EventSystem eventSystem = Singleton<EventSystem>.Instance;
						Scene scene = ((Entity)(self)).ClientScene();
						PVPCharacterSelectRefreshEvent pVPCharacterSelectRefreshEvent = new PVPCharacterSelectRefreshEvent
						{
							UIData = uIData
						};
						TraceRt.ViewEnter((241460398));
						((EventSystem)(eventSystem)).Publish((Scene)(scene), (pVPCharacterSelectRefreshEvent));
						TraceRt.ViewExit();
						return;
					}
					IL_00e6:
					remainRefreshCnt = num2;
					pVPCharacterSelectUIData3 = pVPCharacterSelectUIData6;
					pVPCharacterSelectUIData2 = pVPCharacterSelectUIData4;
					num = 3;
					continue;
				}
				PVPArenaComponent pVPArenaComponent = ((Entity)(((Entity)(self)).ClientScene())).PVPArenaComp();
				PVPCharacterSelectUIData pVPCharacterSelectUIData8 = new PVPCharacterSelectUIData
				{
					AvailableCharacters = ((PVPArenaComponent)(pVPArenaComponent)).BalanceComp().RandomCharacters,
					CompletedSlots = ((PVPCharacterSelectComponent)(self)).SelectedSlots,
					CurrentSlotIndex = ((PVPCharacterSelectComponent)(self)).CurrentSlotIndex,
					TotalSlots = ((PVPCharacterSelectComponent)(self)).TotalSlots
				};
				ZoneArenaMainInfo zoneArenaMainInfo2 = ((PVPArenaComponent)(pVPArenaComponent)).ArenaMainInfo;
				if (zoneArenaMainInfo2 == null)
				{
					zoneArenaMainInfo = zoneArenaMainInfo2;
					pVPCharacterSelectUIData7 = pVPCharacterSelectUIData8;
					pVPCharacterSelectUIData5 = pVPCharacterSelectUIData8;
					num = 0;
				}
				else
				{
					zoneArenaMainInfo = zoneArenaMainInfo2;
					pVPCharacterSelectUIData7 = pVPCharacterSelectUIData8;
					pVPCharacterSelectUIData5 = pVPCharacterSelectUIData8;
					num = 1;
				}
			}
		}

		public static bool IsTimeout(this PVPCharacterSelectComponent self)
		{
			return ExprUtility.Subtract((((TimeInfo)(Singleton<TimeInfo>.Instance)).ClientNow()), (((PVPCharacterSelectComponent)(self)).SelectStartTime)) > ((PVPCharacterSelectComponent)(self)).SelectTimeout * ExprUtility.Multiply((654786763), (-1431824712));
		}
	}
}
