namespace cfg.animation
{
	[Serializable]
	[fsSerializeAsReference]
	[fsDeserializeOverwrite]
	[MemoryPackable(GenerateType.Object)]
	public class AnimSkillPoseRange : AnimMetaExtra, IMemoryPackable<AnimSkillPoseRange>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AnimSkillPoseRangeFormatter : MemoryPackFormatter<AnimSkillPoseRange>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AnimSkillPoseRange value)
			{
				AnimSkillPoseRange.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AnimSkillPoseRange value)
			{
				AnimSkillPoseRange.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("poseDirection")]
		[MemoryPackOrder(0)]
		public cfg.attackCombo.EPoseDirection poseDirection;

		static AnimSkillPoseRange()
		{
			AnimSkillPoseRange.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1937_default;
			__obf_state_1937_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AnimSkillPoseRange[]>)(new ArrayFormatter<AnimSkillPoseRange>()));
				goto IL_0029;
			__obf_state_1937_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.attackCombo.EPoseDirection>)(new UnmanagedFormatter<cfg.attackCombo.EPoseDirection>()));
				return;
			__obf_state_1937_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AnimSkillPoseRange>)(new AnimSkillPoseRangeFormatter()));
				goto IL_0053;
			__obf_state_1937_0:
				if (!MemoryPackFormatterProvider.IsRegistered<AnimSkillPoseRange[]>())
				{
					goto __obf_state_1937_5;
				}
				goto IL_0029;
			__obf_state_1937_3:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.attackCombo.EPoseDirection>())
				{
					goto __obf_state_1937_1;
				}
				return;
			__obf_state_1937_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AnimSkillPoseRange>())
					{
						goto __obf_state_1937_2;
					}
					goto IL_0053;
				}
			IL_0029:
				goto __obf_state_1937_3;
			IL_0053:
				goto __obf_state_1937_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AnimSkillPoseRange? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 5 : 5);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.StartFrame, in value.EndFrame, in value.StartTime, in value.EndTime, in value.poseDirection);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AnimSkillPoseRange? value)
		{
			int num = 6;
			cfg.attackCombo.EPoseDirection ePoseDirection = default;
			byte b = default;
			int endFrame = default;
			FP endTime = default;
			byte b2 = default;
			int num2 = default;
			int startFrame = default;
			FP startTime = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((value != null) ? 17 : 43);
					break;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.attackCombo.EPoseDirection>(out ePoseDirection);
					if (b != 5)
					{
					}
					goto IL_03b2;
				case 31:
					value.EndFrame = endFrame;
					goto IL_010b;
				case 1:
					if (5 <= b)
					{
						num = 30;
						break;
					}
					return;
				case 4:
					value.EndTime = endTime;
					goto IL_0123;
				case 32:
					b2 = (byte)num2;
					num = ((b == b2) ? 24 : 39);
					break;
				case 39:
					num = ((b <= b2) ? 3 : 42);
					break;
				case 10:
					startFrame = value.StartFrame;
					endFrame = value.EndFrame;
					startTime = value.StartTime;
					endTime = value.EndTime;
					ePoseDirection = value.poseDirection;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out startFrame);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out endFrame);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out startTime);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out endTime);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.attackCombo.EPoseDirection>(out ePoseDirection);
					goto IL_06de;
				case 18:
					if (4 <= b)
					{
						num = 28;
						break;
					}
					goto IL_0117;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out endTime);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 2;
						break;
					}
					goto IL_03b2;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out startTime);
					if (b != 3)
					{
						num = 8;
						break;
					}
					goto IL_03b2;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out startFrame);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 19;
						break;
					}
					goto IL_03b2;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = (MemoryPackSerializer.release ? 5 : 5);
						num = 32;
					}
					else
					{
						num = 27;
					}
					break;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out endFrame);
					if (b != 2)
					{
						num = 11;
						break;
					}
					goto IL_03b2;
				case 42:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AnimSkillPoseRange)), ((b2)), ((b)));
					return;
				case 13:
					value.StartFrame = startFrame;
					goto IL_043e;
				case 27:
					value = null;
					return;
				case 35:
					if (2 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0721;
				case 25:
					value = new AnimSkillPoseRange();
					num = (MemoryPackSerializer.release ? 29 : 36);
					break;
				case 24:
					num = ((value == null) ? 14 : 10);
					break;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out endTime);
					if (b != 4)
					{
						num = 0;
						break;
					}
					goto IL_03b2;
				case 34:
					if (value == null)
					{
						goto IL_036c;
					}
					goto IL_06de;
				case 16:
					value.StartFrame = startFrame;
					value.EndFrame = endFrame;
					value.StartTime = startTime;
					value.EndTime = endTime;
					value.poseDirection = ePoseDirection;
					return;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out startFrame);
					if (b != (1))
					{
						num = 23;
						break;
					}
					goto IL_03b2;
				case 40:
					value.StartFrame = startFrame;
					goto IL_044a;
				case 22:
					if (5 <= b)
					{
						num = 33;
						break;
					}
					return;
				case 5:
					value.StartTime = startTime;
					goto IL_04a3;
				case 12:
					if (2 <= b)
					{
						num = 31;
						break;
					}
					goto IL_010b;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out startTime);
					if (b != 3)
					{
						num = 41;
						break;
					}
					goto IL_03b2;
				case 38:
					if (3 <= b)
					{
						num = 7;
						break;
					}
					goto IL_013b;
				case 7:
					value.StartTime = startTime;
					goto IL_013b;
				case 17:
					startFrame = value.StartFrame;
					endFrame = value.EndFrame;
					startTime = value.StartTime;
					endTime = value.EndTime;
					ePoseDirection = value.poseDirection;
					goto IL_0157;
				case 43:
					startFrame = ExprUtility.Multiply((-1691519837), (0));
					endFrame = 0;
					startTime = default;
					endTime = default;
					ePoseDirection = (cfg.attackCombo.EPoseDirection)ExprUtility.Multiply((-1691519837), (0));
					goto IL_0157;
				case 36:
					if ((1) <= b)
					{
						num = 40;
						break;
					}
					goto IL_044a;
				case 37:
					if (4 <= b)
					{
						num = 4;
						break;
					}
					goto IL_0123;
				case 29:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 13;
						break;
					}
					goto IL_043e;
				case 9:
					value.EndFrame = endFrame;
					goto IL_0721;
				case 33:
					value.poseDirection = ePoseDirection;
					return;
				case 28:
					value.EndTime = endTime;
					goto IL_0117;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.attackCombo.EPoseDirection>(out ePoseDirection);
					_ = 5;
					goto IL_03b2;
				case 30:
					value.poseDirection = ePoseDirection;
					return;
				case 20:
					if (3 <= b)
					{
						num = 5;
						break;
					}
					goto IL_04a3;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out endFrame);
					if (b != 2)
					{
						num = 15;
						break;
					}
					goto IL_03b2;
				case 14:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int, FP, FP, cfg.attackCombo.EPoseDirection>(out startFrame, out endFrame, out startTime, out endTime, out ePoseDirection);
						goto IL_036c;
					}
					IL_010b:
					num = 20;
					break;
					IL_0157:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 26 : 21);
						break;
					}
					goto IL_03b2;
					IL_03b2:
					num = 34;
					break;
					IL_013b:
					num = 18;
					break;
					IL_04a3:
					num = 37;
					break;
					IL_0123:
					num = 22;
					break;
					IL_044a:
					num = 35;
					break;
					IL_036c:
					num = 25;
					break;
					IL_0117:
					num = 1;
					break;
					IL_06de:
					num = 16;
					break;
					IL_0721:
					num = 38;
					break;
					IL_043e:
					num = 12;
					break;
				}
			}
		}
	}
}
