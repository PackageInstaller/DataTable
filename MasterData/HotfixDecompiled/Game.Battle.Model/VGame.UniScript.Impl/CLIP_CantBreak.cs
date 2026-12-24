namespace VGame.UniScript.Impl
{
	[Name("不可被打断区间", 0)]
	[Attachable(new System.Type[] { typeof(ActorActionTrack) })]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_CantBreak : ActionClip, IMemoryPackable<CLIP_CantBreak>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CLIP_CantBreakFormatter : MemoryPackFormatter<CLIP_CantBreak>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_CantBreak value)
			{
				CLIP_CantBreak.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_CantBreak value)
			{
				CLIP_CantBreak.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("_length")]
		[MemoryPackOrder(0)]
		[MemoryPackInclude]
		internal FP _length;

		[fsSerializeAs("ee")]
		[MemoryPackOrder(1)]
		public bool enableEffect;

		[fsSerializeAs("ef")]
		[MemoryPackOrder(2)]
		public bool enableFreeze;

		[fsSerializeAs("eh")]
		[MemoryPackOrder(3)]
		public bool enableHitPower;

		[fsSerializeAs("bp")]
		[MemoryPackOrder(4)]
		public int battlePoint;

		[fsSerializeAs("ar")]
		[MemoryPackOrder(5)]
		public cfg.skill.EAttackResult attackResult = (cfg.skill.EAttackResult)3;

		[NonSerialized]
		[fsHideInInspector]
		public bool bStart;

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
				goto IL_0020;
				IL_0020:
				num = 0;
				goto IL_0008;
				IL_0008:
				FP fP = default;
				CLIP_CantBreak cLIP_CantBreak = default;
				while (true)
				{
					CLIP_CantBreak cLIP_CantBreak2;
					FP fP2;
					switch (num)
					{
					case 0:
						cLIP_CantBreak2 = this;
						fP2 = value;
						if (TraceRt.On)
						{
							fP = fP2;
							cLIP_CantBreak = cLIP_CantBreak2;
							num = 3;
							continue;
						}
						goto IL_009a;
					case 3:
						cLIP_CantBreak2 = cLIP_CantBreak;
						fP2 = __TraceHelpers.W_FP((fP), (175092305));
						goto IL_009a;
					case 1:
						{
							cLIP_CantBreak._length = fP;
							return;
						}
						IL_009a:
						fP = fP2;
						cLIP_CantBreak = cLIP_CantBreak2;
						num = 1;
						continue;
					}
					break;
				}
				int num2 = ExprUtility.Xor((1358511531), (1292838499));
				long serializedValue = value._serializedValue;
				TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
				goto IL_0020;
			}
		}

		static CLIP_CantBreak()
		{
			CLIP_CantBreak.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2326_default;
			__obf_state_2326_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.skill.EAttackResult>)(new UnmanagedFormatter<cfg.skill.EAttackResult>()));
				return;
			__obf_state_2326_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_CantBreak>())
				{
					goto __obf_state_2326_3;
				}
				goto IL_0056;
			__obf_state_2326_2:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_CantBreak[]>())
				{
					goto __obf_state_2326_4;
				}
				goto IL_007d;
			__obf_state_2326_5:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.skill.EAttackResult>())
				{
					goto __obf_state_2326_1;
				}
				return;
			__obf_state_2326_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_CantBreak[]>)(new ArrayFormatter<CLIP_CantBreak>()));
				goto IL_007d;
			__obf_state_2326_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_CantBreak>)(new CLIP_CantBreakFormatter()));
					goto IL_0056;
				}
			IL_0056:
				goto __obf_state_2326_2;
			IL_007d:
				goto __obf_state_2326_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_CantBreak? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Add((-201418147), (201418157)) : ExprUtility.Add((-201418147), (201418157)));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._uid, in value._length, in value.enableEffect, in value.enableFreeze, in value.enableHitPower, in value.battlePoint, in value.attackResult);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_CantBreak? value)
		{
			int num = 47;
			FP fP2 = default;
			byte b = default;
			FP fP = default;
			bool flag2 = default;
			int num2 = default;
			bool flag = default;
			int id = default;
			bool enable = default;
			int uid = default;
			bool flag3 = default;
			cfg.skill.EAttackResult eAttackResult = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 6:
					value._length = fP2;
					goto IL_073d;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = (MemoryPackSerializer.release ? 12 : 1);
					}
					else
					{
						num = 70;
					}
					break;
				case 39:
					value._startTime = fP;
					goto IL_0435;
				case 27:
					num = ((value == null) ? 30 : 49);
					break;
				case 10:
					value.enableEffect = flag2;
					goto IL_0631;
				case 67:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 9)
					{
						num = 14;
						break;
					}
					goto IL_02cf;
				case 65:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 7)
					{
						num = 24;
						break;
					}
					goto IL_02cf;
				case 30:
					id = 0;
					fP = default;
					enable = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					uid = 0;
					fP2 = default;
					flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag = (byte)(0) != 0;
					flag3 = (byte)(0) != 0;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					eAttackResult = (cfg.skill.EAttackResult)(0);
					goto IL_01b0;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 4)
					{
						num = 9;
						break;
					}
					goto IL_02cf;
				case 15:
					if (6 <= b)
					{
						num = 10;
						break;
					}
					goto IL_0631;
				case 13:
					value.battlePoint = num2;
					goto IL_068e;
				case 66:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value._uid = uid;
					value._length = fP2;
					value.enableEffect = flag2;
					value.enableFreeze = flag;
					value.enableHitPower = flag3;
					value.battlePoint = num2;
					value.attackResult = eAttackResult;
					return;
				case 42:
					value.enableFreeze = flag;
					goto IL_078b;
				case 55:
					if (5 <= b)
					{
						num = 2;
						break;
					}
					goto IL_069a;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 5)
					{
						num = 64;
						break;
					}
					goto IL_02cf;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 5)
					{
						num = 5;
						break;
					}
					goto IL_02cf;
				case 34:
					if (9 <= b)
					{
						num = 37;
						break;
					}
					goto IL_07cb;
				case 35:
					if (8 <= b)
					{
						num = 8;
						break;
					}
					goto IL_07ef;
				case 59:
					if (3 <= b)
					{
						num = 43;
						break;
					}
					goto IL_087d;
				case 8:
					value.enableHitPower = flag3;
					goto IL_07ef;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, int, FP, bool, bool, bool, int, cfg.skill.EAttackResult>(out id, out fP, out enable, out uid, out fP2, out flag2, out flag, out flag3, out num2, out id0);
					goto IL_0a1d;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.EAttackResult>(out eAttackResult);
					_ = 10;
					goto IL_02cf;
				case 56:
					if (2 <= b)
					{
						num = 21;
						break;
					}
					goto IL_06dd;
				case 40:
					num = ((value != null) ? 53 : 22);
					break;
				case 31:
					if ((1) <= b)
					{
						num = 57;
						break;
					}
					goto IL_07a3;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 7)
					{
						num = 72;
						break;
					}
					goto IL_02cf;
				case 16:
					if (7 <= b)
					{
						num = 50;
						break;
					}
					goto IL_015a;
				case 21:
					value._startTime = fP;
					goto IL_06dd;
				case 23:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 25;
						break;
					}
					return;
				case 20:
					value = new CLIP_CantBreak();
					num = ((!MemoryPackSerializer.release) ? 31 : 18);
					break;
				case 73:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 0;
						break;
					}
					goto IL_02cf;
				case 37:
					value.battlePoint = num2;
					goto IL_07cb;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 73;
						break;
					}
					goto IL_02cf;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					if (b != 8)
					{
						num = 67;
						break;
					}
					goto IL_02cf;
				case 74:
					value._uid = uid;
					goto IL_07e3;
				case 58:
					value._uid = uid;
					goto IL_02f7;
				case 51:
					value._enable = enable;
					goto IL_07d7;
				case 45:
					value.enableEffect = flag2;
					goto IL_0cbb;
				case 38:
					if (7 <= b)
					{
						num = 42;
						break;
					}
					goto IL_078b;
				case 71:
					if (8 <= b)
					{
						num = 7;
						break;
					}
					goto IL_03fd;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 62;
						break;
					}
					goto IL_02cf;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 48;
						break;
					}
					goto IL_02cf;
				case 41:
					if (2 <= b)
					{
						num = 39;
						break;
					}
					goto IL_0435;
				case 33:
					if (5 <= b)
					{
						num = 6;
						break;
					}
					goto IL_073d;
				case 25:
					value.attackResult = eAttackResult;
					return;
				case 1:
					num4 = 10;
					goto IL_0cc7;
				case 11:
					value.attackResult = eAttackResult;
					return;
				case 12:
					num4 = 10;
					goto IL_0cc7;
				case 7:
					value.enableHitPower = flag3;
					goto IL_03fd;
				case 64:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 6)
					{
						num = 54;
						break;
					}
					goto IL_02cf;
				case 57:
					value._id = id;
					goto IL_07a3;
				case 75:
					if (4 <= b)
					{
						num = 74;
						break;
					}
					goto IL_07e3;
				case 2:
					value._length = fP2;
					goto IL_069a;
				case 46:
					value._id = id;
					goto IL_056e;
				case 61:
					num = ((b > b2) ? 44 : 27);
					break;
				case 72:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					if (b != 8)
					{
						num = 19;
						break;
					}
					goto IL_02cf;
				case 68:
					b2 = (byte)num3;
					num = ((b == b2) ? 40 : 61);
					break;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 32;
						break;
					}
					goto IL_02cf;
				case 26:
					if (9 <= b)
					{
						num = 13;
						break;
					}
					goto IL_068e;
				case 70:
					value = null;
					return;
				case 63:
					if (6 <= b)
					{
						num = 45;
						break;
					}
					goto IL_0cbb;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 6)
					{
						num = 65;
						break;
					}
					goto IL_02cf;
				case 52:
					if (3 <= b)
					{
						num = 51;
						break;
					}
					goto IL_07d7;
				case 69:
					if (value != null)
					{
						goto IL_06d1;
					}
					goto IL_0a1d;
				case 44:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_CantBreak)), ((b2)), ((b)));
					return;
				case 60:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 11;
						break;
					}
					return;
				case 62:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 28;
						break;
					}
					goto IL_02cf;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 4)
					{
						num = 36;
						break;
					}
					goto IL_02cf;
				case 18:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 46;
						break;
					}
					goto IL_056e;
				case 53:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					fP2 = value._length;
					flag2 = value.enableEffect;
					flag = value.enableFreeze;
					flag3 = value.enableHitPower;
					num2 = value.battlePoint;
					eAttackResult = value.attackResult;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.EAttackResult>(out eAttackResult);
					goto IL_06d1;
				case 4:
					if (4 <= b)
					{
						num = 58;
						break;
					}
					goto IL_02f7;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.EAttackResult>(out eAttackResult);
					if (b != 10)
					{
					}
					goto IL_02cf;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 9)
					{
						num = 17;
						break;
					}
					goto IL_02cf;
				case 49:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					fP2 = value._length;
					flag2 = value.enableEffect;
					flag = value.enableFreeze;
					flag3 = value.enableHitPower;
					num2 = value.battlePoint;
					eAttackResult = value.attackResult;
					goto IL_01b0;
				case 50:
					value.enableFreeze = flag;
					goto IL_015a;
				case 43:
					{
						value._enable = enable;
						goto IL_087d;
					}
					IL_06dd:
					num = 52;
					break;
					IL_0a1d:
					num = 20;
					break;
					IL_06d1:
					num = 66;
					break;
					IL_087d:
					num = 75;
					break;
					IL_0435:
					num = 59;
					break;
					IL_07ef:
					num = 26;
					break;
					IL_07cb:
					num = 23;
					break;
					IL_056e:
					num = 56;
					break;
					IL_0cc7:
					num3 = num4;
					num = 68;
					break;
					IL_02cf:
					num = 69;
					break;
					IL_069a:
					num = 63;
					break;
					IL_03fd:
					num = 34;
					break;
					IL_078b:
					num = 71;
					break;
					IL_0cbb:
					num = 38;
					break;
					IL_07d7:
					num = 4;
					break;
					IL_02f7:
					num = 33;
					break;
					IL_07e3:
					num = 55;
					break;
					IL_068e:
					num = 60;
					break;
					IL_0631:
					num = 16;
					break;
					IL_015a:
					num = 35;
					break;
					IL_01b0:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 29 : 3);
						break;
					}
					goto IL_02cf;
					IL_07a3:
					num = 41;
					break;
					IL_073d:
					num = 15;
					break;
				}
			}
		}
	}
}
