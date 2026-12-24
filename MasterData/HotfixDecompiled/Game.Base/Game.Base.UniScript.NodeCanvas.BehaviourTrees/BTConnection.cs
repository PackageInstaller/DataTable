namespace Game.Base.UniScript.NodeCanvas.BehaviourTrees
{
	[MemoryPackable(GenerateType.Object)]
	public class BTConnection : Connection, IMemoryPackable<BTConnection>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class BTConnectionFormatter : MemoryPackFormatter<BTConnection>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref BTConnection value)
			{
				BTConnection.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref BTConnection value)
			{
				BTConnection.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(BTConnection?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		static BTConnection()
		{
			BTConnection.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_47_default;
			__obf_state_47_default:
				if (!MemoryPackFormatterProvider.IsRegistered<BTConnection>())
				{
					goto __obf_state_47_0;
				}
				goto IL_004a;
			__obf_state_47_2:
				if (!MemoryPackFormatterProvider.IsRegistered<BTConnection[]>())
				{
					goto __obf_state_47_1;
				}
				return;
			__obf_state_47_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<BTConnection[]>)(new ArrayFormatter<BTConnection>()));
				return;
			__obf_state_47_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<BTConnection>)(new BTConnectionFormatter()));
					goto IL_004a;
				}
			IL_004a:
				goto __obf_state_47_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref BTConnection? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			BTConnection? obj = value;
			if (obj != null)
			{
				((Connection)(obj)).OnBeforeSerialize();
			}
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.sourceNodeID, in value.targetNodeID);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref BTConnection? value)
		{
			int num = 24;
			int num2 = default;
			int num3 = default;
			byte b = default;
			byte b2 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 = 0;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_021c;
				case 10:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 11;
						break;
					}
					goto IL_0291;
				case 17:
					if ((1) <= b)
					{
						num = 12;
						break;
					}
					goto IL_023c;
				case 22:
					if (2 <= b)
					{
						num = 19;
						break;
					}
					return;
				case 12:
					value.sourceNodeID = num2;
					goto IL_023c;
				case 14:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 2)
					{
					}
					goto IL_0291;
				case 3:
					num = ((b > b2) ? 6 : 0);
					break;
				case 0:
					num = ((value == null) ? 1 : 21);
					break;
				case 16:
					if ((1) <= b)
					{
						num = 18;
						break;
					}
					goto IL_0277;
				case 15:
					if (value != null)
					{
						goto IL_02b9;
					}
					goto IL_03a8;
				case 4:
					b2 = (byte)num4;
					num = ((b != b2) ? 3 : 5);
					break;
				case 20:
					num2 = value.sourceNodeID;
					num3 = value.targetNodeID;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_02b9;
				case 6:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(BTConnection)), ((b2)), ((b)));
					return;
				case 25:
					value.targetNodeID = num3;
					return;
				case 2:
					value = new BTConnection();
					num = (MemoryPackSerializer.release ? 16 : 17);
					break;
				case 13:
					value = null;
					return;
				case 18:
					value.sourceNodeID = num2;
					goto IL_0277;
				case 23:
					if (2 <= b)
					{
						num = 25;
						break;
					}
					return;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num4 = ((!MemoryPackSerializer.release) ? 2 : 2);
						num = 4;
					}
					else
					{
						num = 13;
					}
					break;
				case 7:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != (1))
					{
						num = 14;
						break;
					}
					goto IL_0291;
				case 5:
					num = ((value == null) ? 8 : 20);
					break;
				case 11:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					_ = 2;
					goto IL_0291;
				case 8:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out *(int*)((UIntPtr)(&num2)), out *(int*)((UIntPtr)(&num3)));
					goto IL_03a8;
				case 19:
					value.targetNodeID = num3;
					return;
				case 21:
					num2 = value.sourceNodeID;
					num3 = value.targetNodeID;
					goto IL_021c;
				case 9:
					{
						value.sourceNodeID = num2;
						value.targetNodeID = num3;
						return;
					}
					IL_0277:
					num = 23;
					break;
					IL_021c:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 7 : 10);
						break;
					}
					goto IL_0291;
					IL_023c:
					num = 22;
					break;
					IL_0291:
					num = 15;
					break;
					IL_02b9:
					num = 9;
					break;
					IL_03a8:
					num = 2;
					break;
				}
			}
		}
	}
}
