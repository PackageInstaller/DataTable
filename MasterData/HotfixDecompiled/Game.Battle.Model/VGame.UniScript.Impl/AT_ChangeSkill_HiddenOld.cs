namespace VGame.UniScript.Impl
{
	[Name("换人技_旧角色消失", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_ChangeSkill_HiddenOld : SimpleTask, IMemoryPackable<AT_ChangeSkill_HiddenOld>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_ChangeSkill_HiddenOldFormatter : MemoryPackFormatter<AT_ChangeSkill_HiddenOld>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ChangeSkill_HiddenOld value)
			{
				AT_ChangeSkill_HiddenOld.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_ChangeSkill_HiddenOld value)
			{
				AT_ChangeSkill_HiddenOld.Deserialize(ref reader, ref value);
			}
		}

		static AT_ChangeSkill_HiddenOld()
		{
			AT_ChangeSkill_HiddenOld.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2263_default;
			__obf_state_2263_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_ChangeSkill_HiddenOld>())
				{
					goto __obf_state_2263_2;
				}
				goto IL_0042;
			__obf_state_2263_0:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_ChangeSkill_HiddenOld[]>())
				{
					goto __obf_state_2263_1;
				}
				return;
			__obf_state_2263_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_ChangeSkill_HiddenOld[]>)(new ArrayFormatter<AT_ChangeSkill_HiddenOld>()));
				return;
			__obf_state_2263_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_ChangeSkill_HiddenOld>)(new AT_ChangeSkill_HiddenOldFormatter()));
					goto IL_0042;
				}
			IL_0042:
				goto __obf_state_2263_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ChangeSkill_HiddenOld? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (1) : (1));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_ChangeSkill_HiddenOld? value)
		{
			int num = 19;
			bool isUserDisabled = default;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			AT_ChangeSkill_HiddenOld aT_ChangeSkill_HiddenOld = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					goto IL_0142;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = ((!MemoryPackSerializer.release) ? 5 : 18);
					}
					else
					{
						num = 13;
					}
					break;
				case 18:
					num2 = 1;
					goto IL_0318;
				case 24:
					b2 = (byte)num3;
					num = ((b == b2) ? 11 : 2);
					break;
				case 8:
					return;
				case 12:
					value._isUserDisabled = isUserDisabled;
					goto IL_00af;
				case 22:
					if ((1) <= b)
					{
						num = 12;
						break;
					}
					goto IL_00af;
				case 5:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0318;
				case 11:
					num = ((value == null) ? 23 : 10);
					break;
				case 9:
					if (value == null)
					{
						goto IL_0142;
					}
					goto IL_02fa;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
					}
					goto IL_00ea;
				case 21:
					num = ((value != null) ? 17 : 15);
					break;
				case 17:
					isUserDisabled = value._isUserDisabled;
					goto IL_01ae;
				case 2:
					num = ((b > b2) ? 4 : 21);
					break;
				case 4:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_ChangeSkill_HiddenOld)), ((b2)), ((b)));
					goto IL_00af;
				case 6:
					value._isUserDisabled = isUserDisabled;
					goto IL_00af;
				case 15:
					isUserDisabled = (byte)(0) != 0;
					goto IL_01ae;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					_ = 1;
					goto IL_00ea;
				case 0:
					value._isUserDisabled = isUserDisabled;
					goto IL_00af;
				case 14:
					if ((1) <= b)
					{
						num = 6;
						break;
					}
					goto IL_00af;
				case 16:
				{
					AT_ChangeSkill_HiddenOld? obj = value;
					if (obj == null)
					{
						aT_ChangeSkill_HiddenOld = obj;
						num = 8;
					}
					else
					{
						aT_ChangeSkill_HiddenOld = obj;
						num = 20;
					}
					break;
				}
				case 10:
					isUserDisabled = value._isUserDisabled;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					goto IL_02fa;
				case 1:
					value = new AT_ChangeSkill_HiddenOld();
					num = ((!MemoryPackSerializer.release) ? 22 : 14);
					break;
				case 13:
					value = null;
					goto IL_00af;
				case 20:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_ChangeSkill_HiddenOld)).OnAfterDeserialize();
						return;
					}
					IL_02fa:
					num = 0;
					break;
					IL_0318:
					num3 = num2;
					num = 24;
					break;
					IL_01ae:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 7 : 3);
						break;
					}
					goto IL_00ea;
					IL_00af:
					num = 16;
					break;
					IL_0142:
					num = 1;
					break;
					IL_00ea:
					num = 9;
					break;
				}
			}
		}
	}
}
