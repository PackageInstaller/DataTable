namespace Cfg.Passiveskill
{
	public sealed class NormalPassiveSkill : IMessage<NormalPassiveSkill>, IMessage, IEquatable<NormalPassiveSkill>, IDeepCloneable<NormalPassiveSkill>, IBufferMessage
	{
		private static readonly MessageParser<NormalPassiveSkill> _parser = new MessageParser<NormalPassiveSkill>(() => new NormalPassiveSkill());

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

		private static readonly FieldCodec<PassiveSkillAttrCheckCondition> _repeated_attrCheckCondition_codec = FieldCodec.ForMessage(((uint)ExprUtility.Multiply((-846042475), (-2037088262))), (MessageParser<Cfg.Passiveskill.PassiveSkillAttrCheckCondition>)(Cfg.Passiveskill.PassiveSkillAttrCheckCondition.Parser));

		private readonly RepeatedField<PassiveSkillAttrCheckCondition> attrCheckCondition_;

		public const int TagsFieldNumber = 17;

		private static readonly FieldCodec<global::Cfg.Passive.EPSkillTag> _repeated_tags_codec = FieldCodec.ForEnum(((uint)(136)), (Func<Cfg.Passive.EPSkillTag, int>)((Func<global::Cfg.Passive.EPSkillTag, int>)((global::Cfg.Passive.EPSkillTag x) => (int)x)), (Func<int, Cfg.Passive.EPSkillTag>)((Func<int, global::Cfg.Passive.EPSkillTag>)((int x) => (global::Cfg.Passive.EPSkillTag)x)));

		private readonly RepeatedField<global::Cfg.Passive.EPSkillTag> tags_;

		public const int GraphIdFieldNumber = 18;

		private global::Cfg.Buff.BuffGraph graphId_;

		[DebuggerNonUserCode]
		public static MessageParser<NormalPassiveSkill> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPassiveskillReflection.Descriptor)).MessageTypes[ExprUtility.Add((-201418147), (201418157))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Passiveskill.NormalPassiveSkill.Descriptor;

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
		public NormalPassiveSkill()
		{
			attrCheckCondition_ = new RepeatedField<PassiveSkillAttrCheckCondition>();
			tags_ = new RepeatedField<global::Cfg.Passive.EPSkillTag>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public NormalPassiveSkill(NormalPassiveSkill other)
		{
			int num = 2;
			NormalPassiveSkill normalPassiveSkill3 = default;
			NormalPassiveSkill normalPassiveSkill = default;
			object obj = default;
			while (true)
			{
				NormalPassiveSkill normalPassiveSkill2;
				object obj2;
				switch (num)
				{
				case 1:
					normalPassiveSkill2 = normalPassiveSkill3;
					obj2 = null;
					goto IL_0119;
				case 3:
					normalPassiveSkill2 = normalPassiveSkill3;
					obj2 = ((Cfg.Buff.BuffGraph)(other.graphId_)).Clone();
					goto IL_0119;
				case 0:
					{
						normalPassiveSkill.graphId_ = (global::Cfg.Buff.BuffGraph)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0119:
					obj = obj2;
					normalPassiveSkill = normalPassiveSkill2;
					num = 0;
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
					normalPassiveSkill3 = this;
					num = 1;
				}
				else
				{
					normalPassiveSkill3 = this;
					num = 3;
				}
			}
		}

		[DebuggerNonUserCode]
		public NormalPassiveSkill Clone()
		{
			return new NormalPassiveSkill(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Passiveskill.NormalPassiveSkill)(this)).Equals((Cfg.Passiveskill.NormalPassiveSkill)(other as NormalPassiveSkill));
		}

		[DebuggerNonUserCode]
		public bool Equals(NormalPassiveSkill other)
		{
			int num = ((other != null) ? 19 : 0);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((((Cfg.Passiveskill.NormalPassiveSkill)(this)).ChargeNumeric == ((Cfg.Passiveskill.NormalPassiveSkill)(other)).ChargeNumeric) ? 17 : 31);
					break;
				case 12:
					num = ((((Cfg.Passiveskill.NormalPassiveSkill)(this)).MaxCharge == ((Cfg.Passiveskill.NormalPassiveSkill)(other)).MaxCharge) ? 29 : 22);
					break;
				case 24:
					return (byte)(0) != 0;
				case 19:
					num = ((other == this) ? 26 : 15);
					break;
				case 23:
					return (byte)(0) != 0;
				case 18:
					num = ((((Cfg.Passiveskill.NormalPassiveSkill)(this)).Type != ((Cfg.Passiveskill.NormalPassiveSkill)(other)).Type) ? 7 : 14);
					break;
				case 13:
					num = ((((Cfg.Passiveskill.NormalPassiveSkill)(this)).Level != ((Cfg.Passiveskill.NormalPassiveSkill)(other)).Level) ? 21 : 18);
					break;
				case 2:
					return (byte)(0) != 0;
				case 21:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					num = ((!object.Equals(((Cfg.Passiveskill.NormalPassiveSkill)(this)).GraphId, ((Cfg.Passiveskill.NormalPassiveSkill)(other)).GraphId)) ? 3 : 10);
					break;
				case 27:
					return (byte)(0) != 0;
				case 15:
					num = ((((Cfg.Passiveskill.NormalPassiveSkill)(this)).Id != ((Cfg.Passiveskill.NormalPassiveSkill)(other)).Id) ? 16 : 13);
					break;
				case 6:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				case 29:
					num = ((((Cfg.Passiveskill.NormalPassiveSkill)(this)).ChargeType != ((Cfg.Passiveskill.NormalPassiveSkill)(other)).ChargeType) ? 1 : 4);
					break;
				case 28:
					num = ((((Cfg.Passiveskill.NormalPassiveSkill)(this)).CostCharge == ((Cfg.Passiveskill.NormalPassiveSkill)(other)).CostCharge) ? 12 : 6);
					break;
				case 16:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 30:
					num = (((RepeatedField<Cfg.Passiveskill.PassiveSkillAttrCheckCondition>)(attrCheckCondition_)).Equals((RepeatedField<Cfg.Passiveskill.PassiveSkillAttrCheckCondition>)(other.attrCheckCondition_)) ? 8 : 23);
					break;
				case 22:
					return (byte)(0) != 0;
				case 20:
					num = ((((Cfg.Passiveskill.NormalPassiveSkill)(this)).Priority != ((Cfg.Passiveskill.NormalPassiveSkill)(other)).Priority) ? 27 : 30);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 31:
					return (byte)(0) != 0;
				case 25:
					num = ((((Cfg.Passiveskill.NormalPassiveSkill)(this)).ChargeSource != ((Cfg.Passiveskill.NormalPassiveSkill)(other)).ChargeSource) ? 24 : 20);
					break;
				case 14:
					num = ((((Cfg.Passiveskill.NormalPassiveSkill)(this)).EffectType != ((Cfg.Passiveskill.NormalPassiveSkill)(other)).EffectType) ? 2 : 28);
					break;
				case 17:
					num = ((((Cfg.Passiveskill.NormalPassiveSkill)(this)).ChargePercent == ((Cfg.Passiveskill.NormalPassiveSkill)(other)).ChargePercent) ? 25 : 5);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 26:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 8:
					num = ((!((RepeatedField<Cfg.Passive.EPSkillTag>)(tags_)).Equals((RepeatedField<Cfg.Passive.EPSkillTag>)(other.tags_))) ? 9 : 11);
					break;
				case 10:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 15;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 20:
					num2 ^= ((Cfg.Passiveskill.NormalPassiveSkill)(this)).Priority.GetHashCode();
					goto IL_03be;
				case 16:
					num2 ^= ((Cfg.Passiveskill.NormalPassiveSkill)(this)).Level.GetHashCode();
					goto IL_01d2;
				case 2:
					num2 ^= attrCheckCondition_.GetHashCode();
					num2 = ExprUtility.Xor((num2), (tags_.GetHashCode()));
					if (graphId_ != null)
					{
						num = 25;
						continue;
					}
					goto IL_03f7;
				case 18:
					if (((Cfg.Passiveskill.NormalPassiveSkill)(this)).EffectType != global::Cfg.Passive.EPSkillEffectType.Other)
					{
						num = 17;
						continue;
					}
					goto IL_0327;
				case 23:
					if (((Cfg.Passiveskill.NormalPassiveSkill)(this)).CostCharge != 0)
					{
						num = 21;
						continue;
					}
					goto IL_02c0;
				case 0:
					num2 ^= ((Cfg.Passiveskill.NormalPassiveSkill)(this)).ChargeSource.GetHashCode();
					goto IL_0425;
				case 14:
					if (((Cfg.Passiveskill.NormalPassiveSkill)(this)).Priority != 0)
					{
						num = 20;
						continue;
					}
					goto IL_03be;
				case 10:
					if (((Cfg.Passiveskill.NormalPassiveSkill)(this)).Type != global::Cfg.Passive.EPSkillType.Other)
					{
						num = 19;
						continue;
					}
					goto IL_02a8;
				case 25:
					num2 ^= ((Cfg.Passiveskill.NormalPassiveSkill)(this)).GraphId.GetHashCode();
					goto IL_03f7;
				case 22:
					num2 ^= ((Cfg.Passiveskill.NormalPassiveSkill)(this)).ChargePercent.GetHashCode();
					goto IL_0363;
				case 24:
					if (((Cfg.Passiveskill.NormalPassiveSkill)(this)).MaxCharge != 0)
					{
						num = 13;
						continue;
					}
					goto IL_02cc;
				case 19:
					num2 ^= ((Cfg.Passiveskill.NormalPassiveSkill)(this)).Type.GetHashCode();
					goto IL_02a8;
				case 17:
					num2 = ExprUtility.Xor((num2), (((Cfg.Passiveskill.NormalPassiveSkill)(this)).EffectType.GetHashCode()));
					goto IL_0327;
				case 21:
					num2 ^= ((Cfg.Passiveskill.NormalPassiveSkill)(this)).CostCharge.GetHashCode();
					goto IL_02c0;
				case 9:
					num2 ^= ((Cfg.Passiveskill.NormalPassiveSkill)(this)).Id.GetHashCode();
					goto IL_0217;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 4:
					num2 ^= ((Cfg.Passiveskill.NormalPassiveSkill)(this)).ChargeType.GetHashCode();
					goto IL_02b4;
				case 13:
					num2 ^= ((Cfg.Passiveskill.NormalPassiveSkill)(this)).MaxCharge.GetHashCode();
					goto IL_02cc;
				case 11:
					if (((Cfg.Passiveskill.NormalPassiveSkill)(this)).ChargeSource != global::Cfg.Passive.EPSkillChargeSource.Character)
					{
						num = 0;
						continue;
					}
					goto IL_0425;
				case 5:
					if (((Cfg.Passiveskill.NormalPassiveSkill)(this)).ChargePercent)
					{
						num = 22;
						continue;
					}
					goto IL_0363;
				case 1:
					if (((Cfg.Passiveskill.NormalPassiveSkill)(this)).ChargeType != global::Cfg.Passive.EPSkillChargeType.None)
					{
						num = 4;
						continue;
					}
					goto IL_02b4;
				case 12:
					if (((Cfg.Passiveskill.NormalPassiveSkill)(this)).Level != 0)
					{
						num = 16;
						continue;
					}
					goto IL_01d2;
				case 7:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((Cfg.Passiveskill.NormalPassiveSkill)(this)).Id != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0217;
				case 6:
					num2 ^= ((Cfg.Passiveskill.NormalPassiveSkill)(this)).ChargeNumeric.GetHashCode();
					goto IL_030f;
				case 8:
					{
						if (((Cfg.Passiveskill.NormalPassiveSkill)(this)).ChargeNumeric != global::Cfg.Numeric.ENumericId.None)
						{
							num = 6;
							continue;
						}
						goto IL_030f;
					}
					IL_030f:
					num = 5;
					continue;
					IL_01d2:
					num = 10;
					continue;
					IL_02c0:
					num = 24;
					continue;
					IL_0327:
					num = 23;
					continue;
					IL_02b4:
					num = 8;
					continue;
					IL_0217:
					num = 12;
					continue;
					IL_03be:
					num = 2;
					continue;
					IL_02cc:
					num = 1;
					continue;
					IL_0363:
					num = 11;
					continue;
					IL_03f7:
					num = 7;
					continue;
					IL_02a8:
					num = 18;
					continue;
					IL_0425:
					num = 14;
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
						goto __obf_state_650_default;
			__obf_state_650_13:
				if (((Cfg.Passiveskill.NormalPassiveSkill)(this)).ChargeSource != global::Cfg.Passive.EPSkillChargeSource.Character)
				{
					goto __obf_state_650_18;
				}
				goto IL_01bf;
			__obf_state_650_11:
				if (((Cfg.Passiveskill.NormalPassiveSkill)(this)).ChargeType != global::Cfg.Passive.EPSkillChargeType.None)
				{
					goto __obf_state_650_16;
				}
				goto IL_0110;
			__obf_state_650_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(120))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Passiveskill.NormalPassiveSkill)(this)).Priority));
				goto IL_029b;
			__obf_state_650_21:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Passiveskill.NormalPassiveSkill)(this)).MaxCharge));
				goto IL_01f8;
			__obf_state_650_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(88))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Passiveskill.NormalPassiveSkill)(this)).ChargeType));
				goto IL_0110;
			__obf_state_650_3:
				if (((Cfg.Passiveskill.NormalPassiveSkill)(this)).CostCharge != 0)
				{
					goto __obf_state_650_17;
				}
				goto IL_0079;
			__obf_state_650_25:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)104)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Passiveskill.NormalPassiveSkill)(this)).ChargePercent ? ((byte)1) : ((byte)0))) != 0);
				goto IL_00be;
			__obf_state_650_18:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(112))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Passiveskill.NormalPassiveSkill)(this)).ChargeSource));
				goto IL_01bf;
			__obf_state_650_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((537900291), (537900387)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Passiveskill.NormalPassiveSkill)(this)).ChargeNumeric));
				goto IL_035f;
			__obf_state_650_7:
				if (((Cfg.Passiveskill.NormalPassiveSkill)(this)).Type != global::Cfg.Passive.EPSkillType.Other)
				{
					goto __obf_state_650_6;
				}
				goto IL_0423;
			__obf_state_650_4:
				if (((Cfg.Passiveskill.NormalPassiveSkill)(this)).ChargeNumeric != global::Cfg.Numeric.ENumericId.None)
				{
					goto __obf_state_650_1;
				}
				goto IL_035f;
			__obf_state_650_23:
				if (_unknownFields != null)
				{
					goto __obf_state_650_19;
				}
				return;
			__obf_state_650_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Passiveskill.NormalPassiveSkill)(this)).Id));
				goto IL_00d4;
			__obf_state_650_10:
				if (((Cfg.Passiveskill.NormalPassiveSkill)(this)).Priority != 0)
				{
					goto __obf_state_650_0;
				}
				goto IL_029b;
			__obf_state_650_20:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Passiveskill.NormalPassiveSkill)(this)).Level));
				goto IL_03df;
			__obf_state_650_17:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Passiveskill.NormalPassiveSkill)(this)).CostCharge));
				goto IL_0079;
			__obf_state_650_22:
				if (((Cfg.Passiveskill.NormalPassiveSkill)(this)).EffectType != global::Cfg.Passive.EPSkillEffectType.Other)
				{
					goto __obf_state_650_8;
				}
				goto IL_04df;
			__obf_state_650_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Passiveskill.NormalPassiveSkill)(this)).EffectType));
				goto IL_04df;
			__obf_state_650_2:
				if (((Cfg.Passiveskill.NormalPassiveSkill)(this)).MaxCharge != 0)
				{
					goto __obf_state_650_21;
				}
				goto IL_01f8;
			__obf_state_650_default:
				if (((Cfg.Passiveskill.NormalPassiveSkill)(this)).Id != 0)
				{
					goto __obf_state_650_9;
				}
				goto IL_00d4;
			__obf_state_650_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Passiveskill.NormalPassiveSkill)(this)).Type));
				goto IL_0423;
			__obf_state_650_24:
				if (((Cfg.Passiveskill.NormalPassiveSkill)(this)).ChargePercent)
				{
					goto __obf_state_650_25;
				}
				goto IL_00be;
			__obf_state_650_19:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_650_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((1493720069), (-1493719923)))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Passiveskill.NormalPassiveSkill)(this)).GraphId));
				goto IL_0440;
			__obf_state_650_5:
				((RepeatedField<Cfg.Passiveskill.PassiveSkillAttrCheckCondition>)(attrCheckCondition_)).WriteTo(ref output, (FieldCodec<Cfg.Passiveskill.PassiveSkillAttrCheckCondition>)(_repeated_attrCheckCondition_codec));
				((RepeatedField<Cfg.Passive.EPSkillTag>)(tags_)).WriteTo(ref output, (FieldCodec<Cfg.Passive.EPSkillTag>)(_repeated_tags_codec));
				if (graphId_ != null)
				{
					goto __obf_state_650_14;
				}
				goto IL_0440;
			__obf_state_650_12:
				{
					if (((Cfg.Passiveskill.NormalPassiveSkill)(this)).Level != 0)
					{
						goto __obf_state_650_20;
					}
					goto IL_03df;
				}
			IL_0079:
				goto __obf_state_650_2;
			IL_0440:
				goto __obf_state_650_23;
			IL_01f8:
				goto __obf_state_650_11;
			IL_04df:
				goto __obf_state_650_3;
			IL_03df:
				goto __obf_state_650_7;
			IL_029b:
				goto __obf_state_650_5;
			IL_00d4:
				goto __obf_state_650_12;
			IL_01bf:
				goto __obf_state_650_10;
			IL_0110:
				goto __obf_state_650_4;
			IL_0423:
				goto __obf_state_650_22;
			IL_035f:
				goto __obf_state_650_24;
			IL_00be:
				goto __obf_state_650_13;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Passiveskill.NormalPassiveSkill)(this)).MaxCharge))))));
					goto IL_0101;
				case 2:
					if (_unknownFields != null)
					{
						num = 19;
						continue;
					}
					break;
				case 15:
					if (((Cfg.Passiveskill.NormalPassiveSkill)(this)).Type != global::Cfg.Passive.EPSkillType.Other)
					{
						num = 25;
						continue;
					}
					goto IL_02af;
				case 23:
					if (((Cfg.Passiveskill.NormalPassiveSkill)(this)).Priority != 0)
					{
						num = 9;
						continue;
					}
					goto IL_050f;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Passiveskill.NormalPassiveSkill)(this)).CostCharge));
					goto IL_0186;
				case 16:
					if (((Cfg.Passiveskill.NormalPassiveSkill)(this)).Level != 0)
					{
						num = 21;
						continue;
					}
					goto IL_00eb;
				case 22:
					if (((Cfg.Passiveskill.NormalPassiveSkill)(this)).ChargePercent)
					{
						num = 20;
						continue;
					}
					goto IL_0468;
				case 18:
					if (((Cfg.Passiveskill.NormalPassiveSkill)(this)).ChargeSource != global::Cfg.Passive.EPSkillChargeSource.Character)
					{
						num = 17;
						continue;
					}
					goto IL_0473;
				case 6:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Passiveskill.NormalPassiveSkill)(this)).Id));
					goto IL_041f;
				case 21:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Passiveskill.NormalPassiveSkill)(this)).Level));
					goto IL_00eb;
				case 17:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Passiveskill.NormalPassiveSkill)(this)).ChargeSource));
					goto IL_0473;
				case 14:
					if (((Cfg.Passiveskill.NormalPassiveSkill)(this)).MaxCharge != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0101;
				case 3:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Passiveskill.NormalPassiveSkill)(this)).GraphId));
					goto IL_039e;
				case 11:
					if (((Cfg.Passiveskill.NormalPassiveSkill)(this)).ChargeNumeric != global::Cfg.Numeric.ENumericId.None)
					{
						num = 0;
						continue;
					}
					goto IL_00c5;
				case 10:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Passiveskill.NormalPassiveSkill)(this)).ChargeType))));
					goto IL_01dc;
				case 13:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Passiveskill.NormalPassiveSkill)(this)).EffectType))));
					goto IL_0117;
				default:
					num2 = 0;
					if (((Cfg.Passiveskill.NormalPassiveSkill)(this)).Id != 0)
					{
						num = 6;
						continue;
					}
					goto IL_041f;
				case 8:
					if (((Cfg.Passiveskill.NormalPassiveSkill)(this)).CostCharge != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0186;
				case 12:
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Passiveskill.PassiveSkillAttrCheckCondition>)(attrCheckCondition_)).CalculateSize((FieldCodec<Cfg.Passiveskill.PassiveSkillAttrCheckCondition>)(_repeated_attrCheckCondition_codec))));
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Passive.EPSkillTag>)(tags_)).CalculateSize((FieldCodec<Cfg.Passive.EPSkillTag>)(_repeated_tags_codec))));
					if (graphId_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_039e;
				case 5:
					if (((Cfg.Passiveskill.NormalPassiveSkill)(this)).EffectType != global::Cfg.Passive.EPSkillEffectType.Other)
					{
						num = 13;
						continue;
					}
					goto IL_0117;
				case 24:
					if (((Cfg.Passiveskill.NormalPassiveSkill)(this)).ChargeType != global::Cfg.Passive.EPSkillChargeType.None)
					{
						num = 10;
						continue;
					}
					goto IL_01dc;
				case 9:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Passiveskill.NormalPassiveSkill)(this)).Priority));
					goto IL_050f;
				case 25:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Passiveskill.NormalPassiveSkill)(this)).Type))));
					goto IL_02af;
				case 0:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Passiveskill.NormalPassiveSkill)(this)).ChargeNumeric))));
					goto IL_00c5;
				case 20:
					num2 += 2;
					goto IL_0468;
				case 19:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_00eb:
					num = 15;
					continue;
					IL_0186:
					num = 14;
					continue;
					IL_0101:
					num = 24;
					continue;
					IL_0117:
					num = 8;
					continue;
					IL_01dc:
					num = 11;
					continue;
					IL_050f:
					num = 12;
					continue;
					IL_00c5:
					num = 22;
					continue;
					IL_039e:
					num = 2;
					continue;
					IL_041f:
					num = 16;
					continue;
					IL_0473:
					num = 23;
					continue;
					IL_02af:
					num = 5;
					continue;
					IL_0468:
					num = 18;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(NormalPassiveSkill other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_651_default;
			__obf_state_651_24:
				if (((Cfg.Passiveskill.NormalPassiveSkill)(other)).MaxCharge != 0)
				{
					goto __obf_state_651_5;
				}
				goto IL_0307;
			__obf_state_651_6:
				((RepeatedField<Cfg.Passiveskill.PassiveSkillAttrCheckCondition>)(attrCheckCondition_)).Add((IEnumerable<Cfg.Passiveskill.PassiveSkillAttrCheckCondition>)(other.attrCheckCondition_));
				((RepeatedField<Cfg.Passive.EPSkillTag>)(tags_)).Add((IEnumerable<Cfg.Passive.EPSkillTag>)(other.tags_));
				if (other.graphId_ != null)
				{
					goto __obf_state_651_23;
				}
				goto IL_0171;
			__obf_state_651_16:
				((Cfg.Passiveskill.NormalPassiveSkill)(this)).EffectType = (Cfg.Passive.EPSkillEffectType)((int)((Cfg.Passiveskill.NormalPassiveSkill)(other)).EffectType);
				goto IL_0391;
			__obf_state_651_22:
				((Cfg.Passiveskill.NormalPassiveSkill)(this)).GraphId = (Cfg.Buff.BuffGraph)(new global::Cfg.Buff.BuffGraph());
				goto IL_01d3;
			__obf_state_651_11:
				if (((Cfg.Passiveskill.NormalPassiveSkill)(other)).Level != 0)
				{
					goto __obf_state_651_25;
				}
				goto IL_0281;
			__obf_state_651_2:
				if (((Cfg.Passiveskill.NormalPassiveSkill)(other)).Priority != 0)
				{
					goto __obf_state_651_0;
				}
				goto IL_0415;
			__obf_state_651_26:
				if (((Cfg.Passiveskill.NormalPassiveSkill)(other)).ChargePercent)
				{
					goto __obf_state_651_13;
				}
				goto IL_015b;
			__obf_state_651_1:
				((Cfg.Passiveskill.NormalPassiveSkill)(this)).ChargeNumeric = (Cfg.Numeric.ENumericId)((int)((Cfg.Passiveskill.NormalPassiveSkill)(other)).ChargeNumeric);
				goto IL_03ef;
			__obf_state_651_21:
				((Cfg.Passiveskill.NormalPassiveSkill)(this)).Type = (Cfg.Passive.EPSkillType)((int)((Cfg.Passiveskill.NormalPassiveSkill)(other)).Type);
				goto IL_009f;
			__obf_state_651_19:
				if (((Cfg.Passiveskill.NormalPassiveSkill)(other)).EffectType != global::Cfg.Passive.EPSkillEffectType.Other)
				{
					goto __obf_state_651_16;
				}
				goto IL_0391;
			__obf_state_651_13:
				((Cfg.Passiveskill.NormalPassiveSkill)(this)).ChargePercent = ((((Cfg.Passiveskill.NormalPassiveSkill)(other)).ChargePercent ? ((byte)1) : ((byte)0))) != 0;
				goto IL_015b;
			__obf_state_651_7:
				if (((Cfg.Passiveskill.NormalPassiveSkill)(other)).ChargeSource != global::Cfg.Passive.EPSkillChargeSource.Character)
				{
					goto __obf_state_651_8;
				}
				goto IL_01fe;
			__obf_state_651_23:
				if (graphId_ == null)
				{
					goto __obf_state_651_22;
				}
				goto IL_01d3;
			__obf_state_651_17:
				((Cfg.Buff.BuffGraph)(((Cfg.Passiveskill.NormalPassiveSkill)(this)).GraphId)).MergeFrom((Cfg.Buff.BuffGraph)(((Cfg.Passiveskill.NormalPassiveSkill)(other)).GraphId));
				goto IL_0171;
			__obf_state_651_12:
				if (((Cfg.Passiveskill.NormalPassiveSkill)(other)).ChargeNumeric != global::Cfg.Numeric.ENumericId.None)
				{
					goto __obf_state_651_1;
				}
				goto IL_03ef;
			__obf_state_651_18:
				((Cfg.Passiveskill.NormalPassiveSkill)(this)).ChargeType = (Cfg.Passive.EPSkillChargeType)((int)((Cfg.Passiveskill.NormalPassiveSkill)(other)).ChargeType);
				goto IL_01f3;
			__obf_state_651_3:
				if (((Cfg.Passiveskill.NormalPassiveSkill)(other)).Type != global::Cfg.Passive.EPSkillType.Other)
				{
					goto __obf_state_651_21;
				}
				goto IL_009f;
			__obf_state_651_15:
				if (((Cfg.Passiveskill.NormalPassiveSkill)(other)).CostCharge != 0)
				{
					goto __obf_state_651_10;
				}
				goto IL_037b;
			__obf_state_651_4:
				if (((Cfg.Passiveskill.NormalPassiveSkill)(other)).ChargeType != global::Cfg.Passive.EPSkillChargeType.None)
				{
					goto __obf_state_651_18;
				}
				goto IL_01f3;
			__obf_state_651_8:
				((Cfg.Passiveskill.NormalPassiveSkill)(this)).ChargeSource = (Cfg.Passive.EPSkillChargeSource)((int)((Cfg.Passiveskill.NormalPassiveSkill)(other)).ChargeSource);
				goto IL_01fe;
			__obf_state_651_0:
				((Cfg.Passiveskill.NormalPassiveSkill)(this)).Priority = (((Cfg.Passiveskill.NormalPassiveSkill)(other)).Priority);
				goto IL_0415;
			__obf_state_651_10:
				((Cfg.Passiveskill.NormalPassiveSkill)(this)).CostCharge = (((Cfg.Passiveskill.NormalPassiveSkill)(other)).CostCharge);
				goto IL_037b;
			__obf_state_651_20:
				((Cfg.Passiveskill.NormalPassiveSkill)(this)).Id = (((Cfg.Passiveskill.NormalPassiveSkill)(other)).Id);
				goto IL_032f;
			__obf_state_651_default:
				if (((Cfg.Passiveskill.NormalPassiveSkill)(other)).Id != 0)
				{
					goto __obf_state_651_20;
				}
				goto IL_032f;
			__obf_state_651_25:
				((Cfg.Passiveskill.NormalPassiveSkill)(this)).Level = (((Cfg.Passiveskill.NormalPassiveSkill)(other)).Level);
				goto IL_0281;
			__obf_state_651_5:
				((Cfg.Passiveskill.NormalPassiveSkill)(this)).MaxCharge = (((Cfg.Passiveskill.NormalPassiveSkill)(other)).MaxCharge);
				goto IL_0307;
			__obf_state_651_9:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_032f:
				goto __obf_state_651_11;
			IL_0281:
				goto __obf_state_651_3;
			IL_037b:
				goto __obf_state_651_24;
			IL_01f3:
				goto __obf_state_651_12;
			IL_01d3:
				goto __obf_state_651_17;
			IL_0391:
				goto __obf_state_651_15;
			IL_01fe:
				goto __obf_state_651_2;
			IL_009f:
				goto __obf_state_651_19;
			IL_03ef:
				goto __obf_state_651_26;
			IL_0307:
				goto __obf_state_651_4;
			IL_015b:
				goto __obf_state_651_7;
			IL_0171:
				goto __obf_state_651_9;
			IL_0415:
				goto __obf_state_651_6;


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
				int num = 19;
				while (true)
				{
					switch (num)
					{
					case 10:
						if (num2 != (uint)(0x17CF41DD ^ 399458647))
						{
							num = 36;
							continue;
						}
						goto IL_0142;
					case 21:
						((Cfg.Passiveskill.NormalPassiveSkill)(this)).MaxCharge = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						num = ((num2 == (uint)(537900291 ^ 0x200FB563)) ? 18 : 9);
						continue;
					case 17:
						num = ((num2 == (uint)16) ? 13 : 11);
						continue;
					case 6:
						((Cfg.Passiveskill.NormalPassiveSkill)(this)).ChargePercent = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 26:
						num = ((num2 == (uint)(130)) ? 8 : 29);
						continue;
					case 8:
						((RepeatedField<Cfg.Passiveskill.PassiveSkillAttrCheckCondition>)(attrCheckCondition_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Passiveskill.PassiveSkillAttrCheckCondition>)(_repeated_attrCheckCondition_codec));
						break;
					case 31:
						if (num2 != (uint)(120))
						{
							goto IL_01ba;
						}
						num = 22;
						continue;
					case 30:
						((Cfg.Passiveskill.NormalPassiveSkill)(this)).ChargeSource = (Cfg.Passive.EPSkillChargeSource)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 3:
						num = ((num2 != (uint)32) ? 7 : 1);
						continue;
					case 37:
						((Cfg.Passiveskill.NormalPassiveSkill)(this)).Type = (Cfg.Passive.EPSkillType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 34:
						if (graphId_ == null)
						{
							num = 28;
							continue;
						}
						goto IL_03f6;
					case 14:
						((Cfg.Passiveskill.NormalPassiveSkill)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 36:
						if (num2 == (uint)(146))
						{
							num = 34;
							continue;
						}
						goto IL_01ba;
					case 35:
						num = ((num2 == (uint)8) ? 14 : 17);
						continue;
					case 13:
						((Cfg.Passiveskill.NormalPassiveSkill)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 18:
						((Cfg.Passiveskill.NormalPassiveSkill)(this)).ChargeNumeric = (Cfg.Numeric.ENumericId)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 27:
						((RepeatedField<Cfg.Passive.EPSkillTag>)(tags_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Passive.EPSkillTag>)(_repeated_tags_codec));
						break;
					default:
						num = ((num2 <= (uint)(88)) ? 20 : 24);
						continue;
					case 1:
						((Cfg.Passiveskill.NormalPassiveSkill)(this)).EffectType = (Cfg.Passive.EPSkillEffectType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 25:
						num = ((num2 > (uint)(136)) ? 10 : 26);
						continue;
					case 4:
						num = ((num2 != (uint)80) ? 23 : 21);
						continue;
					case 2:
						((Cfg.Passiveskill.NormalPassiveSkill)(this)).ChargeType = (Cfg.Passive.EPSkillChargeType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 9:
						if (num2 == (uint)104)
						{
							num = 6;
							continue;
						}
						goto IL_01ba;
					case 7:
						if (num2 != (uint)72)
						{
							goto IL_01ba;
						}
						num = 15;
						continue;
					case 28:
						((Cfg.Passiveskill.NormalPassiveSkill)(this)).GraphId = (Cfg.Buff.BuffGraph)(new global::Cfg.Buff.BuffGraph());
						goto IL_03f6;
					case 38:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((Cfg.Passiveskill.NormalPassiveSkill)(this)).GraphId));
						break;
					case 19:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 32;
							continue;
						}
						return;
					case 22:
						((Cfg.Passiveskill.NormalPassiveSkill)(this)).Priority = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 16:
						num = ((num2 <= (uint)104) ? 5 : 12);
						continue;
					case 29:
						if (num2 == (uint)(136))
						{
							goto IL_0142;
						}
						goto IL_01ba;
					case 23:
						if (num2 == (uint)(88))
						{
							num = 2;
							continue;
						}
						goto IL_01ba;
					case 12:
						num = ((num2 != (uint)ExprUtility.Multiply((-1283068237), (-1515113008))) ? 31 : 30);
						continue;
					case 20:
						num = ((num2 > (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 33 : 35);
						continue;
					case 33:
						num = ((num2 <= (uint)72) ? 3 : 4);
						continue;
					case 24:
						num = ((num2 <= (uint)ExprUtility.Add((-171522565), (171522685))) ? 16 : 25);
						continue;
					case 15:
						((Cfg.Passiveskill.NormalPassiveSkill)(this)).CostCharge = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						{
							if (num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341)))
							{
								goto IL_01ba;
							}
							num = 37;
							continue;
						}
						IL_03f6:
						num = 38;
						continue;
						IL_0142:
						num = 27;
						continue;
						IL_01ba:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
