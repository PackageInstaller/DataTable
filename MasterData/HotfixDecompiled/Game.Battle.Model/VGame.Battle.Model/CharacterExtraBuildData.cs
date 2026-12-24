namespace VGame.Battle.Model
{
	[MemoryPackable(GenerateType.Object)]
	public class CharacterExtraBuildData : IMemoryPackable<CharacterExtraBuildData>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CharacterExtraBuildDataFormatter : MemoryPackFormatter<CharacterExtraBuildData>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CharacterExtraBuildData value)
			{
				CharacterExtraBuildData.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CharacterExtraBuildData value)
			{
				VGame.Battle.Model.CharacterExtraBuildData.Deserialize(ref reader, ref value);
			}
		}

		[MemoryPackOrder(0)]
		[fsSerializeAs("ipid")]
		public int ipid;

		[MemoryPackOrder(1)]
		[fsSerializeAs("Attributes")]
		public Dictionary<int, int> Attributes = new Dictionary<int, int>();

		[MemoryPackOrder(2)]
		[fsSerializeAs("OnStageState")]
		public EOnStageState OnStageState;

		[MemoryPackOrder(3)]
		[fsSerializeAs("ExtraPSkill")]
		public List<Vector2_Int> ExtraPSkill = new List<Vector2_Int>();

		[MemoryPackOrder(4)]
		[fsSerializeAs("StarLevel")]
		public int StarLevel;

		[MemoryPackOrder(5)]
		[fsSerializeAs("StyleList")]
		public Dictionary<int, CharacterStyleInfo> StyleList = new Dictionary<int, CharacterStyleInfo>();

		[MemoryPackOrder(6)]
		[fsSerializeAs("ExtraNumeric")]
		public List<NumericData> ExtraNumeric = new List<NumericData>();

		public static FP MaxWillPower;

		public void AddExtraPSkill(int pSkillID, int level)
		{
			int num;
			if (TraceRt.On)
			{
				num = 9;
				goto IL_000b;
			}
			goto IL_00d0;
			IL_00d0:
			num = 2;
			goto IL_000b;
			IL_000b:
			List<Vector2_Int> list3 = default;
			int num4 = default;
			Vector2_Int vector2_Int4 = default;
			int num3 = default;
			List<Vector2_Int> list = default;
			Vector2_Int vector2_Int = default;
			Vector2_Int vector2_Int3 = default;
			while (true)
			{
				List<Vector2_Int> list4;
				Vector2_Int vector2_Int5;
				List<Vector2_Int> list2;
				int num2;
				Vector2_Int vector2_Int2;
				switch (num)
				{
				case 10:
					list3[num4] = vector2_Int4;
					return;
				case 5:
					num3 += 1;
					goto IL_012c;
				case 11:
					if (ExtraPSkill[num3].y >= level)
					{
						return;
					}
					num = 7;
					continue;
				case 6:
					list4 = list;
					vector2_Int5 = vector2_Int;
					TraceRt.WS((129922941));
					goto IL_01d3;
				case 4:
					num = ((num3 < ExtraPSkill.Count) ? 1 : 0);
					continue;
				case 1:
					num = ((ExtraPSkill[num3].x != pSkillID) ? 5 : 11);
					continue;
				case 2:
					vector2_Int3 = new Vector2_Int(pSkillID, level);
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_012c;
				case 3:
					list2 = list3;
					num2 = num4;
					vector2_Int2 = vector2_Int4;
					TraceRt.WS((163700727));
					goto IL_01b4;
				case 0:
					list4 = ExtraPSkill;
					vector2_Int5 = vector2_Int3;
					if (TraceRt.On)
					{
						vector2_Int = vector2_Int5;
						list = list4;
						num = 6;
						continue;
					}
					goto IL_01d3;
				case 7:
					list2 = ExtraPSkill;
					num2 = num3;
					vector2_Int2 = vector2_Int3;
					if (TraceRt.On)
					{
						vector2_Int4 = vector2_Int2;
						num4 = num2;
						list3 = list2;
						num = 3;
						continue;
					}
					goto IL_01b4;
				case 8:
					{
						list.Add(vector2_Int);
						return;
					}
					IL_01d3:
					vector2_Int = vector2_Int5;
					list = list4;
					num = 8;
					continue;
					IL_01b4:
					vector2_Int4 = vector2_Int2;
					num4 = num2;
					list3 = list2;
					num = 10;
					continue;
					IL_012c:
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E2((500703883), (pSkillID), (level));
			goto IL_00d0;
		}

		public void AddExtraNumeric(cfg.Board.EChessNumericType type, FP value)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_007d;
			IL_007d:
			num = 2;
			goto IL_0008;
			IL_0008:
			List<NumericData> list = default;
			NumericData numericData = default;
			NumericData numericData2 = default;
			while (true)
			{
				List<NumericData> list2;
				NumericData numericData3;
				switch (num)
				{
				case 0:
					list2 = list;
					numericData3 = numericData;
					TraceRt.WS((76636307));
					goto IL_00be;
				case 2:
					numericData2.Type = type;
					numericData2.Value = value;
					list2 = ExtraNumeric;
					numericData3 = numericData2;
					if (TraceRt.On)
					{
						numericData = numericData3;
						list = list2;
						num = 0;
						continue;
					}
					goto IL_00be;
				case 1:
					{
						list.Add(numericData);
						return;
					}
					IL_00be:
					numericData = numericData3;
					list = list2;
					num = 1;
					continue;
				}
				break;
			}
			int num2 = ExprUtility.Multiply((966413199), (-1944843212));
			long serializedValue = value._serializedValue;
			TraceRt.E1((num2), ((int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)))));
			goto IL_007d;
		}

		public void AddExtraNumericWithSerializedValue(cfg.Board.EChessNumericType type, long value)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			NumericData numericData3 = default;
			NumericData numericData = default;
			List<NumericData> list = default;
			while (true)
			{
				List<NumericData> list2;
				NumericData numericData2;
				switch (num)
				{
				case 0:
					numericData3.Type = type;
					numericData3.Value._serializedValue = value;
					list2 = ExtraNumeric;
					numericData2 = numericData3;
					if (TraceRt.On)
					{
						numericData = numericData2;
						list = list2;
						num = 3;
						continue;
					}
					goto IL_00af;
				case 3:
					list2 = list;
					numericData2 = numericData;
					TraceRt.WS((ExprUtility.Multiply((-1927005891), (1027327026))));
					goto IL_00af;
				case 1:
					{
						list.Add(numericData);
						return;
					}
					IL_00af:
					numericData = numericData2;
					list = list2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E1((58688824), ((int)(value ^ (value >> 32))));
			goto IL_0020;
		}

		static CharacterExtraBuildData()
		{
			MaxWillPower = (FP)(ExprUtility.Xor((1474752747), (1474754531)));
			VGame.Battle.Model.CharacterExtraBuildData.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2478_default;
			__obf_state_2478_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<VGame.Battle.Model.CharacterExtraBuildData[]>)(new ArrayFormatter<CharacterExtraBuildData>()));
				goto IL_017b;
			__obf_state_2478_13:
				if (!MemoryPackFormatterProvider.IsRegistered<VGame.Battle.Model.EOnStageState>())
				{
					goto __obf_state_2478_5;
				}
				goto IL_0143;
			__obf_state_2478_9:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<int, int>>)(new DictionaryFormatter<int, int>()));
				goto IL_0103;
			__obf_state_2478_0:
				if (!MemoryPackFormatterProvider.IsRegistered<List<Vector2_Int>>())
				{
					goto __obf_state_2478_12;
				}
				goto IL_0191;
			__obf_state_2478_8:
				if (!MemoryPackFormatterProvider.IsRegistered<VGame.Battle.Model.CharacterExtraBuildData[]>())
				{
					goto __obf_state_2478_1;
				}
				goto IL_017b;
			__obf_state_2478_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<NumericData>>)(new ListFormatter<NumericData>()));
				return;
			__obf_state_2478_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<int, VGame.Battle.Model.CharacterStyleInfo>>)(new DictionaryFormatter<int, CharacterStyleInfo>()));
				goto IL_00ac;
			__obf_state_2478_4:
				if (!MemoryPackFormatterProvider.IsRegistered<List<NumericData>>())
				{
					goto __obf_state_2478_7;
				}
				return;
			__obf_state_2478_default:
				if (!MemoryPackFormatterProvider.IsRegistered<VGame.Battle.Model.CharacterExtraBuildData>())
				{
					goto __obf_state_2478_3;
				}
				goto IL_00b7;
			__obf_state_2478_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<VGame.Battle.Model.EOnStageState>)(new UnmanagedFormatter<EOnStageState>()));
				goto IL_0143;
			__obf_state_2478_12:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<Vector2_Int>>)(new ListFormatter<Vector2_Int>()));
				goto IL_0191;
			__obf_state_2478_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<VGame.Battle.Model.CharacterExtraBuildData>)(new CharacterExtraBuildDataFormatter()));
				goto IL_00b7;
			__obf_state_2478_11:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<int, VGame.Battle.Model.CharacterStyleInfo>>())
				{
					goto __obf_state_2478_6;
				}
				goto IL_00ac;
			__obf_state_2478_10:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<int, int>>())
					{
						goto __obf_state_2478_9;
					}
					goto IL_0103;
				}
			IL_0103:
				goto __obf_state_2478_13;
			IL_00b7:
				goto __obf_state_2478_8;
			IL_017b:
				goto __obf_state_2478_10;
			IL_00ac:
				goto __obf_state_2478_4;
			IL_0143:
				goto __obf_state_2478_0;
			IL_0191:
				goto __obf_state_2478_11;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CharacterExtraBuildData? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 7 : 7);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.ipid);
			writer.WriteValue(in value.Attributes);
			writer.WriteUnmanaged(in value.OnStageState);
			ListFormatter.SerializePackable(ref writer, value.ExtraPSkill);
			writer.WriteUnmanaged(in value.StarLevel);
			writer.WriteValue(in value.StyleList);
			ListFormatter.SerializePackable(ref writer, value.ExtraNumeric);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CharacterExtraBuildData? value)
		{
			int num = 33;
			Dictionary<int, int> attributes = default;
			byte b = default;
			EOnStageState onStageState = default;
			List<NumericData> extraNumeric = default;
			byte b2 = default;
			int num3 = default;
			List<Vector2_Int> extraPSkill = default;
			int num2 = default;
			int starLevel = default;
			Dictionary<int, CharacterStyleInfo> styleList = default;
			while (true)
			{
				switch (num)
				{
				case 17:
					value.Attributes = attributes;
					goto IL_0942;
				case 32:
					if (6 <= b)
					{
						num = 46;
						break;
					}
					goto IL_0327;
				case 24:
					value = new CharacterExtraBuildData();
					num = (MemoryPackSerializer.release ? 49 : 16);
					break;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<VGame.Battle.Model.EOnStageState>(out onStageState);
					if (b != 3)
					{
						num = 10;
						break;
					}
					goto IL_07e4;
				case 13:
					if (2 <= b)
					{
						num = 17;
						break;
					}
					goto IL_0942;
				case 37:
					value.OnStageState = onStageState;
					goto IL_03a5;
				case 1:
					value.ExtraNumeric = extraNumeric;
					return;
				case 23:
					b2 = (byte)num3;
					num = ((b == b2) ? 28 : 3);
					break;
				case 9:
					value.ExtraPSkill = extraPSkill;
					goto IL_06fc;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					attributes = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<int, int>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<VGame.Battle.Model.EOnStageState>(out onStageState);
					extraPSkill = ListFormatter.DeserializePackable<Vector2_Int>(ref reader);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out starLevel);
					styleList = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<int, VGame.Battle.Model.CharacterStyleInfo>>();
					extraNumeric = ListFormatter.DeserializePackable<NumericData>(ref reader);
					goto IL_0540;
				case 18:
					value.ExtraPSkill = extraPSkill;
					goto IL_00ff;
				case 42:
					if (7 <= b)
					{
						num = 1;
						break;
					}
					return;
				case 44:
					ListFormatter.DeserializePackable(ref reader, ref extraNumeric);
					_ = 7;
					goto IL_07e4;
				case 19:
					value.ipid = num2;
					goto IL_02d3;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != (1))
					{
						num = 53;
						break;
					}
					goto IL_07e4;
				case 52:
					if (6 <= b)
					{
						num = 21;
						break;
					}
					goto IL_073d;
				case 28:
					num = ((value != null) ? 40 : 2);
					break;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 7;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 23;
					break;
				case 43:
					if (3 <= b)
					{
						num = 6;
						break;
					}
					goto IL_06b7;
				case 27:
					value.StarLevel = starLevel;
					goto IL_02ad;
				case 49:
					if ((1) <= b)
					{
						num = 55;
						break;
					}
					goto IL_083f;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<VGame.Battle.Model.EOnStageState>(out onStageState);
					if (b != 3)
					{
						num = 11;
						break;
					}
					goto IL_07e4;
				case 3:
					num = ((b > b2) ? 34 : 45);
					break;
				case 47:
					if (5 <= b)
					{
						num = 12;
						break;
					}
					goto IL_01e8;
				case 55:
					value.ipid = num2;
					goto IL_083f;
				case 16:
					if ((1) <= b)
					{
						num = 19;
						break;
					}
					goto IL_02d3;
				case 6:
					value.OnStageState = onStageState;
					goto IL_06b7;
				case 40:
					num2 = value.ipid;
					attributes = value.Attributes;
					onStageState = value.OnStageState;
					extraPSkill = value.ExtraPSkill;
					starLevel = value.StarLevel;
					styleList = value.StyleList;
					extraNumeric = value.ExtraNumeric;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref attributes);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<VGame.Battle.Model.EOnStageState>(out onStageState);
					ListFormatter.DeserializePackable(ref reader, ref extraPSkill);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out starLevel);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref styleList);
					ListFormatter.DeserializePackable(ref reader, ref extraNumeric);
					goto IL_0534;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref styleList);
					if (b != 6)
					{
						num = 5;
						break;
					}
					goto IL_07e4;
				case 31:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					attributes = null;
					onStageState = (EOnStageState)(0);
					extraPSkill = null;
					starLevel = 0;
					styleList = null;
					extraNumeric = null;
					goto IL_02df;
				case 29:
					value.ipid = num2;
					value.Attributes = attributes;
					value.OnStageState = onStageState;
					value.ExtraPSkill = extraPSkill;
					value.StarLevel = starLevel;
					value.StyleList = styleList;
					value.ExtraNumeric = extraNumeric;
					return;
				case 34:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CharacterExtraBuildData)), ((b2)), ((b)));
					return;
				case 20:
					if (value != null)
					{
						goto IL_0534;
					}
					goto IL_0540;
				case 26:
					if (7 <= b)
					{
						num = 54;
						break;
					}
					return;
				case 5:
					ListFormatter.DeserializePackable(ref reader, ref extraNumeric);
					if (b != 7)
					{
					}
					goto IL_07e4;
				case 0:
					if (2 <= b)
					{
						num = 48;
						break;
					}
					goto IL_02f4;
				case 21:
					value.StyleList = styleList;
					goto IL_073d;
				case 10:
					ListFormatter.DeserializePackable(ref reader, ref extraPSkill);
					if (b != 4)
					{
						num = 4;
						break;
					}
					goto IL_07e4;
				case 54:
					value.ExtraNumeric = extraNumeric;
					return;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != (1))
					{
						num = 22;
						break;
					}
					goto IL_07e4;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out starLevel);
					if (b != 5)
					{
						num = 15;
						break;
					}
					goto IL_07e4;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref attributes);
					if (b != 2)
					{
						num = 39;
						break;
					}
					goto IL_07e4;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out starLevel);
					if (b != 5)
					{
						num = 25;
						break;
					}
					goto IL_07e4;
				case 11:
					ListFormatter.DeserializePackable(ref reader, ref extraPSkill);
					if (b != 4)
					{
						num = 41;
						break;
					}
					goto IL_07e4;
				case 38:
					if (5 <= b)
					{
						num = 27;
						break;
					}
					goto IL_02ad;
				case 35:
					if (4 <= b)
					{
						num = 18;
						break;
					}
					goto IL_00ff;
				case 30:
					if (3 <= b)
					{
						num = 37;
						break;
					}
					goto IL_03a5;
				case 7:
					value = null;
					return;
				case 45:
					num = ((value != null) ? 50 : 31);
					break;
				case 48:
					value.Attributes = attributes;
					goto IL_02f4;
				case 14:
					if (4 <= b)
					{
						num = 9;
						break;
					}
					goto IL_06fc;
				case 12:
					value.StarLevel = starLevel;
					goto IL_01e8;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref attributes);
					if (b != 2)
					{
						num = 8;
						break;
					}
					goto IL_07e4;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref styleList);
					if (b != 6)
					{
						num = 44;
						break;
					}
					goto IL_07e4;
				case 46:
					value.StyleList = styleList;
					goto IL_0327;
				case 50:
					{
						num2 = value.ipid;
						attributes = value.Attributes;
						onStageState = value.OnStageState;
						extraPSkill = value.ExtraPSkill;
						starLevel = value.StarLevel;
						styleList = value.StyleList;
						extraNumeric = value.ExtraNumeric;
						goto IL_02df;
					}
					IL_03a5:
					num = 14;
					break;
					IL_0942:
					num = 30;
					break;
					IL_073d:
					num = 26;
					break;
					IL_07e4:
					num = 20;
					break;
					IL_02f4:
					num = 43;
					break;
					IL_02d3:
					num = 0;
					break;
					IL_02df:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 36 : 51);
						break;
					}
					goto IL_07e4;
					IL_0534:
					num = 29;
					break;
					IL_00ff:
					num = 38;
					break;
					IL_01e8:
					num = 32;
					break;
					IL_0540:
					num = 24;
					break;
					IL_06fc:
					num = 47;
					break;
					IL_083f:
					num = 13;
					break;
					IL_02ad:
					num = 52;
					break;
					IL_0327:
					num = 42;
					break;
					IL_06b7:
					num = 35;
					break;
				}
			}
		}
	}
}
