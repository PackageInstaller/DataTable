namespace VGame.UniScript.Impl
{
	[Attachable(new System.Type[] { typeof(ActorActionTrack) })]
	[Game.Base.UniScript.CanvasCore.Design.Category("Root Motion Ruler")]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_RootMotionRuler : ActionClip, IMemoryPackable<CLIP_RootMotionRuler>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CLIP_RootMotionRulerFormatter : MemoryPackFormatter<CLIP_RootMotionRuler>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_RootMotionRuler value)
			{
				CLIP_RootMotionRuler.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_RootMotionRuler value)
			{
				CLIP_RootMotionRuler.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("_length")]
		[MemoryPackOrder(0)]
		[MemoryPackInclude]
		internal FP _length = (FP)(ExprUtility.Xor((-2097817526), (-2097817525)));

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
				goto IL_004e;
				IL_004e:
				num = 3;
				goto IL_0008;
				IL_0008:
				CLIP_RootMotionRuler cLIP_RootMotionRuler = default;
				FP fP = default;
				while (true)
				{
					CLIP_RootMotionRuler cLIP_RootMotionRuler2;
					FP fP2;
					switch (num)
					{
					case 2:
						cLIP_RootMotionRuler2 = cLIP_RootMotionRuler;
						fP2 = __TraceHelpers.W_FP((fP), (ExprUtility.Add((-1898542344), (-1896868633))));
						goto IL_009d;
					case 3:
						cLIP_RootMotionRuler2 = this;
						fP2 = value;
						if (TraceRt.On)
						{
							fP = fP2;
							cLIP_RootMotionRuler = cLIP_RootMotionRuler2;
							num = 2;
							continue;
						}
						goto IL_009d;
					case 1:
						{
							cLIP_RootMotionRuler._length = fP;
							return;
						}
						IL_009d:
						fP = fP2;
						cLIP_RootMotionRuler = cLIP_RootMotionRuler2;
						num = 1;
						continue;
					}
					break;
				}
				int num2 = 499575313;
				long serializedValue = value._serializedValue;
				TraceRt.E1((num2), ((int)ExprUtility.Xor((serializedValue), (serializedValue >> 32))));
				goto IL_004e;
			}
		}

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
				goto IL_0038;
				IL_0038:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return "0";
				}
				TraceRt.E0((ExprUtility.Add((-458701012), (755687911))));
				goto IL_0038;
			}
		}

		static CLIP_RootMotionRuler()
		{
			CLIP_RootMotionRuler.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2358_default;
			__obf_state_2358_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_RootMotionRuler[]>)(new ArrayFormatter<CLIP_RootMotionRuler>()));
				return;
			__obf_state_2358_3:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_RootMotionRuler[]>())
				{
					goto __obf_state_2358_1;
				}
				return;
			__obf_state_2358_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_RootMotionRuler>)(new CLIP_RootMotionRulerFormatter()));
				goto IL_0047;
			__obf_state_2358_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<CLIP_RootMotionRuler>())
					{
						goto __obf_state_2358_0;
					}
					goto IL_0047;
				}
			IL_0047:
				goto __obf_state_2358_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_RootMotionRuler? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_RootMotionRuler? value)
		{
			int num = 26;
			FP fP = default;
			int id = default;
			FP fP2 = default;
			bool enable = default;
			int uid = default;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 32:
					value._length = fP;
					return;
				case 17:
					id = ExprUtility.Multiply((-1691519837), (0));
					fP2 = default;
					enable = (byte)(0) != 0;
					uid = 0;
					fP = default;
					goto IL_00c3;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 5)
					{
					}
					goto IL_03f3;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					_ = 5;
					goto IL_03f3;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 11;
						break;
					}
					goto IL_03f3;
				case 3:
					value = new CLIP_RootMotionRuler();
					num = ((!MemoryPackSerializer.release) ? 38 : 28);
					break;
				case 25:
					if (2 <= b)
					{
						num = 42;
						break;
					}
					goto IL_049b;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 8;
						break;
					}
					goto IL_03f3;
				case 14:
					value._uid = uid;
					goto IL_02e0;
				case 43:
					if (4 <= b)
					{
						num = 14;
						break;
					}
					goto IL_02e0;
				case 35:
					value._id = id;
					goto IL_05ae;
				case 6:
					if (3 <= b)
					{
						num = 23;
						break;
					}
					goto IL_00e4;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, int, FP>(out id, out fP2, out enable, out uid, out fP);
					goto IL_0705;
				case 12:
					b2 = (byte)num2;
					num = ((b == b2) ? 1 : 22);
					break;
				case 23:
					value._enable = enable;
					goto IL_00e4;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 21;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 5 : 5);
					num = 12;
					break;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 34;
						break;
					}
					goto IL_03f3;
				case 4:
					id = value._id;
					fP2 = value._startTime;
					enable = value._enable;
					uid = value._uid;
					fP = value._length;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					goto IL_0313;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 20;
						break;
					}
					goto IL_03f3;
				case 28:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 15;
						break;
					}
					goto IL_03bb;
				case 10:
					value._enable = enable;
					goto IL_046b;
				case 22:
					num = ((b > b2) ? 19 : 0);
					break;
				case 0:
					num = ((value == null) ? 17 : 31);
					break;
				case 31:
					id = value._id;
					fP2 = value._startTime;
					enable = value._enable;
					uid = value._uid;
					fP = value._length;
					goto IL_00c3;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 2)
					{
						num = 30;
						break;
					}
					goto IL_03f3;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 36;
						break;
					}
					goto IL_03f3;
				case 24:
					value._startTime = fP2;
					goto IL_0452;
				case 21:
					value = null;
					return;
				case 16:
					value._uid = uid;
					goto IL_00ce;
				case 18:
					value._id = id;
					value._startTime = fP2;
					value._enable = enable;
					value._uid = uid;
					value._length = fP;
					return;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 40;
						break;
					}
					goto IL_03f3;
				case 15:
					value._id = id;
					goto IL_03bb;
				case 42:
					value._startTime = fP2;
					goto IL_049b;
				case 19:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_RootMotionRuler)), ((b2)), ((b)));
					return;
				case 5:
					if (value != null)
					{
						goto IL_0313;
					}
					goto IL_0705;
				case 13:
					if (2 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0452;
				case 29:
					if (3 <= b)
					{
						num = 10;
						break;
					}
					goto IL_046b;
				case 7:
					if (5 <= b)
					{
						num = 32;
						break;
					}
					return;
				case 1:
					num = ((value != null) ? 4 : 37);
					break;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 2)
					{
						num = 39;
						break;
					}
					goto IL_03f3;
				case 33:
					if (5 <= b)
					{
						num = 27;
						break;
					}
					return;
				case 38:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 35;
						break;
					}
					goto IL_05ae;
				case 27:
					value._length = fP;
					return;
				case 41:
					{
						if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
						{
							num = 16;
							break;
						}
						goto IL_00ce;
					}
					IL_00c3:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 9 : 2);
						break;
					}
					goto IL_03f3;
					IL_049b:
					num = 29;
					break;
					IL_0705:
					num = 3;
					break;
					IL_03f3:
					num = 5;
					break;
					IL_00ce:
					num = 33;
					break;
					IL_0452:
					num = 6;
					break;
					IL_00e4:
					num = 43;
					break;
					IL_05ae:
					num = 13;
					break;
					IL_046b:
					num = 41;
					break;
					IL_02e0:
					num = 7;
					break;
					IL_03bb:
					num = 25;
					break;
					IL_0313:
					num = 18;
					break;
				}
			}
		}
	}
}
