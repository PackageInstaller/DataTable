namespace VGame.Battle.Model
{
	[MemoryPackable(GenerateType.Object)]
	public class HurtAction : ActionTask, IMemoryPackable<HurtAction>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class HurtActionFormatter : MemoryPackFormatter<HurtAction>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref HurtAction value)
			{
				HurtAction.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref HurtAction value)
			{
				HurtAction.Deserialize(ref reader, ref value);
			}
		}

		static HurtAction()
		{
			HurtAction.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2401_default;
			__obf_state_2401_3:
				if (!MemoryPackFormatterProvider.IsRegistered<HurtAction[]>())
				{
					goto __obf_state_2401_2;
				}
				return;
			__obf_state_2401_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<HurtAction[]>)(new ArrayFormatter<HurtAction>()));
				return;
			__obf_state_2401_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<HurtAction>)(new HurtActionFormatter()));
				goto IL_0034;
			__obf_state_2401_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<HurtAction>())
					{
						goto __obf_state_2401_0;
					}
					goto IL_0034;
				}
			IL_0034:
				goto __obf_state_2401_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref HurtAction? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref HurtAction? value)
		{
			int num = 24;
			bool isUserDisabled = default;
			byte b = default;
			byte b2 = default;
			HurtAction hurtAction = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 21:
					value = new HurtAction();
					num = (MemoryPackSerializer.release ? 16 : 5);
					break;
				case 17:
					num2 = 1;
					goto IL_0327;
				case 13:
					num = ((value == null) ? 23 : 9);
					break;
				case 20:
					value._isUserDisabled = isUserDisabled;
					goto IL_0075;
				case 16:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 0;
						break;
					}
					goto IL_0075;
				case 10:
					isUserDisabled = value._isUserDisabled;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					goto IL_01ee;
				case 8:
					return;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					goto IL_025e;
				case 4:
					value._isUserDisabled = isUserDisabled;
					goto IL_0075;
				case 9:
					isUserDisabled = value._isUserDisabled;
					goto IL_015b;
				case 19:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(HurtAction)), ((b2)), ((b)));
					goto IL_0075;
				case 23:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_015b;
				case 7:
					value = null;
					goto IL_0075;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
					}
					goto IL_0093;
				case 2:
				{
					HurtAction? obj = value;
					if (obj == null)
					{
						hurtAction = obj;
						num = 8;
					}
					else
					{
						hurtAction = obj;
						num = 3;
					}
					break;
				}
				case 0:
					value._isUserDisabled = isUserDisabled;
					goto IL_0075;
				case 14:
					b2 = (byte)num3;
					num = ((b != b2) ? 1 : 6);
					break;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = (MemoryPackSerializer.release ? 17 : 12);
					}
					else
					{
						num = 7;
					}
					break;
				case 1:
					num = ((b <= b2) ? 13 : 19);
					break;
				case 11:
					if (value != null)
					{
						goto IL_01ee;
					}
					goto IL_025e;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					_ = 1;
					goto IL_0093;
				case 6:
					num = ((value == null) ? 18 : 10);
					break;
				case 12:
					num2 = 1;
					goto IL_0327;
				case 5:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 20;
						break;
					}
					goto IL_0075;
				case 3:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(hurtAction)).OnAfterDeserialize();
						return;
					}
					IL_0327:
					num3 = num2;
					num = 14;
					break;
					IL_0093:
					num = 11;
					break;
					IL_025e:
					num = 21;
					break;
					IL_01ee:
					num = 4;
					break;
					IL_0075:
					num = 2;
					break;
					IL_015b:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 15 : 22);
						break;
					}
					goto IL_0093;
				}
			}
		}
	}
}
