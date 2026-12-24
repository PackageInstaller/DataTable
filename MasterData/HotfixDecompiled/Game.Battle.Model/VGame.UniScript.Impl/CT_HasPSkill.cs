namespace VGame.UniScript.Impl
{
	[Name("是否存在被动技", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class CT_HasPSkill : ConditionTask, IMemoryPackable<CT_HasPSkill>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_HasPSkillFormatter : MemoryPackFormatter<CT_HasPSkill>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_HasPSkill value)
			{
				CT_HasPSkill.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_HasPSkill value)
			{
				CT_HasPSkill.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("psId")]
		[MemoryPackOrder(0)]
		[fsHideInInspector]
		public int pSkillId;

		static CT_HasPSkill()
		{
			CT_HasPSkill.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2057_default;
			__obf_state_2057_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CT_HasPSkill>)(new CT_HasPSkillFormatter()));
				goto IL_002f;
			__obf_state_2057_1:
				if (!MemoryPackFormatterProvider.IsRegistered<CT_HasPSkill[]>())
				{
					goto __obf_state_2057_2;
				}
				return;
			__obf_state_2057_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CT_HasPSkill>())
				{
					goto __obf_state_2057_0;
				}
				goto IL_002f;
			__obf_state_2057_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CT_HasPSkill[]>)(new ArrayFormatter<CT_HasPSkill>()));
					return;
				}
			IL_002f:
				goto __obf_state_2057_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_HasPSkill? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert, in value.pSkillId);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_HasPSkill? value)
		{
			int num = 3;
			int num2 = default;
			bool invert = default;
			byte b = default;
			bool isUserDisabled = default;
			byte b2 = default;
			CT_HasPSkill cT_HasPSkill = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 3;
					goto IL_0299;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 25;
						break;
					}
					goto IL_0299;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 17;
						break;
					}
					goto IL_0299;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 15;
						break;
					}
					goto IL_0299;
				case 26:
					if ((1) <= b)
					{
						num = 10;
						break;
					}
					goto IL_0231;
				case 11:
					value.pSkillId = num2;
					goto IL_0331;
				case 7:
					if (2 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0472;
				case 9:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					num2 = value.pSkillId;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_03f9;
				case 4:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_HasPSkill)), ((b2)), ((b)));
					goto IL_0331;
				case 12:
					if (2 <= b)
					{
						num = 24;
						break;
					}
					goto IL_044d;
				case 10:
					value._isUserDisabled = isUserDisabled;
					goto IL_0231;
				case 2:
				{
					CT_HasPSkill? obj = value;
					if (obj == null)
					{
						cT_HasPSkill = obj;
						num = 29;
					}
					else
					{
						cT_HasPSkill = obj;
						num = 23;
					}
					break;
				}
				case 22:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.pSkillId = num2;
					goto IL_0331;
				case 18:
					if (3 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0331;
				case 28:
					b2 = (byte)num3;
					num = ((b != b2) ? 16 : 30);
					break;
				case 33:
					value = null;
					goto IL_0331;
				case 5:
					if ((1) <= b)
					{
						num = 14;
						break;
					}
					goto IL_0209;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = (MemoryPackSerializer.release ? 3 : 3);
						num = 28;
					}
					else
					{
						num = 33;
					}
					break;
				case 31:
					if (value == null)
					{
						goto IL_02c6;
					}
					goto IL_03f9;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 3)
					{
					}
					goto IL_0299;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 13;
						break;
					}
					goto IL_0299;
				case 27:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)(0) != 0;
					num2 = 0;
					goto IL_02e5;
				case 8:
					num = ((value == null) ? 27 : 34);
					break;
				case 29:
					return;
				case 1:
					value = new CT_HasPSkill();
					num = (MemoryPackSerializer.release ? 26 : 5);
					break;
				case 30:
					num = ((value == null) ? 19 : 9);
					break;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, int>(out isUserDisabled, out invert, out num2);
					goto IL_02c6;
				case 16:
					num = ((b > b2) ? 4 : 8);
					break;
				case 34:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					num2 = value.pSkillId;
					goto IL_02e5;
				case 6:
					value.Invert = invert;
					goto IL_0472;
				case 20:
					if (3 <= b)
					{
						num = 11;
						break;
					}
					goto IL_0331;
				case 21:
					value.pSkillId = num2;
					goto IL_0331;
				case 24:
					value.Invert = invert;
					goto IL_044d;
				case 14:
					value._isUserDisabled = isUserDisabled;
					goto IL_0209;
				case 23:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_HasPSkill)).OnAfterDeserialize();
						return;
					}
					IL_0231:
					num = 7;
					break;
					IL_0299:
					num = 31;
					break;
					IL_02e5:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 0 : 32);
						break;
					}
					goto IL_0299;
					IL_044d:
					num = 20;
					break;
					IL_02c6:
					num = 1;
					break;
					IL_03f9:
					num = 22;
					break;
					IL_0472:
					num = 18;
					break;
					IL_0331:
					num = 2;
					break;
					IL_0209:
					num = 12;
					break;
				}
			}
		}
	}
}
