namespace VGame.UniScript.Impl
{
	[Name("通用攻击结束", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("轮次结束\n攻击结束\n打断区间", "https://iwiki.woa.com/p/4017298874#%E9%80%9A%E7%94%A8%E6%94%BB%E5%87%BB%E7%BB%93%E6%9D%9F")]
	[Attachable(new System.Type[] { typeof(ActorActionTrack) })]
	[Game.Base.UniScript.CanvasCore.Design.Category("通用Clip")]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_UniAttackEnd : ActionClip, IMemoryPackable<CLIP_UniAttackEnd>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CLIP_UniAttackEndFormatter : MemoryPackFormatter<CLIP_UniAttackEnd>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_UniAttackEnd value)
			{
				CLIP_UniAttackEnd.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_UniAttackEnd value)
			{
				CLIP_UniAttackEnd.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("_length")]
		[MemoryPackOrder(0)]
		internal FP _length = (FP)(1);

		[NonSerialized]
		[fsHideInInspector]
		public bool bEnter;

		[fsSerializeAs("bms")]
		[MemoryPackOrder(6)]
		public bool bMoveSkill;

		[fsSerializeAs("bsbe")]
		[MemoryPackOrder(7)]
		public bool bSeparateBattleEnd;

		[fsSerializeAs("ref")]
		[MemoryPackOrder(5)]
		public int roundEndFrames;

		[fsSerializeAs("dscdf")]
		[MemoryPackOrder(1)]
		public int delaySwitchCameraDelayFrames = ExprUtility.Add((2018297415), (-2018297411));

		[fsSerializeAs("ipv")]
		[MemoryPackOrder(4)]
		public bool ignorePoseVkey;

		[fsSerializeAs("ddc")]
		[MemoryPackOrder(3)]
		public bool disableDelayCamera;

		[fsSerializeAs("mbdf")]
		[MemoryPackOrder(2)]
		public int moveBreakDelayFrames = 8;

		[fsSerializeAs("kef")]
		[MemoryPackOrder(8)]
		public int killEndFrames = 8;

		[fsSerializeAs("tof")]
		[MemoryPackOrder(9)]
		public int timeOutFrames = 8;

		[fsHideInInspector]
		public int delaySwitchCameraTime;

		[fsHideInInspector]
		public int atkBreakTime;

		[fsHideInInspector]
		public int roundEndTime;

		[fsHideInInspector]
		public int moveBreakTime;

		[fsHideInInspector]
		public int killEndTime;

		[fsHideInInspector]
		public int timeOutTime;

		[fsHideInInspector]
		public List<EInputKey> endKeyInfos = new List<EInputKey>();

		[fsHideInInspector]
		public List<EInputKey> atkInputKeyInfos = new List<EInputKey>();

		[fsHideInInspector]
		public List<EInputKey> moveInputKeyInfos = new List<EInputKey>();

		[fsHideInInspector]
		public bool bpPerformAtk;

		[fsHideInInspector]
		public bool bSetInputAbort;

		[fsHideInInspector]
		public bool bSetKillEndAbort;

		[fsHideInInspector]
		public bool bSetTimeOutAbort;

		[fsHideInInspector]
		public bool bSetInputAbortMove;

		[fsHideInInspector]
		public bool bSetInputAbortChangeAtkInput;

		[fsHideInInspector]
		public cfg.attackCombo.EPoseDirection curPose;

		[fsHideInInspector]
		public bool bFinish;

