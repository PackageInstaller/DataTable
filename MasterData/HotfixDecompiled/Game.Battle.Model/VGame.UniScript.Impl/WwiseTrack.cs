namespace VGame.UniScript.Impl
{
	[Name("Wwise Track", 0)]
	[Attachable(new System.Type[] { typeof(ActorGroup) })]
	[MemoryPackable(GenerateType.Object)]
	public class WwiseTrack : ActorActionTrack, IMemoryPackable<WwiseTrack>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class WwiseTrackFormatter : MemoryPackFormatter<WwiseTrack>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref WwiseTrack value)
			{
				WwiseTrack.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref WwiseTrack value)
			{
				WwiseTrack.Deserialize(ref reader, ref value);
			}
		}

		static WwiseTrack()
		{
			WwiseTrack.RegisterFormatter();
		}

		[Preserve]
		public new static void RegisterFormatter()
		{
						goto __obf_state_2374_default;
			__obf_state_2374_default:
				if (!MemoryPackFormatterProvider.IsRegistered<WwiseTrack>())
				{
					goto __obf_state_2374_3;
				}
				goto IL_006b;
			__obf_state_2374_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<ActionClip>>)(new ListFormatter<ActionClip>()));
				return;
			__obf_state_2374_2:
				if (!MemoryPackFormatterProvider.IsRegistered<List<ActionClip>>())
				{
					goto __obf_state_2374_0;
				}
				return;
			__obf_state_2374_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<WwiseTrack[]>)(new ArrayFormatter<WwiseTrack>()));
				goto IL_0063;
			__obf_state_2374_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<WwiseTrack>)(new WwiseTrackFormatter()));
				goto IL_006b;
			__obf_state_2374_4:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<WwiseTrack[]>())
					{
						goto __obf_state_2374_1;
					}
					goto IL_0063;
				}
			IL_0063:
				goto __obf_state_2374_2;
			IL_006b:
				goto __obf_state_2374_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref WwiseTrack? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref WwiseTrack? value)
		{
			int num = 64;
			List<ActionClip> serializeActionClips = default;
			int uid = default;
			byte b = default;
			bool flag = default;
			bool flag2 = default;
			bool flag3 = default;
			ConditionList conditionList = default;
			int id = default;
			bool active = default;
			bool flag4 = default;
			string text = default;
			string text2 = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 13:
					value._serializeActionClips = serializeActionClips;
					return;
				case 71:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 6)
					{
						num = 6;
						break;
					}
					goto IL_0aac;
				case 2:
					flag = value.bConditionTrigger;
					flag2 = value.bOnlyCheckOwner;
					text = value.evt;
					flag3 = value.bEvtTrigger;
					conditionList = value._condition;
					uid = value._uid;
					id = value._id;
					text2 = value._name;
					active = value._active;
					flag4 = value._isLocked;
					serializeActionClips = value._serializeActionClips;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref conditionList);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out active);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag4);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref serializeActionClips);
					goto IL_0790;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != 7)
					{
						num = 29;
						break;
					}
					goto IL_0aac;
				case 81:
					if (value == null)
					{
						goto IL_058d;
					}
					goto IL_0790;
				case 31:
					if (2 <= b)
					{
						num = 38;
						break;
					}
					goto IL_083f;
				case 18:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 1;
						break;
					}
					goto IL_0aac;
				case 74:
					value.bEvtTrigger = flag3;
					goto IL_0304;
				case 16:
					value._id = id;
					goto IL_05fe;
				case 52:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 79;
						break;
					}
					goto IL_0696;
				case 59:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 2)
					{
						num = 18;
						break;
					}
					goto IL_0aac;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != 7)
					{
						num = 77;
						break;
					}
					goto IL_0aac;
				case 75:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref conditionList);
					if (b != 5)
					{
						num = 30;
						break;
					}
					goto IL_0aac;
				case 51:
					flag = (byte)(0) != 0;
					flag2 = (byte)(0) != 0;
					text = null;
					flag3 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					conditionList = null;
					uid = 0;
					id = ExprUtility.Multiply((-1691519837), (0));
					text2 = null;
					active = (byte)(0) != 0;
					flag4 = (byte)(0) != 0;
					serializeActionClips = null;
					goto IL_094d;
				case 12:
					if (6 <= b)
					{
						num = 68;
						break;
					}
					goto IL_079c;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = ((!MemoryPackSerializer.release) ? 70 : 34);
					}
					else
					{
						num = 65;
					}
					break;
				case 44:
					value.evt = text;
					goto IL_0a6c;
				case 79:
					value.bConditionTrigger = flag;
					goto IL_0696;
				case 8:
					value._uid = uid;
					goto IL_048d;
				case 29:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 8)
					{
						num = 5;
						break;
					}
					goto IL_0aac;
				case 77:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 8)
					{
						num = 22;
						break;
					}
					goto IL_0aac;
				case 45:
					if (2 <= b)
					{
						num = 63;
						break;
					}
					goto IL_0c25;
				case 0:
					if (9 <= b)
					{
						num = 72;
						break;
					}
					goto IL_0171;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref conditionList);
					if (b != 5)
					{
						num = 71;
						break;
					}
					goto IL_0aac;
				case 41:
					if (11 <= b)
					{
						num = 14;
						break;
					}
					return;
				case 72:
					value._active = active;
					goto IL_0171;
				case 58:
					value.bConditionTrigger = flag;
					goto IL_0833;
				case 27:
					value.evt = text;
					goto IL_02a8;
				case 73:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 78;
						break;
					}
					goto IL_07a8;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != (1))
					{
						num = 59;
						break;
					}
					goto IL_0aac;
				case 35:
					if (8 <= b)
					{
						num = 15;
						break;
					}
					goto IL_0667;
				case 69:
					value._isLocked = flag4;
					goto IL_0b47;
				case 63:
					value.bOnlyCheckOwner = flag2;
					goto IL_0c25;
				case 26:
					num = ((value != null) ? 2 : 66);
					break;
				case 39:
					b2 = (byte)num3;
					num = ((b == b2) ? 26 : 37);
					break;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					if (b != 4)
					{
						num = 75;
						break;
					}
					goto IL_0aac;
				case 40:
					value.bConditionTrigger = flag;
					value.bOnlyCheckOwner = flag2;
					value.evt = text;
					value.bEvtTrigger = flag3;
					value._condition = conditionList;
					value._uid = uid;
					value._id = id;
					value._name = text2;
					value._active = active;
					value._isLocked = flag4;
					value._serializeActionClips = serializeActionClips;
					return;
				case 60:
					value._condition = conditionList;
					goto IL_02b4;
				case 46:
					flag = value.bConditionTrigger;
					flag2 = value.bOnlyCheckOwner;
					text = value.evt;
					flag3 = value.bEvtTrigger;
					conditionList = value._condition;
					uid = value._uid;
					id = value._id;
					text2 = value._name;
					active = value._active;
					flag4 = value._isLocked;
					serializeActionClips = value._serializeActionClips;
					goto IL_094d;
				case 56:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != (1))
					{
						num = 28;
						break;
					}
					goto IL_0aac;
				case 42:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 43;
						break;
					}
					goto IL_0aac;
				case 38:
					value.bOnlyCheckOwner = flag2;
					goto IL_083f;
				case 61:
					if (10 <= b)
					{
						num = 69;
						break;
					}
					goto IL_0b47;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref serializeActionClips);
					if (b != 11)
					{
					}
					goto IL_0aac;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out active);
					if (b != 9)
					{
						num = 36;
						break;
					}
					goto IL_0aac;
				case 24:
					if (3 <= b)
					{
						num = 27;
						break;
					}
					goto IL_02a8;
				case 20:
					if (7 <= b)
					{
						num = 11;
						break;
					}
					goto IL_0c87;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 2)
					{
						num = 42;
						break;
					}
					goto IL_0aac;
				case 62:
					value.bEvtTrigger = flag3;
					goto IL_0ce4;
				case 48:
					if (5 <= b)
					{
						num = 50;
						break;
					}
					goto IL_015b;
				case 37:
					num = ((b <= b2) ? 53 : 3);
					break;
				case 47:
					value._active = active;
					goto IL_0b6b;
				case 78:
					value._isLocked = flag4;
					goto IL_07a8;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					if (b != 4)
					{
						num = 4;
						break;
					}
					goto IL_0aac;
				case 32:
					value._name = text2;
					goto IL_0ade;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag4);
					if (b != 10)
					{
						num = 19;
						break;
					}
					goto IL_0aac;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out active);
					if (b != 9)
					{
						num = 21;
						break;
					}
					goto IL_0aac;
				case 65:
					value = null;
					return;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 6)
					{
						num = 33;
						break;
					}
					goto IL_0aac;
				case 15:
					value._name = text2;
					goto IL_0667;
				case 14:
					value._serializeActionClips = serializeActionClips;
					return;
				case 68:
					value._uid = uid;
					goto IL_079c;
				case 7:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 74;
						break;
					}
					goto IL_0304;
				case 3:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(WwiseTrack)), ((b2)), ((b)));
					return;
				case 67:
					if (7 <= b)
					{
						num = 16;
						break;
					}
					goto IL_05fe;
				case 54:
					if (5 <= b)
					{
						num = 60;
						break;
					}
					goto IL_02b4;
				case 57:
					if (9 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0b6b;
				case 55:
					if (6 <= b)
					{
						num = 8;
						break;
					}
					goto IL_048d;
				case 11:
					value._id = id;
					goto IL_0c87;
				case 49:
					if (8 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0ade;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag4);
					if (b != 10)
					{
						num = 17;
						break;
					}
					goto IL_0aac;
				case 80:
					if ((1) <= b)
					{
						num = 58;
						break;
					}
					goto IL_0833;
				case 9:
					if (3 <= b)
					{
						num = 44;
						break;
					}
					goto IL_0a6c;
				case 53:
					num = ((value != null) ? 46 : 51);
					break;
				case 34:
					num2 = 11;
					goto IL_0dfe;
				case 25:
					value = new WwiseTrack();
					num = (MemoryPackSerializer.release ? 80 : 52);
					break;
				case 76:
					if (4 <= b)
					{
						num = 62;
						break;
					}
					goto IL_0ce4;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref serializeActionClips);
					_ = 11;
					goto IL_0aac;
				case 50:
					value._condition = conditionList;
					goto IL_015b;
				case 70:
					num2 = 11;
					goto IL_0dfe;
				case 10:
					if (11 <= b)
					{
						num = 13;
						break;
					}
					return;
				case 66:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out flag, out flag2);
						text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
						conditionList = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<ConditionList>();
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out uid, out id);
						text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out active, out flag4);
						serializeActionClips = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<ActionClip>>();
						goto IL_058d;
					}
					IL_0790:
					num = 40;
					break;
					IL_0dfe:
					num3 = num2;
					num = 39;
					break;
					IL_0696:
					num = 31;
					break;
					IL_0171:
					num = 73;
					break;
					IL_0c25:
					num = 24;
					break;
					IL_05fe:
					num = 35;
					break;
					IL_048d:
					num = 67;
					break;
					IL_0a6c:
					num = 7;
					break;
					IL_0ade:
					num = 57;
					break;
					IL_0b6b:
					num = 61;
					break;
					IL_0304:
					num = 54;
					break;
					IL_015b:
					num = 55;
					break;
					IL_0ce4:
					num = 48;
					break;
					IL_0c87:
					num = 49;
					break;
					IL_079c:
					num = 20;
					break;
					IL_094d:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 56 : 23);
						break;
					}
					goto IL_0aac;
					IL_083f:
					num = 9;
					break;
					IL_02b4:
					num = 12;
					break;
					IL_058d:
					num = 25;
					break;
					IL_0b47:
					num = 10;
					break;
					IL_0aac:
					num = 81;
					break;
					IL_0667:
					num = 0;
					break;
					IL_07a8:
					num = 41;
					break;
					IL_02a8:
					num = 76;
					break;
					IL_0833:
					num = 45;
					break;
				}
			}
		}
	}
}
