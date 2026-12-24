namespace VGame.Battle.Model
{
	[MemoryPackable(GenerateType.Object)]
	public class SwordPlayStateAction : ActionTask, IMemoryPackable<SwordPlayStateAction>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SwordPlayStateActionFormatter : MemoryPackFormatter<SwordPlayStateAction>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwordPlayStateAction value)
			{
				SwordPlayStateAction.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SwordPlayStateAction value)
			{
				SwordPlayStateAction.Deserialize(ref reader, ref value);
			}
		}

		static SwordPlayStateAction()
		{
			SwordPlayStateAction.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!MemoryPackFormatterProvider.IsRegistered<SwordPlayStateAction[]>())
					{
						num = 2;
						continue;
					}
					return;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwordPlayStateAction>)(new SwordPlayStateActionFormatter()));
					break;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<SwordPlayStateAction>())
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwordPlayStateAction[]>)(new ArrayFormatter<SwordPlayStateAction>()));
					return;
				}
				num = 1;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwordPlayStateAction? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Xor((-2097817526), (-2097817525)) : ExprUtility.Xor((-2097817526), (-2097817525)));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SwordPlayStateAction? value)
		{
			int num = 15;
			byte b = default;
			byte b2 = default;
			SwordPlayStateAction swordPlayStateAction = default;
			bool isUserDisabled = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 5:
					num = ((value == null) ? 14 : 1);
					break;
				case 2:
					num = ((b <= b2) ? 5 : 4);
					break;
				case 18:
				{
					SwordPlayStateAction? obj = value;
					if (obj == null)
					{
						swordPlayStateAction = obj;
						num = 17;
					}
					else
					{
						swordPlayStateAction = obj;
						num = 0;
					}
					break;
				}
				case 8:
					if ((1) <= b)
					{
						num = 23;
						break;
					}
					goto IL_0175;
				case 20:
					num = ((value != null) ? 7 : 13);
					break;
				case 24:
					if (value != null)
					{
						goto IL_00fc;
					}
					goto IL_02b0;
				case 23:
					value._isUserDisabled = isUserDisabled;
					goto IL_0175;
				case 3:
					b2 = (byte)num3;
					num = ((b != b2) ? 2 : 20);
					break;
				case 7:
					isUserDisabled = value._isUserDisabled;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					goto IL_00fc;
				case 21:
					value = null;
					goto IL_0175;
				case 6:
					value = new SwordPlayStateAction();
					num = ((!MemoryPackSerializer.release) ? 10 : 8);
					break;
				case 9:
					num2 = 1;
					goto IL_0324;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = (MemoryPackSerializer.release ? 12 : 9);
					}
					else
					{
						num = 21;
					}
					break;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
					}
					goto IL_02a5;
				case 22:
					value._isUserDisabled = isUserDisabled;
					goto IL_0175;
				case 14:
					isUserDisabled = (byte)(0) != 0;
					goto IL_031c;
				case 17:
					return;
				case 1:
					isUserDisabled = value._isUserDisabled;
					goto IL_031c;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_02a5;
				case 12:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0324;
				case 4:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(SwordPlayStateAction)), ((b2)), ((b)));
					goto IL_0175;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					goto IL_02b0;
				case 10:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 19;
						break;
					}
					goto IL_0175;
				case 19:
					value._isUserDisabled = isUserDisabled;
					goto IL_0175;
				case 0:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(swordPlayStateAction)).OnAfterDeserialize();
						return;
					}
					IL_031c:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 16 : 11);
						break;
					}
					goto IL_02a5;
					IL_0175:
					num = 18;
					break;
					IL_02a5:
					num = 24;
					break;
					IL_00fc:
					num = 22;
					break;
					IL_02b0:
					num = 6;
					break;
					IL_0324:
					num3 = num2;
					num = 3;
					break;
				}
			}
		}
	}
}
