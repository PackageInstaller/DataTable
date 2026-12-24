namespace VGame.Battle.Model
{
	[MemoryPackable(GenerateType.Object)]
	public class PerformHurtStateAction : ActionTask, IMemoryPackable<PerformHurtStateAction>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class PerformHurtStateActionFormatter : MemoryPackFormatter<PerformHurtStateAction>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref PerformHurtStateAction value)
			{
				PerformHurtStateAction.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref PerformHurtStateAction value)
			{
				PerformHurtStateAction.Deserialize(ref reader, ref value);
			}
		}

		static PerformHurtStateAction()
		{
			PerformHurtStateAction.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2404_default;
			__obf_state_2404_default:
				if (!MemoryPackFormatterProvider.IsRegistered<PerformHurtStateAction>())
				{
					goto __obf_state_2404_2;
				}
				goto IL_0063;
			__obf_state_2404_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<PerformHurtStateAction>)(new PerformHurtStateActionFormatter()));
				goto IL_0063;
			__obf_state_2404_0:
				if (!MemoryPackFormatterProvider.IsRegistered<PerformHurtStateAction[]>())
				{
					goto __obf_state_2404_1;
				}
				return;
			__obf_state_2404_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<PerformHurtStateAction[]>)(new ArrayFormatter<PerformHurtStateAction>()));
					return;
				}
			IL_0063:
				goto __obf_state_2404_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref PerformHurtStateAction? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref PerformHurtStateAction? value)
		{
			int num = 11;
			PerformHurtStateAction performHurtStateAction = default;
			byte b = default;
			bool isUserDisabled = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 6:
					if (value == null)
					{
						goto IL_0186;
					}
					goto IL_01d8;
				case 2:
					num2 = 1;
					goto IL_0315;
				case 9:
				{
					PerformHurtStateAction? obj = value;
					if (obj == null)
					{
						performHurtStateAction = obj;
						num = 3;
					}
					else
					{
						performHurtStateAction = obj;
						num = 13;
					}
					break;
				}
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = ((!MemoryPackSerializer.release) ? 2 : 5);
					}
					else
					{
						num = 10;
					}
					break;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					_ = 1;
					goto IL_0234;
				case 5:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0315;
				case 14:
					isUserDisabled = value._isUserDisabled;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					goto IL_01d8;
				case 22:
					value._isUserDisabled = isUserDisabled;
					goto IL_01c1;
				case 18:
					num = ((value != null) ? 1 : 23);
					break;
				case 16:
					b2 = (byte)num3;
					num = ((b != b2) ? 4 : 17);
					break;
				case 0:
					value._isUserDisabled = isUserDisabled;
					goto IL_01c1;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
					}
					goto IL_0234;
				case 24:
					if ((1) <= b)
					{
						num = 0;
						break;
					}
					goto IL_01c1;
				case 4:
					num = ((b <= b2) ? 18 : 21);
					break;
				case 1:
					isUserDisabled = value._isUserDisabled;
					goto IL_020d;
				case 23:
					isUserDisabled = (byte)(0) != 0;
					goto IL_020d;
				case 10:
					value = null;
					goto IL_01c1;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					goto IL_0186;
				case 3:
					return;
				case 21:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(PerformHurtStateAction)), ((b2)), ((b)));
					goto IL_01c1;
				case 17:
					num = ((value != null) ? 14 : 8);
					break;
				case 20:
					value._isUserDisabled = isUserDisabled;
					goto IL_01c1;
				case 19:
					value = new PerformHurtStateAction();
					num = ((!MemoryPackSerializer.release) ? 24 : 12);
					break;
				case 12:
					if ((1) <= b)
					{
						num = 20;
						break;
					}
					goto IL_01c1;
				case 13:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(performHurtStateAction)).OnAfterDeserialize();
						return;
					}
					IL_01d8:
					num = 22;
					break;
					IL_01c1:
					num = 9;
					break;
					IL_020d:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 7 : 15);
						break;
					}
					goto IL_0234;
					IL_0234:
					num = 6;
					break;
					IL_0186:
					num = 19;
					break;
					IL_0315:
					num3 = num2;
					num = 16;
					break;
				}
			}
		}
	}
}
