namespace VGame.Battle.Model
{
	[MemoryPackable(GenerateType.Object)]
	public class FakeBattleScript : IMemoryPackable<FakeBattleScript>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class FakeBattleScriptFormatter : MemoryPackFormatter<FakeBattleScript>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FakeBattleScript value)
			{
				FakeBattleScript.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref FakeBattleScript value)
			{
				FakeBattleScript.Deserialize(ref reader, ref value);
			}
		}

		public static string jsonRootPath;

		public static string catchPath;

		[fsSerializeAs("t1")]
		[MemoryPackOrder(0)]
		public List<List<int>> teamList = new List<List<int>>();

		[fsSerializeAs("lthp")]
		[MemoryPackOrder(1)]
		public List<int> LockTeamHpList = new List<int>();

		[fsSerializeAs("bPauseEnd")]
		[MemoryPackOrder(2)]
		public bool bPauseEnd;

		[fsSerializeAs("lgs")]
		[MemoryPackOrder(3)]
		public List<int> LockGraudList_Self = new List<int>();

		[fsSerializeAs("lge")]
		[MemoryPackOrder(4)]
		public List<int> LockGraudList_Enemy = new List<int>();

		[fsSerializeAs("TL")]
		[MemoryPackOrder(5)]
		public List<FakeBattleTurnInfo> turnList = new List<FakeBattleTurnInfo>();

		[fsSerializeAs("bSkipOpening")]
		[MemoryPackOrder(6)]
		public bool bSkipOpening;

		[MemoryPackConstructor]
		public FakeBattleScript()
		{
		}

		internal FakeBattleScript(bool detached)
		{
		}

		public void LoadData(FakeBattleScript newData)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_009c;
			IL_009c:
			num = 3;
			goto IL_000b;
			IL_000b:
			List<int> list15 = default;
			List<int> list14 = default;
			FakeBattleScript fakeBattleScript = default;
			int num2 = default;
			List<FakeBattleTurnInfo> list18 = default;
			List<FakeBattleTurnInfo> list9 = default;
			List<FakeBattleTurnInfo> list11 = default;
			List<int> list6 = default;
			List<List<int>> list19 = default;
			List<int> list20 = default;
			List<int> list5 = default;
			List<int> list4 = default;
			List<int> list = default;
			while (true)
			{
				List<int> list12;
				List<int> list13;
				FakeBattleScript fakeBattleScript2;
				int num3;
				List<FakeBattleTurnInfo> list17;
				List<FakeBattleTurnInfo> list8;
				List<FakeBattleTurnInfo> list10;
				List<int> list7;
				List<List<int>> list21;
				List<int> list22;
				List<int> list2;
				List<int> list3;
				List<int> list16;
				switch (num)
				{
				case 5:
					list12 = list15;
					list13 = list14;
					TraceRt.WS((0x7B30F6E5 ^ 2098352535));
					goto IL_038a;
				case 10:
					fakeBattleScript2 = fakeBattleScript;
					num3 = TraceRt.WI((num2), (418018660));
					goto IL_03e0;
				case 15:
					list17 = list18;
					TraceRt.WS((508726007));
					goto IL_03a6;
				case 12:
					list8 = list9;
					list10 = list11;
					TraceRt.WS((169821775));
					goto IL_03c2;
				default:
					TraceRt.E0((ExprUtility.Add((382336692), (-240088953))));
					break;
				case 2:
					list7 = list6;
					TraceRt.WS((514273066));
					goto IL_036e;
				case 18:
					list9.AddRange(list11);
					fakeBattleScript2 = this;
					num3 = (newData.bSkipOpening ? 1 : 0);
					if (TraceRt.On)
					{
						num2 = num3;
						fakeBattleScript = fakeBattleScript2;
						num = 10;
						continue;
					}
					goto IL_03e0;
				case 13:
					list21 = list19;
					list22 = list20;
					TraceRt.WS((523227424));
					goto IL_031e;
				case 19:
					list21 = teamList;
					list22 = new List<int>();
					if (TraceRt.On)
					{
						list20 = list22;
						list19 = list21;
						num = 13;
						continue;
					}
					goto IL_031e;
				case 9:
					list19.Add(list20);
					break;
				case 6:
					list5.AddRange(list4);
					list7 = teamList[1];
					if (TraceRt.On)
					{
						list6 = list7;
						num = 2;
						continue;
					}
					goto IL_036e;
				case 4:
					list2 = list5;
					list3 = list4;
					TraceRt.WS((414917048));
					goto IL_0352;
				case 8:
					list15.AddRange(list14);
					list17 = turnList;
					if (TraceRt.On)
					{
						list18 = list17;
						num = 15;
						continue;
					}
					goto IL_03a6;
				case 17:
					list18.Clear();
					list8 = turnList;
					list10 = newData.turnList;
					if (TraceRt.On)
					{
						list11 = list10;
						list9 = list8;
						num = 12;
						continue;
					}
					goto IL_03c2;
				case 0:
					list16 = list;
					TraceRt.WS((411449272));
					goto IL_0337;
				case 11:
					list16 = teamList[0];
					if (TraceRt.On)
					{
						list = list16;
						num = 0;
						continue;
					}
					goto IL_0337;
				case 7:
					list6.Clear();
					list12 = teamList[1];
					list13 = newData.teamList[1];
					if (TraceRt.On)
					{
						list14 = list13;
						list15 = list12;
						num = 5;
						continue;
					}
					goto IL_038a;
				case 3:
					num = ((teamList.Count >= 2) ? 11 : 19);
					continue;
				case 16:
					list.Clear();
					list2 = teamList[0];
					list3 = newData.teamList[ExprUtility.Multiply((-1691519837), (0))];
					if (TraceRt.On)
					{
						list4 = list3;
						list5 = list2;
						num = 4;
						continue;
					}
					goto IL_0352;
				case 14:
					{
						fakeBattleScript.bSkipOpening = (byte)num2 != 0;
						((FakeBattleScript)(this)).FreshUseAP();
						return;
					}
					IL_036e:
					list6 = list7;
					num = 7;
					continue;
					IL_03c2:
					list11 = list10;
					list9 = list8;
					num = 18;
					continue;
					IL_0337:
					list = list16;
					num = 16;
					continue;
					IL_03a6:
					list18 = list17;
					num = 17;
					continue;
					IL_0352:
					list4 = list3;
					list5 = list2;
					num = 6;
					continue;
					IL_03e0:
					num2 = num3;
					fakeBattleScript = fakeBattleScript2;
					num = 14;
					continue;
					IL_031e:
					list20 = list22;
					list19 = list21;
					num = 9;
					continue;
					IL_038a:
					list14 = list13;
					list15 = list12;
					num = 8;
					continue;
				}
				break;
			}
			goto IL_009c;
		}

		public void FreshUseAP()
		{
			int num;
			if (TraceRt.On)
			{
				num = 17;
				goto IL_000c;
			}
			goto IL_00ab;
			IL_00ab:
			num = 13;
			goto IL_000c;
			IL_000c:
			CPerform cPerform = default;
			FakeBattleTurnInfo fakeBattleTurnInfo = default;
			List<FakeBattleTurnInfo> list = default;
			int num2 = default;
			FakeBattleTurnInfo fakeBattleTurnInfo2 = default;
			int num5 = default;
			int num3 = default;
			bool bUseAP = default;
			int num6 = default;
			int num4 = default;
			while (true)
			{
				List<FakeBattleTurnInfo> list2;
				int num7;
				FakeBattleTurnInfo fakeBattleTurnInfo3;
				switch (num)
				{
				case 6:
				{
					cfg.Perform.EGetExecutantType eGetExecutantType = ((CPerform)(cPerform)).GetExecutant;
					if ((uint)(eGetExecutantType - (1)) <= (uint)(1))
					{
						num = 18;
						continue;
					}
					goto IL_01d4;
				}
				case 19:
					fakeBattleTurnInfo.InitPP = 100;
					goto IL_023a;
				case 11:
					list2 = list;
					num7 = num2;
					fakeBattleTurnInfo3 = fakeBattleTurnInfo2;
					TraceRt.WS((0x42199797 ^ 1245740323));
					goto IL_0375;
				case 9:
					if (fakeBattleTurnInfo.TurnType == (ETurnType)2)
					{
						goto IL_009f;
					}
					if (num5 == 0)
					{
						num = 1;
						continue;
					}
					goto IL_026b;
				case 8:
					list2 = turnList;
					num7 = num3;
					fakeBattleTurnInfo3 = fakeBattleTurnInfo;
					if (TraceRt.On)
					{
						fakeBattleTurnInfo2 = fakeBattleTurnInfo3;
						num2 = num7;
						list = list2;
						num = 11;
						continue;
					}
					goto IL_0375;
				case 16:
					if (num3 >= turnList.Count)
					{
						return;
					}
					num = 7;
					continue;
				case 5:
					if (bUseAP != fakeBattleTurnInfo.bUseAP)
					{
						num = 10;
						continue;
					}
					goto IL_023a;
				case 14:
					num6 = fakeBattleTurnInfo.AtkTeamIdx;
					goto IL_01d4;
				case 2:
					num5 += 1;
					goto IL_009f;
				case 12:
					cPerform = ((TbPerform)(((Tables)(CfgManager.tables)).TbPerform)).GetOrDefault((cfg.Perform.EPerformType)((int)fakeBattleTurnInfo.PerformType));
					if (cPerform != null)
					{
						num = 6;
						continue;
					}
					goto IL_01d4;
				case 3:
					if (num4 == num6)
					{
						num = 15;
						continue;
					}
					goto IL_015e;
				case 10:
					if (fakeBattleTurnInfo.bUseAP)
					{
						num = 19;
						continue;
					}
					goto IL_023a;
				case 18:
					num6 = fakeBattleTurnInfo.AtkTeamIdx;
					goto IL_01d4;
				case 7:
					fakeBattleTurnInfo = turnList[num3];
					bUseAP = fakeBattleTurnInfo.bUseAP;
					fakeBattleTurnInfo.bUseAP = (byte)(0) != 0;
					num6 = num4;
					num = ((fakeBattleTurnInfo.TurnType == ETurnType.Normal) ? 14 : 12);
					continue;
				case 4:
					num4 = num6;
					num5 = 0;
					goto IL_0068;
				case 13:
					num4 = -1;
					num5 = 0;
					num3 = 0;
					goto IL_0246;
				case 0:
					list[num2] = fakeBattleTurnInfo2;
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0246;
				case 15:
					if (!fakeBattleTurnInfo.bExtraUseAP)
					{
						goto IL_0068;
					}
					goto IL_015e;
				case 1:
					{
						fakeBattleTurnInfo.bUseAP = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						goto IL_026b;
					}
					IL_0246:
					num = 16;
					continue;
					IL_0068:
					num = 9;
					continue;
					IL_01d4:
					num = 3;
					continue;
					IL_026b:
					num = 2;
					continue;
					IL_009f:
					num = 5;
					continue;
					IL_015e:
					num = 4;
					continue;
					IL_0375:
					fakeBattleTurnInfo2 = fakeBattleTurnInfo3;
					num2 = num7;
					list = list2;
					num = 0;
					continue;
					IL_023a:
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((1585708205), (1298005847))));
			goto IL_00ab;
		}

		static FakeBattleScript()
		{
			jsonRootPath = ZString.Concat((string)(GameCfgPath.Key((string)("FakeSpt"))), (string)("/"));
			catchPath = ZString.Concat((string)(GameCfgPath.Key((string)("FakeSpt"))), (string)("/"));
			FakeBattleScript.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2512_default;
			__obf_state_2512_2:
				if (!MemoryPackFormatterProvider.IsRegistered<List<FakeBattleTurnInfo>>())
				{
					goto __obf_state_2512_6;
				}
				return;
			__obf_state_2512_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<int>>)(new ListFormatter<int>()));
				goto IL_0052;
			__obf_state_2512_default:
				if (!MemoryPackFormatterProvider.IsRegistered<FakeBattleScript>())
				{
					goto __obf_state_2512_9;
				}
				goto IL_00b8;
			__obf_state_2512_8:
				if (!MemoryPackFormatterProvider.IsRegistered<List<List<int>>>())
				{
					goto __obf_state_2512_3;
				}
				goto IL_00c3;
			__obf_state_2512_4:
				if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
				{
					goto __obf_state_2512_7;
				}
				goto IL_0052;
			__obf_state_2512_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<FakeBattleTurnInfo>>)(new ListFormatter<FakeBattleTurnInfo>()));
				return;
			__obf_state_2512_9:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<FakeBattleScript>)(new FakeBattleScriptFormatter()));
				goto IL_00b8;
			__obf_state_2512_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<FakeBattleScript[]>)(new ArrayFormatter<FakeBattleScript>()));
				goto IL_0083;
			__obf_state_2512_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<List<int>>>)(new ListFormatter<List<int>>()));
				goto IL_00c3;
			__obf_state_2512_5:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<FakeBattleScript[]>())
					{
						goto __obf_state_2512_1;
					}
					goto IL_0083;
				}
			IL_00b8:
				goto __obf_state_2512_5;
			IL_0083:
				goto __obf_state_2512_8;
			IL_0052:
				goto __obf_state_2512_2;
			IL_00c3:
				goto __obf_state_2512_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FakeBattleScript? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 7 : 7);
			writer.WriteObjectHeader(memberCount);
			writer.WriteValue(in value.teamList);
			writer.WriteValue(in value.LockTeamHpList);
			writer.WriteUnmanaged(in value.bPauseEnd);
			writer.WriteValue(in value.LockGraudList_Self);
			writer.WriteValue(in value.LockGraudList_Enemy);
			ListFormatter.SerializePackable(ref writer, value.turnList);
			writer.WriteUnmanaged(in value.bSkipOpening);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref FakeBattleScript? value)
		{
			int num = 24;
			List<List<int>> list = default;
			List<int> lockTeamHpList = default;
			bool flag2 = default;
			List<int> lockGraudList_Self = default;
			List<int> lockGraudList_Enemy = default;
			List<FakeBattleTurnInfo> list2 = default;
			bool flag = default;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					list = value.teamList;
					lockTeamHpList = value.LockTeamHpList;
					flag2 = value.bPauseEnd;
					lockGraudList_Self = value.LockGraudList_Self;
					lockGraudList_Enemy = value.LockGraudList_Enemy;
					list2 = value.turnList;
					flag = value.bSkipOpening;
					goto IL_0959;
				case 3:
					value.teamList = list;
					value.LockTeamHpList = lockTeamHpList;
					value.bPauseEnd = flag2;
					value.LockGraudList_Self = lockGraudList_Self;
					value.LockGraudList_Enemy = lockGraudList_Enemy;
					value.turnList = list2;
					value.bSkipOpening = flag;
					return;
				case 44:
					if (6 <= b)
					{
						num = 38;
						break;
					}
					goto IL_04c9;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref lockTeamHpList);
					if (b != 2)
					{
						num = 36;
						break;
					}
					goto IL_0392;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 3)
					{
						num = 29;
						break;
					}
					goto IL_0392;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					_ = 7;
					goto IL_0392;
				case 1:
					value.turnList = list2;
					goto IL_067c;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 3)
					{
						num = 11;
						break;
					}
					goto IL_0392;
				case 18:
					if (7 <= b)
					{
						num = 55;
						break;
					}
					return;
				case 2:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 10;
						break;
					}
					goto IL_08ea;
				case 46:
					if (2 <= b)
					{
						num = 19;
						break;
					}
					goto IL_01e9;
				case 33:
					if (3 <= b)
					{
						num = 35;
						break;
					}
					goto IL_020a;
				case 47:
					if (5 <= b)
					{
						num = 40;
						break;
					}
					goto IL_05ae;
				case 37:
					ListFormatter.DeserializePackable(ref reader, ref list2);
					if (b != 6)
					{
						num = 5;
						break;
					}
					goto IL_0392;
				case 10:
					value.teamList = list;
					goto IL_08ea;
				case 41:
					value.LockGraudList_Self = lockGraudList_Self;
					goto IL_0580;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 7)
					{
					}
					goto IL_0392;
				case 39:
					value.teamList = list;
					goto IL_0233;
				case 50:
					num = ((b > b2) ? 8 : 30);
					break;
				case 9:
					if (6 <= b)
					{
						num = 1;
						break;
					}
					goto IL_067c;
				case 17:
					if (4 <= b)
					{
						num = 43;
						break;
					}
					goto IL_03ab;
				case 34:
					if (4 <= b)
					{
						num = 41;
						break;
					}
					goto IL_0580;
				case 55:
					value.bSkipOpening = flag;
					return;
				case 48:
					if (2 <= b)
					{
						num = 13;
						break;
					}
					goto IL_08c8;
				case 51:
					b2 = (byte)num2;
					num = ((b == b2) ? 28 : 50);
					break;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref lockGraudList_Enemy);
					if (b != 5)
					{
						num = 25;
						break;
					}
					goto IL_0392;
				case 32:
					if (5 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0170;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref lockGraudList_Self);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 0;
						break;
					}
					goto IL_0392;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref lockGraudList_Self);
					if (b != 4)
					{
						num = 15;
						break;
					}
					goto IL_0392;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 4;
						break;
					}
					goto IL_0392;
				case 54:
					value = null;
					return;
				case 20:
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<List<int>>>();
					lockTeamHpList = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					lockGraudList_Self = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					lockGraudList_Enemy = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					list2 = ListFormatter.DeserializePackable<FakeBattleTurnInfo>(ref reader);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					goto IL_050d;
				case 30:
					num = ((value != null) ? 12 : 22);
					break;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != (1))
					{
						num = 7;
						break;
					}
					goto IL_0392;
				case 27:
					if (7 <= b)
					{
						num = 23;
						break;
					}
					return;
				case 45:
					if ((1) <= b)
					{
						num = 39;
						break;
					}
					goto IL_0233;
				case 35:
					value.bPauseEnd = flag2;
					goto IL_020a;
				case 52:
					value.LockGraudList_Enemy = lockGraudList_Enemy;
					goto IL_0170;
				case 6:
					value.bPauseEnd = flag2;
					goto IL_01c5;
				case 26:
					if (value == null)
					{
						goto IL_050d;
					}
					goto IL_08d4;
				case 31:
					list = value.teamList;
					lockTeamHpList = value.LockTeamHpList;
					flag2 = value.bPauseEnd;
					lockGraudList_Self = value.LockGraudList_Self;
					lockGraudList_Enemy = value.LockGraudList_Enemy;
					list2 = value.turnList;
					flag = value.bSkipOpening;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref lockTeamHpList);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref lockGraudList_Self);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref lockGraudList_Enemy);
					ListFormatter.DeserializePackable(ref reader, ref list2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					goto IL_08d4;
				case 22:
					list = null;
					lockTeamHpList = null;
					flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					lockGraudList_Self = null;
					lockGraudList_Enemy = null;
					list2 = null;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_0959;
				case 38:
					value.turnList = list2;
					goto IL_04c9;
				case 49:
					if (3 <= b)
					{
						num = 6;
						break;
					}
					goto IL_01c5;
				case 42:
					value = new FakeBattleScript();
					num = ((!MemoryPackSerializer.release) ? 2 : 45);
					break;
				case 43:
					value.LockGraudList_Self = lockGraudList_Self;
					goto IL_03ab;
				case 40:
					value.LockGraudList_Enemy = lockGraudList_Enemy;
					goto IL_05ae;
				case 28:
					num = ((value == null) ? 20 : 31);
					break;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref lockTeamHpList);
					if (b != 2)
					{
						num = 53;
						break;
					}
					goto IL_0392;
				case 8:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(FakeBattleScript)), ((b2)), ((b)));
					return;
				case 25:
					ListFormatter.DeserializePackable(ref reader, ref list2);
					if (b != 6)
					{
						num = 14;
						break;
					}
					goto IL_0392;
				case 13:
					value.LockTeamHpList = lockTeamHpList;
					goto IL_08c8;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 54;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 51;
					break;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref lockGraudList_Enemy);
					if (b != 5)
					{
						num = 37;
						break;
					}
					goto IL_0392;
				case 19:
					value.LockTeamHpList = lockTeamHpList;
					goto IL_01e9;
				case 23:
					{
						value.bSkipOpening = flag;
						return;
					}
					IL_0233:
					num = 48;
					break;
					IL_0580:
					num = 32;
					break;
					IL_08d4:
					num = 3;
					break;
					IL_01c5:
					num = 34;
					break;
					IL_05ae:
					num = 9;
					break;
					IL_0959:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 16 : 21);
						break;
					}
					goto IL_0392;
					IL_020a:
					num = 17;
					break;
					IL_050d:
					num = 42;
					break;
					IL_01e9:
					num = 49;
					break;
					IL_0392:
					num = 26;
					break;
					IL_0170:
					num = 44;
					break;
					IL_08ea:
					num = 46;
					break;
					IL_04c9:
					num = 27;
					break;
					IL_08c8:
					num = 33;
					break;
					IL_03ab:
					num = 47;
					break;
					IL_067c:
					num = 18;
					break;
				}
			}
		}
	}
}
