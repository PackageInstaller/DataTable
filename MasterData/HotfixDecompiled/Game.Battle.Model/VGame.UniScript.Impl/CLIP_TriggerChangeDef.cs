namespace VGame.UniScript.Impl
{
	[Name("换人防御触发", 0)]
	[Attachable(new System.Type[] { typeof(ActorActionTrack) })]
	[MemoryPackable(GenerateType.Object)]
	[Obsolete]
	public class CLIP_TriggerChangeDef : DurationActionClip, IMemoryPackable<CLIP_TriggerChangeDef>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CLIP_TriggerChangeDefFormatter : MemoryPackFormatter<CLIP_TriggerChangeDef>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_TriggerChangeDef value)
			{
				CLIP_TriggerChangeDef.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_TriggerChangeDef value)
			{
				CLIP_TriggerChangeDef.Deserialize(ref reader, ref value);
			}
		}

		public bool bTriggered;

		[fsSerializeAs("bForceTrigger")]
		[MemoryPackOrder(0)]
		public bool bForceTrigger;

		[fsSerializeAs("ChangeID")]
		[MemoryPackOrder(1)]
		public int ChangeID;

		public override string info => "Trigger Change Def";

		public override bool isValid => (byte)(1) != 0;

		static CLIP_TriggerChangeDef()
		{
			CLIP_TriggerChangeDef.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2365_default;
			__obf_state_2365_1:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_TriggerChangeDef[]>())
				{
					goto __obf_state_2365_3;
				}
				return;
			__obf_state_2365_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_TriggerChangeDef>)(new CLIP_TriggerChangeDefFormatter()));
				goto IL_0034;
			__obf_state_2365_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_TriggerChangeDef>())
				{
					goto __obf_state_2365_2;
				}
				goto IL_0034;
			__obf_state_2365_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_TriggerChangeDef[]>)(new ArrayFormatter<CLIP_TriggerChangeDef>()));
					return;
				}
			IL_0034:
				goto __obf_state_2365_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_TriggerChangeDef? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 7 : 7);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._length, in value._uid, in value.bForceTrigger, in value.ChangeID);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_TriggerChangeDef? value)
		{
			int num = 4;
			int id = default;
			FP fP2 = default;
			bool enable = default;
			FP fP = default;
			int uid = default;
			bool flag = default;
			int changeID = default;
			byte b2 = default;
			int num2 = default;
			byte b = default;
			while (true)
			{
				switch (num)
				{
				case 16:
					id = value._id;
					fP2 = value._startTime;
					enable = value._enable;
					fP = value._length;
					uid = value._uid;
					flag = value.bForceTrigger;
					changeID = value.ChangeID;
					goto IL_05ce;
				case 30:
					b2 = (byte)num2;
					num = ((b == b2) ? 37 : 20);
					break;
				case 39:
					if (2 <= b)
					{
						num = 49;
						break;
					}
					goto IL_04fb;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out changeID);
					_ = 7;
					goto IL_0237;
				case 46:
					if (5 <= b)
					{
						num = 38;
						break;
					}
					goto IL_046b;
				case 43:
					value.bForceTrigger = flag;
					goto IL_0507;
				case 51:
					value._uid = uid;
					goto IL_06b7;
				case 22:
					if (2 <= b)
					{
						num = 14;
						break;
					}
					goto IL_068c;
				case 40:
					if (5 <= b)
					{
						num = 51;
						break;
					}
					goto IL_06b7;
				case 53:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 36;
						break;
					}
					goto IL_02b1;
				case 52:
					value._id = id;
					goto IL_0674;
				case 14:
					value._startTime = fP2;
					goto IL_068c;
				case 31:
					if ((1) <= b)
					{
						num = 44;
						break;
					}
					goto IL_0513;
				case 37:
					num = ((value != null) ? 33 : 9);
					break;
				case 54:
					if (7 <= b)
					{
						num = 25;
						break;
					}
					return;
				case 3:
					if (3 <= b)
					{
						num = 45;
						break;
					}
					goto IL_0299;
				case 17:
					value = null;
					return;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 6)
					{
						num = 55;
						break;
					}
					goto IL_0237;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 4)
					{
						num = 11;
						break;
					}
					goto IL_0237;
				case 49:
					value._startTime = fP2;
					goto IL_04fb;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 4)
					{
						num = 21;
						break;
					}
					goto IL_0237;
				case 10:
					if (6 <= b)
					{
						num = 19;
						break;
					}
					goto IL_06c3;
				case 15:
					if (3 <= b)
					{
						num = 50;
						break;
					}
					goto IL_02df;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 2)
					{
						num = 24;
						break;
					}
					goto IL_0237;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 1;
						break;
					}
					goto IL_0237;
				case 38:
					value._uid = uid;
					goto IL_046b;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 5)
					{
						num = 26;
						break;
					}
					goto IL_0237;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 5)
					{
						num = 8;
						break;
					}
					goto IL_0237;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out changeID);
					if (b != 7)
					{
					}
					goto IL_0237;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = (MemoryPackSerializer.release ? 7 : 7);
						num = 30;
					}
					else
					{
						num = 17;
					}
					break;
				case 35:
					id = 0;
					fP2 = default;
					enable = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					fP = default;
					uid = 0;
					flag = (byte)(0) != 0;
					changeID = 0;
					goto IL_05ce;
				case 32:
					num = ((value == null) ? 35 : 16);
					break;
				case 45:
					value._enable = enable;
					goto IL_0299;
				case 50:
					value._enable = enable;
					goto IL_02df;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 2;
						break;
					}
					goto IL_0237;
				case 41:
					value._id = id;
					value._startTime = fP2;
					value._enable = enable;
					value._length = fP;
					value._uid = uid;
					value.bForceTrigger = flag;
					value.ChangeID = changeID;
					return;
				case 18:
					if (6 <= b)
					{
						num = 43;
						break;
					}
					goto IL_0507;
				case 13:
					if ((1) <= b)
					{
						num = 52;
						break;
					}
					goto IL_0674;
				case 48:
					if (7 <= b)
					{
						num = 7;
						break;
					}
					return;
				case 33:
					id = value._id;
					fP2 = value._startTime;
					enable = value._enable;
					fP = value._length;
					uid = value._uid;
					flag = value.bForceTrigger;
					changeID = value.ChangeID;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out changeID);
					goto IL_02eb;
				case 25:
					value.ChangeID = changeID;
					return;
				case 28:
					if (4 <= b)
					{
						num = 23;
						break;
					}
					goto IL_024f;
				case 27:
					if (value != null)
					{
						goto IL_02eb;
					}
					goto IL_0392;
				case 12:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_TriggerChangeDef)), ((b2)), ((b)));
					return;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 2)
					{
						num = 0;
						break;
					}
					goto IL_0237;
				case 44:
					value._id = id;
					goto IL_0513;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, FP, int, bool, int>(out id, out fP2, out enable, out fP, out uid, out flag, out changeID);
					goto IL_0392;
				case 34:
					value = new CLIP_TriggerChangeDef();
					num = ((!MemoryPackSerializer.release) ? 13 : 31);
					break;
				case 19:
					value.bForceTrigger = flag;
					goto IL_06c3;
				case 20:
					num = ((b <= b2) ? 32 : 12);
					break;
				case 23:
					value._length = fP;
					goto IL_024f;
				case 36:
					value._length = fP;
					goto IL_02b1;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 5;
						break;
					}
					goto IL_0237;
				case 7:
					value.ChangeID = changeID;
					return;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 6;
						break;
					}
					goto IL_0237;
				case 26:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
						if (b != 6)
						{
							num = 47;
							break;
						}
						goto IL_0237;
					}
					IL_0237:
					num = 27;
					break;
					IL_0299:
					num = 28;
					break;
					IL_046b:
					num = 10;
					break;
					IL_0392:
					num = 34;
					break;
					IL_024f:
					num = 46;
					break;
					IL_02eb:
					num = 41;
					break;
					IL_0513:
					num = 39;
					break;
					IL_0674:
					num = 22;
					break;
					IL_02b1:
					num = 40;
					break;
					IL_04fb:
					num = 3;
					break;
					IL_05ce:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 29 : 42);
						break;
					}
					goto IL_0237;
					IL_068c:
					num = 15;
					break;
					IL_02df:
					num = 53;
					break;
					IL_06b7:
					num = 18;
					break;
					IL_06c3:
					num = 54;
					break;
					IL_0507:
					num = 48;
					break;
				}
			}
		}
	}
}
