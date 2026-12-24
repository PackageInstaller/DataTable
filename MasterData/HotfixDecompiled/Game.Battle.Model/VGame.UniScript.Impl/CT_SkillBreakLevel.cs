namespace VGame.UniScript.Impl
{
	[Name("打断优先级", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class CT_SkillBreakLevel : ConditionTask, IMemoryPackable<CT_SkillBreakLevel>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_SkillBreakLevelFormatter : MemoryPackFormatter<CT_SkillBreakLevel>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_SkillBreakLevel value)
			{
				CT_SkillBreakLevel.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_SkillBreakLevel value)
			{
				CT_SkillBreakLevel.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("checkActionType")]
		[MemoryPackOrder(0)]
		[Name("状态类型", 0)]
		public cfg.action.EActionType checkActionType;

		static CT_SkillBreakLevel()
		{
			CT_SkillBreakLevel.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2060_default;
			__obf_state_2060_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CT_SkillBreakLevel>())
				{
					goto __obf_state_2060_1;
				}
				goto IL_00b1;
			__obf_state_2060_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.action.EActionType>)(new UnmanagedFormatter<cfg.action.EActionType>()));
				return;
			__obf_state_2060_0:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.action.EActionType>())
				{
					goto __obf_state_2060_4;
				}
				return;
			__obf_state_2060_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CT_SkillBreakLevel[]>)(new ArrayFormatter<CT_SkillBreakLevel>()));
				goto IL_003c;
			__obf_state_2060_5:
				if (!MemoryPackFormatterProvider.IsRegistered<CT_SkillBreakLevel[]>())
				{
					goto __obf_state_2060_3;
				}
				goto IL_003c;
			__obf_state_2060_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CT_SkillBreakLevel>)(new CT_SkillBreakLevelFormatter()));
					goto IL_00b1;
				}
			IL_003c:
				goto __obf_state_2060_0;
			IL_00b1:
				goto __obf_state_2060_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_SkillBreakLevel? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert, in value.checkActionType);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_SkillBreakLevel? value)
		{
			int num = 33;
			cfg.action.EActionType eActionType = default;
			byte b = default;
			bool invert = default;
			byte b2 = default;
			int num2 = default;
			bool isUserDisabled = default;
			CT_SkillBreakLevel cT_SkillBreakLevel = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					value.checkActionType = eActionType;
					goto IL_01ac;
				case 9:
					if (2 <= b)
					{
						num = 17;
						break;
					}
					goto IL_04dc;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.action.EActionType>(out eActionType);
					_ = 3;
					goto IL_02b7;
				case 5:
					num = ((value != null) ? 10 : 15);
					break;
				case 17:
					value.Invert = invert;
					goto IL_04dc;
				case 3:
					num = ((b > b2) ? 30 : 5);
					break;
				case 12:
					return;
				case 22:
					num = ((value != null) ? 23 : 28);
					break;
				case 13:
					if (value == null)
					{
						goto IL_0236;
					}
					goto IL_03ea;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.action.EActionType>(out eActionType);
					if (b != 3)
					{
					}
					goto IL_02b7;
				case 27:
					if (2 <= b)
					{
						num = 24;
						break;
					}
					goto IL_020d;
				case 20:
					value.checkActionType = eActionType;
					goto IL_01ac;
				case 21:
					b2 = (byte)num2;
					num = ((b == b2) ? 22 : 3);
					break;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 34;
						break;
					}
					goto IL_02b7;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 16;
						break;
					}
					goto IL_02b7;
				case 14:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.checkActionType = eActionType;
					goto IL_01ac;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 6;
						break;
					}
					goto IL_02b7;
				case 30:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_SkillBreakLevel)), ((b2)), ((b)));
					goto IL_01ac;
				case 15:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)(0) != 0;
					eActionType = (cfg.action.EActionType)(0);
					goto IL_043a;
				case 7:
					if (3 <= b)
					{
						num = 20;
						break;
					}
					goto IL_01ac;
				case 23:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					eActionType = value.checkActionType;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.action.EActionType>(out eActionType);
					goto IL_03ea;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = ((!MemoryPackSerializer.release) ? 3 : 3);
						num = 21;
					}
					else
					{
						num = 11;
					}
					break;
				case 25:
					value._isUserDisabled = isUserDisabled;
					goto IL_03c6;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, cfg.action.EActionType>(out isUserDisabled, out invert, out eActionType);
					goto IL_0236;
				case 31:
					if (3 <= b)
					{
						num = 1;
						break;
					}
					goto IL_01ac;
				case 32:
					value._isUserDisabled = isUserDisabled;
					goto IL_00e2;
				case 10:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					eActionType = value.checkActionType;
					goto IL_043a;
				case 24:
					value.Invert = invert;
					goto IL_020d;
				case 19:
					value = new CT_SkillBreakLevel();
					num = (MemoryPackSerializer.release ? 29 : 26);
					break;
				case 26:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 32;
						break;
					}
					goto IL_00e2;
				case 29:
					if ((1) <= b)
					{
						num = 25;
						break;
					}
					goto IL_03c6;
				case 8:
				{
					CT_SkillBreakLevel? obj = value;
					if (obj == null)
					{
						cT_SkillBreakLevel = obj;
						num = 12;
					}
					else
					{
						cT_SkillBreakLevel = obj;
						num = 4;
					}
					break;
				}
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 18;
						break;
					}
					goto IL_02b7;
				case 11:
					value = null;
					goto IL_01ac;
				case 4:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_SkillBreakLevel)).OnAfterDeserialize();
						return;
					}
					IL_04dc:
					num = 31;
					break;
					IL_00e2:
					num = 27;
					break;
					IL_03c6:
					num = 9;
					break;
					IL_020d:
					num = 7;
					break;
					IL_03ea:
					num = 14;
					break;
					IL_0236:
					num = 19;
					break;
					IL_043a:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 2 : 0);
						break;
					}
					goto IL_02b7;
					IL_02b7:
					num = 13;
					break;
					IL_01ac:
					num = 8;
					break;
				}
			}
		}
	}
}
