namespace VGame.UniScript.Impl
{
	[Name("关闭受击框", 0)]
	[Attachable(new System.Type[] { typeof(ActorActionTrack) })]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_ClearHurtCollider : DurationActionClip, IMemoryPackable<CLIP_ClearHurtCollider>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CLIP_ClearHurtColliderFormatter : MemoryPackFormatter<CLIP_ClearHurtCollider>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_ClearHurtCollider value)
			{
				CLIP_ClearHurtCollider.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_ClearHurtCollider value)
			{
				CLIP_ClearHurtCollider.Deserialize(ref reader, ref value);
			}
		}

		[fsHideInInspector]
		public List<ColliderInfo> tempColliders = new List<ColliderInfo>();

		[NonSerialized]
		[fsHideInInspector]
		public bool bEnter;

		public override string info
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0029;
				IL_0029:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					((ActionClip)(this)).info;
					return "关闭受击框";
				}
				TraceRt.E0((133199241));
				goto IL_0029;
			}
		}

		public override bool isValid
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0040;
				IL_0040:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return (((ActionClip)(this)).length) > ((FP)(ExprUtility.Multiply((-1691519837), (0))));
				}
				TraceRt.E0((115363364));
				goto IL_0040;
			}
		}

		public CLIP_ClearHurtCollider()
		{
			((ActionClip)(this)).length = ((FP)(1));
		}

		static CLIP_ClearHurtCollider()
		{
			CLIP_ClearHurtCollider.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2328_default;
			__obf_state_2328_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_ClearHurtCollider[]>)(new ArrayFormatter<CLIP_ClearHurtCollider>()));
				return;
			__obf_state_2328_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_ClearHurtCollider>)(new CLIP_ClearHurtColliderFormatter()));
				goto IL_0050;
			__obf_state_2328_3:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_ClearHurtCollider[]>())
				{
					goto __obf_state_2328_2;
				}
				return;
			__obf_state_2328_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<CLIP_ClearHurtCollider>())
					{
						goto __obf_state_2328_0;
					}
					goto IL_0050;
				}
			IL_0050:
				goto __obf_state_2328_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_ClearHurtCollider? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 5 : 5);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._length, in value._uid);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_ClearHurtCollider? value)
		{
			int num = 11;
			FP fP = default;
			byte b = default;
			FP fP2 = default;
			int num2 = default;
			int id = default;
			bool enable = default;
			int uid = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 31:
					value._length = fP;
					goto IL_04e5;
				case 43:
					if (3 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0580;
				case 40:
					value._startTime = fP2;
					goto IL_0170;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = ((!MemoryPackSerializer.release) ? 5 : 5);
						num = 28;
					}
					else
					{
						num = 5;
					}
					break;
				case 22:
					value._startTime = fP2;
					goto IL_026f;
				case 1:
					if (2 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0170;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, FP, int>(out id, out fP2, out enable, out fP, out uid);
					goto IL_02ab;
				case 8:
					if (5 <= b)
					{
						num = 20;
						break;
					}
					return;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 7;
						break;
					}
					goto IL_027b;
				case 28:
					b2 = (byte)num2;
					num = ((b == b2) ? 39 : 37);
					break;
				case 42:
					value._enable = enable;
					goto IL_04d9;
				case 12:
					value._uid = uid;
					return;
				case 21:
					if (3 <= b)
					{
						num = 42;
						break;
					}
					goto IL_04d9;
				case 38:
					if ((1) <= b)
					{
						num = 32;
						break;
					}
					goto IL_0263;
				case 25:
					value._enable = enable;
					goto IL_0580;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 5)
					{
					}
					goto IL_027b;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 2)
					{
						num = 29;
						break;
					}
					goto IL_027b;
				case 33:
					id = value._id;
					fP2 = value._startTime;
					enable = value._enable;
					fP = value._length;
					uid = value._uid;
					goto IL_0188;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 35;
						break;
					}
					goto IL_027b;
				case 3:
					value._id = id;
					value._startTime = fP2;
					value._enable = enable;
					value._length = fP;
					value._uid = uid;
					return;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 4)
					{
						num = 13;
						break;
					}
					goto IL_027b;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 18;
						break;
					}
					goto IL_027b;
				case 10:
					if (5 <= b)
					{
						num = 12;
						break;
					}
					return;
				case 15:
					num = ((value == null) ? 16 : 33);
					break;
				case 16:
					id = ExprUtility.Multiply((-1691519837), (0));
					fP2 = default;
					enable = (byte)(0) != 0;
					fP = default;
					uid = 0;
					goto IL_0188;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 41;
						break;
					}
					goto IL_027b;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 2)
					{
						num = 0;
						break;
					}
					goto IL_027b;
				case 34:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 4;
						break;
					}
					goto IL_0124;
				case 9:
					value = new CLIP_ClearHurtCollider();
					num = ((!MemoryPackSerializer.release) ? 34 : 38);
					break;
				case 6:
					if (4 <= b)
					{
						num = 36;
						break;
					}
					goto IL_01ce;
				case 32:
					value._id = id;
					goto IL_0263;
				case 2:
					if (value == null)
					{
						goto IL_02ab;
					}
					goto IL_03fd;
				case 20:
					value._uid = uid;
					return;
				case 39:
					num = ((value != null) ? 24 : 23);
					break;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					_ = 5;
					goto IL_027b;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 19;
						break;
					}
					goto IL_027b;
				case 30:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_ClearHurtCollider)), ((b2)), ((b)));
					return;
				case 5:
					value = null;
					return;
				case 4:
					value._id = id;
					goto IL_0124;
				case 37:
					num = ((b <= b2) ? 15 : 30);
					break;
				case 26:
					if (2 <= b)
					{
						num = 22;
						break;
					}
					goto IL_026f;
				case 24:
					id = value._id;
					fP2 = value._startTime;
					enable = value._enable;
					fP = value._length;
					uid = value._uid;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					goto IL_03fd;
				case 14:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 31;
						break;
					}
					goto IL_04e5;
				case 36:
					{
						value._length = fP;
						goto IL_01ce;
					}
					IL_0263:
					num = 26;
					break;
					IL_0170:
					num = 43;
					break;
					IL_03fd:
					num = 3;
					break;
					IL_01ce:
					num = 10;
					break;
					IL_04d9:
					num = 14;
					break;
					IL_0124:
					num = 1;
					break;
					IL_0580:
					num = 6;
					break;
					IL_027b:
					num = 2;
					break;
					IL_04e5:
					num = 8;
					break;
					IL_02ab:
					num = 9;
					break;
					IL_0188:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 27 : 17);
						break;
					}
					goto IL_027b;
					IL_026f:
					num = 21;
					break;
				}
			}
		}
	}
}
