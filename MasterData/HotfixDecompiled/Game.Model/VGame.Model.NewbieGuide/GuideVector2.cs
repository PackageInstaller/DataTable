namespace VGame.Model.NewbieGuide
{
	[MemoryPackable(GenerateType.Object)]
	public class GuideVector2 : IMemoryPackable<GuideVector2>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GuideVector2Formatter : MemoryPackFormatter<GuideVector2>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideVector2 value)
			{
				GuideVector2.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GuideVector2 value)
			{
				GuideVector2.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("x")]
		[MemoryPackOrder(0)]
		public float X;

		[fsSerializeAs("y")]
		[MemoryPackOrder(1)]
		public float Y;

		[MemoryPackConstructor]
		public GuideVector2()
		{
		}

		public GuideVector2(float x, float y)
		{
			X = x;
			Y = y;
		}

		static GuideVector2()
		{
			GuideVector2.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!MemoryPackFormatterProvider.IsRegistered<GuideVector2[]>())
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideVector2[]>)(new ArrayFormatter<GuideVector2>()));
					return;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<GuideVector2>())
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideVector2>)(new GuideVector2Formatter()));
					break;
				}
				num = 2;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideVector2? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.X, in value.Y);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GuideVector2? value)
		{
			int num = 10;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			float x = default;
			float y = default;
			while (true)
			{
				switch (num)
				{
				case 25:
					if ((1) <= b)
					{
						num = 9;
						break;
					}
					goto IL_01b6;
				case 1:
					num = ((value != null) ? 12 : 21);
					break;
				case 24:
					if (value == null)
					{
						goto IL_0164;
					}
					goto IL_0261;
				case 13:
					num = ((b > b2) ? 3 : 1);
					break;
				case 0:
					if (2 <= b)
					{
						num = 20;
						break;
					}
					return;
				case 7:
					b2 = (byte)num2;
					num = ((b == b2) ? 4 : 13);
					break;
				case 3:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(GuideVector2)), ((b2)), ((b)));
					return;
				case 21:
					x = 1913848805;
					y = 1913848805;
					goto IL_0120;
				case 22:
					value.X = x;
					goto IL_0255;
				case 5:
					value.X = x;
					value.Y = y;
					return;
				case 17:
					x = value.X;
					y = value.Y;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&x)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&y)));
					goto IL_0261;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&y)));
					if (b != 2)
					{
					}
					goto IL_00d0;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = ((!MemoryPackSerializer.release) ? 2 : 2);
						num = 7;
					}
					else
					{
						num = 2;
					}
					break;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&x)));
					if (b != (1))
					{
						num = 6;
						break;
					}
					goto IL_00d0;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&x)));
					if (b != (1))
					{
						num = 11;
						break;
					}
					goto IL_00d0;
				case 18:
					value.Y = y;
					return;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float, float>(out *(float*)((UIntPtr)(&x)), out *(float*)((UIntPtr)(&y)));
					goto IL_0164;
				case 16:
					if (2 <= b)
					{
						num = 18;
						break;
					}
					return;
				case 20:
					value.Y = y;
					return;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&y)));
					_ = 2;
					goto IL_00d0;
				case 9:
					value.X = x;
					goto IL_01b6;
				case 4:
					num = ((value == null) ? 15 : 17);
					break;
				case 2:
					value = null;
					return;
				case 12:
					x = value.X;
					y = value.Y;
					goto IL_0120;
				case 14:
					value = new GuideVector2();
					num = (MemoryPackSerializer.release ? 8 : 25);
					break;
				case 8:
					{
						if ((1) <= b)
						{
							num = 22;
							break;
						}
						goto IL_0255;
					}
					IL_0120:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 23 : 19);
						break;
					}
					goto IL_00d0;
					IL_01b6:
					num = 16;
					break;
					IL_00d0:
					num = 24;
					break;
					IL_0261:
					num = 5;
					break;
					IL_0164:
					num = 14;
					break;
					IL_0255:
					num = 0;
					break;
				}
			}
		}
	}
}
