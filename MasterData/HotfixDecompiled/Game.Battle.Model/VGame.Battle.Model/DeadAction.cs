namespace VGame.Battle.Model
{
	[MemoryPackable(GenerateType.Object)]
	public class DeadAction : ActionTask, IMemoryPackable<DeadAction>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class DeadActionFormatter : MemoryPackFormatter<DeadAction>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DeadAction value)
			{
				DeadAction.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref DeadAction value)
			{
				DeadAction.Deserialize(ref reader, ref value);
			}
		}

		static DeadAction()
		{
			DeadAction.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2397_default;
			__obf_state_2397_default:
				if (!MemoryPackFormatterProvider.IsRegistered<DeadAction>())
				{
					goto __obf_state_2397_1;
				}
				goto IL_001e;
			__obf_state_2397_0:
				if (!MemoryPackFormatterProvider.IsRegistered<DeadAction[]>())
				{
					goto __obf_state_2397_3;
				}
				return;
			__obf_state_2397_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<DeadAction>)(new DeadActionFormatter()));
				goto IL_001e;
			__obf_state_2397_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<DeadAction[]>)(new ArrayFormatter<DeadAction>()));
					return;
				}
			IL_001e:
				goto __obf_state_2397_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DeadAction? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref DeadAction? value)
		{
			int num = 8;
			bool isUserDisabled = default;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			DeadAction deadAction = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 19:
					value._isUserDisabled = isUserDisabled;
					goto IL_0302;
				case 2:
					num = ((value == null) ? 6 : 21);
					break;
				case 14:
					num2 = 1;
					goto IL_0318;
				case 11:
					num = ((value != null) ? 15 : 3);
					break;
				case 1:
					num2 = 1;
					goto IL_0318;
				case 5:
					value._isUserDisabled = isUserDisabled;
					goto IL_0302;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
					}
					goto IL_00e4;
				case 18:
					return;
				case 15:
					isUserDisabled = value._isUserDisabled;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					goto IL_00a9;
				case 7:
					num = ((b <= b2) ? 2 : 0);
					break;
				case 6:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_00df;
				case 12:
					b2 = (byte)num3;
					num = ((b != b2) ? 7 : 11);
					break;
				case 16:
					value._isUserDisabled = isUserDisabled;
					goto IL_0302;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					_ = 1;
					goto IL_00e4;
				case 9:
					value = new DeadAction();
					num = ((!MemoryPackSerializer.release) ? 23 : 20);
					break;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					goto IL_030d;
				case 23:
					if ((1) <= b)
					{
						num = 16;
						break;
					}
					goto IL_0302;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = ((!MemoryPackSerializer.release) ? 1 : 14);
					}
					else
					{
						num = 4;
					}
					break;
				case 21:
					isUserDisabled = value._isUserDisabled;
					goto IL_00df;
				case 4:
					value = null;
					goto IL_0302;
				case 0:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(DeadAction)), ((b2)), ((b)));
					goto IL_0302;
				case 13:
					if (value != null)
					{
						goto IL_00a9;
					}
					goto IL_030d;
				case 20:
					if ((1) <= b)
					{
						num = 5;
						break;
					}
					goto IL_0302;
				case 22:
				{
					DeadAction? obj = value;
					if (obj == null)
					{
						deadAction = obj;
						num = 18;
					}
					else
					{
						deadAction = obj;
						num = 17;
					}
					break;
				}
				case 17:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(deadAction)).OnAfterDeserialize();
						return;
					}
					IL_0302:
					num = 22;
					break;
					IL_0318:
					num3 = num2;
					num = 12;
					break;
					IL_00a9:
					num = 19;
					break;
					IL_030d:
					num = 9;
					break;
					IL_00e4:
					num = 13;
					break;
					IL_00df:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 24 : 10);
						break;
					}
					goto IL_00e4;
				}
			}
		}
	}
}
