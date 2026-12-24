namespace VGame.UniScript.Impl
{
	[Name("换人技_激活新角色(一般配在旧角色上)", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_ChangeSkill_ShowNew : SimpleTask, IMemoryPackable<AT_ChangeSkill_ShowNew>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_ChangeSkill_ShowNewFormatter : MemoryPackFormatter<AT_ChangeSkill_ShowNew>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ChangeSkill_ShowNew value)
			{
				AT_ChangeSkill_ShowNew.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_ChangeSkill_ShowNew value)
			{
				AT_ChangeSkill_ShowNew.Deserialize(ref reader, ref value);
			}
		}

		static AT_ChangeSkill_ShowNew()
		{
			AT_ChangeSkill_ShowNew.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2264_default;
			__obf_state_2264_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_ChangeSkill_ShowNew>)(new AT_ChangeSkill_ShowNewFormatter()));
				goto IL_001e;
			__obf_state_2264_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_ChangeSkill_ShowNew[]>)(new ArrayFormatter<AT_ChangeSkill_ShowNew>()));
				return;
			__obf_state_2264_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_ChangeSkill_ShowNew>())
				{
					goto __obf_state_2264_2;
				}
				goto IL_001e;
			__obf_state_2264_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AT_ChangeSkill_ShowNew[]>())
					{
						goto __obf_state_2264_0;
					}
					return;
				}
			IL_001e:
				goto __obf_state_2264_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ChangeSkill_ShowNew? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (1) : ExprUtility.Xor((-2097817526), (-2097817525)));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_ChangeSkill_ShowNew? value)
		{
			int num = 7;
			bool isUserDisabled = default;
			AT_ChangeSkill_ShowNew aT_ChangeSkill_ShowNew = default;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 15:
					isUserDisabled = value._isUserDisabled;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					goto IL_031a;
				case 20:
				{
					AT_ChangeSkill_ShowNew? obj = value;
					if (obj == null)
					{
						aT_ChangeSkill_ShowNew = obj;
						num = 14;
					}
					else
					{
						aT_ChangeSkill_ShowNew = obj;
						num = 0;
					}
					break;
				}
				case 17:
					value._isUserDisabled = isUserDisabled;
					goto IL_01af;
				case 9:
					if (value == null)
					{
						goto IL_0194;
					}
					goto IL_031a;
				case 22:
					num = ((value != null) ? 15 : 1);
					break;
				case 18:
					value = null;
					goto IL_01af;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = ((!MemoryPackSerializer.release) ? 16 : 12);
					}
					else
					{
						num = 18;
					}
					break;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
					}
					goto IL_01f8;
				case 8:
					value._isUserDisabled = isUserDisabled;
					goto IL_01af;
				case 5:
					value = new AT_ChangeSkill_ShowNew();
					num = ((!MemoryPackSerializer.release) ? 23 : 11);
					break;
				case 19:
					b2 = (byte)num3;
					num = ((b == b2) ? 22 : 10);
					break;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					goto IL_0194;
				case 6:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_ChangeSkill_ShowNew)), ((b2)), ((b)));
					goto IL_01af;
				case 3:
					value._isUserDisabled = isUserDisabled;
					goto IL_01af;
				case 2:
					num = ((value != null) ? 21 : 24);
					break;
				case 21:
					isUserDisabled = value._isUserDisabled;
					goto IL_00ea;
				case 14:
					return;
				case 23:
					if ((1) <= b)
					{
						num = 3;
						break;
					}
					goto IL_01af;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01f8;
				case 16:
					num2 = 1;
					goto IL_033f;
				case 10:
					num = ((b > b2) ? 6 : 2);
					break;
				case 12:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_033f;
				case 11:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 8;
						break;
					}
					goto IL_01af;
				case 24:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_00ea;
				case 0:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_ChangeSkill_ShowNew)).OnAfterDeserialize();
						return;
					}
					IL_01f8:
					num = 9;
					break;
					IL_033f:
					num3 = num2;
					num = 19;
					break;
					IL_00ea:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 13 : 4);
						break;
					}
					goto IL_01f8;
					IL_0194:
					num = 5;
					break;
					IL_01af:
					num = 20;
					break;
					IL_031a:
					num = 17;
					break;
				}
			}
		}
	}
}
