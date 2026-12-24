namespace VGame.UniScript.Impl
{
	[Name("碰状框命中检测", 0)]
	[Attachable(new System.Type[] { typeof(ActorActionTrack) })]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_OnColliderHit : EventClip, IMemoryPackable<CLIP_OnColliderHit>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CLIP_OnColliderHitFormatter : MemoryPackFormatter<CLIP_OnColliderHit>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_OnColliderHit value)
			{
				CLIP_OnColliderHit.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_OnColliderHit value)
			{
				CLIP_OnColliderHit.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("colliderType")]
		[MemoryPackOrder(0)]
		public EColliderCheckType colliderType;

		[fsSerializeAs("correctPos")]
		[MemoryPackOrder(1)]
		public bool correctPos;

		public override bool isValid
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0032;
				IL_0032:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return (((ActionClip)(this)).length) > ((FP)(ExprUtility.Multiply((-1691519837), (0))));
				}
				TraceRt.E0((384732414));
				goto IL_0032;
			}
		}

		static CLIP_OnColliderHit()
		{
			CLIP_OnColliderHit.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2347_default;
			__obf_state_2347_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_OnColliderHit>())
				{
					goto __obf_state_2347_0;
				}
				goto IL_0036;
			__obf_state_2347_3:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_OnColliderHit[]>())
				{
					goto __obf_state_2347_5;
				}
				goto IL_009a;
			__obf_state_2347_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_OnColliderHit>)(new CLIP_OnColliderHitFormatter()));
				goto IL_0036;
			__obf_state_2347_2:
				if (!MemoryPackFormatterProvider.IsRegistered<EColliderCheckType>())
				{
					goto __obf_state_2347_1;
				}
				return;
			__obf_state_2347_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EColliderCheckType>)(new UnmanagedFormatter<EColliderCheckType>()));
				return;
			__obf_state_2347_5:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_OnColliderHit[]>)(new ArrayFormatter<CLIP_OnColliderHit>()));
					goto IL_009a;
				}
			IL_0036:
				goto __obf_state_2347_3;
			IL_009a:
				goto __obf_state_2347_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_OnColliderHit? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (10) : (10));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value.Once);
			writer.WriteString(value.fireEventName);
			writer.WriteUnmanaged(in value._length);
			writer.WriteString(value.Name);
			writer.WriteUnmanaged(in value._uid, in value.colliderType, in value.correctPos);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_OnColliderHit? value)
		{
			int num = 17;
			byte b = default;
			int id = default;
			int uid = default;
			FP fP = default;
			bool enable = default;
			bool once = default;
			bool flag = default;
			FP fP2 = default;
			string text = default;
			string text2 = default;
			EColliderCheckType eColliderCheckType = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 18:
					if (3 <= b)
					{
						num = 70;
						break;
					}
					goto IL_0260;
				case 1:
					value._id = id;
					goto IL_0c29;
				case 66:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 8)
					{
						num = 67;
						break;
					}
					goto IL_0593;
				case 41:
					num = ((value != null) ? 27 : 44);
					break;
				case 65:
					value = null;
					return;
				case 39:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 28;
						break;
					}
					goto IL_0593;
				case 51:
					if (7 <= b)
					{
						num = 15;
						break;
					}
					goto IL_0a14;
				case 52:
					if (2 <= b)
					{
						num = 25;
						break;
					}
					goto IL_026c;
				case 46:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 5)
					{
						num = 61;
						break;
					}
					goto IL_0593;
				case 31:
					if (9 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0a51;
				case 26:
					if (10 <= b)
					{
						num = 60;
						break;
					}
					return;
				case 22:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 40;
						break;
					}
					goto IL_0b06;
				case 25:
					value._startTime = fP;
					goto IL_026c;
				case 20:
					if (8 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0c7f;
				case 12:
					value.fireEventName = text;
					goto IL_08c0;
				case 37:
					if (9 <= b)
					{
						num = 50;
						break;
					}
					goto IL_08cc;
				case 9:
					if (value == null)
					{
						goto IL_039b;
					}
					goto IL_0c8b;
				case 49:
					value._enable = enable;
					goto IL_087a;
				case 34:
					value.Name = text2;
					goto IL_0c67;
				case 45:
					num2 = 10;
					goto IL_0ceb;
				case 59:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out once);
					if (b != 4)
					{
						num = 46;
						break;
					}
					goto IL_0593;
				case 11:
					value.correctPos = flag;
					return;
				case 63:
					if (6 <= b)
					{
						num = 69;
						break;
					}
					goto IL_0c35;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
					}
					goto IL_0593;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 6)
					{
						num = 0;
						break;
					}
					goto IL_0593;
				case 19:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					once = value.Once;
					text = value.fireEventName;
					fP2 = value._length;
					text2 = value.Name;
					uid = value._uid;
					eColliderCheckType = value.colliderType;
					flag = value.correctPos;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out once);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EColliderCheckType>(out eColliderCheckType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					goto IL_0c8b;
				case 38:
					if (5 <= b)
					{
						num = 36;
						break;
					}
					goto IL_05d3;
				case 8:
					if (3 <= b)
					{
						num = 49;
						break;
					}
					goto IL_087a;
				case 4:
					if (2 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0c97;
				case 36:
					value.fireEventName = text;
					goto IL_05d3;
				case 60:
					value.correctPos = flag;
					return;
				case 70:
					value._enable = enable;
					goto IL_0260;
				case 47:
					value._uid = uid;
					goto IL_0c7f;
				case 74:
					num = ((value != null) ? 19 : 3);
					break;
				case 32:
					value._length = fP2;
					goto IL_02d0;
				case 73:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_OnColliderHit)), ((b2)), ((b)));
					return;
				case 61:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 6)
					{
						num = 39;
						break;
					}
					goto IL_0593;
				case 43:
					num2 = 10;
					goto IL_0ceb;
				case 15:
					value.Name = text2;
					goto IL_0a14;
				case 2:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value.Once = once;
					value.fireEventName = text;
					value._length = fP2;
					value.Name = text2;
					value._uid = uid;
					value.colliderType = eColliderCheckType;
					value.correctPos = flag;
					return;
				case 67:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EColliderCheckType>(out eColliderCheckType);
					if (b != 9)
					{
						num = 48;
						break;
					}
					goto IL_0593;
				case 58:
					b2 = (byte)num3;
					num = ((b != b2) ? 71 : 74);
					break;
				case 62:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 59;
						break;
					}
					goto IL_0593;
				case 64:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 6;
						break;
					}
					goto IL_0593;
				case 13:
					if (10 <= b)
					{
						num = 11;
						break;
					}
					return;
				case 69:
					value._length = fP2;
					goto IL_0c35;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 64;
						break;
					}
					goto IL_0593;
				case 40:
					value.Once = once;
					goto IL_0b06;
				case 24:
					if (6 <= b)
					{
						num = 32;
						break;
					}
					goto IL_02d0;
				case 44:
					id = ExprUtility.Multiply((-1691519837), (0));
					fP = default;
					enable = (byte)(0) != 0;
					once = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					text = null;
					fP2 = default;
					text2 = null;
					uid = 0;
					eColliderCheckType = (EColliderCheckType)ExprUtility.Multiply((-1691519837), (0));
					flag = (byte)(0) != 0;
					goto IL_06e2;
				case 54:
					if ((1) <= b)
					{
						num = 10;
						break;
					}
					goto IL_0254;
				case 7:
					if (8 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0587;
				case 68:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 16;
						break;
					}
					goto IL_062f;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 8)
					{
						num = 42;
						break;
					}
					goto IL_0593;
				case 72:
					if ((1) <= b)
					{
						num = 1;
						break;
					}
					goto IL_0c29;
				case 53:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 5)
					{
						num = 30;
						break;
					}
					goto IL_0593;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out once);
					if (b != 4)
					{
						num = 53;
						break;
					}
					goto IL_0593;
				case 27:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					once = value.Once;
					text = value.fireEventName;
					fP2 = value._length;
					text2 = value.Name;
					uid = value._uid;
					eColliderCheckType = value.colliderType;
					flag = value.correctPos;
					goto IL_06e2;
				case 14:
					value._uid = uid;
					goto IL_0587;
				case 23:
					value.colliderType = eColliderCheckType;
					goto IL_0a51;
				case 75:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 62;
						break;
					}
					goto IL_0593;
				case 5:
					if (5 <= b)
					{
						num = 12;
						break;
					}
					goto IL_08c0;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EColliderCheckType>(out eColliderCheckType);
					if (b != 9)
					{
						num = 29;
						break;
					}
					goto IL_0593;
				case 10:
					value._id = id;
					goto IL_0254;
				case 56:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 55;
						break;
					}
					goto IL_0593;
				case 33:
					value._startTime = fP;
					goto IL_0c97;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					ExprUtility.Add((-201418147), (201418157));
					goto IL_0593;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 75;
						break;
					}
					goto IL_0593;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = ((!MemoryPackSerializer.release) ? 45 : 43);
					}
					else
					{
						num = 65;
					}
					break;
				case 0:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 66;
						break;
					}
					goto IL_0593;
				case 16:
					value.Once = once;
					goto IL_062f;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, bool>(out id, out fP, out enable, out once);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, EColliderCheckType, bool>(out uid, out eColliderCheckType, out flag);
					goto IL_039b;
				case 50:
					value.colliderType = eColliderCheckType;
					goto IL_08cc;
				case 21:
					if (7 <= b)
					{
						num = 34;
						break;
					}
					goto IL_0c67;
				case 57:
					value = new CLIP_OnColliderHit();
					num = (MemoryPackSerializer.release ? 72 : 54);
					break;
				case 71:
					{
						num = ((b > b2) ? 73 : 41);
						break;
					}
					IL_0a14:
					num = 7;
					break;
					IL_0c35:
					num = 51;
					break;
					IL_0ceb:
					num3 = num2;
					num = 58;
					break;
					IL_0c67:
					num = 20;
					break;
					IL_087a:
					num = 22;
					break;
					IL_0c8b:
					num = 2;
					break;
					IL_039b:
					num = 57;
					break;
					IL_08cc:
					num = 13;
					break;
					IL_062f:
					num = 38;
					break;
					IL_08c0:
					num = 63;
					break;
					IL_0587:
					num = 37;
					break;
					IL_0254:
					num = 52;
					break;
					IL_06e2:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 56 : 35);
						break;
					}
					goto IL_0593;
					IL_0c7f:
					num = 31;
					break;
					IL_0b06:
					num = 5;
					break;
					IL_0c29:
					num = 4;
					break;
					IL_0a51:
					num = 26;
					break;
					IL_02d0:
					num = 21;
					break;
					IL_0260:
					num = 68;
					break;
					IL_0c97:
					num = 8;
					break;
					IL_026c:
					num = 18;
					break;
					IL_05d3:
					num = 24;
					break;
					IL_0593:
					num = 9;
					break;
				}
			}
		}
	}
}
