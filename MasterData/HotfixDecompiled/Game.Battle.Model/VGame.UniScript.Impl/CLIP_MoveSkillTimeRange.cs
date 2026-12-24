namespace VGame.UniScript.Impl
{
	[Attachable(new System.Type[] { typeof(ActorActionTrack) })]
	[Game.Base.UniScript.CanvasCore.Design.Category("Move Skill Time Range")]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_MoveSkillTimeRange : ActionClip, IMemoryPackable<CLIP_MoveSkillTimeRange>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CLIP_MoveSkillTimeRangeFormatter : MemoryPackFormatter<CLIP_MoveSkillTimeRange>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_MoveSkillTimeRange value)
			{
				CLIP_MoveSkillTimeRange.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_MoveSkillTimeRange value)
			{
				CLIP_MoveSkillTimeRange.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("_length")]
		[MemoryPackOrder(0)]
		[MemoryPackInclude]
		internal FP _length = (FP)(1);

		[fsSerializeAs("MoveType")]
		[MemoryPackOrder(1)]
		public cfg.attackCombo.EMoveSkillType MoveType = (cfg.attackCombo.EMoveSkillType)(1);

		public CLIP_RootMotion rootMotionClip;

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
					goto IL_0008;
				}
				goto IL_004a;
				IL_004a:
				num = 1;
				goto IL_0008;
				IL_0008:
				CLIP_MoveSkillTimeRange cLIP_MoveSkillTimeRange = default;
				FP fP = default;
				while (true)
				{
					CLIP_MoveSkillTimeRange cLIP_MoveSkillTimeRange2;
					FP fP2;
					switch (num)
					{
					case 0:
						cLIP_MoveSkillTimeRange2 = cLIP_MoveSkillTimeRange;
						fP2 = __TraceHelpers.W_FP((fP), (ExprUtility.Multiply((-1941005537), (364489419))));
						goto IL_009d;
					case 1:
						cLIP_MoveSkillTimeRange2 = this;
						fP2 = value;
						if (TraceRt.On)
						{
							fP = fP2;
							cLIP_MoveSkillTimeRange = cLIP_MoveSkillTimeRange2;
							num = 0;
							continue;
						}
						goto IL_009d;
					case 3:
						{
							cLIP_MoveSkillTimeRange._length = fP;
							return;
						}
						IL_009d:
						fP = fP2;
						cLIP_MoveSkillTimeRange = cLIP_MoveSkillTimeRange2;
						num = 3;
						continue;
					}
					break;
				}
				int num2 = 106354999;
				long serializedValue = value._serializedValue;
				TraceRt.E1((num2), ((int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)))));
				goto IL_004a;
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
				goto IL_0029;
				IL_0029:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
				{
					string text = "0";
					return ZString.Concat((string)("MoveRange ("), (string)(text), (string)(")"));
				}
				}
				TraceRt.E0((1396431));
				goto IL_0029;
			}
		}

		static CLIP_MoveSkillTimeRange()
		{
			CLIP_MoveSkillTimeRange.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2345_default;
			__obf_state_2345_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.attackCombo.EMoveSkillType>)(new UnmanagedFormatter<cfg.attackCombo.EMoveSkillType>()));
				return;
			__obf_state_2345_3:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_MoveSkillTimeRange[]>())
				{
					goto __obf_state_2345_1;
				}
				goto IL_007f;
			__obf_state_2345_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_MoveSkillTimeRange>())
				{
					goto __obf_state_2345_5;
				}
				goto IL_00a3;
			__obf_state_2345_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_MoveSkillTimeRange[]>)(new ArrayFormatter<CLIP_MoveSkillTimeRange>()));
				goto IL_007f;
			__obf_state_2345_4:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.attackCombo.EMoveSkillType>())
				{
					goto __obf_state_2345_0;
				}
				return;
			__obf_state_2345_5:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_MoveSkillTimeRange>)(new CLIP_MoveSkillTimeRangeFormatter()));
					goto IL_00a3;
				}
			IL_007f:
				goto __obf_state_2345_4;
			IL_00a3:
				goto __obf_state_2345_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_MoveSkillTimeRange? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 6 : 6);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._uid, in value._length, in value.MoveType);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_MoveSkillTimeRange? value)
		{
			int num = 7;
			int id = default;
			FP fP = default;
			bool enable = default;
			int uid = default;
			FP fP2 = default;
			cfg.attackCombo.EMoveSkillType moveType = default;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, int, FP, cfg.attackCombo.EMoveSkillType>(out id, out fP, out enable, out uid, out fP2, out moveType);
					goto IL_0505;
				case 25:
					value.MoveType = moveType;
					return;
				case 41:
					value._startTime = fP;
					goto IL_0526;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 37;
						break;
					}
					goto IL_0464;
				case 33:
					value._uid = uid;
					goto IL_02d4;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 40;
						break;
					}
					goto IL_0464;
				case 44:
					id = 0;
					fP = default;
					enable = (byte)(0) != 0;
					uid = 0;
					fP2 = default;
					moveType = (cfg.attackCombo.EMoveSkillType)(0);
					goto IL_0203;
				case 17:
					value._startTime = fP;
					goto IL_0496;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.attackCombo.EMoveSkillType>(out moveType);
					if (b != 6)
					{
					}
					goto IL_0464;
				case 16:
					num = ((b <= b2) ? 39 : 19);
					break;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 4)
					{
						num = 26;
						break;
					}
					goto IL_0464;
				case 38:
					value = new CLIP_MoveSkillTimeRange();
					num = ((!MemoryPackSerializer.release) ? 18 : 29);
					break;
				case 0:
					if (2 <= b)
					{
						num = 17;
						break;
					}
					goto IL_0496;
				case 13:
					if (value == null)
					{
						goto IL_0505;
					}
					goto IL_0671;
				case 12:
					if (3 <= b)
					{
						num = 49;
						break;
					}
					goto IL_067d;
				case 9:
					value._enable = enable;
					goto IL_0440;
				case 27:
					if (4 <= b)
					{
						num = 33;
						break;
					}
					goto IL_02d4;
				case 22:
					if (4 <= b)
					{
						num = 8;
						break;
					}
					goto IL_07b7;
				case 18:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 5;
						break;
					}
					goto IL_040a;
				case 29:
					if ((1) <= b)
					{
						num = 23;
						break;
					}
					goto IL_020e;
				case 31:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					fP2 = value._length;
					moveType = value.MoveType;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.attackCombo.EMoveSkillType>(out moveType);
					goto IL_0671;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 4)
					{
						num = 2;
						break;
					}
					goto IL_0464;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 32;
						break;
					}
					goto IL_0464;
				case 34:
					b2 = (byte)num2;
					num = ((b != b2) ? 16 : 47);
					break;
				case 19:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_MoveSkillTimeRange)), ((b2)), ((b)));
					return;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 14;
						break;
					}
					goto IL_0464;
				case 30:
					if (2 <= b)
					{
						num = 41;
						break;
					}
					goto IL_0526;
				case 45:
					value = null;
					return;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 4;
						break;
					}
					goto IL_0464;
				case 43:
					value.MoveType = moveType;
					return;
				case 21:
					value._length = fP2;
					goto IL_04ca;
				case 36:
					if (6 <= b)
					{
						num = 43;
						break;
					}
					return;
				case 35:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					fP2 = value._length;
					moveType = value.MoveType;
					goto IL_0203;
				case 5:
					value._id = id;
					goto IL_040a;
				case 6:
					if (3 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0440;
				case 47:
					num = ((value == null) ? 10 : 31);
					break;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 45;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 6 : 6);
					num = 34;
					break;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 5)
					{
						num = 42;
						break;
					}
					goto IL_0464;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.attackCombo.EMoveSkillType>(out moveType);
					_ = 6;
					goto IL_0464;
				case 11:
					if (6 <= b)
					{
						num = 25;
						break;
					}
					return;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 5)
					{
						num = 1;
						break;
					}
					goto IL_0464;
				case 46:
					value._length = fP2;
					goto IL_0728;
				case 28:
					if (5 <= b)
					{
						num = 46;
						break;
					}
					goto IL_0728;
				case 3:
					if (5 <= b)
					{
						num = 21;
						break;
					}
					goto IL_04ca;
				case 24:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value._uid = uid;
					value._length = fP2;
					value.MoveType = moveType;
					return;
				case 23:
					value._id = id;
					goto IL_020e;
				case 39:
					num = ((value != null) ? 35 : 44);
					break;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 20;
						break;
					}
					goto IL_0464;
				case 49:
					value._enable = enable;
					goto IL_067d;
				case 8:
					{
						value._uid = uid;
						goto IL_07b7;
					}
					IL_07b7:
					num = 3;
					break;
					IL_0440:
					num = 22;
					break;
					IL_0728:
					num = 36;
					break;
					IL_067d:
					num = 27;
					break;
					IL_0671:
					num = 24;
					break;
					IL_02d4:
					num = 28;
					break;
					IL_04ca:
					num = 11;
					break;
					IL_0505:
					num = 38;
					break;
					IL_0464:
					num = 13;
					break;
					IL_0496:
					num = 12;
					break;
					IL_0203:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 48 : 15);
						break;
					}
					goto IL_0464;
					IL_020e:
					num = 30;
					break;
					IL_040a:
					num = 0;
					break;
					IL_0526:
					num = 6;
					break;
				}
			}
		}
	}
}
