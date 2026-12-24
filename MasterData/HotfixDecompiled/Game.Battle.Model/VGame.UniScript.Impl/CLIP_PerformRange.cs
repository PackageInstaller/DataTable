namespace VGame.UniScript.Impl
{
	[Name("表演区间", 0)]
	[Attachable(new System.Type[] { typeof(ActorActionTrack) })]
	[MemoryPackable(GenerateType.Object)]
	[Obsolete]
	public class CLIP_PerformRange : DurationActionClip, IMemoryPackable<CLIP_PerformRange>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CLIP_PerformRangeFormatter : MemoryPackFormatter<CLIP_PerformRange>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_PerformRange value)
			{
				CLIP_PerformRange.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_PerformRange value)
			{
				CLIP_PerformRange.Deserialize(ref reader, ref value);
			}
		}

		[fsHideInInspector]
		[MemoryPackIgnore]
		public bool bInit;

		[fsSerializeAs("PerformList")]
		[MemoryPackOrder(0)]
		public List<cfg.Perform.EPerformType> PerformList = new List<cfg.Perform.EPerformType>();

		[fsHideInInspector]
		[MemoryPackIgnore]
		public int regID;

		public override bool isValid => (byte)(1) != 0;

		static CLIP_PerformRange()
		{
			CLIP_PerformRange.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2354_default;
			__obf_state_2354_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_PerformRange>)(new CLIP_PerformRangeFormatter()));
				goto IL_0073;
			__obf_state_2354_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.Perform.EPerformType>)(new UnmanagedFormatter<cfg.Perform.EPerformType>()));
				return;
			__obf_state_2354_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_PerformRange>())
				{
					goto __obf_state_2354_6;
				}
				goto IL_0073;
			__obf_state_2354_7:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_PerformRange[]>())
				{
					goto __obf_state_2354_4;
				}
				goto IL_004f;
			__obf_state_2354_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<cfg.Perform.EPerformType>>)(new ListFormatter<cfg.Perform.EPerformType>()));
				goto IL_00be;
			__obf_state_2354_5:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.Perform.EPerformType>())
				{
					goto __obf_state_2354_3;
				}
				return;
			__obf_state_2354_2:
				if (!MemoryPackFormatterProvider.IsRegistered<List<cfg.Perform.EPerformType>>())
				{
					goto __obf_state_2354_0;
				}
				goto IL_00be;
			__obf_state_2354_4:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_PerformRange[]>)(new ArrayFormatter<CLIP_PerformRange>()));
					goto IL_004f;
				}
			IL_0073:
				goto __obf_state_2354_7;
			IL_00be:
				goto __obf_state_2354_5;
			IL_004f:
				goto __obf_state_2354_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_PerformRange? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 6 : 6);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._length, in value._uid);
			writer.WriteValue(in value.PerformList);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_PerformRange? value)
		{
			int num = 31;
			int id = default;
			FP fP2 = default;
			bool enable = default;
			FP fP = default;
			int uid = default;
			List<cfg.Perform.EPerformType> performList = default;
			byte b = default;
			int num2 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, FP, int>(out id, out fP2, out enable, out fP, out uid);
					performList = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<cfg.Perform.EPerformType>>();
					goto IL_0169;
				case 8:
					value = new CLIP_PerformRange();
					num = (MemoryPackSerializer.release ? 25 : 34);
					break;
				case 43:
					if (4 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0645;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = ((!MemoryPackSerializer.release) ? 6 : 6);
						num = 21;
					}
					else
					{
						num = 24;
					}
					break;
				case 21:
					b2 = (byte)num2;
					num = ((b != b2) ? 47 : 46);
					break;
				case 29:
					value.PerformList = performList;
					return;
				case 49:
					if (2 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0389;
				case 46:
					num = ((value == null) ? 18 : 7);
					break;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 5)
					{
						num = 22;
						break;
					}
					goto IL_0193;
				case 13:
					value._startTime = fP2;
					goto IL_01db;
				case 27:
					value._startTime = fP2;
					goto IL_0389;
				case 3:
					value._uid = uid;
					goto IL_0486;
				case 47:
					num = ((b <= b2) ? 45 : 35);
					break;
				case 12:
					value._enable = enable;
					goto IL_0719;
				case 2:
					if (6 <= b)
					{
						num = 0;
						break;
					}
					return;
				case 11:
					value._id = id;
					goto IL_0332;
				case 14:
					value._length = fP;
					goto IL_0645;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 37;
						break;
					}
					goto IL_0193;
				case 16:
					if (2 <= b)
					{
						num = 13;
						break;
					}
					goto IL_01db;
				case 41:
					value._id = id;
					value._startTime = fP2;
					value._enable = enable;
					value._length = fP;
					value._uid = uid;
					value.PerformList = performList;
					return;
				case 40:
					id = ExprUtility.Multiply((-1691519837), (0));
					fP2 = default;
					enable = (byte)(0) != 0;
					fP = default;
					uid = 0;
					performList = null;
					goto IL_0251;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 15;
						break;
					}
					goto IL_0193;
				case 4:
					if (5 <= b)
					{
						num = 38;
						break;
					}
					goto IL_049e;
				case 0:
					value.PerformList = performList;
					return;
				case 20:
					if (5 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0486;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 5)
					{
						num = 48;
						break;
					}
					goto IL_0193;
				case 25:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 30;
						break;
					}
					goto IL_07fd;
				case 38:
					value._uid = uid;
					goto IL_049e;
				case 19:
					value._length = fP;
					goto IL_00d8;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref performList);
					_ = 6;
					goto IL_0193;
				case 5:
					if (6 <= b)
					{
						num = 29;
						break;
					}
					return;
				case 44:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 19;
						break;
					}
					goto IL_00d8;
				case 24:
					value = null;
					return;
				case 9:
					id = value._id;
					fP2 = value._startTime;
					enable = value._enable;
					fP = value._length;
					uid = value._uid;
					performList = value.PerformList;
					goto IL_0251;
				case 34:
					if ((1) <= b)
					{
						num = 11;
						break;
					}
					goto IL_0332;
				case 45:
					num = ((value != null) ? 9 : 40);
					break;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref performList);
					if (b != 6)
					{
					}
					goto IL_0193;
				case 10:
					if (3 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0719;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 17;
						break;
					}
					goto IL_0193;
				case 7:
					id = value._id;
					fP2 = value._startTime;
					enable = value._enable;
					fP = value._length;
					uid = value._uid;
					performList = value.PerformList;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref performList);
					goto IL_05d7;
				case 1:
					if (value == null)
					{
						goto IL_0169;
					}
					goto IL_05d7;
				case 26:
					value._enable = enable;
					goto IL_0492;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 2)
					{
						num = 23;
						break;
					}
					goto IL_0193;
				case 35:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_PerformRange)), ((b2)), ((b)));
					return;
				case 30:
					value._id = id;
					goto IL_07fd;
				case 33:
					if (3 <= b)
					{
						num = 26;
						break;
					}
					goto IL_0492;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 28;
						break;
					}
					goto IL_0193;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 6;
						break;
					}
					goto IL_0193;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 2)
					{
						num = 36;
						break;
					}
					goto IL_0193;
				case 17:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
						if (b != 4)
						{
							num = 39;
							break;
						}
						goto IL_0193;
					}
					IL_0332:
					num = 49;
					break;
					IL_0719:
					num = 43;
					break;
					IL_0492:
					num = 44;
					break;
					IL_05d7:
					num = 41;
					break;
					IL_0645:
					num = 4;
					break;
					IL_0486:
					num = 2;
					break;
					IL_01db:
					num = 10;
					break;
					IL_00d8:
					num = 20;
					break;
					IL_07fd:
					num = 16;
					break;
					IL_0193:
					num = 1;
					break;
					IL_049e:
					num = 5;
					break;
					IL_0251:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 32 : 42);
						break;
					}
					goto IL_0193;
					IL_0169:
					num = 8;
					break;
					IL_0389:
					num = 33;
					break;
				}
			}
		}
	}
}