		[fsHideInInspector]
		public bool bRoundEnd;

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
					num = 1;
					goto IL_0008;
				}
				goto IL_007f;
				IL_007f:
				num = 2;
				goto IL_0008;
				IL_0008:
				CLIP_UniAttackEnd cLIP_UniAttackEnd = default;
				FP fP = default;
				while (true)
				{
					CLIP_UniAttackEnd cLIP_UniAttackEnd2;
					FP fP2;
					switch (num)
					{
					case 3:
						cLIP_UniAttackEnd2 = cLIP_UniAttackEnd;
						fP2 = __TraceHelpers.W_FP((fP), (313839576));
						goto IL_0094;
					case 2:
						cLIP_UniAttackEnd2 = this;
						fP2 = value;
						if (TraceRt.On)
						{
							fP = fP2;
							cLIP_UniAttackEnd = cLIP_UniAttackEnd2;
							num = 3;
							continue;
						}
						goto IL_0094;
					case 0:
						{
							cLIP_UniAttackEnd._length = fP;
							return;
						}
						IL_0094:
						fP = fP2;
						cLIP_UniAttackEnd = cLIP_UniAttackEnd2;
						num = 0;
						continue;
					}
					break;
				}
				int num2 = 63206618;
				long serializedValue = value._serializedValue;
				TraceRt.E1((num2), ((int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)))));
				goto IL_007f;
			}
		}

		static CLIP_UniAttackEnd()
		{
			CLIP_UniAttackEnd.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2369_default;
			__obf_state_2369_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_UniAttackEnd[]>)(new ArrayFormatter<CLIP_UniAttackEnd>()));
				return;
			__obf_state_2369_0:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_UniAttackEnd[]>())
				{
					goto __obf_state_2369_3;
				}
				return;
			__obf_state_2369_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_UniAttackEnd>)(new CLIP_UniAttackEndFormatter()));
				goto IL_002f;
			__obf_state_2369_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<CLIP_UniAttackEnd>())
					{
						goto __obf_state_2369_1;
					}
					goto IL_002f;
				}
			IL_002f:
				goto __obf_state_2369_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_UniAttackEnd? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Add((1343776737), (-1343776723)) : ExprUtility.Add((1343776737), (-1343776723)));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._uid, in value._length, in value.delaySwitchCameraDelayFrames, in value.moveBreakDelayFrames, in value.disableDelayCamera, in value.ignorePoseVkey, in value.roundEndFrames, in value.bMoveSkill, in value.bSeparateBattleEnd, in value.killEndFrames, in value.timeOutFrames);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_UniAttackEnd? value)
		{
			int num = 47;
			byte b = default;
			bool flag4 = default;
			bool flag = default;
			bool flag3 = default;
			bool flag2 = default;
			byte b2 = default;
			FP fP = default;
			int num4 = default;
			int num5 = default;
			FP fP2 = default;
			int id = default;
			bool enable = default;
			int uid = default;
			int num6 = default;
			int num3 = default;
			int num7 = default;
			int num8 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 23:
					if (6 <= b)
					{
						num = 26;
						break;
					}
					goto IL_09c7;
				case 62:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag4);
					if (b != 9)
					{
						num = 98;
						break;
					}
					goto IL_1120;
				case 93:
					value.bMoveSkill = flag;
					goto IL_047a;
				case 7:
					value.disableDelayCamera = flag3;
					goto IL_0dcc;
				case 31:
					if (10 <= b)
					{
						num = 74;
						break;
					}
					goto IL_0707;
				case 69:
					if (value != null)
					{
						goto IL_02b3;
					}
					goto IL_0304;
				case 39:
					if (13 <= b)
					{
						num = 57;
						break;
					}
					goto IL_0856;
				case 59:
					value.bSeparateBattleEnd = flag2;
					goto IL_05af;
				case 20:
					num = ((b > b2) ? 29 : 54);
					break;
				case 72:
					if ((12) <= b)
					{
						num = 59;
						break;
					}
					goto IL_05af;
				case 65:
					if (4 <= b)
					{
						num = 10;
						break;
					}
					goto IL_02f8;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 88;
						break;
					}
					goto IL_1120;
				case 70:
					if (5 <= b)
					{
						num = 55;
						break;
					}
					goto IL_05bb;
				case 64:
					num = ((value == null) ? 9 : 66);
					break;
				case 8:
					if (14 <= b)
					{
						num = 43;
						break;
					}
					return;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num4);
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 18;
						break;
					}
					goto IL_1120;
				case 14:
					if (8 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0b99;
				case 79:
					value.killEndFrames = num5;
					goto IL_04f6;
				case 95:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 5)
					{
						num = 84;
						break;
					}
					goto IL_1120;
				case 99:
					if (13 <= b)
					{
						num = 79;
						break;
					}
					goto IL_04f6;
				case 56:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					fP2 = value._length;
					num6 = value.delaySwitchCameraDelayFrames;
					num3 = value.moveBreakDelayFrames;
					flag3 = value.disableDelayCamera;
					flag4 = value.ignorePoseVkey;
					num4 = value.roundEndFrames;
					flag = value.bMoveSkill;
					flag2 = value.bSeparateBattleEnd;
					num5 = value.killEndFrames;
					num7 = value.timeOutFrames;
					goto IL_0f32;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != (12))
					{
						num = 97;
						break;
					}
					goto IL_1120;
				case 2:
					value = new CLIP_UniAttackEnd();
					num = (MemoryPackSerializer.release ? 82 : 3);
					break;
				case 96:
					value.timeOutFrames = num7;
					return;
				case 88:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 45;
						break;
					}
					goto IL_1120;
				case 98:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num4);
					if (b != 10)
					{
						num = 5;
						break;
					}
					goto IL_1120;
				case 38:
					if (7 <= b)
					{
						num = 15;
						break;
					}
					goto IL_0787;
				case 63:
					value = null;
					return;
				case 35:
					value.bMoveSkill = flag;
					goto IL_04c7;
				case 22:
					if (8 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0dcc;
				case 55:
					value._length = fP2;
					goto IL_05bb;
				case 0:
					if (2 <= b)
					{
						num = 78;
						break;
					}
					goto IL_0f0c;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 27;
						break;
					}
					goto IL_1120;
				case 61:
					if (11 <= b)
					{
						num = 93;
						break;
					}
					goto IL_047a;
				case 73:
					b2 = (byte)num8;
					num = ((b != b2) ? 20 : 64);
					break;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					if (b != 8)
					{
						num = 62;
						break;
					}
					goto IL_1120;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 7)
					{
						num = 58;
						break;
					}
					goto IL_1120;
				case 1:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 90;
						break;
					}
					goto IL_0fb5;
				case 76:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num7);
					ExprUtility.Add((1343776737), (-1343776723));
					goto IL_1120;
				case 46:
					if (9 <= b)
					{
						num = 12;
						break;
					}
					goto IL_094d;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 11)
					{
						num = 34;
						break;
					}
					goto IL_1120;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = (MemoryPackSerializer.release ? 91 : 30);
					}
					else
					{
						num = 63;
					}
					break;
				case 49:
					if (9 <= b)
					{
						num = 6;
						break;
					}
					goto IL_08f9;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != ExprUtility.Xor((-2121671537), (-2121671549)))
					{
						num = 32;
						break;
					}
					goto IL_1120;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 4)
					{
						num = 95;
						break;
					}
					goto IL_1120;
				case 77:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 68;
						break;
					}
					goto IL_1120;
				case 30:
					num2 = 14;
					goto IL_1170;
				case 44:
					value._length = fP2;
					goto IL_1148;
				case 6:
					value.ignorePoseVkey = flag4;
					goto IL_08f9;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 77;
						break;
					}
					goto IL_1120;
				case 84:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num6);
					if (b != 6)
					{
						num = 86;
						break;
					}
					goto IL_1120;
				case 90:
					value._uid = uid;
					goto IL_0fb5;
				case 48:
					value.delaySwitchCameraDelayFrames = num6;
					goto IL_05f4;
				case 43:
					value.timeOutFrames = num7;
					return;
				case 4:
					if (14 <= b)
					{
						num = 96;
						break;
					}
					return;
				case 29:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_UniAttackEnd)), ((b2)), ((b)));
					return;
				case 15:
					value.moveBreakDelayFrames = num3;
					goto IL_0787;
				case 25:
					value._enable = enable;
					goto IL_0f49;
				case 19:
					value._id = id;
					goto IL_1108;
				case 3:
					if ((1) <= b)
					{
						num = 19;
						break;
					}
					goto IL_1108;
				case 11:
					if (3 <= b)
					{
						num = 67;
						break;
					}
					goto IL_0d8a;
				case 78:
					value._startTime = fP;
					goto IL_0f0c;
				case 41:
					if (2 <= b)
					{
						num = 75;
						break;
					}
					goto IL_0288;
				case 71:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag4);
					if (b != 9)
					{
						num = 33;
						break;
					}
					goto IL_1120;
				case 82:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 94;
						break;
					}
					goto IL_06eb;
				case 68:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 28;
						break;
					}
					goto IL_1120;
				case 12:
					value.ignorePoseVkey = flag4;
					goto IL_094d;
				case 54:
					num = ((value != null) ? 56 : 50);
					break;
				case 85:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 35;
						break;
					}
					goto IL_04c7;
				case 89:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num7);
					if (b != 14)
					{
					}
					goto IL_1120;
				case 86:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 7)
					{
						num = 24;
						break;
					}
					goto IL_1120;
				case 81:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value._uid = uid;
					value._length = fP2;
					value.delaySwitchCameraDelayFrames = num6;
					value.moveBreakDelayFrames = num3;
					value.disableDelayCamera = flag3;
					value.ignorePoseVkey = flag4;
					value.roundEndFrames = num4;
					value.bMoveSkill = flag;
					value.bSeparateBattleEnd = flag2;
					value.killEndFrames = num5;
					value.timeOutFrames = num7;
					return;
				case 83:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 16;
						break;
					}
					goto IL_1120;
				case 97:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num5);
					if (b != 13)
					{
						num = 76;
						break;
					}
					goto IL_1120;
				case 26:
					value.delaySwitchCameraDelayFrames = num6;
					goto IL_09c7;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, int, FP, int, int, bool, bool, int, bool, bool, int, int>(out id, out fP, out enable, out uid, out fP2, out num6, out num3, out flag3, out flag4, out id0, out id1, out id2, out id3, out id4);
					goto IL_0304;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 5)
					{
						num = 60;
						break;
					}
					goto IL_1120;
				case 66:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					fP2 = value._length;
					num6 = value.delaySwitchCameraDelayFrames;
					num3 = value.moveBreakDelayFrames;
					flag3 = value.disableDelayCamera;
					flag4 = value.ignorePoseVkey;
					num4 = value.roundEndFrames;
					flag = value.bMoveSkill;
					flag2 = value.bSeparateBattleEnd;
					num5 = value.killEndFrames;
					num7 = value.timeOutFrames;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num6);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag4);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num4);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num5);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num7);
					goto IL_02b3;
				case 57:
					value.killEndFrames = num5;
					goto IL_0856;
				case 10:
					value._uid = uid;
					goto IL_02f8;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num6);
					if (b != 6)
					{
						num = 36;
						break;
					}
					goto IL_1120;
				case 87:
					value.roundEndFrames = num4;
					goto IL_0941;
				case 67:
					value._enable = enable;
					goto IL_0d8a;
				case 75:
					value._startTime = fP;
					goto IL_0288;
				case 50:
					id = ExprUtility.Multiply((-1691519837), (0));
					fP = default;
					enable = (byte)(0) != 0;
					uid = 0;
					fP2 = default;
					num6 = 0;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					flag3 = (byte)(0) != 0;
					flag4 = (byte)(0) != 0;
					num4 = 0;
					flag = (byte)(0) != 0;
					flag2 = (byte)(0) != 0;
					num5 = 0;
					num7 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0f32;
				case 74:
					value.roundEndFrames = num4;
					goto IL_0707;
				case 58:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					if (b != 8)
					{
						num = 71;
						break;
					}
					goto IL_1120;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num5);
					if (b != 13)
					{
						num = 89;
						break;
					}
					goto IL_1120;
				case 52:
					value.disableDelayCamera = flag3;
					goto IL_0b99;
				case 42:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 53;
						break;
					}
					goto IL_0832;
				case 53:
					value.bSeparateBattleEnd = flag2;
					goto IL_0832;
				case 80:
					if (10 <= b)
					{
						num = 87;
						break;
					}
					goto IL_0941;
				case 37:
					if (7 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0f00;
				case 17:
					if (5 <= b)
					{
						num = 44;
						break;
					}
					goto IL_1148;
				case 94:
					value._id = id;
					goto IL_06eb;
				case 92:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 13;
						break;
					}
					goto IL_1120;
				case 21:
					value.moveBreakDelayFrames = num3;
					goto IL_0f00;
				case 91:
					num2 = ExprUtility.Add((1343776737), (-1343776723));
					goto IL_1170;
				case 51:
					if (3 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0f49;
				case 40:
					{
						if (6 <= b)
						{
							num = 48;
							break;
						}
						goto IL_05f4;
					}
					IL_04c7:
					num = 42;
					break;
					IL_0f00:
					num = 14;
					break;
					IL_0787:
					num = 22;
					break;
					IL_0832:
					num = 39;
					break;
					IL_047a:
					num = 72;
					break;
					IL_0941:
					num = 85;
					break;
					IL_09c7:
					num = 38;
					break;
					IL_0f32:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 92 : 83);
						break;
					}
					goto IL_1120;
					IL_05af:
					num = 99;
					break;
					IL_06eb:
					num = 41;
					break;
					IL_1120:
					num = 69;
					break;
					IL_0288:
					num = 51;
					break;
					IL_0d8a:
					num = 65;
					break;
					IL_0856:
					num = 8;
					break;
					IL_1108:
					num = 0;
					break;
					IL_0f49:
					num = 1;
					break;
					IL_05f4:
					num = 37;
					break;
					IL_1148:
					num = 23;
					break;
					IL_1170:
					num8 = num2;
					num = 73;
					break;
					IL_04f6:
					num = 4;
					break;
					IL_02b3:
					num = 81;
					break;
					IL_0b99:
					num = 46;
					break;
					IL_08f9:
					num = 31;
					break;
					IL_0304:
					num = 2;
					break;
					IL_094d:
					num = 80;
					break;
					IL_0707:
					num = 61;
					break;
					IL_0fb5:
					num = 70;
					break;
					IL_05bb:
					num = 40;
					break;
					IL_0dcc:
					num = 49;
					break;
					IL_0f0c:
					num = 11;
					break;
					IL_02f8:
					num = 17;
					break;
				}
			}
		}
	}
}
