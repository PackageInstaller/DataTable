namespace VGame.UniScript.Impl
{
	[Name("等待派生", 0)]
	[Attachable(new System.Type[] { typeof(ActorActionTrack) })]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_WaitDerive : DurationActionClip, IMemoryPackable<CLIP_WaitDerive>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CLIP_WaitDeriveFormatter : MemoryPackFormatter<CLIP_WaitDerive>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_WaitDerive value)
			{
				CLIP_WaitDerive.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_WaitDerive value)
			{
				CLIP_WaitDerive.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("ob")]
		[MemoryPackOrder(0)]
		public cfg.Perform.EPerformType PerformStandard;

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
				goto IL_0020;
				IL_0020:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					((ActionClip)(this)).info;
					return "等待派生";
				}
				TraceRt.E0((74284981));
				goto IL_0020;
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
				goto IL_0029;
				IL_0029:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return (((ActionClip)(this)).length) > ((FP)(0));
				}
				TraceRt.E0((300739814));
				goto IL_0029;
			}
		}

		public CLIP_WaitDerive()
		{
			((ActionClip)(this)).length = ((FP)(1));
		}

		static CLIP_WaitDerive()
		{
			CLIP_WaitDerive.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2371_default;
			__obf_state_2371_3:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_WaitDerive[]>())
				{
					goto __obf_state_2371_5;
				}
				goto IL_002e;
			__obf_state_2371_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.Perform.EPerformType>)(new UnmanagedFormatter<cfg.Perform.EPerformType>()));
				return;
			__obf_state_2371_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_WaitDerive>())
				{
					goto __obf_state_2371_2;
				}
				goto IL_005d;
			__obf_state_2371_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_WaitDerive>)(new CLIP_WaitDeriveFormatter()));
				goto IL_005d;
			__obf_state_2371_1:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.Perform.EPerformType>())
				{
					goto __obf_state_2371_0;
				}
				return;
			__obf_state_2371_5:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_WaitDerive[]>)(new ArrayFormatter<CLIP_WaitDerive>()));
					goto IL_002e;
				}
			IL_002e:
				goto __obf_state_2371_1;
			IL_005d:
				goto __obf_state_2371_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_WaitDerive? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 6 : 6);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._length, in value._uid, in value.PerformStandard);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_WaitDerive? value)
		{
			int num = 9;
			byte b = default;
			cfg.Perform.EPerformType performStandard = default;
			int id = default;
			int uid = default;
			FP fP2 = default;
			FP fP = default;
			bool enable = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 24:
					if (2 <= b)
					{
						num = 30;
						break;
					}
					goto IL_03f1;
				case 19:
					num = ((value == null) ? 2 : 27);
					break;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Perform.EPerformType>(out performStandard);
					_ = 6;
					goto IL_01e7;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 18;
						break;
					}
					goto IL_01e7;
				case 6:
					value._uid = uid;
					goto IL_062e;
				case 25:
					if (4 <= b)
					{
						num = 0;
						break;
					}
					goto IL_0784;
				case 28:
					value._length = fP2;
					goto IL_0479;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 42;
						break;
					}
					goto IL_01e7;
				case 27:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					fP2 = value._length;
					uid = value._uid;
					performStandard = value.PerformStandard;
					goto IL_063a;
				case 26:
					if (6 <= b)
					{
						num = 44;
						break;
					}
					return;
				case 21:
					if (5 <= b)
					{
						num = 45;
						break;
					}
					goto IL_03e5;
				case 30:
					value._startTime = fP;
					goto IL_03f1;
				case 17:
					if (4 <= b)
					{
						num = 28;
						break;
					}
					goto IL_0479;
				case 8:
					value.PerformStandard = performStandard;
					return;
				case 41:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 39;
						break;
					}
					goto IL_0191;
				case 2:
					id = ExprUtility.Multiply((-1691519837), (0));
					fP = default;
					enable = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					fP2 = default;
					uid = ExprUtility.Multiply((-1691519837), (0));
					performStandard = (cfg.Perform.EPerformType)(0);
					goto IL_063a;
				case 1:
					value = new CLIP_WaitDerive();
					num = (MemoryPackSerializer.release ? 41 : 43);
					break;
				case 49:
					num = ((b <= b2) ? 19 : 23);
					break;
				case 34:
					b2 = (byte)num2;
					num = ((b != b2) ? 49 : 4);
					break;
				case 0:
					value._length = fP2;
					goto IL_0784;
				case 43:
					if ((1) <= b)
					{
						num = 32;
						break;
					}
					goto IL_0253;
				case 31:
					if (5 <= b)
					{
						num = 6;
						break;
					}
					goto IL_062e;
				case 36:
					if (6 <= b)
					{
						num = 8;
						break;
					}
					return;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 4)
					{
						num = 38;
						break;
					}
					goto IL_01e7;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, FP, int, cfg.Perform.EPerformType>(out id, out fP, out enable, out fP2, out uid, out performStandard);
					goto IL_022b;
				case 15:
					if (3 <= b)
					{
						num = 37;
						break;
					}
					goto IL_0519;
				case 22:
					if (value == null)
					{
						goto IL_022b;
					}
					goto IL_0360;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = (MemoryPackSerializer.release ? 6 : 6);
						num = 34;
					}
					else
					{
						num = 35;
					}
					break;
				case 33:
					value._enable = enable;
					goto IL_0499;
				case 5:
					value._startTime = fP;
					goto IL_02b1;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 5)
					{
						num = 29;
						break;
					}
					goto IL_01e7;
				case 16:
					if (3 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0499;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 5)
					{
						num = 12;
						break;
					}
					goto IL_01e7;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Perform.EPerformType>(out performStandard);
					if (b != 6)
					{
					}
					goto IL_01e7;
				case 39:
					value._id = id;
					goto IL_0191;
				case 23:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_WaitDerive)), ((b2)), ((b)));
					return;
				case 40:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value._length = fP2;
					value._uid = uid;
					value.PerformStandard = performStandard;
					return;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 4)
					{
						num = 20;
						break;
					}
					goto IL_01e7;
				case 44:
					value.PerformStandard = performStandard;
					return;
				case 3:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					fP2 = value._length;
					uid = value._uid;
					performStandard = value.PerformStandard;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Perform.EPerformType>(out performStandard);
					goto IL_0360;
				case 48:
					if (2 <= b)
					{
						num = 5;
						break;
					}
					goto IL_02b1;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 14;
						break;
					}
					goto IL_01e7;
				case 4:
					num = ((value != null) ? 3 : 47);
					break;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 7;
						break;
					}
					goto IL_01e7;
				case 35:
					value = null;
					return;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 46;
						break;
					}
					goto IL_01e7;
				case 32:
					value._id = id;
					goto IL_0253;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 13;
						break;
					}
					goto IL_01e7;
				case 45:
					value._uid = uid;
					goto IL_03e5;
				case 37:
					{
						value._enable = enable;
						goto IL_0519;
					}
					IL_0784:
					num = 31;
					break;
					IL_0191:
					num = 24;
					break;
					IL_02b1:
					num = 15;
					break;
					IL_0499:
					num = 17;
					break;
					IL_062e:
					num = 36;
					break;
					IL_03e5:
					num = 26;
					break;
					IL_0360:
					num = 40;
					break;
					IL_0519:
					num = 25;
					break;
					IL_022b:
					num = 1;
					break;
					IL_063a:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 11 : 10);
						break;
					}
					goto IL_01e7;
					IL_03f1:
					num = 16;
					break;
					IL_01e7:
					num = 22;
					break;
					IL_0253:
					num = 48;
					break;
					IL_0479:
					num = 21;
					break;
				}
			}
		}
	}
}
