namespace cfg.animation
{
	[Serializable]
	[fsSerializeAsReference]
	[fsDeserializeOverwrite]
	[MemoryPackable(GenerateType.Object)]
	public class AnimSetAgainstOffset : AnimMetaExtra, IMemoryPackable<AnimSetAgainstOffset>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AnimSetAgainstOffsetFormatter : MemoryPackFormatter<AnimSetAgainstOffset>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AnimSetAgainstOffset value)
			{
				AnimSetAgainstOffset.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AnimSetAgainstOffset value)
			{
				AnimSetAgainstOffset.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("AgainstOffset")]
		[MemoryPackOrder(0)]
		public TSVector AgainstOffset;

		static AnimSetAgainstOffset()
		{
			AnimSetAgainstOffset.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1938_default;
			__obf_state_1938_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AnimSetAgainstOffset>())
				{
					goto __obf_state_1938_1;
				}
				goto IL_0042;
			__obf_state_1938_0:
				if (!MemoryPackFormatterProvider.IsRegistered<AnimSetAgainstOffset[]>())
				{
					goto __obf_state_1938_3;
				}
				return;
			__obf_state_1938_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AnimSetAgainstOffset>)(new AnimSetAgainstOffsetFormatter()));
				goto IL_0042;
			__obf_state_1938_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AnimSetAgainstOffset[]>)(new ArrayFormatter<AnimSetAgainstOffset>()));
					return;
				}
			IL_0042:
				goto __obf_state_1938_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AnimSetAgainstOffset? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 5 : 5);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.StartFrame, in value.EndFrame, in value.StartTime, in value.EndTime, in value.AgainstOffset);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AnimSetAgainstOffset? value)
		{
			int num = 0;
			FP endTime = default;
			TSVector againstOffset = default;
			byte b = default;
			FP startTime = default;
			int num2 = default;
			int startFrame = default;
			int endFrame = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 16:
					value.EndTime = endTime;
					goto IL_055f;
				case 26:
					value.AgainstOffset = againstOffset;
					return;
				case 39:
					if (5 <= b)
					{
						num = 2;
						break;
					}
					return;
				case 42:
					num = ((value != null) ? 19 : 12);
					break;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out startTime);
					if (b != 3)
					{
						num = 6;
						break;
					}
					goto IL_0256;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = ((!MemoryPackSerializer.release) ? 5 : 5);
						num = 20;
					}
					else
					{
						num = 9;
					}
					break;
				case 27:
					value.StartTime = startTime;
					goto IL_071b;
				case 15:
					value.EndTime = endTime;
					goto IL_03e1;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out againstOffset);
					_ = 5;
					goto IL_0256;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out startFrame);
					if (b != (1))
					{
						num = 7;
						break;
					}
					goto IL_0256;
				case 32:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 43;
						break;
					}
					goto IL_01c7;
				case 23:
					if ((1) <= b)
					{
						num = 11;
						break;
					}
					goto IL_0126;
				case 25:
					value.EndFrame = endFrame;
					goto IL_0271;
				case 35:
					if (3 <= b)
					{
						num = 13;
						break;
					}
					goto IL_00c3;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out startTime);
					if (b != 3)
					{
						num = 4;
						break;
					}
					goto IL_0256;
				case 19:
					startFrame = value.StartFrame;
					endFrame = value.EndFrame;
					startTime = value.StartTime;
					endTime = value.EndTime;
					againstOffset = value.AgainstOffset;
					goto IL_03f7;
				case 9:
					value = null;
					return;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out endFrame);
					if (b != 2)
					{
						num = 37;
						break;
					}
					goto IL_0256;
				case 18:
					if (2 <= b)
					{
						num = 29;
						break;
					}
					goto IL_065f;
				case 36:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 16;
						break;
					}
					goto IL_055f;
				case 43:
					value.StartFrame = startFrame;
					goto IL_01c7;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out endTime);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 24;
						break;
					}
					goto IL_0256;
				case 2:
					value.AgainstOffset = againstOffset;
					return;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int, FP, FP, TSVector>(out startFrame, out endFrame, out startTime, out endTime, out againstOffset);
					goto IL_0703;
				case 20:
					b2 = (byte)num2;
					num = ((b == b2) ? 41 : 5);
					break;
				case 30:
					value.StartFrame = startFrame;
					value.EndFrame = endFrame;
					value.StartTime = startTime;
					value.EndTime = endTime;
					value.AgainstOffset = againstOffset;
					return;
				case 40:
					if (3 <= b)
					{
						num = 27;
						break;
					}
					goto IL_071b;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out endTime);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 22;
						break;
					}
					goto IL_0256;
				case 8:
					startFrame = value.StartFrame;
					endFrame = value.EndFrame;
					startTime = value.StartTime;
					endTime = value.EndTime;
					againstOffset = value.AgainstOffset;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out startFrame);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out endFrame);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out startTime);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out endTime);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out againstOffset);
					goto IL_0493;
				case 12:
					startFrame = 0;
					endFrame = 0;
					startTime = default;
					endTime = default;
					againstOffset = default;
					goto IL_03f7;
				case 29:
					value.EndFrame = endFrame;
					goto IL_065f;
				case 11:
					value.StartFrame = startFrame;
					goto IL_0126;
				case 3:
					if (2 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0271;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out againstOffset);
					if (b != 5)
					{
					}
					goto IL_0256;
				case 21:
					if (5 <= b)
					{
						num = 26;
						break;
					}
					return;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out startFrame);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 1;
						break;
					}
					goto IL_0256;
				case 31:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AnimSetAgainstOffset)), ((b2)), ((b)));
					return;
				case 5:
					num = ((b <= b2) ? 42 : 31);
					break;
				case 41:
					num = ((value == null) ? 17 : 8);
					break;
				case 33:
					if (value != null)
					{
						goto IL_0493;
					}
					goto IL_0703;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out endFrame);
					if (b != 2)
					{
						num = 10;
						break;
					}
					goto IL_0256;
				case 38:
					value = new AnimSetAgainstOffset();
					num = ((!MemoryPackSerializer.release) ? 23 : 32);
					break;
				case 14:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 15;
						break;
					}
					goto IL_03e1;
				case 13:
					{
						value.StartTime = startTime;
						goto IL_00c3;
					}
					IL_00c3:
					num = 36;
					break;
					IL_0271:
					num = 35;
					break;
					IL_0126:
					num = 3;
					break;
					IL_0493:
					num = 30;
					break;
					IL_01c7:
					num = 18;
					break;
					IL_055f:
					num = 39;
					break;
					IL_0703:
					num = 38;
					break;
					IL_03e1:
					num = 21;
					break;
					IL_065f:
					num = 40;
					break;
					IL_071b:
					num = 14;
					break;
					IL_03f7:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 28 : 34);
						break;
					}
					goto IL_0256;
					IL_0256:
					num = 33;
					break;
				}
			}
		}
	}
}
