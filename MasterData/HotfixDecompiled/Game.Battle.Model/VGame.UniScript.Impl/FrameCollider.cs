namespace VGame.UniScript.Impl
{
	[MemoryPackable(GenerateType.Object)]
	public class FrameCollider : IMemoryPackable<FrameCollider>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class FrameColliderFormatter : MemoryPackFormatter<FrameCollider>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FrameCollider value)
			{
				FrameCollider.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref FrameCollider value)
			{
				FrameCollider.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("f")]
		[MemoryPackOrder(0)]
		public int frame;

		[fsSerializeAs("c")]
		[MemoryPackOrder(1)]
		public List<ColliderInfo> colliders;

		static FrameCollider()
		{
			FrameCollider.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2334_default;
			__obf_state_2334_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<ColliderInfo>>)(new ListFormatter<ColliderInfo>()));
				return;
			__obf_state_2334_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<FrameCollider[]>)(new ArrayFormatter<FrameCollider>()));
				goto IL_0068;
			__obf_state_2334_1:
				if (!MemoryPackFormatterProvider.IsRegistered<List<ColliderInfo>>())
				{
					goto __obf_state_2334_5;
				}
				return;
			__obf_state_2334_3:
				if (!MemoryPackFormatterProvider.IsRegistered<FrameCollider[]>())
				{
					goto __obf_state_2334_0;
				}
				goto IL_0068;
			__obf_state_2334_default:
				if (!MemoryPackFormatterProvider.IsRegistered<FrameCollider>())
				{
					goto __obf_state_2334_2;
				}
				goto IL_0060;
			__obf_state_2334_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<FrameCollider>)(new FrameColliderFormatter()));
					goto IL_0060;
				}
			IL_0060:
				goto __obf_state_2334_3;
			IL_0068:
				goto __obf_state_2334_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FrameCollider? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.frame);
			ListFormatter.SerializePackable(ref writer, value.colliders);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref FrameCollider? value)
		{
			int num = 15;
			int num2 = default;
			List<ColliderInfo> list = default;
			byte b2 = default;
			int num3 = default;
			byte b = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					list = ListFormatter.DeserializePackable<ColliderInfo>(ref reader);
					goto IL_0243;
				case 2:
					ListFormatter.DeserializePackable(ref reader, ref list);
					if (b2 != 2)
					{
					}
					goto IL_00b3;
				case 19:
					num2 = value.frame;
					list = value.colliders;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					ListFormatter.DeserializePackable(ref reader, ref list);
					goto IL_0113;
				case 12:
					value = null;
					return;
				case 1:
					value = new FrameCollider();
					num = ((!MemoryPackSerializer.release) ? 9 : 21);
					break;
				case 5:
					num = ((value == null) ? 11 : 24);
					break;
				case 25:
					value.frame = num2;
					value.colliders = list;
					return;
				case 22:
					value.frame = num2;
					goto IL_0273;
				case 24:
					num2 = value.frame;
					list = value.colliders;
					goto IL_02a1;
				case 17:
					value.frame = num2;
					goto IL_00d7;
				case 3:
					value.colliders = list;
					return;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b2 != (1))
					{
						num = 13;
						break;
					}
					goto IL_00b3;
				case 4:
					if (2 <= b2)
					{
						num = 7;
						break;
					}
					return;
				case 6:
					if (2 <= b2)
					{
						num = 3;
						break;
					}
					return;
				case 23:
					if (value != null)
					{
						goto IL_0113;
					}
					goto IL_0243;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b2))
					{
						num3 = ((!MemoryPackSerializer.release) ? 2 : 2);
						num = 14;
					}
					else
					{
						num = 12;
					}
					break;
				case 14:
					b = (byte)num3;
					num = ((b2 == b) ? 0 : 18);
					break;
				case 18:
					num = ((b2 > b) ? 20 : 5);
					break;
				case 7:
					value.colliders = list;
					return;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b2 != (1))
					{
						num = 2;
						break;
					}
					goto IL_00b3;
				case 9:
					if ((1) <= b2)
					{
						num = 22;
						break;
					}
					goto IL_0273;
				case 21:
					if ((1) <= b2)
					{
						num = 17;
						break;
					}
					goto IL_00d7;
				case 20:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(FrameCollider)), ((b)), ((b2)));
					return;
				case 13:
					ListFormatter.DeserializePackable(ref reader, ref list);
					_ = 2;
					goto IL_00b3;
				case 0:
					num = ((value != null) ? 19 : 8);
					break;
				case 11:
					{
						num2 = 0;
						list = null;
						goto IL_02a1;
					}
					IL_00d7:
					num = 4;
					break;
					IL_02a1:
					if (b2 != 0)
					{
						num = (MemoryPackSerializer.release ? 10 : 16);
						break;
					}
					goto IL_00b3;
					IL_0113:
					num = 25;
					break;
					IL_0273:
					num = 6;
					break;
					IL_00b3:
					num = 23;
					break;
					IL_0243:
					num = 1;
					break;
				}
			}
		}
	}
}
