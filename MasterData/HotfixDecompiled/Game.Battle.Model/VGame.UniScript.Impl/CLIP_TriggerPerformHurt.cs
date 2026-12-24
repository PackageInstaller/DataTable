namespace VGame.UniScript.Impl
{
	[Name("触发对方表演受击", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("触发对方表演受击", "")]
	[Attachable(new System.Type[]
	{
		typeof(ActorActionTrack),
		typeof(ActorColliderTrack)
	})]
	[Game.Base.UniScript.CanvasCore.Design.Category("表演")]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_TriggerPerformHurt : EventClip, IMemoryPackable<CLIP_TriggerPerformHurt>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CLIP_TriggerPerformHurtFormatter : MemoryPackFormatter<CLIP_TriggerPerformHurt>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_TriggerPerformHurt value)
			{
				CLIP_TriggerPerformHurt.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_TriggerPerformHurt value)
			{
				CLIP_TriggerPerformHurt.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("param")]
		[MemoryPackOrder(1)]
		public CSubSkill subSkill = new CSubSkill();

		[NonSerialized]
		public new bool Triggered;

		[NonSerialized]
		public bool bStart;

		[fsHideInInspector]
		public CSubSkill oldSkill;

		public override FP length
		{
			get
			{
				return (EngineTime.fixedDeltaTime_Orignal) * ((FP)(2));
			}
			set
			{
			}
		}

		static CLIP_TriggerPerformHurt()
		{
			CLIP_TriggerPerformHurt.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2366_default;
			__obf_state_2366_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_TriggerPerformHurt>)(new CLIP_TriggerPerformHurtFormatter()));
				goto IL_001e;
			__obf_state_2366_1:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_TriggerPerformHurt[]>())
				{
					goto __obf_state_2366_2;
				}
				return;
			__obf_state_2366_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_TriggerPerformHurt>())
				{
					goto __obf_state_2366_0;
				}
				goto IL_001e;
			__obf_state_2366_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_TriggerPerformHurt[]>)(new ArrayFormatter<CLIP_TriggerPerformHurt>()));
					return;
				}
			IL_001e:
				goto __obf_state_2366_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_TriggerPerformHurt? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 9 : 9);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value.Once);
			writer.WriteString(value.fireEventName);
			writer.WriteUnmanaged(in value._length);
			writer.WriteString(value.Name);
			writer.WriteUnmanaged(in value._uid);
			writer.WritePackable(in value.subSkill);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_TriggerPerformHurt? value)
		{
			int num = 9;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			FP fP = default;
			int id = default;
			CSubSkill cSubSkill = default;
			bool once = default;
			int uid = default;
			FP fP2 = default;
			bool enable = default;
			string text2 = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 42:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 5)
					{
						num = 16;
						break;
					}
					goto IL_09d1;
				case 58:
					b2 = (byte)num2;
					num = ((b != b2) ? 12 : 60);
					break;
				case 20:
					value._length = fP;
					goto IL_034f;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 41;
						break;
					}
					goto IL_09d1;
				case 15:
					value.subSkill = cSubSkill;
					return;
				case 5:
					value.Name = text;
					goto IL_0851;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out once);
					if (b != 4)
					{
						num = 47;
						break;
					}
					goto IL_09d1;
				case 67:
					if (4 <= b)
					{
						num = 17;
						break;
					}
					goto IL_05d2;
				case 4:
					if (9 <= b)
					{
						num = 26;
						break;
					}
					return;
				case 13:
					value._uid = uid;
					goto IL_015d;
				case 8:
					if (6 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0329;
				case 50:
					if ((1) <= b)
					{
						num = 56;
						break;
					}
					goto IL_048d;
				case 59:
					value.Once = once;
					goto IL_0b43;
				case 64:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 24;
						break;
					}
					goto IL_09d1;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 2)
					{
						num = 40;
						break;
					}
					goto IL_09d1;
				case 3:
					if (5 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0845;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 8)
					{
						num = 44;
						break;
					}
					goto IL_09d1;
				case 33:
					if (7 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0851;
				case 57:
					value._id = id;
					goto IL_02f9;
				case 32:
					if (3 <= b)
					{
						num = 11;
						break;
					}
					goto IL_0a02;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 2)
					{
						num = 61;
						break;
					}
					goto IL_09d1;
				case 49:
					id = ExprUtility.Multiply((-1691519837), (0));
					fP2 = default;
					enable = (byte)(0) != 0;
					once = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					text2 = null;
					fP = default;
					text = null;
					uid = 0;
					cSubSkill = null;
					goto IL_0273;
				case 34:
					if (6 <= b)
					{
						num = 20;
						break;
					}
					goto IL_034f;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 6)
					{
						num = 64;
						break;
					}
					goto IL_09d1;
				case 62:
					value = new CLIP_TriggerPerformHurt();
					num = ((!MemoryPackSerializer.release) ? 50 : 7);
					break;
				case 2:
					value.fireEventName = text2;
					goto IL_0845;
				case 60:
					num = ((value != null) ? 23 : 48);
					break;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 6)
					{
						num = 1;
						break;
					}
					goto IL_09d1;
				case 19:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_TriggerPerformHurt)), ((b2)), ((b)));
					return;
				case 21:
					id = value._id;
					fP2 = value._startTime;
					enable = value._enable;
					once = value.Once;
					text2 = value.fireEventName;
					fP = value._length;
					text = value.Name;
					uid = value._uid;
					cSubSkill = value.subSkill;
					goto IL_0273;
				case 43:
					num = ((value == null) ? 49 : 21);
					break;
				case 26:
					value.subSkill = cSubSkill;
					return;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref cSubSkill);
					if (b != 9)
					{
					}
					goto IL_09d1;
				case 27:
					value._uid = uid;
					goto IL_0499;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 10;
						break;
					}
					goto IL_09d1;
				case 23:
					id = value._id;
					fP2 = value._startTime;
					enable = value._enable;
					once = value.Once;
					text2 = value.fireEventName;
					fP = value._length;
					text = value.Name;
					uid = value._uid;
					cSubSkill = value.subSkill;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out once);
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref cSubSkill);
					goto IL_0251;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref cSubSkill);
					_ = 9;
					goto IL_09d1;
				case 7:
					if ((1) <= b)
					{
						num = 57;
						break;
					}
					goto IL_02f9;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 8)
					{
						num = 28;
						break;
					}
					goto IL_09d1;
				case 61:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 22;
						break;
					}
					goto IL_09d1;
				case 56:
					value._id = id;
					goto IL_048d;
				case 31:
					if (4 <= b)
					{
						num = 59;
						break;
					}
					goto IL_0b43;
				case 63:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 46;
						break;
					}
					goto IL_09d1;
				case 11:
					value._enable = enable;
					goto IL_0a02;
				case 18:
					value.Name = text;
					goto IL_09a9;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = ((!MemoryPackSerializer.release) ? 9 : 9);
						num = 58;
					}
					else
					{
						num = 53;
					}
					break;
				case 30:
					if (8 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0499;
				case 25:
					if (2 <= b)
					{
						num = 66;
						break;
					}
					goto IL_0b5b;
				case 54:
					if (3 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0915;
				case 65:
					value.fireEventName = text2;
					goto IL_09c5;
				case 53:
					value = null;
					return;
				case 35:
					if (2 <= b)
					{
						num = 6;
						break;
					}
					goto IL_08ba;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, bool>(out id, out fP2, out enable, out once);
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					cSubSkill = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<CSubSkill>();
					goto IL_07db;
				case 12:
					num = ((b <= b2) ? 43 : 19);
					break;
				case 37:
					if (9 <= b)
					{
						num = 15;
						break;
					}
					return;
				case 6:
					value._startTime = fP2;
					goto IL_08ba;
				case 55:
					if (7 <= b)
					{
						num = 18;
						break;
					}
					goto IL_09a9;
				case 36:
					value._id = id;
					value._startTime = fP2;
					value._enable = enable;
					value.Once = once;
					value.fireEventName = text2;
					value._length = fP;
					value.Name = text;
					value._uid = uid;
					value.subSkill = cSubSkill;
					return;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out once);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 42;
						break;
					}
					goto IL_09d1;
				case 47:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 5)
					{
						num = 52;
						break;
					}
					goto IL_09d1;
				case 1:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 45;
						break;
					}
					goto IL_09d1;
				case 66:
					value._startTime = fP2;
					goto IL_0b5b;
				case 51:
					if (8 <= b)
					{
						num = 13;
						break;
					}
					goto IL_015d;
				case 14:
					if (5 <= b)
					{
						num = 65;
						break;
					}
					goto IL_09c5;
				case 38:
					value._length = fP;
					goto IL_0329;
				case 17:
					value.Once = once;
					goto IL_05d2;
				case 39:
					if (value != null)
					{
						goto IL_0251;
					}
					goto IL_07db;
				case 29:
					{
						value._enable = enable;
						goto IL_0915;
					}
					IL_0273:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 63 : 0);
						break;
					}
					goto IL_09d1;
					IL_034f:
					num = 33;
					break;
					IL_05d2:
					num = 3;
					break;
					IL_0a02:
					num = 31;
					break;
					IL_07db:
					num = 62;
					break;
					IL_08ba:
					num = 32;
					break;
					IL_09c5:
					num = 8;
					break;
					IL_02f9:
					num = 25;
					break;
					IL_0915:
					num = 67;
					break;
					IL_0b5b:
					num = 54;
					break;
					IL_0851:
					num = 30;
					break;
					IL_0845:
					num = 34;
					break;
					IL_09a9:
					num = 51;
					break;
					IL_0251:
					num = 36;
					break;
					IL_0b43:
					num = 14;
					break;
					IL_0499:
					num = 37;
					break;
					IL_09d1:
					num = 39;
					break;
					IL_048d:
					num = 35;
					break;
					IL_0329:
					num = 55;
					break;
					IL_015d:
					num = 4;
					break;
				}
			}
		}
	}
}
