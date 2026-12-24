namespace VGame.Battle.Model
{
	[Preserve]
	internal sealed class CSubSkillOverrideMemoryPackFormatter : MemoryPackFormatter<CSubSkillOverride>
	{
		[Preserve]
		public unsafe override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CSubSkillOverride value)
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			ReusableLinkedArrayBufferWriter writer2 = ReusableLinkedArrayBufferWriterPool.Rent();
			try
			{
				Span<int> span = new Span<int>(stackalloc byte[(int)(uint)80], 20);
				MemoryPackWriter<ReusableLinkedArrayBufferWriter> memoryPackWriter = new MemoryPackWriter<ReusableLinkedArrayBufferWriter>(ref writer2, writer.OptionalState);
				if (((CSubSkillOverride)(value)).Has((0)))
				{
					string text = ((CSubSkill)(((CSubSkillOverride)(value)).Values)).Name;
					((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WriteValue(in *(string?*)((UIntPtr)(&text)));
				}
				span[0] = ((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WrittenCount;
				if (((CSubSkillOverride)(value)).Has((ExprUtility.Xor((-2097817526), (-2097817525)))))
				{
					cfg.skill.ESkillBindType eSkillBindType = ((CSubSkill)(((CSubSkillOverride)(value)).Values)).SkillTag;
					((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WriteValue(in *(cfg.skill.ESkillBindType*)((UIntPtr)(&eSkillBindType)));
				}
				span[1] = ((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WrittenCount;
				if (((CSubSkillOverride)(value)).Has((2)))
				{
					cfg.skill.EMoveType eMoveType = ((CSubSkill)(((CSubSkillOverride)(value)).Values)).MoveType;
					((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WriteValue(in *(cfg.skill.EMoveType*)((UIntPtr)(&eMoveType)));
				}
				span[2] = ((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WrittenCount;
				int num;
				if (((CSubSkillOverride)(value)).Has((3)))
				{
					num = ((CSubSkill)(((CSubSkillOverride)(value)).Values)).BreakParryHitTimes;
					((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WriteValue(in *(int*)((UIntPtr)(&num)));
				}
				span[3] = ((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WrittenCount;
				if (((CSubSkillOverride)(value)).Has((4)))
				{
					num = ((CSubSkill)(((CSubSkillOverride)(value)).Values)).DmgPerHit;
					((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WriteValue(in *(int*)((UIntPtr)(&num)));
				}
				span[4] = ((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WrittenCount;
				for (int i = 5; i < 6; i += 1)
				{
					span[i] = ((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WrittenCount;
				}
				if (((CSubSkillOverride)(value)).Has((6)))
				{
					num = ((CSubSkill)(((CSubSkillOverride)(value)).Values)).EffectAngleX;
					((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WriteValue(in *(int*)((UIntPtr)(&num)));
				}
				span[6] = ((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WrittenCount;
				if (((CSubSkillOverride)(value)).Has((7)))
				{
					num = ((CSubSkill)(((CSubSkillOverride)(value)).Values)).EffectAngleY;
					((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WriteValue(in *(int*)((UIntPtr)(&num)));
				}
				span[7] = ((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WrittenCount;
				if (((CSubSkillOverride)(value)).Has((8)))
				{
					num = ((CSubSkill)(((CSubSkillOverride)(value)).Values)).EffectAngleZ;
					((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WriteValue(in *(int*)((UIntPtr)(&num)));
				}
				span[8] = ((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WrittenCount;
				if (((CSubSkillOverride)(value)).Has((9)))
				{
					List<cfg.skill.EDodgeType> list = ((CSubSkill)(((CSubSkillOverride)(value)).Values)).DodgeTypes;
					((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WriteValue(in *(List<cfg.skill.EDodgeType>?*)((UIntPtr)(&list)));
				}
				span[9] = ((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WrittenCount;
				if (((CSubSkillOverride)(value)).Has((ExprUtility.Add((-201418147), (201418157)))))
				{
					List<int> list2 = ((CSubSkill)(((CSubSkillOverride)(value)).Values)).ChangeDefTypes;
					((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WriteValue(in *(List<int>?*)((UIntPtr)(&list2)));
				}
				span[10] = ((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WrittenCount;
				if (((CSubSkillOverride)(value)).Has((ExprUtility.Multiply((-1698596379), (-1555418321)))))
				{
					((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WriteValue(in *(CSubSkillParamOverride?*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref value.Param0)));
				}
				span[11] = ((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WrittenCount;
				if (((CSubSkillOverride)(value)).Has((12)))
				{
					((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WriteValue(in *(CSubSkillParamOverride?*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref value.Param1)));
				}
				span[12] = ((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WrittenCount;
				if (((CSubSkillOverride)(value)).Has((13)))
				{
					((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WriteValue(in *(CSubSkillParamOverride?*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref value.Param2)));
				}
				span[13] = ((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WrittenCount;
				FP fP;
				if (((CSubSkillOverride)(value)).Has((ExprUtility.Add((1343776737), (-1343776723)))))
				{
					fP = ((CSubSkill)(((CSubSkillOverride)(value)).Values)).EffectOffsetX;
					((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WriteValue(in *(FP*)((UIntPtr)(&fP)));
				}
				span[14] = ((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WrittenCount;
				if (((CSubSkillOverride)(value)).Has((0x7FE0CA88 ^ 2145438343)))
				{
					fP = ((CSubSkill)(((CSubSkillOverride)(value)).Values)).EffectOffsetY;
					((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WriteValue(in *(FP*)((UIntPtr)(&fP)));
				}
				span[0x7FE0CA88 ^ 2145438343] = ((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WrittenCount;
				if (((CSubSkillOverride)(value)).Has((16)))
				{
					fP = ((CSubSkill)(((CSubSkillOverride)(value)).Values)).EffectOffsetZ;
					((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WriteValue(in *(FP*)((UIntPtr)(&fP)));
				}
				span[16] = ((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WrittenCount;
				if (((CSubSkillOverride)(value)).Has((17)))
				{
					bool flag = ((CSubSkill)(((CSubSkillOverride)(value)).Values)).EffectIgnoreHitbox;
					((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WriteValue(in *(bool*)((UIntPtr)(&flag)));
				}
				span[17] = ((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WrittenCount;
				if (((CSubSkillOverride)(value)).Has((18)))
				{
					List<cfg.common.BParam> list3 = ((CSubSkill)(((CSubSkillOverride)(value)).Values)).Args;
					((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WriteValue(in *(List<cfg.common.BParam>?*)((UIntPtr)(&list3)));
				}
				span[18] = ((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WrittenCount;
				if (((CSubSkillOverride)(value)).Has((19)))
				{
					num = ((CSubSkill)(((CSubSkillOverride)(value)).Values)).DmgType;
					((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WriteValue(in *(int*)((UIntPtr)(&num)));
				}
				span[19] = ((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WrittenCount;
				((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->Flush();
				writer.WriteObjectHeader((byte)ExprUtility.Multiply((-875938825), (1760768908)));
				int num2 = 0;
				for (int j = ExprUtility.Multiply((-1691519837), (0)); j <= 19; j += ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					int x = span[j] - num2;
					writer.WriteVarInt(x);
					num2 = span[j];
				}
				writer2.WriteToAndReset(ref writer);
			}
			finally
			{
				ReusableLinkedArrayBufferWriterPool.Return((ReusableLinkedArrayBufferWriter)(writer2));
			}
		}

		[Preserve]
		public unsafe override void Deserialize(ref MemoryPackReader reader, ref CSubSkillOverride value)
		{
			int num = 42;
			Span<int> span = default;
			int num2 = default;
			byte b = default;
			int num7 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					if (span[4] != 0)
					{
						num = 23;
						break;
					}
					goto IL_084b;
				case 28:
				{
					int num10 = ((CSubSkill)(((CSubSkillOverride)(value)).Values)).EffectAngleX;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref num10);
					((CSubSkill)(((CSubSkillOverride)(value)).Values)).EffectAngleX = (num10);
					((CSubSkillOverride)(value)).Set((6));
					goto IL_0b07;
				}
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->Advance((span[num2]));
					num2 += 1;
					goto IL_0512;
				case 43:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) < b)
					{
						num = 14;
						break;
					}
					goto IL_073f;
				case 54:
					num7 = ExprUtility.Multiply((-875938825), (1760768908));
					goto IL_052a;
				case 61:
					if (span[8] != 0)
					{
						num = 47;
						break;
					}
					goto IL_040f;
				case 18:
				{
					int num11 = ((CSubSkill)(((CSubSkillOverride)(value)).Values)).BreakParryHitTimes;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref num11);
					((CSubSkill)(((CSubSkillOverride)(value)).Values)).BreakParryHitTimes = (num11);
					((CSubSkillOverride)(value)).Set((3));
					goto IL_0e15;
				}
				case 32:
					value = new CSubSkillOverride();
					goto IL_0dc8;
				case 63:
					if (span[16] != 0)
					{
						num = 27;
						break;
					}
					goto IL_0f2b;
				case 31:
					if (10 < b)
					{
						num = 0;
						break;
					}
					goto IL_03df;
				case 13:
				{
					cfg.skill.ESkillBindType eSkillBindType = ((CSubSkill)(((CSubSkillOverride)(value)).Values)).SkillTag;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref eSkillBindType);
					((CSubSkill)(((CSubSkillOverride)(value)).Values)).SkillTag = (cfg.skill.ESkillBindType)((int)eSkillBindType);
					((CSubSkillOverride)(value)).Set((ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_03f7;
				}
				case 17:
					if (11 < b)
					{
						num = 22;
						break;
					}
					goto IL_0427;
				case 2:
				{
					CSubSkillParamOverride param2 = value.Param1;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref param2);
					value.Param1 = param2;
					((CSubSkillOverride)(value)).Set((12));
					goto IL_073f;
				}
				case 39:
					if (span[ExprUtility.Multiply((-1691519837), (0))] != 0)
					{
						num = 67;
						break;
					}
					goto IL_0f1f;
				case 45:
					span[num3] = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadVarIntInt32();
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0c65;
				case 68:
				{
					int num5 = ((CSubSkill)(((CSubSkillOverride)(value)).Values)).EffectAngleY;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref num5);
					((CSubSkill)(((CSubSkillOverride)(value)).Values)).EffectAngleY = (num5);
					((CSubSkillOverride)(value)).Set((7));
					goto IL_0403;
				}
				case 33:
					if (13 < b)
					{
						num = 62;
						break;
					}
					goto IL_0a77;
				case 34:
					if (span[19] != 0)
					{
						num = 6;
						break;
					}
					goto IL_03ad;
				case 44:
					if (span[6] != 0)
					{
						num = 28;
						break;
					}
					goto IL_0b07;
				case 60:
					if (span[14] != 0)
					{
						num = 25;
						break;
					}
					goto IL_08af;
				case 7:
					if (span[3] != 0)
					{
						num = 18;
						break;
					}
					goto IL_0e15;
				case 56:
				{
					FP fP3 = ((CSubSkill)(((CSubSkillOverride)(value)).Values)).EffectOffsetY;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref fP3);
					((CSubSkill)(((CSubSkillOverride)(value)).Values)).EffectOffsetY = (fP3);
					((CSubSkillOverride)(value)).Set((0x7FE0CA88 ^ 2145438343));
					goto IL_06a5;
				}
				case 25:
				{
					FP fP2 = ((CSubSkill)(((CSubSkillOverride)(value)).Values)).EffectOffsetX;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref fP2);
					((CSubSkill)(((CSubSkillOverride)(value)).Values)).EffectOffsetX = (fP2);
					((CSubSkillOverride)(value)).Set((ExprUtility.Add((1343776737), (-1343776723))));
					goto IL_08af;
				}
				case 70:
				{
					CSubSkillParamOverride param3 = value.Param0;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref param3);
					value.Param0 = param3;
					((CSubSkillOverride)(value)).Set((ExprUtility.Multiply((-1698596379), (-1555418321))));
					goto IL_0427;
				}
				case 58:
				{
					List<cfg.skill.EDodgeType> list3 = ((CSubSkill)(((CSubSkillOverride)(value)).Values)).DodgeTypes;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list3);
					((CSubSkill)(((CSubSkillOverride)(value)).Values)).DodgeTypes = (List<cfg.skill.EDodgeType>)(list3);
					((CSubSkillOverride)(value)).Set((9));
					goto IL_07e0;
				}
				case 16:
					if (9 < b)
					{
						num = 5;
						break;
					}
					goto IL_07e0;
				case 46:
					if (ExprUtility.Add((1343776737), (-1343776723)) < b)
					{
						num = 60;
						break;
					}
					goto IL_08af;
				case 29:
					if (17 < b)
					{
						num = 35;
						break;
					}
					goto IL_058e;
				case 27:
				{
					FP fP = ((CSubSkill)(((CSubSkillOverride)(value)).Values)).EffectOffsetZ;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref fP);
					((CSubSkill)(((CSubSkillOverride)(value)).Values)).EffectOffsetZ = (fP);
					((CSubSkillOverride)(value)).Set((16));
					goto IL_0f2b;
				}
				case 59:
					if (span[7] != 0)
					{
						num = 68;
						break;
					}
					goto IL_0403;
				case 62:
					if (span[13] != 0)
					{
						num = 66;
						break;
					}
					goto IL_0a77;
				case 48:
					value = null;
					return;
				case 14:
					if (span[ExprUtility.Xor((-2121671537), (-2121671549))] != 0)
					{
						num = 2;
						break;
					}
					goto IL_073f;
				case 9:
					if (value == null)
					{
						num = 32;
						break;
					}
					goto IL_0dc8;
				case 38:
					if (span[18] != 0)
					{
						num = 12;
						break;
					}
					goto IL_04d2;
				case 0:
					if (span[10] != 0)
					{
						num = 3;
						break;
					}
					goto IL_03df;
				case 64:
					if (16 < b)
					{
						num = 63;
						break;
					}
					goto IL_0f2b;
				case 30:
					if (7 < b)
					{
						num = 59;
						break;
					}
					goto IL_0403;
				case 20:
					if ((0x7FE0CA88 ^ 2145438343) < b)
					{
						num = 15;
						break;
					}
					goto IL_06a5;
				case 40:
				{
					cfg.skill.EMoveType eMoveType = ((CSubSkill)(((CSubSkillOverride)(value)).Values)).MoveType;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref eMoveType);
					((CSubSkill)(((CSubSkillOverride)(value)).Values)).MoveType = (cfg.skill.EMoveType)((int)eMoveType);
					((CSubSkillOverride)(value)).Set((2));
					goto IL_0699;
				}
				case 22:
					if (span[ExprUtility.Multiply((-1698596379), (-1555418321))] != 0)
					{
						num = 70;
						break;
					}
					goto IL_0427;
				case 1:
				{
					int num9 = b;
					span = new Span<int>(stackalloc byte[(int)checked(unchecked((nuint)(uint)num9) * unchecked((nuint)ExprUtility.Add((2018297415), (-2018297411))))], num9);
					num3 = 0;
					goto IL_0c65;
				}
				case 53:
					if (ExprUtility.Add((2018297415), (-2018297411)) < b)
					{
						num = 11;
						break;
					}
					goto IL_084b;
				case 41:
					if (num7 < b)
					{
						num = 69;
						break;
					}
					return;
				case 65:
					if (num2 < 6)
					{
						num = 4;
						break;
					}
					goto IL_0833;
				case 49:
					if (18 < b)
					{
						num = 38;
						break;
					}
					goto IL_04d2;
				case 8:
					if (6 < b)
					{
						num = 44;
						break;
					}
					goto IL_0b07;
				case 3:
				{
					List<int> list2 = ((CSubSkill)(((CSubSkillOverride)(value)).Values)).ChangeDefTypes;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list2);
					((CSubSkill)(((CSubSkillOverride)(value)).Values)).ChangeDefTypes = (List<int>)(list2);
					((CSubSkillOverride)(value)).Set((10));
					goto IL_03df;
				}
				case 4:
					if (num2 < b)
					{
						num = 37;
						break;
					}
					goto IL_0833;
				case 12:
				{
					List<cfg.common.BParam> list = ((CSubSkill)(((CSubSkillOverride)(value)).Values)).Args;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					((CSubSkill)(((CSubSkillOverride)(value)).Values)).Args = (List<cfg.common.BParam>)(list);
					((CSubSkillOverride)(value)).Set((18));
					goto IL_04d2;
				}
				case 23:
				{
					int num8 = ((CSubSkill)(((CSubSkillOverride)(value)).Values)).DmgPerHit;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref num8);
					((CSubSkill)(((CSubSkillOverride)(value)).Values)).DmgPerHit = (num8);
					((CSubSkillOverride)(value)).Set((4));
					goto IL_084b;
				}
				case 19:
					if (8 < b)
					{
						num = 61;
						break;
					}
					goto IL_040f;
				case 55:
					if (19 < b)
					{
						num = 34;
						break;
					}
					goto IL_03ad;
				default:
					num = (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b) ? 1 : 48);
					break;
				case 67:
				{
					string text = ((CSubSkill)(((CSubSkillOverride)(value)).Values)).Name;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref text);
					((CSubSkill)(((CSubSkillOverride)(value)).Values)).Name = (string)(text);
					((CSubSkillOverride)(value)).Set((0));
					goto IL_0f1f;
				}
				case 69:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->Advance((span[num7]));
					num7 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_052a;
				case 36:
					((CSubSkillOverride)(value)).Reset();
					if (0 < b)
					{
						num = 39;
						break;
					}
					goto IL_0f1f;
				case 24:
					if (2 < b)
					{
						num = 50;
						break;
					}
					goto IL_0699;
				case 47:
				{
					int num6 = ((CSubSkill)(((CSubSkillOverride)(value)).Values)).EffectAngleZ;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref num6);
					((CSubSkill)(((CSubSkillOverride)(value)).Values)).EffectAngleZ = (num6);
					((CSubSkillOverride)(value)).Set((8));
					goto IL_040f;
				}
				case 26:
				{
					bool flag = ((CSubSkill)(((CSubSkillOverride)(value)).Values)).EffectIgnoreHitbox;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref flag);
					((CSubSkill)(((CSubSkillOverride)(value)).Values)).EffectIgnoreHitbox = ((flag ? ((byte)1) : ((byte)0))) != 0;
					((CSubSkillOverride)(value)).Set((17));
					goto IL_058e;
				}
				case 51:
					if ((1) < b)
					{
						num = 57;
						break;
					}
					goto IL_03f7;
				case 52:
					if (3 < b)
					{
						num = 7;
						break;
					}
					goto IL_0e15;
				case 50:
					if (span[2] != 0)
					{
						num = 40;
						break;
					}
					goto IL_0699;
				case 57:
					if (span[1] != 0)
					{
						num = 13;
						break;
					}
					goto IL_03f7;
				case 6:
				{
					int num4 = ((CSubSkill)(((CSubSkillOverride)(value)).Values)).DmgType;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref num4);
					((CSubSkill)(((CSubSkillOverride)(value)).Values)).DmgType = (num4);
					((CSubSkillOverride)(value)).Set((19));
					goto IL_03ad;
				}
				case 15:
					if (span[0x7FE0CA88 ^ 2145438343] != 0)
					{
						num = 56;
						break;
					}
					goto IL_06a5;
				case 66:
				{
					CSubSkillParamOverride param = value.Param2;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref param);
					value.Param2 = param;
					((CSubSkillOverride)(value)).Set((13));
					goto IL_0a77;
				}
				case 35:
					if (span[17] != 0)
					{
						num = 26;
						break;
					}
					goto IL_058e;
				case 5:
					if (span[9] != 0)
					{
						num = 58;
						break;
					}
					goto IL_07e0;
				case 10:
					num = ((num3 < b) ? 45 : 9);
					break;
				case 21:
					{
						num2 = 5;
						goto IL_0512;
					}
					IL_084b:
					num = 21;
					break;
					IL_03ad:
					num = 54;
					break;
					IL_073f:
					num = 33;
					break;
					IL_0a77:
					num = 46;
					break;
					IL_0403:
					num = 19;
					break;
					IL_0c65:
					num = 10;
					break;
					IL_0f1f:
					num = 51;
					break;
					IL_0512:
					num = 65;
					break;
					IL_0427:
					num = 43;
					break;
					IL_0833:
					num = 8;
					break;
					IL_03f7:
					num = 24;
					break;
					IL_0699:
					num = 52;
					break;
					IL_03df:
					num = 17;
					break;
					IL_0b07:
					num = 30;
					break;
					IL_0f2b:
					num = 29;
					break;
					IL_04d2:
					num = 55;
					break;
					IL_0dc8:
					num = 36;
					break;
					IL_0e15:
					num = 53;
					break;
					IL_058e:
					num = 49;
					break;
					IL_040f:
					num = 16;
					break;
					IL_07e0:
					num = 31;
					break;
					IL_06a5:
					num = 64;
					break;
					IL_052a:
					num = 41;
					break;
					IL_08af:
					num = 20;
					break;
				}
			}
		}
	}
}
