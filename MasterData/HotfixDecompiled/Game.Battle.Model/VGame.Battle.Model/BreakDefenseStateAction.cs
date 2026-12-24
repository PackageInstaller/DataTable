namespace VGame.Battle.Model
{
	[MemoryPackable(GenerateType.Object)]
	public class BreakDefenseStateAction : ActionTask, IMemoryPackable<BreakDefenseStateAction>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class BreakDefenseStateActionFormatter : MemoryPackFormatter<BreakDefenseStateAction>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref BreakDefenseStateAction value)
			{
				BreakDefenseStateAction.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref BreakDefenseStateAction value)
			{
				BreakDefenseStateAction.Deserialize(ref reader, ref value);
			}
		}

		static BreakDefenseStateAction()
		{
			BreakDefenseStateAction.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!MemoryPackFormatterProvider.IsRegistered<BreakDefenseStateAction[]>())
					{
						num = 3;
						continue;
					}
					return;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<BreakDefenseStateAction>())
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<BreakDefenseStateAction>)(new BreakDefenseStateActionFormatter()));
					break;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<BreakDefenseStateAction[]>)(new ArrayFormatter<BreakDefenseStateAction>()));
					return;
				}
				num = 0;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref BreakDefenseStateAction? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref BreakDefenseStateAction? value)
		{
			int num = 12;
			byte b = default;
			bool isUserDisabled = default;
			BreakDefenseStateAction breakDefenseStateAction = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 15:
					if ((1) <= b)
					{
						num = 17;
						break;
					}
					goto IL_0202;
				case 20:
					value = new BreakDefenseStateAction();
					num = (MemoryPackSerializer.release ? 23 : 15);
					break;
				case 16:
					isUserDisabled = (byte)(0) != 0;
					goto IL_022b;
				case 8:
					value._isUserDisabled = isUserDisabled;
					goto IL_0202;
				case 6:
					value._isUserDisabled = isUserDisabled;
					goto IL_0202;
				case 17:
					value._isUserDisabled = isUserDisabled;
					goto IL_0202;
				case 7:
				{
					BreakDefenseStateAction? obj = value;
					if (obj == null)
					{
						breakDefenseStateAction = obj;
						num = 22;
					}
					else
					{
						breakDefenseStateAction = obj;
						num = 0;
					}
					break;
				}
				case 10:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(BreakDefenseStateAction)), ((b2)), ((b)));
					goto IL_0202;
				case 18:
					value = null;
					goto IL_0202;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = (MemoryPackSerializer.release ? 14 : 21);
					}
					else
					{
						num = 18;
					}
					break;
				case 2:
					num = ((b > b2) ? 10 : 3);
					break;
				case 14:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0330;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					goto IL_01d3;
				case 22:
					return;
				case 1:
					b2 = (byte)num3;
					num = ((b != b2) ? 2 : 4);
					break;
				case 23:
					if ((1) <= b)
					{
						num = 8;
						break;
					}
					goto IL_0202;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					_ = 1;
					goto IL_00b4;
				case 4:
					num = ((value == null) ? 19 : 13);
					break;
				case 13:
					isUserDisabled = value._isUserDisabled;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					goto IL_02ab;
				case 24:
					if (value == null)
					{
						goto IL_01d3;
					}
					goto IL_02ab;
				case 21:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0330;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
					}
					goto IL_00b4;
				case 3:
					num = ((value == null) ? 16 : 5);
					break;
				case 5:
					isUserDisabled = value._isUserDisabled;
					goto IL_022b;
				case 0:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(breakDefenseStateAction)).OnAfterDeserialize();
						return;
					}
					IL_02ab:
					num = 6;
					break;
					IL_0202:
					num = 7;
					break;
					IL_00b4:
					num = 24;
					break;
					IL_01d3:
					num = 20;
					break;
					IL_0330:
					num3 = num2;
					num = 1;
					break;
					IL_022b:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 11 : 9);
						break;
					}
					goto IL_00b4;
				}
			}
		}
	}
}
