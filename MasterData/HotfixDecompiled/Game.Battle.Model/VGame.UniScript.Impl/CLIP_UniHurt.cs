namespace VGame.UniScript.Impl
{
	[Name("通用受击", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("标记受击类型并附加Tag", "https://iwiki.woa.com/p/4017298874#%E9%80%9A%E7%94%A8%E5%8F%97%E5%87%BB")]
	[Attachable(new System.Type[] { typeof(ActorActionTrack) })]
	[Game.Base.UniScript.CanvasCore.Design.Category("通用Clip")]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_UniHurt : ActionClip, IMemoryPackable<CLIP_UniHurt>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CLIP_UniHurtFormatter : MemoryPackFormatter<CLIP_UniHurt>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_UniHurt value)
			{
				CLIP_UniHurt.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_UniHurt value)
			{
				CLIP_UniHurt.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("_length")]
		[MemoryPackOrder(0)]
		internal FP _length = (FP)(1);

		[NonSerialized]
		[fsHideInInspector]
		public bool bEnter;

		[fsSerializeAs("ht")]
		[MemoryPackOrder(1)]
		public EHurtType hurtType;

		[fsSerializeAs("st")]
		[MemoryPackOrder(2)]
		public cfg.battle_point_event.EStateTag stateTag;

		[fsSerializeAs("hpbdf")]
		[MemoryPackOrder(3)]
		public int hurtPerfomBreakDelayFrames = 4;

		[fsSerializeAs("hadf")]
		[MemoryPackOrder(4)]
		public int hurtAtkDelayFrames = 16;

		[fsSerializeAs("hmdf")]
		[MemoryPackOrder(5)]
		public int hurtMoveDelayFrames = 20;

		[fsHideInInspector]
		public int hurtEffectTime;

		[fsHideInInspector]
		public int hurtPerformTime;

		[fsHideInInspector]
		public int hurtAtkTime;

		[fsHideInInspector]
		public int moveBreakTime;

		[fsHideInInspector]
		public List<EInputKey> hurtPerformInputKeyInfos = new List<EInputKey>();

		[fsHideInInspector]
		public List<EInputKey> atkInputKeyInfos = new List<EInputKey>();

		[fsHideInInspector]
		public List<EInputKey> moveInputKeyInfos = new List<EInputKey>();

		[fsHideInInspector]
		public bool bSetInputAbort;

		[fsHideInInspector]
		public bool bSetInputAbortMove;

		[fsHideInInspector]
		public bool bSetHurtPerformInput;

		[fsHideInInspector]
		public bool bSetInputAbortChangeAtkInput;

		[fsHideInInspector]
		public bool bpTag;

		[fsHideInInspector]
		public bool bpDefenderRecovery;

		[fsHideInInspector]
		public bool bFinish;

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
				goto IL_0064;
				IL_0064:
				num = 0;
				goto IL_0008;
				IL_0008:
				FP fP = default;
				CLIP_UniHurt cLIP_UniHurt = default;
				while (true)
				{
					CLIP_UniHurt cLIP_UniHurt2;
					FP fP2;
					switch (num)
					{
					case 0:
						cLIP_UniHurt2 = this;
						fP2 = value;
						if (TraceRt.On)
						{
							fP = fP2;
							cLIP_UniHurt = cLIP_UniHurt2;
							num = 1;
							continue;
						}
						goto IL_0094;
					case 1:
						cLIP_UniHurt2 = cLIP_UniHurt;
						fP2 = __TraceHelpers.W_FP((fP), (373089712));
						goto IL_0094;
					case 2:
						{
							cLIP_UniHurt._length = fP;
							return;
						}
						IL_0094:
						fP = fP2;
						cLIP_UniHurt = cLIP_UniHurt2;
						num = 2;
						continue;
					}
					break;
				}
				int num2 = 393408894;
				long serializedValue = value._serializedValue;
				TraceRt.E1((num2), ((int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)))));
				goto IL_0064;
			}
		}

		static CLIP_UniHurt()
		{
			CLIP_UniHurt.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 6;
			while (true)
			{
				switch (num)
				{
				case 7:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.battle_point_event.EStateTag>)(new UnmanagedFormatter<cfg.battle_point_event.EStateTag>()));
					return;
				case 0:
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.battle_point_event.EStateTag>())
					{
						num = 7;
						continue;
					}
					return;
				case 2:
					if (!MemoryPackFormatterProvider.IsRegistered<CLIP_UniHurt[]>())
					{
						num = 4;
						continue;
					}
					goto IL_00de;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<CLIP_UniHurt>())
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_UniHurt>)(new CLIP_UniHurtFormatter()));
					break;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<EHurtType>)(new UnmanagedFormatter<EHurtType>()));
					goto IL_007f;
				case 5:
					if (!MemoryPackFormatterProvider.IsRegistered<EHurtType>())
					{
						num = 3;
						continue;
					}
					goto IL_007f;
				case 4:
					{
						MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_UniHurt[]>)(new ArrayFormatter<CLIP_UniHurt>()));
						goto IL_00de;
					}
					IL_00de:
					num = 5;
					continue;
					IL_007f:
					num = 0;
					continue;
				}
				num = 2;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_UniHurt? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (10) : (10));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._uid, in value._length, in value.hurtType, in value.stateTag, in value.hurtPerfomBreakDelayFrames, in value.hurtAtkDelayFrames, in value.hurtMoveDelayFrames);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_UniHurt? value)
		{
			int num = 5;
			int id = default;
			FP fP2 = default;
			bool enable = default;
			int uid = default;
			FP fP = default;
			EHurtType eHurtType = default;
			cfg.battle_point_event.EStateTag eStateTag = default;
			int num2 = default;
			int num3 = default;
			int num4 = default;
			byte b = default;
			byte b2 = default;
			int num5 = default;
			while (true)
			{
				int num6;
				switch (num)
				{
				case 9:
					if (value == null)
					{
						goto IL_0623;
					}
					goto IL_0b95;
				case 66:
					id = value._id;
					fP2 = value._startTime;
					enable = value._enable;
					uid = value._uid;
					fP = value._length;
					eHurtType = value.hurtType;
					eStateTag = value.stateTag;
					num2 = value.hurtPerfomBreakDelayFrames;
					num3 = value.hurtAtkDelayFrames;
					num4 = value.hurtMoveDelayFrames;
					goto IL_065b;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.battle_point_event.EStateTag>(out eStateTag);
					if (b != 7)
					{
						num = 53;
						break;
					}
					goto IL_0339;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num4);
					_ = 10;
					goto IL_0339;
				case 7:
					if (4 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0b7d;
				case 24:
					value.hurtPerfomBreakDelayFrames = num2;
					goto IL_0995;
				case 35:
					if (2 <= b)
					{
						num = 45;
						break;
					}
					goto IL_0944;
				case 70:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 6;
						break;
					}
					goto IL_0339;
				case 18:
					if (8 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0995;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 5)
					{
						num = 8;
						break;
					}
					goto IL_0339;
				case 36:
					num6 = 10;
					goto IL_0caf;
				case 59:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 23;
						break;
					}
					goto IL_0339;
				case 38:
					if (9 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0582;
				case 73:
					if (3 <= b)
					{
						num = 1;
						break;
					}
					goto IL_07fd;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, int, FP, EHurtType, cfg.battle_point_event.EStateTag, int, int, int>(out id, out fP2, out enable, out uid, out fP, out eHurtType, out eStateTag, out num2, out num3, out id0);
					goto IL_0623;
				case 65:
					if (4 <= b)
					{
						num = 10;
						break;
					}
					goto IL_09ee;
				case 0:
					value._startTime = fP2;
					goto IL_08e4;
				case 69:
					if ((1) <= b)
					{
						num = 75;
						break;
					}
					goto IL_0492;
				case 12:
					value.hurtMoveDelayFrames = num4;
					return;
				case 15:
					value._id = id;
					goto IL_0486;
				case 2:
					value.hurtAtkDelayFrames = num3;
					goto IL_0582;
				case 39:
					if (10 <= b)
					{
						num = 61;
						break;
					}
					return;
				case 29:
					num = ((value != null) ? 66 : 42);
					break;
				case 67:
					if (7 <= b)
					{
						num = 41;
						break;
					}
					goto IL_0832;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 4)
					{
						num = 71;
						break;
					}
					goto IL_0339;
				case 26:
					if (7 <= b)
					{
						num = 74;
						break;
					}
					goto IL_04ba;
				case 47:
					value._uid = uid;
					goto IL_0b7d;
				case 46:
					num6 = 10;
					goto IL_0caf;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = (MemoryPackSerializer.release ? 36 : 46);
					}
					else
					{
						num = 49;
					}
					break;
				case 74:
					value.stateTag = eStateTag;
					goto IL_04ba;
				case 13:
					if (6 <= b)
					{
						num = 58;
						break;
					}
					goto IL_055d;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 8)
					{
						num = 19;
						break;
					}
					goto IL_0339;
				case 1:
					value._enable = enable;
					goto IL_07fd;
				case 49:
					value = null;
					return;
				case 58:
					value.hurtType = eHurtType;
					goto IL_055d;
				case 63:
					num = ((value == null) ? 43 : 51);
					break;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 30;
						break;
					}
					goto IL_0339;
				case 40:
					if (9 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0285;
				case 31:
					value = new CLIP_UniHurt();
					num = (MemoryPackSerializer.release ? 33 : 69);
					break;
				case 51:
					id = value._id;
					fP2 = value._startTime;
					enable = value._enable;
					uid = value._uid;
					fP = value._length;
					eHurtType = value.hurtType;
					eStateTag = value.stateTag;
					num2 = value.hurtPerfomBreakDelayFrames;
					num3 = value.hurtAtkDelayFrames;
					num4 = value.hurtMoveDelayFrames;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EHurtType>(out eHurtType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.battle_point_event.EStateTag>(out eStateTag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num4);
					goto IL_0b95;
				case 37:
					num = ((b > b2) ? 27 : 29);
					break;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EHurtType>(out eHurtType);
					if (b != 6)
					{
						num = 14;
						break;
					}
					goto IL_0339;
				case 62:
					b2 = (byte)num5;
					num = ((b == b2) ? 63 : 37);
					break;
				case 11:
					value._length = fP;
					goto IL_0950;
				case 75:
					value._id = id;
					goto IL_0492;
				case 72:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.battle_point_event.EStateTag>(out eStateTag);
					if (b != 7)
					{
						num = 50;
						break;
					}
					goto IL_0339;
				case 16:
					if (6 <= b)
					{
						num = 55;
						break;
					}
					goto IL_03f0;
				case 61:
					value.hurtMoveDelayFrames = num4;
					return;
				case 68:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 2)
					{
						num = 59;
						break;
					}
					goto IL_0339;
				case 52:
					value.hurtAtkDelayFrames = num3;
					goto IL_0285;
				case 21:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 12;
						break;
					}
					return;
				case 64:
					value.hurtPerfomBreakDelayFrames = num2;
					goto IL_0b61;
				case 33:
					if ((1) <= b)
					{
						num = 15;
						break;
					}
					goto IL_0486;
				case 27:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_UniHurt)), ((b2)), ((b)));
					return;
				case 4:
					if (2 <= b)
					{
						num = 0;
						break;
					}
					goto IL_08e4;
				case 56:
					value._enable = enable;
					goto IL_04e9;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 9)
					{
						num = 25;
						break;
					}
					goto IL_0339;
				case 32:
					if (8 <= b)
					{
						num = 64;
						break;
					}
					goto IL_0b61;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 9)
					{
						num = 28;
						break;
					}
					goto IL_0339;
				case 44:
					value._length = fP;
					goto IL_0c17;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 8)
					{
						num = 54;
						break;
					}
					goto IL_0339;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num4);
					if (b != 10)
					{
					}
					goto IL_0339;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EHurtType>(out eHurtType);
					if (b != 6)
					{
						num = 72;
						break;
					}
					goto IL_0339;
				case 41:
					value.stateTag = eStateTag;
					goto IL_0832;
				case 34:
					if (5 <= b)
					{
						num = 44;
						break;
					}
					goto IL_0c17;
				case 42:
					id = 0;
					fP2 = default;
					enable = (byte)(0) != 0;
					uid = 0;
					fP = default;
					eHurtType = (EHurtType)ExprUtility.Multiply((-1691519837), (0));
					eStateTag = (cfg.battle_point_event.EStateTag)(0);
					num2 = 0;
					num3 = 0;
					num4 = 0;
					goto IL_065b;
				case 45:
					value._startTime = fP2;
					goto IL_0944;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 48;
						break;
					}
					goto IL_0339;
				case 57:
					if (3 <= b)
					{
						num = 56;
						break;
					}
					goto IL_04e9;
				case 20:
					value._id = id;
					value._startTime = fP2;
					value._enable = enable;
					value._uid = uid;
					value._length = fP;
					value.hurtType = eHurtType;
					value.stateTag = eStateTag;
					value.hurtPerfomBreakDelayFrames = num2;
					value.hurtAtkDelayFrames = num3;
					value.hurtMoveDelayFrames = num4;
					return;
				case 10:
					value._uid = uid;
					goto IL_09ee;
				case 17:
					if (5 <= b)
					{
						num = 11;
						break;
					}
					goto IL_0950;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 2)
					{
						num = 22;
						break;
					}
					goto IL_0339;
				case 55:
					value.hurtType = eHurtType;
					goto IL_03f0;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 68;
						break;
					}
					goto IL_0339;
				case 71:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
						if (b != 5)
						{
							num = 3;
							break;
						}
						goto IL_0339;
					}
					IL_0832:
					num = 32;
					break;
					IL_0995:
					num = 40;
					break;
					IL_0486:
					num = 35;
					break;
					IL_0c17:
					num = 16;
					break;
					IL_0623:
					num = 31;
					break;
					IL_04e9:
					num = 7;
					break;
					IL_0492:
					num = 4;
					break;
					IL_0b61:
					num = 38;
					break;
					IL_08e4:
					num = 57;
					break;
					IL_0b7d:
					num = 34;
					break;
					IL_03f0:
					num = 67;
					break;
					IL_09ee:
					num = 17;
					break;
					IL_0950:
					num = 13;
					break;
					IL_07fd:
					num = 65;
					break;
					IL_0582:
					num = 21;
					break;
					IL_0285:
					num = 39;
					break;
					IL_0339:
					num = 9;
					break;
					IL_0caf:
					num5 = num6;
					num = 62;
					break;
					IL_055d:
					num = 26;
					break;
					IL_065b:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 60 : 70);
						break;
					}
					goto IL_0339;
					IL_04ba:
					num = 18;
					break;
					IL_0b95:
					num = 20;
					break;
					IL_0944:
					num = 73;
					break;
				}
			}
		}
	}
}
