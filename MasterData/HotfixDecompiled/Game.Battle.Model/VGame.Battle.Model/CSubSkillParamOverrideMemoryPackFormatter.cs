namespace VGame.Battle.Model
{
	[Preserve]
	internal sealed class CSubSkillParamOverrideMemoryPackFormatter : MemoryPackFormatter<CSubSkillParamOverride>
	{
		[Preserve]
		public unsafe override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CSubSkillParamOverride value)
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			ReusableLinkedArrayBufferWriter writer2 = ReusableLinkedArrayBufferWriterPool.Rent();
			try
			{
				Span<int> span = new Span<int>(stackalloc byte[(int)(uint)(52)], 13);
				MemoryPackWriter<ReusableLinkedArrayBufferWriter> memoryPackWriter = new MemoryPackWriter<ReusableLinkedArrayBufferWriter>(ref writer2, writer.OptionalState);
				byte b = ((CSubSkillParamOverride)(value)).Mode;
				((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WriteValue(in *(byte*)((UIntPtr)(&b)));
				span[0] = ((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WrittenCount;
				if (((CSubSkillParamOverride)(value)).Has((1)))
				{
					cfg.skill.ESubSkillType eSubSkillType = ((CSubSkillParam)(((CSubSkillParamOverride)(value)).Values)).SubSkillType;
					((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WriteValue(in *(cfg.skill.ESubSkillType*)((UIntPtr)(&eSubSkillType)));
				}
				span[1] = ((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WrittenCount;
				if (((CSubSkillParamOverride)(value)).Has((2)))
				{
					cfg.skill.EAttackType eAttackType = ((CSubSkillParam)(((CSubSkillParamOverride)(value)).Values)).AttackType;
					((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WriteValue(in *(cfg.skill.EAttackType*)((UIntPtr)(&eAttackType)));
				}
				span[2] = ((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WrittenCount;
				if (((CSubSkillParamOverride)(value)).Has((3)))
				{
					cfg.skill.EAttackDirType eAttackDirType = ((CSubSkillParam)(((CSubSkillParamOverride)(value)).Values)).AttackDir;
					((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WriteValue(in *(cfg.skill.EAttackDirType*)((UIntPtr)(&eAttackDirType)));
				}
				span[3] = ((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WrittenCount;
				int num;
				if (((CSubSkillParamOverride)(value)).Has((4)))
				{
					num = ((CSubSkillParam)(((CSubSkillParamOverride)(value)).Values)).AttackPoint;
					((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WriteValue(in *(int*)((UIntPtr)(&num)));
				}
				span[4] = ((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WrittenCount;
				FP fP;
				if (((CSubSkillParamOverride)(value)).Has((5)))
				{
					fP = ((CSubSkillParam)(((CSubSkillParamOverride)(value)).Values)).PowerXz;
					((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WriteValue(in *(FP*)((UIntPtr)(&fP)));
				}
				span[5] = ((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WrittenCount;
				if (((CSubSkillParamOverride)(value)).Has((6)))
				{
					fP = ((CSubSkillParam)(((CSubSkillParamOverride)(value)).Values)).PowerY;
					((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WriteValue(in *(FP*)((UIntPtr)(&fP)));
				}
				span[6] = ((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WrittenCount;
				if (((CSubSkillParamOverride)(value)).Has((7)))
				{
					fP = ((CSubSkillParam)(((CSubSkillParamOverride)(value)).Values)).DefenderFrictionAcceleration;
					((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WriteValue(in *(FP*)((UIntPtr)(&fP)));
				}
				span[7] = ((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WrittenCount;
				if (((CSubSkillParamOverride)(value)).Has((8)))
				{
					fP = ((CSubSkillParam)(((CSubSkillParamOverride)(value)).Values)).HurtPosCorrect;
					((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WriteValue(in *(FP*)((UIntPtr)(&fP)));
				}
				span[8] = ((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WrittenCount;
				if (((CSubSkillParamOverride)(value)).Has((9)))
				{
					num = ((CSubSkillParam)(((CSubSkillParamOverride)(value)).Values)).AttackFreezeFrames;
					((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WriteValue(in *(int*)((UIntPtr)(&num)));
				}
				span[9] = ((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WrittenCount;
				if (((CSubSkillParamOverride)(value)).Has((ExprUtility.Add((-201418147), (201418157)))))
				{
					num = ((CSubSkillParam)(((CSubSkillParamOverride)(value)).Values)).HurtFreezeFrames;
					((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WriteValue(in *(int*)((UIntPtr)(&num)));
				}
				span[10] = ((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WrittenCount;
				if (((CSubSkillParamOverride)(value)).Has((ExprUtility.Multiply((-1698596379), (-1555418321)))))
				{
					fP = ((CSubSkillParam)(((CSubSkillParamOverride)(value)).Values)).StiffRate;
					((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WriteValue(in *(FP*)((UIntPtr)(&fP)));
				}
				span[11] = ((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WrittenCount;
				if (((CSubSkillParamOverride)(value)).Has((12)))
				{
					num = ((CSubSkillParam)(((CSubSkillParamOverride)(value)).Values)).CameraShakeId;
					((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WriteValue(in *(int*)((UIntPtr)(&num)));
				}
				span[12] = ((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->WrittenCount;
				((MemoryPackWriter<ReusableLinkedArrayBufferWriter>*)((nint)(&memoryPackWriter)))->Flush();
				writer.WriteObjectHeader((byte)13);
				int num2 = 0;
				for (int i = 0; i <= ExprUtility.Xor((-2121671537), (-2121671549)); i += ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					int x = ExprUtility.Subtract((span[i]), (num2));
					writer.WriteVarInt(x);
					num2 = span[i];
				}
				writer2.WriteToAndReset(ref writer);
			}
			finally
			{
				ReusableLinkedArrayBufferWriterPool.Return((ReusableLinkedArrayBufferWriter)(writer2));
			}
		}

		[Preserve]
		public unsafe override void Deserialize(ref MemoryPackReader reader, ref CSubSkillParamOverride value)
		{
			int num = 3;
			Span<int> span = default;
			byte b = default;
			int num2 = default;
			int num5 = default;
			while (true)
			{
				switch (num)
				{
				case 21:
				{
					FP fP2 = ((CSubSkillParam)(((CSubSkillParamOverride)(value)).Values)).HurtPosCorrect;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref fP2);
					((CSubSkillParam)(((CSubSkillParamOverride)(value)).Values)).HurtPosCorrect = (fP2);
					((CSubSkillParamOverride)(value)).Set((8));
					goto IL_068b;
				}
				case 37:
					if (span[8] != 0)
					{
						num = 21;
						continue;
					}
					goto IL_068b;
				case 44:
					if ((12) < b)
					{
						num = 28;
						continue;
					}
					goto IL_022c;
				case 39:
				{
					int num8 = b;
					span = new Span<int>(stackalloc byte[(int)checked(unchecked((nuint)(uint)num8) * unchecked((nuint)(4)))], num8);
					num2 = 0;
					goto IL_0a0d;
				}
				case 45:
				{
					int num7 = ((CSubSkillParam)(((CSubSkillParamOverride)(value)).Values)).HurtFreezeFrames;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref num7);
					((CSubSkillParam)(((CSubSkillParamOverride)(value)).Values)).HurtFreezeFrames = (num7);
					((CSubSkillParamOverride)(value)).Set((ExprUtility.Add((-201418147), (201418157))));
					goto IL_06f0;
				}
				case 9:
					if (2 < b)
					{
						num = 26;
						continue;
					}
					goto IL_06fc;
				case 5:
				{
					int num3 = ((CSubSkillParam)(((CSubSkillParamOverride)(value)).Values)).AttackFreezeFrames;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref num3);
					((CSubSkillParam)(((CSubSkillParamOverride)(value)).Values)).AttackFreezeFrames = (num3);
					((CSubSkillParamOverride)(value)).Set((9));
					goto IL_0207;
				}
				case 41:
					if (span[6] != 0)
					{
						num = 46;
						continue;
					}
					goto IL_0317;
				case 20:
					span[num2] = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadVarIntInt32();
					num2 += 1;
					goto IL_0a0d;
				case 4:
				{
					FP fP3 = ((CSubSkillParam)(((CSubSkillParamOverride)(value)).Values)).DefenderFrictionAcceleration;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref fP3);
					((CSubSkillParam)(((CSubSkillParamOverride)(value)).Values)).DefenderFrictionAcceleration = (fP3);
					((CSubSkillParamOverride)(value)).Set((7));
					goto IL_03aa;
				}
				case 15:
				{
					byte b2 = ((CSubSkillParamOverride)(value)).Mode;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref b2);
					((CSubSkillParamOverride)(value)).SetMode(((b2)));
					goto IL_0159;
				}
				case 24:
					if (value == null)
					{
						num = 0;
						continue;
					}
					goto IL_02ff;
				case 29:
					if (span[5] != 0)
					{
						num = 47;
						continue;
					}
					goto IL_088b;
				case 0:
					value = new CSubSkillParamOverride();
					goto IL_02ff;
				case 47:
				{
					FP fP = ((CSubSkillParam)(((CSubSkillParamOverride)(value)).Values)).PowerXz;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref fP);
					((CSubSkillParam)(((CSubSkillParamOverride)(value)).Values)).PowerXz = (fP);
					((CSubSkillParamOverride)(value)).Set((5));
					goto IL_088b;
				}
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->Advance((span[num5]));
					num5 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00d7;
				case 33:
					if (9 < b)
					{
						num = 8;
						continue;
					}
					goto IL_0207;
				default:
					num = (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b) ? 39 : 2);
					continue;
				case 22:
					num5 = 13;
					goto IL_00d7;
				case 26:
					if (span[2] != 0)
					{
						num = 14;
						continue;
					}
					goto IL_06fc;
				case 14:
				{
					cfg.skill.EAttackType eAttackType = ((CSubSkillParam)(((CSubSkillParamOverride)(value)).Values)).AttackType;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref eAttackType);
					((CSubSkillParam)(((CSubSkillParamOverride)(value)).Values)).AttackType = (cfg.skill.EAttackType)((int)eAttackType);
					((CSubSkillParamOverride)(value)).Set((2));
					goto IL_06fc;
				}
				case 46:
				{
					FP fP5 = ((CSubSkillParam)(((CSubSkillParamOverride)(value)).Values)).PowerY;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref fP5);
					((CSubSkillParam)(((CSubSkillParamOverride)(value)).Values)).PowerY = (fP5);
					((CSubSkillParamOverride)(value)).Set((6));
					goto IL_0317;
				}
				case 48:
					num = ((num2 >= b) ? 24 : 20);
					continue;
				case 42:
					if (span[4] != 0)
					{
						num = 30;
						continue;
					}
					goto IL_0872;
				case 40:
				{
					int num6 = ((CSubSkillParam)(((CSubSkillParamOverride)(value)).Values)).CameraShakeId;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref num6);
					((CSubSkillParam)(((CSubSkillParamOverride)(value)).Values)).CameraShakeId = (num6);
					((CSubSkillParamOverride)(value)).Set((ExprUtility.Xor((-2121671537), (-2121671549))));
					goto IL_022c;
				}
				case 23:
				{
					FP fP4 = ((CSubSkillParam)(((CSubSkillParamOverride)(value)).Values)).StiffRate;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref fP4);
					((CSubSkillParam)(((CSubSkillParamOverride)(value)).Values)).StiffRate = (fP4);
					((CSubSkillParamOverride)(value)).Set((11));
					break;
				}
				case 6:
					if (4 < b)
					{
						num = 42;
						continue;
					}
					goto IL_0872;
				case 19:
					if (num5 < b)
					{
						num = 12;
						continue;
					}
					return;
				case 30:
				{
					int num4 = ((CSubSkillParam)(((CSubSkillParamOverride)(value)).Values)).AttackPoint;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref num4);
					((CSubSkillParam)(((CSubSkillParamOverride)(value)).Values)).AttackPoint = (num4);
					((CSubSkillParamOverride)(value)).Set((4));
					goto IL_0872;
				}
				case 27:
					if (span[1] != 0)
					{
						num = 17;
						continue;
					}
					goto IL_02cc;
				case 36:
					if (8 < b)
					{
						num = 37;
						continue;
					}
					goto IL_068b;
				case 31:
					if (span[3] != 0)
					{
						num = 43;
						continue;
					}
					goto IL_0708;
				case 16:
					if (6 < b)
					{
						num = 41;
						continue;
					}
					goto IL_0317;
				case 10:
					if (3 < b)
					{
						num = 31;
						continue;
					}
					goto IL_0708;
				case 35:
					if (ExprUtility.Add((-201418147), (201418157)) < b)
					{
						num = 7;
						continue;
					}
					goto IL_06f0;
				case 13:
					if (span[0] != 0)
					{
						num = 15;
						continue;
					}
					goto IL_0159;
				case 25:
					if (5 < b)
					{
						num = 29;
						continue;
					}
					goto IL_088b;
				case 2:
					value = null;
					return;
				case 8:
					if (span[9] != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0207;
				case 1:
					if (7 < b)
					{
						num = 18;
						continue;
					}
					goto IL_03aa;
				case 28:
					if (span[12] != 0)
					{
						num = 40;
						continue;
					}
					goto IL_022c;
				case 7:
					if (span[10] != 0)
					{
						num = 45;
						continue;
					}
					goto IL_06f0;
				case 34:
					if (span[11] != 0)
					{
						num = 23;
						continue;
					}
					break;
				case 17:
				{
					cfg.skill.ESubSkillType eSubSkillType = ((CSubSkillParam)(((CSubSkillParamOverride)(value)).Values)).SubSkillType;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref eSubSkillType);
					((CSubSkillParam)(((CSubSkillParamOverride)(value)).Values)).SubSkillType = (cfg.skill.ESubSkillType)((int)eSubSkillType);
					((CSubSkillParamOverride)(value)).Set((ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_02cc;
				}
				case 11:
					if (11 < b)
					{
						num = 34;
						continue;
					}
					break;
				case 32:
					((CSubSkillParamOverride)(value)).Reset();
					if (b > 0)
					{
						num = 13;
						continue;
					}
					goto IL_0159;
				case 18:
					if (span[7] != 0)
					{
						num = 4;
						continue;
					}
					goto IL_03aa;
				case 38:
					if ((1) < b)
					{
						num = 27;
						continue;
					}
					goto IL_02cc;
				case 43:
					{
						cfg.skill.EAttackDirType eAttackDirType = ((CSubSkillParam)(((CSubSkillParamOverride)(value)).Values)).AttackDir;
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref eAttackDirType);
						((CSubSkillParam)(((CSubSkillParamOverride)(value)).Values)).AttackDir = (cfg.skill.EAttackDirType)((int)eAttackDirType);
						((CSubSkillParamOverride)(value)).Set((3));
						goto IL_0708;
					}
					IL_088b:
					num = 16;
					continue;
					IL_022c:
					num = 22;
					continue;
					IL_02ff:
					num = 32;
					continue;
					IL_0159:
					num = 38;
					continue;
					IL_03aa:
					num = 36;
					continue;
					IL_0708:
					num = 6;
					continue;
					IL_0317:
					num = 1;
					continue;
					IL_02cc:
					num = 9;
					continue;
					IL_0207:
					num = 35;
					continue;
					IL_068b:
					num = 33;
					continue;
					IL_0872:
					num = 25;
					continue;
					IL_06fc:
					num = 10;
					continue;
					IL_06f0:
					num = 11;
					continue;
					IL_0a0d:
					num = 48;
					continue;
					IL_00d7:
					num = 19;
					continue;
				}
				num = 44;
			}
		}
	}
}
