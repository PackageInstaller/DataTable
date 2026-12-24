namespace VGame.UniScript.Impl
{
	[Name("僵持触发范围", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("僵持触发范围", "")]
	[Attachable(new System.Type[]
	{
		typeof(ActorActionTrack),
		typeof(ActorColliderTrack)
	})]
	[Game.Base.UniScript.CanvasCore.Design.Category("表演")]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_AgainstRange : EventClip, IMemoryPackable<CLIP_AgainstRange>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CLIP_AgainstRangeFormatter : MemoryPackFormatter<CLIP_AgainstRange>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_AgainstRange value)
			{
				CLIP_AgainstRange.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_AgainstRange value)
			{
				CLIP_AgainstRange.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("_length")]
		[MemoryPackOrder(0)]
		[MemoryPackInclude]
		private new FP _length = (FP)(1908845755);

		[fsSerializeAs("range")]
		[MemoryPackOrder(1)]
		public FP range;

		[fsSerializeAs("param")]
		[MemoryPackOrder(2)]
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
				return _length;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_003b;
				IL_003b:
				num = 3;
				goto IL_0008;
				IL_0008:
				CLIP_AgainstRange cLIP_AgainstRange = default;
				FP fP = default;
				while (true)
				{
					CLIP_AgainstRange cLIP_AgainstRange2;
					FP fP2;
					switch (num)
					{
					case 2:
						cLIP_AgainstRange2 = cLIP_AgainstRange;
						fP2 = __TraceHelpers.W_FP((fP), (152768383));
						goto IL_0082;
					case 3:
						cLIP_AgainstRange2 = this;
						fP2 = value;
						if (TraceRt.On)
						{
							fP = fP2;
							cLIP_AgainstRange = cLIP_AgainstRange2;
							num = 2;
							continue;
						}
						goto IL_0082;
					case 1:
						{
							cLIP_AgainstRange._length = fP;
							return;
						}
						IL_0082:
						fP = fP2;
						cLIP_AgainstRange = cLIP_AgainstRange2;
						num = 1;
						continue;
					}
					break;
				}
				int num2 = 467109635;
				long serializedValue = value._serializedValue;
				TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
				goto IL_003b;
			}
		}

		static CLIP_AgainstRange()
		{
			CLIP_AgainstRange.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2321_default;
			__obf_state_2321_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_AgainstRange>())
				{
					goto __obf_state_2321_0;
				}
				goto IL_003d;
			__obf_state_2321_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_AgainstRange>)(new CLIP_AgainstRangeFormatter()));
				goto IL_003d;
			__obf_state_2321_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_AgainstRange[]>)(new ArrayFormatter<CLIP_AgainstRange>()));
				return;
			__obf_state_2321_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<CLIP_AgainstRange[]>())
					{
						goto __obf_state_2321_1;
					}
					return;
				}
			IL_003d:
				goto __obf_state_2321_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_AgainstRange? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (10) : (10));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value.Once);
			writer.WriteString(value.fireEventName);
			writer.WriteString(value.Name);
			writer.WriteUnmanaged(in value._uid, in value._length, in value.range);
			writer.WritePackable(in value.subSkill);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_AgainstRange? value)
		{
			int num = 71;
			byte b = default;
			int num3 = default;
			byte b2 = default;
			CSubSkill cSubSkill = default;
			bool once = default;
			FP fP = default;
			int id = default;
			FP fP2 = default;
			FP fP3 = default;
			bool enable = default;
			int uid = default;
			string text = default;
			string text2 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 45:
					b = (byte)num3;
					num = ((b2 == b) ? 12 : 24);
					break;
				case 73:
					if (value == null)
					{
						goto IL_0536;
					}
					goto IL_0a01;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref cSubSkill);
					if (b2 != 10)
					{
					}
					goto IL_05fc;
				case 29:
					if (9 <= b2)
					{
						num = 9;
						break;
					}
					goto IL_06df;
				case 56:
					num2 = ExprUtility.Add((-201418147), (201418157));
					goto IL_0cbe;
				case 47:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 6)
					{
						num = 35;
						break;
					}
					goto IL_05fc;
				case 34:
					value.Once = once;
					goto IL_0971;
				case 4:
					num = ((value == null) ? 60 : 11);
					break;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b2 != 2)
					{
						num = 5;
						break;
					}
					goto IL_05fc;
				case 50:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 5)
					{
						num = 47;
						break;
					}
					goto IL_05fc;
				case 25:
					if (4 <= b2)
					{
						num = 34;
						break;
					}
					goto IL_0971;
				case 58:
					value._id = id;
					goto IL_09b5;
				case 36:
					value = null;
					return;
				case 44:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 5)
					{
						num = 21;
						break;
					}
					goto IL_05fc;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b2 != 8)
					{
						num = 74;
						break;
					}
					goto IL_05fc;
				case 12:
					num = ((value == null) ? 48 : 19);
					break;
				case 61:
					if (7 <= b2)
					{
						num = 67;
						break;
					}
					goto IL_03be;
				case 20:
					if (3 <= b2)
					{
						num = 42;
						break;
					}
					goto IL_0586;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out once);
					if (b2 != 4)
					{
						num = 50;
						break;
					}
					goto IL_05fc;
				case 59:
					if (2 <= b2)
					{
						num = 31;
						break;
					}
					goto IL_01b6;
				case 54:
					if (ExprUtility.Add((-201418147), (201418157)) <= b2)
					{
						num = 70;
						break;
					}
					return;
				case 27:
					value.range = fP3;
					goto IL_0830;
				case 72:
					value.Once = once;
					goto IL_05e2;
				case 24:
					num = ((b2 <= b) ? 4 : 30);
					break;
				case 66:
					if (8 <= b2)
					{
						num = 17;
						break;
					}
					goto IL_0b97;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b2))
					{
						num = ((!MemoryPackSerializer.release) ? 56 : 43);
					}
					else
					{
						num = 36;
					}
					break;
				case 40:
					value._enable = enable;
					goto IL_0848;
				case 75:
					if (7 <= b2)
					{
						num = 53;
						break;
					}
					goto IL_048d;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b2 != 7)
					{
						num = 33;
						break;
					}
					goto IL_05fc;
				case 17:
					value._length = fP2;
					goto IL_0b97;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b2 != 7)
					{
						num = 55;
						break;
					}
					goto IL_05fc;
				case 43:
					num2 = ExprUtility.Add((-201418147), (201418157));
					goto IL_0cbe;
				case 10:
					if ((1) <= b2)
					{
						num = 14;
						break;
					}
					goto IL_0184;
				case 49:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value.Once = once;
					value.fireEventName = text;
					value.Name = text2;
					value._uid = uid;
					value._length = fP2;
					value.range = fP3;
					value.subSkill = cSubSkill;
					return;
				case 52:
					value.subSkill = cSubSkill;
					return;
				case 63:
					if (5 <= b2)
					{
						num = 65;
						break;
					}
					goto IL_0877;
				case 51:
					if (6 <= b2)
					{
						num = 7;
						break;
					}
					goto IL_0464;
				case 15:
					if (9 <= b2)
					{
						num = 27;
						break;
					}
					goto IL_0830;
				case 69:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP3);
					if (b2 != 9)
					{
						num = 16;
						break;
					}
					goto IL_05fc;
				case 13:
					value._length = fP2;
					goto IL_030d;
				case 7:
					value.Name = text2;
					goto IL_0464;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref cSubSkill);
					ExprUtility.Add((-201418147), (201418157));
					goto IL_05fc;
				case 21:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 6)
					{
						num = 39;
						break;
					}
					goto IL_05fc;
				case 23:
					if (8 <= b2)
					{
						num = 13;
						break;
					}
					goto IL_030d;
				case 1:
					value._startTime = fP;
					goto IL_021d;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b2 != 3)
					{
						num = 62;
						break;
					}
					goto IL_05fc;
				case 19:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					once = value.Once;
					text = value.fireEventName;
					text2 = value.Name;
					uid = value._uid;
					fP2 = value._length;
					fP3 = value.range;
					cSubSkill = value.subSkill;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out once);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref cSubSkill);
					goto IL_0a01;
				case 28:
					if (ExprUtility.Add((-201418147), (201418157)) <= b2)
					{
						num = 52;
						break;
					}
					return;
				case 62:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out once);
					if (b2 != 4)
					{
						num = 44;
						break;
					}
					goto IL_05fc;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b2 != 2)
					{
						num = 57;
						break;
					}
					goto IL_05fc;
				case 31:
					value._startTime = fP;
					goto IL_01b6;
				case 8:
					if ((1) <= b2)
					{
						num = 58;
						break;
					}
					goto IL_09b5;
				case 60:
					id = 0;
					fP = default;
					enable = (byte)(0) != 0;
					once = (byte)(0) != 0;
					text = null;
					text2 = null;
					uid = 0;
					fP2 = default;
					fP3 = default;
					cSubSkill = null;
					goto IL_0c60;
				case 46:
					value.Name = text2;
					goto IL_06f7;
				case 68:
					if (4 <= b2)
					{
						num = 72;
						break;
					}
					goto IL_05e2;
				case 37:
					value = new CLIP_AgainstRange();
					num = (MemoryPackSerializer.release ? 10 : 8);
					break;
				case 32:
					if (2 <= b2)
					{
						num = 1;
						break;
					}
					goto IL_021d;
				case 53:
					value._uid = uid;
					goto IL_048d;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b2 != (1))
					{
						num = 3;
						break;
					}
					goto IL_05fc;
				case 74:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP3);
					if (b2 != 9)
					{
						num = 41;
						break;
					}
					goto IL_05fc;
				case 11:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					once = value.Once;
					text = value.fireEventName;
					text2 = value.Name;
					uid = value._uid;
					fP2 = value._length;
					fP3 = value.range;
					cSubSkill = value.subSkill;
					goto IL_0c60;
				case 38:
					value.fireEventName = text;
					goto IL_0ac3;
				case 65:
					value.fireEventName = text;
					goto IL_0877;
				case 64:
					if (5 <= b2)
					{
						num = 38;
						break;
					}
					goto IL_0ac3;
				case 22:
					if (6 <= b2)
					{
						num = 46;
						break;
					}
					goto IL_06f7;
				case 9:
					value.range = fP3;
					goto IL_06df;
				case 67:
					value._uid = uid;
					goto IL_03be;
				case 57:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b2 != 3)
					{
						num = 0;
						break;
					}
					goto IL_05fc;
				case 18:
					if (3 <= b2)
					{
						num = 40;
						break;
					}
					goto IL_0848;
				case 14:
					value._id = id;
					goto IL_0184;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b2 != 8)
					{
						num = 69;
						break;
					}
					goto IL_05fc;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, bool>(out id, out fP, out enable, out once);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, FP>(out uid, out fP2, out fP3);
					cSubSkill = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<CSubSkill>();
					goto IL_0536;
				case 70:
					value.subSkill = cSubSkill;
					return;
				case 42:
					value._enable = enable;
					goto IL_0586;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b2 != (1))
					{
						num = 6;
						break;
					}
					goto IL_05fc;
				case 30:
					{
						MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_AgainstRange)), ((b)), ((b2)));
						return;
					}
					IL_05e2:
					num = 64;
					break;
					IL_0830:
					num = 54;
					break;
					IL_0ac3:
					num = 51;
					break;
					IL_0a01:
					num = 49;
					break;
					IL_01b6:
					num = 18;
					break;
					IL_06f7:
					num = 61;
					break;
					IL_0c60:
					if (b2 != 0)
					{
						num = (MemoryPackSerializer.release ? 2 : 26);
						break;
					}
					goto IL_05fc;
					IL_0971:
					num = 63;
					break;
					IL_0586:
					num = 68;
					break;
					IL_0536:
					num = 37;
					break;
					IL_03be:
					num = 66;
					break;
					IL_021d:
					num = 20;
					break;
					IL_0cbe:
					num3 = num2;
					num = 45;
					break;
					IL_030d:
					num = 29;
					break;
					IL_0464:
					num = 75;
					break;
					IL_0877:
					num = 22;
					break;
					IL_0184:
					num = 59;
					break;
					IL_09b5:
					num = 32;
					break;
					IL_048d:
					num = 23;
					break;
					IL_0848:
					num = 25;
					break;
					IL_06df:
					num = 28;
					break;
					IL_05fc:
					num = 73;
					break;
					IL_0b97:
					num = 15;
					break;
				}
			}
		}
	}
}
