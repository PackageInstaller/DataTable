namespace Game.Base.UniScript.TL
{
	[Attachable(new Type[] { typeof(ActorGroup) })]
	[MemoryPackable(GenerateType.Object)]
	public class ActorActionTrack : ActionTrack, IMemoryPackable<ActorActionTrack>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class ActorActionTrackFormatter : MemoryPackFormatter<ActorActionTrack>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ActorActionTrack value)
			{
				ActorActionTrack.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref ActorActionTrack value)
			{
				ActorActionTrack.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(ActorActionTrack?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		static ActorActionTrack()
		{
			ActorActionTrack.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_4_default;
			__obf_state_4_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<ActionClip>>)(new ListFormatter<ActionClip>()));
				return;
			__obf_state_4_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ActorActionTrack>)(new ActorActionTrackFormatter()));
				goto IL_0079;
			__obf_state_4_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ActorActionTrack[]>)(new ArrayFormatter<ActorActionTrack>()));
				goto IL_0071;
			__obf_state_4_default:
				if (!MemoryPackFormatterProvider.IsRegistered<ActorActionTrack>())
				{
					goto __obf_state_4_5;
				}
				goto IL_0079;
			__obf_state_4_4:
				if (!MemoryPackFormatterProvider.IsRegistered<ActorActionTrack[]>())
				{
					goto __obf_state_4_2;
				}
				goto IL_0071;
			__obf_state_4_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<List<ActionClip>>())
					{
						goto __obf_state_4_0;
					}
					return;
				}
			IL_0079:
				goto __obf_state_4_4;
			IL_0071:
				goto __obf_state_4_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ActorActionTrack? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (11) : ExprUtility.Multiply((-1698596379), (-1555418321)));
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ActorActionTrack? value)
		{
			int num = 81;
			List<ActionClip> serializeActionClips = default;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			bool flag3 = default;
			ConditionList condition = default;
			bool active = default;
			bool flag4 = default;
			bool flag2 = default;
			int uid = default;
			bool flag = default;
			int id = default;
			string text = default;
			string text2 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 77:
					value._serializeActionClips = serializeActionClips;
					return;
				case 58:
					value._serializeActionClips = serializeActionClips;
					return;
				case 0:
					if (9 <= b)
					{
						num = 26;
						break;
					}
					goto IL_086d;
				case 19:
					b2 = (byte)num3;
					num = ((b != b2) ? 11 : 6);
					break;
				case 34:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 36;
						break;
					}
					goto IL_0b5a;
				case 36:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 76;
						break;
					}
					goto IL_0b5a;
				case 32:
					value._condition = condition;
					goto IL_0b7e;
				case 11:
					num = ((b > b2) ? 62 : 24);
					break;
				case 15:
					value._active = active;
					goto IL_09f6;
				case 35:
					if (6 <= b)
					{
						num = 64;
						break;
					}
					goto IL_0d1e;
				case 62:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(ActorActionTrack)), ((b2)), ((b)));
					return;
				case 74:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != 10)
					{
						num = 60;
						break;
					}
					goto IL_0b5a;
				case 61:
					value.bConditionTrigger = flag2;
					goto IL_060b;
				case 46:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != 4)
					{
						num = 29;
						break;
					}
					goto IL_0b5a;
				case 9:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 6)
					{
						num = 43;
						break;
					}
					goto IL_0b5a;
				case 49:
					if (2 <= b)
					{
						num = 75;
						break;
					}
					goto IL_0b96;
				case 56:
					if (9 <= b)
					{
						num = 15;
						break;
					}
					goto IL_09f6;
				case 5:
					flag2 = (byte)(0) != 0;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					text = null;
					flag3 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					condition = null;
					uid = 0;
					id = 0;
					text2 = null;
					active = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag4 = (byte)(0) != 0;
					serializeActionClips = null;
					goto IL_07e1;
				case 67:
					if (6 <= b)
					{
						num = 7;
						break;
					}
					goto IL_08c3;
				case 48:
					flag2 = value.bConditionTrigger;
					flag = value.bOnlyCheckOwner;
					text = value.evt;
					flag3 = value.bEvtTrigger;
					condition = value._condition;
					uid = value._uid;
					id = value._id;
					text2 = value._name;
					active = value._active;
					flag4 = value._isLocked;
					serializeActionClips = value._serializeActionClips;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(ConditionList?*)((UIntPtr)(&condition)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&active)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<ActionClip>?*)((UIntPtr)(&serializeActionClips)));
					goto IL_0a4c;
				case 12:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<ActionClip>?*)((UIntPtr)(&serializeActionClips)));
					ExprUtility.Multiply((-1698596379), (-1555418321));
					goto IL_0b5a;
				case 13:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 46;
						break;
					}
					goto IL_0b5a;
				case 26:
					value._active = active;
					goto IL_086d;
				case 68:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 28;
						break;
					}
					goto IL_0c21;
				case 41:
					value.bOnlyCheckOwner = flag;
					goto IL_07c9;
				case 51:
					value.evt = text;
					goto IL_076c;
				case 57:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 12;
						break;
					}
					goto IL_0b5a;
				case 64:
					value._uid = uid;
					goto IL_0d1e;
				case 50:
					value._id = id;
					goto IL_09ea;
				case 78:
					if (8 <= b)
					{
						num = 4;
						break;
					}
					goto IL_0987;
				case 70:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&active)));
					if (b != 9)
					{
						num = 57;
						break;
					}
					goto IL_0b5a;
				case 18:
					value.bEvtTrigger = flag3;
					goto IL_0821;
				case 76:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(ConditionList?*)((UIntPtr)(&condition)));
					if (b != 5)
					{
						num = 25;
						break;
					}
					goto IL_0b5a;
				case 28:
					value.bEvtTrigger = flag3;
					goto IL_0c21;
				case 6:
					num = ((value == null) ? 44 : 48);
					break;
				case 37:
					value = new ActorActionTrack();
					num = ((!MemoryPackSerializer.release) ? 23 : 63);
					break;
				case 80:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != 7)
					{
						num = 17;
						break;
					}
					goto IL_0b5a;
				case 71:
					value = null;
					return;
				case 45:
					if (11 <= b)
					{
						num = 77;
						break;
					}
					return;
				case 38:
					value.evt = text;
					goto IL_07d5;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 10 : 14);
					}
					else
					{
						num = 71;
					}
					break;
				case 8:
					value._condition = condition;
					goto IL_0a40;
				case 42:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 2)
					{
						num = 34;
						break;
					}
					goto IL_0b5a;
				case 55:
					value._isLocked = flag4;
					goto IL_0dca;
				case 33:
					if (3 <= b)
					{
						num = 38;
						break;
					}
					goto IL_07d5;
				case 73:
					if (2 <= b)
					{
						num = 41;
						break;
					}
					goto IL_07c9;
				case 10:
					num2 = 11;
					goto IL_0e43;
				case 40:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 2)
					{
						num = 13;
						break;
					}
					goto IL_0b5a;
				case 25:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 6)
					{
						num = 80;
						break;
					}
					goto IL_0b5a;
				case 14:
					num2 = ExprUtility.Multiply((-1698596379), (-1555418321));
					goto IL_0e43;
				case 31:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&active)));
					if (b != 9)
					{
						num = 74;
						break;
					}
					goto IL_0b5a;
				case 22:
					flag2 = value.bConditionTrigger;
					flag = value.bOnlyCheckOwner;
					text = value.evt;
					flag3 = value.bEvtTrigger;
					condition = value._condition;
					uid = value._uid;
					id = value._id;
					text2 = value._name;
					active = value._active;
					flag4 = value._isLocked;
					serializeActionClips = value._serializeActionClips;
					goto IL_07e1;
				case 69:
					if (11 <= b)
					{
						num = 58;
						break;
					}
					return;
				case 23:
					if ((1) <= b)
					{
						num = 54;
						break;
					}
					goto IL_0911;
				case 63:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 61;
						break;
					}
					goto IL_060b;
				case 3:
					value._isLocked = flag4;
					goto IL_08cf;
				case 72:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != (1))
					{
						num = 42;
						break;
					}
					goto IL_0b5a;
				case 17:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 8)
					{
						num = 70;
						break;
					}
					goto IL_0b5a;
				case 1:
					value.bConditionTrigger = flag2;
					value.bOnlyCheckOwner = flag;
					value.evt = text;
					value.bEvtTrigger = flag3;
					value._condition = condition;
					value._uid = uid;
					value._id = id;
					value._name = text2;
					value._active = active;
					value._isLocked = flag4;
					value._serializeActionClips = serializeActionClips;
					return;
				case 60:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<ActionClip>?*)((UIntPtr)(&serializeActionClips)));
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
					}
					goto IL_0b5a;
				case 79:
					if (8 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0b66;
				case 27:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 3;
						break;
					}
					goto IL_08cf;
				case 54:
					value.bConditionTrigger = flag2;
					goto IL_0911;
				case 44:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&flag2)), out *(bool*)((UIntPtr)(&flag)));
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					condition = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<ConditionList>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out *(int*)((UIntPtr)(&uid)), out *(int*)((UIntPtr)(&id)));
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&active)), out *(bool*)((UIntPtr)(&flag4)));
					serializeActionClips = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<List<ActionClip>>();
					goto IL_0a0e;
				case 21:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != (1))
					{
						num = 40;
						break;
					}
					goto IL_0b5a;
				case 24:
					num = ((value != null) ? 22 : 5);
					break;
				case 52:
					if (4 <= b)
					{
						num = 18;
						break;
					}
					goto IL_0821;
				case 66:
					if (5 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0b7e;
				case 59:
					if (7 <= b)
					{
						num = 53;
						break;
					}
					goto IL_082d;
				case 39:
					if (10 <= b)
					{
						num = 55;
						break;
					}
					goto IL_0dca;
				case 30:
					if (value == null)
					{
						goto IL_0a0e;
					}
					goto IL_0a4c;
				case 20:
					if (7 <= b)
					{
						num = 50;
						break;
					}
					goto IL_09ea;
				case 2:
					value._name = text2;
					goto IL_0b66;
				case 75:
					value.bOnlyCheckOwner = flag;
					goto IL_0b96;
				case 43:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != 7)
					{
						num = 65;
						break;
					}
					goto IL_0b5a;
				case 65:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 8)
					{
						num = 31;
						break;
					}
					goto IL_0b5a;
				case 7:
					value._uid = uid;
					goto IL_08c3;
				case 47:
					if (3 <= b)
					{
						num = 51;
						break;
					}
					goto IL_076c;
				case 4:
					value._name = text2;
					goto IL_0987;
				case 29:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(ConditionList?*)((UIntPtr)(&condition)));
					if (b != 5)
					{
						num = 9;
						break;
					}
					goto IL_0b5a;
				case 16:
					if (5 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0a40;
				case 53:
					{
						value._id = id;
						goto IL_082d;
					}
					IL_076c:
					num = 52;
					break;
					IL_07c9:
					num = 33;
					break;
					IL_09f6:
					num = 39;
					break;
					IL_0c21:
					num = 16;
					break;
					IL_082d:
					num = 79;
					break;
					IL_0a0e:
					num = 37;
					break;
					IL_0a4c:
					num = 1;
					break;
					IL_0b66:
					num = 56;
					break;
					IL_086d:
					num = 27;
					break;
					IL_08c3:
					num = 59;
					break;
					IL_08cf:
					num = 45;
					break;
					IL_07e1:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 21 : 72);
						break;
					}
					goto IL_0b5a;
					IL_0911:
					num = 73;
					break;
					IL_0b7e:
					num = 35;
					break;
					IL_0e43:
					num3 = num2;
					num = 19;
					break;
					IL_0dca:
					num = 69;
					break;
					IL_0a40:
					num = 67;
					break;
					IL_0b96:
					num = 47;
					break;
					IL_07d5:
					num = 68;
					break;
					IL_060b:
					num = 49;
					break;
					IL_0b5a:
					num = 30;
					break;
					IL_0821:
					num = 66;
					break;
					IL_0d1e:
					num = 20;
					break;
					IL_0987:
					num = 0;
					break;
					IL_09ea:
					num = 78;
					break;
				}
			}
		}
	}
}
