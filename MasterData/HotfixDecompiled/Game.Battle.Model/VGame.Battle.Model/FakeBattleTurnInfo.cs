namespace VGame.Battle.Model
{
	[MemoryPackable(GenerateType.Object)]
	public struct FakeBattleTurnInfo : IMemoryPackable<FakeBattleTurnInfo>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class FakeBattleTurnInfoFormatter : MemoryPackFormatter<FakeBattleTurnInfo>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FakeBattleTurnInfo value)
			{
				FakeBattleTurnInfo.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref FakeBattleTurnInfo value)
			{
				FakeBattleTurnInfo.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("tt")]
		[MemoryPackOrder(0)]
		public ETurnType TurnType;

		[fsSerializeAs("ati")]
		[MemoryPackOrder(1)]
		public int AtkTeamIdx;

		[fsSerializeAs("paci")]
		[MemoryPackOrder(2)]
		public int performAtkerConfID;

		[fsSerializeAs("ci")]
		[MemoryPackOrder(3)]
		public int comboID;

		[fsSerializeAs("bps")]
		[MemoryPackOrder(4)]
		public bool bPerformSkill;

		[fsSerializeAs("pasid")]
		[MemoryPackOrder(5)]
		public int performPSkillID;

		[fsSerializeAs("pt")]
		[MemoryPackOrder(6)]
		public cfg.Perform.EPerformType PerformType;

		[fsSerializeAs("paai")]
		[MemoryPackOrder(7)]
		public Vector2_Int performAtkActionID;

		[fsSerializeAs("pdai")]
		[MemoryPackOrder(8)]
		public Vector2_Int performDefActionID;

		[fsSerializeAs("bid")]
		[MemoryPackOrder(9)]
		public bool bIgnoreDef;

		[fsSerializeAs("bc")]
		[MemoryPackOrder(10)]
		public bool bCrush;

		[fsSerializeAs("bh")]
		[MemoryPackOrder(11)]
		public bool bHit;

		[fsSerializeAs("bre")]
		[MemoryPackOrder(12)]
		public bool bRoundEnd;

		[fsSerializeAs("bse")]
		[MemoryPackOrder(13)]
		public bool bStartEarly;

		[fsSerializeAs("sf")]
		[MemoryPackOrder(14)]
		public int StartFrame;

		[fsSerializeAs("beua")]
		[MemoryPackOrder(15)]
		public bool bExtraUseAP;

		[fsSerializeAs("bhl")]
		[MemoryPackOrder(16)]
		public List<FakeBeHitInfo> beHitList;

		[fsSerializeAs("ipp")]
		[MemoryPackOrder(17)]
		public int InitPP;

		[fsSerializeAs("bua")]
		[MemoryPackOrder(18)]
		public bool bUseAP;

		[fsSerializeAs("brc")]
		[MemoryPackOrder(19)]
		public bool bRoundEndChange;

		[fsSerializeAs("rec")]
		[MemoryPackOrder(20)]
		public int RoundEndChangeConfID;

		[fsSerializeAs("t0ad")]
		[MemoryPackOrder(21)]
		public int Team0APDelta;

		[fsSerializeAs("t1ad")]
		[MemoryPackOrder(22)]
		public int Team1APDelta;

		[fsSerializeAs("emn")]
		[MemoryPackOrder(23)]
		public int extraMana;

		[fsSerializeAs("bGd")]
		[MemoryPackOrder(24)]
		public bool bGuide;

		[fsSerializeAs("gd")]
		[MemoryPackOrder(25)]
		public BattleGuide guide;

		[fsSerializeAs("bGdTE")]
		[MemoryPackOrder(26)]
		public bool bGuideTeamEditor;

		[fsSerializeAs("gdTE")]
		[MemoryPackOrder(27)]
		public BattleGuide guideTeamEditor;

		[fsSerializeAs("mmi")]
		[MemoryPackOrder(28)]
		public List<int> MainMemberID;

		[fsSerializeAs("breakPoint")]
		[MemoryPackOrder(29)]
		public bool breakPoint;

		[fsSerializeAs("fakeAPTeam0")]
		[MemoryPackOrder(30)]
		public Vector2_Int fakeAPTeam0;

		[fsSerializeAs("fakeAPTeam1")]
		[MemoryPackOrder(31)]
		public Vector2_Int fakeAPTeam1;

		[fsSerializeAs("enmi")]
		[MemoryPackOrder(32)]
		public int exitNextConfID;

		[fsSerializeAs("bfeb")]
		[MemoryPackOrder(33)]
		public bool bForceExitBattle;

		[fsSerializeAs("febr")]
		[MemoryPackOrder(34)]
		public cfg.DungeonConf.EBattleResultType ForceExitBattleResult;

		public void Init()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0188;
			IL_0188:
			num = 0;
			goto IL_000b;
			IL_000b:
			List<FakeBeHitInfo> list = default;
			FakeBeHitInfo fakeBeHitInfo = default;
			FakeBeHitInfo fakeBeHitInfo2 = default;
			while (true)
			{
				List<FakeBeHitInfo> list2;
				FakeBeHitInfo fakeBeHitInfo3;
				switch (num)
				{
				case 3:
					list2 = list;
					fakeBeHitInfo3 = fakeBeHitInfo;
					TraceRt.WS((426441944));
					goto IL_01a0;
				case 0:
					TurnType = (ETurnType)(0);
					AtkTeamIdx = ExprUtility.Multiply((-1691519837), (0));
					performAtkerConfID = 0;
					comboID = 0;
					PerformType = (cfg.Perform.EPerformType)(0);
					performAtkActionID = Vector2_Int.zero;
					performDefActionID = Vector2_Int.zero;
					bIgnoreDef = (byte)(0) != 0;
					bRoundEnd = (byte)(0) != 0;
					beHitList = new List<FakeBeHitInfo>();
					fakeBeHitInfo2.beHitType = (EFakeBeHitType)(0);
					fakeBeHitInfo2.bSetDodgeDir = (byte)(0) != 0;
					fakeBeHitInfo2.dodgeType = (cfg.skill.EDodgeType)(1);
					fakeBeHitInfo2.changeDefID = ExprUtility.Multiply((-1691519837), (0));
					fakeBeHitInfo2.changeDefTargetID = 0;
					fakeBeHitInfo2.extraPP = 0;
					list2 = beHitList;
					fakeBeHitInfo3 = fakeBeHitInfo2;
					if (TraceRt.On)
					{
						fakeBeHitInfo = fakeBeHitInfo3;
						list = list2;
						num = 3;
						continue;
					}
					goto IL_01a0;
				case 2:
					{
						list.Add(fakeBeHitInfo);
						bStartEarly = (byte)(0) != 0;
						StartFrame = -1;
						bUseAP = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						bRoundEndChange = (byte)(0) != 0;
						RoundEndChangeConfID = 0;
						InitPP = ExprUtility.Add((-2060908889), (2060908989));
						Team0APDelta = 0;
						Team1APDelta = 0;
						bPerformSkill = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						exitNextConfID = ExprUtility.Multiply((-1691519837), (0));
						bForceExitBattle = (byte)(0) != 0;
						ForceExitBattleResult = (cfg.DungeonConf.EBattleResultType)ExprUtility.Multiply((-1691519837), (0));
						return;
					}
					IL_01a0:
					fakeBeHitInfo = fakeBeHitInfo3;
					list = list2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((307261938));
			goto IL_0188;
		}

		public static bool IsAttackSame(FakeBattleTurnInfo lhs, FakeBattleTurnInfo rhs)
		{
			int num = 10;
			while (true)
			{
				switch (num)
				{
				case 15:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					if (lhs.AtkTeamIdx == rhs.AtkTeamIdx)
					{
						num = 2;
						break;
					}
					goto IL_004e;
				case 14:
					if (lhs.PerformType == rhs.PerformType)
					{
						num = 11;
						break;
					}
					goto IL_011a;
				default:
					num = ((lhs.TurnType == rhs.TurnType) ? 3 : 13);
					break;
				case 4:
					return (byte)(0) != 0;
				case 11:
					return (lhs.performAtkActionID) == (rhs.performAtkActionID);
				case 7:
					return lhs.bPerformSkill == rhs.bPerformSkill;
				case 5:
					if (lhs.performAtkerConfID == rhs.performAtkerConfID)
					{
						num = 14;
						break;
					}
					goto IL_011a;
				case 8:
					num = ((!lhs.bPerformSkill) ? 6 : 9);
					break;
				case 3:
					num = ((lhs.TurnType == ETurnType.Normal) ? 1 : 8);
					break;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return lhs.comboID == rhs.comboID;
				case 1:
					num = ((lhs.AtkTeamIdx != rhs.AtkTeamIdx) ? 4 : 0);
					break;
				case 6:
					if (lhs.AtkTeamIdx == rhs.AtkTeamIdx)
					{
						num = 5;
						break;
					}
					goto IL_011a;
				case 2:
					if (lhs.performAtkerConfID == rhs.performAtkerConfID)
					{
						num = 7;
						break;
					}
					goto IL_004e;
				case 12:
					{
						return (byte)(0) != 0;
					}
					IL_004e:
					num = 15;
					break;
					IL_011a:
					num = 12;
					break;
				}
			}
		}

		public static bool operator ==(FakeBattleTurnInfo lhs, FakeBattleTurnInfo rhs)
		{
			int num = 7;
			while (true)
			{
				switch (num)
				{
				case 0:
					if ((lhs.performDefActionID) == (rhs.performDefActionID))
					{
						num = 15;
						break;
					}
					goto IL_0291;
				case 4:
					return lhs.bRoundEnd == rhs.bRoundEnd;
				case 15:
					if (lhs.bIgnoreDef == rhs.bIgnoreDef)
					{
						num = 9;
						break;
					}
					goto IL_0291;
				case 10:
					return (byte)(0) != 0;
				case 1:
					if ((lhs.performAtkActionID) == (rhs.performAtkActionID))
					{
						num = 0;
						break;
					}
					goto IL_0291;
				case 6:
					if (lhs.PerformType == rhs.PerformType)
					{
						num = 1;
						break;
					}
					goto IL_0291;
				case 19:
					return (byte)(0) != 0;
				case 11:
					num = ((!lhs.bPerformSkill) ? 17 : 12);
					break;
				case 5:
					num = ((lhs.TurnType == ETurnType.Normal) ? 13 : 11);
					break;
				case 12:
					if (lhs.AtkTeamIdx == rhs.AtkTeamIdx)
					{
						num = 14;
						break;
					}
					goto IL_0213;
				default:
					num = ((lhs.TurnType != rhs.TurnType) ? 2 : 5);
					break;
				case 8:
					if (lhs.bPerformSkill == rhs.bPerformSkill)
					{
						num = 4;
						break;
					}
					goto IL_0213;
				case 17:
					if (lhs.AtkTeamIdx == rhs.AtkTeamIdx)
					{
						num = 16;
						break;
					}
					goto IL_0291;
				case 9:
					return lhs.bRoundEnd == rhs.bRoundEnd;
				case 13:
					num = ((lhs.AtkTeamIdx == rhs.AtkTeamIdx) ? 3 : 19);
					break;
				case 16:
					if (lhs.performAtkerConfID == rhs.performAtkerConfID)
					{
						num = 6;
						break;
					}
					goto IL_0291;
				case 14:
					if (lhs.performAtkerConfID == rhs.performAtkerConfID)
					{
						num = 8;
						break;
					}
					goto IL_0213;
				case 3:
					return lhs.comboID == rhs.comboID;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 18:
					{
						return (byte)(0) != 0;
					}
					IL_0291:
					num = 18;
					break;
					IL_0213:
					num = 10;
					break;
				}
			}
		}

		public static bool operator !=(FakeBattleTurnInfo lhs, FakeBattleTurnInfo rhs)
		{
			int num = 14;
			while (true)
			{
				switch (num)
				{
				case 5:
					if ((lhs.performAtkActionID) == (rhs.performAtkActionID))
					{
						num = 3;
						break;
					}
					goto IL_0128;
				case 10:
					if (lhs.performAtkerConfID == rhs.performAtkerConfID)
					{
						num = 8;
						break;
					}
					goto IL_0128;
				case 13:
					if (lhs.performAtkerConfID == rhs.performAtkerConfID)
					{
						num = 12;
						break;
					}
					goto IL_0106;
				case 0:
					if (lhs.AtkTeamIdx == rhs.AtkTeamIdx)
					{
						num = 10;
						break;
					}
					goto IL_0128;
				case 2:
					num = ((!lhs.bPerformSkill) ? 0 : 7);
					break;
				case 11:
					return (byte)(1) != 0;
				case 15:
					num = ((lhs.AtkTeamIdx == rhs.AtkTeamIdx) ? 18 : 1);
					break;
				case 4:
					return (byte)(1) != 0;
				case 7:
					if (lhs.AtkTeamIdx == rhs.AtkTeamIdx)
					{
						num = 13;
						break;
					}
					goto IL_0106;
				case 18:
					return ((lhs.comboID == rhs.comboID) ? 1 : 0) == 0;
				case 12:
					if (lhs.bPerformSkill == rhs.bPerformSkill)
					{
						num = 9;
						break;
					}
					goto IL_0106;
				case 3:
					if ((lhs.performDefActionID) == (rhs.performDefActionID))
					{
						num = 17;
						break;
					}
					goto IL_0128;
				default:
					num = ((lhs.TurnType == rhs.TurnType) ? 6 : 11);
					break;
				case 6:
					num = ((lhs.TurnType == ETurnType.Normal) ? 15 : 2);
					break;
				case 1:
					return (byte)(1) != 0;
				case 17:
					if (lhs.bIgnoreDef == rhs.bIgnoreDef)
					{
						num = 19;
						break;
					}
					goto IL_0128;
				case 8:
					if (lhs.PerformType == rhs.PerformType)
					{
						num = 5;
						break;
					}
					goto IL_0128;
				case 19:
					return ((lhs.bRoundEnd == rhs.bRoundEnd) ? 1 : 0) == 0;
				case 9:
					return ((lhs.bRoundEnd == rhs.bRoundEnd) ? 1 : 0) == 0;
				case 16:
					{
						return (byte)(1) != 0;
					}
					IL_0106:
					num = 4;
					break;
					IL_0128:
					num = 16;
					break;
				}
			}
		}

		static FakeBattleTurnInfo()
		{
			FakeBattleTurnInfo.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2514_default;
			__obf_state_2514_5:
				if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
				{
					goto __obf_state_2514_2;
				}
				goto IL_01c1;
			__obf_state_2514_8:
				if (!MemoryPackFormatterProvider.IsRegistered<List<FakeBeHitInfo>>())
				{
					goto __obf_state_2514_1;
				}
				goto IL_0049;
			__obf_state_2514_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<FakeBattleTurnInfo>)(new FakeBattleTurnInfoFormatter()));
				goto IL_0145;
			__obf_state_2514_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<int>>)(new ListFormatter<int>()));
				goto IL_01c1;
			__obf_state_2514_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<FakeBattleTurnInfo[]>)(new ArrayFormatter<FakeBattleTurnInfo>()));
				goto IL_006a;
			__obf_state_2514_13:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.Perform.EPerformType>)(new UnmanagedFormatter<cfg.Perform.EPerformType>()));
				goto IL_007a;
			__obf_state_2514_9:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.Perform.EPerformType>())
				{
					goto __obf_state_2514_13;
				}
				goto IL_007a;
			__obf_state_2514_11:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.DungeonConf.EBattleResultType>)(new UnmanagedFormatter<cfg.DungeonConf.EBattleResultType>()));
				return;
			__obf_state_2514_default:
				if (!MemoryPackFormatterProvider.IsRegistered<FakeBattleTurnInfo>())
				{
					goto __obf_state_2514_0;
				}
				goto IL_0145;
			__obf_state_2514_10:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.DungeonConf.EBattleResultType>())
				{
					goto __obf_state_2514_11;
				}
				return;
			__obf_state_2514_12:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ETurnType>)(new UnmanagedFormatter<ETurnType>()));
				goto IL_01b6;
			__obf_state_2514_6:
				if (!MemoryPackFormatterProvider.IsRegistered<ETurnType>())
				{
					goto __obf_state_2514_12;
				}
				goto IL_01b6;
			__obf_state_2514_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<FakeBeHitInfo>>)(new ListFormatter<FakeBeHitInfo>()));
				goto IL_0049;
			__obf_state_2514_4:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<FakeBattleTurnInfo[]>())
					{
						goto __obf_state_2514_7;
					}
					goto IL_006a;
				}
			IL_0145:
				goto __obf_state_2514_4;
			IL_01b6:
				goto __obf_state_2514_9;
			IL_01c1:
				goto __obf_state_2514_10;
			IL_0049:
				goto __obf_state_2514_5;
			IL_007a:
				goto __obf_state_2514_8;
			IL_006a:
				goto __obf_state_2514_6;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FakeBattleTurnInfo value) where TBufferWriter : class, IBufferWriter<byte>
		{
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (35) : (35));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.TurnType, in value.AtkTeamIdx, in value.performAtkerConfID, in value.comboID, in value.bPerformSkill, in value.performPSkillID, in value.PerformType, in value.performAtkActionID, in value.performDefActionID, in value.bIgnoreDef, in value.bCrush, in value.bHit, in value.bRoundEnd, in value.bStartEarly, in value.StartFrame);
			writer.WriteUnmanaged(in value.bExtraUseAP);
			ListFormatter.SerializePackable(ref writer, value.beHitList);
			writer.WriteUnmanaged(in value.InitPP, in value.bUseAP, in value.bRoundEndChange, in value.RoundEndChangeConfID, in value.Team0APDelta, in value.Team1APDelta, in value.extraMana, in value.bGuide);
			writer.WritePackable(in value.guide);
			writer.WriteUnmanaged(in value.bGuideTeamEditor);
			writer.WritePackable(in value.guideTeamEditor);
			writer.WriteValue(in value.MainMemberID);
			writer.WriteUnmanaged(in value.breakPoint, in value.fakeAPTeam0, in value.fakeAPTeam1, in value.exitNextConfID, in value.bForceExitBattle, in value.ForceExitBattleResult);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref FakeBattleTurnInfo value)
		{
			int num = 65;
			int startFrame = default;
			byte b = default;
			int team1APDelta = default;
			bool flag2 = default;
			int num5 = default;
			int team0APDelta = default;
			bool flag8 = default;
			Vector2_Int vector2_Int = default;
			bool flag = default;
			int atkTeamIdx = default;
			List<FakeBeHitInfo> list = default;
			int num3 = default;
			int roundEndChangeConfID = default;
			ETurnType turnType = default;
			int num2 = default;
			bool flag9 = default;
			int num8 = default;
			cfg.Perform.EPerformType performType = default;
			Vector2_Int vector2_Int2 = default;
			Vector2_Int vector2_Int3 = default;
			bool flag3 = default;
			bool flag6 = default;
			bool flag10 = default;
			bool flag11 = default;
			int initPP = default;
			bool flag7 = default;
			int num4 = default;
			bool flag5 = default;
			BattleGuide battleGuide = default;
			bool flag13 = default;
			BattleGuide battleGuide2 = default;
			List<int> mainMemberID = default;
			bool flag4 = default;
			Vector2_Int vector2_Int4 = default;
			bool flag12 = default;
			cfg.DungeonConf.EBattleResultType forceExitBattleResult = default;
			byte b2 = default;
			int num6 = default;
			while (true)
			{
				int num7;
				switch (num)
				{
				case 97:
					value.StartFrame = startFrame;
					goto IL_0aee;
				case 154:
					if (26 <= b)
					{
						num = 40;
						break;
					}
					goto IL_181a;
				case 203:
					value.Team1APDelta = team1APDelta;
					goto IL_1dd1;
				case 208:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 10)
					{
						num = 71;
						break;
					}
					goto IL_17d4;
				case 87:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num5);
					if (b != 4)
					{
						num = 29;
						break;
					}
					goto IL_17d4;
				case 98:
					if (22 <= b)
					{
						num = 62;
						break;
					}
					goto IL_1032;
				case 201:
					if (10 <= b)
					{
						num = 151;
						break;
					}
					goto IL_1f37;
				case 170:
					value.comboID = num5;
					goto IL_1ec0;
				case 62:
					value.Team0APDelta = team0APDelta;
					goto IL_1032;
				case 100:
					if (2 <= b)
					{
						num = 140;
						break;
					}
					goto IL_0411;
				case 183:
					if (ExprUtility.Add((-1712765078), (1712765111)) <= b)
					{
						num = 149;
						break;
					}
					goto IL_13cd;
				case 71:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag8);
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 54;
						break;
					}
					goto IL_17d4;
				case 197:
					value.fakeAPTeam0 = vector2_Int;
					goto IL_108f;
				case 19:
					if (ExprUtility.Xor((597055633), (597055631)) <= b)
					{
						num = 39;
						break;
					}
					goto IL_1c9e;
				case 210:
					if (ExprUtility.Add((-225272162), (225272183)) <= b)
					{
						num = 7;
						break;
					}
					goto IL_0f64;
				case 204:
					value.Team0APDelta = team0APDelta;
					goto IL_0636;
				case 70:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector2_Int>(out vector2_Int);
					if (b != 31)
					{
						num = 143;
						break;
					}
					goto IL_17d4;
				case 185:
					if (ExprUtility.Xor((2145438344), (2145438343)) <= b)
					{
						num = 88;
						break;
					}
					goto IL_230b;
				case 102:
					value.bRoundEndChange = flag;
					goto IL_10ca;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out atkTeamIdx);
					if (b != 2)
					{
						num = 12;
						break;
					}
					goto IL_17d4;
				case 180:
					value.beHitList = list;
					goto IL_14f4;
				case 190:
					if (31 <= b)
					{
						num = 200;
						break;
					}
					goto IL_1a41;
				case 199:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 33)
					{
						num = 44;
						break;
					}
					goto IL_17d4;
				case 56:
					value.RoundEndChangeConfID = roundEndChangeConfID;
					goto IL_1ad0;
				case 7:
					value.RoundEndChangeConfID = roundEndChangeConfID;
					goto IL_0f64;
				case 86:
					turnType = (ETurnType)(0);
					atkTeamIdx = ExprUtility.Multiply((-1691519837), (0));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num5 = 0;
					flag9 = (byte)(0) != 0;
					num8 = 0;
					performType = (cfg.Perform.EPerformType)(0);
					vector2_Int2 = default;
					vector2_Int3 = default;
					flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag8 = (byte)(0) != 0;
					flag3 = (byte)(0) != 0;
					flag6 = (byte)(0) != 0;
					flag10 = (byte)(0) != 0;
					startFrame = 0;
					flag11 = (byte)(0) != 0;
					list = null;
					initPP = 0;
					flag7 = (byte)(0) != 0;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					roundEndChangeConfID = ExprUtility.Multiply((-1691519837), (0));
					team0APDelta = 0;
					team1APDelta = ExprUtility.Multiply((-1691519837), (0));
					num4 = 0;
					flag5 = (byte)(0) != 0;
					battleGuide = null;
					flag13 = (byte)(0) != 0;
					battleGuide2 = null;
					mainMemberID = null;
					flag4 = (byte)(0) != 0;
					vector2_Int = default;
					vector2_Int4 = default;
					num3 = 0;
					flag12 = (byte)(0) != 0;
					forceExitBattleResult = (cfg.DungeonConf.EBattleResultType)(0);
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 1 : 138);
						break;
					}
					goto IL_17d4;
				case 129:
					value.bRoundEnd = flag6;
					goto IL_1ac4;
				case 141:
					if ((0x663CB294 ^ 1715253903) <= b)
					{
						num = 193;
						break;
					}
					goto IL_1c4f;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num8);
					if (b != 6)
					{
						num = 186;
						break;
					}
					goto IL_17d4;
				case 119:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.DungeonConf.EBattleResultType>(out forceExitBattleResult);
					if (b != 35)
					{
					}
					goto IL_17d4;
				case 169:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag12);
					if (b != 34)
					{
						num = 103;
						break;
					}
					goto IL_17d4;
				case 191:
					value.PerformType = performType;
					goto IL_13f6;
				case 218:
					if (ExprUtility.Multiply((-1468429859), (1466438143)) <= b)
					{
						num = 148;
						break;
					}
					return;
				case 136:
					if (5 <= b)
					{
						num = 91;
						break;
					}
					goto IL_2333;
				case 173:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag5);
					if (b != (25))
					{
						num = 72;
						break;
					}
					goto IL_17d4;
				case 174:
					value.AtkTeamIdx = atkTeamIdx;
					goto IL_20f2;
				case 202:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 83;
						break;
					}
					goto IL_22e3;
				case 162:
					if (28 <= b)
					{
						num = 80;
						break;
					}
					goto IL_22ef;
				case 51:
					value.bExtraUseAP = flag11;
					goto IL_1cc9;
				case 82:
					if (32 <= b)
					{
						num = 132;
						break;
					}
					goto IL_1e1e;
				case 47:
					value.guideTeamEditor = battleGuide2;
					goto IL_1f05;
				case 121:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag8);
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 144;
						break;
					}
					goto IL_17d4;
				case 213:
					if (ExprUtility.Xor((597055633), (597055631)) <= b)
					{
						num = 217;
						break;
					}
					goto IL_0bba;
				case 122:
					if (5 <= b)
					{
						num = 68;
						break;
					}
					goto IL_0fe0;
				case 146:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector2_Int>(out vector2_Int4);
					if (b != 32)
					{
						num = 199;
						break;
					}
					goto IL_17d4;
				case 152:
					if (26 <= b)
					{
						num = 49;
						break;
					}
					goto IL_0ca7;
				case 140:
					value.AtkTeamIdx = atkTeamIdx;
					goto IL_0411;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = ((!MemoryPackSerializer.release) ? 205 : 188);
					}
					else
					{
						num = 13;
					}
					break;
				case 138:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ETurnType>(out turnType);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 130;
						break;
					}
					goto IL_17d4;
				case 30:
					value.MainMemberID = mainMemberID;
					goto IL_1d9d;
				case 144:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					if (b != (12))
					{
						num = 75;
						break;
					}
					goto IL_17d4;
				case 3:
					if ((24) <= b)
					{
						num = 90;
						break;
					}
					goto IL_1c86;
				case 27:
					if (21 <= b)
					{
						num = 56;
						break;
					}
					goto IL_1ad0;
				case 205:
					num7 = 35;
					goto IL_236e;
				case 192:
					ListFormatter.DeserializePackable(ref reader, ref list);
					if (b != 17)
					{
						num = 178;
						break;
					}
					goto IL_17d4;
				case 68:
					value.bPerformSkill = flag9;
					goto IL_0fe0;
				case 117:
					value.ForceExitBattleResult = forceExitBattleResult;
					return;
				case 179:
					value.bRoundEndChange = flag;
					goto IL_1321;
				case 124:
					if (20 <= b)
					{
						num = 179;
						break;
					}
					goto IL_1321;
				case 177:
					if (35 <= b)
					{
						num = 117;
						break;
					}
					return;
				case 58:
					value.bCrush = flag8;
					goto IL_1af5;
				case 33:
					value.bRoundEnd = flag6;
					goto IL_0a18;
				case 161:
					value.bHit = flag3;
					goto IL_2362;
				case 67:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 3)
					{
						num = 113;
						break;
					}
					goto IL_17d4;
				case 37:
					if (23 <= b)
					{
						num = 109;
						break;
					}
					goto IL_132d;
				case 134:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(FakeBattleTurnInfo)), ((b2)), ((b)));
					return;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					if (b != (12))
					{
						num = 61;
						break;
					}
					goto IL_17d4;
				case 0:
					value.TurnType = turnType;
					goto IL_12fc;
				case 73:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Perform.EPerformType>(out performType);
					if (b != 7)
					{
						num = 167;
						break;
					}
					goto IL_17d4;
				case 130:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out atkTeamIdx);
					if (b != 2)
					{
						num = 67;
						break;
					}
					goto IL_17d4;
				case 69:
					value.bIgnoreDef = flag2;
					goto IL_0e9a;
				case 114:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag11);
					if (b != 16)
					{
						num = 192;
						break;
					}
					goto IL_17d4;
				case 166:
					if (9 <= b)
					{
						num = 89;
						break;
					}
					goto IL_1e06;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ETurnType>(out turnType);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 46;
						break;
					}
					goto IL_17d4;
				case 157:
					if (22 <= b)
					{
						num = 204;
						break;
					}
					goto IL_0636;
				case 95:
					if ((0x663CB294 ^ 1715253903) <= b)
					{
						num = 139;
						break;
					}
					goto IL_109b;
				case 184:
					if (19 <= b)
					{
						num = 41;
						break;
					}
					goto IL_0488;
				case 139:
					value.bGuideTeamEditor = flag13;
					goto IL_109b;
				case 187:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out initPP);
					if (b != 18)
					{
						num = 212;
						break;
					}
					goto IL_17d4;
				case 182:
					if (31 <= b)
					{
						num = 197;
						break;
					}
					goto IL_108f;
				case 113:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num5);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 10;
						break;
					}
					goto IL_17d4;
				case 92:
					if (2 <= b)
					{
						num = 174;
						break;
					}
					goto IL_20f2;
				case 93:
					value = default;
					num = ((!MemoryPackSerializer.release) ? 195 : 171);
					break;
				case 132:
					value.fakeAPTeam1 = vector2_Int4;
					goto IL_1e1e;
				case 78:
					if (17 <= b)
					{
						num = 180;
						break;
					}
					goto IL_14f4;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector2_Int>(out vector2_Int3);
					if (b != 9)
					{
						num = 208;
						break;
					}
					goto IL_17d4;
				case 66:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag4);
					if (b != (0x23965891 ^ 597055631))
					{
						num = 168;
						break;
					}
					goto IL_17d4;
				case 116:
					value.comboID = num5;
					goto IL_0560;
				case 2:
					if (32 <= b)
					{
						num = 207;
						break;
					}
					goto IL_146c;
				case 41:
					value.bUseAP = flag7;
					goto IL_0488;
				case 55:
					if (34 <= b)
					{
						num = 176;
						break;
					}
					goto IL_2283;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out roundEndChangeConfID);
					if (b != 21)
					{
						num = 150;
						break;
					}
					goto IL_17d4;
				case 153:
					if (4 <= b)
					{
						num = 116;
						break;
					}
					goto IL_0560;
				case 101:
					if ((24) <= b)
					{
						num = 115;
						break;
					}
					goto IL_20e6;
				case 40:
					value.guide = battleGuide;
					goto IL_181a;
				case 6:
					value.performAtkerConfID = num2;
					goto IL_1ab8;
				case 76:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag13);
					if (b != (0x663CB294 ^ 1715253903))
					{
						num = 155;
						break;
					}
					goto IL_17d4;
				case 181:
					value.TurnType = turnType;
					goto IL_142f;
				case 22:
					value.bForceExitBattle = flag12;
					goto IL_1061;
				case 215:
					if (16 <= b)
					{
						num = 51;
						break;
					}
					goto IL_1cc9;
				case 28:
					value.performPSkillID = num8;
					goto IL_21fb;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag12);
					if (b != 34)
					{
						num = 119;
						break;
					}
					goto IL_17d4;
				case 127:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag11);
					if (b != 16)
					{
						num = 59;
						break;
					}
					goto IL_17d4;
				case 61:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag6);
					if (b != 13)
					{
						num = 57;
						break;
					}
					goto IL_17d4;
				case 15:
					if (3 <= b)
					{
						num = 6;
						break;
					}
					goto IL_1ab8;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num4);
					if (b != (24))
					{
						num = 209;
						break;
					}
					goto IL_17d4;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag9);
					if (b != 5)
					{
						num = 36;
						break;
					}
					goto IL_17d4;
				case 164:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector2_Int>(out vector2_Int2);
					if (b != 8)
					{
						num = 85;
						break;
					}
					goto IL_17d4;
				case 106:
					if (13 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0a18;
				case 207:
					value.fakeAPTeam1 = vector2_Int4;
					goto IL_146c;
				case 193:
					value.bGuideTeamEditor = flag13;
					goto IL_1c4f;
				case 131:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 58;
						break;
					}
					goto IL_1af5;
				case 160:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 161;
						break;
					}
					goto IL_2362;
				case 214:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref battleGuide2);
					if (b != 28)
					{
						num = 96;
						break;
					}
					goto IL_17d4;
				case 149:
					value.exitNextConfID = num3;
					goto IL_13cd;
				case 148:
					value.ForceExitBattleResult = forceExitBattleResult;
					return;
				case 74:
					value.PerformType = performType;
					goto IL_13c1;
				case 200:
					value.fakeAPTeam0 = vector2_Int;
					goto IL_1a41;
				case 189:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out startFrame);
					if (b != ExprUtility.Xor((2145438344), (2145438343)))
					{
						num = 127;
						break;
					}
					goto IL_17d4;
				case 178:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out initPP);
					if (b != 18)
					{
						num = 8;
						break;
					}
					goto IL_17d4;
				case 115:
					value.extraMana = num4;
					goto IL_20e6;
				case 103:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.DungeonConf.EBattleResultType>(out forceExitBattleResult);
					_ = 35;
					goto IL_17d4;
				case 89:
					value.performDefActionID = vector2_Int3;
					goto IL_1e06;
				case 147:
					if (7 <= b)
					{
						num = 74;
						break;
					}
					goto IL_13c1;
				case 105:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num8);
					if (b != 6)
					{
						num = 73;
						break;
					}
					goto IL_17d4;
				case 75:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag6);
					if (b != 13)
					{
						num = 84;
						break;
					}
					goto IL_17d4;
				case 172:
					if (13 <= b)
					{
						num = 129;
						break;
					}
					goto IL_1ac4;
				case 137:
					if (4 <= b)
					{
						num = 170;
						break;
					}
					goto IL_1ec0;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag13);
					if (b != (0x663CB294 ^ 1715253903))
					{
						num = 214;
						break;
					}
					goto IL_17d4;
				case 209:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag5);
					if (b != (25))
					{
						num = 108;
						break;
					}
					goto IL_17d4;
				case 194:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out roundEndChangeConfID);
					if (b != ExprUtility.Add((-225272162), (225272183)))
					{
						num = 81;
						break;
					}
					goto IL_17d4;
				case 159:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag4);
					if (b != ExprUtility.Xor((597055633), (597055631)))
					{
						num = 70;
						break;
					}
					goto IL_17d4;
				case 23:
					if (3 <= b)
					{
						num = 165;
						break;
					}
					goto IL_0f19;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag9);
					if (b != 5)
					{
						num = 105;
						break;
					}
					goto IL_17d4;
				case 151:
					value.bIgnoreDef = flag2;
					goto IL_1f37;
				case 99:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref mainMemberID);
					if (b != (29))
					{
						num = 159;
						break;
					}
					goto IL_17d4;
				case 11:
					if (34 <= b)
					{
						num = 22;
						break;
					}
					goto IL_1061;
				case 123:
					value.MainMemberID = mainMemberID;
					goto IL_0a6f;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != ExprUtility.Multiply((-875938825), (1760768908)))
					{
						num = 194;
						break;
					}
					goto IL_17d4;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 3)
					{
						num = 87;
						break;
					}
					goto IL_17d4;
				case 150:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out team0APDelta);
					if (b != 22)
					{
						num = 60;
						break;
					}
					goto IL_17d4;
				case 39:
					value.breakPoint = flag4;
					goto IL_1c9e;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out team1APDelta);
					if (b != 23)
					{
						num = 163;
						break;
					}
					goto IL_17d4;
				case 21:
					if (ExprUtility.Xor((886044102), (886044123)) <= b)
					{
						num = 30;
						break;
					}
					goto IL_1d9d;
				case 59:
					ListFormatter.DeserializePackable(ref reader, ref list);
					if (b != 17)
					{
						num = 187;
						break;
					}
					goto IL_17d4;
				case 77:
					if (20 <= b)
					{
						num = 102;
						break;
					}
					goto IL_10ca;
				case 145:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != ExprUtility.Multiply((-875938825), (1760768908)))
					{
						num = 26;
						break;
					}
					goto IL_17d4;
				case 126:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 33)
					{
						num = 169;
						break;
					}
					goto IL_17d4;
				case 110:
					value.performPSkillID = num8;
					goto IL_13b5;
				case 155:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref battleGuide2);
					if (b != 28)
					{
						num = 99;
						break;
					}
					goto IL_17d4;
				case 133:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ETurnType, int, int, int, bool, int, cfg.Perform.EPerformType, Vector2_Int, Vector2_Int, bool, bool, bool, bool, bool, int>(out turnType, out atkTeamIdx, out num2, out num5, out flag9, out num8, out performType, out vector2_Int2, out vector2_Int3, out turnType0, out turnType1, out turnType2, out turnType3, out turnType4, out turnType5);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag11);
					list = ListFormatter.DeserializePackable<FakeBeHitInfo>(ref reader);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, bool, bool, int, int, int, int, bool>(out initPP, out flag7, out flag, out roundEndChangeConfID, out team0APDelta, out team1APDelta, out num4, out flag5);
					battleGuide = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<BattleGuide>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag13);
					battleGuide2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<BattleGuide>();
					mainMemberID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, Vector2_Int, Vector2_Int, int, bool, cfg.DungeonConf.EBattleResultType>(out flag4, out vector2_Int, out vector2_Int4, out num3, out flag12, out forceExitBattleResult);
					goto IL_17d4;
				case 212:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag7);
					if (b != 19)
					{
						num = 20;
						break;
					}
					goto IL_17d4;
				case 175:
					if (14 <= b)
					{
						num = 9;
						break;
					}
					goto IL_20da;
				case 104:
					value.InitPP = initPP;
					goto IL_1a59;
				case 64:
					if ((29) <= b)
					{
						num = 123;
						break;
					}
					goto IL_0a6f;
				case 49:
					value.guide = battleGuide;
					goto IL_0ca7;
				case 109:
					value.Team1APDelta = team1APDelta;
					goto IL_132d;
				case 165:
					value.performAtkerConfID = num2;
					goto IL_0f19;
				case 176:
					value.bForceExitBattle = flag12;
					goto IL_2283;
				case 80:
					value.guideTeamEditor = battleGuide2;
					goto IL_22ef;
				case 196:
					value.performAtkActionID = vector2_Int2;
					goto IL_1a35;
				case 48:
					value.bStartEarly = flag10;
					goto IL_1f7f;
				case 84:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag10);
					if (b != 14)
					{
						num = 216;
						break;
					}
					goto IL_17d4;
				case 31:
					if (17 <= b)
					{
						num = 128;
						break;
					}
					goto IL_08d5;
				case 135:
					value.bGuide = flag5;
					goto IL_1460;
				case 143:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector2_Int>(out vector2_Int4);
					if (b != 32)
					{
						num = 126;
						break;
					}
					goto IL_17d4;
				case 167:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector2_Int>(out vector2_Int2);
					if (b != 8)
					{
						num = 32;
						break;
					}
					goto IL_17d4;
				case 188:
					num7 = 35;
					goto IL_236e;
				case 63:
					if (ExprUtility.Add((-1712765078), (1712765111)) <= b)
					{
						num = 206;
						break;
					}
					goto IL_1365;
				case 25:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 69;
						break;
					}
					goto IL_0e9a;
				case 156:
					value.performDefActionID = vector2_Int3;
					goto IL_1676;
				case 45:
					if (14 <= b)
					{
						num = 48;
						break;
					}
					goto IL_1f7f;
				case 186:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Perform.EPerformType>(out performType);
					if (b != 7)
					{
						num = 164;
						break;
					}
					goto IL_17d4;
				case 85:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector2_Int>(out vector2_Int3);
					if (b != 9)
					{
						num = 34;
						break;
					}
					goto IL_17d4;
				case 57:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag10);
					if (b != 14)
					{
						num = 189;
						break;
					}
					goto IL_17d4;
				case 125:
					if (7 <= b)
					{
						num = 191;
						break;
					}
					goto IL_13f6;
				case 118:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out team1APDelta);
					if (b != 23)
					{
						num = 4;
						break;
					}
					goto IL_17d4;
				case 108:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref battleGuide);
					if (b != 26)
					{
						num = 76;
						break;
					}
					goto IL_17d4;
				case 198:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 97;
						break;
					}
					goto IL_0aee;
				case 16:
					if (28 <= b)
					{
						num = 47;
						break;
					}
					goto IL_1f05;
				case 211:
					if ((25) <= b)
					{
						num = 43;
						break;
					}
					goto IL_16ef;
				case 14:
					if (ExprUtility.Xor((1470916642), (1470916667)) <= b)
					{
						num = 135;
						break;
					}
					goto IL_1460;
				case 120:
					if (9 <= b)
					{
						num = 156;
						break;
					}
					goto IL_1676;
				case 83:
					value.bCrush = flag8;
					goto IL_22e3;
				case 79:
					if (8 <= b)
					{
						num = 196;
						break;
					}
					goto IL_1a35;
				case 112:
					value.bExtraUseAP = flag11;
					goto IL_0a57;
				case 90:
					value.extraMana = num4;
					goto IL_1c86;
				case 9:
					value.bStartEarly = flag10;
					goto IL_20da;
				case 42:
					value.bUseAP = flag7;
					goto IL_1155;
				case 88:
					value.StartFrame = startFrame;
					goto IL_230b;
				case 50:
					num = ((b > b2) ? 134 : 86);
					break;
				case 24:
					b2 = (byte)num6;
					num = ((b != b2) ? 50 : 133);
					break;
				case 219:
					if (6 <= b)
					{
						num = 28;
						break;
					}
					goto IL_21fb;
				case 94:
					value.performAtkActionID = vector2_Int2;
					goto IL_1149;
				case 91:
					value.bPerformSkill = flag9;
					goto IL_2333;
				case 168:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector2_Int>(out vector2_Int);
					if (b != ExprUtility.Add((-883016648), (883016679)))
					{
						num = 146;
						break;
					}
					goto IL_17d4;
				case 216:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out startFrame);
					if (b != (0x7FE0CA88 ^ 2145438343))
					{
						num = 114;
						break;
					}
					goto IL_17d4;
				case 195:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 181;
						break;
					}
					goto IL_142f;
				case 171:
					if ((1) <= b)
					{
						num = 0;
						break;
					}
					goto IL_12fc;
				case 111:
					if ((12) <= b)
					{
						num = 52;
						break;
					}
					goto IL_0b96;
				case 158:
					if (23 <= b)
					{
						num = 203;
						break;
					}
					goto IL_1dd1;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag7);
					if (b != 19)
					{
						num = 145;
						break;
					}
					goto IL_17d4;
				case 13:
					value = default;
					return;
				case 142:
					if (6 <= b)
					{
						num = 110;
						break;
					}
					goto IL_13b5;
				case 96:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref mainMemberID);
					if (b != (29))
					{
						num = 66;
						break;
					}
					goto IL_17d4;
				case 43:
					value.bGuide = flag5;
					goto IL_16ef;
				case 17:
					if (19 <= b)
					{
						num = 42;
						break;
					}
					goto IL_1155;
				case 18:
					if (8 <= b)
					{
						num = 94;
						break;
					}
					goto IL_1149;
				case 163:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num4);
					if (b != ExprUtility.Xor((-1461353317), (-1461353341)))
					{
						num = 173;
						break;
					}
					goto IL_17d4;
				case 128:
					value.beHitList = list;
					goto IL_08d5;
				case 217:
					value.breakPoint = flag4;
					goto IL_0bba;
				case 52:
					value.bHit = flag3;
					goto IL_0b96;
				case 206:
					value.exitNextConfID = num3;
					goto IL_1365;
				case 107:
					value.InitPP = initPP;
					goto IL_0c2c;
				case 81:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out team0APDelta);
					if (b != 22)
					{
						num = 118;
						break;
					}
					goto IL_17d4;
				case 35:
					if (18 <= b)
					{
						num = 104;
						break;
					}
					goto IL_1a59;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 121;
						break;
					}
					goto IL_17d4;
				case 53:
					if (18 <= b)
					{
						num = 107;
						break;
					}
					goto IL_0c2c;
				case 38:
					if (16 <= b)
					{
						num = 112;
						break;
					}
					goto IL_0a57;
				case 72:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref battleGuide);
						if (b != 26)
						{
							num = 5;
							break;
						}
						goto IL_17d4;
					}
					IL_10ca:
					num = 210;
					break;
					IL_132d:
					num = 101;
					break;
					IL_0c2c:
					num = 17;
					break;
					IL_2362:
					num = 172;
					break;
					IL_0a18:
					num = 175;
					break;
					IL_1af5:
					num = 160;
					break;
					IL_0b96:
					num = 106;
					break;
					IL_230b:
					num = 215;
					break;
					IL_1149:
					num = 166;
					break;
					IL_1321:
					num = 27;
					break;
					IL_1155:
					num = 124;
					break;
					IL_0a57:
					num = 31;
					break;
					IL_236e:
					num6 = num7;
					num = 24;
					break;
					IL_181a:
					num = 95;
					break;
					IL_16ef:
					num = 154;
					break;
					IL_1c86:
					num = 211;
					break;
					IL_0636:
					num = 158;
					break;
					IL_1d9d:
					num = 19;
					break;
					IL_1676:
					num = 201;
					break;
					IL_1365:
					num = 55;
					break;
					IL_0f64:
					num = 98;
					break;
					IL_1460:
					num = 152;
					break;
					IL_08d5:
					num = 35;
					break;
					IL_1f7f:
					num = 185;
					break;
					IL_1a35:
					num = 120;
					break;
					IL_1a59:
					num = 184;
					break;
					IL_1c9e:
					num = 190;
					break;
					IL_20da:
					num = 198;
					break;
					IL_0ca7:
					num = 141;
					break;
					IL_13b5:
					num = 147;
					break;
					IL_108f:
					num = 2;
					break;
					IL_0fe0:
					num = 219;
					break;
					IL_0bba:
					num = 182;
					break;
					IL_17d4:
					num = 93;
					break;
					IL_0a6f:
					num = 213;
					break;
					IL_1f05:
					num = 21;
					break;
					IL_0f19:
					num = 153;
					break;
					IL_1e1e:
					num = 183;
					break;
					IL_1cc9:
					num = 78;
					break;
					IL_22ef:
					num = 64;
					break;
					IL_13cd:
					num = 11;
					break;
					IL_22e3:
					num = 111;
					break;
					IL_20f2:
					num = 15;
					break;
					IL_13c1:
					num = 79;
					break;
					IL_1dd1:
					num = 3;
					break;
					IL_2333:
					num = 142;
					break;
					IL_0411:
					num = 23;
					break;
					IL_13f6:
					num = 18;
					break;
					IL_21fb:
					num = 125;
					break;
					IL_1061:
					num = 177;
					break;
					IL_142f:
					num = 92;
					break;
					IL_1ab8:
					num = 137;
					break;
					IL_20e6:
					num = 14;
					break;
					IL_1ec0:
					num = 122;
					break;
					IL_1c4f:
					num = 16;
					break;
					IL_2283:
					num = 218;
					break;
					IL_146c:
					num = 63;
					break;
					IL_0560:
					num = 136;
					break;
					IL_1ac4:
					num = 45;
					break;
					IL_1f37:
					num = 202;
					break;
					IL_1ad0:
					num = 157;
					break;
					IL_0488:
					num = 77;
					break;
					IL_109b:
					num = 162;
					break;
					IL_0aee:
					num = 38;
					break;
					IL_1a41:
					num = 82;
					break;
					IL_1e06:
					num = 25;
					break;
					IL_14f4:
					num = 53;
					break;
					IL_0e9a:
					num = 131;
					break;
					IL_1032:
					num = 37;
					break;
					IL_12fc:
					num = 100;
					break;
				}
			}
		}
	}
}
