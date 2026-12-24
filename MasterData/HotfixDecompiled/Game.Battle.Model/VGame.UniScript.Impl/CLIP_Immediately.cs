namespace VGame.UniScript.Impl
{
	[Name("立即执行", 0)]
	[Attachable(new System.Type[] { typeof(ActorActionTrack) })]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_Immediately : EventClip, IMemoryPackable<CLIP_Immediately>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CLIP_ImmediatelyFormatter : MemoryPackFormatter<CLIP_Immediately>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_Immediately value)
			{
				CLIP_Immediately.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_Immediately value)
			{
				CLIP_Immediately.Deserialize(ref reader, ref value);
			}
		}

		static CLIP_Immediately()
		{
			CLIP_Immediately.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2337_default;
			__obf_state_2337_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_Immediately>)(new CLIP_ImmediatelyFormatter()));
				goto IL_0047;
			__obf_state_2337_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_Immediately[]>)(new ArrayFormatter<CLIP_Immediately>()));
				return;
			__obf_state_2337_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_Immediately>())
				{
					goto __obf_state_2337_0;
				}
				goto IL_0047;
			__obf_state_2337_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<CLIP_Immediately[]>())
					{
						goto __obf_state_2337_2;
					}
					return;
				}
			IL_0047:
				goto __obf_state_2337_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_Immediately? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_Immediately? value)
		{
			int num = 56;
			int id = default;
			FP fP = default;
			bool enable = default;
			bool once = default;
			FP fP2 = default;
			int uid = default;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			string text = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					value._id = id;
					goto IL_037b;
				case 22:
					value._id = id;
					goto IL_04c4;
				case 19:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					once = value.Once;
					text = value.fireEventName;
					fP2 = value._length;
					text2 = value.Name;
					uid = value._uid;
					goto IL_025d;
				case 53:
					if (6 <= b)
					{
						num = 18;
						break;
					}
					goto IL_07bb;
				case 3:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 38;
						break;
					}
					goto IL_0836;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 8)
					{
					}
					goto IL_0836;
				case 20:
					if (2 <= b)
					{
						num = 49;
						break;
					}
					goto IL_06f3;
				case 42:
					if (5 <= b)
					{
						num = 48;
						break;
					}
					goto IL_04d0;
				case 51:
					if (3 <= b)
					{
						num = 33;
						break;
					}
					goto IL_05f6;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 6)
					{
						num = 60;
						break;
					}
					goto IL_0836;
				case 54:
					num = ((value == null) ? 47 : 32);
					break;
				case 15:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 27;
						break;
					}
					goto IL_04dc;
				case 21:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 5)
					{
						num = 39;
						break;
					}
					goto IL_0836;
				case 13:
					value = null;
					return;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 36;
						break;
					}
					goto IL_0836;
				case 4:
					if (7 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0892;
				case 49:
					value._startTime = fP;
					goto IL_06f3;
				case 45:
					num = ((value == null) ? 37 : 19);
					break;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, bool>(out id, out fP, out enable, out once);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					goto IL_0219;
				case 2:
					num = ((b > b2) ? 50 : 45);
					break;
				case 27:
					value.Once = once;
					goto IL_04dc;
				case 17:
					if (5 <= b)
					{
						num = 41;
						break;
					}
					goto IL_031d;
				case 7:
					if (3 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0201;
				case 28:
					value._length = fP2;
					goto IL_09db;
				case 1:
					value._enable = enable;
					goto IL_0201;
				case 6:
					if (2 <= b)
					{
						num = 43;
						break;
					}
					goto IL_0682;
				case 52:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 10;
						break;
					}
					goto IL_037b;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 24;
						break;
					}
					goto IL_0836;
				case 26:
					if ((1) <= b)
					{
						num = 22;
						break;
					}
					goto IL_04c4;
				case 37:
					id = 0;
					fP = default;
					enable = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					once = (byte)(0) != 0;
					text = null;
					fP2 = default;
					text2 = null;
					uid = 0;
					goto IL_025d;
				case 59:
					value.Once = once;
					goto IL_01d8;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 12;
						break;
					}
					goto IL_0836;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 0;
						break;
					}
					goto IL_0836;
				case 14:
					if (8 <= b)
					{
						num = 31;
						break;
					}
					return;
				case 8:
					value.Name = text2;
					goto IL_0892;
				case 43:
					value._startTime = fP;
					goto IL_0682;
				case 50:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_Immediately)), ((b2)), ((b)));
					return;
				case 61:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 6)
					{
						num = 3;
						break;
					}
					goto IL_0836;
				case 40:
					value._uid = uid;
					return;
				case 55:
					b2 = (byte)num2;
					num = ((b != b2) ? 2 : 54);
					break;
				case 35:
					if (6 <= b)
					{
						num = 28;
						break;
					}
					goto IL_09db;
				case 25:
					value = new CLIP_Immediately();
					num = ((!MemoryPackSerializer.release) ? 26 : 52);
					break;
				case 11:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value.Once = once;
					value.fireEventName = text;
					value._length = fP2;
					value.Name = text2;
					value._uid = uid;
					return;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 44;
						break;
					}
					goto IL_0836;
				case 60:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 57;
						break;
					}
					goto IL_0836;
				case 34:
					if (8 <= b)
					{
						num = 40;
						break;
					}
					return;
				case 5:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 5)
					{
						num = 61;
						break;
					}
					goto IL_0836;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out once);
					if (b != 4)
					{
						num = 21;
						break;
					}
					goto IL_0836;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out once);
					if (b != 4)
					{
						num = 5;
						break;
					}
					goto IL_0836;
				case 29:
					if (value == null)
					{
						goto IL_0219;
					}
					goto IL_03fe;
				case 57:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					_ = 8;
					goto IL_0836;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 13;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 8 : 8);
					num = 55;
					break;
				case 30:
					if (4 <= b)
					{
						num = 59;
						break;
					}
					goto IL_01d8;
				case 32:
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
					goto IL_03fe;
				case 31:
					value._uid = uid;
					return;
				case 41:
					value.fireEventName = text;
					goto IL_031d;
				case 18:
					value._length = fP2;
					goto IL_07bb;
				case 48:
					value.fireEventName = text;
					goto IL_04d0;
				case 46:
					value.Name = text2;
					goto IL_0241;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 23;
						break;
					}
					goto IL_0836;
				case 58:
					if (7 <= b)
					{
						num = 46;
						break;
					}
					goto IL_0241;
				case 33:
					{
						value._enable = enable;
						goto IL_05f6;
					}
					IL_037b:
					num = 20;
					break;
					IL_0241:
					num = 34;
					break;
					IL_0219:
					num = 25;
					break;
					IL_06f3:
					num = 51;
					break;
					IL_03fe:
					num = 11;
					break;
					IL_0892:
					num = 14;
					break;
					IL_0836:
					num = 29;
					break;
					IL_04dc:
					num = 42;
					break;
					IL_07bb:
					num = 58;
					break;
					IL_025d:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 16 : 9);
						break;
					}
					goto IL_0836;
					IL_01d8:
					num = 17;
					break;
					IL_04c4:
					num = 6;
					break;
					IL_05f6:
					num = 30;
					break;
					IL_0682:
					num = 7;
					break;
					IL_09db:
					num = 4;
					break;
					IL_0201:
					num = 15;
					break;
					IL_04d0:
					num = 35;
					break;
					IL_031d:
					num = 53;
					break;
				}
			}
		}
	}
}
