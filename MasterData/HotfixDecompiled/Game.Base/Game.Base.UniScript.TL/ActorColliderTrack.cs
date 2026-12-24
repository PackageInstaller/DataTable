namespace Game.Base.UniScript.TL
{
	[Name("碰状框轨道", 0)]
	[Attachable(new Type[] { typeof(ActorGroup) })]
	[MemoryPackable(GenerateType.Object)]
	public class ActorColliderTrack : ActorActionTrack, IMemoryPackable<ActorColliderTrack>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class ActorColliderTrackFormatter : MemoryPackFormatter<ActorColliderTrack>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ActorColliderTrack value)
			{
				ActorColliderTrack.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref ActorColliderTrack value)
			{
				ActorColliderTrack.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(ActorColliderTrack?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("ehc")]
		[MemoryPackOrder(20)]
		public bool enableHurtCollider;

		static ActorColliderTrack()
		{
			ActorColliderTrack.RegisterFormatter();
		}

		[Preserve]
		public new static void RegisterFormatter()
		{
						goto __obf_state_5_default;
			__obf_state_5_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ActorColliderTrack[]>)(new ArrayFormatter<ActorColliderTrack>()));
				goto IL_004d;
			__obf_state_5_4:
				if (!MemoryPackFormatterProvider.IsRegistered<ActorColliderTrack[]>())
				{
					goto __obf_state_5_2;
				}
				goto IL_004d;
			__obf_state_5_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ActorColliderTrack>)(new ActorColliderTrackFormatter()));
				goto IL_0045;
			__obf_state_5_default:
				if (!MemoryPackFormatterProvider.IsRegistered<ActorColliderTrack>())
				{
					goto __obf_state_5_5;
				}
				goto IL_0045;
			__obf_state_5_3:
				if (!MemoryPackFormatterProvider.IsRegistered<List<ActionClip>>())
				{
					goto __obf_state_5_0;
				}
				return;
			__obf_state_5_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<ActionClip>>)(new ListFormatter<ActionClip>()));
					return;
				}
			IL_004d:
				goto __obf_state_5_3;
			IL_0045:
				goto __obf_state_5_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ActorColliderTrack? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Xor((-2121671537), (-2121671549)) : ExprUtility.Xor((-2121671537), (-2121671549)));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.bConditionTrigger, in value.bOnlyCheckOwner);
			writer.WriteString(value.evt);
			writer.WriteUnmanaged(in value.bEvtTrigger);
			writer.WritePackable(in value._condition);
			writer.WriteUnmanaged(in value._uid, in value._id);
			writer.WriteString(value._name);
			writer.WriteUnmanaged(in value._active, in value._isLocked);
			writer.WriteValue(in value._serializeActionClips);
			writer.WriteUnmanaged(in value.enableHurtCollider);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ActorColliderTrack? value)
		{
			int num = 42;
			byte b = default;
			bool flag2 = default;
			int id = default;
			bool flag3 = default;
			bool flag5 = default;
			ConditionList condition = default;
			int uid = default;
			string text = default;
			bool active = default;
			bool flag = default;
			List<ActionClip> serializeActionClips = default;
			bool flag4 = default;
			string text2 = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 40:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 8)
					{
						num = 46;
						break;
					}
					goto IL_031c;
				case 65:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 83;
						break;
					}
					goto IL_031c;
				case 37:
					value._id = id;
					goto IL_0616;
				case 54:
					if (5 <= b)
					{
						num = 35;
						break;
					}
					goto IL_041b;
				case 22:
					flag3 = value.bConditionTrigger;
					flag5 = value.bOnlyCheckOwner;
					text2 = value.evt;
					flag2 = value.bEvtTrigger;
					condition = value._condition;
					uid = value._uid;
					id = value._id;
					text = value._name;
					active = value._active;
					flag = value._isLocked;
					serializeActionClips = value._serializeActionClips;
					flag4 = value.enableHurtCollider;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(ConditionList?*)((UIntPtr)(&condition)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&active)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<ActionClip>?*)((UIntPtr)(&serializeActionClips)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					goto IL_0bb5;
				case 31:
					num3 = 12;
					goto IL_0f4f;
				case 66:
					value = new ActorColliderTrack();
					num = (MemoryPackSerializer.release ? 59 : 34);
					break;
				case 78:
					if (8 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0d56;
				case 80:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 6)
					{
						num = 5;
						break;
					}
					goto IL_031c;
				case 11:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != (1))
					{
						num = 43;
						break;
					}
					goto IL_031c;
				case 35:
					value._condition = condition;
					goto IL_041b;
				case 26:
					if (9 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0dc6;
				case 41:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 10)
					{
						num = 6;
						break;
					}
					goto IL_031c;
				case 23:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 77;
						break;
					}
					goto IL_03a6;
				case 68:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 63;
						break;
					}
					goto IL_07fa;
				case 71:
					if (10 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0be7;
				case 59:
					if ((1) <= b)
					{
						num = 57;
						break;
					}
					goto IL_04fc;
				case 60:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != ExprUtility.Xor((-2121671537), (-2121671549)))
					{
					}
					goto IL_031c;
				case 82:
					num = ((b > b2) ? 29 : 47);
					break;
				case 15:
					num3 = ExprUtility.Xor((-2121671537), (-2121671549));
					goto IL_0f4f;
				case 32:
					value._id = id;
					goto IL_0b0e;
				case 18:
					if (9 <= b)
					{
						num = 69;
						break;
					}
					goto IL_072c;
				case 7:
					value.enableHurtCollider = flag4;
					return;
				case 83:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(ConditionList?*)((UIntPtr)(&condition)));
					if (b != 5)
					{
						num = 14;
						break;
					}
					goto IL_031c;
				case 52:
					value._serializeActionClips = serializeActionClips;
					goto IL_0d6e;
				case 72:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					ExprUtility.Xor((-2121671537), (-2121671549));
					goto IL_031c;
				case 85:
					value.bEvtTrigger = flag2;
					goto IL_08a7;
				case 51:
					if (7 <= b)
					{
						num = 37;
						break;
					}
					goto IL_0616;
				case 39:
					value.evt = text2;
					goto IL_0cb6;
				case 29:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(ActorColliderTrack)), ((b2)), ((b)));
					return;
				case 34:
					if ((1) <= b)
					{
						num = 38;
						break;
					}
					goto IL_0ce1;
				case 58:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					if (b != 2)
					{
						num = 44;
						break;
					}
					goto IL_031c;
				case 3:
					if (2 <= b)
					{
						num = 84;
						break;
					}
					goto IL_086a;
				case 9:
					value._name = text;
					goto IL_0d56;
				case 14:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 6)
					{
						num = 81;
						break;
					}
					goto IL_031c;
				case 4:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 8)
					{
						num = 0;
						break;
					}
					goto IL_031c;
				case 56:
					if (value != null)
					{
						goto IL_0bb5;
					}
					goto IL_0e38;
				case 12:
					value._active = active;
					goto IL_0dc6;
				case 6:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<ActionClip>?*)((UIntPtr)(&serializeActionClips)));
					if (b != 11)
					{
						num = 72;
						break;
					}
					goto IL_031c;
				case 67:
					if (6 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0973;
				case 47:
					num = ((value == null) ? 50 : 33);
					break;
				case 21:
					if ((12) <= b)
					{
						num = 76;
						break;
					}
					return;
				case 38:
					value.bConditionTrigger = flag3;
					goto IL_0ce1;
				case 27:
					if (3 <= b)
					{
						num = 39;
						break;
					}
					goto IL_0cb6;
				case 36:
					value.evt = text2;
					goto IL_01d6;
				case 81:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != 7)
					{
						num = 40;
						break;
					}
					goto IL_031c;
				case 1:
					value = null;
					return;
				case 61:
					if (6 <= b)
					{
						num = 13;
						break;
					}
					goto IL_07c9;
				case 2:
					value._uid = uid;
					goto IL_0973;
				case 53:
					if (11 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0d6e;
				case 33:
					flag3 = value.bConditionTrigger;
					flag5 = value.bOnlyCheckOwner;
					text2 = value.evt;
					flag2 = value.bEvtTrigger;
					condition = value._condition;
					uid = value._uid;
					id = value._id;
					text = value._name;
					active = value._active;
					flag = value._isLocked;
					serializeActionClips = value._serializeActionClips;
					flag4 = value.enableHurtCollider;
					goto IL_0b4f;
				case 76:
					value.enableHurtCollider = flag4;
					return;
				case 73:
					value.bConditionTrigger = flag3;
					value.bOnlyCheckOwner = flag5;
					value.evt = text2;
					value.bEvtTrigger = flag2;
					value._condition = condition;
					value._uid = uid;
					value._id = id;
					value._name = text;
					value._active = active;
					value._isLocked = flag;
					value._serializeActionClips = serializeActionClips;
					value.enableHurtCollider = flag4;
					return;
				case 50:
					flag3 = (byte)(0) != 0;
					flag5 = (byte)(0) != 0;
					text2 = null;
					flag2 = (byte)(0) != 0;
					condition = null;
					uid = 0;
					id = 0;
					text = null;
					active = (byte)(0) != 0;
					flag = (byte)(0) != 0;
					serializeActionClips = null;
					flag4 = (byte)(0) != 0;
					goto IL_0b4f;
				case 17:
					value.bOnlyCheckOwner = flag5;
					goto IL_076a;
				case 20:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 74;
						break;
					}
					goto IL_031c;
				case 46:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&active)));
					if (b != 9)
					{
						num = 70;
						break;
					}
					goto IL_031c;
				case 45:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(ConditionList?*)((UIntPtr)(&condition)));
					if (b != 5)
					{
						num = 80;
						break;
					}
					goto IL_031c;
				case 44:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 65;
						break;
					}
					goto IL_031c;
				case 64:
					if (8 <= b)
					{
						num = 8;
						break;
					}
					goto IL_065f;
				case 57:
					value.bConditionTrigger = flag3;
					goto IL_04fc;
				case 13:
					value._uid = uid;
					goto IL_07c9;
				case 25:
					value._condition = condition;
					goto IL_075e;
				case 69:
					value._active = active;
					goto IL_072c;
				case 77:
					value._serializeActionClips = serializeActionClips;
					goto IL_03a6;
				case 74:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 4)
					{
						num = 45;
						break;
					}
					goto IL_031c;
				case 10:
					if (3 <= b)
					{
						num = 36;
						break;
					}
					goto IL_01d6;
				case 75:
					if (4 <= b)
					{
						num = 85;
						break;
					}
					goto IL_08a7;
				case 16:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&flag3)), out *(bool*)((UIntPtr)(&flag5)));
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					condition = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<ConditionList>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out *(int*)((UIntPtr)(&uid)), out *(int*)((UIntPtr)(&id)));
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&active)), out *(bool*)((UIntPtr)(&flag)));
					serializeActionClips = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<List<ActionClip>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					goto IL_0e38;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 15 : 31);
					}
					else
					{
						num = 1;
					}
					break;
				case 79:
					if (7 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0b0e;
				case 0:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&active)));
					if (b != 9)
					{
						num = 41;
						break;
					}
					goto IL_031c;
				case 28:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 7;
						break;
					}
					return;
				case 87:
					num = ((value != null) ? 22 : 16);
					break;
				case 84:
					value.bOnlyCheckOwner = flag5;
					goto IL_086a;
				case 8:
					value._name = text;
					goto IL_065f;
				case 62:
					value.bEvtTrigger = flag2;
					goto IL_01ef;
				case 63:
					value._isLocked = flag;
					goto IL_07fa;
				case 30:
					value._isLocked = flag;
					goto IL_0be7;
				case 24:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 62;
						break;
					}
					goto IL_01ef;
				case 55:
					if (5 <= b)
					{
						num = 25;
						break;
					}
					goto IL_075e;
				case 43:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					if (b != 2)
					{
						num = 20;
						break;
					}
					goto IL_031c;
				case 49:
					b2 = (byte)num2;
					num = ((b == b2) ? 87 : 82);
					break;
				case 19:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != (1))
					{
						num = 58;
						break;
					}
					goto IL_031c;
				case 48:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<ActionClip>?*)((UIntPtr)(&serializeActionClips)));
					if (b != 11)
					{
						num = 60;
						break;
					}
					goto IL_031c;
				case 5:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != 7)
					{
						num = 4;
						break;
					}
					goto IL_031c;
				case 70:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 48;
						break;
					}
					goto IL_031c;
				case 86:
					{
						if (2 <= b)
						{
							num = 17;
							break;
						}
						goto IL_076a;
					}
					IL_0cb6:
					num = 24;
					break;
					IL_0616:
					num = 78;
					break;
					IL_08a7:
					num = 54;
					break;
					IL_0d6e:
					num = 28;
					break;
					IL_0d56:
					num = 26;
					break;
					IL_01ef:
					num = 55;
					break;
					IL_072c:
					num = 68;
					break;
					IL_0b0e:
					num = 64;
					break;
					IL_031c:
					num = 56;
					break;
					IL_075e:
					num = 67;
					break;
					IL_065f:
					num = 18;
					break;
					IL_04fc:
					num = 86;
					break;
					IL_0f4f:
					num2 = num3;
					num = 49;
					break;
					IL_0be7:
					num = 53;
					break;
					IL_076a:
					num = 27;
					break;
					IL_0b4f:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 11 : 19);
						break;
					}
					goto IL_031c;
					IL_07fa:
					num = 23;
					break;
					IL_0bb5:
					num = 73;
					break;
					IL_07c9:
					num = 79;
					break;
					IL_03a6:
					num = 21;
					break;
					IL_01d6:
					num = 75;
					break;
					IL_0dc6:
					num = 71;
					break;
					IL_0973:
					num = 51;
					break;
					IL_0e38:
					num = 66;
					break;
					IL_041b:
					num = 61;
					break;
					IL_086a:
					num = 10;
					break;
					IL_0ce1:
					num = 3;
					break;
				}
			}
		}
	}
}
