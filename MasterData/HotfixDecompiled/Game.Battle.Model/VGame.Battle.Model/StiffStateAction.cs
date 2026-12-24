namespace VGame.Battle.Model
{
	[MemoryPackable(GenerateType.Object)]
	public class StiffStateAction : ActionTask, IMemoryPackable<StiffStateAction>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class StiffStateActionFormatter : MemoryPackFormatter<StiffStateAction>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref StiffStateAction value)
			{
				StiffStateAction.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref StiffStateAction value)
			{
				StiffStateAction.Deserialize(ref reader, ref value);
			}
		}

		static StiffStateAction()
		{
			StiffStateAction.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2406_default;
			__obf_state_2406_default:
				if (!MemoryPackFormatterProvider.IsRegistered<StiffStateAction>())
				{
					goto __obf_state_2406_0;
				}
				goto IL_0026;
			__obf_state_2406_2:
				if (!MemoryPackFormatterProvider.IsRegistered<StiffStateAction[]>())
				{
					goto __obf_state_2406_1;
				}
				return;
			__obf_state_2406_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<StiffStateAction>)(new StiffStateActionFormatter()));
				goto IL_0026;
			__obf_state_2406_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<StiffStateAction[]>)(new ArrayFormatter<StiffStateAction>()));
					return;
				}
			IL_0026:
				goto __obf_state_2406_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref StiffStateAction? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref StiffStateAction? value)
		{
			int num = 21;
			bool isUserDisabled = default;
			byte b2 = default;
			byte b = default;
			StiffStateAction stiffStateAction = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 24:
					isUserDisabled = value._isUserDisabled;
					goto IL_0225;
				case 12:
					value._isUserDisabled = isUserDisabled;
					goto IL_0104;
				case 0:
					num = ((value != null) ? 24 : 13);
					break;
				case 4:
					value = new StiffStateAction();
					num = (MemoryPackSerializer.release ? 2 : 9);
					break;
				case 1:
					num3 = 1;
					goto IL_032a;
				case 2:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b2)
					{
						num = 19;
						break;
					}
					goto IL_0104;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					goto IL_028c;
				case 5:
					isUserDisabled = value._isUserDisabled;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					goto IL_0207;
				case 9:
					if ((1) <= b2)
					{
						num = 6;
						break;
					}
					goto IL_0104;
				case 18:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(StiffStateAction)), ((b)), ((b2)));
					goto IL_0104;
				case 15:
					num3 = 1;
					goto IL_032a;
				case 17:
					num = ((b2 <= b) ? 0 : 18);
					break;
				case 11:
				{
					StiffStateAction? obj = value;
					if (obj == null)
					{
						stiffStateAction = obj;
						num = 10;
					}
					else
					{
						stiffStateAction = obj;
						num = 16;
					}
					break;
				}
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b2))
					{
						num = ((!MemoryPackSerializer.release) ? 1 : 15);
					}
					else
					{
						num = 22;
					}
					break;
				case 22:
					value = null;
					goto IL_0104;
				case 13:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_0225;
				case 6:
					value._isUserDisabled = isUserDisabled;
					goto IL_0104;
				case 8:
					if (value != null)
					{
						goto IL_0207;
					}
					goto IL_028c;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b2 != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
					}
					goto IL_02ed;
				case 19:
					value._isUserDisabled = isUserDisabled;
					goto IL_0104;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_02ed;
				case 7:
					b = (byte)num2;
					num = ((b2 == b) ? 14 : 17);
					break;
				case 10:
					return;
				case 14:
					num = ((value != null) ? 5 : 20);
					break;
				case 16:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(stiffStateAction)).OnAfterDeserialize();
						return;
					}
					IL_0207:
					num = 12;
					break;
					IL_028c:
					num = 4;
					break;
					IL_032a:
					num2 = num3;
					num = 7;
					break;
					IL_0104:
					num = 11;
					break;
					IL_0225:
					if (b2 != 0)
					{
						num = (MemoryPackSerializer.release ? 23 : 3);
						break;
					}
					goto IL_02ed;
					IL_02ed:
					num = 8;
					break;
				}
			}
		}
	}
}
