namespace VGame.Battle.Model
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class CircleObject : Area, IMemoryPackable<CircleObject>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CircleObjectFormatter : MemoryPackFormatter<CircleObject>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CircleObject value)
			{
				CircleObject.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CircleObject value)
			{
				CircleObject.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("x")]
		[MemoryPackOrder(0)]
		public FP x;

		[fsSerializeAs("y")]
		[MemoryPackOrder(1)]
		public FP y;

		[fsSerializeAs("z")]
		[MemoryPackOrder(2)]
		public FP z;

		[fsSerializeAs("r")]
		[MemoryPackOrder(3)]
		public FP r;

		[fsHideInInspector]
		public FP rr2;

		private int m_sceneId;

		public int sceneId => m_sceneId;

		[MemoryPackConstructor]
		public CircleObject()
		{
			r = (FP)(0);
			rr2 = (FP)(0);
			base..ctor();
		}

		public CircleObject(FP x, FP y, FP z, FP radius)
		{
			r = (FP)(ExprUtility.Multiply((-1691519837), (0)));
			rr2 = (FP)(ExprUtility.Multiply((-1691519837), (0)));
			base..ctor();
			this.x = x;
			this.y = y;
			this.z = z;
			r = radius;
			rr2 = (r) * (r);
		}

		public bool Contains(FP x, FP z, FP y = default(FP))
		{
			FP fP = (((x) - (this.x)) * ((x) - (this.x))) + (((z) - (this.z)) * ((z) - (this.z)));
			return ((r) * (r)) >= (fP);
		}

		static CircleObject()
		{
			CircleObject.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2449_default;
			__obf_state_2449_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CircleObject>())
				{
					goto __obf_state_2449_0;
				}
				goto IL_0063;
			__obf_state_2449_2:
				if (!MemoryPackFormatterProvider.IsRegistered<CircleObject[]>())
				{
					goto __obf_state_2449_1;
				}
				return;
			__obf_state_2449_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CircleObject[]>)(new ArrayFormatter<CircleObject>()));
				return;
			__obf_state_2449_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CircleObject>)(new CircleObjectFormatter()));
					goto IL_0063;
				}
			IL_0063:
				goto __obf_state_2449_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CircleObject? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (4) : ExprUtility.Add((2018297415), (-2018297411)));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.x, in value.y, in value.z, in value.r);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CircleObject? value)
		{
			int num = 26;
			FP fP3 = default;
			FP fP4 = default;
			FP fP = default;
			byte b = default;
			FP fP2 = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 1:
					value.y = fP3;
					goto IL_00b3;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP4);
					_ = 4;
					goto IL_02d2;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 3)
					{
						num = 15;
						break;
					}
					goto IL_02d2;
				case 9:
					value.x = fP2;
					goto IL_0225;
				case 10:
					value.x = fP2;
					goto IL_0273;
				case 0:
					fP2 = value.x;
					fP3 = value.y;
					fP = value.z;
					fP4 = value.r;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP4);
					goto IL_00cb;
				case 37:
					num3 = 4;
					goto IL_0647;
				case 32:
					value = new CircleObject();
					num = (MemoryPackSerializer.release ? 25 : 39);
					break;
				case 12:
					fP2 = default;
					fP3 = default;
					fP = default;
					fP4 = default;
					goto IL_03e3;
				case 28:
					if (3 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0545;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 3)
					{
						num = 16;
						break;
					}
					goto IL_02d2;
				case 29:
					num = ((value == null) ? 12 : 3);
					break;
				case 17:
					value.y = fP3;
					goto IL_049a;
				case 39:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 10;
						break;
					}
					goto IL_0273;
				case 35:
					if (2 <= b)
					{
						num = 17;
						break;
					}
					goto IL_049a;
				case 30:
					num3 = 4;
					goto IL_0647;
				case 3:
					fP2 = value.x;
					fP3 = value.y;
					fP = value.z;
					fP4 = value.r;
					goto IL_03e3;
				case 18:
					num = ((b <= b2) ? 29 : 7);
					break;
				case 11:
					b2 = (byte)num2;
					num = ((b == b2) ? 4 : 18);
					break;
				case 7:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CircleObject)), ((b2)), ((b)));
					return;
				case 22:
					value.z = fP;
					goto IL_0367;
				case 20:
					value.x = fP2;
					value.y = fP3;
					value.z = fP;
					value.r = fP4;
					return;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP3);
					if (b != 2)
					{
						num = 21;
						break;
					}
					goto IL_02d2;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 14;
						break;
					}
					goto IL_02d2;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP4);
					if (b != 4)
					{
					}
					goto IL_02d2;
				case 5:
					if (value != null)
					{
						goto IL_00cb;
					}
					goto IL_0451;
				case 27:
					value.r = fP4;
					return;
				case 8:
					value = null;
					return;
				case 34:
					value.r = fP4;
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = (MemoryPackSerializer.release ? 37 : 30);
					}
					else
					{
						num = 8;
					}
					break;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP, FP, FP, FP>(out fP2, out fP3, out fP, out fP4);
					goto IL_0451;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != (1))
					{
						num = 33;
						break;
					}
					goto IL_02d2;
				case 25:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 9;
						break;
					}
					goto IL_0225;
				case 31:
					if (3 <= b)
					{
						num = 22;
						break;
					}
					goto IL_0367;
				case 4:
					num = ((value == null) ? 19 : 0);
					break;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP3);
					if (b != 2)
					{
						num = 2;
						break;
					}
					goto IL_02d2;
				case 23:
					if (2 <= b)
					{
						num = 1;
						break;
					}
					goto IL_00b3;
				case 13:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 27;
						break;
					}
					return;
				case 36:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 34;
						break;
					}
					return;
				case 6:
					{
						value.z = fP;
						goto IL_0545;
					}
					IL_049a:
					num = 28;
					break;
					IL_0273:
					num = 23;
					break;
					IL_0225:
					num = 35;
					break;
					IL_0545:
					num = 13;
					break;
					IL_03e3:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 38 : 24);
						break;
					}
					goto IL_02d2;
					IL_00b3:
					num = 31;
					break;
					IL_0451:
					num = 32;
					break;
					IL_0367:
					num = 36;
					break;
					IL_02d2:
					num = 5;
					break;
					IL_0647:
					num2 = num3;
					num = 11;
					break;
					IL_00cb:
					num = 20;
					break;
				}
			}
		}
	}
}
