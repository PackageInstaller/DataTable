namespace VGame.UniScript.Impl
{
	[Attachable(new System.Type[] { typeof(ActorActionTrack) })]
	[Game.Base.UniScript.CanvasCore.Design.Category("技能Pose")]
	[Name("技能Pose方向区间", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_SkillPoseRange : ActionClip, IMemoryPackable<CLIP_SkillPoseRange>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CLIP_SkillPoseRangeFormatter : MemoryPackFormatter<CLIP_SkillPoseRange>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_SkillPoseRange value)
			{
				CLIP_SkillPoseRange.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_SkillPoseRange value)
			{
				CLIP_SkillPoseRange.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("l")]
		[MemoryPackOrder(0)]
		[MemoryPackInclude]
		internal FP _length = (FP)(1);

		[MemoryPackOrder(1)]
		[fsSerializeAs("pd")]
		public cfg.attackCombo.EPoseDirection poseDirection;

		public override string info => ZString.Concat((string)("设置Pose:"), (string)(((cfg.attackCombo.EPoseDirection)((int)poseDirection)).ToLabelString()));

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
					num = 3;
					goto IL_0008;
				}
				goto IL_006e;
				IL_006e:
				num = 2;
				goto IL_0008;
				IL_0008:
				CLIP_SkillPoseRange cLIP_SkillPoseRange = default;
				FP fP = default;
				while (true)
				{
					CLIP_SkillPoseRange cLIP_SkillPoseRange2;
					FP fP2;
					switch (num)
					{
					case 0:
						cLIP_SkillPoseRange2 = cLIP_SkillPoseRange;
						fP2 = __TraceHelpers.W_FP((fP), (308487965));
						goto IL_0094;
					case 2:
						cLIP_SkillPoseRange2 = this;
						fP2 = value;
						if (TraceRt.On)
						{
							fP = fP2;
							cLIP_SkillPoseRange = cLIP_SkillPoseRange2;
							num = 0;
							continue;
						}
						goto IL_0094;
					case 1:
						{
							cLIP_SkillPoseRange._length = fP;
							return;
						}
						IL_0094:
						fP = fP2;
						cLIP_SkillPoseRange = cLIP_SkillPoseRange2;
						num = 1;
						continue;
					}
					break;
				}
				int num2 = 25712376;
				long serializedValue = value._serializedValue;
				TraceRt.E1((num2), ((int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)))));
				goto IL_006e;
			}
		}

		static CLIP_SkillPoseRange()
		{
			CLIP_SkillPoseRange.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2363_default;
			__obf_state_2363_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_SkillPoseRange>)(new CLIP_SkillPoseRangeFormatter()));
				goto IL_00b4;
			__obf_state_2363_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.attackCombo.EPoseDirection>)(new UnmanagedFormatter<cfg.attackCombo.EPoseDirection>()));
				return;
			__obf_state_2363_0:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.attackCombo.EPoseDirection>())
				{
					goto __obf_state_2363_1;
				}
				return;
			__obf_state_2363_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_SkillPoseRange>())
				{
					goto __obf_state_2363_2;
				}
				goto IL_00b4;
			__obf_state_2363_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_SkillPoseRange[]>)(new ArrayFormatter<CLIP_SkillPoseRange>()));
				goto IL_0048;
			__obf_state_2363_5:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<CLIP_SkillPoseRange[]>())
					{
						goto __obf_state_2363_3;
					}
					goto IL_0048;
				}
			IL_0048:
				goto __obf_state_2363_0;
			IL_00b4:
				goto __obf_state_2363_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_SkillPoseRange? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 6 : 6);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._uid, in value._length, in value.poseDirection);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_SkillPoseRange? value)
		{
			int num = 8;
			FP fP2 = default;
			byte b = default;
			int uid = default;
			int id = default;
			bool enable = default;
			FP fP = default;
			cfg.attackCombo.EPoseDirection ePoseDirection = default;
			int num2 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 48:
					value._startTime = fP2;
					goto IL_0390;
				case 44:
					if ((1) <= b)
					{
						num = 1;
						break;
					}
					goto IL_0798;
				case 19:
					value._uid = uid;
					goto IL_05d7;
				case 4:
					id = ExprUtility.Multiply((-1691519837), (0));
					fP2 = default;
					enable = (byte)(0) != 0;
					uid = 0;
					fP = default;
					ePoseDirection = (cfg.attackCombo.EPoseDirection)ExprUtility.Multiply((-1691519837), (0));
					goto IL_00e8;
				case 24:
					if (5 <= b)
					{
						num = 15;
						break;
					}
					goto IL_065e;
				case 16:
					if (4 <= b)
					{
						num = 41;
						break;
					}
					goto IL_048d;
				case 12:
					if (6 <= b)
					{
						num = 18;
						break;
					}
					return;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 5)
					{
						num = 28;
						break;
					}
					goto IL_00f0;
				case 49:
					value = new CLIP_SkillPoseRange();
					num = (MemoryPackSerializer.release ? 44 : 37);
					break;
				case 40:
					id = value._id;
					fP2 = value._startTime;
					enable = value._enable;
					uid = value._uid;
					fP = value._length;
					ePoseDirection = value.poseDirection;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.attackCombo.EPoseDirection>(out ePoseDirection);
					goto IL_04e6;
				case 42:
					if (5 <= b)
					{
						num = 30;
						break;
					}
					goto IL_04a5;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 4)
					{
						num = 33;
						break;
					}
					goto IL_00f0;
				case 38:
					if (2 <= b)
					{
						num = 21;
						break;
					}
					goto IL_02c8;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.attackCombo.EPoseDirection>(out ePoseDirection);
					if (b != 6)
					{
					}
					goto IL_00f0;
				case 15:
					value._length = fP;
					goto IL_065e;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 6;
						break;
					}
					goto IL_00f0;
				case 7:
					if (value == null)
					{
						goto IL_04b1;
					}
					goto IL_04e6;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 46;
						break;
					}
					goto IL_00f0;
				case 1:
					value._id = id;
					goto IL_0798;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 5;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 6 : 6);
					num = 20;
					break;
				case 25:
					if (3 <= b)
					{
						num = 43;
						break;
					}
					goto IL_04f2;
				case 43:
					value._enable = enable;
					goto IL_04f2;
				case 22:
					num = ((value != null) ? 10 : 4);
					break;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 5)
					{
						num = 39;
						break;
					}
					goto IL_00f0;
				case 2:
					value._id = id;
					goto IL_0144;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.attackCombo.EPoseDirection>(out ePoseDirection);
					_ = 6;
					goto IL_00f0;
				case 45:
					value._enable = enable;
					goto IL_0410;
				case 30:
					value._length = fP;
					goto IL_04a5;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, int, FP, cfg.attackCombo.EPoseDirection>(out id, out fP2, out enable, out uid, out fP, out ePoseDirection);
					goto IL_04b1;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 2)
					{
						num = 47;
						break;
					}
					goto IL_00f0;
				case 17:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_SkillPoseRange)), ((b2)), ((b)));
					return;
				case 37:
					if ((1) <= b)
					{
						num = 2;
						break;
					}
					goto IL_0144;
				case 10:
					id = value._id;
					fP2 = value._startTime;
					enable = value._enable;
					uid = value._uid;
					fP = value._length;
					ePoseDirection = value.poseDirection;
					goto IL_00e8;
				case 11:
					if (3 <= b)
					{
						num = 45;
						break;
					}
					goto IL_0410;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 3;
						break;
					}
					goto IL_00f0;
				case 29:
					if (4 <= b)
					{
						num = 19;
						break;
					}
					goto IL_05d7;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 2)
					{
						num = 34;
						break;
					}
					goto IL_00f0;
				case 26:
					value.poseDirection = ePoseDirection;
					return;
				case 35:
					value._id = id;
					value._startTime = fP2;
					value._enable = enable;
					value._uid = uid;
					value._length = fP;
					value.poseDirection = ePoseDirection;
					return;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 4)
					{
						num = 27;
						break;
					}
					goto IL_00f0;
				case 41:
					value._uid = uid;
					goto IL_048d;
				case 21:
					value._startTime = fP2;
					goto IL_02c8;
				case 20:
					b2 = (byte)num2;
					num = ((b == b2) ? 14 : 23);
					break;
				case 5:
					value = null;
					return;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 0;
						break;
					}
					goto IL_00f0;
				case 23:
					num = ((b <= b2) ? 22 : 17);
					break;
				case 32:
					if (2 <= b)
					{
						num = 48;
						break;
					}
					goto IL_0390;
				case 18:
					value.poseDirection = ePoseDirection;
					return;
				case 14:
					num = ((value == null) ? 13 : 40);
					break;
				case 36:
					{
						if (6 <= b)
						{
							num = 26;
							break;
						}
						return;
					}
					IL_065e:
					num = 36;
					break;
					IL_02c8:
					num = 25;
					break;
					IL_00e8:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 31 : 9);
						break;
					}
					goto IL_00f0;
					IL_0390:
					num = 11;
					break;
					IL_04a5:
					num = 12;
					break;
					IL_04e6:
					num = 35;
					break;
					IL_0798:
					num = 32;
					break;
					IL_0410:
					num = 16;
					break;
					IL_0144:
					num = 38;
					break;
					IL_00f0:
					num = 7;
					break;
					IL_04f2:
					num = 29;
					break;
					IL_048d:
					num = 42;
					break;
					IL_05d7:
					num = 24;
					break;
					IL_04b1:
					num = 49;
					break;
				}
			}
		}
	}
}
