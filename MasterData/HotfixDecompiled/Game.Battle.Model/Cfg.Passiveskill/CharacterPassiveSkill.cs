namespace Cfg.Passiveskill
{
	public sealed class CharacterPassiveSkill : IMessage<CharacterPassiveSkill>, IMessage, IEquatable<CharacterPassiveSkill>, IDeepCloneable<CharacterPassiveSkill>, IBufferMessage
	{
		private static readonly MessageParser<CharacterPassiveSkill> _parser = new MessageParser<CharacterPassiveSkill>(() => new CharacterPassiveSkill());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int LevelFieldNumber = 2;

		private int level_;

		public const int TypeFieldNumber = 3;

		private global::Cfg.Passive.EPSkillType type_;

		public const int EffectTypeFieldNumber = 4;

		private global::Cfg.Passive.EPSkillEffectType effectType_;

		public const int CostChargeFieldNumber = 9;

		private int costCharge_;

		public const int MaxChargeFieldNumber = 10;

		private int maxCharge_;

		public const int ChargeTypeFieldNumber = 11;

		private global::Cfg.Passive.EPSkillChargeType chargeType_;

		public const int ChargeNumericFieldNumber = 12;

		private global::Cfg.Numeric.ENumericId chargeNumeric_;

		public const int ChargePercentFieldNumber = 13;

		private bool chargePercent_;

		public const int ChargeSourceFieldNumber = 14;

		private global::Cfg.Passive.EPSkillChargeSource chargeSource_;

		public const int PriorityFieldNumber = 15;

		private int priority_;

		public const int AttrCheckConditionFieldNumber = 16;

		private static readonly FieldCodec<PassiveSkillAttrCheckCondition> _repeated_attrCheckCondition_codec = FieldCodec.ForMessage(((uint)(130)), (MessageParser<Cfg.Passiveskill.PassiveSkillAttrCheckCondition>)(Cfg.Passiveskill.PassiveSkillAttrCheckCondition.Parser));

		private readonly RepeatedField<PassiveSkillAttrCheckCondition> attrCheckCondition_;

		public const int TagsFieldNumber = 17;

		private static readonly FieldCodec<global::Cfg.Passive.EPSkillTag> _repeated_tags_codec = FieldCodec.ForEnum(((uint)ExprUtility.Add((1094467435), (-1094467299))), (Func<Cfg.Passive.EPSkillTag, int>)((Func<global::Cfg.Passive.EPSkillTag, int>)((global::Cfg.Passive.EPSkillTag x) => (int)x)), (Func<int, Cfg.Passive.EPSkillTag>)((Func<int, global::Cfg.Passive.EPSkillTag>)((int x) => (global::Cfg.Passive.EPSkillTag)x)));

		private readonly RepeatedField<global::Cfg.Passive.EPSkillTag> tags_;

		public const int GraphIdFieldNumber = 18;

		private global::Cfg.Buff.BuffGraph graphId_;

		public const int SkillTypeFieldNumber = 20;

		private global::Cfg.Passive.ECharacterPassiveType skillType_;

		[DebuggerNonUserCode]
		public static MessageParser<CharacterPassiveSkill> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPassiveskillReflection.Descriptor)).MessageTypes[13];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Passiveskill.CharacterPassiveSkill.Descriptor;

		[DebuggerNonUserCode]
		public int Id
		{
			get
			{
				return id_;
			}
			set
			{
				id_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Level
		{
			get
			{
				return level_;
			}
			set
			{
				level_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Passive.EPSkillType Type
		{
			get
			{
				return type_;
			}
			set
			{
				type_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Passive.EPSkillEffectType EffectType
		{
			get
			{
				return effectType_;
			}
			set
			{
				effectType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CostCharge
		{
			get
			{
				return costCharge_;
			}
			set
			{
				costCharge_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MaxCharge
		{
			get
			{
				return maxCharge_;
			}
			set
			{
				maxCharge_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Passive.EPSkillChargeType ChargeType
		{
			get
			{
				return chargeType_;
			}
			set
			{
				chargeType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Numeric.ENumericId ChargeNumeric
		{
			get
			{
				return chargeNumeric_;
			}
			set
			{
				chargeNumeric_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool ChargePercent
		{
			get
			{
				return chargePercent_;
			}
			set
			{
				chargePercent_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Passive.EPSkillChargeSource ChargeSource
		{
			get
			{
				return chargeSource_;
			}
			set
			{
				chargeSource_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Priority
		{
			get
			{
				return priority_;
			}
			set
			{
				priority_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<PassiveSkillAttrCheckCondition> AttrCheckCondition => attrCheckCondition_;

		[DebuggerNonUserCode]
		public RepeatedField<global::Cfg.Passive.EPSkillTag> Tags => tags_;

		[DebuggerNonUserCode]
		public global::Cfg.Buff.BuffGraph GraphId
		{
			get
			{
				return graphId_;
			}
			set
			{
				graphId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Passive.ECharacterPassiveType SkillType
		{
			get
			{
				return skillType_;
			}
			set
			{
				skillType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CharacterPassiveSkill()
		{
			attrCheckCondition_ = new RepeatedField<PassiveSkillAttrCheckCondition>();
			tags_ = new RepeatedField<global::Cfg.Passive.EPSkillTag>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public CharacterPassiveSkill(CharacterPassiveSkill other)
		{
			int num = 0;
			CharacterPassiveSkill characterPassiveSkill3 = default;
			CharacterPassiveSkill characterPassiveSkill = default;
			object obj = default;
			while (true)
			{
				CharacterPassiveSkill characterPassiveSkill2;
				object obj2;
				switch (num)
				{
				case 1:
					characterPassiveSkill2 = characterPassiveSkill3;
					obj2 = null;
					goto IL_011f;
				case 3:
					characterPassiveSkill2 = characterPassiveSkill3;
					obj2 = ((Cfg.Buff.BuffGraph)(other.graphId_)).Clone();
					goto IL_011f;
				case 2:
					{
						characterPassiveSkill.graphId_ = (global::Cfg.Buff.BuffGraph)obj;
						skillType_ = other.skillType_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_011f:
					obj = obj2;
					characterPassiveSkill = characterPassiveSkill2;
					num = 2;
					continue;
				}
				this..ctor();
				id_ = other.id_;
				level_ = other.level_;
				type_ = other.type_;
				effectType_ = other.effectType_;
				costCharge_ = other.costCharge_;
				maxCharge_ = other.maxCharge_;
				chargeType_ = other.chargeType_;
				chargeNumeric_ = other.chargeNumeric_;
				chargePercent_ = other.chargePercent_;
				chargeSource_ = other.chargeSource_;
				priority_ = other.priority_;
				attrCheckCondition_ = ((RepeatedField<Cfg.Passiveskill.PassiveSkillAttrCheckCondition>)(other.attrCheckCondition_)).Clone();
				tags_ = ((RepeatedField<Cfg.Passive.EPSkillTag>)(other.tags_)).Clone();
				if (other.graphId_ == null)
				{
					characterPassiveSkill3 = this;
					num = 1;
				}
				else
				{
					characterPassiveSkill3 = this;
					num = 3;
				}
			}
		}

		[DebuggerNonUserCode]
		public CharacterPassiveSkill Clone()
		{
			return new CharacterPassiveSkill(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Passiveskill.CharacterPassiveSkill)(this)).Equals((Cfg.Passiveskill.CharacterPassiveSkill)(other as CharacterPassiveSkill));
		}

		[DebuggerNonUserCode]
		public bool Equals(CharacterPassiveSkill other)
		{
			int num = ((other == null) ? 12 : 19);
			while (true)
			{
				switch (num)
				{
				case 33:
					return (byte)(0) != 0;
				case 7:
					num = ((((Cfg.Passiveskill.CharacterPassiveSkill)(this)).Id == ((Cfg.Passiveskill.CharacterPassiveSkill)(other)).Id) ? 14 : 26);
					break;
				case 4:
					num = (((RepeatedField<Cfg.Passiveskill.PassiveSkillAttrCheckCondition>)(attrCheckCondition_)).Equals((RepeatedField<Cfg.Passiveskill.PassiveSkillAttrCheckCondition>)(other.attrCheckCondition_)) ? 24 : 29);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 27:
					return (byte)(0) != 0;
				case 13:
					num = ((((Cfg.Passiveskill.CharacterPassiveSkill)(this)).ChargeType != ((Cfg.Passiveskill.CharacterPassiveSkill)(other)).ChargeType) ? 28 : 21);
					break;
				case 24:
					num = ((!((RepeatedField<Cfg.Passive.EPSkillTag>)(tags_)).Equals((RepeatedField<Cfg.Passive.EPSkillTag>)(other.tags_))) ? 6 : 18);
					break;
				case 17:
					num = ((((Cfg.Passiveskill.CharacterPassiveSkill)(this)).Priority == ((Cfg.Passiveskill.CharacterPassiveSkill)(other)).Priority) ? 4 : 10);
					break;
				case 30:
					return (byte)(0) != 0;
				case 28:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 18:
					num = (object.Equals(((Cfg.Passiveskill.CharacterPassiveSkill)(this)).GraphId, ((Cfg.Passiveskill.CharacterPassiveSkill)(other)).GraphId) ? 3 : 9);
					break;
				case 2:
					return (byte)(0) != 0;
				case 15:
					num = ((((Cfg.Passiveskill.CharacterPassiveSkill)(this)).Type != ((Cfg.Passiveskill.CharacterPassiveSkill)(other)).Type) ? 11 : 25);
					break;
				case 19:
					num = ((other == this) ? 32 : 7);
					break;
				case 16:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 32:
					return (byte)(1) != 0;
				case 22:
					return (byte)(0) != 0;
				case 5:
					num = ((((Cfg.Passiveskill.CharacterPassiveSkill)(this)).CostCharge != ((Cfg.Passiveskill.CharacterPassiveSkill)(other)).CostCharge) ? 30 : 8);
					break;
				case 23:
					num = ((((Cfg.Passiveskill.CharacterPassiveSkill)(this)).ChargeSource == ((Cfg.Passiveskill.CharacterPassiveSkill)(other)).ChargeSource) ? 17 : 2);
					break;
				case 3:
					num = ((((Cfg.Passiveskill.CharacterPassiveSkill)(this)).SkillType != ((Cfg.Passiveskill.CharacterPassiveSkill)(other)).SkillType) ? 1 : 20);
					break;
				case 8:
					num = ((((Cfg.Passiveskill.CharacterPassiveSkill)(this)).MaxCharge != ((Cfg.Passiveskill.CharacterPassiveSkill)(other)).MaxCharge) ? 0 : 13);
					break;
				case 26:
					return (byte)(0) != 0;
				case 31:
					num = ((((Cfg.Passiveskill.CharacterPassiveSkill)(this)).ChargePercent == ((Cfg.Passiveskill.CharacterPassiveSkill)(other)).ChargePercent) ? 23 : 33);
					break;
				case 10:
					return (byte)(0) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 14:
					num = ((((Cfg.Passiveskill.CharacterPassiveSkill)(this)).Level == ((Cfg.Passiveskill.CharacterPassiveSkill)(other)).Level) ? 15 : 22);
					break;
				case 29:
					return (byte)(0) != 0;
				case 25:
					num = ((((Cfg.Passiveskill.CharacterPassiveSkill)(this)).EffectType == ((Cfg.Passiveskill.CharacterPassiveSkill)(other)).EffectType) ? 5 : 27);
					break;
				case 21:
					num = ((((Cfg.Passiveskill.CharacterPassiveSkill)(this)).ChargeNumeric != ((Cfg.Passiveskill.CharacterPassiveSkill)(other)).ChargeNumeric) ? 16 : 31);
					break;
				case 11:
					return (byte)(0) != 0;
				case 20:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 26;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					num2 ^= ((Cfg.Passiveskill.CharacterPassiveSkill)(this)).Id.GetHashCode();
					goto IL_0425;
				case 13:
					if (((Cfg.Passiveskill.CharacterPassiveSkill)(this)).ChargeType != global::Cfg.Passive.EPSkillChargeType.None)
					{
						num = 15;
						continue;
					}
					goto IL_02c9;
				case 16:
					num2 = ExprUtility.Xor((num2), (((Cfg.Passiveskill.CharacterPassiveSkill)(this)).ChargeSource.GetHashCode()));
					goto IL_02d5;
				case 12:
					if (((Cfg.Passiveskill.CharacterPassiveSkill)(this)).Priority != 0)
					{
						num = 27;
						continue;
					}
					goto IL_0494;
				case 11:
					num2 ^= ((Cfg.Passiveskill.CharacterPassiveSkill)(this)).ChargeNumeric.GetHashCode();
					goto IL_01dc;
				case 10:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 2:
					if (((Cfg.Passiveskill.CharacterPassiveSkill)(this)).ChargeNumeric != global::Cfg.Numeric.ENumericId.None)
					{
						num = 11;
						continue;
					}
					goto IL_01dc;
				case 25:
					num2 ^= ((Cfg.Passiveskill.CharacterPassiveSkill)(this)).EffectType.GetHashCode();
					goto IL_020f;
				case 1:
					if (((Cfg.Passiveskill.CharacterPassiveSkill)(this)).CostCharge != 0)
					{
						num = 0;
						continue;
					}
					goto IL_01b8;
				case 7:
					if (((Cfg.Passiveskill.CharacterPassiveSkill)(this)).Type != global::Cfg.Passive.EPSkillType.Other)
					{
						num = 4;
						continue;
					}
					goto IL_0364;
				case 21:
					if (((Cfg.Passiveskill.CharacterPassiveSkill)(this)).EffectType != global::Cfg.Passive.EPSkillEffectType.Other)
					{
						num = 25;
						continue;
					}
					goto IL_020f;
				case 6:
					if (((Cfg.Passiveskill.CharacterPassiveSkill)(this)).ChargePercent)
					{
						num = 8;
						continue;
					}
					goto IL_01d0;
				case 23:
					num2 ^= ((Cfg.Passiveskill.CharacterPassiveSkill)(this)).GraphId.GetHashCode();
					goto IL_030c;
				case 22:
					if (((Cfg.Passiveskill.CharacterPassiveSkill)(this)).Level != 0)
					{
						num = 14;
						continue;
					}
					goto IL_045c;
				default:
					num2 = 1;
					if (((Cfg.Passiveskill.CharacterPassiveSkill)(this)).Id != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0425;
				case 27:
					num2 = ExprUtility.Xor((num2), (((Cfg.Passiveskill.CharacterPassiveSkill)(this)).Priority.GetHashCode()));
					goto IL_0494;
				case 24:
					if (((Cfg.Passiveskill.CharacterPassiveSkill)(this)).ChargeSource != global::Cfg.Passive.EPSkillChargeSource.Character)
					{
						num = 16;
						continue;
					}
					goto IL_02d5;
				case 20:
					num2 = ExprUtility.Xor((num2), (((Cfg.Passiveskill.CharacterPassiveSkill)(this)).SkillType.GetHashCode()));
					goto IL_0083;
				case 19:
					num2 ^= ((Cfg.Passiveskill.CharacterPassiveSkill)(this)).MaxCharge.GetHashCode();
					goto IL_01c4;
				case 5:
					if (((Cfg.Passiveskill.CharacterPassiveSkill)(this)).MaxCharge != 0)
					{
						num = 19;
						continue;
					}
					goto IL_01c4;
				case 18:
					if (_unknownFields != null)
					{
						num = 10;
						continue;
					}
					break;
				case 17:
					if (((Cfg.Passiveskill.CharacterPassiveSkill)(this)).SkillType != global::Cfg.Passive.ECharacterPassiveType.Other)
					{
						num = 20;
						continue;
					}
					goto IL_0083;
				case 4:
					num2 = ExprUtility.Xor((num2), (((Cfg.Passiveskill.CharacterPassiveSkill)(this)).Type.GetHashCode()));
					goto IL_0364;
				case 14:
					num2 ^= ((Cfg.Passiveskill.CharacterPassiveSkill)(this)).Level.GetHashCode();
					goto IL_045c;
				case 8:
					num2 = ExprUtility.Xor((num2), (((Cfg.Passiveskill.CharacterPassiveSkill)(this)).ChargePercent.GetHashCode()));
					goto IL_01d0;
				case 15:
					num2 = ExprUtility.Xor((num2), (((Cfg.Passiveskill.CharacterPassiveSkill)(this)).ChargeType.GetHashCode()));
					goto IL_02c9;
				case 3:
					num2 ^= attrCheckCondition_.GetHashCode();
					num2 ^= tags_.GetHashCode();
					if (graphId_ != null)
					{
						num = 23;
						continue;
					}
					goto IL_030c;
				case 0:
					{
						num2 ^= ((Cfg.Passiveskill.CharacterPassiveSkill)(this)).CostCharge.GetHashCode();
						goto IL_01b8;
					}
					IL_02c9:
					num = 2;
					continue;
					IL_01dc:
					num = 6;
					continue;
					IL_01c4:
					num = 13;
					continue;
					IL_0083:
					num = 18;
					continue;
					IL_0494:
					num = 3;
					continue;
					IL_045c:
					num = 7;
					continue;
					IL_030c:
					num = 17;
					continue;
					IL_01d0:
					num = 24;
					continue;
					IL_02d5:
					num = 12;
					continue;
					IL_0364:
					num = 21;
					continue;
					IL_0425:
					num = 22;
					continue;
					IL_01b8:
					num = 5;
					continue;
					IL_020f:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public override string ToString()
		{
			return JsonFormatter.ToDiagnosticString((IMessage)(this));
		}

		[DebuggerNonUserCode]
		public void WriteTo(CodedOutputStream output)
		{
			((CodedOutputStream)(output)).WriteRawMessage((IMessage)(this));
		}

		[DebuggerNonUserCode]
		unsafe void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
						goto __obf_state_656_default;
			__obf_state_656_4:
				if (((Cfg.Passiveskill.CharacterPassiveSkill)(this)).EffectType != global::Cfg.Passive.EPSkillEffectType.Other)
				{
					goto __obf_state_656_23;
				}
				goto IL_027e;
			__obf_state_656_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Passiveskill.CharacterPassiveSkill)(this)).CostCharge));
				goto IL_0244;
			__obf_state_656_13:
				if (((Cfg.Passiveskill.CharacterPassiveSkill)(this)).Priority != 0)
				{
					goto __obf_state_656_25;
				}
				goto IL_02c5;
			__obf_state_656_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Passiveskill.CharacterPassiveSkill)(this)).Id));
				goto IL_038a;
			__obf_state_656_19:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Passiveskill.CharacterPassiveSkill)(this)).Level));
				goto IL_037f;
			__obf_state_656_21:
				if (((Cfg.Passiveskill.CharacterPassiveSkill)(this)).ChargeSource != global::Cfg.Passive.EPSkillChargeSource.Character)
				{
					goto __obf_state_656_2;
				}
				goto IL_0395;
			__obf_state_656_14:
				if (((Cfg.Passiveskill.CharacterPassiveSkill)(this)).Type != global::Cfg.Passive.EPSkillType.Other)
				{
					goto __obf_state_656_22;
				}
				goto IL_032d;
			__obf_state_656_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((-1283068237), (-1515113008)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Passiveskill.CharacterPassiveSkill)(this)).ChargeSource));
				goto IL_0395;
			__obf_state_656_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(537900291 ^ 0x200FB563))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Passiveskill.CharacterPassiveSkill)(this)).ChargeNumeric));
				goto IL_00ac;
			__obf_state_656_15:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_656_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Passiveskill.CharacterPassiveSkill)(this)).MaxCharge));
				goto IL_0586;
			__obf_state_656_18:
				if (((Cfg.Passiveskill.CharacterPassiveSkill)(this)).CostCharge != 0)
				{
					goto __obf_state_656_9;
				}
				goto IL_0244;
			__obf_state_656_12:
				if (((Cfg.Passiveskill.CharacterPassiveSkill)(this)).MaxCharge != 0)
				{
					goto __obf_state_656_11;
				}
				goto IL_0586;
			__obf_state_656_27:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(88))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Passiveskill.CharacterPassiveSkill)(this)).ChargeType));
				goto IL_00c2;
			__obf_state_656_10:
				if (((Cfg.Passiveskill.CharacterPassiveSkill)(this)).SkillType != global::Cfg.Passive.ECharacterPassiveType.Other)
				{
					goto __obf_state_656_17;
				}
				goto IL_0513;
			__obf_state_656_26:
				if (((Cfg.Passiveskill.CharacterPassiveSkill)(this)).ChargeType != global::Cfg.Passive.EPSkillChargeType.None)
				{
					goto __obf_state_656_27;
				}
				goto IL_00c2;
			__obf_state_656_20:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)104)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Passiveskill.CharacterPassiveSkill)(this)).ChargePercent ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0570;
			__obf_state_656_25:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(120))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Passiveskill.CharacterPassiveSkill)(this)).Priority));
				goto IL_02c5;
			__obf_state_656_0:
				if (_unknownFields != null)
				{
					goto __obf_state_656_15;
				}
				return;
			__obf_state_656_1:
				((RepeatedField<Cfg.Passiveskill.PassiveSkillAttrCheckCondition>)(attrCheckCondition_)).WriteTo(ref output, (FieldCodec<Cfg.Passiveskill.PassiveSkillAttrCheckCondition>)(_repeated_attrCheckCondition_codec));
				((RepeatedField<Cfg.Passive.EPSkillTag>)(tags_)).WriteTo(ref output, (FieldCodec<Cfg.Passive.EPSkillTag>)(_repeated_tags_codec));
				if (graphId_ != null)
				{
					goto __obf_state_656_3;
				}
				goto IL_0338;
			__obf_state_656_default:
				if (((Cfg.Passiveskill.CharacterPassiveSkill)(this)).Id != 0)
				{
					goto __obf_state_656_16;
				}
				goto IL_038a;
			__obf_state_656_22:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Passiveskill.CharacterPassiveSkill)(this)).Type));
				goto IL_032d;
			__obf_state_656_23:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Passiveskill.CharacterPassiveSkill)(this)).EffectType));
				goto IL_027e;
			__obf_state_656_17:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)160)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Passiveskill.CharacterPassiveSkill)(this)).SkillType));
				goto IL_0513;
			__obf_state_656_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((1493720069), (-1493719923)))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Passiveskill.CharacterPassiveSkill)(this)).GraphId));
				goto IL_0338;
			__obf_state_656_7:
				if (((Cfg.Passiveskill.CharacterPassiveSkill)(this)).ChargeNumeric != global::Cfg.Numeric.ENumericId.None)
				{
					goto __obf_state_656_8;
				}
				goto IL_00ac;
			__obf_state_656_6:
				if (((Cfg.Passiveskill.CharacterPassiveSkill)(this)).Level != 0)
				{
					goto __obf_state_656_19;
				}
				goto IL_037f;
			__obf_state_656_24:
				{
					if (((Cfg.Passiveskill.CharacterPassiveSkill)(this)).ChargePercent)
					{
						goto __obf_state_656_20;
					}
					goto IL_0570;
				}
			IL_0395:
				goto __obf_state_656_13;
			IL_037f:
				goto __obf_state_656_14;
			IL_0338:
				goto __obf_state_656_10;
			IL_038a:
				goto __obf_state_656_6;
			IL_0570:
				goto __obf_state_656_21;
			IL_027e:
				goto __obf_state_656_18;
			IL_0513:
				goto __obf_state_656_0;
			IL_00c2:
				goto __obf_state_656_7;
			IL_02c5:
				goto __obf_state_656_1;
			IL_0586:
				goto __obf_state_656_26;
			IL_00ac:
				goto __obf_state_656_24;
			IL_0244:
				goto __obf_state_656_12;
			IL_032d:
				goto __obf_state_656_4;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 20;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 27:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Passiveskill.CharacterPassiveSkill)(this)).Type))));
					goto IL_0513;
				case 11:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Passiveskill.CharacterPassiveSkill)(this)).MaxCharge));
					goto IL_0110;
				case 5:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Passiveskill.CharacterPassiveSkill)(this)).EffectType))));
					goto IL_051e;
				case 26:
					if (((Cfg.Passiveskill.CharacterPassiveSkill)(this)).ChargePercent)
					{
						num = 7;
						continue;
					}
					goto IL_0197;
				case 6:
					if (_unknownFields != null)
					{
						num = 12;
						continue;
					}
					break;
				case 7:
					num2 += 2;
					goto IL_0197;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Passiveskill.CharacterPassiveSkill)(this)).Id != 0)
					{
						num = 10;
						continue;
					}
					goto IL_03de;
				case 13:
					num2 += ((RepeatedField<Cfg.Passiveskill.PassiveSkillAttrCheckCondition>)(attrCheckCondition_)).CalculateSize((FieldCodec<Cfg.Passiveskill.PassiveSkillAttrCheckCondition>)(_repeated_attrCheckCondition_codec));
					num2 += ((RepeatedField<Cfg.Passive.EPSkillTag>)(tags_)).CalculateSize((FieldCodec<Cfg.Passive.EPSkillTag>)(_repeated_tags_codec));
					if (graphId_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0325;
				case 3:
					if (((Cfg.Passiveskill.CharacterPassiveSkill)(this)).CostCharge != 0)
					{
						num = 15;
						continue;
					}
					goto IL_0181;
				case 10:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Passiveskill.CharacterPassiveSkill)(this)).Id))));
					goto IL_03de;
				case 18:
					if (((Cfg.Passiveskill.CharacterPassiveSkill)(this)).ChargeSource != global::Cfg.Passive.EPSkillChargeSource.Character)
					{
						num = 19;
						continue;
					}
					goto IL_018c;
				case 15:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Passiveskill.CharacterPassiveSkill)(this)).CostCharge))));
					goto IL_0181;
				case 2:
					if (((Cfg.Passiveskill.CharacterPassiveSkill)(this)).ChargeType != global::Cfg.Passive.EPSkillChargeType.None)
					{
						num = 14;
						continue;
					}
					goto IL_0099;
				case 21:
					if (((Cfg.Passiveskill.CharacterPassiveSkill)(this)).Type != global::Cfg.Passive.EPSkillType.Other)
					{
						num = 27;
						continue;
					}
					goto IL_0513;
				case 8:
					if (((Cfg.Passiveskill.CharacterPassiveSkill)(this)).ChargeNumeric != global::Cfg.Numeric.ENumericId.None)
					{
						num = 0;
						continue;
					}
					goto IL_031a;
				case 25:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Passiveskill.CharacterPassiveSkill)(this)).SkillType))));
					goto IL_030f;
				case 16:
					if (((Cfg.Passiveskill.CharacterPassiveSkill)(this)).EffectType != global::Cfg.Passive.EPSkillEffectType.Other)
					{
						num = 5;
						continue;
					}
					goto IL_051e;
				case 22:
					if (((Cfg.Passiveskill.CharacterPassiveSkill)(this)).Level != 0)
					{
						num = 23;
						continue;
					}
					goto IL_02dd;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Passiveskill.CharacterPassiveSkill)(this)).ChargeNumeric));
					goto IL_031a;
				case 17:
					if (((Cfg.Passiveskill.CharacterPassiveSkill)(this)).Priority != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0558;
				case 23:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Passiveskill.CharacterPassiveSkill)(this)).Level));
					goto IL_02dd;
				case 14:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Passiveskill.CharacterPassiveSkill)(this)).ChargeType))))));
					goto IL_0099;
				case 19:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Passiveskill.CharacterPassiveSkill)(this)).ChargeSource))));
					goto IL_018c;
				case 9:
					if (((Cfg.Passiveskill.CharacterPassiveSkill)(this)).SkillType != global::Cfg.Passive.ECharacterPassiveType.Other)
					{
						num = 25;
						continue;
					}
					goto IL_030f;
				case 1:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Passiveskill.CharacterPassiveSkill)(this)).GraphId));
					goto IL_0325;
				case 24:
					if (((Cfg.Passiveskill.CharacterPassiveSkill)(this)).MaxCharge != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0110;
				case 4:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Passiveskill.CharacterPassiveSkill)(this)).Priority))));
						goto IL_0558;
					}
					IL_03de:
					num = 22;
					continue;
					IL_0558:
					num = 13;
					continue;
					IL_0513:
					num = 16;
					continue;
					IL_02dd:
					num = 21;
					continue;
					IL_030f:
					num = 6;
					continue;
					IL_031a:
					num = 26;
					continue;
					IL_0197:
					num = 18;
					continue;
					IL_0099:
					num = 8;
					continue;
					IL_051e:
					num = 3;
					continue;
					IL_018c:
					num = 17;
					continue;
					IL_0181:
					num = 24;
					continue;
					IL_0110:
					num = 2;
					continue;
					IL_0325:
					num = 9;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CharacterPassiveSkill other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_657_default;
			__obf_state_657_15:
				if (graphId_ == null)
				{
					goto __obf_state_657_25;
				}
				goto IL_034a;
			__obf_state_657_25:
				((Cfg.Passiveskill.CharacterPassiveSkill)(this)).GraphId = (Cfg.Buff.BuffGraph)(new global::Cfg.Buff.BuffGraph());
				goto IL_034a;
			__obf_state_657_19:
				((Cfg.Passiveskill.CharacterPassiveSkill)(this)).Type = (Cfg.Passive.EPSkillType)((int)((Cfg.Passiveskill.CharacterPassiveSkill)(other)).Type);
				goto IL_0449;
			__obf_state_657_23:
				((Cfg.Buff.BuffGraph)(((Cfg.Passiveskill.CharacterPassiveSkill)(this)).GraphId)).MergeFrom((Cfg.Buff.BuffGraph)(((Cfg.Passiveskill.CharacterPassiveSkill)(other)).GraphId));
				goto IL_015d;
			__obf_state_657_20:
				if (((Cfg.Passiveskill.CharacterPassiveSkill)(other)).ChargeNumeric != global::Cfg.Numeric.ENumericId.None)
				{
					goto __obf_state_657_2;
				}
				goto IL_0426;
			__obf_state_657_5:
				if (((Cfg.Passiveskill.CharacterPassiveSkill)(other)).ChargeSource != global::Cfg.Passive.EPSkillChargeSource.Character)
				{
					goto __obf_state_657_6;
				}
				goto IL_01e9;
			__obf_state_657_17:
				if (((Cfg.Passiveskill.CharacterPassiveSkill)(other)).ChargePercent)
				{
					goto __obf_state_657_13;
				}
				goto IL_0454;
			__obf_state_657_4:
				((Cfg.Passiveskill.CharacterPassiveSkill)(this)).ChargeType = (Cfg.Passive.EPSkillChargeType)((int)((Cfg.Passiveskill.CharacterPassiveSkill)(other)).ChargeType);
				goto IL_024b;
			__obf_state_657_24:
				((Cfg.Passiveskill.CharacterPassiveSkill)(this)).Level = (((Cfg.Passiveskill.CharacterPassiveSkill)(other)).Level);
				goto IL_045f;
			__obf_state_657_10:
				if (((Cfg.Passiveskill.CharacterPassiveSkill)(other)).CostCharge != 0)
				{
					goto __obf_state_657_26;
				}
				goto IL_00e3;
			__obf_state_657_26:
				((Cfg.Passiveskill.CharacterPassiveSkill)(this)).CostCharge = (((Cfg.Passiveskill.CharacterPassiveSkill)(other)).CostCharge);
				goto IL_00e3;
			__obf_state_657_2:
				((Cfg.Passiveskill.CharacterPassiveSkill)(this)).ChargeNumeric = (Cfg.Numeric.ENumericId)((int)((Cfg.Passiveskill.CharacterPassiveSkill)(other)).ChargeNumeric);
				goto IL_0426;
			__obf_state_657_7:
				if (((Cfg.Passiveskill.CharacterPassiveSkill)(other)).Priority != 0)
				{
					goto __obf_state_657_8;
				}
				goto IL_037b;
			__obf_state_657_11:
				((RepeatedField<Cfg.Passiveskill.PassiveSkillAttrCheckCondition>)(attrCheckCondition_)).Add((IEnumerable<Cfg.Passiveskill.PassiveSkillAttrCheckCondition>)(other.attrCheckCondition_));
				((RepeatedField<Cfg.Passive.EPSkillTag>)(tags_)).Add((IEnumerable<Cfg.Passive.EPSkillTag>)(other.tags_));
				if (other.graphId_ != null)
				{
					goto __obf_state_657_15;
				}
				goto IL_015d;
			__obf_state_657_12:
				if (((Cfg.Passiveskill.CharacterPassiveSkill)(other)).Level != 0)
				{
					goto __obf_state_657_24;
				}
				goto IL_045f;
			__obf_state_657_default:
				if (((Cfg.Passiveskill.CharacterPassiveSkill)(other)).Id != 0)
				{
					goto __obf_state_657_16;
				}
				goto IL_0168;
			__obf_state_657_16:
				((Cfg.Passiveskill.CharacterPassiveSkill)(this)).Id = (((Cfg.Passiveskill.CharacterPassiveSkill)(other)).Id);
				goto IL_0168;
			__obf_state_657_14:
				if (((Cfg.Passiveskill.CharacterPassiveSkill)(other)).SkillType != global::Cfg.Passive.ECharacterPassiveType.Other)
				{
					goto __obf_state_657_1;
				}
				goto IL_01c9;
			__obf_state_657_28:
				((Cfg.Passiveskill.CharacterPassiveSkill)(this)).EffectType = (Cfg.Passive.EPSkillEffectType)((int)((Cfg.Passiveskill.CharacterPassiveSkill)(other)).EffectType);
				goto IL_0370;
			__obf_state_657_0:
				if (((Cfg.Passiveskill.CharacterPassiveSkill)(other)).Type != global::Cfg.Passive.EPSkillType.Other)
				{
					goto __obf_state_657_19;
				}
				goto IL_0449;
			__obf_state_657_1:
				((Cfg.Passiveskill.CharacterPassiveSkill)(this)).SkillType = (Cfg.Passive.ECharacterPassiveType)((int)((Cfg.Passiveskill.CharacterPassiveSkill)(other)).SkillType);
				goto IL_01c9;
			__obf_state_657_13:
				((Cfg.Passiveskill.CharacterPassiveSkill)(this)).ChargePercent = ((((Cfg.Passiveskill.CharacterPassiveSkill)(other)).ChargePercent ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0454;
			__obf_state_657_9:
				if (((Cfg.Passiveskill.CharacterPassiveSkill)(other)).ChargeType != global::Cfg.Passive.EPSkillChargeType.None)
				{
					goto __obf_state_657_4;
				}
				goto IL_024b;
			__obf_state_657_8:
				((Cfg.Passiveskill.CharacterPassiveSkill)(this)).Priority = (((Cfg.Passiveskill.CharacterPassiveSkill)(other)).Priority);
				goto IL_037b;
			__obf_state_657_21:
				if (((Cfg.Passiveskill.CharacterPassiveSkill)(other)).MaxCharge != 0)
				{
					goto __obf_state_657_27;
				}
				goto IL_0400;
			__obf_state_657_3:
				if (((Cfg.Passiveskill.CharacterPassiveSkill)(other)).EffectType != global::Cfg.Passive.EPSkillEffectType.Other)
				{
					goto __obf_state_657_28;
				}
				goto IL_0370;
			__obf_state_657_6:
				((Cfg.Passiveskill.CharacterPassiveSkill)(this)).ChargeSource = (Cfg.Passive.EPSkillChargeSource)((int)((Cfg.Passiveskill.CharacterPassiveSkill)(other)).ChargeSource);
				goto IL_01e9;
			__obf_state_657_27:
				((Cfg.Passiveskill.CharacterPassiveSkill)(this)).MaxCharge = (((Cfg.Passiveskill.CharacterPassiveSkill)(other)).MaxCharge);
				goto IL_0400;
			__obf_state_657_18:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0400:
				goto __obf_state_657_9;
			IL_01e9:
				goto __obf_state_657_7;
			IL_0370:
				goto __obf_state_657_10;
			IL_034a:
				goto __obf_state_657_23;
			IL_01c9:
				goto __obf_state_657_18;
			IL_0426:
				goto __obf_state_657_17;
			IL_0168:
				goto __obf_state_657_12;
			IL_015d:
				goto __obf_state_657_14;
			IL_037b:
				goto __obf_state_657_11;
			IL_0449:
				goto __obf_state_657_3;
			IL_00e3:
				goto __obf_state_657_21;
			IL_045f:
				goto __obf_state_657_0;
			IL_024b:
				goto __obf_state_657_20;
			IL_0454:
				goto __obf_state_657_5;


		}

		[DebuggerNonUserCode]
		public void MergeFrom(CodedInputStream input)
		{
			((CodedInputStream)(input)).ReadRawMessage((IMessage)(this));
		}

		[DebuggerNonUserCode]
		unsafe void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			uint num2 = default;
			while (true)
			{
				int num = 38;
				while (true)
				{
					switch (num)
					{
					case 15:
						((Cfg.Passiveskill.CharacterPassiveSkill)(this)).CostCharge = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 38:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 8;
						continue;
					case 37:
						num = ((num2 <= (uint)(130)) ? 2 : 17);
						continue;
					case 4:
						((Cfg.Passiveskill.CharacterPassiveSkill)(this)).ChargePercent = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 19:
						((Cfg.Passiveskill.CharacterPassiveSkill)(this)).ChargeSource = (Cfg.Passive.EPSkillChargeSource)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 27:
						num = ((num2 == (uint)8) ? 30 : 10);
						continue;
					case 34:
						if (graphId_ == null)
						{
							num = 6;
							continue;
						}
						goto IL_0687;
					case 32:
						((Cfg.Passiveskill.CharacterPassiveSkill)(this)).ChargeType = (Cfg.Passive.EPSkillChargeType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 9:
						if (num2 != (uint)(130))
						{
							goto IL_0419;
						}
						num = 41;
						continue;
					case 3:
						num = ((num2 != (uint)ExprUtility.Add((1493720069), (-1493719923))) ? 7 : 34);
						continue;
					case 5:
						num = ((num2 == (uint)ExprUtility.Add((-1630708005), (1630708093))) ? 32 : 36);
						continue;
					case 30:
						((Cfg.Passiveskill.CharacterPassiveSkill)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 12:
						num = ((num2 != (uint)(120)) ? 9 : 22);
						continue;
					case 39:
						((RepeatedField<Cfg.Passive.EPSkillTag>)(tags_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Passive.EPSkillTag>)(_repeated_tags_codec));
						break;
					case 29:
						num = ((num2 <= (uint)16) ? 27 : 40);
						continue;
					case 36:
						if (num2 != (uint)ExprUtility.Xor((537900291), (537900387)))
						{
							goto IL_0419;
						}
						num = 28;
						continue;
					case 13:
						((Cfg.Passiveskill.CharacterPassiveSkill)(this)).Type = (Cfg.Passive.EPSkillType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 14:
						num = ((num2 <= (uint)80) ? 21 : 5);
						continue;
					case 23:
						((Cfg.Passiveskill.CharacterPassiveSkill)(this)).EffectType = (Cfg.Passive.EPSkillEffectType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 41:
						((RepeatedField<Cfg.Passiveskill.PassiveSkillAttrCheckCondition>)(attrCheckCondition_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Passiveskill.PassiveSkillAttrCheckCondition>)(_repeated_attrCheckCondition_codec));
						break;
					case 26:
						((Cfg.Passiveskill.CharacterPassiveSkill)(this)).SkillType = (Cfg.Passive.ECharacterPassiveType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 21:
						num = ((num2 == (uint)72) ? 15 : 18);
						continue;
					case 18:
						if (num2 != (uint)80)
						{
							goto IL_0419;
						}
						num = 11;
						continue;
					case 0:
						if (num2 != (uint)ExprUtility.Multiply((-1283068237), (-1515113008)))
						{
							goto IL_0419;
						}
						num = 19;
						continue;
					default:
						num = ((num2 <= (uint)(537900291 ^ 0x200FB563)) ? 25 : 37);
						continue;
					case 16:
						if (num2 != (uint)ExprUtility.Xor((399458781), (399458647)))
						{
							goto IL_0419;
						}
						goto IL_0559;
					case 6:
						((Cfg.Passiveskill.CharacterPassiveSkill)(this)).GraphId = (Cfg.Buff.BuffGraph)(new global::Cfg.Buff.BuffGraph());
						goto IL_0687;
					case 25:
						num = ((num2 <= (uint)32) ? 29 : 14);
						continue;
					case 24:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 17:
						num = ((num2 > (uint)ExprUtility.Xor((399458781), (399458647))) ? 3 : 1);
						continue;
					case 22:
						((Cfg.Passiveskill.CharacterPassiveSkill)(this)).Priority = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						if (num2 == (uint)160)
						{
							num = 26;
							continue;
						}
						goto IL_0419;
					case 31:
						num = ((num2 == (uint)104) ? 4 : 0);
						continue;
					case 35:
						if (num2 == (uint)32)
						{
							num = 23;
							continue;
						}
						goto IL_0419;
					case 1:
						if (num2 != (uint)ExprUtility.Add((1094467435), (-1094467299)))
						{
							num = 16;
							continue;
						}
						goto IL_0559;
					case 40:
						num = ((num2 != (uint)(24)) ? 35 : 13);
						continue;
					case 20:
						((Cfg.Passiveskill.CharacterPassiveSkill)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 28:
						((Cfg.Passiveskill.CharacterPassiveSkill)(this)).ChargeNumeric = (Cfg.Numeric.ENumericId)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 10:
						if (num2 != (uint)16)
						{
							goto IL_0419;
						}
						num = 20;
						continue;
					case 11:
						((Cfg.Passiveskill.CharacterPassiveSkill)(this)).MaxCharge = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						num = ((num2 <= (uint)ExprUtility.Multiply((-1283068237), (-1515113008))) ? 31 : 12);
						continue;
					case 33:
						{
							((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((Cfg.Passiveskill.CharacterPassiveSkill)(this)).GraphId));
							break;
						}
						IL_0419:
						num = 24;
						continue;
						IL_0687:
						num = 33;
						continue;
						IL_0559:
						num = 39;
						continue;
					}
					break;
				}
			}
		}
	}
}
