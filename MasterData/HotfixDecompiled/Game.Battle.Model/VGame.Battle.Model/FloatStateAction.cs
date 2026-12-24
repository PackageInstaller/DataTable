namespace VGame.Battle.Model
{
	[MemoryPackable(GenerateType.Object)]
	public class FloatStateAction : ActionTask, IMemoryPackable<FloatStateAction>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class FloatStateActionFormatter : MemoryPackFormatter<FloatStateAction>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FloatStateAction value)
			{
				FloatStateAction.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref FloatStateAction value)
			{
				FloatStateAction.Deserialize(ref reader, ref value);
			}
		}

		static FloatStateAction()
		{
			FloatStateAction.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2399_default;
			__obf_state_2399_default:
				if (!MemoryPackFormatterProvider.IsRegistered<FloatStateAction>())
				{
					goto __obf_state_2399_0;
				}
				goto IL_0026;
			__obf_state_2399_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<FloatStateAction>)(new FloatStateActionFormatter()));
				goto IL_0026;
			__obf_state_2399_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<FloatStateAction[]>)(new ArrayFormatter<FloatStateAction>()));
				return;
			__obf_state_2399_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<FloatStateAction[]>())
					{
						goto __obf_state_2399_1;
					}
					return;
				}
			IL_0026:
				goto __obf_state_2399_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FloatStateAction? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref FloatStateAction? value)
		{
			int num = 18;
			byte b2 = default;
			int num2 = default;
			byte b = default;
			bool isUserDisabled = default;
			FloatStateAction floatStateAction = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 6:
					num = ((value == null) ? 17 : 9);
					break;
				case 8:
					b2 = (byte)num2;
					num = ((b != b2) ? 11 : 5);
					break;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
					}
					goto IL_011a;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_011a;
				case 24:
				{
					FloatStateAction? obj = value;
					if (obj == null)
					{
						floatStateAction = obj;
						num = 0;
					}
					else
					{
						floatStateAction = obj;
						num = 2;
					}
					break;
				}
				case 9:
					isUserDisabled = value._isUserDisabled;
					goto IL_01dd;
				case 13:
					num3 = 1;
					goto IL_0327;
				case 5:
					num = ((value == null) ? 16 : 20);
					break;
				case 11:
					num = ((b <= b2) ? 6 : 1);
					break;
				case 17:
					isUserDisabled = (byte)(0) != 0;
					goto IL_01dd;
				case 4:
					if (value != null)
					{
						goto IL_017b;
					}
					goto IL_018c;
				case 15:
					value._isUserDisabled = isUserDisabled;
					goto IL_022c;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = (MemoryPackSerializer.release ? 23 : 13);
					}
					else
					{
						num = 7;
					}
					break;
				case 0:
					return;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					goto IL_018c;
				case 19:
					value = new FloatStateAction();
					num = ((!MemoryPackSerializer.release) ? 14 : 22);
					break;
				case 1:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(FloatStateAction)), ((b2)), ((b)));
					goto IL_022c;
				case 23:
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0327;
				case 14:
					if ((1) <= b)
					{
						num = 3;
						break;
					}
					goto IL_022c;
				case 22:
					if ((1) <= b)
					{
						num = 21;
						break;
					}
					goto IL_022c;
				case 7:
					value = null;
					goto IL_022c;
				case 20:
					isUserDisabled = value._isUserDisabled;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					goto IL_017b;
				case 21:
					value._isUserDisabled = isUserDisabled;
					goto IL_022c;
				case 3:
					value._isUserDisabled = isUserDisabled;
					goto IL_022c;
				case 2:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(floatStateAction)).OnAfterDeserialize();
						return;
					}
					IL_0327:
					num2 = num3;
					num = 8;
					break;
					IL_01dd:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 12 : 10);
						break;
					}
					goto IL_011a;
					IL_022c:
					num = 24;
					break;
					IL_017b:
					num = 15;
					break;
					IL_018c:
					num = 19;
					break;
					IL_011a:
					num = 4;
					break;
				}
			}
		}
	}
}
