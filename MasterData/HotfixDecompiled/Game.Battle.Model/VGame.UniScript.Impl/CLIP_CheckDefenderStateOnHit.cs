namespace VGame.UniScript.Impl
{
	[Name("碰状框命中受击者状态检测", 0)]
	[Attachable(new System.Type[] { typeof(ActorActionTrack) })]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_CheckDefenderStateOnHit : EventClip, IMemoryPackable<CLIP_CheckDefenderStateOnHit>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CLIP_CheckDefenderStateOnHitFormatter : MemoryPackFormatter<CLIP_CheckDefenderStateOnHit>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_CheckDefenderStateOnHit value)
			{
				CLIP_CheckDefenderStateOnHit.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_CheckDefenderStateOnHit value)
			{
				CLIP_CheckDefenderStateOnHit.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("checkType")]
		[MemoryPackOrder(-1)]
		public ECheckDefenderType checkType;

		[fsSerializeAs("stateList")]
		[MemoryPackOrder(0)]
		public List<cfg.action.EActionType> stateList = new List<cfg.action.EActionType>();

		[fsSerializeAs("resultList")]
		[MemoryPackOrder(1)]
		public List<cfg.skill.EAttackResult> resultList = new List<cfg.skill.EAttackResult>();

		[fsSerializeAs("bGuildHit")]
		[MemoryPackOrder(2)]
		public bool bGuildHit;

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
					return (((ActionClip)(this)).length) > ((FP)(0));
				}
				TraceRt.E0((376412986));
				goto IL_0032;
			}
		}

		static CLIP_CheckDefenderStateOnHit()
		{
			CLIP_CheckDefenderStateOnHit.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2327_default;
			__obf_state_2327_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_CheckDefenderStateOnHit>())
				{
					goto __obf_state_2327_1;
				}
				goto IL_005e;
			__obf_state_2327_8:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.skill.EAttackResult>())
				{
					goto __obf_state_2327_2;
				}
				return;
			__obf_state_2327_12:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<cfg.action.EActionType>>)(new ListFormatter<cfg.action.EActionType>()));
				goto IL_0056;
			__obf_state_2327_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.action.EActionType>)(new UnmanagedFormatter<cfg.action.EActionType>()));
				goto IL_012e;
			__obf_state_2327_4:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_CheckDefenderStateOnHit[]>())
				{
					goto __obf_state_2327_3;
				}
				goto IL_0158;
			__obf_state_2327_9:
				if (!MemoryPackFormatterProvider.IsRegistered<List<cfg.skill.EAttackResult>>())
				{
					goto __obf_state_2327_6;
				}
				goto IL_016e;
			__obf_state_2327_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_CheckDefenderStateOnHit[]>)(new ArrayFormatter<CLIP_CheckDefenderStateOnHit>()));
				goto IL_0158;
			__obf_state_2327_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<cfg.skill.EAttackResult>>)(new ListFormatter<cfg.skill.EAttackResult>()));
				goto IL_016e;
			__obf_state_2327_7:
				if (!MemoryPackFormatterProvider.IsRegistered<ECheckDefenderType>())
				{
					goto __obf_state_2327_10;
				}
				goto IL_00af;
			__obf_state_2327_10:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ECheckDefenderType>)(new UnmanagedFormatter<ECheckDefenderType>()));
				goto IL_00af;
			__obf_state_2327_13:
				if (!MemoryPackFormatterProvider.IsRegistered<List<cfg.action.EActionType>>())
				{
					goto __obf_state_2327_12;
				}
				goto IL_0056;
			__obf_state_2327_11:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.action.EActionType>())
				{
					goto __obf_state_2327_0;
				}
				goto IL_012e;
			__obf_state_2327_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.skill.EAttackResult>)(new UnmanagedFormatter<cfg.skill.EAttackResult>()));
				return;
			__obf_state_2327_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_CheckDefenderStateOnHit>)(new CLIP_CheckDefenderStateOnHitFormatter()));
					goto IL_005e;
				}
			IL_0056:
				goto __obf_state_2327_11;
			IL_00af:
				goto __obf_state_2327_13;
			IL_005e:
				goto __obf_state_2327_4;
			IL_016e:
				goto __obf_state_2327_8;
			IL_0158:
				goto __obf_state_2327_7;
			IL_012e:
				goto __obf_state_2327_9;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_CheckDefenderStateOnHit? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (12) : (12));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value.Once);
			writer.WriteString(value.fireEventName);
			writer.WriteUnmanaged(in value._length);
			writer.WriteString(value.Name);
			writer.WriteUnmanaged(in value._uid, in value.checkType);
			writer.WriteValue(in value.stateList);
			writer.WriteValue(in value.resultList);
			writer.WriteUnmanaged(in value.bGuildHit);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_CheckDefenderStateOnHit? value)
		{
			int num = 42;
			byte b = default;
			bool flag = default;
			FP fP = default;
			int id = default;
			bool enable = default;
			bool once = default;
			FP fP2 = default;
			int uid = default;
			ECheckDefenderType eCheckDefenderType = default;
			List<cfg.action.EActionType> list = default;
			List<cfg.skill.EAttackResult> list2 = default;
			byte b2 = default;
			string text = default;
			string text2 = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 47:
					if (8 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0b21;
				case 71:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					_ = 12;
					goto IL_08bd;
				case 76:
					if ((1) <= b)
					{
						num = 56;
						break;
					}
					goto IL_0e78;
				case 82:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 44;
						break;
					}
					goto IL_08bd;
				case 35:
					value._startTime = fP;
					goto IL_0654;
				case 13:
					id = ExprUtility.Multiply((-1691519837), (0));
					fP = default;
					enable = (byte)(0) != 0;
					once = (byte)(0) != 0;
					text = null;
					fP2 = default;
					text2 = null;
					uid = 0;
					eCheckDefenderType = (ECheckDefenderType)(0);
					list = null;
					list2 = null;
					flag = (byte)(0) != 0;
					goto IL_0d54;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out once);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 38;
						break;
					}
					goto IL_08bd;
				case 77:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 5)
					{
						num = 33;
						break;
					}
					goto IL_08bd;
				case 15:
					value.resultList = list2;
					goto IL_0e52;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 85;
						break;
					}
					goto IL_08bd;
				case 37:
					if (10 <= b)
					{
						num = 0;
						break;
					}
					goto IL_0ec3;
				case 54:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value.Once = once;
					value.fireEventName = text;
					value._length = fP2;
					value.Name = text2;
					value._uid = uid;
					value.checkType = eCheckDefenderType;
					value.stateList = list;
					value.resultList = list2;
					value.bGuildHit = flag;
					return;
				case 36:
					num = ((value != null) ? 63 : 4);
					break;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list2);
					if (b != 11)
					{
						num = 71;
						break;
					}
					goto IL_08bd;
				case 59:
					if (6 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0616;
				case 57:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 18;
						break;
					}
					goto IL_05b2;
				case 46:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 31;
						break;
					}
					goto IL_08bd;
				case 52:
					value._length = fP2;
					goto IL_0616;
				case 84:
					value = new CLIP_CheckDefenderStateOnHit();
					num = ((!MemoryPackSerializer.release) ? 76 : 53);
					break;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, bool>(out id, out fP, out enable, out once);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, ECheckDefenderType>(out uid, out eCheckDefenderType);
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<cfg.action.EActionType>>();
					list2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<cfg.skill.EAttackResult>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					goto IL_05ca;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 17;
						break;
					}
					goto IL_08bd;
				case 5:
					if ((12) <= b)
					{
						num = 12;
						break;
					}
					return;
				case 9:
					value.Name = text2;
					goto IL_07ce;
				case 18:
					value.Once = once;
					goto IL_05b2;
				case 51:
					if (3 <= b)
					{
						num = 1;
						break;
					}
					goto IL_07fe;
				case 45:
					if (5 <= b)
					{
						num = 65;
						break;
					}
					goto IL_0173;
				case 81:
					if (value == null)
					{
						goto IL_05ca;
					}
					goto IL_0937;
				case 53:
					if ((1) <= b)
					{
						num = 66;
						break;
					}
					goto IL_0a61;
				case 79:
					num = ((b <= b2) ? 23 : 87);
					break;
				case 32:
					value._startTime = fP;
					goto IL_0e36;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 8)
					{
						num = 83;
						break;
					}
					goto IL_08bd;
				case 70:
					value.stateList = list;
					goto IL_0b2d;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out once);
					if (b != 4)
					{
						num = 77;
						break;
					}
					goto IL_08bd;
				case 30:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 15;
						break;
					}
					goto IL_0e52;
				case 10:
					value.checkType = eCheckDefenderType;
					goto IL_08c9;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 6)
					{
						num = 46;
						break;
					}
					goto IL_08bd;
				case 87:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_CheckDefenderStateOnHit)), ((b2)), ((b)));
					return;
				case 74:
					if (9 <= b)
					{
						num = 10;
						break;
					}
					goto IL_08c9;
				case 68:
					if (5 <= b)
					{
						num = 78;
						break;
					}
					goto IL_017f;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECheckDefenderType>(out eCheckDefenderType);
					if (b != 9)
					{
						num = 62;
						break;
					}
					goto IL_08bd;
				case 27:
					value.resultList = list2;
					goto IL_0660;
				case 19:
					value.Once = once;
					goto IL_06c6;
				case 38:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 5)
					{
						num = 49;
						break;
					}
					goto IL_08bd;
				case 61:
					if (9 <= b)
					{
						num = 86;
						break;
					}
					goto IL_07f2;
				case 1:
					value._enable = enable;
					goto IL_07fe;
				case 64:
					value = null;
					return;
				case 14:
					if ((12) <= b)
					{
						num = 69;
						break;
					}
					return;
				case 78:
					value.fireEventName = text;
					goto IL_017f;
				case 16:
					if (11 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0660;
				case 85:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 28;
						break;
					}
					goto IL_08bd;
				case 67:
					if (7 <= b)
					{
						num = 9;
						break;
					}
					goto IL_07ce;
				case 72:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list2);
					if (b != 11)
					{
						num = 24;
						break;
					}
					goto IL_08bd;
				case 25:
					value._uid = uid;
					goto IL_0b21;
				case 2:
					if (6 <= b)
					{
						num = 8;
						break;
					}
					goto IL_060a;
				case 8:
					value._length = fP2;
					goto IL_060a;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 60;
						break;
					}
					goto IL_08bd;
				case 75:
					if (2 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0e36;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 6)
					{
						num = 82;
						break;
					}
					goto IL_08bd;
				case 43:
					if (8 <= b)
					{
						num = 3;
						break;
					}
					goto IL_079c;
				case 7:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					once = value.Once;
					text = value.fireEventName;
					fP2 = value._length;
					text2 = value.Name;
					uid = value._uid;
					eCheckDefenderType = value.checkType;
					list = value.stateList;
					list2 = value.resultList;
					flag = value.bGuildHit;
					goto IL_0d54;
				case 83:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECheckDefenderType>(out eCheckDefenderType);
					if (b != 9)
					{
						num = 40;
						break;
					}
					goto IL_08bd;
				case 69:
					value.bGuildHit = flag;
					return;
				case 39:
					if (2 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0654;
				case 22:
					value.Name = text2;
					goto IL_0911;
				case 23:
					num = ((value != null) ? 7 : 13);
					break;
				case 29:
					if (4 <= b)
					{
						num = 19;
						break;
					}
					goto IL_06c6;
				case 0:
					value.stateList = list;
					goto IL_0ec3;
				case 58:
					value._enable = enable;
					goto IL_07da;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 48;
						break;
					}
					goto IL_08bd;
				case 12:
					value.bGuildHit = flag;
					return;
				case 63:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					once = value.Once;
					text = value.fireEventName;
					fP2 = value._length;
					text2 = value.Name;
					uid = value._uid;
					eCheckDefenderType = value.checkType;
					list = value.stateList;
					list2 = value.resultList;
					flag = value.bGuildHit;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out once);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECheckDefenderType>(out eCheckDefenderType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					goto IL_0937;
				case 11:
					num2 = 12;
					goto IL_0f3f;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != ExprUtility.Xor((-2121671537), (-2121671549)))
					{
					}
					goto IL_08bd;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = ((!MemoryPackSerializer.release) ? 41 : 11);
					}
					else
					{
						num = 64;
					}
					break;
				case 56:
					value._id = id;
					goto IL_0e78;
				case 66:
					value._id = id;
					goto IL_0a61;
				case 3:
					value._uid = uid;
					goto IL_079c;
				case 55:
					if (7 <= b)
					{
						num = 22;
						break;
					}
					goto IL_0911;
				case 62:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 20;
						break;
					}
					goto IL_08bd;
				case 73:
					b2 = (byte)num3;
					num = ((b == b2) ? 36 : 79);
					break;
				case 80:
					if (10 <= b)
					{
						num = 70;
						break;
					}
					goto IL_0b2d;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != 10)
					{
						num = 72;
						break;
					}
					goto IL_08bd;
				case 21:
					if (3 <= b)
					{
						num = 58;
						break;
					}
					goto IL_07da;
				case 86:
					value.checkType = eCheckDefenderType;
					goto IL_07f2;
				case 41:
					num2 = ExprUtility.Xor((-2121671537), (-2121671549));
					goto IL_0f3f;
				case 65:
					value.fireEventName = text;
					goto IL_0173;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 8)
					{
						num = 50;
						break;
					}
					goto IL_08bd;
				case 34:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
						if (b != (1))
						{
							num = 26;
							break;
						}
						goto IL_08bd;
					}
					IL_0937:
					num = 54;
					break;
					IL_0e52:
					num = 5;
					break;
					IL_0173:
					num = 2;
					break;
					IL_07fe:
					num = 57;
					break;
					IL_07ce:
					num = 47;
					break;
					IL_0f3f:
					num3 = num2;
					num = 73;
					break;
					IL_07da:
					num = 29;
					break;
					IL_05ca:
					num = 84;
					break;
					IL_0911:
					num = 43;
					break;
					IL_0b21:
					num = 61;
					break;
					IL_079c:
					num = 74;
					break;
					IL_0d54:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 6 : 34);
						break;
					}
					goto IL_08bd;
					IL_060a:
					num = 55;
					break;
					IL_0e78:
					num = 75;
					break;
					IL_05b2:
					num = 68;
					break;
					IL_0616:
					num = 67;
					break;
					IL_07f2:
					num = 37;
					break;
					IL_08bd:
					num = 81;
					break;
					IL_06c6:
					num = 45;
					break;
					IL_0660:
					num = 14;
					break;
					IL_017f:
					num = 59;
					break;
					IL_0654:
					num = 21;
					break;
					IL_08c9:
					num = 80;
					break;
					IL_0b2d:
					num = 30;
					break;
					IL_0ec3:
					num = 16;
					break;
					IL_0e36:
					num = 51;
					break;
					IL_0a61:
					num = 39;
					break;
				}
			}
		}
	}
}
