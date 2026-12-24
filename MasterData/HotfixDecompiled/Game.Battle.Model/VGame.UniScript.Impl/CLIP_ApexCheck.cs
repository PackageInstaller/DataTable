namespace VGame.UniScript.Impl
{
	[Name("最高点检测", 0)]
	[Attachable(new System.Type[] { typeof(ActorActionTrack) })]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_ApexCheck : EventClip, IMemoryPackable<CLIP_ApexCheck>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CLIP_ApexCheckFormatter : MemoryPackFormatter<CLIP_ApexCheck>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_ApexCheck value)
			{
				CLIP_ApexCheck.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_ApexCheck value)
			{
				CLIP_ApexCheck.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("ty")]
		[MemoryPackOrder(0)]
		public FP targetVelocityY;

		public PhysicsComponent PhysicsComp;

		static CLIP_ApexCheck()
		{
			CLIP_ApexCheck.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2322_default;
			__obf_state_2322_2:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_ApexCheck[]>())
				{
					goto __obf_state_2322_1;
				}
				return;
			__obf_state_2322_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_ApexCheck>)(new CLIP_ApexCheckFormatter()));
				goto IL_0045;
			__obf_state_2322_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_ApexCheck>())
				{
					goto __obf_state_2322_0;
				}
				goto IL_0045;
			__obf_state_2322_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_ApexCheck[]>)(new ArrayFormatter<CLIP_ApexCheck>()));
					return;
				}
			IL_0045:
				goto __obf_state_2322_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_ApexCheck? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value._uid, in value.targetVelocityY);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_ApexCheck? value)
		{
			int num = 10;
			byte b = default;
			FP fP = default;
			int id = default;
			bool enable = default;
			bool once = default;
			FP fP3 = default;
			int uid = default;
			FP fP2 = default;
			int num2 = default;
			byte b2 = default;
			string text2 = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 35:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 27;
						break;
					}
					goto IL_01ce;
				case 47:
					value._startTime = fP;
					goto IL_03cd;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, bool>(out id, out fP, out enable, out once);
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP3);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP>(out uid, out fP2);
					goto IL_085e;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 45;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 9 : 9);
					num = 37;
					break;
				case 52:
					value._length = fP3;
					goto IL_0b23;
				case 37:
					b2 = (byte)num2;
					num = ((b == b2) ? 31 : 58);
					break;
				case 24:
					value._id = id;
					goto IL_09df;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 28;
						break;
					}
					goto IL_01ce;
				case 56:
					if (8 <= b)
					{
						num = 41;
						break;
					}
					goto IL_0ad8;
				case 54:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					once = value.Once;
					text2 = value.fireEventName;
					fP3 = value._length;
					text = value.Name;
					uid = value._uid;
					fP2 = value.targetVelocityY;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out once);
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP3);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					goto IL_0b2f;
				case 57:
					if (6 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0b23;
				case 20:
					if (2 <= b)
					{
						num = 18;
						break;
					}
					goto IL_0a5d;
				case 32:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 5)
					{
						num = 4;
						break;
					}
					goto IL_01ce;
				case 5:
					if (6 <= b)
					{
						num = 46;
						break;
					}
					goto IL_0434;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out once);
					if (b != 4)
					{
						num = 32;
						break;
					}
					goto IL_01ce;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP3);
					if (b != 6)
					{
						num = 26;
						break;
					}
					goto IL_01ce;
				case 17:
					if (5 <= b)
					{
						num = 1;
						break;
					}
					goto IL_09eb;
				case 18:
					value._startTime = fP;
					goto IL_0a5d;
				case 39:
					if (7 <= b)
					{
						num = 6;
						break;
					}
					goto IL_064f;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 30;
						break;
					}
					goto IL_01ce;
				case 9:
					if (8 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0667;
				case 1:
					value.fireEventName = text2;
					goto IL_09eb;
				case 64:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 9)
					{
					}
					goto IL_01ce;
				case 46:
					value._length = fP3;
					goto IL_0434;
				case 13:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value.Once = once;
					value.fireEventName = text2;
					value._length = fP3;
					value.Name = text;
					value._uid = uid;
					value.targetVelocityY = fP2;
					return;
				case 16:
					if (9 <= b)
					{
						num = 44;
						break;
					}
					return;
				case 58:
					num = ((b <= b2) ? 65 : 22);
					break;
				case 50:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 5)
					{
						num = 62;
						break;
					}
					goto IL_01ce;
				case 40:
					id = 0;
					fP = default;
					enable = (byte)(0) != 0;
					once = (byte)(0) != 0;
					text2 = null;
					fP3 = default;
					text = null;
					uid = 0;
					fP2 = default;
					goto IL_0793;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 8)
					{
						num = 64;
						break;
					}
					goto IL_01ce;
				case 34:
					value.targetVelocityY = fP2;
					return;
				case 55:
					value.Once = once;
					goto IL_0476;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 12;
						break;
					}
					goto IL_01ce;
				case 41:
					value._uid = uid;
					goto IL_0ad8;
				case 25:
					value._enable = enable;
					goto IL_06f5;
				case 44:
					value.targetVelocityY = fP2;
					return;
				case 6:
					value.Name = text;
					goto IL_064f;
				case 53:
					if (5 <= b)
					{
						num = 42;
						break;
					}
					goto IL_068b;
				case 31:
					num = ((value == null) ? 8 : 54);
					break;
				case 22:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_ApexCheck)), ((b2)), ((b)));
					return;
				case 43:
					if ((1) <= b)
					{
						num = 24;
						break;
					}
					goto IL_09df;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 61;
						break;
					}
					goto IL_01ce;
				case 67:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 8)
					{
						num = 2;
						break;
					}
					goto IL_01ce;
				case 36:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					once = value.Once;
					text2 = value.fireEventName;
					fP3 = value._length;
					text = value.Name;
					uid = value._uid;
					fP2 = value.targetVelocityY;
					goto IL_0793;
				case 14:
					if (9 <= b)
					{
						num = 34;
						break;
					}
					return;
				case 48:
					if (value == null)
					{
						goto IL_085e;
					}
					goto IL_0b2f;
				case 65:
					num = ((value == null) ? 40 : 36);
					break;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out once);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 50;
						break;
					}
					goto IL_01ce;
				case 29:
					value._enable = enable;
					goto IL_0aa4;
				case 11:
					if (3 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0aa4;
				case 62:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP3);
					if (b != 6)
					{
						num = 35;
						break;
					}
					goto IL_01ce;
				case 7:
					value._uid = uid;
					goto IL_0667;
				case 3:
					if (2 <= b)
					{
						num = 47;
						break;
					}
					goto IL_03cd;
				case 42:
					value.fireEventName = text2;
					goto IL_068b;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					_ = 9;
					goto IL_01ce;
				case 19:
					value.Name = text;
					goto IL_0acc;
				case 26:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 67;
						break;
					}
					goto IL_01ce;
				case 61:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 60;
						break;
					}
					goto IL_01ce;
				case 59:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 23;
						break;
					}
					goto IL_06b8;
				case 15:
					value = new CLIP_ApexCheck();
					num = (MemoryPackSerializer.release ? 43 : 63);
					break;
				case 66:
					if (3 <= b)
					{
						num = 25;
						break;
					}
					goto IL_06f5;
				case 23:
					value.Once = once;
					goto IL_06b8;
				case 38:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 55;
						break;
					}
					goto IL_0476;
				case 51:
					value._id = id;
					goto IL_01da;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 49;
						break;
					}
					goto IL_01ce;
				case 33:
					if (7 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0acc;
				case 63:
					if ((1) <= b)
					{
						num = 51;
						break;
					}
					goto IL_01da;
				case 45:
					{
						value = null;
						return;
					}
					IL_0667:
					num = 16;
					break;
					IL_01da:
					num = 3;
					break;
					IL_09df:
					num = 20;
					break;
					IL_064f:
					num = 9;
					break;
					IL_06b8:
					num = 53;
					break;
					IL_03cd:
					num = 11;
					break;
					IL_0acc:
					num = 56;
					break;
					IL_09eb:
					num = 5;
					break;
					IL_0aa4:
					num = 38;
					break;
					IL_0b23:
					num = 33;
					break;
					IL_0434:
					num = 39;
					break;
					IL_085e:
					num = 15;
					break;
					IL_0a5d:
					num = 66;
					break;
					IL_068b:
					num = 57;
					break;
					IL_06f5:
					num = 59;
					break;
					IL_0476:
					num = 17;
					break;
					IL_0793:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 0 : 21);
						break;
					}
					goto IL_01ce;
					IL_0b2f:
					num = 13;
					break;
					IL_0ad8:
					num = 14;
					break;
					IL_01ce:
					num = 48;
					break;
				}
			}
		}
	}
}
