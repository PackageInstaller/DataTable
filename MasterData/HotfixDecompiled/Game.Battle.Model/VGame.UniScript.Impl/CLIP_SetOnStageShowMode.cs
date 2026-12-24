namespace VGame.UniScript.Impl
{
	[Attachable(new System.Type[] { typeof(ActorActionTrack) })]
	[Game.Base.UniScript.CanvasCore.Design.Category("UI")]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_SetOnStageShowMode : ActionClip, IMemoryPackable<CLIP_SetOnStageShowMode>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CLIP_SetOnStageShowModeFormatter : MemoryPackFormatter<CLIP_SetOnStageShowMode>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_SetOnStageShowMode value)
			{
				CLIP_SetOnStageShowMode.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_SetOnStageShowMode value)
			{
				CLIP_SetOnStageShowMode.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("mode")]
		[MemoryPackOrder(0)]
		public EOnStageShowMode mode;

		[fsSerializeAs("_length")]
		[MemoryPackOrder(1)]
		[MemoryPackInclude]
		internal FP _length;

		[NonSerialized]
		[fsHideInInspector]
		public bool bEnter;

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
					goto IL_000b;
				}
				goto IL_0091;
				IL_0091:
				num = 0;
				goto IL_000b;
				IL_000b:
				CLIP_SetOnStageShowMode cLIP_SetOnStageShowMode = default;
				FP fP = default;
				while (true)
				{
					CLIP_SetOnStageShowMode cLIP_SetOnStageShowMode2;
					FP fP2;
					switch (num)
					{
					case 3:
						cLIP_SetOnStageShowMode2 = cLIP_SetOnStageShowMode;
						fP2 = __TraceHelpers.W_FP((fP), (4366222));
						goto IL_00a9;
					case 0:
						cLIP_SetOnStageShowMode2 = this;
						fP2 = value;
						if (TraceRt.On)
						{
							fP = fP2;
							cLIP_SetOnStageShowMode = cLIP_SetOnStageShowMode2;
							num = 3;
							continue;
						}
						goto IL_00a9;
					case 1:
						{
							cLIP_SetOnStageShowMode._length = fP;
							return;
						}
						IL_00a9:
						fP = fP2;
						cLIP_SetOnStageShowMode = cLIP_SetOnStageShowMode2;
						num = 1;
						continue;
					}
					break;
				}
				int num2 = ExprUtility.Add((-1369415863), (1378959085));
				long serializedValue = value._serializedValue;
				TraceRt.E1((num2), ((int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)))));
				goto IL_0091;
			}
		}

		public override string info => "SetOnStageShowMode";

		static CLIP_SetOnStageShowMode()
		{
			CLIP_SetOnStageShowMode.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2361_default;
			__obf_state_2361_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EOnStageShowMode>)(new UnmanagedFormatter<EOnStageShowMode>()));
				return;
			__obf_state_2361_1:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_SetOnStageShowMode[]>())
				{
					goto __obf_state_2361_2;
				}
				goto IL_0096;
			__obf_state_2361_0:
				if (!MemoryPackFormatterProvider.IsRegistered<EOnStageShowMode>())
				{
					goto __obf_state_2361_4;
				}
				return;
			__obf_state_2361_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_SetOnStageShowMode>())
				{
					goto __obf_state_2361_3;
				}
				goto IL_003a;
			__obf_state_2361_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_SetOnStageShowMode[]>)(new ArrayFormatter<CLIP_SetOnStageShowMode>()));
				goto IL_0096;
			__obf_state_2361_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_SetOnStageShowMode>)(new CLIP_SetOnStageShowModeFormatter()));
					goto IL_003a;
				}
			IL_003a:
				goto __obf_state_2361_1;
			IL_0096:
				goto __obf_state_2361_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_SetOnStageShowMode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 6 : 6);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._uid, in value.mode, in value._length);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_SetOnStageShowMode? value)
		{
			int num = 7;
			FP fP = default;
			EOnStageShowMode eOnStageShowMode = default;
			byte b = default;
			bool enable = default;
			int id = default;
			int uid = default;
			FP fP2 = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					value._startTime = fP;
					goto IL_07b5;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EOnStageShowMode>(out eOnStageShowMode);
					if (b != 5)
					{
						num = 26;
						break;
					}
					goto IL_01c3;
				case 13:
					value._startTime = fP;
					goto IL_079d;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 22;
						break;
					}
					goto IL_01c3;
				case 6:
					if (2 <= b)
					{
						num = 13;
						break;
					}
					goto IL_079d;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 30;
						break;
					}
					goto IL_01c3;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 37;
						break;
					}
					goto IL_01c3;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 4)
					{
						num = 14;
						break;
					}
					goto IL_01c3;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 10;
						break;
					}
					goto IL_01c3;
				case 12:
					value._length = fP2;
					return;
				case 38:
					b2 = (byte)num2;
					num = ((b != b2) ? 24 : 45);
					break;
				case 15:
					value._uid = uid;
					goto IL_05a1;
				case 36:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value._uid = uid;
					value.mode = eOnStageShowMode;
					value._length = fP2;
					return;
				case 24:
					num = ((b <= b2) ? 39 : 9);
					break;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 4)
					{
						num = 0;
						break;
					}
					goto IL_01c3;
				case 40:
					value._id = id;
					goto IL_05f3;
				case 48:
					if (6 <= b)
					{
						num = 44;
						break;
					}
					return;
				case 23:
					if ((1) <= b)
					{
						num = 47;
						break;
					}
					goto IL_0460;
				case 9:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_SetOnStageShowMode)), ((b2)), ((b)));
					return;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EOnStageShowMode>(out eOnStageShowMode);
					if (b != 5)
					{
						num = 16;
						break;
					}
					goto IL_01c3;
				case 46:
					if (2 <= b)
					{
						num = 3;
						break;
					}
					goto IL_07b5;
				case 28:
					value._enable = enable;
					goto IL_04bb;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					_ = 6;
					goto IL_01c3;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 11;
						break;
					}
					goto IL_01c3;
				case 32:
					if (value == null)
					{
						goto IL_0448;
					}
					goto IL_05d1;
				case 17:
					if (3 <= b)
					{
						num = 31;
						break;
					}
					goto IL_038a;
				case 44:
					value._length = fP2;
					return;
				case 34:
					if (5 <= b)
					{
						num = 33;
						break;
					}
					goto IL_06e9;
				case 20:
					if (5 <= b)
					{
						num = 4;
						break;
					}
					goto IL_02ff;
				case 39:
					num = ((value == null) ? 2 : 18);
					break;
				case 18:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					eOnStageShowMode = value.mode;
					fP2 = value._length;
					goto IL_0702;
				case 4:
					value.mode = eOnStageShowMode;
					goto IL_02ff;
				case 21:
					value = new CLIP_SetOnStageShowMode();
					num = (MemoryPackSerializer.release ? 35 : 23);
					break;
				case 1:
					if (6 <= b)
					{
						num = 12;
						break;
					}
					return;
				case 45:
					num = ((value != null) ? 49 : 8);
					break;
				case 2:
					id = ExprUtility.Multiply((-1691519837), (0));
					fP = default;
					enable = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					uid = 0;
					eOnStageShowMode = (EOnStageShowMode)(0);
					fP2 = default;
					goto IL_0702;
				case 27:
					value = null;
					return;
				case 29:
					if (4 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0423;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 43;
						break;
					}
					goto IL_01c3;
				case 19:
					if (3 <= b)
					{
						num = 28;
						break;
					}
					goto IL_04bb;
				case 33:
					value.mode = eOnStageShowMode;
					goto IL_06e9;
				case 49:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					eOnStageShowMode = value.mode;
					fP2 = value._length;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EOnStageShowMode>(out eOnStageShowMode);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					goto IL_05d1;
				case 31:
					value._enable = enable;
					goto IL_038a;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, int, EOnStageShowMode, FP>(out id, out fP, out enable, out uid, out eOnStageShowMode, out fP2);
					goto IL_0448;
				case 25:
					value._uid = uid;
					goto IL_0423;
				case 47:
					value._id = id;
					goto IL_0460;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 6)
					{
					}
					goto IL_01c3;
				case 35:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 40;
						break;
					}
					goto IL_05f3;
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
				case 5:
					{
						if (4 <= b)
						{
							num = 15;
							break;
						}
						goto IL_05a1;
					}
					IL_0460:
					num = 6;
					break;
					IL_05f3:
					num = 46;
					break;
					IL_0423:
					num = 20;
					break;
					IL_07b5:
					num = 17;
					break;
					IL_01c3:
					num = 32;
					break;
					IL_0702:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 42 : 41);
						break;
					}
					goto IL_01c3;
					IL_05a1:
					num = 34;
					break;
					IL_02ff:
					num = 1;
					break;
					IL_06e9:
					num = 48;
					break;
					IL_038a:
					num = 5;
					break;
					IL_05d1:
					num = 36;
					break;
					IL_0448:
					num = 21;
					break;
					IL_04bb:
					num = 29;
					break;
					IL_079d:
					num = 19;
					break;
				}
			}
		}
	}
}
