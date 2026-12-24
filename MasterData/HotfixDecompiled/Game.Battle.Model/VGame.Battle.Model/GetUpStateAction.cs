namespace VGame.Battle.Model
{
	[MemoryPackable(GenerateType.Object)]
	public class GetUpStateAction : ActionTask, IMemoryPackable<GetUpStateAction>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GetUpStateActionFormatter : MemoryPackFormatter<GetUpStateAction>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GetUpStateAction value)
			{
				GetUpStateAction.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GetUpStateAction value)
			{
				GetUpStateAction.Deserialize(ref reader, ref value);
			}
		}

		static GetUpStateAction()
		{
			GetUpStateAction.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2400_default;
			__obf_state_2400_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GetUpStateAction>())
				{
					goto __obf_state_2400_2;
				}
				goto IL_0064;
			__obf_state_2400_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GetUpStateAction[]>)(new ArrayFormatter<GetUpStateAction>()));
				return;
			__obf_state_2400_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GetUpStateAction>)(new GetUpStateActionFormatter()));
				goto IL_0064;
			__obf_state_2400_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<GetUpStateAction[]>())
					{
						goto __obf_state_2400_3;
					}
					return;
				}
			IL_0064:
				goto __obf_state_2400_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GetUpStateAction? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GetUpStateAction? value)
		{
			int num = 3;
			bool isUserDisabled = default;
			byte b2 = default;
			GetUpStateAction getUpStateAction = default;
			byte b = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 23:
					isUserDisabled = value._isUserDisabled;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					goto IL_0157;
				case 7:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_0075;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					goto IL_0185;
				case 2:
					value = new GetUpStateAction();
					num = (MemoryPackSerializer.release ? 14 : 4);
					break;
				case 1:
					value = null;
					goto IL_0285;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b2 != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
					}
					goto IL_022d;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					_ = 1;
					goto IL_022d;
				case 5:
					isUserDisabled = value._isUserDisabled;
					goto IL_0075;
				case 19:
					value._isUserDisabled = isUserDisabled;
					goto IL_0285;
				case 15:
					num = ((value == null) ? 7 : 5);
					break;
				case 13:
					if (value != null)
					{
						goto IL_0157;
					}
					goto IL_0185;
				case 12:
					return;
				case 14:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b2)
					{
						num = 19;
						break;
					}
					goto IL_0285;
				case 6:
					num2 = 1;
					goto IL_0339;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b2))
					{
						num = (MemoryPackSerializer.release ? 17 : 6);
					}
					else
					{
						num = 1;
					}
					break;
				case 8:
				{
					GetUpStateAction? obj = value;
					if (obj == null)
					{
						getUpStateAction = obj;
						num = 12;
					}
					else
					{
						getUpStateAction = obj;
						num = 20;
					}
					break;
				}
				case 4:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b2)
					{
						num = 10;
						break;
					}
					goto IL_0285;
				case 11:
					num = ((b2 > b) ? 21 : 15);
					break;
				case 0:
					b = (byte)num3;
					num = ((b2 == b) ? 22 : 11);
					break;
				case 17:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0339;
				case 22:
					num = ((value != null) ? 23 : 24);
					break;
				case 16:
					value._isUserDisabled = isUserDisabled;
					goto IL_0285;
				case 21:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GetUpStateAction)), ((b)), ((b2)));
					goto IL_0285;
				case 10:
					value._isUserDisabled = isUserDisabled;
					goto IL_0285;
				case 20:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(getUpStateAction)).OnAfterDeserialize();
						return;
					}
					IL_0075:
					if (b2 != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 18 : 9);
						break;
					}
					goto IL_022d;
					IL_022d:
					num = 13;
					break;
					IL_0285:
					num = 8;
					break;
					IL_0157:
					num = 16;
					break;
					IL_0185:
					num = 2;
					break;
					IL_0339:
					num3 = num2;
					num = 0;
					break;
				}
			}
		}
	}
}
