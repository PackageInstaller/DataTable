namespace Cfg.Passiveskill
{
	public sealed class ScenePassiveSkill : IMessage<ScenePassiveSkill>, IMessage, IEquatable<ScenePassiveSkill>, IDeepCloneable<ScenePassiveSkill>, IBufferMessage
	{
		private static readonly MessageParser<ScenePassiveSkill> _parser = new MessageParser<ScenePassiveSkill>(() => new ScenePassiveSkill());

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

		private static readonly FieldCodec<global::Cfg.Passive.EPSkillTag> _repeated_tags_codec = FieldCodec.ForEnum(((uint)(136)), (Func<Cfg.Passive.EPSkillTag, int>)((Func<global::Cfg.Passive.EPSkillTag, int>)((global::Cfg.Passive.EPSkillTag x) => (int)x)), (Func<int, Cfg.Passive.EPSkillTag>)((Func<int, global::Cfg.Passive.EPSkillTag>)((int x) => (global::Cfg.Passive.EPSkillTag)x)));

		private readonly RepeatedField<global::Cfg.Passive.EPSkillTag> tags_;

		public const int GraphIdFieldNumber = 18;

		private global::Cfg.Buff.BuffGraph graphId_;

		[DebuggerNonUserCode]
		public static MessageParser<ScenePassiveSkill> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPassiveskillReflection.Descriptor)).MessageTypes[12];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Passiveskill.ScenePassiveSkill.Descriptor;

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
		public ScenePassiveSkill()
		{
			attrCheckCondition_ = new RepeatedField<PassiveSkillAttrCheckCondition>();
			tags_ = new RepeatedField<global::Cfg.Passive.EPSkillTag>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ScenePassiveSkill(ScenePassiveSkill other)
		{
			int num = 2;
			ScenePassiveSkill scenePassiveSkill3 = default;
			ScenePassiveSkill scenePassiveSkill = default;
			object obj = default;
			while (true)
			{
				ScenePassiveSkill scenePassiveSkill2;
				object obj2;
				switch (num)
				{
				case 0:
					scenePassiveSkill2 = scenePassiveSkill3;
					obj2 = null;
					goto IL_011c;
				case 1:
					scenePassiveSkill2 = scenePassiveSkill3;
					obj2 = ((Cfg.Buff.BuffGraph)(other.graphId_)).Clone();
					goto IL_011c;
				case 3:
					{
						scenePassiveSkill.graphId_ = (global::Cfg.Buff.BuffGraph)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_011c:
					obj = obj2;
					scenePassiveSkill = scenePassiveSkill2;
					num = 3;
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
					scenePassiveSkill3 = this;
					num = 0;
				}
				else
				{
					scenePassiveSkill3 = this;
					num = 1;
				}
			}
		}

		[DebuggerNonUserCode]
		public ScenePassiveSkill Clone()
		{
			return new ScenePassiveSkill(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Passiveskill.ScenePassiveSkill)(this)).Equals((Cfg.Passiveskill.ScenePassiveSkill)(other as ScenePassiveSkill));
		}

		[DebuggerNonUserCode]
		public bool Equals(ScenePassiveSkill other)
		{
			int num = ((other == null) ? 20 : 26);
			while (true)
			{
				switch (num)
				{
				case 18:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)(0) != 0;
				case 21:
					num = ((((Cfg.Passiveskill.ScenePassiveSkill)(this)).ChargeNumeric != ((Cfg.Passiveskill.ScenePassiveSkill)(other)).ChargeNumeric) ? 7 : 17);
					break;
				case 31:
					num = ((!object.Equals(((Cfg.Passiveskill.ScenePassiveSkill)(this)).GraphId, ((Cfg.Passiveskill.ScenePassiveSkill)(other)).GraphId)) ? 3 : 16);
					break;
				case 23:
					num = ((((Cfg.Passiveskill.ScenePassiveSkill)(this)).MaxCharge == ((Cfg.Passiveskill.ScenePassiveSkill)(other)).MaxCharge) ? 27 : 11);
					break;
				case 15:
					num = (((RepeatedField<Cfg.Passiveskill.PassiveSkillAttrCheckCondition>)(attrCheckCondition_)).Equals((RepeatedField<Cfg.Passiveskill.PassiveSkillAttrCheckCondition>)(other.attrCheckCondition_)) ? 2 : 30);
					break;
				case 24:
					return (byte)(1) != 0;
				case 28:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)(0) != 0;
				case 27:
					num = ((((Cfg.Passiveskill.ScenePassiveSkill)(this)).ChargeType != ((Cfg.Passiveskill.ScenePassiveSkill)(other)).ChargeType) ? 22 : 21);
					break;
				case 2:
					num = ((!((RepeatedField<Cfg.Passive.EPSkillTag>)(tags_)).Equals((RepeatedField<Cfg.Passive.EPSkillTag>)(other.tags_))) ? 0 : 31);
					break;
				case 6:
					num = ((((Cfg.Passiveskill.ScenePassiveSkill)(this)).CostCharge != ((Cfg.Passiveskill.ScenePassiveSkill)(other)).CostCharge) ? 25 : 23);
					break;
				case 26:
					num = ((other == this) ? 24 : 12);
					break;
				case 29:
					return (byte)(0) != 0;
				case 12:
					num = ((((Cfg.Passiveskill.ScenePassiveSkill)(this)).Id == ((Cfg.Passiveskill.ScenePassiveSkill)(other)).Id) ? 8 : 18);
					break;
				case 1:
					num = ((((Cfg.Passiveskill.ScenePassiveSkill)(this)).Type != ((Cfg.Passiveskill.ScenePassiveSkill)(other)).Type) ? 14 : 10);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 22:
					return (byte)(0) != 0;
				case 14:
					return (byte)(0) != 0;
				case 9:
					num = ((((Cfg.Passiveskill.ScenePassiveSkill)(this)).Priority == ((Cfg.Passiveskill.ScenePassiveSkill)(other)).Priority) ? 15 : 19);
					break;
				case 11:
					return (byte)(0) != 0;
				case 30:
					return (byte)(0) != 0;
				case 10:
					num = ((((Cfg.Passiveskill.ScenePassiveSkill)(this)).EffectType == ((Cfg.Passiveskill.ScenePassiveSkill)(other)).EffectType) ? 6 : 28);
					break;
				case 25:
					return (byte)(0) != 0;
				case 8:
					num = ((((Cfg.Passiveskill.ScenePassiveSkill)(this)).Level == ((Cfg.Passiveskill.ScenePassiveSkill)(other)).Level) ? 1 : 29);
					break;
				case 13:
					num = ((((Cfg.Passiveskill.ScenePassiveSkill)(this)).ChargeSource == ((Cfg.Passiveskill.ScenePassiveSkill)(other)).ChargeSource) ? 9 : 5);
					break;
				case 17:
					num = ((((Cfg.Passiveskill.ScenePassiveSkill)(this)).ChargePercent != ((Cfg.Passiveskill.ScenePassiveSkill)(other)).ChargePercent) ? 4 : 13);
					break;
				case 4:
					return (byte)(0) != 0;
				case 19:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				case 16:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 9;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 ^= ((Cfg.Passiveskill.ScenePassiveSkill)(this)).ChargeNumeric.GetHashCode();
					goto IL_0296;
				case 21:
					if (((Cfg.Passiveskill.ScenePassiveSkill)(this)).EffectType != global::Cfg.Passive.EPSkillEffectType.Other)
					{
						num = 24;
						continue;
					}
					goto IL_0236;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Passiveskill.ScenePassiveSkill)(this)).Id != 0)
					{
						num = 16;
						continue;
					}
					goto IL_0418;
				case 7:
					if (((Cfg.Passiveskill.ScenePassiveSkill)(this)).CostCharge != 0)
					{
						num = 23;
						continue;
					}
					goto IL_00f7;
				case 17:
					num2 = ExprUtility.Xor((num2), (((Cfg.Passiveskill.ScenePassiveSkill)(this)).ChargeSource.GetHashCode()));
					goto IL_0260;
				case 12:
					num2 = ExprUtility.Xor((num2), (((Cfg.Passiveskill.ScenePassiveSkill)(this)).MaxCharge.GetHashCode()));
					goto IL_0242;
				case 14:
					if (((Cfg.Passiveskill.ScenePassiveSkill)(this)).Level != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0115;
				case 0:
					if (((Cfg.Passiveskill.ScenePassiveSkill)(this)).ChargeSource != global::Cfg.Passive.EPSkillChargeSource.Character)
					{
						num = 17;
						continue;
					}
					goto IL_0260;
				case 5:
					if (((Cfg.Passiveskill.ScenePassiveSkill)(this)).MaxCharge != 0)
					{
						num = 12;
						continue;
					}
					goto IL_0242;
				case 6:
					num2 ^= ((Cfg.Passiveskill.ScenePassiveSkill)(this)).Level.GetHashCode();
					goto IL_0115;
				case 24:
					num2 ^= ((Cfg.Passiveskill.ScenePassiveSkill)(this)).EffectType.GetHashCode();
					goto IL_0236;
				case 4:
					if (((Cfg.Passiveskill.ScenePassiveSkill)(this)).ChargeType != global::Cfg.Passive.EPSkillChargeType.None)
					{
						num = 3;
						continue;
					}
					goto IL_02c9;
				case 8:
					num2 = ExprUtility.Xor((num2), (((Cfg.Passiveskill.ScenePassiveSkill)(this)).Type.GetHashCode()));
					goto IL_019a;
				case 16:
					num2 ^= ((Cfg.Passiveskill.ScenePassiveSkill)(this)).Id.GetHashCode();
					goto IL_0418;
				case 15:
					if (((Cfg.Passiveskill.ScenePassiveSkill)(this)).ChargePercent)
					{
						num = 13;
						continue;
					}
					goto IL_0353;
				case 25:
					if (((Cfg.Passiveskill.ScenePassiveSkill)(this)).Type != global::Cfg.Passive.EPSkillType.Other)
					{
						num = 8;
						continue;
					}
					goto IL_019a;
				case 19:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 20:
					num2 ^= attrCheckCondition_.GetHashCode();
					num2 = ExprUtility.Xor((num2), (tags_.GetHashCode()));
					if (graphId_ != null)
					{
						num = 10;
						continue;
					}
					goto IL_0315;
				case 13:
					num2 = ExprUtility.Xor((num2), (((Cfg.Passiveskill.ScenePassiveSkill)(this)).ChargePercent.GetHashCode()));
					goto IL_0353;
				case 10:
					num2 ^= ((Cfg.Passiveskill.ScenePassiveSkill)(this)).GraphId.GetHashCode();
					goto IL_0315;
				case 3:
					num2 ^= ((Cfg.Passiveskill.ScenePassiveSkill)(this)).ChargeType.GetHashCode();
					goto IL_02c9;
				case 23:
					num2 ^= ((Cfg.Passiveskill.ScenePassiveSkill)(this)).CostCharge.GetHashCode();
					goto IL_00f7;
				case 22:
					if (((Cfg.Passiveskill.ScenePassiveSkill)(this)).ChargeNumeric != global::Cfg.Numeric.ENumericId.None)
					{
						num = 2;
						continue;
					}
					goto IL_0296;
				case 18:
					num2 = ExprUtility.Xor((num2), (((Cfg.Passiveskill.ScenePassiveSkill)(this)).Priority.GetHashCode()));
					goto IL_00eb;
				case 1:
					if (((Cfg.Passiveskill.ScenePassiveSkill)(this)).Priority != 0)
					{
						num = 18;
						continue;
					}
					goto IL_00eb;
				case 11:
					{
						if (_unknownFields != null)
						{
							num = 19;
							continue;
						}
						break;
					}
					IL_0260:
					num = 1;
					continue;
					IL_00eb:
					num = 20;
					continue;
					IL_0236:
					num = 7;
					continue;
					IL_0315:
					num = 11;
					continue;
					IL_00f7:
					num = 5;
					continue;
					IL_0353:
					num = 0;
					continue;
					IL_019a:
					num = 21;
					continue;
					IL_02c9:
					num = 22;
					continue;
					IL_0418:
					num = 14;
					continue;
					IL_0296:
					num = 15;
					continue;
					IL_0115:
					num = 25;
					continue;
					IL_0242:
					num = 4;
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
						goto __obf_state_654_default;
			__obf_state_654_21:
				if (((Cfg.Passiveskill.ScenePassiveSkill)(this)).Level != 0)
				{
					goto __obf_state_654_14;
				}
				goto IL_008b;
			__obf_state_654_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((1493720069), (-1493719923)))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Passiveskill.ScenePassiveSkill)(this)).GraphId));
				goto IL_04ba;
			__obf_state_654_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Passiveskill.ScenePassiveSkill)(this)).MaxCharge));
				goto IL_0164;
			__obf_state_654_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Passiveskill.ScenePassiveSkill)(this)).Level));
				goto IL_008b;
			__obf_state_654_19:
				if (((Cfg.Passiveskill.ScenePassiveSkill)(this)).Type != global::Cfg.Passive.EPSkillType.Other)
				{
					goto __obf_state_654_16;
				}
				goto IL_0420;
			__obf_state_654_4:
				if (((Cfg.Passiveskill.ScenePassiveSkill)(this)).ChargeType != global::Cfg.Passive.EPSkillChargeType.None)
				{
					goto __obf_state_654_22;
				}
				goto IL_0274;
			__obf_state_654_0:
				if (((Cfg.Passiveskill.ScenePassiveSkill)(this)).Priority != 0)
				{
					goto __obf_state_654_5;
				}
				goto IL_00db;
			__obf_state_654_22:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(88))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Passiveskill.ScenePassiveSkill)(this)).ChargeType));
				goto IL_0274;
			__obf_state_654_25:
				if (((Cfg.Passiveskill.ScenePassiveSkill)(this)).MaxCharge != 0)
				{
					goto __obf_state_654_11;
				}
				goto IL_0164;
			__obf_state_654_20:
				if (((Cfg.Passiveskill.ScenePassiveSkill)(this)).ChargeNumeric != global::Cfg.Numeric.ENumericId.None)
				{
					goto __obf_state_654_18;
				}
				goto IL_040a;
			__obf_state_654_7:
				if (((Cfg.Passiveskill.ScenePassiveSkill)(this)).ChargePercent)
				{
					goto __obf_state_654_8;
				}
				goto IL_04af;
			__obf_state_654_18:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((537900291), (537900387)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Passiveskill.ScenePassiveSkill)(this)).ChargeNumeric));
				goto IL_040a;
			__obf_state_654_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)104)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Passiveskill.ScenePassiveSkill)(this)).ChargePercent ? ((byte)1) : ((byte)0))) != 0);
				goto IL_04af;
			__obf_state_654_6:
				if (_unknownFields != null)
				{
					goto __obf_state_654_17;
				}
				return;
			__obf_state_654_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Passiveskill.ScenePassiveSkill)(this)).Id));
				goto IL_01af;
			__obf_state_654_default:
				if (((Cfg.Passiveskill.ScenePassiveSkill)(this)).Id != 0)
				{
					goto __obf_state_654_15;
				}
				goto IL_01af;
			__obf_state_654_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Passiveskill.ScenePassiveSkill)(this)).Type));
				goto IL_0420;
			__obf_state_654_17:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_654_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(112))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Passiveskill.ScenePassiveSkill)(this)).ChargeSource));
				goto IL_03e2;
			__obf_state_654_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(120))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Passiveskill.ScenePassiveSkill)(this)).Priority));
				goto IL_00db;
			__obf_state_654_24:
				if (((Cfg.Passiveskill.ScenePassiveSkill)(this)).ChargeSource != global::Cfg.Passive.EPSkillChargeSource.Character)
				{
					goto __obf_state_654_12;
				}
				goto IL_03e2;
			__obf_state_654_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Passiveskill.ScenePassiveSkill)(this)).EffectType));
				goto IL_027f;
			__obf_state_654_2:
				((RepeatedField<Cfg.Passiveskill.PassiveSkillAttrCheckCondition>)(attrCheckCondition_)).WriteTo(ref output, (FieldCodec<Cfg.Passiveskill.PassiveSkillAttrCheckCondition>)(_repeated_attrCheckCondition_codec));
				((RepeatedField<Cfg.Passive.EPSkillTag>)(tags_)).WriteTo(ref output, (FieldCodec<Cfg.Passive.EPSkillTag>)(_repeated_tags_codec));
				if (graphId_ != null)
				{
					goto __obf_state_654_10;
				}
				goto IL_04ba;
			__obf_state_654_13:
				if (((Cfg.Passiveskill.ScenePassiveSkill)(this)).EffectType != global::Cfg.Passive.EPSkillEffectType.Other)
				{
					goto __obf_state_654_1;
				}
				goto IL_027f;
			__obf_state_654_23:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Passiveskill.ScenePassiveSkill)(this)).CostCharge));
				goto IL_048f;
			__obf_state_654_3:
				{
					if (((Cfg.Passiveskill.ScenePassiveSkill)(this)).CostCharge != 0)
					{
						goto __obf_state_654_23;
					}
					goto IL_048f;
				}
			IL_048f:
				goto __obf_state_654_25;
			IL_0274:
				goto __obf_state_654_20;
			IL_027f:
				goto __obf_state_654_3;
			IL_008b:
				goto __obf_state_654_19;
			IL_03e2:
				goto __obf_state_654_0;
			IL_0420:
				goto __obf_state_654_13;
			IL_01af:
				goto __obf_state_654_21;
			IL_04af:
				goto __obf_state_654_24;
			IL_0164:
				goto __obf_state_654_4;
			IL_040a:
				goto __obf_state_654_7;
			IL_04ba:
				goto __obf_state_654_6;
			IL_00db:
				goto __obf_state_654_2;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 19;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					if (((Cfg.Passiveskill.ScenePassiveSkill)(this)).Id != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0251;
				case 6:
					if (((Cfg.Passiveskill.ScenePassiveSkill)(this)).Level != 0)
					{
						num = 18;
						continue;
					}
					goto IL_049f;
				case 12:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Passiveskill.ScenePassiveSkill)(this)).MaxCharge));
					goto IL_010b;
				case 10:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Passiveskill.ScenePassiveSkill)(this)).ChargeNumeric));
					goto IL_03e5;
				case 21:
					if (((Cfg.Passiveskill.ScenePassiveSkill)(this)).Priority != 0)
					{
						num = 16;
						continue;
					}
					goto IL_0489;
				case 11:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 15:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Passiveskill.ScenePassiveSkill)(this)).Type))))));
					goto IL_00c4;
				case 2:
					if (((Cfg.Passiveskill.ScenePassiveSkill)(this)).ChargeNumeric != global::Cfg.Numeric.ENumericId.None)
					{
						num = 10;
						continue;
					}
					goto IL_03e5;
				case 22:
					num2 += 2;
					goto IL_043a;
				case 0:
					if (((Cfg.Passiveskill.ScenePassiveSkill)(this)).ChargeType != global::Cfg.Passive.EPSkillChargeType.None)
					{
						num = 23;
						continue;
					}
					goto IL_03bd;
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Passiveskill.ScenePassiveSkill)(this)).CostCharge))));
					goto IL_025c;
				case 3:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Passiveskill.ScenePassiveSkill)(this)).GraphId))));
					goto IL_01cc;
				case 24:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Passiveskill.ScenePassiveSkill)(this)).ChargeSource))));
					goto IL_017b;
				case 9:
					num2 += ((RepeatedField<Cfg.Passiveskill.PassiveSkillAttrCheckCondition>)(attrCheckCondition_)).CalculateSize((FieldCodec<Cfg.Passiveskill.PassiveSkillAttrCheckCondition>)(_repeated_attrCheckCondition_codec));
					num2 += ((RepeatedField<Cfg.Passive.EPSkillTag>)(tags_)).CalculateSize((FieldCodec<Cfg.Passive.EPSkillTag>)(_repeated_tags_codec));
					if (graphId_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_01cc;
				case 18:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Passiveskill.ScenePassiveSkill)(this)).Level));
					goto IL_049f;
				case 14:
					if (((Cfg.Passiveskill.ScenePassiveSkill)(this)).CostCharge != 0)
					{
						num = 5;
						continue;
					}
					goto IL_025c;
				case 7:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Passiveskill.ScenePassiveSkill)(this)).Id))));
					goto IL_0251;
				case 1:
					if (((Cfg.Passiveskill.ScenePassiveSkill)(this)).Type != global::Cfg.Passive.EPSkillType.Other)
					{
						num = 15;
						continue;
					}
					goto IL_00c4;
				case 13:
					if (((Cfg.Passiveskill.ScenePassiveSkill)(this)).MaxCharge != 0)
					{
						num = 12;
						continue;
					}
					goto IL_010b;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Passiveskill.ScenePassiveSkill)(this)).EffectType));
					goto IL_0246;
				case 16:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Passiveskill.ScenePassiveSkill)(this)).Priority))));
					goto IL_0489;
				case 8:
					if (((Cfg.Passiveskill.ScenePassiveSkill)(this)).EffectType != global::Cfg.Passive.EPSkillEffectType.Other)
					{
						num = 4;
						continue;
					}
					goto IL_0246;
				case 17:
					if (((Cfg.Passiveskill.ScenePassiveSkill)(this)).ChargePercent)
					{
						num = 22;
						continue;
					}
					goto IL_043a;
				case 23:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Passiveskill.ScenePassiveSkill)(this)).ChargeType))));
					goto IL_03bd;
				case 20:
					if (_unknownFields != null)
					{
						num = 11;
						continue;
					}
					break;
				case 25:
					{
						if (((Cfg.Passiveskill.ScenePassiveSkill)(this)).ChargeSource != global::Cfg.Passive.EPSkillChargeSource.Character)
						{
							num = 24;
							continue;
						}
						goto IL_017b;
					}
					IL_0489:
					num = 9;
					continue;
					IL_0246:
					num = 14;
					continue;
					IL_03e5:
					num = 17;
					continue;
					IL_010b:
					num = 0;
					continue;
					IL_017b:
					num = 21;
					continue;
					IL_01cc:
					num = 20;
					continue;
					IL_025c:
					num = 13;
					continue;
					IL_0251:
					num = 6;
					continue;
					IL_03bd:
					num = 2;
					continue;
					IL_043a:
					num = 25;
					continue;
					IL_049f:
					num = 1;
					continue;
					IL_00c4:
					num = 8;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ScenePassiveSkill other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_655_default;
			__obf_state_655_19:
				((Cfg.Passiveskill.ScenePassiveSkill)(this)).Level = (((Cfg.Passiveskill.ScenePassiveSkill)(other)).Level);
				goto IL_03c1;
			__obf_state_655_15:
				((Cfg.Passiveskill.ScenePassiveSkill)(this)).Type = (Cfg.Passive.EPSkillType)((int)((Cfg.Passiveskill.ScenePassiveSkill)(other)).Type);
				goto IL_0162;
			__obf_state_655_13:
				((Cfg.Passiveskill.ScenePassiveSkill)(this)).ChargePercent = ((((Cfg.Passiveskill.ScenePassiveSkill)(other)).ChargePercent ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0396;
			__obf_state_655_21:
				((Cfg.Buff.BuffGraph)(((Cfg.Passiveskill.ScenePassiveSkill)(this)).GraphId)).MergeFrom((Cfg.Buff.BuffGraph)(((Cfg.Passiveskill.ScenePassiveSkill)(other)).GraphId));
				goto IL_033d;
			__obf_state_655_3:
				if (((Cfg.Passiveskill.ScenePassiveSkill)(other)).MaxCharge != 0)
				{
					goto __obf_state_655_2;
				}
				goto IL_02e7;
			__obf_state_655_17:
				if (((Cfg.Passiveskill.ScenePassiveSkill)(other)).CostCharge != 0)
				{
					goto __obf_state_655_4;
				}
				goto IL_031c;
			__obf_state_655_22:
				((Cfg.Passiveskill.ScenePassiveSkill)(this)).ChargeType = (Cfg.Passive.EPSkillChargeType)((int)((Cfg.Passiveskill.ScenePassiveSkill)(other)).ChargeType);
				goto IL_0332;
			__obf_state_655_default:
				if (((Cfg.Passiveskill.ScenePassiveSkill)(other)).Id != 0)
				{
					goto __obf_state_655_10;
				}
				goto IL_0364;
			__obf_state_655_26:
				if (((Cfg.Passiveskill.ScenePassiveSkill)(other)).ChargeSource != global::Cfg.Passive.EPSkillChargeSource.Character)
				{
					goto __obf_state_655_11;
				}
				goto IL_019a;
			__obf_state_655_14:
				((RepeatedField<Cfg.Passiveskill.PassiveSkillAttrCheckCondition>)(attrCheckCondition_)).Add((IEnumerable<Cfg.Passiveskill.PassiveSkillAttrCheckCondition>)(other.attrCheckCondition_));
				((RepeatedField<Cfg.Passive.EPSkillTag>)(tags_)).Add((IEnumerable<Cfg.Passive.EPSkillTag>)(other.tags_));
				if (other.graphId_ != null)
				{
					goto __obf_state_655_12;
				}
				goto IL_033d;
			__obf_state_655_1:
				if (((Cfg.Passiveskill.ScenePassiveSkill)(other)).ChargePercent)
				{
					goto __obf_state_655_13;
				}
				goto IL_0396;
			__obf_state_655_10:
				((Cfg.Passiveskill.ScenePassiveSkill)(this)).Id = (((Cfg.Passiveskill.ScenePassiveSkill)(other)).Id);
				goto IL_0364;
			__obf_state_655_4:
				((Cfg.Passiveskill.ScenePassiveSkill)(this)).CostCharge = (((Cfg.Passiveskill.ScenePassiveSkill)(other)).CostCharge);
				goto IL_031c;
			__obf_state_655_5:
				((Cfg.Passiveskill.ScenePassiveSkill)(this)).EffectType = (Cfg.Passive.EPSkillEffectType)((int)((Cfg.Passiveskill.ScenePassiveSkill)(other)).EffectType);
				goto IL_00cb;
			__obf_state_655_8:
				((Cfg.Passiveskill.ScenePassiveSkill)(this)).Priority = (((Cfg.Passiveskill.ScenePassiveSkill)(other)).Priority);
				goto IL_036f;
			__obf_state_655_2:
				((Cfg.Passiveskill.ScenePassiveSkill)(this)).MaxCharge = (((Cfg.Passiveskill.ScenePassiveSkill)(other)).MaxCharge);
				goto IL_02e7;
			__obf_state_655_6:
				((Cfg.Passiveskill.ScenePassiveSkill)(this)).ChargeNumeric = (Cfg.Numeric.ENumericId)((int)((Cfg.Passiveskill.ScenePassiveSkill)(other)).ChargeNumeric);
				goto IL_00fc;
			__obf_state_655_18:
				if (((Cfg.Passiveskill.ScenePassiveSkill)(other)).Priority != 0)
				{
					goto __obf_state_655_8;
				}
				goto IL_036f;
			__obf_state_655_24:
				if (((Cfg.Passiveskill.ScenePassiveSkill)(other)).ChargeType != global::Cfg.Passive.EPSkillChargeType.None)
				{
					goto __obf_state_655_22;
				}
				goto IL_0332;
			__obf_state_655_11:
				((Cfg.Passiveskill.ScenePassiveSkill)(this)).ChargeSource = (Cfg.Passive.EPSkillChargeSource)((int)((Cfg.Passiveskill.ScenePassiveSkill)(other)).ChargeSource);
				goto IL_019a;
			__obf_state_655_23:
				if (((Cfg.Passiveskill.ScenePassiveSkill)(other)).Level != 0)
				{
					goto __obf_state_655_19;
				}
				goto IL_03c1;
			__obf_state_655_12:
				if (graphId_ == null)
				{
					goto __obf_state_655_9;
				}
				goto IL_0082;
			__obf_state_655_9:
				((Cfg.Passiveskill.ScenePassiveSkill)(this)).GraphId = (Cfg.Buff.BuffGraph)(new global::Cfg.Buff.BuffGraph());
				goto IL_0082;
			__obf_state_655_7:
				if (((Cfg.Passiveskill.ScenePassiveSkill)(other)).EffectType != global::Cfg.Passive.EPSkillEffectType.Other)
				{
					goto __obf_state_655_5;
				}
				goto IL_00cb;
			__obf_state_655_16:
				if (((Cfg.Passiveskill.ScenePassiveSkill)(other)).ChargeNumeric != global::Cfg.Numeric.ENumericId.None)
				{
					goto __obf_state_655_6;
				}
				goto IL_00fc;
			__obf_state_655_25:
				if (((Cfg.Passiveskill.ScenePassiveSkill)(other)).Type != global::Cfg.Passive.EPSkillType.Other)
				{
					goto __obf_state_655_15;
				}
				goto IL_0162;
			__obf_state_655_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_031c:
				goto __obf_state_655_3;
			IL_03c1:
				goto __obf_state_655_25;
			IL_0082:
				goto __obf_state_655_21;
			IL_02e7:
				goto __obf_state_655_24;
			IL_033d:
				goto __obf_state_655_0;
			IL_00fc:
				goto __obf_state_655_1;
			IL_036f:
				goto __obf_state_655_14;
			IL_00cb:
				goto __obf_state_655_17;
			IL_0396:
				goto __obf_state_655_26;
			IL_019a:
				goto __obf_state_655_18;
			IL_0162:
				goto __obf_state_655_7;
			IL_0364:
				goto __obf_state_655_23;
			IL_0332:
				goto __obf_state_655_16;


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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 26:
						((Cfg.Passiveskill.ScenePassiveSkill)(this)).GraphId = (Cfg.Buff.BuffGraph)(new global::Cfg.Buff.BuffGraph());
						goto IL_0479;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 8;
						continue;
					case 20:
						if (num2 != (uint)(24))
						{
							goto IL_01b5;
						}
						num = 36;
						continue;
					case 22:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						num = ((num2 > (uint)ExprUtility.Add((1094467435), (-1094467299))) ? 29 : 12);
						continue;
					case 4:
						((Cfg.Passiveskill.ScenePassiveSkill)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						if (num2 != (uint)(136))
						{
							goto IL_01b5;
						}
						goto IL_05c0;
					case 16:
						((Cfg.Passiveskill.ScenePassiveSkill)(this)).ChargeNumeric = (Cfg.Numeric.ENumericId)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 18:
						((Cfg.Passiveskill.ScenePassiveSkill)(this)).Priority = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 21:
						if (graphId_ == null)
						{
							num = 26;
							continue;
						}
						goto IL_0479;
					case 25:
						if (num2 != (uint)104)
						{
							goto IL_01b5;
						}
						num = 19;
						continue;
					case 12:
						num = ((num2 != (uint)(130)) ? 9 : 24);
						continue;
					case 27:
						num = ((num2 > (uint)104) ? 32 : 3);
						continue;
					default:
						num = ((num2 > (uint)(88)) ? 33 : 1);
						continue;
					case 30:
						if (num2 != (uint)(120))
						{
							goto IL_01b5;
						}
						num = 18;
						continue;
					case 3:
						num = ((num2 != (uint)ExprUtility.Xor((537900291), (537900387))) ? 25 : 16);
						continue;
					case 36:
						((Cfg.Passiveskill.ScenePassiveSkill)(this)).Type = (Cfg.Passive.EPSkillType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 29:
						if (num2 != (uint)ExprUtility.Xor((399458781), (399458647)))
						{
							num = 13;
							continue;
						}
						goto IL_05c0;
					case 33:
						num = ((num2 <= (uint)(120)) ? 27 : 6);
						continue;
					case 2:
						((Cfg.Passiveskill.ScenePassiveSkill)(this)).MaxCharge = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 15:
						((Cfg.Passiveskill.ScenePassiveSkill)(this)).ChargeType = (Cfg.Passive.EPSkillChargeType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 7:
						((Cfg.Passiveskill.ScenePassiveSkill)(this)).ChargeSource = (Cfg.Passive.EPSkillChargeSource)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 32:
						num = ((num2 != (uint)(112)) ? 30 : 7);
						continue;
					case 5:
						((RepeatedField<Cfg.Passive.EPSkillTag>)(tags_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Passive.EPSkillTag>)(_repeated_tags_codec));
						break;
					case 13:
						if (num2 == (uint)ExprUtility.Add((1493720069), (-1493719923)))
						{
							num = 21;
							continue;
						}
						goto IL_01b5;
					case 38:
						num = ((num2 == (uint)16) ? 4 : 20);
						continue;
					case 31:
						num = ((num2 == (uint)32) ? 14 : 35);
						continue;
					case 28:
						((Cfg.Passiveskill.ScenePassiveSkill)(this)).CostCharge = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 23:
						num = ((num2 == (uint)80) ? 2 : 11);
						continue;
					case 10:
						((Cfg.Passiveskill.ScenePassiveSkill)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 34:
						num = ((num2 > (uint)72) ? 23 : 31);
						continue;
					case 1:
						num = ((num2 > (uint)(24)) ? 34 : 17);
						continue;
					case 19:
						((Cfg.Passiveskill.ScenePassiveSkill)(this)).ChargePercent = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 11:
						if (num2 == (uint)(88))
						{
							num = 15;
							continue;
						}
						goto IL_01b5;
					case 14:
						((Cfg.Passiveskill.ScenePassiveSkill)(this)).EffectType = (Cfg.Passive.EPSkillEffectType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 24:
						((RepeatedField<Cfg.Passiveskill.PassiveSkillAttrCheckCondition>)(attrCheckCondition_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Passiveskill.PassiveSkillAttrCheckCondition>)(_repeated_attrCheckCondition_codec));
						break;
					case 37:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((Cfg.Passiveskill.ScenePassiveSkill)(this)).GraphId));
						break;
					case 17:
						num = ((num2 != (uint)8) ? 38 : 10);
						continue;
					case 35:
						{
							if (num2 != (uint)72)
							{
								goto IL_01b5;
							}
							num = 28;
							continue;
						}
						IL_05c0:
						num = 5;
						continue;
						IL_0479:
						num = 37;
						continue;
						IL_01b5:
						num = 22;
						continue;
					}
					break;
				}
			}
		}
	}
}
