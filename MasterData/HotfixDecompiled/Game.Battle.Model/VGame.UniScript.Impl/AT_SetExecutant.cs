namespace VGame.UniScript.Impl
{
	[Name("强制获得出手权", 0)]
	[MemoryPackable(GenerateType.Object)]
	[Obsolete]
	public class AT_SetExecutant : SimpleTask, IMemoryPackable<AT_SetExecutant>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_SetExecutantFormatter : MemoryPackFormatter<AT_SetExecutant>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SetExecutant value)
			{
				AT_SetExecutant.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_SetExecutant value)
			{
				AT_SetExecutant.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("bOther")]
		[MemoryPackOrder(0)]
		public bool bOther;

		static AT_SetExecutant()
		{
			AT_SetExecutant.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2296_default;
			__obf_state_2296_3:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_SetExecutant[]>())
				{
					goto __obf_state_2296_1;
				}
				return;
			__obf_state_2296_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SetExecutant>)(new AT_SetExecutantFormatter()));
				goto IL_004d;
			__obf_state_2296_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SetExecutant[]>)(new ArrayFormatter<AT_SetExecutant>()));
				return;
			__obf_state_2296_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AT_SetExecutant>())
					{
						goto __obf_state_2296_0;
					}
					goto IL_004d;
				}
			IL_004d:
				goto __obf_state_2296_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SetExecutant? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.bOther);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_SetExecutant? value)
		{
			int num = 24;
			bool isUserDisabled = default;
			bool flag = default;
			byte b = default;
			int num2 = default;
			byte b2 = default;
			AT_SetExecutant aT_SetExecutant = default;
			while (true)
			{
				switch (num)
				{
				case 21:
					isUserDisabled = (byte)(0) != 0;
					flag = (byte)(0) != 0;
					goto IL_03f7;
				case 20:
					value = null;
					goto IL_01ce;
				case 12:
					b = (byte)num2;
					num = ((b2 != b) ? 27 : 18);
					break;
				case 10:
					if (value == null)
					{
						goto IL_01da;
					}
					goto IL_01f2;
				case 4:
					if (2 <= b2)
					{
						num = 23;
						break;
					}
					goto IL_01ce;
				case 9:
					if (2 <= b2)
					{
						num = 15;
						break;
					}
					goto IL_01ce;
				case 5:
					return;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b2 != (1))
					{
						num = 25;
						break;
					}
					goto IL_0238;
				case 17:
					value._isUserDisabled = isUserDisabled;
					goto IL_022c;
				case 7:
					if ((1) <= b2)
					{
						num = 14;
						break;
					}
					goto IL_00df;
				case 13:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_SetExecutant)), ((b)), ((b2)));
					goto IL_01ce;
				case 15:
					value.bOther = flag;
					goto IL_01ce;
				case 23:
					value.bOther = flag;
					goto IL_01ce;
				case 27:
					num = ((b2 > b) ? 13 : 26);
					break;
				case 8:
					value = new AT_SetExecutant();
					num = ((!MemoryPackSerializer.release) ? 7 : 16);
					break;
				case 14:
					value._isUserDisabled = isUserDisabled;
					goto IL_00df;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					_ = 2;
					goto IL_0238;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b2))
					{
						num2 = ((!MemoryPackSerializer.release) ? 2 : 2);
						num = 12;
					}
					else
					{
						num = 20;
					}
					break;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out isUserDisabled, out flag);
					goto IL_01da;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b2 != (1))
					{
						num = 3;
						break;
					}
					goto IL_0238;
				case 18:
					num = ((value == null) ? 1 : 2);
					break;
				case 26:
					num = ((value != null) ? 28 : 21);
					break;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b2 != 2)
					{
					}
					goto IL_0238;
				case 28:
					isUserDisabled = value._isUserDisabled;
					flag = value.bOther;
					goto IL_03f7;
				case 16:
					if ((1) <= b2)
					{
						num = 17;
						break;
					}
					goto IL_022c;
				case 2:
					isUserDisabled = value._isUserDisabled;
					flag = value.bOther;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					goto IL_01f2;
				case 6:
				{
					AT_SetExecutant? obj = value;
					if (obj == null)
					{
						aT_SetExecutant = obj;
						num = 5;
					}
					else
					{
						aT_SetExecutant = obj;
						num = 0;
					}
					break;
				}
				case 22:
					value._isUserDisabled = isUserDisabled;
					value.bOther = flag;
					goto IL_01ce;
				case 0:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_SetExecutant)).OnAfterDeserialize();
						return;
					}
					IL_0238:
					num = 10;
					break;
					IL_00df:
					num = 9;
					break;
					IL_022c:
					num = 4;
					break;
					IL_01ce:
					num = 6;
					break;
					IL_01f2:
					num = 22;
					break;
					IL_01da:
					num = 8;
					break;
					IL_03f7:
					if (b2 != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 19 : 11);
						break;
					}
					goto IL_0238;
				}
			}
		}
	}
}
