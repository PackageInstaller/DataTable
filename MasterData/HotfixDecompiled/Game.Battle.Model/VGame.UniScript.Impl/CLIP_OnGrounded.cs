namespace VGame.UniScript.Impl
{
	[Name("着地检测", 0)]
	[Attachable(new System.Type[] { typeof(ActorActionTrack) })]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_OnGrounded : EventClip, IMemoryPackable<CLIP_OnGrounded>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CLIP_OnGroundedFormatter : MemoryPackFormatter<CLIP_OnGrounded>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_OnGrounded value)
			{
				CLIP_OnGrounded.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_OnGrounded value)
			{
				CLIP_OnGrounded.Deserialize(ref reader, ref value);
			}
		}

		public PhysicsComponent PhysicsComp;

		static CLIP_OnGrounded()
		{
			CLIP_OnGrounded.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2348_default;
			__obf_state_2348_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_OnGrounded>())
				{
					goto __obf_state_2348_2;
				}
				goto IL_005b;
			__obf_state_2348_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_OnGrounded[]>)(new ArrayFormatter<CLIP_OnGrounded>()));
				return;
			__obf_state_2348_1:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_OnGrounded[]>())
				{
					goto __obf_state_2348_3;
				}
				return;
			__obf_state_2348_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_OnGrounded>)(new CLIP_OnGroundedFormatter()));
					goto IL_005b;
				}
			IL_005b:
				goto __obf_state_2348_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_OnGrounded? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_OnGrounded? value)
		{
			int num = 56;
			FP fP2 = default;
			byte b = default;
			byte b2 = default;
			int id = default;
			bool once = default;
			FP fP = default;
			bool enable = default;
			int uid = default;
			string text = default;
			string text2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 6)
					{
						num = 26;
						break;
					}
					goto IL_0600;
				case 22:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_OnGrounded)), ((b2)), ((b)));
					return;
				case 54:
					value._id = id;
					goto IL_0161;
				case 6:
					num = ((value == null) ? 4 : 49);
					break;
				case 53:
					num = ((value != null) ? 36 : 48);
					break;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out once);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 17;
						break;
					}
					goto IL_0600;
				case 17:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 5)
					{
						num = 35;
						break;
					}
					goto IL_0600;
				case 60:
					value._startTime = fP;
					goto IL_016d;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, bool>(out id, out fP, out enable, out once);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					goto IL_0155;
				case 10:
					num = ((b <= b2) ? 53 : 22);
					break;
				case 37:
					if (8 <= b)
					{
						num = 51;
						break;
					}
					return;
				case 61:
					if (4 <= b)
					{
						num = 18;
						break;
					}
					goto IL_07f2;
				case 42:
					value = null;
					return;
				case 30:
					value.Name = text2;
					goto IL_0149;
				case 57:
					if (2 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0406;
				case 14:
					value._length = fP2;
					goto IL_0a09;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 0;
						break;
					}
					goto IL_0600;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 20;
						break;
					}
					goto IL_0600;
				case 41:
					if (3 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0542;
				case 39:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value.Once = once;
					value.fireEventName = text;
					value._length = fP2;
					value.Name = text2;
					value._uid = uid;
					return;
				case 21:
					if (8 <= b)
					{
						num = 15;
						break;
					}
					return;
				case 55:
					if ((1) <= b)
					{
						num = 54;
						break;
					}
					goto IL_0161;
				case 49:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					once = value.Once;
					text = value.fireEventName;
					fP2 = value._length;
					text2 = value.Name;
					uid = value._uid;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out once);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					goto IL_0972;
				case 50:
					if (7 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0149;
				case 13:
					if (3 <= b)
					{
						num = 16;
						break;
					}
					goto IL_08e4;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					_ = 8;
					goto IL_0600;
				case 32:
					value.fireEventName = text;
					goto IL_08ad;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 42;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 8 : 8);
					num = 45;
					break;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 6)
					{
						num = 9;
						break;
					}
					goto IL_0600;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out once);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 11;
						break;
					}
					goto IL_0600;
				case 2:
					if (6 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0a09;
				case 11:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 5)
					{
						num = 1;
						break;
					}
					goto IL_0600;
				case 52:
					if (7 <= b)
					{
						num = 43;
						break;
					}
					goto IL_043a;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 28;
						break;
					}
					goto IL_0600;
				case 18:
					value.Once = once;
					goto IL_07f2;
				case 34:
					if (value == null)
					{
						goto IL_0155;
					}
					goto IL_0972;
				case 51:
					value._uid = uid;
					return;
				case 33:
					value._startTime = fP;
					goto IL_0406;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 5;
						break;
					}
					goto IL_0600;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 19;
						break;
					}
					goto IL_0600;
				case 43:
					value.Name = text2;
					goto IL_043a;
				case 45:
					b2 = (byte)num2;
					num = ((b != b2) ? 10 : 6);
					break;
				case 48:
					id = 0;
					fP = default;
					enable = (byte)(0) != 0;
					once = (byte)(0) != 0;
					text = null;
					fP2 = default;
					text2 = null;
					uid = 0;
					goto IL_055a;
				case 15:
					value._uid = uid;
					return;
				case 16:
					value._enable = enable;
					goto IL_08e4;
				case 40:
					value = new CLIP_OnGrounded();
					num = ((!MemoryPackSerializer.release) ? 46 : 55);
					break;
				case 23:
					value._enable = enable;
					goto IL_0542;
				case 24:
					if (2 <= b)
					{
						num = 60;
						break;
					}
					goto IL_016d;
				case 12:
					if (4 <= b)
					{
						num = 29;
						break;
					}
					goto IL_02e6;
				case 9:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 44;
						break;
					}
					goto IL_0600;
				case 29:
					value.Once = once;
					goto IL_02e6;
				case 46:
					if ((1) <= b)
					{
						num = 38;
						break;
					}
					goto IL_068e;
				case 59:
					value._length = fP2;
					goto IL_036f;
				case 27:
					if (5 <= b)
					{
						num = 32;
						break;
					}
					goto IL_08ad;
				case 3:
					value.fireEventName = text;
					goto IL_0242;
				case 26:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 25;
						break;
					}
					goto IL_0600;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 8)
					{
					}
					goto IL_0600;
				case 47:
					if (6 <= b)
					{
						num = 59;
						break;
					}
					goto IL_036f;
				case 36:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					once = value.Once;
					text = value.fireEventName;
					fP2 = value._length;
					text2 = value.Name;
					uid = value._uid;
					goto IL_055a;
				case 38:
					value._id = id;
					goto IL_068e;
				case 58:
					if (5 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0242;
				case 7:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
						if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							num = 31;
							break;
						}
						goto IL_0600;
					}
					IL_016d:
					num = 41;
					break;
					IL_0242:
					num = 47;
					break;
					IL_036f:
					num = 50;
					break;
					IL_068e:
					num = 24;
					break;
					IL_0600:
					num = 34;
					break;
					IL_0542:
					num = 12;
					break;
					IL_02e6:
					num = 58;
					break;
					IL_055a:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 7 : 8);
						break;
					}
					goto IL_0600;
					IL_0a09:
					num = 52;
					break;
					IL_0406:
					num = 13;
					break;
					IL_0149:
					num = 21;
					break;
					IL_043a:
					num = 37;
					break;
					IL_0161:
					num = 57;
					break;
					IL_07f2:
					num = 27;
					break;
					IL_08ad:
					num = 2;
					break;
					IL_0155:
					num = 40;
					break;
					IL_08e4:
					num = 61;
					break;
					IL_0972:
					num = 39;
					break;
				}
			}
		}
	}
}
