namespace VGame.UniScript.Impl
{
	[Name("设置闪避状态", 0)]
	[Attachable(new System.Type[] { typeof(ActorActionTrack) })]
	[MemoryPackable(GenerateType.Object)]
	[Obsolete]
	public class CLIP_SetDodgeState : DurationActionClip, IMemoryPackable<CLIP_SetDodgeState>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CLIP_SetDodgeStateFormatter : MemoryPackFormatter<CLIP_SetDodgeState>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_SetDodgeState value)
			{
				CLIP_SetDodgeState.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_SetDodgeState value)
			{
				CLIP_SetDodgeState.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		[fsHideInInspector]
		public bool bEnter;

		[fsHideInInspector]
		public List<ColliderInfo> tempColliders = new List<ColliderInfo>();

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
				goto IL_0037;
				IL_0037:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					((ActionClip)(this)).info;
					return "设置闪避状态";
				}
				TraceRt.E0((84835925));
				goto IL_0037;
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
				goto IL_003a;
				IL_003a:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return (((ActionClip)(this)).length) > ((FP)(0));
				}
				TraceRt.E0((486670408));
				goto IL_003a;
			}
		}

		public CLIP_SetDodgeState()
		{
			((ActionClip)(this)).length = ((FP)(ExprUtility.Xor((-2097817526), (-2097817525))));
		}

		static CLIP_SetDodgeState()
		{
			CLIP_SetDodgeState.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2360_default;
			__obf_state_2360_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_SetDodgeState>())
				{
					goto __obf_state_2360_0;
				}
				goto IL_002c;
			__obf_state_2360_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_SetDodgeState[]>)(new ArrayFormatter<CLIP_SetDodgeState>()));
				return;
			__obf_state_2360_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_SetDodgeState>)(new CLIP_SetDodgeStateFormatter()));
				goto IL_002c;
			__obf_state_2360_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<CLIP_SetDodgeState[]>())
					{
						goto __obf_state_2360_2;
					}
					return;
				}
			IL_002c:
				goto __obf_state_2360_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_SetDodgeState? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_SetDodgeState? value)
		{
			int num = 15;
			byte b = default;
			int uid = default;
			FP fP2 = default;
			int id = default;
			bool enable = default;
			FP fP = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 25:
					if ((1) <= b)
					{
						num = 40;
						break;
					}
					goto IL_0254;
				case 3:
					if (5 <= b)
					{
						num = 9;
						break;
					}
					return;
				case 31:
					value._uid = uid;
					return;
				case 9:
					value._uid = uid;
					return;
				case 32:
					value._startTime = fP2;
					goto IL_04ea;
				case 10:
					if (2 <= b)
					{
						num = 38;
						break;
					}
					goto IL_06b9;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 2)
					{
						num = 37;
						break;
					}
					goto IL_0519;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 23;
						break;
					}
					goto IL_0519;
				case 30:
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
					goto IL_02d1;
				case 19:
					value = null;
					return;
				case 38:
					value._startTime = fP2;
					goto IL_06b9;
				case 0:
					if (2 <= b)
					{
						num = 32;
						break;
					}
					goto IL_04ea;
				case 5:
					if (4 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0712;
				case 42:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_SetDodgeState)), ((b2)), ((b)));
					return;
				case 2:
					value._enable = enable;
					goto IL_00ff;
				case 28:
					value._length = fP;
					goto IL_00d9;
				case 36:
					value._id = id;
					goto IL_02b9;
				case 11:
					if ((1) <= b)
					{
						num = 36;
						break;
					}
					goto IL_02b9;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 12;
						break;
					}
					goto IL_0519;
				case 17:
					value._id = id;
					value._startTime = fP2;
					value._enable = enable;
					value._length = fP;
					value._uid = uid;
					return;
				case 13:
					value = new CLIP_SetDodgeState();
					num = (MemoryPackSerializer.release ? 11 : 25);
					break;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 16;
						break;
					}
					goto IL_0519;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					_ = 5;
					goto IL_0519;
				case 26:
					if (3 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0485;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 2)
					{
						num = 21;
						break;
					}
					goto IL_0519;
				case 20:
					b2 = (byte)num2;
					num = ((b != b2) ? 41 : 39);
					break;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 22;
						break;
					}
					goto IL_0519;
				case 14:
					if (4 <= b)
					{
						num = 28;
						break;
					}
					goto IL_00d9;
				case 7:
					id = value._id;
					fP2 = value._startTime;
					enable = value._enable;
					fP = value._length;
					uid = value._uid;
					goto IL_0238;
				case 41:
					num = ((b > b2) ? 42 : 24);
					break;
				case 4:
					if (3 <= b)
					{
						num = 2;
						break;
					}
					goto IL_00ff;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 19;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 5 : 5);
					num = 20;
					break;
				case 1:
					id = 0;
					fP2 = default;
					enable = (byte)(0) != 0;
					fP = default;
					uid = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0238;
				case 39:
					num = ((value != null) ? 30 : 27);
					break;
				case 34:
					if (value != null)
					{
						goto IL_02d1;
					}
					goto IL_03e0;
				case 24:
					num = ((value != null) ? 7 : 1);
					break;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 8;
						break;
					}
					goto IL_0519;
				case 43:
					if (5 <= b)
					{
						num = 31;
						break;
					}
					return;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, FP, int>(out id, out fP2, out enable, out fP, out uid);
					goto IL_03e0;
				case 40:
					value._id = id;
					goto IL_0254;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 5)
					{
					}
					goto IL_0519;
				case 6:
					value._enable = enable;
					goto IL_0485;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 33;
						break;
					}
					goto IL_0519;
				case 35:
					{
						value._length = fP;
						goto IL_0712;
					}
					IL_04ea:
					num = 4;
					break;
					IL_02b9:
					num = 10;
					break;
					IL_03e0:
					num = 13;
					break;
					IL_00d9:
					num = 3;
					break;
					IL_00ff:
					num = 5;
					break;
					IL_0712:
					num = 43;
					break;
					IL_0238:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 18 : 29);
						break;
					}
					goto IL_0519;
					IL_02d1:
					num = 17;
					break;
					IL_0254:
					num = 0;
					break;
					IL_0519:
					num = 34;
					break;
					IL_0485:
					num = 14;
					break;
					IL_06b9:
					num = 26;
					break;
				}
			}
		}
	}
}
