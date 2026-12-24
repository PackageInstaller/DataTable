namespace VGame.UniScript.Impl
{
	[Attachable(new System.Type[] { typeof(ActorActionTrack) })]
	[Name("忽略浮空区间", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_IgnoreFloat : ActionClip, IMemoryPackable<CLIP_IgnoreFloat>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CLIP_IgnoreFloatFormatter : MemoryPackFormatter<CLIP_IgnoreFloat>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_IgnoreFloat value)
			{
				CLIP_IgnoreFloat.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_IgnoreFloat value)
			{
				CLIP_IgnoreFloat.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("_length")]
		[MemoryPackOrder(0)]
		[MemoryPackInclude]
		internal FP _length;

		public PhysicsComponent physicsComp;

		[fsHideInInspector]
		public bool needRestore;

		public override FP length
		{
			get
			{
				return _length;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_0020;
				IL_0020:
				num = 3;
				goto IL_0008;
				IL_0008:
				CLIP_IgnoreFloat cLIP_IgnoreFloat = default;
				FP fP = default;
				while (true)
				{
					CLIP_IgnoreFloat cLIP_IgnoreFloat2;
					FP fP2;
					switch (num)
					{
					case 0:
						cLIP_IgnoreFloat2 = cLIP_IgnoreFloat;
						fP2 = __TraceHelpers.W_FP((fP), (364702516));
						goto IL_0082;
					case 3:
						cLIP_IgnoreFloat2 = this;
						fP2 = value;
						if (TraceRt.On)
						{
							fP = fP2;
							cLIP_IgnoreFloat = cLIP_IgnoreFloat2;
							num = 0;
							continue;
						}
						goto IL_0082;
					case 1:
						{
							cLIP_IgnoreFloat._length = fP;
							return;
						}
						IL_0082:
						fP = fP2;
						cLIP_IgnoreFloat = cLIP_IgnoreFloat2;
						num = 1;
						continue;
					}
					break;
				}
				int num2 = 289236187;
				long serializedValue = value._serializedValue;
				TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
				goto IL_0020;
			}
		}

		static CLIP_IgnoreFloat()
		{
			CLIP_IgnoreFloat.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2336_default;
			__obf_state_2336_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_IgnoreFloat>)(new CLIP_IgnoreFloatFormatter()));
				goto IL_0066;
			__obf_state_2336_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_IgnoreFloat[]>)(new ArrayFormatter<CLIP_IgnoreFloat>()));
				return;
			__obf_state_2336_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_IgnoreFloat>())
				{
					goto __obf_state_2336_2;
				}
				goto IL_0066;
			__obf_state_2336_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<CLIP_IgnoreFloat[]>())
					{
						goto __obf_state_2336_0;
					}
					return;
				}
			IL_0066:
				goto __obf_state_2336_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_IgnoreFloat? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 5 : 5);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._uid, in value._length);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_IgnoreFloat? value)
		{
			int num = 20;
			byte b = default;
			int num2 = default;
			int id = default;
			FP fP = default;
			bool enable = default;
			int uid = default;
			FP fP2 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = (MemoryPackSerializer.release ? 5 : 5);
						num = 41;
					}
					else
					{
						num = 8;
					}
					break;
				case 43:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value._uid = uid;
					value._length = fP2;
					return;
				case 18:
					num = ((value != null) ? 21 : 42);
					break;
				case 28:
					num = ((value == null) ? 6 : 2);
					break;
				case 27:
					value._enable = enable;
					goto IL_0387;
				case 3:
					if (3 <= b)
					{
						num = 38;
						break;
					}
					goto IL_03f5;
				case 39:
					value._id = id;
					goto IL_02b4;
				case 21:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					fP2 = value._length;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					goto IL_05ac;
				case 5:
					if (value != null)
					{
						goto IL_05ac;
					}
					goto IL_0697;
				case 13:
					if (4 <= b)
					{
						num = 15;
						break;
					}
					goto IL_037b;
				case 25:
					if (5 <= b)
					{
						num = 40;
						break;
					}
					return;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, int, FP>(out id, out fP, out enable, out uid, out fP2);
					goto IL_0697;
				case 34:
					value._startTime = fP;
					goto IL_057a;
				case 38:
					value._enable = enable;
					goto IL_03f5;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 11;
						break;
					}
					goto IL_0664;
				case 23:
					if (2 <= b)
					{
						num = 34;
						break;
					}
					goto IL_057a;
				case 8:
					value = null;
					return;
				case 33:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 30;
						break;
					}
					goto IL_022a;
				case 16:
					if (5 <= b)
					{
						num = 29;
						break;
					}
					return;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 5)
					{
					}
					goto IL_0664;
				case 29:
					value._length = fP2;
					return;
				case 12:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_IgnoreFloat)), ((b2)), ((b)));
					return;
				case 24:
					value._uid = uid;
					goto IL_00cc;
				case 30:
					value._id = id;
					goto IL_022a;
				case 14:
					if (2 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0393;
				case 1:
					value._startTime = fP;
					goto IL_0393;
				case 15:
					value._uid = uid;
					goto IL_037b;
				case 17:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 24;
						break;
					}
					goto IL_00cc;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 4;
						break;
					}
					goto IL_0664;
				case 22:
					value = new CLIP_IgnoreFloat();
					num = ((!MemoryPackSerializer.release) ? 0 : 33);
					break;
				case 31:
					num = ((b <= b2) ? 28 : 12);
					break;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 26;
						break;
					}
					goto IL_0664;
				case 2:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					fP2 = value._length;
					goto IL_021f;
				case 0:
					if ((1) <= b)
					{
						num = 39;
						break;
					}
					goto IL_02b4;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					_ = 5;
					goto IL_0664;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 36;
						break;
					}
					goto IL_0664;
				case 40:
					value._length = fP2;
					return;
				case 9:
					if (3 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0387;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 35;
						break;
					}
					goto IL_0664;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 4)
					{
						num = 37;
						break;
					}
					goto IL_0664;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 4)
					{
						num = 19;
						break;
					}
					goto IL_0664;
				case 41:
					b2 = (byte)num2;
					num = ((b != b2) ? 31 : 18);
					break;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 7;
						break;
					}
					goto IL_0664;
				case 6:
					{
						id = 0;
						fP = default;
						enable = (byte)(0) != 0;
						uid = 0;
						fP2 = default;
						goto IL_021f;
					}
					IL_0664:
					num = 5;
					break;
					IL_057a:
					num = 3;
					break;
					IL_021f:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 10 : 32);
						break;
					}
					goto IL_0664;
					IL_037b:
					num = 16;
					break;
					IL_0697:
					num = 22;
					break;
					IL_05ac:
					num = 43;
					break;
					IL_02b4:
					num = 14;
					break;
					IL_0393:
					num = 9;
					break;
					IL_00cc:
					num = 25;
					break;
					IL_03f5:
					num = 13;
					break;
					IL_022a:
					num = 23;
					break;
					IL_0387:
					num = 17;
					break;
				}
			}
		}
	}
}
