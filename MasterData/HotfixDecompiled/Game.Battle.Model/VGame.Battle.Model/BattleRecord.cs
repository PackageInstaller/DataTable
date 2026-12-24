namespace VGame.Battle.Model
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class BattleRecord : IMemoryPackable<BattleRecord>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class BattleRecordFormatter : MemoryPackFormatter<BattleRecord>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref BattleRecord value)
			{
				BattleRecord.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref BattleRecord value)
			{
				BattleRecord.Deserialize(ref reader, ref value);
			}
		}

		[MemoryPackOrder(0)]
		[fsSerializeAs("s")]
		public int seed;

		[MemoryPackOrder(1)]
		[fsSerializeAs("b")]
		public int battleID;

		[MemoryPackOrder(2)]
		[fsSerializeAs("srf")]
		public List<int> sceneRoundFeatureList;

		[MemoryPackOrder(3)]
		[fsSerializeAs("t")]
		public List<PresetTeamData> teamDatas;

		[MemoryPackOrder(4)]
		[fsSerializeAs("rm")]
		public List<List<List<int>>> roundMainMembers = new List<List<List<int>>>();

		[MemoryPackOrder(5)]
		[fsSerializeAs("rt")]
		public List<List<List<TacticInfo>>> roundTactics = new List<List<List<TacticInfo>>>();

		[MemoryPackOrder(6)]
		[fsSerializeAs("rbt")]
		public List<List<List<TacticInfo>>> roundBackUpTactics = new List<List<List<TacticInfo>>>();

		[MemoryPackOrder(7)]
		[fsSerializeAs("elr")]
		public int enemyLineupRuleId;

		[MemoryPackConstructor]
		public BattleRecord()
		{
		}

		public void Init(int _seed)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 2;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			BattleRecord battleRecord = default;
			while (true)
			{
				BattleRecord battleRecord2;
				int num3;
				switch (num)
				{
				case 2:
					battleRecord2 = this;
					num3 = _seed;
					if (TraceRt.On)
					{
						num2 = num3;
						battleRecord = battleRecord2;
						num = 3;
						continue;
					}
					goto IL_0095;
				case 3:
					battleRecord2 = battleRecord;
					num3 = TraceRt.WI((num2), (ExprUtility.Add((-845978244), (1235885639))));
					goto IL_0095;
				case 0:
					{
						battleRecord.seed = num2;
						return;
					}
					IL_0095:
					num2 = num3;
					battleRecord = battleRecord2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E1((ExprUtility.Add((-328855605), (409313565))), (_seed));
			goto IL_0020;
		}

		[LogTrackIgnore]
		public static BattleRecord LoadData(string fileName)
		{
			return BattleRecordPersistent.LoadData((string)(fileName));
		}

		[LogTrackIgnore]
		public static void GetAllFiles(List<string> ret)
		{
			BattleRecordPersistent.GetAllFiles((List<string>)(ret));
		}

		static BattleRecord()
		{
			BattleRecord.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2464_default;
			__obf_state_2464_14:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<TacticInfo>>)(new ListFormatter<TacticInfo>()));
				return;
			__obf_state_2464_11:
				if (!MemoryPackFormatterProvider.IsRegistered<List<List<List<TacticInfo>>>>())
				{
					goto __obf_state_2464_5;
				}
				goto IL_0085;
			__obf_state_2464_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<List<List<TacticInfo>>>>)(new ListFormatter<List<List<TacticInfo>>>()));
				goto IL_0085;
			__obf_state_2464_15:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<PresetTeamData>>)(new ListFormatter<PresetTeamData>()));
				goto IL_011d;
			__obf_state_2464_3:
				if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
				{
					goto __obf_state_2464_1;
				}
				goto IL_01bc;
			__obf_state_2464_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<List<TacticInfo>>>)(new ListFormatter<List<TacticInfo>>()));
				goto IL_0069;
			__obf_state_2464_default:
				if (!MemoryPackFormatterProvider.IsRegistered<BattleRecord>())
				{
					goto __obf_state_2464_10;
				}
				goto IL_0059;
			__obf_state_2464_10:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<BattleRecord>)(new BattleRecordFormatter()));
				goto IL_0059;
			__obf_state_2464_8:
				if (!MemoryPackFormatterProvider.IsRegistered<List<List<TacticInfo>>>())
				{
					goto __obf_state_2464_2;
				}
				goto IL_0069;
			__obf_state_2464_6:
				if (!MemoryPackFormatterProvider.IsRegistered<BattleRecord[]>())
				{
					goto __obf_state_2464_4;
				}
				goto IL_019b;
			__obf_state_2464_17:
				if (!MemoryPackFormatterProvider.IsRegistered<List<TacticInfo>>())
				{
					goto __obf_state_2464_14;
				}
				return;
			__obf_state_2464_0:
				if (!MemoryPackFormatterProvider.IsRegistered<List<PresetTeamData>>())
				{
					goto __obf_state_2464_15;
				}
				goto IL_011d;
			__obf_state_2464_13:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<List<List<int>>>>)(new ListFormatter<List<List<int>>>()));
				goto IL_0152;
			__obf_state_2464_7:
				if (!MemoryPackFormatterProvider.IsRegistered<List<List<List<int>>>>())
				{
					goto __obf_state_2464_13;
				}
				goto IL_0152;
			__obf_state_2464_16:
				if (!MemoryPackFormatterProvider.IsRegistered<List<List<int>>>())
				{
					goto __obf_state_2464_9;
				}
				goto IL_0061;
			__obf_state_2464_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<int>>)(new ListFormatter<int>()));
				goto IL_01bc;
			__obf_state_2464_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<BattleRecord[]>)(new ArrayFormatter<BattleRecord>()));
				goto IL_019b;
			__obf_state_2464_9:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<List<int>>>)(new ListFormatter<List<int>>()));
					goto IL_0061;
				}
			IL_0085:
				goto __obf_state_2464_8;
			IL_0061:
				goto __obf_state_2464_11;
			IL_01bc:
				goto __obf_state_2464_0;
			IL_0152:
				goto __obf_state_2464_16;
			IL_011d:
				goto __obf_state_2464_7;
			IL_019b:
				goto __obf_state_2464_3;
			IL_0059:
				goto __obf_state_2464_6;
			IL_0069:
				goto __obf_state_2464_17;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref BattleRecord? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 8 : 8);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.seed, in value.battleID);
			writer.WriteValue(in value.sceneRoundFeatureList);
			ListFormatter.SerializePackable(ref writer, value.teamDatas);
			writer.WriteValue(in value.roundMainMembers);
			writer.WriteValue(in value.roundTactics);
			writer.WriteValue(in value.roundBackUpTactics);
			writer.WriteUnmanaged(in value.enemyLineupRuleId);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref BattleRecord? value)
		{
			int num = 52;
			byte b2 = default;
			int num5 = default;
			byte b = default;
			int num2 = default;
			int num3 = default;
			List<int> list3 = default;
			List<PresetTeamData> list5 = default;
			List<List<List<int>>> list4 = default;
			List<List<List<TacticInfo>>> list2 = default;
			List<List<List<TacticInfo>>> list = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 58:
					b2 = (byte)num5;
					num = ((b != b2) ? 59 : 24);
					break;
				case 2:
					if (2 <= b)
					{
						num = 34;
						break;
					}
					goto IL_03d2;
				case 34:
					value.battleID = num2;
					goto IL_03d2;
				case 50:
					num3 = 0;
					num2 = 0;
					list3 = null;
					list5 = null;
					list4 = null;
					list2 = null;
					list = null;
					num4 = 0;
					goto IL_0839;
				case 19:
					if (7 <= b)
					{
						num = 45;
						break;
					}
					goto IL_05f2;
				case 30:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 54;
						break;
					}
					goto IL_04d6;
				case 59:
					num = ((b <= b2) ? 28 : 12);
					break;
				case 39:
					if ((1) <= b)
					{
						num = 47;
						break;
					}
					goto IL_072a;
				case 61:
					num3 = value.seed;
					num2 = value.battleID;
					list3 = value.sceneRoundFeatureList;
					list5 = value.teamDatas;
					list4 = value.roundMainMembers;
					list2 = value.roundTactics;
					list = value.roundBackUpTactics;
					num4 = value.enemyLineupRuleId;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list3);
					ListFormatter.DeserializePackable(ref reader, ref list5);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list4);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num4);
					goto IL_094b;
				case 0:
					value = new BattleRecord();
					num = ((!MemoryPackSerializer.release) ? 17 : 39);
					break;
				case 33:
					value.roundBackUpTactics = list;
					goto IL_0423;
				case 56:
					if (5 <= b)
					{
						num = 48;
						break;
					}
					goto IL_099f;
				case 8:
					value.battleID = num2;
					goto IL_0704;
				case 23:
					if (5 <= b)
					{
						num = 51;
						break;
					}
					goto IL_0779;
				case 3:
					value.seed = num3;
					value.battleID = num2;
					value.sceneRoundFeatureList = list3;
					value.teamDatas = list5;
					value.roundMainMembers = list4;
					value.roundTactics = list2;
					value.roundBackUpTactics = list;
					value.enemyLineupRuleId = num4;
					return;
				case 51:
					value.roundMainMembers = list4;
					goto IL_0779;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list3);
					if (b != 3)
					{
						num = 18;
						break;
					}
					goto IL_062a;
				case 28:
					num = ((value != null) ? 27 : 50);
					break;
				case 32:
					if (3 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0129;
				case 18:
					ListFormatter.DeserializePackable(ref reader, ref list5);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 35;
						break;
					}
					goto IL_062a;
				case 41:
					value.enemyLineupRuleId = num4;
					return;
				case 48:
					value.roundMainMembers = list4;
					goto IL_099f;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 26;
						break;
					}
					goto IL_062a;
				case 46:
					if (8 <= b)
					{
						num = 57;
						break;
					}
					return;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 11;
						break;
					}
					num5 = ((!MemoryPackSerializer.release) ? 8 : 8);
					num = 58;
					break;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list3);
					if (b != 3)
					{
						num = 9;
						break;
					}
					goto IL_062a;
				case 13:
					value.seed = num3;
					goto IL_0224;
				case 21:
					if (2 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0704;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list4);
					if (b != 5)
					{
						num = 36;
						break;
					}
					goto IL_062a;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out num3, out num2);
					list3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					list5 = ListFormatter.DeserializePackable<PresetTeamData>(ref reader);
					list4 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<List<List<int>>>>();
					list2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<List<List<TacticInfo>>>>();
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<List<List<TacticInfo>>>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num4);
					goto IL_011d;
				case 49:
					if (4 <= b)
					{
						num = 10;
						break;
					}
					goto IL_061e;
				case 9:
					ListFormatter.DeserializePackable(ref reader, ref list5);
					if (b != 4)
					{
						num = 53;
						break;
					}
					goto IL_062a;
				case 7:
					if (6 <= b)
					{
						num = 15;
						break;
					}
					goto IL_068f;
				case 16:
					if (value == null)
					{
						goto IL_011d;
					}
					goto IL_094b;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != (1))
					{
						num = 38;
						break;
					}
					goto IL_062a;
				case 22:
					if (8 <= b)
					{
						num = 41;
						break;
					}
					return;
				case 44:
					value.sceneRoundFeatureList = list3;
					goto IL_071e;
				case 24:
					num = ((value != null) ? 61 : 25);
					break;
				case 29:
					value.roundTactics = list2;
					goto IL_0652;
				case 45:
					value.roundBackUpTactics = list;
					goto IL_05f2;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num4);
					if (b != 8)
					{
					}
					goto IL_062a;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 2)
					{
						num = 4;
						break;
					}
					goto IL_062a;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list2);
					if (b != 6)
					{
						num = 42;
						break;
					}
					goto IL_062a;
				case 12:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(BattleRecord)), ((b2)), ((b)));
					return;
				case 57:
					value.enemyLineupRuleId = num4;
					return;
				case 11:
					value = null;
					return;
				case 43:
					if (7 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0423;
				case 10:
					value.teamDatas = list5;
					goto IL_061e;
				case 27:
					num3 = value.seed;
					num2 = value.battleID;
					list3 = value.sceneRoundFeatureList;
					list5 = value.teamDatas;
					list4 = value.roundMainMembers;
					list2 = value.roundTactics;
					list = value.roundBackUpTactics;
					num4 = value.enemyLineupRuleId;
					goto IL_0839;
				case 17:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 13;
						break;
					}
					goto IL_0224;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num4);
					_ = 8;
					goto IL_062a;
				case 15:
					value.roundTactics = list2;
					goto IL_068f;
				case 47:
					value.seed = num3;
					goto IL_072a;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 2)
					{
						num = 60;
						break;
					}
					goto IL_062a;
				case 54:
					value.teamDatas = list5;
					goto IL_04d6;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list4);
					if (b != 5)
					{
						num = 20;
						break;
					}
					goto IL_062a;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != 7)
					{
						num = 1;
						break;
					}
					goto IL_062a;
				case 6:
					value.sceneRoundFeatureList = list3;
					goto IL_0129;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list2);
					if (b != 6)
					{
						num = 55;
						break;
					}
					goto IL_062a;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != 7)
					{
						num = 14;
						break;
					}
					goto IL_062a;
				case 5:
					if (6 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0652;
				case 37:
					{
						if (3 <= b)
						{
							num = 44;
							break;
						}
						goto IL_071e;
					}
					IL_0129:
					num = 30;
					break;
					IL_062a:
					num = 16;
					break;
					IL_04d6:
					num = 23;
					break;
					IL_0779:
					num = 5;
					break;
					IL_0652:
					num = 43;
					break;
					IL_0704:
					num = 32;
					break;
					IL_071e:
					num = 49;
					break;
					IL_05f2:
					num = 46;
					break;
					IL_099f:
					num = 7;
					break;
					IL_068f:
					num = 19;
					break;
					IL_0423:
					num = 22;
					break;
					IL_061e:
					num = 56;
					break;
					IL_011d:
					num = 0;
					break;
					IL_0224:
					num = 2;
					break;
					IL_0839:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 31 : 40);
						break;
					}
					goto IL_062a;
					IL_094b:
					num = 3;
					break;
					IL_072a:
					num = 21;
					break;
					IL_03d2:
					num = 37;
					break;
				}
			}
		}
	}
}
