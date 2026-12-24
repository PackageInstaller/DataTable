namespace Cfg.Passiveskill
{
	public sealed class TacticPassiveSkill : IMessage<TacticPassiveSkill>, IMessage, IEquatable<TacticPassiveSkill>, IDeepCloneable<TacticPassiveSkill>, IBufferMessage
	{
		private static readonly MessageParser<TacticPassiveSkill> _parser = new MessageParser<TacticPassiveSkill>(() => new TacticPassiveSkill());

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

		[DebuggerNonUserCode]
		public static MessageParser<TacticPassiveSkill> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPassiveskillReflection.Descriptor)).MessageTypes[11];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Passiveskill.TacticPassiveSkill.Descriptor;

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
		public TacticPassiveSkill()
		{
			attrCheckCondition_ = new RepeatedField<PassiveSkillAttrCheckCondition>();
			tags_ = new RepeatedField<global::Cfg.Passive.EPSkillTag>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public TacticPassiveSkill(TacticPassiveSkill other)
		{
			int num = 2;
			TacticPassiveSkill tacticPassiveSkill3 = default;
			TacticPassiveSkill tacticPassiveSkill = default;
			object obj = default;
			while (true)
			{
				TacticPassiveSkill tacticPassiveSkill2;
				object obj2;
				switch (num)
				{
				case 1:
					tacticPassiveSkill2 = tacticPassiveSkill3;
					obj2 = null;
					goto IL_011f;
				case 3:
					tacticPassiveSkill2 = tacticPassiveSkill3;
					obj2 = ((Cfg.Buff.BuffGraph)(other.graphId_)).Clone();
					goto IL_011f;
				case 0:
					{
						tacticPassiveSkill.graphId_ = (global::Cfg.Buff.BuffGraph)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_011f:
					obj = obj2;
					tacticPassiveSkill = tacticPassiveSkill2;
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
					tacticPassiveSkill3 = this;
					num = 1;
				}
				else
				{
					tacticPassiveSkill3 = this;
					num = 3;
				}
			}
		}

		[DebuggerNonUserCode]
		public TacticPassiveSkill Clone()
		{
			return new TacticPassiveSkill(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Passiveskill.TacticPassiveSkill)(this)).Equals((Cfg.Passiveskill.TacticPassiveSkill)(other as TacticPassiveSkill));
		}

		[DebuggerNonUserCode]
		public bool Equals(TacticPassiveSkill other)
		{
			int num = ((other != null) ? 19 : 4);
			while (true)
			{
				switch (num)
				{
				case 14:
					return (byte)(0) != 0;
				case 26:
					num = ((((Cfg.Passiveskill.TacticPassiveSkill)(this)).ChargeSource == ((Cfg.Passiveskill.TacticPassiveSkill)(other)).ChargeSource) ? 6 : 17);
					break;
				case 8:
					return (byte)(1) != 0;
				case 12:
					num = ((((Cfg.Passiveskill.TacticPassiveSkill)(this)).ChargePercent != ((Cfg.Passiveskill.TacticPassiveSkill)(other)).ChargePercent) ? 5 : 26);
					break;
				case 19:
					num = ((other != this) ? 29 : 8);
					break;
				case 2:
					return (byte)(0) != 0;
				case 0:
					num = ((!object.Equals(((Cfg.Passiveskill.TacticPassiveSkill)(this)).GraphId, ((Cfg.Passiveskill.TacticPassiveSkill)(other)).GraphId)) ? 25 : 21);
					break;
				case 11:
					num = ((((Cfg.Passiveskill.TacticPassiveSkill)(this)).CostCharge == ((Cfg.Passiveskill.TacticPassiveSkill)(other)).CostCharge) ? 1 : 28);
					break;
				case 13:
					num = ((((Cfg.Passiveskill.TacticPassiveSkill)(this)).EffectType == ((Cfg.Passiveskill.TacticPassiveSkill)(other)).EffectType) ? 11 : 9);
					break;
				case 25:
					return (byte)(0) != 0;
				case 7:
					num = ((!((RepeatedField<Cfg.Passiveskill.PassiveSkillAttrCheckCondition>)(attrCheckCondition_)).Equals((RepeatedField<Cfg.Passiveskill.PassiveSkillAttrCheckCondition>)(other.attrCheckCondition_))) ? 14 : 20);
					break;
				case 22:
					num = ((((Cfg.Passiveskill.TacticPassiveSkill)(this)).ChargeNumeric != ((Cfg.Passiveskill.TacticPassiveSkill)(other)).ChargeNumeric) ? 15 : 12);
					break;
				case 31:
					return (byte)(0) != 0;
				case 17:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 16:
					return (byte)(0) != 0;
				case 18:
					return (byte)(0) != 0;
				case 20:
					num = (((RepeatedField<Cfg.Passive.EPSkillTag>)(tags_)).Equals((RepeatedField<Cfg.Passive.EPSkillTag>)(other.tags_)) ? 0 : 10);
					break;
				case 3:
					num = ((((Cfg.Passiveskill.TacticPassiveSkill)(this)).Level != ((Cfg.Passiveskill.TacticPassiveSkill)(other)).Level) ? 31 : 24);
					break;
				case 27:
					return (byte)(0) != 0;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 28:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 29:
					num = ((((Cfg.Passiveskill.TacticPassiveSkill)(this)).Id == ((Cfg.Passiveskill.TacticPassiveSkill)(other)).Id) ? 3 : 16);
					break;
				case 15:
					return (byte)(0) != 0;
				case 24:
					num = ((((Cfg.Passiveskill.TacticPassiveSkill)(this)).Type == ((Cfg.Passiveskill.TacticPassiveSkill)(other)).Type) ? 13 : 27);
					break;
				case 6:
					num = ((((Cfg.Passiveskill.TacticPassiveSkill)(this)).Priority == ((Cfg.Passiveskill.TacticPassiveSkill)(other)).Priority) ? 7 : 18);
					break;
				case 23:
					return (byte)(0) != 0;
				case 30:
					num = ((((Cfg.Passiveskill.TacticPassiveSkill)(this)).ChargeType != ((Cfg.Passiveskill.TacticPassiveSkill)(other)).ChargeType) ? 2 : 22);
					break;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((((Cfg.Passiveskill.TacticPassiveSkill)(this)).MaxCharge != ((Cfg.Passiveskill.TacticPassiveSkill)(other)).MaxCharge) ? 23 : 30);
					break;
				case 21:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 25;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 22:
					num2 ^= ((Cfg.Passiveskill.TacticPassiveSkill)(this)).ChargeSource.GetHashCode();
					goto IL_0147;
				case 5:
					if (((Cfg.Passiveskill.TacticPassiveSkill)(this)).MaxCharge != 0)
					{
						num = 16;
						continue;
					}
					goto IL_03d7;
				case 24:
					num2 ^= ((Cfg.Passiveskill.TacticPassiveSkill)(this)).Type.GetHashCode();
					goto IL_03cb;
				case 21:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 9:
					num2 ^= ((Cfg.Passiveskill.TacticPassiveSkill)(this)).GraphId.GetHashCode();
					goto IL_0244;
				case 10:
					num2 ^= ((Cfg.Passiveskill.TacticPassiveSkill)(this)).ChargeType.GetHashCode();
					goto IL_0168;
				case 17:
					if (((Cfg.Passiveskill.TacticPassiveSkill)(this)).ChargeType != global::Cfg.Passive.EPSkillChargeType.None)
					{
						num = 10;
						continue;
					}
					goto IL_0168;
				case 2:
					if (((Cfg.Passiveskill.TacticPassiveSkill)(this)).Level != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0271;
				case 1:
					num2 ^= ((Cfg.Passiveskill.TacticPassiveSkill)(this)).ChargeNumeric.GetHashCode();
					goto IL_03b3;
				case 18:
					if (((Cfg.Passiveskill.TacticPassiveSkill)(this)).ChargePercent)
					{
						num = 7;
						continue;
					}
					goto IL_0129;
				case 19:
					if (((Cfg.Passiveskill.TacticPassiveSkill)(this)).CostCharge != 0)
					{
						num = 3;
						continue;
					}
					goto IL_01bd;
				case 3:
					num2 ^= ((Cfg.Passiveskill.TacticPassiveSkill)(this)).CostCharge.GetHashCode();
					goto IL_01bd;
				case 23:
					num2 = ExprUtility.Xor((num2), (((Cfg.Passiveskill.TacticPassiveSkill)(this)).Priority.GetHashCode()));
					goto IL_027d;
				case 4:
					if (((Cfg.Passiveskill.TacticPassiveSkill)(this)).ChargeSource != global::Cfg.Passive.EPSkillChargeSource.Character)
					{
						num = 22;
						continue;
					}
					goto IL_0147;
				case 14:
					num2 ^= ((Cfg.Passiveskill.TacticPassiveSkill)(this)).Id.GetHashCode();
					goto IL_0208;
				case 6:
					if (((Cfg.Passiveskill.TacticPassiveSkill)(this)).Type != global::Cfg.Passive.EPSkillType.Other)
					{
						num = 24;
						continue;
					}
					goto IL_03cb;
				case 15:
					if (_unknownFields != null)
					{
						num = 21;
						continue;
					}
					break;
				case 20:
					if (((Cfg.Passiveskill.TacticPassiveSkill)(this)).ChargeNumeric != global::Cfg.Numeric.ENumericId.None)
					{
						num = 1;
						continue;
					}
					goto IL_03b3;
				case 13:
					if (((Cfg.Passiveskill.TacticPassiveSkill)(this)).EffectType != global::Cfg.Passive.EPSkillEffectType.Other)
					{
						num = 11;
						continue;
					}
					goto IL_0308;
				case 0:
					num2 = ExprUtility.Xor((num2), (attrCheckCondition_.GetHashCode()));
					num2 ^= tags_.GetHashCode();
					if (graphId_ != null)
					{
						num = 9;
						continue;
					}
					goto IL_0244;
				case 7:
					num2 = ExprUtility.Xor((num2), (((Cfg.Passiveskill.TacticPassiveSkill)(this)).ChargePercent.GetHashCode()));
					goto IL_0129;
				case 8:
					num2 ^= ((Cfg.Passiveskill.TacticPassiveSkill)(this)).Level.GetHashCode();
					goto IL_0271;
				case 11:
					num2 ^= ((Cfg.Passiveskill.TacticPassiveSkill)(this)).EffectType.GetHashCode();
					goto IL_0308;
				case 12:
					if (((Cfg.Passiveskill.TacticPassiveSkill)(this)).Priority != 0)
					{
						num = 23;
						continue;
					}
					goto IL_027d;
				case 16:
					num2 = ExprUtility.Xor((num2), (((Cfg.Passiveskill.TacticPassiveSkill)(this)).MaxCharge.GetHashCode()));
					goto IL_03d7;
				default:
					{
						num2 = 1;
						if (((Cfg.Passiveskill.TacticPassiveSkill)(this)).Id != 0)
						{
							num = 14;
							continue;
						}
						goto IL_0208;
					}
					IL_0168:
					num = 20;
					continue;
					IL_0308:
					num = 19;
					continue;
					IL_0244:
					num = 15;
					continue;
					IL_0208:
					num = 2;
					continue;
					IL_03cb:
					num = 13;
					continue;
					IL_027d:
					num = 0;
					continue;
					IL_01bd:
					num = 5;
					continue;
					IL_0147:
					num = 12;
					continue;
					IL_0129:
					num = 4;
					continue;
					IL_03b3:
					num = 18;
					continue;
					IL_03d7:
					num = 17;
					continue;
					IL_0271:
					num = 6;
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
						goto __obf_state_652_default;
			__obf_state_652_21:
				if (((Cfg.Passiveskill.TacticPassiveSkill)(this)).Type != global::Cfg.Passive.EPSkillType.Other)
				{
					goto __obf_state_652_18;
				}
				goto IL_02bb;
			__obf_state_652_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)104)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Passiveskill.TacticPassiveSkill)(this)).ChargePercent ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0081;
			__obf_state_652_11:
				if (((Cfg.Passiveskill.TacticPassiveSkill)(this)).ChargeNumeric != global::Cfg.Numeric.ENumericId.None)
				{
					goto __obf_state_652_8;
				}
				goto IL_0135;
			__obf_state_652_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(88))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Passiveskill.TacticPassiveSkill)(this)).ChargeType));
				goto IL_0114;
			__obf_state_652_15:
				if (((Cfg.Passiveskill.TacticPassiveSkill)(this)).ChargeSource != global::Cfg.Passive.EPSkillChargeSource.Character)
				{
					goto __obf_state_652_20;
				}
				goto IL_034c;
			__obf_state_652_default:
				if (((Cfg.Passiveskill.TacticPassiveSkill)(this)).Id != 0)
				{
					goto __obf_state_652_7;
				}
				goto IL_04a8;
			__obf_state_652_23:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(120))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Passiveskill.TacticPassiveSkill)(this)).Priority));
				goto IL_0140;
			__obf_state_652_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Passiveskill.TacticPassiveSkill)(this)).EffectType));
				goto IL_0079;
			__obf_state_652_17:
				if (((Cfg.Passiveskill.TacticPassiveSkill)(this)).ChargeType != global::Cfg.Passive.EPSkillChargeType.None)
				{
					goto __obf_state_652_3;
				}
				goto IL_0114;
			__obf_state_652_18:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Passiveskill.TacticPassiveSkill)(this)).Type));
				goto IL_02bb;
			__obf_state_652_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Passiveskill.TacticPassiveSkill)(this)).CostCharge));
				goto IL_021d;
			__obf_state_652_5:
				if (((Cfg.Passiveskill.TacticPassiveSkill)(this)).Level != 0)
				{
					goto __obf_state_652_0;
				}
				goto IL_011f;
			__obf_state_652_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((1493720069), (-1493719923)))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Passiveskill.TacticPassiveSkill)(this)).GraphId));
				goto IL_04f9;
			__obf_state_652_13:
				if (((Cfg.Passiveskill.TacticPassiveSkill)(this)).EffectType != global::Cfg.Passive.EPSkillEffectType.Other)
				{
					goto __obf_state_652_14;
				}
				goto IL_0079;
			__obf_state_652_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Passiveskill.TacticPassiveSkill)(this)).MaxCharge));
				goto IL_04d1;
			__obf_state_652_22:
				if (_unknownFields != null)
				{
					goto __obf_state_652_12;
				}
				return;
			__obf_state_652_24:
				if (((Cfg.Passiveskill.TacticPassiveSkill)(this)).Priority != 0)
				{
					goto __obf_state_652_23;
				}
				goto IL_0140;
			__obf_state_652_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Passiveskill.TacticPassiveSkill)(this)).Id));
				goto IL_04a8;
			__obf_state_652_9:
				if (((Cfg.Passiveskill.TacticPassiveSkill)(this)).ChargePercent)
				{
					goto __obf_state_652_16;
				}
				goto IL_0081;
			__obf_state_652_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Passiveskill.TacticPassiveSkill)(this)).Level));
				goto IL_011f;
			__obf_state_652_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(537900291 ^ 0x200FB563))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Passiveskill.TacticPassiveSkill)(this)).ChargeNumeric));
				goto IL_0135;
			__obf_state_652_25:
				((RepeatedField<Cfg.Passiveskill.PassiveSkillAttrCheckCondition>)(attrCheckCondition_)).WriteTo(ref output, (FieldCodec<Cfg.Passiveskill.PassiveSkillAttrCheckCondition>)(_repeated_attrCheckCondition_codec));
				((RepeatedField<Cfg.Passive.EPSkillTag>)(tags_)).WriteTo(ref output, (FieldCodec<Cfg.Passive.EPSkillTag>)(_repeated_tags_codec));
				if (graphId_ != null)
				{
					goto __obf_state_652_4;
				}
				goto IL_04f9;
			__obf_state_652_20:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((-1283068237), (-1515113008)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Passiveskill.TacticPassiveSkill)(this)).ChargeSource));
				goto IL_034c;
			__obf_state_652_12:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_652_1:
				if (((Cfg.Passiveskill.TacticPassiveSkill)(this)).MaxCharge != 0)
				{
					goto __obf_state_652_2;
				}
				goto IL_04d1;
			__obf_state_652_10:
				{
					if (((Cfg.Passiveskill.TacticPassiveSkill)(this)).CostCharge != 0)
					{
						goto __obf_state_652_6;
					}
					goto IL_021d;
				}
			IL_034c:
				goto __obf_state_652_24;
			IL_0114:
				goto __obf_state_652_11;
			IL_04d1:
				goto __obf_state_652_17;
			IL_02bb:
				goto __obf_state_652_13;
			IL_04f9:
				goto __obf_state_652_22;
			IL_0135:
				goto __obf_state_652_9;
			IL_011f:
				goto __obf_state_652_21;
			IL_021d:
				goto __obf_state_652_1;
			IL_0079:
				goto __obf_state_652_10;
			IL_0140:
				goto __obf_state_652_25;
			IL_0081:
				goto __obf_state_652_15;
			IL_04a8:
				goto __obf_state_652_5;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 14;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 24:
					if (((Cfg.Passiveskill.TacticPassiveSkill)(this)).ChargeNumeric != global::Cfg.Numeric.ENumericId.None)
					{
						num = 1;
						continue;
					}
					goto IL_03ee;
				case 0:
					if (((Cfg.Passiveskill.TacticPassiveSkill)(this)).ChargeType != global::Cfg.Passive.EPSkillChargeType.None)
					{
						num = 20;
						continue;
					}
					goto IL_0120;
				case 5:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Passiveskill.TacticPassiveSkill)(this)).ChargeNumeric));
					goto IL_03ee;
				case 8:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Passiveskill.TacticPassiveSkill)(this)).GraphId));
					goto IL_048d;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Passiveskill.TacticPassiveSkill)(this)).Level))));
					goto IL_0244;
				case 11:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Passiveskill.TacticPassiveSkill)(this)).EffectType))));
					goto IL_04ae;
				case 13:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 23:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Passiveskill.TacticPassiveSkill)(this)).Id))));
					goto IL_0332;
				case 6:
					if (((Cfg.Passiveskill.TacticPassiveSkill)(this)).EffectType != global::Cfg.Passive.EPSkillEffectType.Other)
					{
						num = 11;
						continue;
					}
					goto IL_04ae;
				case 19:
					if (((Cfg.Passiveskill.TacticPassiveSkill)(this)).ChargePercent)
					{
						num = 22;
						continue;
					}
					goto IL_01ff;
				case 18:
					num2 += ((RepeatedField<Cfg.Passiveskill.PassiveSkillAttrCheckCondition>)(attrCheckCondition_)).CalculateSize((FieldCodec<Cfg.Passiveskill.PassiveSkillAttrCheckCondition>)(_repeated_attrCheckCondition_codec));
					num2 += ((RepeatedField<Cfg.Passive.EPSkillTag>)(tags_)).CalculateSize((FieldCodec<Cfg.Passive.EPSkillTag>)(_repeated_tags_codec));
					if (graphId_ != null)
					{
						num = 8;
						continue;
					}
					goto IL_048d;
				case 4:
					if (((Cfg.Passiveskill.TacticPassiveSkill)(this)).ChargeSource != global::Cfg.Passive.EPSkillChargeSource.Character)
					{
						num = 15;
						continue;
					}
					goto IL_014e;
				case 12:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Passiveskill.TacticPassiveSkill)(this)).MaxCharge))));
					goto IL_0096;
				case 17:
					if (((Cfg.Passiveskill.TacticPassiveSkill)(this)).Level != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0244;
				case 20:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Passiveskill.TacticPassiveSkill)(this)).ChargeType));
					goto IL_0120;
				case 7:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Passiveskill.TacticPassiveSkill)(this)).Type))));
					goto IL_04a3;
				case 9:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Passiveskill.TacticPassiveSkill)(this)).Priority))))));
					goto IL_0459;
				case 10:
					if (((Cfg.Passiveskill.TacticPassiveSkill)(this)).MaxCharge != 0)
					{
						num = 12;
						continue;
					}
					goto IL_0096;
				case 15:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Passiveskill.TacticPassiveSkill)(this)).ChargeSource));
					goto IL_014e;
				case 22:
					num2 += 2;
					goto IL_01ff;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Passiveskill.TacticPassiveSkill)(this)).Id != 0)
					{
						num = 23;
						continue;
					}
					goto IL_0332;
				case 16:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Passiveskill.TacticPassiveSkill)(this)).CostCharge));
					goto IL_00be;
				case 21:
					if (((Cfg.Passiveskill.TacticPassiveSkill)(this)).CostCharge != 0)
					{
						num = 16;
						continue;
					}
					goto IL_00be;
				case 25:
					if (((Cfg.Passiveskill.TacticPassiveSkill)(this)).Type != global::Cfg.Passive.EPSkillType.Other)
					{
						num = 7;
						continue;
					}
					goto IL_04a3;
				case 3:
					{
						if (((Cfg.Passiveskill.TacticPassiveSkill)(this)).Priority != 0)
						{
							num = 9;
							continue;
						}
						goto IL_0459;
					}
					IL_04ae:
					num = 21;
					continue;
					IL_0244:
					num = 25;
					continue;
					IL_00be:
					num = 10;
					continue;
					IL_048d:
					num = 13;
					continue;
					IL_0459:
					num = 18;
					continue;
					IL_04a3:
					num = 6;
					continue;
					IL_0096:
					num = 0;
					continue;
					IL_014e:
					num = 3;
					continue;
					IL_03ee:
					num = 19;
					continue;
					IL_01ff:
					num = 4;
					continue;
					IL_0120:
					num = 24;
					continue;
					IL_0332:
					num = 17;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TacticPassiveSkill other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_653_default;
			__obf_state_653_17:
				((Cfg.Passiveskill.TacticPassiveSkill)(this)).MaxCharge = (((Cfg.Passiveskill.TacticPassiveSkill)(other)).MaxCharge);
				goto IL_00d9;
			__obf_state_653_11:
				if (((Cfg.Passiveskill.TacticPassiveSkill)(other)).ChargeType != global::Cfg.Passive.EPSkillChargeType.None)
				{
					goto __obf_state_653_6;
				}
				goto IL_03b0;
			__obf_state_653_6:
				((Cfg.Passiveskill.TacticPassiveSkill)(this)).ChargeType = (Cfg.Passive.EPSkillChargeType)((int)((Cfg.Passiveskill.TacticPassiveSkill)(other)).ChargeType);
				goto IL_03b0;
			__obf_state_653_22:
				if (((Cfg.Passiveskill.TacticPassiveSkill)(other)).Priority != 0)
				{
					goto __obf_state_653_18;
				}
				goto IL_01f1;
			__obf_state_653_25:
				((Cfg.Passiveskill.TacticPassiveSkill)(this)).Type = (Cfg.Passive.EPSkillType)((int)((Cfg.Passiveskill.TacticPassiveSkill)(other)).Type);
				goto IL_01e6;
			__obf_state_653_16:
				((Cfg.Passiveskill.TacticPassiveSkill)(this)).Id = (((Cfg.Passiveskill.TacticPassiveSkill)(other)).Id);
				goto IL_0312;
			__obf_state_653_10:
				((Cfg.Buff.BuffGraph)(((Cfg.Passiveskill.TacticPassiveSkill)(this)).GraphId)).MergeFrom((Cfg.Buff.BuffGraph)(((Cfg.Passiveskill.TacticPassiveSkill)(other)).GraphId));
				goto IL_0268;
			__obf_state_653_20:
				((Cfg.Passiveskill.TacticPassiveSkill)(this)).ChargePercent = ((((Cfg.Passiveskill.TacticPassiveSkill)(other)).ChargePercent ? ((byte)1) : ((byte)0))) != 0;
				goto IL_023d;
			__obf_state_653_23:
				((Cfg.Passiveskill.TacticPassiveSkill)(this)).ChargeSource = (Cfg.Passive.EPSkillChargeSource)((int)((Cfg.Passiveskill.TacticPassiveSkill)(other)).ChargeSource);
				goto IL_0168;
			__obf_state_653_9:
				((Cfg.Passiveskill.TacticPassiveSkill)(this)).CostCharge = (((Cfg.Passiveskill.TacticPassiveSkill)(other)).CostCharge);
				goto IL_037d;
			__obf_state_653_7:
				if (((Cfg.Passiveskill.TacticPassiveSkill)(other)).CostCharge != 0)
				{
					goto __obf_state_653_9;
				}
				goto IL_037d;
			__obf_state_653_8:
				if (((Cfg.Passiveskill.TacticPassiveSkill)(other)).ChargeSource != global::Cfg.Passive.EPSkillChargeSource.Character)
				{
					goto __obf_state_653_23;
				}
				goto IL_0168;
			__obf_state_653_24:
				((Cfg.Passiveskill.TacticPassiveSkill)(this)).GraphId = (Cfg.Buff.BuffGraph)(new global::Cfg.Buff.BuffGraph());
				goto IL_042a;
			__obf_state_653_1:
				((RepeatedField<Cfg.Passiveskill.PassiveSkillAttrCheckCondition>)(attrCheckCondition_)).Add((IEnumerable<Cfg.Passiveskill.PassiveSkillAttrCheckCondition>)(other.attrCheckCondition_));
				((RepeatedField<Cfg.Passive.EPSkillTag>)(tags_)).Add((IEnumerable<Cfg.Passive.EPSkillTag>)(other.tags_));
				if (other.graphId_ != null)
				{
					goto __obf_state_653_14;
				}
				goto IL_0268;
			__obf_state_653_0:
				if (((Cfg.Passiveskill.TacticPassiveSkill)(other)).ChargeNumeric != global::Cfg.Numeric.ENumericId.None)
				{
					goto __obf_state_653_5;
				}
				goto IL_0232;
			__obf_state_653_default:
				if (((Cfg.Passiveskill.TacticPassiveSkill)(other)).Id != 0)
				{
					goto __obf_state_653_16;
				}
				goto IL_0312;
			__obf_state_653_3:
				if (((Cfg.Passiveskill.TacticPassiveSkill)(other)).MaxCharge != 0)
				{
					goto __obf_state_653_17;
				}
				goto IL_00d9;
			__obf_state_653_19:
				if (((Cfg.Passiveskill.TacticPassiveSkill)(other)).Level != 0)
				{
					goto __obf_state_653_13;
				}
				goto IL_025d;
			__obf_state_653_18:
				((Cfg.Passiveskill.TacticPassiveSkill)(this)).Priority = (((Cfg.Passiveskill.TacticPassiveSkill)(other)).Priority);
				goto IL_01f1;
			__obf_state_653_12:
				if (((Cfg.Passiveskill.TacticPassiveSkill)(other)).EffectType != global::Cfg.Passive.EPSkillEffectType.Other)
				{
					goto __obf_state_653_21;
				}
				goto IL_00ce;
			__obf_state_653_13:
				((Cfg.Passiveskill.TacticPassiveSkill)(this)).Level = (((Cfg.Passiveskill.TacticPassiveSkill)(other)).Level);
				goto IL_025d;
			__obf_state_653_26:
				if (((Cfg.Passiveskill.TacticPassiveSkill)(other)).Type != global::Cfg.Passive.EPSkillType.Other)
				{
					goto __obf_state_653_25;
				}
				goto IL_01e6;
			__obf_state_653_2:
				if (((Cfg.Passiveskill.TacticPassiveSkill)(other)).ChargePercent)
				{
					goto __obf_state_653_20;
				}
				goto IL_023d;
			__obf_state_653_5:
				((Cfg.Passiveskill.TacticPassiveSkill)(this)).ChargeNumeric = (Cfg.Numeric.ENumericId)((int)((Cfg.Passiveskill.TacticPassiveSkill)(other)).ChargeNumeric);
				goto IL_0232;
			__obf_state_653_14:
				if (graphId_ == null)
				{
					goto __obf_state_653_24;
				}
				goto IL_042a;
			__obf_state_653_21:
				((Cfg.Passiveskill.TacticPassiveSkill)(this)).EffectType = (Cfg.Passive.EPSkillEffectType)((int)((Cfg.Passiveskill.TacticPassiveSkill)(other)).EffectType);
				goto IL_00ce;
			__obf_state_653_15:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0312:
				goto __obf_state_653_19;
			IL_01e6:
				goto __obf_state_653_12;
			IL_00ce:
				goto __obf_state_653_7;
			IL_025d:
				goto __obf_state_653_26;
			IL_01f1:
				goto __obf_state_653_1;
			IL_0232:
				goto __obf_state_653_2;
			IL_042a:
				goto __obf_state_653_10;
			IL_00d9:
				goto __obf_state_653_11;
			IL_03b0:
				goto __obf_state_653_0;
			IL_037d:
				goto __obf_state_653_3;
			IL_0168:
				goto __obf_state_653_22;
			IL_023d:
				goto __obf_state_653_8;
			IL_0268:
				goto __obf_state_653_15;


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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 12:
						num = ((num2 > (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 29 : 7);
						continue;
					case 18:
						((Cfg.Passiveskill.TacticPassiveSkill)(this)).MaxCharge = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 13:
						num = ((num2 != (uint)(112)) ? 3 : 22);
						continue;
					case 36:
						((Cfg.Passiveskill.TacticPassiveSkill)(this)).CostCharge = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 30:
						num = ((num2 > (uint)(136)) ? 21 : 0);
						continue;
					case 9:
						if (num2 != (uint)(24))
						{
							goto IL_0256;
						}
						num = 4;
						continue;
					case 10:
						((Cfg.Passiveskill.TacticPassiveSkill)(this)).GraphId = (Cfg.Buff.BuffGraph)(new global::Cfg.Buff.BuffGraph());
						goto IL_00b2;
					case 7:
						num = ((num2 == (uint)8) ? 16 : 38);
						continue;
					case 34:
						((RepeatedField<Cfg.Passive.EPSkillTag>)(tags_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Passive.EPSkillTag>)(_repeated_tags_codec));
						break;
					case 15:
						((RepeatedField<Cfg.Passiveskill.PassiveSkillAttrCheckCondition>)(attrCheckCondition_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Passiveskill.PassiveSkillAttrCheckCondition>)(_repeated_attrCheckCondition_codec));
						break;
					case 27:
						if (graphId_ == null)
						{
							num = 10;
							continue;
						}
						goto IL_00b2;
					case 21:
						if (num2 != (uint)ExprUtility.Xor((399458781), (399458647)))
						{
							num = 17;
							continue;
						}
						goto IL_0174;
					case 32:
						((Cfg.Passiveskill.TacticPassiveSkill)(this)).EffectType = (Cfg.Passive.EPSkillEffectType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					default:
						num = ((num2 > (uint)(88)) ? 31 : 12);
						continue;
					case 1:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((Cfg.Passiveskill.TacticPassiveSkill)(this)).GraphId));
						break;
					case 37:
						if (num2 != (uint)ExprUtility.Add((-1630708005), (1630708093)))
						{
							goto IL_0256;
						}
						num = 8;
						continue;
					case 22:
						((Cfg.Passiveskill.TacticPassiveSkill)(this)).ChargeSource = (Cfg.Passive.EPSkillChargeSource)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 25:
						((Cfg.Passiveskill.TacticPassiveSkill)(this)).ChargeNumeric = (Cfg.Numeric.ENumericId)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 16:
						((Cfg.Passiveskill.TacticPassiveSkill)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 28;
						continue;
					case 23:
						num = ((num2 == (uint)(537900291 ^ 0x200FB563)) ? 25 : 24);
						continue;
					case 35:
						num = ((num2 <= (uint)104) ? 23 : 13);
						continue;
					case 3:
						if (num2 != (uint)(120))
						{
							goto IL_0256;
						}
						num = 11;
						continue;
					case 8:
						((Cfg.Passiveskill.TacticPassiveSkill)(this)).ChargeType = (Cfg.Passive.EPSkillChargeType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 29:
						num = ((num2 > (uint)72) ? 20 : 33);
						continue;
					case 38:
						num = ((num2 != (uint)16) ? 9 : 2);
						continue;
					case 20:
						num = ((num2 == (uint)80) ? 18 : 37);
						continue;
					case 24:
						if (num2 != (uint)104)
						{
							goto IL_0256;
						}
						num = 14;
						continue;
					case 0:
						num = ((num2 == (uint)(130)) ? 15 : 26);
						continue;
					case 4:
						((Cfg.Passiveskill.TacticPassiveSkill)(this)).Type = (Cfg.Passive.EPSkillType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 31:
						num = ((num2 <= (uint)(120)) ? 35 : 30);
						continue;
					case 33:
						num = ((num2 != (uint)32) ? 6 : 32);
						continue;
					case 19:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((Cfg.Passiveskill.TacticPassiveSkill)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 14:
						((Cfg.Passiveskill.TacticPassiveSkill)(this)).ChargePercent = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 17:
						if (num2 == (uint)(146))
						{
							num = 27;
							continue;
						}
						goto IL_0256;
					case 11:
						((Cfg.Passiveskill.TacticPassiveSkill)(this)).Priority = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 26:
						if (num2 == (uint)(136))
						{
							goto IL_0174;
						}
						goto IL_0256;
					case 6:
						{
							if (num2 != (uint)72)
							{
								goto IL_0256;
							}
							num = 36;
							continue;
						}
						IL_0256:
						num = 19;
						continue;
						IL_0174:
						num = 34;
						continue;
						IL_00b2:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
