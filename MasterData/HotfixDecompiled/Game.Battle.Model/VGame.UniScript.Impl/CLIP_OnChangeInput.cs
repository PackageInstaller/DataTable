namespace VGame.UniScript.Impl
{
	[Name("换人攻击输入", 0)]
	[Attachable(new System.Type[] { typeof(ActorActionTrack) })]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_OnChangeInput : EventClip, IMemoryPackable<CLIP_OnChangeInput>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CLIP_OnChangeInputFormatter : MemoryPackFormatter<CLIP_OnChangeInput>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_OnChangeInput value)
			{
				CLIP_OnChangeInput.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_OnChangeInput value)
			{
				CLIP_OnChangeInput.Deserialize(ref reader, ref value);
			}
		}

		public bool bAdd;

		public bool bTriggered;

		public override string info => "Change Atk Input";

		public override bool isValid => (byte)(1) != 0;

		static CLIP_OnChangeInput()
		{
			CLIP_OnChangeInput.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2346_default;
			__obf_state_2346_1:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_OnChangeInput[]>())
				{
					goto __obf_state_2346_2;
				}
				return;
			__obf_state_2346_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_OnChangeInput>())
				{
					goto __obf_state_2346_3;
				}
				goto IL_005b;
			__obf_state_2346_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_OnChangeInput>)(new CLIP_OnChangeInputFormatter()));
				goto IL_005b;
			__obf_state_2346_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_OnChangeInput[]>)(new ArrayFormatter<CLIP_OnChangeInput>()));
					return;
				}
			IL_005b:
				goto __obf_state_2346_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_OnChangeInput? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 8 : 8);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value.Once);
			writer.WriteString(value.fireEventName);
			writer.WriteUnmanaged(in value._length);
			writer.WriteString(value.Name);
			writer.WriteUnmanaged(in value._uid);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_OnChangeInput? value)
		{
			int num = 15;
			bool enable = default;
			byte b2 = default;
			int id = default;
			FP fP = default;
			bool once = default;
			FP fP2 = default;
			int uid = default;
			int num2 = default;
			string text2 = default;
			string text = default;
			byte b = default;
			while (true)
			{
				switch (num)
				{
				case 37:
					value._enable = enable;
					goto IL_06c8;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b2 != 3)
					{
						num = 32;
						break;
					}
					goto IL_09d2;
				case 60:
					if (value == null)
					{
						goto IL_049f;
					}
					goto IL_07f3;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, bool>(out id, out fP, out enable, out once);
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					goto IL_049f;
				case 11:
					value._length = fP2;
					goto IL_0a1e;
				case 31:
					if (2 <= b2)
					{
						num = 5;
						break;
					}
					goto IL_0267;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out once);
					if (b2 != 4)
					{
						num = 59;
						break;
					}
					goto IL_09d2;
				case 54:
					if (3 <= b2)
					{
						num = 37;
						break;
					}
					goto IL_06c8;
				case 49:
					value.fireEventName = text2;
					goto IL_0994;
				case 59:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 5)
					{
						num = 6;
						break;
					}
					goto IL_09d2;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b2))
					{
						num = 13;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 8 : 8);
					num = 23;
					break;
				case 14:
					num = ((value == null) ? 7 : 1);
					break;
				case 25:
					value = new CLIP_OnChangeInput();
					num = (MemoryPackSerializer.release ? 61 : 53);
					break;
				case 9:
					if (3 <= b2)
					{
						num = 21;
						break;
					}
					goto IL_05ad;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out once);
					if (b2 != 4)
					{
						num = 29;
						break;
					}
					goto IL_09d2;
				case 56:
					if (6 <= b2)
					{
						num = 11;
						break;
					}
					goto IL_0a1e;
				case 12:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					once = value.Once;
					text2 = value.fireEventName;
					fP2 = value._length;
					text = value.Name;
					uid = value._uid;
					goto IL_030f;
				case 26:
					value.Name = text;
					goto IL_0394;
				case 4:
					value._length = fP2;
					goto IL_0a2a;
				case 13:
					value = null;
					return;
				case 41:
					if (5 <= b2)
					{
						num = 49;
						break;
					}
					goto IL_0994;
				case 44:
					value.Name = text;
					goto IL_06ee;
				case 33:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b2)
					{
						num = 19;
						break;
					}
					goto IL_0336;
				case 36:
					if (5 <= b2)
					{
						num = 58;
						break;
					}
					goto IL_02f7;
				case 27:
					value.Once = once;
					goto IL_057f;
				case 51:
					if (7 <= b2)
					{
						num = 44;
						break;
					}
					goto IL_06ee;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					_ = 8;
					goto IL_09d2;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b2 != (1))
					{
						num = 22;
						break;
					}
					goto IL_09d2;
				case 35:
					if (4 <= b2)
					{
						num = 27;
						break;
					}
					goto IL_057f;
				case 1:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					once = value.Once;
					text2 = value.fireEventName;
					fP2 = value._length;
					text = value.Name;
					uid = value._uid;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out once);
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					goto IL_07f3;
				case 46:
					if (2 <= b2)
					{
						num = 50;
						break;
					}
					goto IL_03cb;
				case 57:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value.Once = once;
					value.fireEventName = text2;
					value._length = fP2;
					value.Name = text;
					value._uid = uid;
					return;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b2 != 3)
					{
						num = 48;
						break;
					}
					goto IL_09d2;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b2 != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 55;
						break;
					}
					goto IL_09d2;
				case 58:
					value.fireEventName = text2;
					goto IL_02f7;
				case 24:
					value._uid = uid;
					return;
				case 21:
					value._enable = enable;
					goto IL_05ad;
				case 45:
					value._uid = uid;
					return;
				case 0:
					value._id = id;
					goto IL_0a57;
				case 8:
					value._id = id;
					goto IL_06fa;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b2 != 6)
					{
						num = 2;
						break;
					}
					goto IL_09d2;
				case 53:
					if ((1) <= b2)
					{
						num = 0;
						break;
					}
					goto IL_0a57;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b2 != 6)
					{
						num = 38;
						break;
					}
					goto IL_09d2;
				case 2:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 7)
					{
						num = 28;
						break;
					}
					goto IL_09d2;
				case 30:
					num = ((value != null) ? 12 : 16);
					break;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b2 != 8)
					{
					}
					goto IL_09d2;
				case 47:
					if (7 <= b2)
					{
						num = 26;
						break;
					}
					goto IL_0394;
				case 43:
					if (8 <= b2)
					{
						num = 24;
						break;
					}
					return;
				case 40:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_OnChangeInput)), ((b)), ((b2)));
					return;
				case 16:
					id = 0;
					fP = default;
					enable = (byte)(0) != 0;
					once = (byte)(0) != 0;
					text2 = null;
					fP2 = default;
					text = null;
					uid = 0;
					goto IL_030f;
				case 29:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 5)
					{
						num = 20;
						break;
					}
					goto IL_09d2;
				case 18:
					if (6 <= b2)
					{
						num = 4;
						break;
					}
					goto IL_0a2a;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b2 != 2)
					{
						num = 3;
						break;
					}
					goto IL_09d2;
				case 19:
					value.Once = once;
					goto IL_0336;
				case 10:
					if (8 <= b2)
					{
						num = 45;
						break;
					}
					return;
				case 61:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b2)
					{
						num = 8;
						break;
					}
					goto IL_06fa;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b2 != 2)
					{
						num = 42;
						break;
					}
					goto IL_09d2;
				case 39:
					num = ((b2 <= b) ? 30 : 40);
					break;
				case 38:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 7)
					{
						num = 17;
						break;
					}
					goto IL_09d2;
				case 50:
					value._startTime = fP;
					goto IL_03cb;
				case 23:
					b = (byte)num2;
					num = ((b2 == b) ? 14 : 39);
					break;
				case 5:
					{
						value._startTime = fP;
						goto IL_0267;
					}
					IL_0394:
					num = 43;
					break;
					IL_030f:
					if (b2 != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 52 : 34);
						break;
					}
					goto IL_09d2;
					IL_0994:
					num = 18;
					break;
					IL_06c8:
					num = 35;
					break;
					IL_09d2:
					num = 60;
					break;
					IL_05ad:
					num = 33;
					break;
					IL_0267:
					num = 9;
					break;
					IL_06fa:
					num = 31;
					break;
					IL_0a57:
					num = 46;
					break;
					IL_0a1e:
					num = 51;
					break;
					IL_03cb:
					num = 54;
					break;
					IL_07f3:
					num = 57;
					break;
					IL_049f:
					num = 25;
					break;
					IL_057f:
					num = 41;
					break;
					IL_02f7:
					num = 56;
					break;
					IL_0336:
					num = 36;
					break;
					IL_06ee:
					num = 10;
					break;
					IL_0a2a:
					num = 47;
					break;
				}
			}
		}
	}
}
