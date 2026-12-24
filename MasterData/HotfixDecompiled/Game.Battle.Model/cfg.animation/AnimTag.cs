namespace cfg.animation
{
	[Serializable]
	[fsSerializeAsReference]
	[fsDeserializeOverwrite]
	[MemoryPackable(GenerateType.Object)]
	public class AnimTag : IMemoryPackable<AnimTag>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AnimTagFormatter : MemoryPackFormatter<AnimTag>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AnimTag value)
			{
				AnimTag.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AnimTag value)
			{
				AnimTag.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("AnimLength")]
		[MemoryPackOrder(0)]
		public FP AnimLength;

		[fsSerializeAs("StartTime")]
		[MemoryPackOrder(1)]
		public FP StartTime;

		[fsSerializeAs("EndTime")]
		[MemoryPackOrder(2)]
		public FP EndTime;

		[fsSerializeAs("Tag")]
		[MemoryPackOrder(3)]
		public EAnimTag Tag;

		public unsafe int StartFrame
		{
			get
			{
				FP fP = (StartTime) / (EngineTime.fixedDeltaTime_Orignal);
				return ((FP*)((nint)(&fP)))->AsInt();
			}
			set
			{
				FP fP = ((FP)(value)) * (EngineTime.fixedDeltaTime_Orignal);
				StartTime = (FP)(((FP*)((nint)(&fP)))->AsInt());
			}
		}

		public unsafe int EndFrame
		{
			get
			{
				FP fP = (EndTime) / (EngineTime.fixedDeltaTime_Orignal);
				return ((FP*)((nint)(&fP)))->AsInt();
			}
			set
			{
				FP fP = ((FP)(value)) * (EngineTime.fixedDeltaTime_Orignal);
				EndTime = (FP)(((FP*)((nint)(&fP)))->AsInt());
			}
		}

		[MemoryPackConstructor]
		public AnimTag()
		{
			StartTime = (FP)(0);
			EndTime = (FP)(0);
			Tag = (EAnimTag)ExprUtility.Add((802557363), (-801847363));
			AnimLength = (FP)(0);
		}

		public AnimTag(FP startTime, FP endTime, EAnimTag tag, FP animLength)
		{
			StartTime = startTime;
			EndTime = endTime;
			Tag = tag;
			AnimLength = animLength;
		}

		public bool IsActive(FP time)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!(time) <= (EndTime))
					{
						goto IL_0053;
					}
					goto IL_00b8;
				case 3:
					return (byte)(0) != 0;
				default:
					if ((StartTime) <= (time))
					{
						num = 2;
						break;
					}
					goto IL_0053;
				case 6:
					if ((StartTime) <= ((FP)(0)))
					{
						num = 7;
						break;
					}
					goto IL_0084;
				case 7:
					if (!(time) <= ((FP)(ExprUtility.Multiply((-1691519837), (0)))))
					{
						goto IL_0084;
					}
					goto IL_00b8;
				case 4:
					return (time) >= (AnimLength);
				case 1:
					num = ((EndTime) >= (AnimLength) ? 4 : 3);
					break;
				case 5:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_0053:
					num = 6;
					break;
					IL_0084:
					num = 1;
					break;
					IL_00b8:
					num = 5;
					break;
				}
			}
		}

		public EAnimTag GetTag(FP time)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (EAnimTag)ExprUtility.Multiply((-1691519837), (0));
				case 1:
					return Tag;
				}
				num = ((!((AnimTag)(this)).IsActive((time))) ? 0 : 1);
			}
		}

		static AnimTag()
		{
			AnimTag.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1936_default;
			__obf_state_1936_5:
				if (!MemoryPackFormatterProvider.IsRegistered<AnimTag[]>())
				{
					goto __obf_state_1936_3;
				}
				goto IL_009e;
			__obf_state_1936_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EAnimTag>)(new UnmanagedFormatter<EAnimTag>()));
				return;
			__obf_state_1936_4:
				if (!MemoryPackFormatterProvider.IsRegistered<EAnimTag>())
				{
					goto __obf_state_1936_0;
				}
				return;
			__obf_state_1936_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AnimTag>)(new AnimTagFormatter()));
				goto IL_0093;
			__obf_state_1936_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AnimTag[]>)(new ArrayFormatter<AnimTag>()));
				goto IL_009e;
			__obf_state_1936_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AnimTag>())
					{
						goto __obf_state_1936_1;
					}
					goto IL_0093;
				}
			IL_0093:
				goto __obf_state_1936_5;
			IL_009e:
				goto __obf_state_1936_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AnimTag? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (4) : (4));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.AnimLength, in value.StartTime, in value.EndTime, in value.Tag);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AnimTag? value)
		{
			int num = 37;
			FP endTime = default;
			byte b = default;
			FP animLength = default;
			FP startTime = default;
			EAnimTag tag = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out endTime);
					if (b != 3)
					{
						num = 22;
						break;
					}
					goto IL_0311;
				case 27:
					num = ((value == null) ? 6 : 16);
					break;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out animLength);
					if (b != (1))
					{
						num = 4;
						break;
					}
					goto IL_0311;
				case 21:
					num3 = 4;
					goto IL_0640;
				case 25:
					if (2 <= b)
					{
						num = 29;
						break;
					}
					goto IL_03c4;
				case 13:
					value.AnimLength = animLength;
					goto IL_0202;
				case 38:
					animLength = default;
					startTime = default;
					endTime = default;
					tag = (EAnimTag)(0);
					goto IL_04a2;
				case 5:
					if (3 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0447;
				case 12:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 35;
						break;
					}
					return;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out startTime);
					if (b != 2)
					{
						num = 24;
						break;
					}
					goto IL_0311;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out animLength);
					if (b != (1))
					{
						num = 3;
						break;
					}
					goto IL_0311;
				case 8:
					value = null;
					return;
				case 28:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AnimTag)), ((b2)), ((b)));
					return;
				case 10:
					num = ((b <= b2) ? 34 : 28);
					break;
				case 16:
					animLength = value.AnimLength;
					startTime = value.StartTime;
					endTime = value.EndTime;
					tag = value.Tag;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out animLength);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out startTime);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out endTime);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EAnimTag>(out tag);
					goto IL_0150;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EAnimTag>(out tag);
					_ = 4;
					goto IL_0311;
				case 30:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 2;
						break;
					}
					goto IL_04d3;
				case 20:
					value.EndTime = endTime;
					goto IL_0447;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out startTime);
					if (b != 2)
					{
						num = 33;
						break;
					}
					goto IL_0311;
				case 15:
					value.AnimLength = animLength;
					value.StartTime = startTime;
					value.EndTime = endTime;
					value.Tag = tag;
					return;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out endTime);
					if (b != 3)
					{
						num = 36;
						break;
					}
					goto IL_0311;
				case 34:
					num = ((value != null) ? 26 : 38);
					break;
				case 11:
					if (3 <= b)
					{
						num = 39;
						break;
					}
					goto IL_048a;
				case 14:
					if ((1) <= b)
					{
						num = 13;
						break;
					}
					goto IL_0202;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP, FP, FP, EAnimTag>(out animLength, out startTime, out endTime, out tag);
					goto IL_025a;
				case 17:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 1;
						break;
					}
					return;
				case 1:
					value.Tag = tag;
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = ((!MemoryPackSerializer.release) ? 21 : 19);
					}
					else
					{
						num = 8;
					}
					break;
				case 39:
					value.EndTime = endTime;
					goto IL_048a;
				case 2:
					value.AnimLength = animLength;
					goto IL_04d3;
				case 18:
					if (value != null)
					{
						goto IL_0150;
					}
					goto IL_025a;
				case 35:
					value.Tag = tag;
					return;
				case 29:
					value.StartTime = startTime;
					goto IL_03c4;
				case 19:
					num3 = 4;
					goto IL_0640;
				case 26:
					animLength = value.AnimLength;
					startTime = value.StartTime;
					endTime = value.EndTime;
					tag = value.Tag;
					goto IL_04a2;
				case 0:
					value = new AnimTag();
					num = (MemoryPackSerializer.release ? 14 : 30);
					break;
				case 9:
					if (2 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0144;
				case 7:
					b2 = (byte)num2;
					num = ((b == b2) ? 27 : 10);
					break;
				case 32:
					value.StartTime = startTime;
					goto IL_0144;
				case 22:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EAnimTag>(out tag);
						if (b != 4)
						{
						}
						goto IL_0311;
					}
					IL_0144:
					num = 11;
					break;
					IL_03c4:
					num = 5;
					break;
					IL_0640:
					num2 = num3;
					num = 7;
					break;
					IL_025a:
					num = 0;
					break;
					IL_0447:
					num = 17;
					break;
					IL_048a:
					num = 12;
					break;
					IL_04a2:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 23 : 31);
						break;
					}
					goto IL_0311;
					IL_0311:
					num = 18;
					break;
					IL_04d3:
					num = 9;
					break;
					IL_0150:
					num = 15;
					break;
					IL_0202:
					num = 25;
					break;
				}
			}
		}
	}
}
