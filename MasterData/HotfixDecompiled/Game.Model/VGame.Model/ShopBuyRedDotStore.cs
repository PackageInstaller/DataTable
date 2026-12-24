namespace VGame.Model
{
	[MemoryPackable(GenerateType.Object)]
	public class ShopBuyRedDotStore : IMemoryPackable<ShopBuyRedDotStore>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class ShopBuyRedDotStoreFormatter : MemoryPackFormatter<ShopBuyRedDotStore>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ShopBuyRedDotStore value)
			{
				ShopBuyRedDotStore.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref ShopBuyRedDotStore value)
			{
				ShopBuyRedDotStore.Deserialize(ref reader, ref value);
			}
		}

		[MemoryPackOrder(0)]
		public bool Showing;

		static ShopBuyRedDotStore()
		{
			ShopBuyRedDotStore.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1196_default;
			__obf_state_1196_3:
				if (!MemoryPackFormatterProvider.IsRegistered<ShopBuyRedDotStore[]>())
				{
					goto __obf_state_1196_2;
				}
				return;
			__obf_state_1196_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ShopBuyRedDotStore[]>)(new ArrayFormatter<ShopBuyRedDotStore>()));
				return;
			__obf_state_1196_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ShopBuyRedDotStore>)(new ShopBuyRedDotStoreFormatter()));
				goto IL_004d;
			__obf_state_1196_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<ShopBuyRedDotStore>())
					{
						goto __obf_state_1196_0;
					}
					goto IL_004d;
				}
			IL_004d:
				goto __obf_state_1196_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ShopBuyRedDotStore? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (1) : (1));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.Showing);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ShopBuyRedDotStore? value)
		{
			int num = 7;
			bool showing = default;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 4:
					showing = (byte)(0) != 0;
					goto IL_009f;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&showing)));
					if (b != (1))
					{
					}
					goto IL_028e;
				case 21:
					value = null;
					return;
				case 10:
					num2 = 1;
					goto IL_02da;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&showing)));
					_ = 1;
					goto IL_028e;
				case 15:
					if (value == null)
					{
						goto IL_0077;
					}
					goto IL_012c;
				case 2:
					value.Showing = showing;
					return;
				case 9:
					num = ((b > b2) ? 0 : 3);
					break;
				case 14:
					num2 = 1;
					goto IL_02da;
				case 18:
					value.Showing = showing;
					return;
				case 1:
					value = new ShopBuyRedDotStore();
					num = (MemoryPackSerializer.release ? 5 : 12);
					break;
				case 8:
					showing = value.Showing;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&showing)));
					goto IL_012c;
				case 16:
					num = ((value == null) ? 19 : 8);
					break;
				case 6:
					showing = value.Showing;
					goto IL_009f;
				case 17:
					value.Showing = showing;
					return;
				case 20:
					b2 = (byte)num3;
					num = ((b != b2) ? 9 : 16);
					break;
				case 0:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(ShopBuyRedDotStore)), ((b2)), ((b)));
					return;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&showing)));
					goto IL_0077;
				case 3:
					num = ((value == null) ? 4 : 6);
					break;
				case 5:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 17;
						break;
					}
					return;
				case 12:
					if ((1) <= b)
					{
						num = 2;
						break;
					}
					return;
				default:
					{
						if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
						{
							num = (MemoryPackSerializer.release ? 14 : 10);
						}
						else
						{
							num = 21;
						}
						break;
					}
					IL_009f:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 13 : 11);
						break;
					}
					goto IL_028e;
					IL_028e:
					num = 15;
					break;
					IL_012c:
					num = 18;
					break;
					IL_0077:
					num = 1;
					break;
					IL_02da:
					num3 = num2;
					num = 20;
					break;
				}
			}
		}
	}
}
