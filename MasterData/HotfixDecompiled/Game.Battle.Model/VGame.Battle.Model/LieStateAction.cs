namespace VGame.Battle.Model
{
	[MemoryPackable(GenerateType.Object)]
	public class LieStateAction : ActionTask, IMemoryPackable<LieStateAction>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class LieStateActionFormatter : MemoryPackFormatter<LieStateAction>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref LieStateAction value)
			{
				LieStateAction.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref LieStateAction value)
			{
				LieStateAction.Deserialize(ref reader, ref value);
			}
		}

		static LieStateAction()
		{
			LieStateAction.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2402_default;
			__obf_state_2402_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<LieStateAction[]>)(new ArrayFormatter<LieStateAction>()));
				return;
			__obf_state_2402_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<LieStateAction>)(new LieStateActionFormatter()));
				goto IL_0026;
			__obf_state_2402_default:
				if (!MemoryPackFormatterProvider.IsRegistered<LieStateAction>())
				{
					goto __obf_state_2402_0;
				}
				goto IL_0026;
			__obf_state_2402_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<LieStateAction[]>())
					{
						goto __obf_state_2402_2;
					}
					return;
				}
			IL_0026:
				goto __obf_state_2402_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref LieStateAction? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref LieStateAction? value)
		{
			int num = 14;
			byte b = default;
			byte b2 = default;
			bool isUserDisabled = default;
			int num3 = default;
			LieStateAction lieStateAction = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 1:
					value = new LieStateAction();
					num = ((!MemoryPackSerializer.release) ? 18 : 10);
					break;
				case 13:
					num = ((b <= b2) ? 9 : 17);
					break;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = ((!MemoryPackSerializer.release) ? 12 : 0);
					}
					else
					{
						num = 19;
					}
					break;
				case 2:
					if (value != null)
					{
						goto IL_00f8;
					}
					goto IL_020f;
				case 18:
					if ((1) <= b)
					{
						num = 24;
						break;
					}
					goto IL_0197;
				case 12:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0321;
				case 0:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0321;
				case 21:
					isUserDisabled = value._isUserDisabled;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					goto IL_00f8;
				case 5:
					num = ((value != null) ? 21 : 15);
					break;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					goto IL_020f;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					_ = 1;
					goto IL_02a3;
				case 24:
					value._isUserDisabled = isUserDisabled;
					goto IL_0197;
				case 10:
					if ((1) <= b)
					{
						num = 8;
						break;
					}
					goto IL_0197;
				case 7:
					return;
				case 4:
					b2 = (byte)num3;
					num = ((b == b2) ? 5 : 13);
					break;
				case 9:
					num = ((value == null) ? 3 : 16);
					break;
				case 22:
					value._isUserDisabled = isUserDisabled;
					goto IL_0197;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
					}
					goto IL_02a3;
				case 8:
					value._isUserDisabled = isUserDisabled;
					goto IL_0197;
				case 19:
					value = null;
					goto IL_0197;
				case 17:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(LieStateAction)), ((b2)), ((b)));
					goto IL_0197;
				case 6:
				{
					LieStateAction? obj = value;
					if (obj == null)
					{
						lieStateAction = obj;
						num = 7;
					}
					else
					{
						lieStateAction = obj;
						num = 23;
					}
					break;
				}
				case 3:
					isUserDisabled = (byte)(0) != 0;
					goto IL_0183;
				case 16:
					isUserDisabled = value._isUserDisabled;
					goto IL_0183;
				case 23:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(lieStateAction)).OnAfterDeserialize();
						return;
					}
					IL_0183:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 11 : 20);
						break;
					}
					goto IL_02a3;
					IL_0321:
					num3 = num2;
					num = 4;
					break;
					IL_0197:
					num = 6;
					break;
					IL_00f8:
					num = 22;
					break;
					IL_020f:
					num = 1;
					break;
					IL_02a3:
					num = 2;
					break;
				}
			}
		}
	}
}
