namespace VGame.UniScript.Impl
{
	[Name("中场结束", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_HalfTimeEnd : SimpleTask, IMemoryPackable<AT_HalfTimeEnd>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_HalfTimeEndFormatter : MemoryPackFormatter<AT_HalfTimeEnd>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_HalfTimeEnd value)
			{
				AT_HalfTimeEnd.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_HalfTimeEnd value)
			{
				AT_HalfTimeEnd.Deserialize(ref reader, ref value);
			}
		}

		static AT_HalfTimeEnd()
		{
			AT_HalfTimeEnd.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2277_default;
			__obf_state_2277_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_HalfTimeEnd>())
				{
					goto __obf_state_2277_0;
				}
				goto IL_0044;
			__obf_state_2277_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_HalfTimeEnd[]>)(new ArrayFormatter<AT_HalfTimeEnd>()));
				return;
			__obf_state_2277_1:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_HalfTimeEnd[]>())
				{
					goto __obf_state_2277_2;
				}
				return;
			__obf_state_2277_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_HalfTimeEnd>)(new AT_HalfTimeEndFormatter()));
					goto IL_0044;
				}
			IL_0044:
				goto __obf_state_2277_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_HalfTimeEnd? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_HalfTimeEnd? value)
		{
			int num = 13;
			byte b2 = default;
			int num2 = default;
			byte b = default;
			bool isUserDisabled = default;
			AT_HalfTimeEnd aT_HalfTimeEnd = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 2:
					b2 = (byte)num2;
					num = ((b == b2) ? 19 : 14);
					break;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
					}
					goto IL_0249;
				case 24:
					return;
				case 3:
				{
					AT_HalfTimeEnd? obj = value;
					if (obj == null)
					{
						aT_HalfTimeEnd = obj;
						num = 24;
					}
					else
					{
						aT_HalfTimeEnd = obj;
						num = 5;
					}
					break;
				}
				case 18:
					num = ((value == null) ? 22 : 8);
					break;
				case 12:
					if ((1) <= b)
					{
						num = 16;
						break;
					}
					goto IL_0295;
				case 20:
					value = null;
					goto IL_0295;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = ((!MemoryPackSerializer.release) ? 4 : 23);
					}
					else
					{
						num = 20;
					}
					break;
				case 21:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_HalfTimeEnd)), ((b2)), ((b)));
					goto IL_0295;
				case 4:
					num3 = 1;
					goto IL_0324;
				case 6:
					value._isUserDisabled = isUserDisabled;
					goto IL_0295;
				case 19:
					num = ((value == null) ? 15 : 10);
					break;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					_ = 1;
					goto IL_0249;
				case 9:
					if (value != null)
					{
						goto IL_013a;
					}
					goto IL_01e2;
				case 17:
					if ((1) <= b)
					{
						num = 0;
						break;
					}
					goto IL_0295;
				case 14:
					num = ((b <= b2) ? 18 : 21);
					break;
				case 23:
					num3 = 1;
					goto IL_0324;
				case 10:
					isUserDisabled = value._isUserDisabled;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					goto IL_013a;
				case 7:
					value = new AT_HalfTimeEnd();
					num = ((!MemoryPackSerializer.release) ? 12 : 17);
					break;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					goto IL_01e2;
				case 22:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_0110;
				case 8:
					isUserDisabled = value._isUserDisabled;
					goto IL_0110;
				case 0:
					value._isUserDisabled = isUserDisabled;
					goto IL_0295;
				case 16:
					value._isUserDisabled = isUserDisabled;
					goto IL_0295;
				case 5:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_HalfTimeEnd)).OnAfterDeserialize();
						return;
					}
					IL_0110:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 1 : 11);
						break;
					}
					goto IL_0249;
					IL_013a:
					num = 6;
					break;
					IL_01e2:
					num = 7;
					break;
					IL_0249:
					num = 9;
					break;
					IL_0295:
					num = 3;
					break;
					IL_0324:
					num2 = num3;
					num = 2;
					break;
				}
			}
		}
	}
}
