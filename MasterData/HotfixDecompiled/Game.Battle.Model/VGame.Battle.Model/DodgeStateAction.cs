namespace VGame.Battle.Model
{
	[MemoryPackable(GenerateType.Object)]
	public class DodgeStateAction : ActionTask, IMemoryPackable<DodgeStateAction>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class DodgeStateActionFormatter : MemoryPackFormatter<DodgeStateAction>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DodgeStateAction value)
			{
				DodgeStateAction.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref DodgeStateAction value)
			{
				DodgeStateAction.Deserialize(ref reader, ref value);
			}
		}

		static DodgeStateAction()
		{
			DodgeStateAction.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2398_default;
			__obf_state_2398_1:
				if (!MemoryPackFormatterProvider.IsRegistered<DodgeStateAction[]>())
				{
					goto __obf_state_2398_2;
				}
				return;
			__obf_state_2398_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<DodgeStateAction>)(new DodgeStateActionFormatter()));
				goto IL_003d;
			__obf_state_2398_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<DodgeStateAction[]>)(new ArrayFormatter<DodgeStateAction>()));
				return;
			__obf_state_2398_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<DodgeStateAction>())
					{
						goto __obf_state_2398_3;
					}
					goto IL_003d;
				}
			IL_003d:
				goto __obf_state_2398_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DodgeStateAction? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref DodgeStateAction? value)
		{
			int num = 18;
			byte b = default;
			bool isUserDisabled = default;
			DodgeStateAction dodgeStateAction = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = ((!MemoryPackSerializer.release) ? 10 : 14);
					}
					else
					{
						num = 13;
					}
					break;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					_ = 1;
					goto IL_01be;
				case 9:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 12;
						break;
					}
					goto IL_0308;
				case 14:
					num3 = 1;
					goto IL_032a;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
					}
					goto IL_01be;
				case 24:
					if ((1) <= b)
					{
						num = 17;
						break;
					}
					goto IL_0308;
				case 7:
					return;
				case 12:
					value._isUserDisabled = isUserDisabled;
					goto IL_0308;
				case 21:
				{
					DodgeStateAction? obj = value;
					if (obj == null)
					{
						dodgeStateAction = obj;
						num = 7;
					}
					else
					{
						dodgeStateAction = obj;
						num = 23;
					}
					break;
				}
				case 8:
					num = ((value != null) ? 22 : 1);
					break;
				case 22:
					isUserDisabled = value._isUserDisabled;
					goto IL_00a0;
				case 10:
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_032a;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					goto IL_0266;
				case 1:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_00a0;
				case 15:
					isUserDisabled = value._isUserDisabled;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					goto IL_02d4;
				case 19:
					num = ((b > b2) ? 3 : 8);
					break;
				case 13:
					value = null;
					goto IL_0308;
				case 5:
					b2 = (byte)num2;
					num = ((b != b2) ? 19 : 16);
					break;
				case 11:
					value._isUserDisabled = isUserDisabled;
					goto IL_0308;
				case 4:
					value = new DodgeStateAction();
					num = (MemoryPackSerializer.release ? 9 : 24);
					break;
				case 3:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(DodgeStateAction)), ((b2)), ((b)));
					goto IL_0308;
				case 17:
					value._isUserDisabled = isUserDisabled;
					goto IL_0308;
				case 2:
					if (value == null)
					{
						goto IL_0266;
					}
					goto IL_02d4;
				case 16:
					num = ((value == null) ? 6 : 15);
					break;
				case 23:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(dodgeStateAction)).OnAfterDeserialize();
						return;
					}
					IL_0308:
					num = 21;
					break;
					IL_01be:
					num = 2;
					break;
					IL_02d4:
					num = 11;
					break;
					IL_0266:
					num = 4;
					break;
					IL_00a0:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 0 : 20);
						break;
					}
					goto IL_01be;
					IL_032a:
					num2 = num3;
					num = 5;
					break;
				}
			}
		}
	}
}
