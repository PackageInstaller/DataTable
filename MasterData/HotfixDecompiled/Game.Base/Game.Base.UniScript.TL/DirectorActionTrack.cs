namespace Game.Base.UniScript.TL
{
	[Attachable(new Type[] { typeof(DirectorGroup) })]
	[MemoryPackable(GenerateType.Object)]
	public class DirectorActionTrack : ActionTrack, IMemoryPackable<DirectorActionTrack>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class DirectorActionTrackFormatter : MemoryPackFormatter<DirectorActionTrack>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DirectorActionTrack value)
			{
				DirectorActionTrack.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref DirectorActionTrack value)
			{
				DirectorActionTrack.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(DirectorActionTrack?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		static DirectorActionTrack()
		{
			DirectorActionTrack.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!MemoryPackFormatterProvider.IsRegistered<List<ActionClip>>())
					{
						num = 4;
						continue;
					}
					return;
				case 0:
					if (!MemoryPackFormatterProvider.IsRegistered<DirectorActionTrack[]>())
					{
						num = 1;
						continue;
					}
					break;
				case 4:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<ActionClip>>)(new ListFormatter<ActionClip>()));
					return;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<DirectorActionTrack>())
					{
						num = 3;
						continue;
					}
					goto IL_009e;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<DirectorActionTrack>)(new DirectorActionTrackFormatter()));
					goto IL_009e;
				case 1:
					{
						MemoryPackFormatterProvider.Register((MemoryPackFormatter<DirectorActionTrack[]>)(new ArrayFormatter<DirectorActionTrack>()));
						break;
					}
					IL_009e:
					num = 0;
					continue;
				}
				num = 2;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DirectorActionTrack? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref DirectorActionTrack? value)
		{
			int num = 43;
			bool flag4 = default;
			byte b = default;
			bool flag3 = default;
			bool active = default;
			ConditionList condition = default;
			int id = default;
			int uid = default;
			bool flag = default;
			bool flag2 = default;
			string text2 = default;
			List<ActionClip> serializeActionClips = default;
			string text = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 9:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != 10)
					{
						num = 7;
						break;
					}
					goto IL_040b;
				case 77:
					value.bConditionTrigger = flag3;
					goto IL_06b0;
				case 41:
					num = ((value == null) ? 24 : 30);
					break;
				case 12:
					num = ((value != null) ? 11 : 37);
					break;
				case 58:
					if (2 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0e0a;
				case 62:
					if (8 <= b)
					{
						num = 16;
						break;
					}
					goto IL_0c66;
				case 45:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&active)));
					if (b != 9)
					{
						num = 9;
						break;
					}
					goto IL_040b;
				case 73:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(ConditionList?*)((UIntPtr)(&condition)));
					if (b != 5)
					{
						num = 36;
						break;
					}
					goto IL_040b;
				case 72:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 8)
					{
						num = 18;
						break;
					}
					goto IL_040b;
				case 64:
					value._active = active;
					goto IL_0283;
				case 57:
					if (3 <= b)
					{
						num = 29;
						break;
					}
					goto IL_05b5;
				case 50:
					value._id = id;
					goto IL_0b01;
				case 66:
					value._uid = uid;
					goto IL_0b19;
				case 25:
					if ((1) <= b)
					{
						num = 32;
						break;
					}
					goto IL_0455;
				case 28:
					if (value == null)
					{
						goto IL_0877;
					}
					goto IL_0ab3;
				case 11:
					flag3 = value.bConditionTrigger;
					flag = value.bOnlyCheckOwner;
					text = value.evt;
					flag2 = value.bEvtTrigger;
					condition = value._condition;
					uid = value._uid;
					id = value._id;
					text2 = value._name;
					active = value._active;
					flag4 = value._isLocked;
					serializeActionClips = value._serializeActionClips;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(ConditionList?*)((UIntPtr)(&condition)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&active)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<ActionClip>?*)((UIntPtr)(&serializeActionClips)));
					goto IL_0ab3;
				case 1:
					if (9 <= b)
					{
						num = 64;
						break;
					}
					goto IL_0283;
				case 51:
					if (10 <= b)
					{
						num = 55;
						break;
					}
					goto IL_09b1;
				case 53:
					if (6 <= b)
					{
						num = 66;
						break;
					}
					goto IL_0b19;
				case 33:
					b2 = (byte)num3;
					num = ((b != b2) ? 23 : 12);
					break;
				case 32:
					value.bConditionTrigger = flag3;
					goto IL_0455;
				case 17:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 6)
					{
						num = 21;
						break;
					}
					goto IL_040b;
				case 18:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&active)));
					if (b != 9)
					{
						num = 80;
						break;
					}
					goto IL_040b;
				case 7:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<ActionClip>?*)((UIntPtr)(&serializeActionClips)));
					if (b != 11)
					{
					}
					goto IL_040b;
				case 26:
					if (8 <= b)
					{
						num = 65;
						break;
					}
					goto IL_06e7;
				case 29:
					value.evt = text;
					goto IL_05b5;
				case 81:
					value._uid = uid;
					goto IL_0527;
				case 15:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 2)
					{
						num = 63;
						break;
					}
					goto IL_040b;
				case 39:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 2;
						break;
					}
					goto IL_0449;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 68 : 71);
					}
					else
					{
						num = 60;
					}
					break;
				case 6:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 15;
						break;
					}
					goto IL_040b;
				case 56:
					if (10 <= b)
					{
						num = 52;
						break;
					}
					goto IL_04c9;
				case 54:
					if (7 <= b)
					{
						num = 50;
						break;
					}
					goto IL_0b01;
				case 30:
					flag3 = value.bConditionTrigger;
					flag = value.bOnlyCheckOwner;
					text = value.evt;
					flag2 = value.bEvtTrigger;
					condition = value._condition;
					uid = value._uid;
					id = value._id;
					text2 = value._name;
					active = value._active;
					flag4 = value._isLocked;
					serializeActionClips = value._serializeActionClips;
					goto IL_056e;
				case 71:
					num2 = ExprUtility.Multiply((-1698596379), (-1555418321));
					goto IL_0e16;
				case 16:
					value._name = text2;
					goto IL_0c66;
				case 52:
					value._isLocked = flag4;
					goto IL_04c9;
				case 78:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != 7)
					{
						num = 38;
						break;
					}
					goto IL_040b;
				case 44:
					value.bConditionTrigger = flag3;
					value.bOnlyCheckOwner = flag;
					value.evt = text;
					value.bEvtTrigger = flag2;
					value._condition = condition;
					value._uid = uid;
					value._id = id;
					value._name = text2;
					value._active = active;
					value._isLocked = flag4;
					value._serializeActionClips = serializeActionClips;
					return;
				case 23:
					num = ((b > b2) ? 42 : 41);
					break;
				case 35:
					if (9 <= b)
					{
						num = 79;
						break;
					}
					goto IL_091a;
				case 3:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 34;
						break;
					}
					goto IL_040b;
				case 76:
					if ((1) <= b)
					{
						num = 77;
						break;
					}
					goto IL_06b0;
				case 20:
					value.bOnlyCheckOwner = flag;
					goto IL_0af5;
				case 0:
					if (3 <= b)
					{
						num = 69;
						break;
					}
					goto IL_0c13;
				case 31:
					value = new DirectorActionTrack();
					num = ((!MemoryPackSerializer.release) ? 25 : 76);
					break;
				case 46:
					value._serializeActionClips = serializeActionClips;
					return;
				case 69:
					value.evt = text;
					goto IL_0c13;
				case 63:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 10;
						break;
					}
					goto IL_040b;
				case 36:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 6)
					{
						num = 78;
						break;
					}
					goto IL_040b;
				case 70:
					if (2 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0af5;
				case 47:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<ActionClip>?*)((UIntPtr)(&serializeActionClips)));
					ExprUtility.Multiply((-1698596379), (-1555418321));
					goto IL_040b;
				case 2:
					value.bEvtTrigger = flag2;
					goto IL_0449;
				case 61:
					if (11 <= b)
					{
						num = 27;
						break;
					}
					return;
				case 24:
					flag3 = (byte)(0) != 0;
					flag = (byte)(0) != 0;
					text = null;
					flag2 = (byte)(0) != 0;
					condition = null;
					uid = ExprUtility.Multiply((-1691519837), (0));
					id = 0;
					text2 = null;
					active = (byte)(0) != 0;
					flag4 = (byte)(0) != 0;
					serializeActionClips = null;
					goto IL_056e;
				case 4:
					value._id = id;
					goto IL_01c7;
				case 79:
					value._active = active;
					goto IL_091a;
				case 67:
					if (7 <= b)
					{
						num = 4;
						break;
					}
					goto IL_01c7;
				case 40:
					if (6 <= b)
					{
						num = 81;
						break;
					}
					goto IL_0527;
				case 60:
					value = null;
					return;
				case 49:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(ConditionList?*)((UIntPtr)(&condition)));
					if (b != 5)
					{
						num = 17;
						break;
					}
					goto IL_040b;
				case 8:
					if (11 <= b)
					{
						num = 46;
						break;
					}
					return;
				case 80:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 47;
						break;
					}
					goto IL_040b;
				case 65:
					value._name = text2;
					goto IL_06e7;
				case 38:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 8)
					{
						num = 45;
						break;
					}
					goto IL_040b;
				case 22:
					if (4 <= b)
					{
						num = 13;
						break;
					}
					goto IL_02de;
				case 55:
					value._isLocked = flag4;
					goto IL_09b1;
				case 21:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != 7)
					{
						num = 72;
						break;
					}
					goto IL_040b;
				case 59:
					value._condition = condition;
					goto IL_078d;
				case 19:
					value._condition = condition;
					goto IL_07a7;
				case 75:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != (1))
					{
						num = 48;
						break;
					}
					goto IL_040b;
				case 13:
					value.bEvtTrigger = flag2;
					goto IL_02de;
				case 27:
					value._serializeActionClips = serializeActionClips;
					return;
				case 74:
					if (5 <= b)
					{
						num = 59;
						break;
					}
					goto IL_078d;
				case 42:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(DirectorActionTrack)), ((b2)), ((b)));
					return;
				case 68:
					num2 = 11;
					goto IL_0e16;
				case 34:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 4)
					{
						num = 49;
						break;
					}
					goto IL_040b;
				case 37:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&flag3)), out *(bool*)((UIntPtr)(&flag)));
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					condition = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<ConditionList>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out *(int*)((UIntPtr)(&uid)), out *(int*)((UIntPtr)(&id)));
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&active)), out *(bool*)((UIntPtr)(&flag4)));
					serializeActionClips = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<List<ActionClip>>();
					goto IL_0877;
				case 10:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 4)
					{
						num = 73;
						break;
					}
					goto IL_040b;
				case 48:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 2)
					{
						num = 3;
						break;
					}
					goto IL_040b;
				case 5:
					value.bOnlyCheckOwner = flag;
					goto IL_0e0a;
				case 14:
					{
						if (5 <= b)
						{
							num = 19;
							break;
						}
						goto IL_07a7;
					}
					IL_06b0:
					num = 70;
					break;
					IL_06e7:
					num = 35;
					break;
					IL_07a7:
					num = 53;
					break;
					IL_078d:
					num = 40;
					break;
					IL_02de:
					num = 14;
					break;
					IL_01c7:
					num = 62;
					break;
					IL_0c66:
					num = 1;
					break;
					IL_09b1:
					num = 61;
					break;
					IL_040b:
					num = 28;
					break;
					IL_0c13:
					num = 39;
					break;
					IL_0af5:
					num = 0;
					break;
					IL_0ab3:
					num = 44;
					break;
					IL_0877:
					num = 31;
					break;
					IL_091a:
					num = 51;
					break;
					IL_0e0a:
					num = 57;
					break;
					IL_0455:
					num = 58;
					break;
					IL_0e16:
					num3 = num2;
					num = 33;
					break;
					IL_056e:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 6 : 75);
						break;
					}
					goto IL_040b;
					IL_0b19:
					num = 54;
					break;
					IL_0b01:
					num = 26;
					break;
					IL_04c9:
					num = 8;
					break;
					IL_05b5:
					num = 22;
					break;
					IL_0283:
					num = 56;
					break;
					IL_0449:
					num = 74;
					break;
					IL_0527:
					num = 67;
					break;
				}
			}
		}
	}
}
