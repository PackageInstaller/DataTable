namespace VGame.UniScript.Impl
{
	[Name("修改技能参数轨道", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("战斗/技能参数")]
	[Attachable(new System.Type[] { typeof(ActorGroup) })]
	[MemoryPackable(GenerateType.Object)]
	public class ModifySubSkillParamTrack : ActorActionTrack, IMemoryPackable<ModifySubSkillParamTrack>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class ModifySubSkillParamTrackFormatter : MemoryPackFormatter<ModifySubSkillParamTrack>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ModifySubSkillParamTrack value)
			{
				ModifySubSkillParamTrack.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref ModifySubSkillParamTrack value)
			{
				ModifySubSkillParamTrack.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("baseSubSkill")]
		[fsHideInInspector]
		[MemoryPackOrder(-14)]
		private CSubSkill serializedBaseSubSkill;

		public CSubSkill GetBaseSubSkill()
		{
			return serializedBaseSubSkill;
		}

		public void SetBaseSubSkill(CSubSkill value)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 3;
			goto IL_0008;
			IL_0008:
			ModifySubSkillParamTrack modifySubSkillParamTrack = default;
			CSubSkill cSubSkill = default;
			while (true)
			{
				ModifySubSkillParamTrack modifySubSkillParamTrack2;
				CSubSkill cSubSkill2;
				switch (num)
				{
				case 0:
					modifySubSkillParamTrack2 = modifySubSkillParamTrack;
					cSubSkill2 = cSubSkill;
					TraceRt.WO((cSubSkill2), (33982602));
					goto IL_008d;
				case 3:
					modifySubSkillParamTrack2 = this;
					cSubSkill2 = CSubSkillTemplateUtility.Clone((CSubSkill)(value));
					if (TraceRt.On)
					{
						cSubSkill = cSubSkill2;
						modifySubSkillParamTrack = modifySubSkillParamTrack2;
						num = 0;
						continue;
					}
					goto IL_008d;
				case 1:
					{
						modifySubSkillParamTrack.serializedBaseSubSkill = cSubSkill;
						return;
					}
					IL_008d:
					cSubSkill = cSubSkill2;
					modifySubSkillParamTrack = modifySubSkillParamTrack2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((292354282));
			goto IL_0020;
		}

		static ModifySubSkillParamTrack()
		{
			ModifySubSkillParamTrack.RegisterFormatter();
		}

		[Preserve]
		public new static void RegisterFormatter()
		{
						goto __obf_state_2372_default;
			__obf_state_2372_default:
				if (!MemoryPackFormatterProvider.IsRegistered<ModifySubSkillParamTrack>())
				{
					goto __obf_state_2372_0;
				}
				goto IL_006b;
			__obf_state_2372_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ModifySubSkillParamTrack[]>)(new ArrayFormatter<ModifySubSkillParamTrack>()));
				goto IL_0053;
			__obf_state_2372_1:
				if (!MemoryPackFormatterProvider.IsRegistered<ModifySubSkillParamTrack[]>())
				{
					goto __obf_state_2372_4;
				}
				goto IL_0053;
			__obf_state_2372_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ModifySubSkillParamTrack>)(new ModifySubSkillParamTrackFormatter()));
				goto IL_006b;
			__obf_state_2372_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<ActionClip>>)(new ListFormatter<ActionClip>()));
				return;
			__obf_state_2372_2:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<List<ActionClip>>())
					{
						goto __obf_state_2372_5;
					}
					return;
				}
			IL_006b:
				goto __obf_state_2372_1;
			IL_0053:
				goto __obf_state_2372_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ModifySubSkillParamTrack? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (12) : ExprUtility.Xor((-2121671537), (-2121671549)));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.bConditionTrigger, in value.bOnlyCheckOwner);
			writer.WriteString(value.evt);
			writer.WriteUnmanaged(in value.bEvtTrigger);
			writer.WritePackable(in value._condition);
			writer.WriteUnmanaged(in value._uid, in value._id);
			writer.WriteString(value._name);
			writer.WriteUnmanaged(in value._active, in value._isLocked);
			writer.WriteValue(in value._serializeActionClips);
			writer.WritePackable(in value.serializedBaseSubSkill);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ModifySubSkillParamTrack? value)
		{
			int num = 69;
			int id = default;
			bool flag4 = default;
			byte b = default;
			byte b2 = default;
			bool active = default;
			bool flag = default;
			bool flag3 = default;
			int uid = default;
			ConditionList conditionList = default;
			bool flag2 = default;
			List<ActionClip> serializeActionClips = default;
			CSubSkill cSubSkill = default;
			int num3 = default;
			string text = default;
			string text2 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 17:
					value._id = id;
					goto IL_0d34;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag4);
					if (b != 10)
					{
						num = 0;
						break;
					}
					goto IL_02e6;
				case 7:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(ModifySubSkillParamTrack)), ((b2)), ((b)));
					return;
				case 6:
					value.evt = text;
					goto IL_08c1;
				case 82:
					if (11 <= b)
					{
						num = 53;
						break;
					}
					goto IL_025b;
				case 59:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != 7)
					{
						num = 81;
						break;
					}
					goto IL_02e6;
				case 35:
					value._active = active;
					goto IL_0e5b;
				case 30:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 8)
					{
						num = 79;
						break;
					}
					goto IL_02e6;
				case 38:
					value._id = id;
					goto IL_046c;
				case 15:
					if (2 <= b)
					{
						num = 66;
						break;
					}
					goto IL_0395;
				case 50:
					if (6 <= b)
					{
						num = 58;
						break;
					}
					goto IL_01ed;
				case 70:
					value._isLocked = flag4;
					goto IL_0218;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 39;
						break;
					}
					goto IL_02e6;
				case 73:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out active);
					if (b != 9)
					{
						num = 22;
						break;
					}
					goto IL_02e6;
				case 62:
					if (2 <= b)
					{
						num = 16;
						break;
					}
					goto IL_0932;
				case 80:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag4);
					if (b != 10)
					{
						num = 21;
						break;
					}
					goto IL_02e6;
				case 66:
					value.bOnlyCheckOwner = flag3;
					goto IL_0395;
				case 87:
					if (3 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0580;
				case 81:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 8)
					{
						num = 73;
						break;
					}
					goto IL_02e6;
				case 2:
					value.evt = text;
					goto IL_0580;
				case 31:
					value._uid = uid;
					goto IL_08b5;
				case 48:
					if (8 <= b)
					{
						num = 4;
						break;
					}
					goto IL_0dfe;
				case 67:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref conditionList);
					if (b != 5)
					{
						num = 78;
						break;
					}
					goto IL_02e6;
				case 71:
					value._condition = conditionList;
					goto IL_0448;
				case 20:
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
					cSubSkill = value.serializedBaseSubSkill;
					goto IL_0281;
				case 4:
					value._name = text2;
					goto IL_0dfe;
				case 53:
					value._serializeActionClips = serializeActionClips;
					goto IL_025b;
				case 56:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 37;
						break;
					}
					return;
				case 23:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 42;
						break;
					}
					goto IL_02e6;
				case 58:
					value._uid = uid;
					goto IL_01ed;
				case 83:
					b2 = (byte)num3;
					num = ((b != b2) ? 46 : 55);
					break;
				case 13:
					value.serializedBaseSubSkill = cSubSkill;
					return;
				case 19:
					if (5 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0e43;
				case 65:
					value.bConditionTrigger = flag2;
					goto IL_0ee6;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref conditionList);
					if (b != 5)
					{
						num = 86;
						break;
					}
					goto IL_02e6;
				case 57:
					if (10 <= b)
					{
						num = 44;
						break;
					}
					goto IL_0340;
				case 12:
					if (9 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0e5b;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != (1))
					{
						num = 85;
						break;
					}
					goto IL_02e6;
				case 72:
					num = ((value != null) ? 20 : 25);
					break;
				case 64:
					value = new ModifySubSkillParamTrack();
					num = (MemoryPackSerializer.release ? 54 : 5);
					break;
				case 46:
					num = ((b <= b2) ? 72 : 7);
					break;
				case 86:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 6)
					{
						num = 75;
						break;
					}
					goto IL_02e6;
				case 3:
					value = null;
					return;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 4)
					{
						num = 67;
						break;
					}
					goto IL_02e6;
				case 41:
					value.bConditionTrigger = flag2;
					goto IL_058c;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref cSubSkill);
					if (b != ExprUtility.Xor((-2121671537), (-2121671549)))
					{
					}
					goto IL_02e6;
				case 27:
					value._condition = conditionList;
					goto IL_0e43;
				case 63:
					if (5 <= b)
					{
						num = 71;
						break;
					}
					goto IL_0448;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out flag2, out flag3);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					conditionList = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<ConditionList>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out uid, out id);
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out active, out flag4);
					serializeActionClips = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<ActionClip>>();
					cSubSkill = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<CSubSkill>();
					goto IL_0547;
				case 11:
					value.bEvtTrigger = flag;
					goto IL_090e;
				case 55:
					num = ((value == null) ? 28 : 1);
					break;
				case 51:
					if (6 <= b)
					{
						num = 31;
						break;
					}
					goto IL_08b5;
				case 45:
					if (3 <= b)
					{
						num = 6;
						break;
					}
					goto IL_08c1;
				case 43:
					num2 = 12;
					goto IL_0f57;
				case 78:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 6)
					{
						num = 59;
						break;
					}
					goto IL_02e6;
				case 18:
					if (8 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0899;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					if (b != 2)
					{
						num = 23;
						break;
					}
					goto IL_02e6;
				case 75:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != 7)
					{
						num = 30;
						break;
					}
					goto IL_02e6;
				case 5:
					if ((1) <= b)
					{
						num = 41;
						break;
					}
					goto IL_058c;
				case 14:
					value._name = text2;
					goto IL_0899;
				case 76:
					num2 = 12;
					goto IL_0f57;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref serializeActionClips);
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 34;
						break;
					}
					goto IL_02e6;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = (MemoryPackSerializer.release ? 43 : 76);
					}
					else
					{
						num = 3;
					}
					break;
				case 25:
					flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag3 = (byte)(0) != 0;
					text = null;
					flag = (byte)(0) != 0;
					conditionList = null;
					uid = ExprUtility.Multiply((-1691519837), (0));
					id = 0;
					text2 = null;
					active = (byte)(0) != 0;
					flag4 = (byte)(0) != 0;
					serializeActionClips = null;
					cSubSkill = null;
					goto IL_0281;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref cSubSkill);
					_ = 12;
					goto IL_02e6;
				case 77:
					if (9 <= b)
					{
						num = 29;
						break;
					}
					goto IL_020c;
				case 1:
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
					cSubSkill = value.serializedBaseSubSkill;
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
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref cSubSkill);
					goto IL_0af5;
				case 29:
					value._active = active;
					goto IL_020c;
				case 16:
					value.bOnlyCheckOwner = flag3;
					goto IL_0932;
				case 68:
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
					value.serializedBaseSubSkill = cSubSkill;
					return;
				case 54:
					if ((1) <= b)
					{
						num = 65;
						break;
					}
					goto IL_0ee6;
				case 24:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 8;
						break;
					}
					goto IL_02e6;
				case 44:
					value._isLocked = flag4;
					goto IL_0340;
				case 79:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out active);
					if (b != 9)
					{
						num = 80;
						break;
					}
					goto IL_02e6;
				case 26:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 70;
						break;
					}
					goto IL_0218;
				case 37:
					value.serializedBaseSubSkill = cSubSkill;
					return;
				case 36:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 11;
						break;
					}
					goto IL_090e;
				case 60:
					if (7 <= b)
					{
						num = 38;
						break;
					}
					goto IL_046c;
				case 49:
					value._serializeActionClips = serializeActionClips;
					goto IL_03ea;
				case 85:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					if (b != 2)
					{
						num = 24;
						break;
					}
					goto IL_02e6;
				case 84:
					if (value == null)
					{
						goto IL_0547;
					}
					goto IL_0af5;
				case 32:
					if (7 <= b)
					{
						num = 17;
						break;
					}
					goto IL_0d34;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref serializeActionClips);
					if (b != 11)
					{
						num = 9;
						break;
					}
					goto IL_02e6;
				case 74:
					if (11 <= b)
					{
						num = 49;
						break;
					}
					goto IL_03ea;
				case 40:
					if (4 <= b)
					{
						num = 61;
						break;
					}
					goto IL_0df2;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != (1))
					{
						num = 10;
						break;
					}
					goto IL_02e6;
				case 61:
					value.bEvtTrigger = flag;
					goto IL_0df2;
				case 47:
					{
						if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
						{
							num = 13;
							break;
						}
						return;
					}
					IL_0df2:
					num = 19;
					break;
					IL_046c:
					num = 18;
					break;
					IL_03ea:
					num = 47;
					break;
					IL_0281:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 33 : 52);
						break;
					}
					goto IL_02e6;
					IL_0d34:
					num = 48;
					break;
					IL_0448:
					num = 51;
					break;
					IL_0af5:
					num = 68;
					break;
					IL_020c:
					num = 26;
					break;
					IL_0e5b:
					num = 57;
					break;
					IL_0dfe:
					num = 77;
					break;
					IL_08b5:
					num = 32;
					break;
					IL_02e6:
					num = 84;
					break;
					IL_0899:
					num = 12;
					break;
					IL_0f57:
					num3 = num2;
					num = 83;
					break;
					IL_0580:
					num = 36;
					break;
					IL_090e:
					num = 63;
					break;
					IL_0547:
					num = 64;
					break;
					IL_058c:
					num = 15;
					break;
					IL_025b:
					num = 56;
					break;
					IL_0932:
					num = 87;
					break;
					IL_08c1:
					num = 40;
					break;
					IL_0218:
					num = 82;
					break;
					IL_0340:
					num = 74;
					break;
					IL_01ed:
					num = 60;
					break;
					IL_0ee6:
					num = 62;
					break;
					IL_0e43:
					num = 50;
					break;
					IL_0395:
					num = 45;
					break;
				}
			}
		}
	}
}
