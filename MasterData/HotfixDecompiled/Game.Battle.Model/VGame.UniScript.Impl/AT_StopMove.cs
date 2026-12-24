namespace VGame.UniScript.Impl
{
	[Name("停止移动", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_StopMove : SimpleTask, IMemoryPackable<AT_StopMove>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_StopMoveFormatter : MemoryPackFormatter<AT_StopMove>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_StopMove value)
			{
				AT_StopMove.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_StopMove value)
			{
				AT_StopMove.Deserialize(ref reader, ref value);
			}
		}

		static AT_StopMove()
		{
			AT_StopMove.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2310_default;
			__obf_state_2310_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_StopMove>)(new AT_StopMoveFormatter()));
				goto IL_001e;
			__obf_state_2310_1:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_StopMove[]>())
				{
					goto __obf_state_2310_2;
				}
				return;
			__obf_state_2310_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_StopMove>())
				{
					goto __obf_state_2310_0;
				}
				goto IL_001e;
			__obf_state_2310_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_StopMove[]>)(new ArrayFormatter<AT_StopMove>()));
					return;
				}
			IL_001e:
				goto __obf_state_2310_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_StopMove? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_StopMove? value)
		{
			int num = 19;
			bool isUserDisabled = default;
			byte b2 = default;
			int num3 = default;
			byte b = default;
			AT_StopMove aT_StopMove = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 17:
					value._isUserDisabled = isUserDisabled;
					goto IL_01a6;
				case 7:
					b2 = (byte)num3;
					num = ((b == b2) ? 4 : 12);
					break;
				case 16:
					value = null;
					goto IL_01a6;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = ((!MemoryPackSerializer.release) ? 14 : 22);
					}
					else
					{
						num = 16;
					}
					break;
				case 4:
					num = ((value != null) ? 1 : 5);
					break;
				case 10:
					value = new AT_StopMove();
					num = ((!MemoryPackSerializer.release) ? 24 : 11);
					break;
				case 2:
					isUserDisabled = value._isUserDisabled;
					goto IL_0276;
				case 9:
					value._isUserDisabled = isUserDisabled;
					goto IL_01a6;
				case 18:
					value._isUserDisabled = isUserDisabled;
					goto IL_01a6;
				case 3:
					isUserDisabled = (byte)(0) != 0;
					goto IL_0276;
				case 21:
					num = ((value == null) ? 3 : 2);
					break;
				case 20:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_StopMove)), ((b2)), ((b)));
					goto IL_01a6;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
					}
					goto IL_0184;
				case 11:
					if ((1) <= b)
					{
						num = 17;
						break;
					}
					goto IL_01a6;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0184;
				case 15:
				{
					AT_StopMove? obj = value;
					if (obj == null)
					{
						aT_StopMove = obj;
						num = 0;
					}
					else
					{
						aT_StopMove = obj;
						num = 6;
					}
					break;
				}
				case 13:
					if (value != null)
					{
						goto IL_00ea;
					}
					goto IL_0114;
				case 1:
					isUserDisabled = value._isUserDisabled;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					goto IL_00ea;
				case 12:
					num = ((b > b2) ? 20 : 21);
					break;
				case 22:
					num2 = 1;
					goto IL_0321;
				case 14:
					num2 = 1;
					goto IL_0321;
				case 24:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 18;
						break;
					}
					goto IL_01a6;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					goto IL_0114;
				case 0:
					return;
				case 6:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_StopMove)).OnAfterDeserialize();
						return;
					}
					IL_0321:
					num3 = num2;
					num = 7;
					break;
					IL_01a6:
					num = 15;
					break;
					IL_00ea:
					num = 9;
					break;
					IL_0114:
					num = 10;
					break;
					IL_0184:
					num = 13;
					break;
					IL_0276:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 23 : 8);
						break;
					}
					goto IL_0184;
				}
			}
		}
	}
}
