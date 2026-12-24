namespace VGame.UniScript.Impl
{
	[Name("设置下一个技能", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_SetNextSkill : SimpleTask, IMemoryPackable<AT_SetNextSkill>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_SetNextSkillFormatter : MemoryPackFormatter<AT_SetNextSkill>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SetNextSkill value)
			{
				AT_SetNextSkill.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_SetNextSkill value)
			{
				AT_SetNextSkill.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("SkillID")]
		[MemoryPackOrder(0)]
		public int SkillID;

		static AT_SetNextSkill()
		{
			AT_SetNextSkill.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2300_default;
			__obf_state_2300_1:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_SetNextSkill[]>())
				{
					goto __obf_state_2300_3;
				}
				return;
			__obf_state_2300_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SetNextSkill>)(new AT_SetNextSkillFormatter()));
				goto IL_0026;
			__obf_state_2300_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_SetNextSkill>())
				{
					goto __obf_state_2300_2;
				}
				goto IL_0026;
			__obf_state_2300_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SetNextSkill[]>)(new ArrayFormatter<AT_SetNextSkill>()));
					return;
				}
			IL_0026:
				goto __obf_state_2300_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SetNextSkill? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.SkillID);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_SetNextSkill? value)
		{
			int num = 21;
			AT_SetNextSkill aT_SetNextSkill = default;
			int skillID = default;
			bool isUserDisabled = default;
			byte b2 = default;
			byte b = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					AT_SetNextSkill? obj = value;
					if (obj == null)
					{
						aT_SetNextSkill = obj;
						num = 16;
					}
					else
					{
						aT_SetNextSkill = obj;
						num = 15;
					}
					break;
				}
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out skillID);
					_ = 2;
					goto IL_0110;
				case 13:
					value.SkillID = skillID;
					goto IL_0173;
				case 18:
					isUserDisabled = value._isUserDisabled;
					skillID = value.SkillID;
					goto IL_03c3;
				case 11:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b2)
					{
						num = 7;
						break;
					}
					goto IL_028f;
				case 20:
					value._isUserDisabled = isUserDisabled;
					goto IL_01bb;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out skillID);
					if (b2 != 2)
					{
					}
					goto IL_0110;
				case 3:
					num = ((value == null) ? 25 : 18);
					break;
				case 25:
					isUserDisabled = (byte)(0) != 0;
					skillID = 0;
					goto IL_03c3;
				case 22:
					value.SkillID = skillID;
					goto IL_0173;
				case 17:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_SetNextSkill)), ((b)), ((b2)));
					goto IL_0173;
				case 24:
					isUserDisabled = value._isUserDisabled;
					skillID = value.SkillID;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out skillID);
					goto IL_040e;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b2 != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 28;
						break;
					}
					goto IL_0110;
				case 12:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b2)
					{
						num = 20;
						break;
					}
					goto IL_01bb;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int>(out isUserDisabled, out skillID);
					goto IL_014d;
				case 27:
					if (value == null)
					{
						goto IL_014d;
					}
					goto IL_040e;
				case 23:
					value = null;
					goto IL_0173;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b2 != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 9;
						break;
					}
					goto IL_0110;
				case 19:
					num = ((b2 <= b) ? 3 : 17);
					break;
				case 7:
					value._isUserDisabled = isUserDisabled;
					goto IL_028f;
				case 26:
					num = ((value != null) ? 24 : 6);
					break;
				case 16:
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b2))
					{
						num2 = (MemoryPackSerializer.release ? 2 : 2);
						num = 14;
					}
					else
					{
						num = 23;
					}
					break;
				case 8:
					value._isUserDisabled = isUserDisabled;
					value.SkillID = skillID;
					goto IL_0173;
				case 5:
					if (2 <= b2)
					{
						num = 13;
						break;
					}
					goto IL_0173;
				case 1:
					if (2 <= b2)
					{
						num = 22;
						break;
					}
					goto IL_0173;
				case 14:
					b = (byte)num2;
					num = ((b2 != b) ? 19 : 26);
					break;
				case 2:
					value = new AT_SetNextSkill();
					num = ((!MemoryPackSerializer.release) ? 11 : 12);
					break;
				case 15:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_SetNextSkill)).OnAfterDeserialize();
						return;
					}
					IL_040e:
					num = 8;
					break;
					IL_01bb:
					num = 1;
					break;
					IL_0173:
					num = 0;
					break;
					IL_028f:
					num = 5;
					break;
					IL_03c3:
					if (b2 != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 10 : 4);
						break;
					}
					goto IL_0110;
					IL_014d:
					num = 2;
					break;
					IL_0110:
					num = 27;
					break;
				}
			}
		}
	}
}
