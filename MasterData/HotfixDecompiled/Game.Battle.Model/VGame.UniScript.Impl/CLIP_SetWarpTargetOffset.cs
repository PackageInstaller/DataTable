namespace VGame.UniScript.Impl
{
	[Name("设置WarpTargetOffset", 0)]
	[Attachable(new System.Type[] { typeof(ActorActionTrack) })]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_SetWarpTargetOffset : DurationActionClip, IMemoryPackable<CLIP_SetWarpTargetOffset>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CLIP_SetWarpTargetOffsetFormatter : MemoryPackFormatter<CLIP_SetWarpTargetOffset>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_SetWarpTargetOffset value)
			{
				CLIP_SetWarpTargetOffset.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_SetWarpTargetOffset value)
			{
				CLIP_SetWarpTargetOffset.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("MotionWarpOffset")]
		[MemoryPackOrder(0)]
		public TSVector MotionWarpOffset;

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
				goto IL_0018;
				IL_0018:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					((ActionClip)(this)).info;
					return "设置WarpTargetOffset";
				}
				TraceRt.E0((457087985));
				goto IL_0018;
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
				goto IL_0021;
				IL_0021:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return (((ActionClip)(this)).length) > ((FP)(ExprUtility.Multiply((-1691519837), (0))));
				}
				TraceRt.E0((197682472));
				goto IL_0021;
			}
		}

		public CLIP_SetWarpTargetOffset()
		{
			((ActionClip)(this)).length = ((FP)(ExprUtility.Xor((-2097817526), (-2097817525))));
		}

		static CLIP_SetWarpTargetOffset()
		{
			CLIP_SetWarpTargetOffset.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2362_default;
			__obf_state_2362_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_SetWarpTargetOffset>)(new CLIP_SetWarpTargetOffsetFormatter()));
				goto IL_004d;
			__obf_state_2362_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_SetWarpTargetOffset>())
				{
					goto __obf_state_2362_0;
				}
				goto IL_004d;
			__obf_state_2362_2:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_SetWarpTargetOffset[]>())
				{
					goto __obf_state_2362_1;
				}
				return;
			__obf_state_2362_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_SetWarpTargetOffset[]>)(new ArrayFormatter<CLIP_SetWarpTargetOffset>()));
					return;
				}
			IL_004d:
				goto __obf_state_2362_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_SetWarpTargetOffset? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 6 : 6);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._length, in value._uid, in value.MotionWarpOffset);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_SetWarpTargetOffset? value)
		{
			int num = 6;
			int id = default;
			FP fP = default;
			bool enable = default;
			FP fP2 = default;
			int uid = default;
			TSVector motionWarpOffset = default;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 43:
					id = ExprUtility.Multiply((-1691519837), (0));
					fP = default;
					enable = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					fP2 = default;
					uid = 0;
					motionWarpOffset = default;
					goto IL_054c;
				case 44:
					if (5 <= b)
					{
						num = 0;
						break;
					}
					goto IL_046c;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 48;
						break;
					}
					goto IL_0683;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out motionWarpOffset);
					if (b != 6)
					{
					}
					goto IL_0683;
				case 41:
					value._length = fP2;
					goto IL_0357;
				case 31:
					value._enable = enable;
					goto IL_02fe;
				case 8:
					num = ((b > b2) ? 25 : 10);
					break;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 45;
						break;
					}
					goto IL_0683;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 42;
						break;
					}
					goto IL_0683;
				case 4:
					if ((1) <= b)
					{
						num = 22;
						break;
					}
					goto IL_060a;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = (MemoryPackSerializer.release ? 6 : 6);
						num = 38;
					}
					else
					{
						num = 27;
					}
					break;
				case 19:
					num = ((value != null) ? 5 : 40);
					break;
				case 25:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_SetWarpTargetOffset)), ((b2)), ((b)));
					return;
				case 30:
					value.MotionWarpOffset = motionWarpOffset;
					return;
				case 23:
					if (6 <= b)
					{
						num = 16;
						break;
					}
					return;
				case 47:
					value._enable = enable;
					goto IL_01b2;
				case 9:
					if (4 <= b)
					{
						num = 41;
						break;
					}
					goto IL_0357;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, FP, int, TSVector>(out id, out fP, out enable, out fP2, out uid, out motionWarpOffset);
					goto IL_01a6;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 5)
					{
						num = 7;
						break;
					}
					goto IL_0683;
				case 38:
					b2 = (byte)num2;
					num = ((b == b2) ? 19 : 8);
					break;
				case 0:
					value._uid = uid;
					goto IL_046c;
				case 22:
					value._id = id;
					goto IL_060a;
				case 28:
					value._id = id;
					goto IL_0233;
				case 27:
					value = null;
					return;
				case 2:
					if (6 <= b)
					{
						num = 30;
						break;
					}
					return;
				case 5:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					fP2 = value._length;
					uid = value._uid;
					motionWarpOffset = value.MotionWarpOffset;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out motionWarpOffset);
					goto IL_01be;
				case 49:
					value._startTime = fP;
					goto IL_050a;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 3;
						break;
					}
					goto IL_0683;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 18;
						break;
					}
					goto IL_0683;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 5)
					{
						num = 24;
						break;
					}
					goto IL_0683;
				case 26:
					value._uid = uid;
					goto IL_080d;
				case 36:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 1;
						break;
					}
					goto IL_0201;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 17;
						break;
					}
					goto IL_0683;
				case 34:
					value._startTime = fP;
					goto IL_0326;
				case 32:
					if (3 <= b)
					{
						num = 31;
						break;
					}
					goto IL_02fe;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out motionWarpOffset);
					_ = 6;
					goto IL_0683;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 4)
					{
						num = 21;
						break;
					}
					goto IL_0683;
				case 16:
					value.MotionWarpOffset = motionWarpOffset;
					return;
				case 1:
					value._length = fP2;
					goto IL_0201;
				case 39:
					if (2 <= b)
					{
						num = 49;
						break;
					}
					goto IL_050a;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 20;
						break;
					}
					goto IL_0683;
				case 46:
					if (value == null)
					{
						goto IL_01a6;
					}
					goto IL_01be;
				case 37:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					fP2 = value._length;
					uid = value._uid;
					motionWarpOffset = value.MotionWarpOffset;
					goto IL_054c;
				case 35:
					if ((1) <= b)
					{
						num = 28;
						break;
					}
					goto IL_0233;
				case 29:
					value = new CLIP_SetWarpTargetOffset();
					num = (MemoryPackSerializer.release ? 4 : 35);
					break;
				case 11:
					if (2 <= b)
					{
						num = 34;
						break;
					}
					goto IL_0326;
				case 15:
					if (5 <= b)
					{
						num = 26;
						break;
					}
					goto IL_080d;
				case 10:
					num = ((value == null) ? 43 : 37);
					break;
				case 12:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value._length = fP2;
					value._uid = uid;
					value.MotionWarpOffset = motionWarpOffset;
					return;
				case 13:
					{
						if (3 <= b)
						{
							num = 47;
							break;
						}
						goto IL_01b2;
					}
					IL_01b2:
					num = 9;
					break;
					IL_046c:
					num = 23;
					break;
					IL_02fe:
					num = 36;
					break;
					IL_0326:
					num = 13;
					break;
					IL_0357:
					num = 15;
					break;
					IL_0201:
					num = 44;
					break;
					IL_080d:
					num = 2;
					break;
					IL_054c:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 33 : 14);
						break;
					}
					goto IL_0683;
					IL_060a:
					num = 39;
					break;
					IL_050a:
					num = 32;
					break;
					IL_01be:
					num = 12;
					break;
					IL_0233:
					num = 11;
					break;
					IL_0683:
					num = 46;
					break;
					IL_01a6:
					num = 29;
					break;
				}
			}
		}
	}
}
