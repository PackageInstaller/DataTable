namespace Cfg.Commoneffect
{
	public sealed class CCultivationEffectInfo : IMessage<CCultivationEffectInfo>, IMessage, IEquatable<CCultivationEffectInfo>, IDeepCloneable<CCultivationEffectInfo>, IBufferMessage
	{
		private static readonly MessageParser<CCultivationEffectInfo> _parser = new MessageParser<CCultivationEffectInfo>(() => new CCultivationEffectInfo());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int EffectTypeFieldNumber = 2;

		private EEffectType effectType_;

		public const int StageParamFieldNumber = 3;

		private global::Cfg.Cultivation.EScheduleStageType stageParam_;

		public const int StageTypeFieldNumber = 4;

		private int stageType_;

		public const int ConditionListSrcFieldNumber = 5;

		private static readonly FieldCodec<global::Cfg.Commoncondition.CultivationStatusConditionBase> _repeated_conditionListSrc_codec = FieldCodec.ForMessage(((uint)(42)), (MessageParser<Cfg.Commoncondition.CultivationStatusConditionBase>)(Cfg.Commoncondition.CultivationStatusConditionBase.Parser));

		private readonly RepeatedField<global::Cfg.Commoncondition.CultivationStatusConditionBase> conditionListSrc_;

		public const int ConditionListSelfFieldNumber = 6;

		private static readonly FieldCodec<global::Cfg.Commoncondition.CultivationStatusConditionBase> _repeated_conditionListSelf_codec = FieldCodec.ForMessage(((uint)(50)), (MessageParser<Cfg.Commoncondition.CultivationStatusConditionBase>)(Cfg.Commoncondition.CultivationStatusConditionBase.Parser));

		private readonly RepeatedField<global::Cfg.Commoncondition.CultivationStatusConditionBase> conditionListSelf_;

		public const int ProbabilityFieldNumber = 7;

		private int probability_;

		public const int ObjectTypeFieldNumber = 8;

		private global::Cfg.Cultivation.EObjectType objectType_;

		public const int TargetIPIdFieldNumber = 9;

		private global::Cfg.IpCharacter.IPCharacterEnum targetIPId_;

		public const int ModificationTypeFieldNumber = 10;

		private global::Cfg.Cultivation.EValueModifierType modificationType_;

		public const int ModificationValueFieldNumber = 11;

		private int modificationValue_;

		public const int EffectFieldNumber = 12;

		private CultivationEffectBase effect_;

		[DebuggerNonUserCode]
		public static MessageParser<CCultivationEffectInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[0x7C58273A ^ 2086152043];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.CCultivationEffectInfo.Descriptor;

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
		public EEffectType EffectType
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
		public global::Cfg.Cultivation.EScheduleStageType StageParam
		{
			get
			{
				return stageParam_;
			}
			set
			{
				stageParam_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int StageType
		{
			get
			{
				return stageType_;
			}
			set
			{
				stageType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<global::Cfg.Commoncondition.CultivationStatusConditionBase> ConditionListSrc => conditionListSrc_;

		[DebuggerNonUserCode]
		public RepeatedField<global::Cfg.Commoncondition.CultivationStatusConditionBase> ConditionListSelf => conditionListSelf_;

		[DebuggerNonUserCode]
		public int Probability
		{
			get
			{
				return probability_;
			}
			set
			{
				probability_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Cultivation.EObjectType ObjectType
		{
			get
			{
				return objectType_;
			}
			set
			{
				objectType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.IpCharacter.IPCharacterEnum TargetIPId
		{
			get
			{
				return targetIPId_;
			}
			set
			{
				targetIPId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Cultivation.EValueModifierType ModificationType
		{
			get
			{
				return modificationType_;
			}
			set
			{
				modificationType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ModificationValue
		{
			get
			{
				return modificationValue_;
			}
			set
			{
				modificationValue_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CultivationEffectBase Effect
		{
			get
			{
				return effect_;
			}
			set
			{
				effect_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CCultivationEffectInfo()
		{
			conditionListSrc_ = new RepeatedField<global::Cfg.Commoncondition.CultivationStatusConditionBase>();
			conditionListSelf_ = new RepeatedField<global::Cfg.Commoncondition.CultivationStatusConditionBase>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public CCultivationEffectInfo(CCultivationEffectInfo other)
		{
			int num = 1;
			CCultivationEffectInfo cCultivationEffectInfo3 = default;
			CCultivationEffectInfo cCultivationEffectInfo = default;
			object obj = default;
			while (true)
			{
				CCultivationEffectInfo cCultivationEffectInfo2;
				object obj2;
				switch (num)
				{
				case 2:
					cCultivationEffectInfo2 = cCultivationEffectInfo3;
					obj2 = null;
					goto IL_00fe;
				case 0:
					cCultivationEffectInfo2 = cCultivationEffectInfo3;
					obj2 = ((Cfg.Commoneffect.CultivationEffectBase)(other.effect_)).Clone();
					goto IL_00fe;
				case 3:
					{
						cCultivationEffectInfo.effect_ = (CultivationEffectBase)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00fe:
					obj = obj2;
					cCultivationEffectInfo = cCultivationEffectInfo2;
					num = 3;
					continue;
				}
				this..ctor();
				id_ = other.id_;
				effectType_ = other.effectType_;
				stageParam_ = other.stageParam_;
				stageType_ = other.stageType_;
				conditionListSrc_ = ((RepeatedField<Cfg.Commoncondition.CultivationStatusConditionBase>)(other.conditionListSrc_)).Clone();
				conditionListSelf_ = ((RepeatedField<Cfg.Commoncondition.CultivationStatusConditionBase>)(other.conditionListSelf_)).Clone();
				probability_ = other.probability_;
				objectType_ = other.objectType_;
				targetIPId_ = other.targetIPId_;
				modificationType_ = other.modificationType_;
				modificationValue_ = other.modificationValue_;
				if (other.effect_ == null)
				{
					cCultivationEffectInfo3 = this;
					num = 2;
				}
				else
				{
					cCultivationEffectInfo3 = this;
					num = 0;
				}
			}
		}

		[DebuggerNonUserCode]
		public CCultivationEffectInfo Clone()
		{
			return new CCultivationEffectInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.CCultivationEffectInfo)(this)).Equals((Cfg.Commoneffect.CCultivationEffectInfo)(other as CCultivationEffectInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(CCultivationEffectInfo other)
		{
			int num = ((other != null) ? 24 : 3);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(0) != 0;
				case 14:
					num = ((((Cfg.Commoneffect.CCultivationEffectInfo)(this)).Id == ((Cfg.Commoneffect.CCultivationEffectInfo)(other)).Id) ? 1 : 2);
					break;
				case 21:
					return (byte)(0) != 0;
				case 6:
					num = ((((Cfg.Commoneffect.CCultivationEffectInfo)(this)).TargetIPId == ((Cfg.Commoneffect.CCultivationEffectInfo)(other)).TargetIPId) ? 25 : 5);
					break;
				case 20:
					return (byte)(0) != 0;
				case 27:
					num = ((((Cfg.Commoneffect.CCultivationEffectInfo)(this)).ModificationValue != ((Cfg.Commoneffect.CCultivationEffectInfo)(other)).ModificationValue) ? 16 : 13);
					break;
				case 8:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 11:
					num = ((((Cfg.Commoneffect.CCultivationEffectInfo)(this)).StageType == ((Cfg.Commoneffect.CCultivationEffectInfo)(other)).StageType) ? 12 : 17);
					break;
				case 4:
					return (byte)(0) != 0;
				case 12:
					num = ((!((RepeatedField<Cfg.Commoncondition.CultivationStatusConditionBase>)(conditionListSrc_)).Equals((RepeatedField<Cfg.Commoncondition.CultivationStatusConditionBase>)(other.conditionListSrc_))) ? 21 : 23);
					break;
				case 10:
					return (byte)(0) != 0;
				case 22:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((((Cfg.Commoneffect.CCultivationEffectInfo)(this)).EffectType == ((Cfg.Commoneffect.CCultivationEffectInfo)(other)).EffectType) ? 15 : 7);
					break;
				case 17:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 15:
					num = ((((Cfg.Commoneffect.CCultivationEffectInfo)(this)).StageParam != ((Cfg.Commoneffect.CCultivationEffectInfo)(other)).StageParam) ? 20 : 11);
					break;
				case 13:
					num = ((!object.Equals(((Cfg.Commoneffect.CCultivationEffectInfo)(this)).Effect, ((Cfg.Commoneffect.CCultivationEffectInfo)(other)).Effect)) ? 22 : 18);
					break;
				case 26:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 24:
					num = ((other != this) ? 14 : 8);
					break;
				case 0:
					num = ((((Cfg.Commoneffect.CCultivationEffectInfo)(this)).Probability != ((Cfg.Commoneffect.CCultivationEffectInfo)(other)).Probability) ? 10 : 19);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 25:
					num = ((((Cfg.Commoneffect.CCultivationEffectInfo)(this)).ModificationType != ((Cfg.Commoneffect.CCultivationEffectInfo)(other)).ModificationType) ? 4 : 27);
					break;
				case 19:
					num = ((((Cfg.Commoneffect.CCultivationEffectInfo)(this)).ObjectType == ((Cfg.Commoneffect.CCultivationEffectInfo)(other)).ObjectType) ? 6 : 26);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 23:
					num = (((RepeatedField<Cfg.Commoncondition.CultivationStatusConditionBase>)(conditionListSelf_)).Equals((RepeatedField<Cfg.Commoncondition.CultivationStatusConditionBase>)(other.conditionListSelf_)) ? 0 : 9);
					break;
				case 16:
					return (byte)(0) != 0;
				case 18:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 13;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.CCultivationEffectInfo)(this)).TargetIPId.GetHashCode()));
					goto IL_01cd;
				case 12:
					if (((Cfg.Commoneffect.CCultivationEffectInfo)(this)).StageType != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0133;
				case 16:
					num2 ^= conditionListSrc_.GetHashCode();
					num2 ^= conditionListSelf_.GetHashCode();
					if (((Cfg.Commoneffect.CCultivationEffectInfo)(this)).Probability != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0166;
				case 4:
					num2 ^= ((Cfg.Commoneffect.CCultivationEffectInfo)(this)).Probability.GetHashCode();
					goto IL_0166;
				case 1:
					if (((Cfg.Commoneffect.CCultivationEffectInfo)(this)).ObjectType != global::Cfg.Cultivation.EObjectType.EmptyPlaceholder)
					{
						num = 3;
						continue;
					}
					goto IL_019d;
				case 11:
					num2 ^= ((Cfg.Commoneffect.CCultivationEffectInfo)(this)).EffectType.GetHashCode();
					goto IL_0264;
				case 8:
					num2 ^= ((Cfg.Commoneffect.CCultivationEffectInfo)(this)).ModificationValue.GetHashCode();
					goto IL_0201;
				case 15:
					num2 ^= ((Cfg.Commoneffect.CCultivationEffectInfo)(this)).ModificationType.GetHashCode();
					goto IL_01a9;
				case 5:
					if (((Cfg.Commoneffect.CCultivationEffectInfo)(this)).ModificationValue != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0201;
				case 20:
					if (_unknownFields != null)
					{
						num = 14;
						continue;
					}
					break;
				case 21:
					if (((Cfg.Commoneffect.CCultivationEffectInfo)(this)).StageParam != global::Cfg.Cultivation.EScheduleStageType.EmptyPlaceholder)
					{
						num = 6;
						continue;
					}
					goto IL_02a4;
				case 17:
					if (((Cfg.Commoneffect.CCultivationEffectInfo)(this)).ModificationType != global::Cfg.Cultivation.EValueModifierType.EmptyPlaceholder)
					{
						num = 15;
						continue;
					}
					goto IL_01a9;
				case 2:
					if (((Cfg.Commoneffect.CCultivationEffectInfo)(this)).EffectType != EEffectType.EmptyPlaceholder)
					{
						num = 11;
						continue;
					}
					goto IL_0264;
				case 7:
					if (((Cfg.Commoneffect.CCultivationEffectInfo)(this)).TargetIPId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 9;
						continue;
					}
					goto IL_01cd;
				case 19:
					num2 ^= ((Cfg.Commoneffect.CCultivationEffectInfo)(this)).Id.GetHashCode();
					goto IL_013f;
				case 0:
					if (effect_ != null)
					{
						num = 18;
						continue;
					}
					goto IL_01c1;
				default:
					num2 = 1;
					if (((Cfg.Commoneffect.CCultivationEffectInfo)(this)).Id != 0)
					{
						num = 19;
						continue;
					}
					goto IL_013f;
				case 10:
					num2 ^= ((Cfg.Commoneffect.CCultivationEffectInfo)(this)).StageType.GetHashCode();
					goto IL_0133;
				case 14:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 3:
					num2 ^= ((Cfg.Commoneffect.CCultivationEffectInfo)(this)).ObjectType.GetHashCode();
					goto IL_019d;
				case 6:
					num2 ^= ((Cfg.Commoneffect.CCultivationEffectInfo)(this)).StageParam.GetHashCode();
					goto IL_02a4;
				case 18:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.CCultivationEffectInfo)(this)).Effect.GetHashCode()));
						goto IL_01c1;
					}
					IL_0133:
					num = 16;
					continue;
					IL_019d:
					num = 7;
					continue;
					IL_01c1:
					num = 20;
					continue;
					IL_013f:
					num = 2;
					continue;
					IL_0166:
					num = 1;
					continue;
					IL_02a4:
					num = 12;
					continue;
					IL_01cd:
					num = 17;
					continue;
					IL_01a9:
					num = 5;
					continue;
					IL_0201:
					num = 0;
					continue;
					IL_0264:
					num = 21;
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
						goto __obf_state_1176_default;
			__obf_state_1176_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.CCultivationEffectInfo)(this)).StageType));
				goto IL_0071;
			__obf_state_1176_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoneffect.CCultivationEffectInfo)(this)).EffectType));
				goto IL_0079;
			__obf_state_1176_5:
				if (((Cfg.Commoneffect.CCultivationEffectInfo)(this)).StageParam != global::Cfg.Cultivation.EScheduleStageType.EmptyPlaceholder)
				{
					goto __obf_state_1176_1;
				}
				goto IL_0150;
			__obf_state_1176_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoneffect.CCultivationEffectInfo)(this)).TargetIPId));
				goto IL_02e6;
			__obf_state_1176_17:
				if (_unknownFields != null)
				{
					goto __obf_state_1176_9;
				}
				return;
			__obf_state_1176_0:
				if (((Cfg.Commoneffect.CCultivationEffectInfo)(this)).ModificationValue != 0)
				{
					goto __obf_state_1176_14;
				}
				goto IL_013a;
			__obf_state_1176_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.CCultivationEffectInfo)(this)).Probability));
				goto IL_0307;
			__obf_state_1176_6:
				if (((Cfg.Commoneffect.CCultivationEffectInfo)(this)).EffectType != EEffectType.EmptyPlaceholder)
				{
					goto __obf_state_1176_3;
				}
				goto IL_0079;
			__obf_state_1176_20:
				if (((Cfg.Commoneffect.CCultivationEffectInfo)(this)).StageType != 0)
				{
					goto __obf_state_1176_11;
				}
				goto IL_0071;
			__obf_state_1176_18:
				if (((Cfg.Commoneffect.CCultivationEffectInfo)(this)).ModificationType != global::Cfg.Cultivation.EValueModifierType.EmptyPlaceholder)
				{
					goto __obf_state_1176_15;
				}
				goto IL_00e7;
			__obf_state_1176_13:
				if (((Cfg.Commoneffect.CCultivationEffectInfo)(this)).ObjectType != global::Cfg.Cultivation.EObjectType.EmptyPlaceholder)
				{
					goto __obf_state_1176_4;
				}
				goto IL_0145;
			__obf_state_1176_12:
				if (effect_ != null)
				{
					goto __obf_state_1176_10;
				}
				goto IL_00dc;
			__obf_state_1176_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)98)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoneffect.CCultivationEffectInfo)(this)).Effect));
				goto IL_00dc;
			__obf_state_1176_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoneffect.CCultivationEffectInfo)(this)).ModificationType));
				goto IL_00e7;
			__obf_state_1176_19:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.CCultivationEffectInfo)(this)).Id));
				goto IL_027d;
			__obf_state_1176_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoneffect.CCultivationEffectInfo)(this)).ObjectType));
				goto IL_0145;
			__obf_state_1176_9:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1176_8:
				((RepeatedField<Cfg.Commoncondition.CultivationStatusConditionBase>)(conditionListSrc_)).WriteTo(ref output, (FieldCodec<Cfg.Commoncondition.CultivationStatusConditionBase>)(_repeated_conditionListSrc_codec));
				((RepeatedField<Cfg.Commoncondition.CultivationStatusConditionBase>)(conditionListSelf_)).WriteTo(ref output, (FieldCodec<Cfg.Commoncondition.CultivationStatusConditionBase>)(_repeated_conditionListSelf_codec));
				if (((Cfg.Commoneffect.CCultivationEffectInfo)(this)).Probability != 0)
				{
					goto __obf_state_1176_7;
				}
				goto IL_0307;
			__obf_state_1176_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoneffect.CCultivationEffectInfo)(this)).StageParam));
				goto IL_0150;
			__obf_state_1176_default:
				if (((Cfg.Commoneffect.CCultivationEffectInfo)(this)).Id != 0)
				{
					goto __obf_state_1176_19;
				}
				goto IL_027d;
			__obf_state_1176_21:
				if (((Cfg.Commoneffect.CCultivationEffectInfo)(this)).TargetIPId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_1176_16;
				}
				goto IL_02e6;
			__obf_state_1176_14:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(88))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.CCultivationEffectInfo)(this)).ModificationValue));
					goto IL_013a;
				}
			IL_027d:
				goto __obf_state_1176_6;
			IL_02e6:
				goto __obf_state_1176_18;
			IL_00dc:
				goto __obf_state_1176_17;
			IL_0145:
				goto __obf_state_1176_21;
			IL_0071:
				goto __obf_state_1176_8;
			IL_00e7:
				goto __obf_state_1176_0;
			IL_0150:
				goto __obf_state_1176_20;
			IL_0307:
				goto __obf_state_1176_13;
			IL_0079:
				goto __obf_state_1176_5;
			IL_013a:
				goto __obf_state_1176_12;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoneffect.CCultivationEffectInfo)(this)).TargetIPId))))));
					goto IL_0117;
				case 2:
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Commoncondition.CultivationStatusConditionBase>)(conditionListSrc_)).CalculateSize((FieldCodec<Cfg.Commoncondition.CultivationStatusConditionBase>)(_repeated_conditionListSrc_codec))));
					num2 += ((RepeatedField<Cfg.Commoncondition.CultivationStatusConditionBase>)(conditionListSelf_)).CalculateSize((FieldCodec<Cfg.Commoncondition.CultivationStatusConditionBase>)(_repeated_conditionListSelf_codec));
					if (((Cfg.Commoneffect.CCultivationEffectInfo)(this)).Probability != 0)
					{
						num = 5;
						continue;
					}
					goto IL_02e1;
				case 3:
					if (effect_ != null)
					{
						num = 14;
						continue;
					}
					goto IL_035b;
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoneffect.CCultivationEffectInfo)(this)).StageParam))));
					goto IL_0079;
				case 8:
					if (((Cfg.Commoneffect.CCultivationEffectInfo)(this)).StageParam != global::Cfg.Cultivation.EScheduleStageType.EmptyPlaceholder)
					{
						num = 1;
						continue;
					}
					goto IL_0079;
				case 5:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.CCultivationEffectInfo)(this)).Probability))));
					goto IL_02e1;
				case 18:
					if (((Cfg.Commoneffect.CCultivationEffectInfo)(this)).ModificationValue != 0)
					{
						num = 19;
						continue;
					}
					goto IL_01b9;
				case 21:
					if (((Cfg.Commoneffect.CCultivationEffectInfo)(this)).StageType != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0071;
				case 7:
					if (((Cfg.Commoneffect.CCultivationEffectInfo)(this)).EffectType != EEffectType.EmptyPlaceholder)
					{
						num = 16;
						continue;
					}
					goto IL_01ae;
				case 11:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.CCultivationEffectInfo)(this)).StageType))));
					goto IL_0071;
				case 16:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoneffect.CCultivationEffectInfo)(this)).EffectType));
					goto IL_01ae;
				case 15:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoneffect.CCultivationEffectInfo)(this)).ObjectType))));
					goto IL_033b;
				case 20:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 13:
					if (((Cfg.Commoneffect.CCultivationEffectInfo)(this)).ObjectType != global::Cfg.Cultivation.EObjectType.EmptyPlaceholder)
					{
						num = 15;
						continue;
					}
					goto IL_033b;
				case 10:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoneffect.CCultivationEffectInfo)(this)).ModificationType))));
					goto IL_03cf;
				case 17:
					if (((Cfg.Commoneffect.CCultivationEffectInfo)(this)).TargetIPId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 12;
						continue;
					}
					goto IL_0117;
				case 9:
					if (_unknownFields != null)
					{
						num = 20;
						continue;
					}
					break;
				case 0:
					if (((Cfg.Commoneffect.CCultivationEffectInfo)(this)).ModificationType != global::Cfg.Cultivation.EValueModifierType.EmptyPlaceholder)
					{
						num = 10;
						continue;
					}
					goto IL_03cf;
				case 14:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoneffect.CCultivationEffectInfo)(this)).Effect));
					goto IL_035b;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.CCultivationEffectInfo)(this)).Id));
					goto IL_01e1;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Commoneffect.CCultivationEffectInfo)(this)).Id != 0)
					{
						num = 4;
						continue;
					}
					goto IL_01e1;
				case 19:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.CCultivationEffectInfo)(this)).ModificationValue));
						goto IL_01b9;
					}
					IL_02e1:
					num = 13;
					continue;
					IL_01e1:
					num = 7;
					continue;
					IL_0079:
					num = 21;
					continue;
					IL_03cf:
					num = 18;
					continue;
					IL_033b:
					num = 17;
					continue;
					IL_035b:
					num = 9;
					continue;
					IL_01ae:
					num = 8;
					continue;
					IL_0071:
					num = 2;
					continue;
					IL_0117:
					num = 0;
					continue;
					IL_01b9:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CCultivationEffectInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1177_default;
			__obf_state_1177_20:
				if (((Cfg.Commoneffect.CCultivationEffectInfo)(other)).StageParam != global::Cfg.Cultivation.EScheduleStageType.EmptyPlaceholder)
				{
					goto __obf_state_1177_1;
				}
				goto IL_013c;
			__obf_state_1177_18:
				if (((Cfg.Commoneffect.CCultivationEffectInfo)(other)).ModificationValue != 0)
				{
					goto __obf_state_1177_12;
				}
				goto IL_01a3;
			__obf_state_1177_default:
				if (((Cfg.Commoneffect.CCultivationEffectInfo)(other)).Id != 0)
				{
					goto __obf_state_1177_6;
				}
				goto IL_01df;
			__obf_state_1177_1:
				((Cfg.Commoneffect.CCultivationEffectInfo)(this)).StageParam = (Cfg.Cultivation.EScheduleStageType)((int)((Cfg.Commoneffect.CCultivationEffectInfo)(other)).StageParam);
				goto IL_013c;
			__obf_state_1177_9:
				if (((Cfg.Commoneffect.CCultivationEffectInfo)(other)).TargetIPId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_1177_10;
				}
				goto IL_0257;
			__obf_state_1177_0:
				if (other.effect_ != null)
				{
					goto __obf_state_1177_16;
				}
				goto IL_02d9;
			__obf_state_1177_2:
				((Cfg.Commoneffect.CCultivationEffectInfo)(this)).Probability = (((Cfg.Commoneffect.CCultivationEffectInfo)(other)).Probability);
				goto IL_0382;
			__obf_state_1177_16:
				if (effect_ == null)
				{
					goto __obf_state_1177_5;
				}
				goto IL_02ad;
			__obf_state_1177_8:
				((Cfg.Commoneffect.CCultivationEffectInfo)(this)).StageType = (((Cfg.Commoneffect.CCultivationEffectInfo)(other)).StageType);
				goto IL_02ce;
			__obf_state_1177_7:
				((RepeatedField<Cfg.Commoncondition.CultivationStatusConditionBase>)(conditionListSrc_)).Add((IEnumerable<Cfg.Commoncondition.CultivationStatusConditionBase>)(other.conditionListSrc_));
				((RepeatedField<Cfg.Commoncondition.CultivationStatusConditionBase>)(conditionListSelf_)).Add((IEnumerable<Cfg.Commoncondition.CultivationStatusConditionBase>)(other.conditionListSelf_));
				if (((Cfg.Commoneffect.CCultivationEffectInfo)(other)).Probability != 0)
				{
					goto __obf_state_1177_2;
				}
				goto IL_0382;
			__obf_state_1177_10:
				((Cfg.Commoneffect.CCultivationEffectInfo)(this)).TargetIPId = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Commoneffect.CCultivationEffectInfo)(other)).TargetIPId);
				goto IL_0257;
			__obf_state_1177_11:
				if (((Cfg.Commoneffect.CCultivationEffectInfo)(other)).ObjectType != global::Cfg.Cultivation.EObjectType.EmptyPlaceholder)
				{
					goto __obf_state_1177_4;
				}
				goto IL_01c9;
			__obf_state_1177_6:
				((Cfg.Commoneffect.CCultivationEffectInfo)(this)).Id = (((Cfg.Commoneffect.CCultivationEffectInfo)(other)).Id);
				goto IL_01df;
			__obf_state_1177_22:
				if (((Cfg.Commoneffect.CCultivationEffectInfo)(other)).EffectType != EEffectType.EmptyPlaceholder)
				{
					goto __obf_state_1177_19;
				}
				goto IL_027a;
			__obf_state_1177_3:
				if (((Cfg.Commoneffect.CCultivationEffectInfo)(other)).ModificationType != global::Cfg.Cultivation.EValueModifierType.EmptyPlaceholder)
				{
					goto __obf_state_1177_15;
				}
				goto IL_00e0;
			__obf_state_1177_19:
				((Cfg.Commoneffect.CCultivationEffectInfo)(this)).EffectType = (Cfg.Commoneffect.EEffectType)((int)((Cfg.Commoneffect.CCultivationEffectInfo)(other)).EffectType);
				goto IL_027a;
			__obf_state_1177_5:
				((Cfg.Commoneffect.CCultivationEffectInfo)(this)).Effect = (Cfg.Commoneffect.CultivationEffectBase)(new CultivationEffectBase());
				goto IL_02ad;
			__obf_state_1177_4:
				((Cfg.Commoneffect.CCultivationEffectInfo)(this)).ObjectType = (Cfg.Cultivation.EObjectType)((int)((Cfg.Commoneffect.CCultivationEffectInfo)(other)).ObjectType);
				goto IL_01c9;
			__obf_state_1177_15:
				((Cfg.Commoneffect.CCultivationEffectInfo)(this)).ModificationType = (Cfg.Cultivation.EValueModifierType)((int)((Cfg.Commoneffect.CCultivationEffectInfo)(other)).ModificationType);
				goto IL_00e0;
			__obf_state_1177_21:
				if (((Cfg.Commoneffect.CCultivationEffectInfo)(other)).StageType != 0)
				{
					goto __obf_state_1177_8;
				}
				goto IL_02ce;
			__obf_state_1177_14:
				((Cfg.Commoneffect.CultivationEffectBase)(((Cfg.Commoneffect.CCultivationEffectInfo)(this)).Effect)).MergeFrom((Cfg.Commoneffect.CultivationEffectBase)(((Cfg.Commoneffect.CCultivationEffectInfo)(other)).Effect));
				goto IL_02d9;
			__obf_state_1177_12:
				((Cfg.Commoneffect.CCultivationEffectInfo)(this)).ModificationValue = (((Cfg.Commoneffect.CCultivationEffectInfo)(other)).ModificationValue);
				goto IL_01a3;
			__obf_state_1177_13:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0257:
				goto __obf_state_1177_3;
			IL_00e0:
				goto __obf_state_1177_18;
			IL_027a:
				goto __obf_state_1177_20;
			IL_01c9:
				goto __obf_state_1177_9;
			IL_01df:
				goto __obf_state_1177_22;
			IL_02ce:
				goto __obf_state_1177_7;
			IL_02ad:
				goto __obf_state_1177_14;
			IL_0382:
				goto __obf_state_1177_11;
			IL_013c:
				goto __obf_state_1177_21;
			IL_02d9:
				goto __obf_state_1177_13;
			IL_01a3:
				goto __obf_state_1177_0;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 14:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 11:
						((Cfg.Commoneffect.CCultivationEffectInfo)(this)).EffectType = (Cfg.Commoneffect.EEffectType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 16:
						num = ((num2 == (uint)ExprUtility.Add((-1630708005), (1630708093))) ? 18 : 5);
						continue;
					case 29:
						((Cfg.Commoneffect.CCultivationEffectInfo)(this)).TargetIPId = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 21:
						if (num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341)))
						{
							goto IL_02f3;
						}
						num = 27;
						continue;
					case 17:
						num = ((num2 == (uint)80) ? 4 : 16);
						continue;
					case 3:
						num = ((num2 > (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 26 : 12);
						continue;
					case 30:
						if (num2 == (uint)72)
						{
							num = 29;
							continue;
						}
						goto IL_02f3;
					case 26:
						num = ((num2 != (uint)32) ? 19 : 0);
						continue;
					case 18:
						((Cfg.Commoneffect.CCultivationEffectInfo)(this)).ModificationValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 6;
						continue;
					case 20:
						((Cfg.Commoneffect.CCultivationEffectInfo)(this)).ObjectType = (Cfg.Cultivation.EObjectType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 7:
						((RepeatedField<Cfg.Commoncondition.CultivationStatusConditionBase>)(conditionListSrc_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Commoncondition.CultivationStatusConditionBase>)(_repeated_conditionListSrc_codec));
						break;
					default:
						num = ((num2 <= (uint)(50)) ? 3 : 2);
						continue;
					case 19:
						num = ((num2 == (uint)(42)) ? 7 : 9);
						continue;
					case 0:
						((Cfg.Commoneffect.CCultivationEffectInfo)(this)).StageType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 23:
						((Cfg.Commoneffect.CCultivationEffectInfo)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						num = ((num2 == (uint)56) ? 24 : 15);
						continue;
					case 8:
						((Cfg.Commoneffect.CCultivationEffectInfo)(this)).Effect = (Cfg.Commoneffect.CultivationEffectBase)(new CultivationEffectBase());
						goto IL_038c;
					case 5:
						if (num2 == (uint)98)
						{
							num = 28;
							continue;
						}
						goto IL_02f3;
					case 25:
						((RepeatedField<Cfg.Commoncondition.CultivationStatusConditionBase>)(conditionListSelf_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Commoncondition.CultivationStatusConditionBase>)(_repeated_conditionListSelf_codec));
						break;
					case 9:
						if (num2 != (uint)(50))
						{
							goto IL_02f3;
						}
						num = 25;
						continue;
					case 12:
						num = ((num2 != (uint)8) ? 22 : 23);
						continue;
					case 28:
						if (effect_ == null)
						{
							num = 8;
							continue;
						}
						goto IL_038c;
					case 15:
						num = ((num2 != (uint)64) ? 30 : 20);
						continue;
					case 4:
						((Cfg.Commoneffect.CCultivationEffectInfo)(this)).ModificationType = (Cfg.Cultivation.EValueModifierType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 13:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((Cfg.Commoneffect.CCultivationEffectInfo)(this)).Effect));
						break;
					case 2:
						num = ((num2 > (uint)72) ? 17 : 10);
						continue;
					case 27:
						((Cfg.Commoneffect.CCultivationEffectInfo)(this)).StageParam = (Cfg.Cultivation.EScheduleStageType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 22:
						num = ((num2 == (uint)16) ? 11 : 21);
						continue;
					case 24:
						{
							((Cfg.Commoneffect.CCultivationEffectInfo)(this)).Probability = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_038c:
						num = 13;
						continue;
						IL_02f3:
						num = 14;
						continue;
					}
					break;
				}
			}
		}
	}
}
