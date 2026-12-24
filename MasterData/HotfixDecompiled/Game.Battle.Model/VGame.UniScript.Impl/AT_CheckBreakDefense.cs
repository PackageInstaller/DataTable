namespace VGame.UniScript.Impl
{
	[Name("检查破防", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_CheckBreakDefense : SimpleTask, IMemoryPackable<AT_CheckBreakDefense>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_CheckBreakDefenseFormatter : MemoryPackFormatter<AT_CheckBreakDefense>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_CheckBreakDefense value)
			{
				AT_CheckBreakDefense.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_CheckBreakDefense value)
			{
				AT_CheckBreakDefense.Deserialize(ref reader, ref value);
			}
		}

		static AT_CheckBreakDefense()
		{
			AT_CheckBreakDefense.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2266_default;
			__obf_state_2266_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_CheckBreakDefense[]>)(new ArrayFormatter<AT_CheckBreakDefense>()));
				return;
			__obf_state_2266_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_CheckBreakDefense>())
				{
					goto __obf_state_2266_0;
				}
				goto IL_001e;
			__obf_state_2266_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_CheckBreakDefense>)(new AT_CheckBreakDefenseFormatter()));
				goto IL_001e;
			__obf_state_2266_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AT_CheckBreakDefense[]>())
					{
						goto __obf_state_2266_2;
					}
					return;
				}
			IL_001e:
				goto __obf_state_2266_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_CheckBreakDefense? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Xor((-2097817526), (-2097817525)) : (1));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_CheckBreakDefense? value)
		{
			int num = 23;
			bool isUserDisabled = default;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			AT_CheckBreakDefense aT_CheckBreakDefense = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 18:
					value = null;
					goto IL_02cb;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
					}
					goto IL_008a;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = ((!MemoryPackSerializer.release) ? 10 : 12);
					}
					else
					{
						num = 18;
					}
					break;
				case 8:
					b2 = (byte)num2;
					num = ((b == b2) ? 15 : 6);
					break;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					_ = 1;
					goto IL_008a;
				case 1:
				{
					AT_CheckBreakDefense? obj = value;
					if (obj == null)
					{
						aT_CheckBreakDefense = obj;
						num = 14;
					}
					else
					{
						aT_CheckBreakDefense = obj;
						num = 3;
					}
					break;
				}
				case 20:
					if ((1) <= b)
					{
						num = 0;
						break;
					}
					goto IL_02cb;
				case 11:
					value = new AT_CheckBreakDefense();
					num = (MemoryPackSerializer.release ? 2 : 20);
					break;
				case 12:
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_031b;
				case 10:
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_031b;
				case 5:
					isUserDisabled = value._isUserDisabled;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					goto IL_0246;
				case 24:
					isUserDisabled = (byte)(0) != 0;
					goto IL_00e0;
				case 17:
					isUserDisabled = value._isUserDisabled;
					goto IL_00e0;
				case 16:
					if (value != null)
					{
						goto IL_0246;
					}
					goto IL_0266;
				case 6:
					num = ((b <= b2) ? 21 : 4);
					break;
				case 4:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_CheckBreakDefense)), ((b2)), ((b)));
					goto IL_02cb;
				case 9:
					value._isUserDisabled = isUserDisabled;
					goto IL_02cb;
				case 7:
					value._isUserDisabled = isUserDisabled;
					goto IL_02cb;
				case 21:
					num = ((value == null) ? 24 : 17);
					break;
				case 2:
					if ((1) <= b)
					{
						num = 7;
						break;
					}
					goto IL_02cb;
				case 0:
					value._isUserDisabled = isUserDisabled;
					goto IL_02cb;
				case 14:
					return;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					goto IL_0266;
				case 15:
					num = ((value != null) ? 5 : 19);
					break;
				case 3:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_CheckBreakDefense)).OnAfterDeserialize();
						return;
					}
					IL_02cb:
					num = 1;
					break;
					IL_0266:
					num = 11;
					break;
					IL_00e0:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 22 : 13);
						break;
					}
					goto IL_008a;
					IL_008a:
					num = 16;
					break;
					IL_0246:
					num = 9;
					break;
					IL_031b:
					num2 = num3;
					num = 8;
					break;
				}
			}
		}
	}
}
