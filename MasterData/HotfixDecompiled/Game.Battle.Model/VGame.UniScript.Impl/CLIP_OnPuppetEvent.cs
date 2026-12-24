namespace VGame.UniScript.Impl
{
	[Name("监听傀儡事件", 0)]
	[Attachable(new System.Type[] { typeof(ActorActionTrack) })]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_OnPuppetEvent : EventClip, IMemoryPackable<CLIP_OnPuppetEvent>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CLIP_OnPuppetEventFormatter : MemoryPackFormatter<CLIP_OnPuppetEvent>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_OnPuppetEvent value)
			{
				CLIP_OnPuppetEvent.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_OnPuppetEvent value)
			{
				CLIP_OnPuppetEvent.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("b")]
		[MemoryPackOrder(0)]
		public bool bAny = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[fsSerializeAs("k")]
		[MemoryPackOrder(1)]
		public string pupetKey = "Def";

		[fsSerializeAs("es")]
		[MemoryPackOrder(2)]
		public string eventStr;

		public override string info => ZString.Concat((string)("傀儡事件: "), (string)(eventStr));

		static CLIP_OnPuppetEvent()
		{
			CLIP_OnPuppetEvent.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2352_default;
			__obf_state_2352_2:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_OnPuppetEvent[]>())
				{
					goto __obf_state_2352_3;
				}
				return;
			__obf_state_2352_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_OnPuppetEvent>)(new CLIP_OnPuppetEventFormatter()));
				goto IL_003c;
			__obf_state_2352_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_OnPuppetEvent[]>)(new ArrayFormatter<CLIP_OnPuppetEvent>()));
				return;
			__obf_state_2352_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<CLIP_OnPuppetEvent>())
					{
						goto __obf_state_2352_1;
					}
					goto IL_003c;
				}
			IL_003c:
				goto __obf_state_2352_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_OnPuppetEvent? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Multiply((-1698596379), (-1555418321)) : (11));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value.Once);
			writer.WriteString(value.fireEventName);
			writer.WriteUnmanaged(in value._length);
			writer.WriteString(value.Name);
			writer.WriteUnmanaged(in value._uid, in value.bAny);
			writer.WriteString(value.pupetKey);
			writer.WriteString(value.eventStr);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_OnPuppetEvent? value)
		{
			int num = 11;
			byte b = default;
			int id = default;
			FP fP = default;
			bool enable = default;
			bool once = default;
			string text2 = default;
			FP fP2 = default;
			string text3 = default;
			int uid = default;
			bool flag = default;
			string text = default;
			string text4 = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 25:
					if (4 <= b)
					{
						num = 38;
						break;
					}
					goto IL_08af;
				case 62:
					value.fireEventName = text2;
					goto IL_0d62;
				case 76:
					if (6 <= b)
					{
						num = 48;
						break;
					}
					goto IL_099c;
				case 58:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 56;
						break;
					}
					goto IL_0a8f;
				case 15:
					value.Name = text3;
					goto IL_0ad7;
				case 16:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					once = value.Once;
					text2 = value.fireEventName;
					fP2 = value._length;
					text3 = value.Name;
					uid = value._uid;
					flag = value.bAny;
					text = value.pupetKey;
					text4 = value.eventStr;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out once);
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text4 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_0dc2;
				case 24:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value.Once = once;
					value.fireEventName = text2;
					value._length = fP2;
					value.Name = text3;
					value._uid = uid;
					value.bAny = flag;
					value.pupetKey = text;
					value.eventStr = text4;
					return;
				case 39:
					id = ExprUtility.Multiply((-1691519837), (0));
					fP = default;
					enable = (byte)(0) != 0;
					once = (byte)(0) != 0;
					text2 = null;
					fP2 = default;
					text3 = null;
					uid = 0;
					flag = (byte)(0) != 0;
					text = null;
					text4 = null;
					goto IL_04b9;
				case 54:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 5)
					{
						num = 27;
						break;
					}
					goto IL_0a0b;
				case 3:
					value.Name = text3;
					goto IL_051a;
				case 78:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					once = value.Once;
					text2 = value.fireEventName;
					fP2 = value._length;
					text3 = value.Name;
					uid = value._uid;
					flag = value.bAny;
					text = value.pupetKey;
					text4 = value.eventStr;
					goto IL_04b9;
				case 44:
					value._enable = enable;
					goto IL_0a63;
				case 45:
					if (3 <= b)
					{
						num = 80;
						break;
					}
					goto IL_0aa7;
				case 26:
					value._uid = uid;
					goto IL_08a3;
				case 66:
					value = new CLIP_OnPuppetEvent();
					num = (MemoryPackSerializer.release ? 74 : 58);
					break;
				case 36:
					if (3 <= b)
					{
						num = 44;
						break;
					}
					goto IL_0a63;
				case 0:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_OnPuppetEvent)), ((b2)), ((b)));
					return;
				case 23:
					value._length = fP2;
					goto IL_0d98;
				case 70:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 8)
					{
						num = 69;
						break;
					}
					goto IL_0a0b;
				case 64:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, bool>(out id, out fP, out enable, out once);
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, bool>(out uid, out flag);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text4 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_04a1;
				case 71:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 6)
					{
						num = 59;
						break;
					}
					goto IL_0a0b;
				case 12:
					num3 = 11;
					goto IL_0df7;
				case 47:
					if (6 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0d98;
				case 81:
					if (8 <= b)
					{
						num = 60;
						break;
					}
					goto IL_0793;
				case 41:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 34;
						break;
					}
					goto IL_0a0b;
				case 21:
					if (7 <= b)
					{
						num = 15;
						break;
					}
					goto IL_0ad7;
				case 49:
					value._startTime = fP;
					goto IL_0807;
				case 60:
					value._uid = uid;
					goto IL_0793;
				case 59:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 70;
						break;
					}
					goto IL_0a0b;
				case 8:
					if (9 <= b)
					{
						num = 75;
						break;
					}
					goto IL_0d7a;
				case 17:
					if (10 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0beb;
				case 75:
					value.bAny = flag;
					goto IL_0d7a;
				case 7:
					if (10 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0787;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 6)
					{
						num = 10;
						break;
					}
					goto IL_0a0b;
				case 32:
					if (7 <= b)
					{
						num = 3;
						break;
					}
					goto IL_051a;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = ((!MemoryPackSerializer.release) ? 1 : 12);
					}
					else
					{
						num = 37;
					}
					break;
				case 38:
					value.Once = once;
					goto IL_08af;
				case 10:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 4;
						break;
					}
					goto IL_0a0b;
				case 37:
					value = null;
					return;
				case 80:
					value._enable = enable;
					goto IL_0aa7;
				case 28:
					value.eventStr = text4;
					return;
				case 68:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out once);
					if (b != 4)
					{
						num = 54;
						break;
					}
					goto IL_0a0b;
				case 69:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 9)
					{
						num = 41;
						break;
					}
					goto IL_0a0b;
				case 51:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 5)
					{
						num = 71;
						break;
					}
					goto IL_0a0b;
				case 56:
					value._id = id;
					goto IL_0a8f;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 68;
						break;
					}
					goto IL_0a0b;
				case 73:
					value.eventStr = text4;
					return;
				case 5:
					value._id = id;
					goto IL_0abf;
				case 77:
					if (4 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0625;
				case 9:
					num = ((value != null) ? 78 : 39);
					break;
				case 34:
					text4 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					_ = 11;
					goto IL_0a0b;
				case 63:
					if (5 <= b)
					{
						num = 62;
						break;
					}
					goto IL_0d62;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 9)
					{
						num = 13;
						break;
					}
					goto IL_0a0b;
				case 52:
					if (11 <= b)
					{
						num = 28;
						break;
					}
					return;
				case 67:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 31;
						break;
					}
					goto IL_0a0b;
				case 61:
					value.fireEventName = text2;
					goto IL_04f2;
				case 74:
					if ((1) <= b)
					{
						num = 5;
						break;
					}
					goto IL_0abf;
				case 43:
					if (9 <= b)
					{
						num = 46;
						break;
					}
					goto IL_0c5c;
				case 79:
					if (2 <= b)
					{
						num = 49;
						break;
					}
					goto IL_0807;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out once);
					if (b != 4)
					{
						num = 51;
						break;
					}
					goto IL_0a0b;
				case 46:
					value.bAny = flag;
					goto IL_0c5c;
				case 48:
					value._length = fP2;
					goto IL_099c;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 22;
						break;
					}
					goto IL_0a0b;
				case 55:
					num = ((value == null) ? 64 : 16);
					break;
				case 30:
					value.Once = once;
					goto IL_0625;
				case 18:
					num = ((b > b2) ? 0 : 9);
					break;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 8)
					{
						num = 29;
						break;
					}
					goto IL_0a0b;
				case 2:
					value.pupetKey = text;
					goto IL_0787;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 65;
						break;
					}
					goto IL_0a0b;
				case 35:
					if (2 <= b)
					{
						num = 19;
						break;
					}
					goto IL_01ba;
				case 42:
					if (11 <= b)
					{
						num = 73;
						break;
					}
					return;
				case 53:
					if (8 <= b)
					{
						num = 26;
						break;
					}
					goto IL_08a3;
				case 33:
					text4 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 11)
					{
					}
					goto IL_0a0b;
				case 19:
					value._startTime = fP;
					goto IL_01ba;
				case 57:
					if (value == null)
					{
						goto IL_04a1;
					}
					goto IL_0dc2;
				case 13:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 33;
						break;
					}
					goto IL_0a0b;
				case 1:
					num3 = ExprUtility.Multiply((-1698596379), (-1555418321));
					goto IL_0df7;
				case 72:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 40;
						break;
					}
					goto IL_0a0b;
				case 6:
					b2 = (byte)num2;
					num = ((b != b2) ? 18 : 55);
					break;
				case 20:
					value.pupetKey = text;
					goto IL_0beb;
				case 50:
					if (5 <= b)
					{
						num = 61;
						break;
					}
					goto IL_04f2;
				case 65:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
						if (b != 3)
						{
							num = 14;
							break;
						}
						goto IL_0a0b;
					}
					IL_0a0b:
					num = 57;
					break;
					IL_0793:
					num = 8;
					break;
					IL_0dc2:
					num = 24;
					break;
					IL_01ba:
					num = 36;
					break;
					IL_0df7:
					num2 = num3;
					num = 6;
					break;
					IL_04a1:
					num = 66;
					break;
					IL_0ad7:
					num = 81;
					break;
					IL_0d98:
					num = 21;
					break;
					IL_0c5c:
					num = 7;
					break;
					IL_04f2:
					num = 47;
					break;
					IL_0a8f:
					num = 79;
					break;
					IL_08a3:
					num = 43;
					break;
					IL_0625:
					num = 50;
					break;
					IL_0abf:
					num = 35;
					break;
					IL_0aa7:
					num = 77;
					break;
					IL_0a63:
					num = 25;
					break;
					IL_051a:
					num = 53;
					break;
					IL_08af:
					num = 63;
					break;
					IL_04b9:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 67 : 72);
						break;
					}
					goto IL_0a0b;
					IL_0787:
					num = 42;
					break;
					IL_099c:
					num = 32;
					break;
					IL_0beb:
					num = 52;
					break;
					IL_0d7a:
					num = 17;
					break;
					IL_0d62:
					num = 76;
					break;
					IL_0807:
					num = 45;
					break;
				}
			}
		}
	}
}
