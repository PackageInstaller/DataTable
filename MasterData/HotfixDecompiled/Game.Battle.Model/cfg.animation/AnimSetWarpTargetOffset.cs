namespace cfg.animation
{
	[Serializable]
	[fsSerializeAsReference]
	[fsDeserializeOverwrite]
	[MemoryPackable(GenerateType.Object)]
	public class AnimSetWarpTargetOffset : AnimMetaExtra, IMemoryPackable<AnimSetWarpTargetOffset>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AnimSetWarpTargetOffsetFormatter : MemoryPackFormatter<AnimSetWarpTargetOffset>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AnimSetWarpTargetOffset value)
			{
				AnimSetWarpTargetOffset.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AnimSetWarpTargetOffset value)
			{
				AnimSetWarpTargetOffset.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("MotionWarpOffset")]
		[MemoryPackOrder(0)]
		public TSVector MotionWarpOffset;

		static AnimSetWarpTargetOffset()
		{
			AnimSetWarpTargetOffset.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AnimSetWarpTargetOffset[]>)(new ArrayFormatter<AnimSetWarpTargetOffset>()));
					return;
				case 0:
					if (!MemoryPackFormatterProvider.IsRegistered<AnimSetWarpTargetOffset[]>())
					{
						num = 1;
						continue;
					}
					return;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<AnimSetWarpTargetOffset>())
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AnimSetWarpTargetOffset>)(new AnimSetWarpTargetOffsetFormatter()));
					break;
				}
				num = 0;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AnimSetWarpTargetOffset? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 5 : 5);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.StartFrame, in value.EndFrame, in value.StartTime, in value.EndTime, in value.MotionWarpOffset);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AnimSetWarpTargetOffset? value)
		{
			int num = 31;
			byte b = default;
			FP endTime = default;
			FP startTime = default;
			TSVector motionWarpOffset = default;
			int endFrame = default;
			int startFrame = default;
			int num2 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 20:
					value = null;
					return;
				case 33:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 34;
						break;
					}
					goto IL_0393;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out endTime);
					if (b != 4)
					{
						num = 11;
						break;
					}
					goto IL_0473;
				case 13:
					value.EndTime = endTime;
					goto IL_045b;
				case 0:
					if (5 <= b)
					{
						num = 27;
						break;
					}
					return;
				case 12:
					value.StartTime = startTime;
					goto IL_0467;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out motionWarpOffset);
					_ = 5;
					goto IL_0473;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out endFrame);
					if (b != 2)
					{
						num = 5;
						break;
					}
					goto IL_0473;
				case 32:
					if (5 <= b)
					{
						num = 25;
						break;
					}
					return;
				case 29:
					value.EndTime = endTime;
					goto IL_05b4;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out endTime);
					if (b != 4)
					{
						num = 6;
						break;
					}
					goto IL_0473;
				case 7:
					startFrame = 0;
					endFrame = ExprUtility.Multiply((-1691519837), (0));
					startTime = default;
					endTime = default;
					motionWarpOffset = default;
					goto IL_01d1;
				case 39:
					value = new AnimSetWarpTargetOffset();
					num = ((!MemoryPackSerializer.release) ? 33 : 17);
					break;
				case 36:
					if (3 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0467;
				case 25:
					value.MotionWarpOffset = motionWarpOffset;
					return;
				case 34:
					value.StartFrame = startFrame;
					goto IL_0393;
				case 17:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 24;
						break;
					}
					goto IL_037b;
				case 30:
					if (value != null)
					{
						goto IL_01c5;
					}
					goto IL_054d;
				case 14:
					if (3 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0535;
				case 18:
					startFrame = value.StartFrame;
					endFrame = value.EndFrame;
					startTime = value.StartTime;
					endTime = value.EndTime;
					motionWarpOffset = value.MotionWarpOffset;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out startFrame);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out endFrame);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out startTime);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out endTime);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out motionWarpOffset);
					goto IL_01c5;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int, FP, FP, TSVector>(out startFrame, out endFrame, out startTime, out endTime, out motionWarpOffset);
					goto IL_054d;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out startFrame);
					if (b != (1))
					{
						num = 10;
						break;
					}
					goto IL_0473;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out endFrame);
					if (b != 2)
					{
						num = 21;
						break;
					}
					goto IL_0473;
				case 15:
					if (4 <= b)
					{
						num = 13;
						break;
					}
					goto IL_045b;
				case 22:
					if (4 <= b)
					{
						num = 29;
						break;
					}
					goto IL_05b4;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = (MemoryPackSerializer.release ? 5 : 5);
						num = 26;
					}
					else
					{
						num = 20;
					}
					break;
				case 35:
					num = ((value == null) ? 40 : 18);
					break;
				case 43:
					num = ((value != null) ? 2 : 7);
					break;
				case 41:
					if (2 <= b)
					{
						num = 3;
						break;
					}
					goto IL_036f;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out startFrame);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 19;
						break;
					}
					goto IL_0473;
				case 3:
					value.EndFrame = endFrame;
					goto IL_036f;
				case 27:
					value.MotionWarpOffset = motionWarpOffset;
					return;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out startTime);
					if (b != 3)
					{
						num = 1;
						break;
					}
					goto IL_0473;
				case 42:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AnimSetWarpTargetOffset)), ((b2)), ((b)));
					return;
				case 38:
					value.StartFrame = startFrame;
					value.EndFrame = endFrame;
					value.StartTime = startTime;
					value.EndTime = endTime;
					value.MotionWarpOffset = motionWarpOffset;
					return;
				case 28:
					if (2 <= b)
					{
						num = 23;
						break;
					}
					goto IL_06b6;
				case 2:
					startFrame = value.StartFrame;
					endFrame = value.EndFrame;
					startTime = value.StartTime;
					endTime = value.EndTime;
					motionWarpOffset = value.MotionWarpOffset;
					goto IL_01d1;
				case 26:
					b2 = (byte)num2;
					num = ((b == b2) ? 35 : 9);
					break;
				case 9:
					num = ((b <= b2) ? 43 : 42);
					break;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out startTime);
					if (b != 3)
					{
						num = 16;
						break;
					}
					goto IL_0473;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out motionWarpOffset);
					if (b != 5)
					{
					}
					goto IL_0473;
				case 24:
					value.StartFrame = startFrame;
					goto IL_037b;
				case 8:
					value.StartTime = startTime;
					goto IL_0535;
				case 23:
					{
						value.EndFrame = endFrame;
						goto IL_06b6;
					}
					IL_037b:
					num = 41;
					break;
					IL_0467:
					num = 22;
					break;
					IL_06b6:
					num = 36;
					break;
					IL_036f:
					num = 14;
					break;
					IL_01d1:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 37 : 4);
						break;
					}
					goto IL_0473;
					IL_045b:
					num = 0;
					break;
					IL_05b4:
					num = 32;
					break;
					IL_0393:
					num = 28;
					break;
					IL_0473:
					num = 30;
					break;
					IL_0535:
					num = 15;
					break;
					IL_01c5:
					num = 38;
					break;
					IL_054d:
					num = 39;
					break;
				}
			}
		}
	}
}
