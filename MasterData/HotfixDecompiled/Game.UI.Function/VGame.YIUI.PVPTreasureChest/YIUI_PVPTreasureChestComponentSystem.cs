namespace VGame.YIUI.PVPTreasureChest
{
	[FriendOf(typeof(YIUI_PVPTreasureChestComponent))]
	public static class YIUI_PVPTreasureChestComponentSystem
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <TryCancelMatch>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 5 : 7);
					ETTask eTTask = default;
					Scene scene = default;
					PVPArenaComponent pVPArenaComponent = default;
					object obj4 = default;
					PVPMatchComponent pVPMatchComponent = default;
					object obj = default;
					while (true)
					{
						object obj2;
						object obj3;
						switch (num2)
						{
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
						{
							Scene clientScene = YIUIComponent.ClientScene;
							if (clientScene == null)
							{
								scene = clientScene;
								num2 = 3;
							}
							else
							{
								scene = clientScene;
								num2 = 2;
							}
							continue;
						}
						case 1:
							pVPArenaComponent = (PVPArenaComponent)obj4;
							if (pVPArenaComponent != null)
							{
								num2 = 6;
								continue;
							}
							obj2 = null;
							break;
						case 2:
							obj3 = ((Entity)(scene)).PVPArenaComp();
							goto IL_019d;
						case 0:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0030;
						case 3:
							obj3 = null;
							goto IL_019d;
						case 6:
							obj2 = ((PVPArenaComponent)(pVPArenaComponent)).GetCurrentPhaseComponent<PVPMatchComponent>();
							break;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0145;
						case 9:
							pVPMatchComponent = (PVPMatchComponent)obj;
							if (pVPMatchComponent != null)
							{
								num2 = 8;
								continue;
							}
							goto end_IL_0030;
						case 8:
							{
								eTTask = ((ETTask)(((PVPMatchComponent)(pVPMatchComponent)).CancelMatch())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 4;
									continue;
								}
								goto IL_0145;
							}
							IL_0145:
							num2 = 0;
							continue;
							IL_019d:
							obj4 = obj3;
							num2 = 1;
							continue;
						}
						obj = obj2;
						num2 = 9;
						continue;
						end_IL_0030:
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

		public static void ApplyMainInfo(this YIUI_PVPTreasureChestComponent self, ZoneArenaMainInfo info)
		{
			if (info == null)
			{
				return;
			}
			int num = 0;
			RepeatedField<ZoneArenaBattleInfo> repeatedField = default;
			int num3 = default;
			List<ZoneArenaBattleInfo> list = default;
			int capacity = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 6:
					num2 = ((RepeatedField<ZoneArenaBattleInfo>)(repeatedField)).Count;
					goto IL_011a;
				case 4:
					if (num3 < ((RepeatedField<ZoneArenaBattleInfo>)(repeatedField)).Count)
					{
						num = 7;
						break;
					}
					goto IL_0099;
				case 3:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_011a;
				case 5:
					num3 = 0;
					goto IL_008e;
				case 7:
					list.Add(((ZoneArenaBattleInfo)(((RepeatedField<ZoneArenaBattleInfo>)(repeatedField))[(num3)])).Clone());
					num3 += 1;
					goto IL_008e;
				default:
					repeatedField = ((ZoneArenaMainInfo)(info)).BattleInfoList;
					num = ((repeatedField != null) ? 6 : 3);
					break;
				case 2:
					list = new List<ZoneArenaBattleInfo>(capacity);
					if (repeatedField != null)
					{
						num = 5;
						break;
					}
					goto IL_0099;
				case 1:
					{
						self.WinBattleCnt = ((ZoneArenaMainInfo)(info)).WinBattleCnt;
						self.TotalBattleCnt = ((ZoneArenaMainInfo)(info)).TotalBattleCnt;
						((BindableProperty<List<ZoneArenaBattleInfo>>)(self.BattleInfoList)).Value = (List<ZoneArenaBattleInfo>)(list);
						return;
					}
					IL_0099:
					num = 1;
					break;
					IL_011a:
					capacity = num2;
					num = 2;
					break;
					IL_008e:
					num = 4;
					break;
				}
			}
		}

		public static bool IsMatchingUi(this YIUI_PVPTreasureChestComponent self)
		{
			int num = 4;
			Scene scene = default;
			PVPArenaComponent pVPArenaComponent = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 6:
					return self.Busy;
				case 2:
					obj = null;
					goto IL_00c9;
				case 5:
					num = (self.MatchingUi ? 6 : 1);
					continue;
				case 3:
					obj = ((Entity)(scene)).PVPArenaComp();
					goto IL_00c9;
				case 8:
					return (byte)(1) != 0;
				case 7:
					pVPArenaComponent = (PVPArenaComponent)obj2;
					if (pVPArenaComponent != null)
					{
						num = 0;
						continue;
					}
					goto IL_003a;
				case 0:
					if (((PVPArenaComponent)(pVPArenaComponent)).IsMatching())
					{
						num = 8;
						continue;
					}
					goto IL_003a;
				case 1:
					{
						return (byte)(0) != 0;
					}
					IL_00c9:
					obj2 = obj;
					num = 7;
					continue;
					IL_003a:
					num = 5;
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
					num = 3;
				}
			}
		}

		public static bool IsStartCountdownUi(this YIUI_PVPTreasureChestComponent self)
		{
			int num = 7;
			PVPBattlePrepareComponent pVPBattlePrepareComponent = default;
			PVPArenaComponent pVPArenaComponent = default;
			Scene scene = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				case 10:
					pVPBattlePrepareComponent = ((PVPArenaComponent)(pVPArenaComponent)).BattlePrepareComp();
					num = ((pVPBattlePrepareComponent == null) ? 3 : 2);
					break;
				case 2:
					return ((PVPBattlePrepareComponent)(pVPBattlePrepareComponent)).RoomStartRunning;
				default:
					num = ((!self.MatchSuccessUi) ? 8 : 11);
					break;
				case 8:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 9;
					}
					else
					{
						scene = clientScene;
						num = 6;
					}
					break;
				}
				case 0:
					num = ((pVPArenaComponent.CurrentPhase == (EPVPArenaPhase)7) ? 5 : 10);
					break;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					pVPArenaComponent = (PVPArenaComponent)obj2;
					num = ((pVPArenaComponent == null) ? 4 : 0);
					break;
				case 11:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 6:
					obj = ((Entity)(scene)).PVPArenaComp();
					goto IL_014f;
				case 9:
					obj = null;
					goto IL_014f;
				case 3:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_014f:
					obj2 = obj;
					num = 1;
					break;
				}
			}
		}

		public static int GetStartCountdownSec(this YIUI_PVPTreasureChestComponent self)
		{
			int num = 8;
			PVPBattlePrepareComponent pVPBattlePrepareComponent = default;
			object obj6 = default;
			Scene scene = default;
			object obj5 = default;
			object obj = default;
			while (true)
			{
				object obj3;
				object obj2;
				switch (num)
				{
				case 1:
					pVPBattlePrepareComponent = (PVPBattlePrepareComponent)obj6;
					num = ((pVPBattlePrepareComponent != null) ? 5 : 0);
					break;
				case 6:
					obj3 = null;
					goto IL_00d5;
				case 2:
					obj2 = ((Entity)(scene)).PVPArenaComp();
					goto IL_00af;
				case 4:
					obj2 = null;
					goto IL_00af;
				case 3:
					obj3 = ((PVPArenaComponent)(obj5)).BattlePrepareComp();
					goto IL_00d5;
				case 7:
				{
					object obj4 = obj;
					if (obj4 == null)
					{
						obj5 = obj4;
						num = 6;
					}
					else
					{
						obj5 = obj4;
						num = 3;
					}
					break;
				}
				case 0:
					return 0;
				default:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 4;
					}
					else
					{
						scene = clientScene;
						num = 2;
					}
					break;
				}
				case 5:
					{
						return ((PVPBattlePrepareComponent)(pVPBattlePrepareComponent)).GetPreBattleRemainSec();
					}
					IL_00af:
					obj = obj2;
					num = 7;
					break;
					IL_00d5:
					obj6 = obj3;
					num = 1;
					break;
				}
			}
		}

		public static bool Tick(this YIUI_PVPTreasureChestComponent self)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!((YIUI_PVPTreasureChestComponent)(self)).IsStartCountdownUi()) ? 1 : 0);
					break;
				case 1:
					return (byte)(0) != 0;
				case 0:
				{
					int num2 = ((YIUI_PVPTreasureChestComponent)(self)).GetStartCountdownSec();
					bool result = ((self.LastCountdownSec == num2) ? 1 : 0) == 0;
					self.LastCountdownSec = num2;
					return result;
				}
				}
			}
		}

		public static void OnMatchResult(this YIUI_PVPTreasureChestComponent self, EPVPMatchResult result)
		{
			int num = ((result == EPVPMatchResult.Success) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				default:
					self.MatchSuccessUi = (byte)(1) != 0;
					self.MatchingUi = (byte)(0) != 0;
					break;
				case 1:
					self.MatchSuccessUi = (byte)(0) != 0;
					self.MatchingUi = (byte)(0) != 0;
					break;
				case 0:
					self.LastCountdownSec = -1;
					return;
				}
				num = 0;
			}
		}

		public static void OnEnterPreBattle(this YIUI_PVPTreasureChestComponent self)
		{
			self.MatchSuccessUi = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			self.MatchingUi = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		[AsyncStateMachine(typeof(<TryCancelMatch>d__7))]
		public unsafe static ETTask TryCancelMatch(this YIUI_PVPTreasureChestComponent self)
		{
			<TryCancelMatch>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
