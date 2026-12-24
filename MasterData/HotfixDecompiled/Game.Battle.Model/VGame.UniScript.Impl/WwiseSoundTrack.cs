namespace VGame.UniScript.Impl
{
	[Name("WwiseSound Track", 0)]
	[Attachable(new System.Type[] { typeof(ActorGroup) })]
	[MemoryPackable(GenerateType.Object)]
	public class WwiseSoundTrack : ActorActionTrack, IMemoryPackable<WwiseSoundTrack>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class WwiseSoundTrackFormatter : MemoryPackFormatter<WwiseSoundTrack>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref WwiseSoundTrack value)
			{
				WwiseSoundTrack.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref WwiseSoundTrack value)
			{
				WwiseSoundTrack.Deserialize(ref reader, ref value);
			}
		}

		static WwiseSoundTrack()
		{
			WwiseSoundTrack.RegisterFormatter();
		}

		[Preserve]
		public new static void RegisterFormatter()
		{
						goto __obf_state_2373_default;
			__obf_state_2373_default:
				if (!MemoryPackFormatterProvider.IsRegistered<WwiseSoundTrack>())
				{
					goto __obf_state_2373_0;
				}
				goto IL_0036;
			__obf_state_2373_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<WwiseSoundTrack[]>)(new ArrayFormatter<WwiseSoundTrack>()));
				goto IL_002e;
			__obf_state_2373_1:
				if (!MemoryPackFormatterProvider.IsRegistered<List<ActionClip>>())
				{
					goto __obf_state_2373_2;
				}
				return;
			__obf_state_2373_3:
				if (!MemoryPackFormatterProvider.IsRegistered<WwiseSoundTrack[]>())
				{
					goto __obf_state_2373_5;
				}
				goto IL_002e;
			__obf_state_2373_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<ActionClip>>)(new ListFormatter<ActionClip>()));
				return;
			__obf_state_2373_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<WwiseSoundTrack>)(new WwiseSoundTrackFormatter()));
					goto IL_0036;
				}
			IL_0036:
				goto __obf_state_2373_3;
			IL_002e:
				goto __obf_state_2373_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref WwiseSoundTrack? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (11) : (11));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.bConditionTrigger, in value.bOnlyCheckOwner);
			writer.WriteString(value.evt);
			writer.WriteUnmanaged(in value.bEvtTrigger);
			writer.WritePackable(in value._condition);
			writer.WriteUnmanaged(in value._uid, in value._id);
			writer.WriteString(value._name);
			writer.WriteUnmanaged(in value._active, in value._isLocked);
			writer.WriteValue(in value._serializeActionClips);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref WwiseSoundTrack? value)
		{
			int num = 26;
			byte b = default;
			bool flag = default;
			bool active = default;
			bool flag3 = default;
			List<ActionClip> serializeActionClips = default;
			bool flag2 = default;
			ConditionList conditionList = default;
			int uid = default;
			int id = default;
			bool flag4 = default;
			byte b2 = default;
			string text = default;
			string text2 = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 37:
					if (4 <= b)
					{
						num = 65;
						break;
					}
					goto IL_030c;
				case 20:
					value._name = text2;
					goto IL_01f4;
				case 65:
					value.bEvtTrigger = flag;
					goto IL_030c;
				case 18:
					value._active = active;
					goto IL_0ce3;
				case 8:
					if (9 <= b)
					{
						num = 79;
						break;
					}
					goto IL_0bf2;
				case 50:
					if (9 <= b)
					{
						num = 18;
						break;
					}
					goto IL_0ce3;
				case 35:
					if (5 <= b)
					{
						num = 51;
						break;
					}
					goto IL_0b35;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					if (b != 2)
					{
						num = 23;
						break;
					}
					goto IL_0857;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref serializeActionClips);
					_ = 11;
					goto IL_0857;
				case 57:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out flag2, out flag3);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					conditionList = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<ConditionList>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out uid, out id);
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out active, out flag4);
					serializeActionClips = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<ActionClip>>();
					goto IL_07e5;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 24;
						break;
					}
					goto IL_0857;
				case 5:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(WwiseSoundTrack)), ((b2)), ((b)));
					return;
				case 78:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 8)
					{
						num = 29;
						break;
					}
					goto IL_0857;
				case 71:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 6)
					{
						num = 40;
						break;
					}
					goto IL_0857;
				case 0:
					flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag3 = (byte)(0) != 0;
					text = null;
					flag = (byte)(0) != 0;
					conditionList = null;
					uid = 0;
					id = 0;
					text2 = null;
					active = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag4 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					serializeActionClips = null;
					goto IL_05ee;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag4);
					if (b != 10)
					{
						num = 60;
						break;
					}
					goto IL_0857;
				case 80:
					if (5 <= b)
					{
						num = 17;
						break;
					}
					goto IL_07c0;
				case 44:
					if (2 <= b)
					{
						num = 10;
						break;
					}
					goto IL_0b0c;
				case 39:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 8)
					{
						num = 62;
						break;
					}
					goto IL_0857;
				case 74:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 4)
					{
						num = 59;
						break;
					}
					goto IL_0857;
				case 48:
					flag2 = value.bConditionTrigger;
					flag3 = value.bOnlyCheckOwner;
					text = value.evt;
					flag = value.bEvtTrigger;
					conditionList = value._condition;
					uid = value._uid;
					id = value._id;
					text2 = value._name;
					active = value._active;
					flag4 = value._isLocked;
					serializeActionClips = value._serializeActionClips;
					goto IL_05ee;
				case 76:
					if (2 <= b)
					{
						num = 22;
						break;
					}
					goto IL_0a10;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = ((!MemoryPackSerializer.release) ? 34 : 72);
					}
					else
					{
						num = 36;
					}
					break;
				case 77:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 4)
					{
						num = 19;
						break;
					}
					goto IL_0857;
				case 36:
					value = null;
					return;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != (1))
					{
						num = 38;
						break;
					}
					goto IL_0857;
				case 81:
					value.bEvtTrigger = flag;
					goto IL_05d6;
				case 16:
					if (3 <= b)
					{
						num = 47;
						break;
					}
					goto IL_01c8;
				case 15:
					if (6 <= b)
					{
						num = 55;
						break;
					}
					goto IL_065d;
				case 31:
					value._isLocked = flag4;
					goto IL_0236;
				case 30:
					if (6 <= b)
					{
						num = 73;
						break;
					}
					goto IL_0539;
				case 64:
					value._serializeActionClips = serializeActionClips;
					return;
				case 55:
					value._uid = uid;
					goto IL_065d;
				case 58:
					flag2 = value.bConditionTrigger;
					flag3 = value.bOnlyCheckOwner;
					text = value.evt;
					flag = value.bEvtTrigger;
					conditionList = value._condition;
					uid = value._uid;
					id = value._id;
					text2 = value._name;
					active = value._active;
					flag4 = value._isLocked;
					serializeActionClips = value._serializeActionClips;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref conditionList);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out active);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag4);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref serializeActionClips);
					goto IL_0cd7;
				case 79:
					value._active = active;
					goto IL_0bf2;
				case 7:
					value.bConditionTrigger = flag2;
					goto IL_0d17;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out active);
					if (b != 9)
					{
						num = 70;
						break;
					}
					goto IL_0857;
				case 61:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != 7)
					{
						num = 78;
						break;
					}
					goto IL_0857;
				case 66:
					value._name = text2;
					goto IL_0db6;
				case 59:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref conditionList);
					if (b != 5)
					{
						num = 71;
						break;
					}
					goto IL_0857;
				case 28:
					value.evt = text;
					goto IL_0955;
				case 2:
					if (8 <= b)
					{
						num = 66;
						break;
					}
					goto IL_0db6;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != 7)
					{
						num = 39;
						break;
					}
					goto IL_0857;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					if (b != 2)
					{
						num = 63;
						break;
					}
					goto IL_0857;
				case 6:
					value.bConditionTrigger = flag2;
					value.bOnlyCheckOwner = flag3;
					value.evt = text;
					value.bEvtTrigger = flag;
					value._condition = conditionList;
					value._uid = uid;
					value._id = id;
					value._name = text2;
					value._active = active;
					value._isLocked = flag4;
					value._serializeActionClips = serializeActionClips;
					return;
				case 51:
					value._condition = conditionList;
					goto IL_0b35;
				case 3:
					num = ((value != null) ? 58 : 57);
					break;
				case 68:
					if ((1) <= b)
					{
						num = 7;
						break;
					}
					goto IL_0d17;
				case 27:
					value._serializeActionClips = serializeActionClips;
					return;
				case 4:
					if (4 <= b)
					{
						num = 81;
						break;
					}
					goto IL_05d6;
				case 53:
					b2 = (byte)num3;
					num = ((b != b2) ? 14 : 3);
					break;
				case 46:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 64;
						break;
					}
					return;
				case 41:
					value._id = id;
					goto IL_0cbf;
				case 54:
					if (3 <= b)
					{
						num = 28;
						break;
					}
					goto IL_0955;
				case 47:
					value.evt = text;
					goto IL_01c8;
				case 14:
					num = ((b > b2) ? 5 : 13);
					break;
				case 12:
					if (8 <= b)
					{
						num = 20;
						break;
					}
					goto IL_01f4;
				case 67:
					value._isLocked = flag4;
					goto IL_0da0;
				case 23:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 77;
						break;
					}
					goto IL_0857;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref serializeActionClips);
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
					}
					goto IL_0857;
				case 45:
					value = new WwiseSoundTrack();
					num = (MemoryPackSerializer.release ? 68 : 33);
					break;
				case 62:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out active);
					if (b != 9)
					{
						num = 25;
						break;
					}
					goto IL_0857;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref conditionList);
					if (b != 5)
					{
						num = 69;
						break;
					}
					goto IL_0857;
				case 10:
					value.bOnlyCheckOwner = flag3;
					goto IL_0b0c;
				case 63:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 74;
						break;
					}
					goto IL_0857;
				case 33:
					if ((1) <= b)
					{
						num = 52;
						break;
					}
					goto IL_0d4b;
				case 56:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 27;
						break;
					}
					return;
				case 70:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag4);
					if (b != 10)
					{
						num = 42;
						break;
					}
					goto IL_0857;
				case 34:
					num2 = ExprUtility.Multiply((-1698596379), (-1555418321));
					goto IL_0e07;
				case 73:
					value._uid = uid;
					goto IL_0539;
				case 49:
					if (7 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0c5e;
				case 11:
					if (10 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0236;
				case 72:
					num2 = 11;
					goto IL_0e07;
				case 21:
					if (value == null)
					{
						goto IL_07e5;
					}
					goto IL_0cd7;
				case 17:
					value._condition = conditionList;
					goto IL_07c0;
				case 1:
					value._id = id;
					goto IL_0c5e;
				case 32:
					if (10 <= b)
					{
						num = 67;
						break;
					}
					goto IL_0da0;
				case 22:
					value.bOnlyCheckOwner = flag3;
					goto IL_0a10;
				case 52:
					value.bConditionTrigger = flag2;
					goto IL_0d4b;
				case 69:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 6)
					{
						num = 61;
						break;
					}
					goto IL_0857;
				case 13:
					num = ((value == null) ? 0 : 48);
					break;
				case 75:
					{
						if (7 <= b)
						{
							num = 41;
							break;
						}
						goto IL_0cbf;
					}
					IL_07e5:
					num = 45;
					break;
					IL_0c5e:
					num = 2;
					break;
					IL_0e07:
					num3 = num2;
					num = 53;
					break;
					IL_0d4b:
					num = 76;
					break;
					IL_0857:
					num = 21;
					break;
					IL_0a10:
					num = 54;
					break;
					IL_0da0:
					num = 46;
					break;
					IL_01f4:
					num = 50;
					break;
					IL_0b35:
					num = 30;
					break;
					IL_0b0c:
					num = 16;
					break;
					IL_0cbf:
					num = 12;
					break;
					IL_07c0:
					num = 15;
					break;
					IL_05ee:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 43 : 9);
						break;
					}
					goto IL_0857;
					IL_030c:
					num = 80;
					break;
					IL_0bf2:
					num = 11;
					break;
					IL_0955:
					num = 4;
					break;
					IL_0db6:
					num = 8;
					break;
					IL_0d17:
					num = 44;
					break;
					IL_0cd7:
					num = 6;
					break;
					IL_0ce3:
					num = 32;
					break;
					IL_0539:
					num = 49;
					break;
					IL_0236:
					num = 56;
					break;
					IL_065d:
					num = 75;
					break;
					IL_01c8:
					num = 37;
					break;
					IL_05d6:
					num = 35;
					break;
				}
			}
		}
	}
}
