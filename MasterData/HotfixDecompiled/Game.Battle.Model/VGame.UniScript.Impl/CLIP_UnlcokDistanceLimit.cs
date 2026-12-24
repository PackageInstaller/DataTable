namespace VGame.UniScript.Impl
{
	[Name("解除角色距离限制", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("解除角色距离限制", "")]
	[Attachable(new System.Type[] { typeof(ActorActionTrack) })]
	[Game.Base.UniScript.CanvasCore.Design.Category("表演")]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_UnlcokDistanceLimit : ActionClip, IMemoryPackable<CLIP_UnlcokDistanceLimit>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CLIP_UnlcokDistanceLimitFormatter : MemoryPackFormatter<CLIP_UnlcokDistanceLimit>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_UnlcokDistanceLimit value)
			{
				CLIP_UnlcokDistanceLimit.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_UnlcokDistanceLimit value)
			{
				CLIP_UnlcokDistanceLimit.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("_length")]
		[MemoryPackOrder(0)]
		[MemoryPackInclude]
		private FP _length = (FP)(1908845755);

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
					num = 0;
					goto IL_0008;
				}
				goto IL_0035;
				IL_0035:
				num = 2;
				goto IL_0008;
				IL_0008:
				FP fP = default;
				CLIP_UnlcokDistanceLimit cLIP_UnlcokDistanceLimit = default;
				while (true)
				{
					CLIP_UnlcokDistanceLimit cLIP_UnlcokDistanceLimit2;
					FP fP2;
					switch (num)
					{
					case 2:
						cLIP_UnlcokDistanceLimit2 = this;
						fP2 = value;
						if (TraceRt.On)
						{
							fP = fP2;
							cLIP_UnlcokDistanceLimit = cLIP_UnlcokDistanceLimit2;
							num = 1;
							continue;
						}
						goto IL_00ac;
					case 1:
						cLIP_UnlcokDistanceLimit2 = cLIP_UnlcokDistanceLimit;
						fP2 = __TraceHelpers.W_FP((fP), (363338157));
						goto IL_00ac;
					case 3:
						{
							cLIP_UnlcokDistanceLimit._length = fP;
							return;
						}
						IL_00ac:
						fP = fP2;
						cLIP_UnlcokDistanceLimit = cLIP_UnlcokDistanceLimit2;
						num = 3;
						continue;
					}
					break;
				}
				int num2 = ExprUtility.Add((-1146541358), (1569977431));
				long serializedValue = value._serializedValue;
				TraceRt.E1((num2), ((int)ExprUtility.Xor((serializedValue), (ExprUtility.ShiftRight((serializedValue), (32))))));
				goto IL_0035;
			}
		}

		public bool bUnlock
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				CLIP_UnlcokDistanceLimit cLIP_UnlcokDistanceLimit = default;
				int num2 = default;
				while (true)
				{
					CLIP_UnlcokDistanceLimit cLIP_UnlcokDistanceLimit2;
					int num3;
					switch (num)
					{
					case 2:
						cLIP_UnlcokDistanceLimit2 = cLIP_UnlcokDistanceLimit;
						num3 = TraceRt.WI((num2), (81666407));
						goto IL_004a;
					default:
						cLIP_UnlcokDistanceLimit2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							cLIP_UnlcokDistanceLimit = cLIP_UnlcokDistanceLimit2;
							num = 2;
							break;
						}
						goto IL_004a;
					case 1:
						{
							cLIP_UnlcokDistanceLimit.<bUnlock>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_004a:
						num2 = num3;
						cLIP_UnlcokDistanceLimit = cLIP_UnlcokDistanceLimit2;
						num = 1;
						break;
					}
				}
			}
		}

		static CLIP_UnlcokDistanceLimit()
		{
			CLIP_UnlcokDistanceLimit.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2370_default;
			__obf_state_2370_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_UnlcokDistanceLimit>)(new CLIP_UnlcokDistanceLimitFormatter()));
				goto IL_0037;
			__obf_state_2370_2:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_UnlcokDistanceLimit[]>())
				{
					goto __obf_state_2370_1;
				}
				return;
			__obf_state_2370_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_UnlcokDistanceLimit>())
				{
					goto __obf_state_2370_0;
				}
				goto IL_0037;
			__obf_state_2370_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_UnlcokDistanceLimit[]>)(new ArrayFormatter<CLIP_UnlcokDistanceLimit>()));
					return;
				}
			IL_0037:
				goto __obf_state_2370_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_UnlcokDistanceLimit? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_UnlcokDistanceLimit? value)
		{
			int num = 33;
			int id = default;
			FP fP = default;
			bool enable = default;
			int uid = default;
			FP fP2 = default;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 34:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value._uid = uid;
					value._length = fP2;
					return;
				case 23:
					value._enable = enable;
					goto IL_03e6;
				case 37:
					value._uid = uid;
					goto IL_03ce;
				case 25:
					value._startTime = fP;
					goto IL_064a;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 0;
						break;
					}
					goto IL_0503;
				case 5:
					value._id = id;
					goto IL_0357;
				case 17:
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
					goto IL_0682;
				case 6:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_UnlcokDistanceLimit)), ((b2)), ((b)));
					return;
				case 31:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 37;
						break;
					}
					goto IL_03ce;
				case 1:
					num = ((value != null) ? 17 : 3);
					break;
				case 22:
					num = ((value != null) ? 28 : 7);
					break;
				case 43:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 9;
						break;
					}
					goto IL_03c2;
				case 27:
					value._startTime = fP;
					goto IL_03b6;
				case 9:
					value._uid = uid;
					goto IL_03c2;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 14;
						break;
					}
					goto IL_0503;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 4)
					{
						num = 11;
						break;
					}
					goto IL_0503;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, int, FP>(out id, out fP, out enable, out uid, out fP2);
					goto IL_0261;
				case 16:
					value._id = id;
					goto IL_0363;
				case 21:
					if (value == null)
					{
						goto IL_0261;
					}
					goto IL_0682;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 35;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 5 : 5);
					num = 41;
					break;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 24;
						break;
					}
					goto IL_0503;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					_ = 5;
					goto IL_0503;
				case 2:
					value = new CLIP_UnlcokDistanceLimit();
					num = ((!MemoryPackSerializer.release) ? 42 : 29);
					break;
				case 32:
					if (2 <= b)
					{
						num = 25;
						break;
					}
					goto IL_064a;
				case 26:
					if (5 <= b)
					{
						num = 13;
						break;
					}
					return;
				case 4:
					num = ((b > b2) ? 6 : 22);
					break;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 4)
					{
						num = 30;
						break;
					}
					goto IL_0503;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 5)
					{
					}
					goto IL_0503;
				case 8:
					if (5 <= b)
					{
						num = 39;
						break;
					}
					return;
				case 41:
					b2 = (byte)num2;
					num = ((b != b2) ? 4 : 1);
					break;
				case 40:
					if (3 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0113;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 18;
						break;
					}
					goto IL_0503;
				case 12:
					value._enable = enable;
					goto IL_0113;
				case 29:
					if ((1) <= b)
					{
						num = 5;
						break;
					}
					goto IL_0357;
				case 15:
					if (3 <= b)
					{
						num = 23;
						break;
					}
					goto IL_03e6;
				case 7:
					id = ExprUtility.Multiply((-1691519837), (0));
					fP = default;
					enable = (byte)(0) != 0;
					uid = ExprUtility.Multiply((-1691519837), (0));
					fP2 = default;
					goto IL_039f;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 10;
						break;
					}
					goto IL_0503;
				case 39:
					value._length = fP2;
					return;
				case 42:
					if ((1) <= b)
					{
						num = 16;
						break;
					}
					goto IL_0363;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 38;
						break;
					}
					goto IL_0503;
				case 13:
					value._length = fP2;
					return;
				case 19:
					if (2 <= b)
					{
						num = 27;
						break;
					}
					goto IL_03b6;
				case 28:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					fP2 = value._length;
					goto IL_039f;
				case 35:
					{
						value = null;
						return;
					}
					IL_0363:
					num = 32;
					break;
					IL_0261:
					num = 2;
					break;
					IL_039f:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 20 : 36);
						break;
					}
					goto IL_0503;
					IL_0503:
					num = 21;
					break;
					IL_03b6:
					num = 40;
					break;
					IL_0113:
					num = 31;
					break;
					IL_03c2:
					num = 8;
					break;
					IL_064a:
					num = 15;
					break;
					IL_03ce:
					num = 26;
					break;
					IL_03e6:
					num = 43;
					break;
					IL_0682:
					num = 34;
					break;
					IL_0357:
					num = 19;
					break;
				}
			}
		}
	}
}
