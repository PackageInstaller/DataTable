namespace Cfg.Cultivation
{
	public sealed class BubbleStory : IMessage<BubbleStory>, IMessage, IEquatable<BubbleStory>, IDeepCloneable<BubbleStory>, IBufferMessage
	{
		private static readonly MessageParser<BubbleStory> _parser = new MessageParser<BubbleStory>(() => new BubbleStory());

		private UnknownFieldSet _unknownFields;

		public const int RowIDFieldNumber = 1;

		private int rowID_;

		public const int StoryIDFieldNumber = 2;

		private int storyID_;

		public const int ConditionFieldNumber = 3;

		private global::Cfg.Bubbledialogue.Condition condition_;

		public const int ConditionParamFieldNumber = 4;

		private string conditionParam_ = "";

		public const int PriorityFieldNumber = 5;

		private int priority_;

		public const int PositionIDFieldNumber = 6;

		private int positionID_;

		public const int CharacterIDFieldNumber = 7;

		private global::Cfg.IpCharacter.IPCharacterEnum characterID_;

		public const int DescriptionFieldNumber = 8;

		private int description_;

		public const int IconFieldNumber = 9;

		private string icon_ = "";

		public const int EmojiFieldNumber = 10;

		private int emoji_;

		public const int BubbleTypeFieldNumber = 11;

		private EBubbleType bubbleType_;

		public const int ProbabilityFieldNumber = 12;

		private int probability_;

		public const int CntLimitFieldNumber = 13;

		private int cntLimit_;

		public const int TriggerTypeFieldNumber = 14;

		private EBubbleTriggerType triggerType_;

		public const int ConditionListFieldNumber = 15;

		private static readonly FieldCodec<global::Cfg.Commoncondition.CultivationStatusConditionBase> _repeated_conditionList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-2075063251), (2075063373))), (MessageParser<Cfg.Commoncondition.CultivationStatusConditionBase>)(Cfg.Commoncondition.CultivationStatusConditionBase.Parser));

		private readonly RepeatedField<global::Cfg.Commoncondition.CultivationStatusConditionBase> conditionList_ = new RepeatedField<global::Cfg.Commoncondition.CultivationStatusConditionBase>();

		public const int CancelTriggerTypeFieldNumber = 16;

		private EBubbleTriggerType cancelTriggerType_;

		public const int CancelConditionListFieldNumber = 17;

		private static readonly FieldCodec<global::Cfg.Commoncondition.CultivationStatusConditionBase> _repeated_cancelConditionList_codec = FieldCodec.ForMessage(((uint)(0x17CF41DD ^ 399458647)), (MessageParser<Cfg.Commoncondition.CultivationStatusConditionBase>)(Cfg.Commoncondition.CultivationStatusConditionBase.Parser));

		private readonly RepeatedField<global::Cfg.Commoncondition.CultivationStatusConditionBase> cancelConditionList_ = new RepeatedField<global::Cfg.Commoncondition.CultivationStatusConditionBase>();

		[DebuggerNonUserCode]
		public static MessageParser<BubbleStory> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.BubbleStory.Descriptor;

		[DebuggerNonUserCode]
		public int RowID
		{
			get
			{
				return rowID_;
			}
			set
			{
				rowID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int StoryID
		{
			get
			{
				return storyID_;
			}
			set
			{
				storyID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Bubbledialogue.Condition Condition
		{
			get
			{
				return condition_;
			}
			set
			{
				condition_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string ConditionParam
		{
			get
			{
				return conditionParam_;
			}
			set
			{
				conditionParam_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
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
		public int PositionID
		{
			get
			{
				return positionID_;
			}
			set
			{
				positionID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.IpCharacter.IPCharacterEnum CharacterID
		{
			get
			{
				return characterID_;
			}
			set
			{
				characterID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Description
		{
			get
			{
				return description_;
			}
			set
			{
				description_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string Icon
		{
			get
			{
				return icon_;
			}
			set
			{
				icon_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int Emoji
		{
			get
			{
				return emoji_;
			}
			set
			{
				emoji_ = value;
			}
		}

		[DebuggerNonUserCode]
		public EBubbleType BubbleType
		{
			get
			{
				return bubbleType_;
			}
			set
			{
				bubbleType_ = value;
			}
		}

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
		public int CntLimit
		{
			get
			{
				return cntLimit_;
			}
			set
			{
				cntLimit_ = value;
			}
		}

		[DebuggerNonUserCode]
		public EBubbleTriggerType TriggerType
		{
			get
			{
				return triggerType_;
			}
			set
			{
				triggerType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<global::Cfg.Commoncondition.CultivationStatusConditionBase> ConditionList => conditionList_;

		[DebuggerNonUserCode]
		public EBubbleTriggerType CancelTriggerType
		{
			get
			{
				return cancelTriggerType_;
			}
			set
			{
				cancelTriggerType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<global::Cfg.Commoncondition.CultivationStatusConditionBase> CancelConditionList => cancelConditionList_;

		[DebuggerNonUserCode]
		public BubbleStory()
		{
		}

		[DebuggerNonUserCode]
		public BubbleStory(BubbleStory other)
			: this()
		{
			rowID_ = other.rowID_;
			storyID_ = other.storyID_;
			condition_ = other.condition_;
			conditionParam_ = other.conditionParam_;
			priority_ = other.priority_;
			positionID_ = other.positionID_;
			characterID_ = other.characterID_;
			description_ = other.description_;
			icon_ = other.icon_;
			emoji_ = other.emoji_;
			bubbleType_ = other.bubbleType_;
			probability_ = other.probability_;
			cntLimit_ = other.cntLimit_;
			triggerType_ = other.triggerType_;
			conditionList_ = ((RepeatedField<Cfg.Commoncondition.CultivationStatusConditionBase>)(other.conditionList_)).Clone();
			cancelTriggerType_ = other.cancelTriggerType_;
			cancelConditionList_ = ((RepeatedField<Cfg.Commoncondition.CultivationStatusConditionBase>)(other.cancelConditionList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public BubbleStory Clone()
		{
			return new BubbleStory(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.BubbleStory)(this)).Equals((Cfg.Cultivation.BubbleStory)(other as BubbleStory));
		}

		[DebuggerNonUserCode]
		public bool Equals(BubbleStory other)
		{
			int num = ((other == null) ? 33 : 30);
			while (true)
			{
				switch (num)
				{
				case 18:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 27:
					return (byte)(0) != 0;
				case 20:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 31:
					num = (((RepeatedField<Cfg.Commoncondition.CultivationStatusConditionBase>)(cancelConditionList_)).Equals((RepeatedField<Cfg.Commoncondition.CultivationStatusConditionBase>)(other.cancelConditionList_)) ? 10 : 2);
					break;
				case 13:
					return (byte)(0) != 0;
				case 32:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 19:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 25:
					num = ((((Cfg.Cultivation.BubbleStory)(this)).TriggerType == ((Cfg.Cultivation.BubbleStory)(other)).TriggerType) ? 17 : 13);
					break;
				case 29:
					return (byte)(0) != 0;
				case 36:
					return (byte)(1) != 0;
				case 24:
					num = ((((Cfg.Cultivation.BubbleStory)(this)).RowID != ((Cfg.Cultivation.BubbleStory)(other)).RowID) ? 19 : 5);
					break;
				case 26:
					num = ((((Cfg.Cultivation.BubbleStory)(this)).Probability == ((Cfg.Cultivation.BubbleStory)(other)).Probability) ? 16 : 35);
					break;
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(0) != 0;
				case 35:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((((Cfg.Cultivation.BubbleStory)(this)).StoryID != ((Cfg.Cultivation.BubbleStory)(other)).StoryID) ? 15 : 21);
					break;
				case 16:
					num = ((((Cfg.Cultivation.BubbleStory)(this)).CntLimit != ((Cfg.Cultivation.BubbleStory)(other)).CntLimit) ? 37 : 25);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					return (byte)(0) != 0;
				case 37:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((((Cfg.Cultivation.BubbleStory)(this)).Description == ((Cfg.Cultivation.BubbleStory)(other)).Description) ? 9 : 4);
					break;
				case 12:
					num = ((((Cfg.Cultivation.BubbleStory)(this)).CharacterID == ((Cfg.Cultivation.BubbleStory)(other)).CharacterID) ? 0 : 27);
					break;
				case 21:
					num = ((((Cfg.Cultivation.BubbleStory)(this)).Condition != ((Cfg.Cultivation.BubbleStory)(other)).Condition) ? 32 : 1);
					break;
				case 3:
					num = ((((Cfg.Cultivation.BubbleStory)(this)).Emoji == ((Cfg.Cultivation.BubbleStory)(other)).Emoji) ? 23 : 18);
					break;
				case 17:
					num = ((!((RepeatedField<Cfg.Commoncondition.CultivationStatusConditionBase>)(conditionList_)).Equals((RepeatedField<Cfg.Commoncondition.CultivationStatusConditionBase>)(other.conditionList_))) ? 20 : 34);
					break;
				case 34:
					num = ((((Cfg.Cultivation.BubbleStory)(this)).CancelTriggerType != ((Cfg.Cultivation.BubbleStory)(other)).CancelTriggerType) ? 22 : 31);
					break;
				case 14:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 15:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 30:
					num = ((other != this) ? 24 : 36);
					break;
				case 6:
					num = ((((Cfg.Cultivation.BubbleStory)(this)).PositionID == ((Cfg.Cultivation.BubbleStory)(other)).PositionID) ? 12 : 29);
					break;
				case 9:
					num = ((!(((Cfg.Cultivation.BubbleStory)(this)).Icon != ((Cfg.Cultivation.BubbleStory)(other)).Icon)) ? 3 : 7);
					break;
				case 23:
					num = ((((Cfg.Cultivation.BubbleStory)(this)).BubbleType != ((Cfg.Cultivation.BubbleStory)(other)).BubbleType) ? 8 : 26);
					break;
				case 28:
					num = ((((Cfg.Cultivation.BubbleStory)(this)).Priority != ((Cfg.Cultivation.BubbleStory)(other)).Priority) ? 11 : 6);
					break;
				case 1:
					num = ((!(((Cfg.Cultivation.BubbleStory)(this)).ConditionParam != ((Cfg.Cultivation.BubbleStory)(other)).ConditionParam)) ? 28 : 14);
					break;
				case 22:
					return (byte)(0) != 0;
				case 10:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 24;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 ^= ((Cfg.Cultivation.BubbleStory)(this)).CharacterID.GetHashCode();
					goto IL_0117;
				case 1:
					if (((Cfg.Cultivation.BubbleStory)(this)).Probability != 0)
					{
						num = 23;
						continue;
					}
					goto IL_035a;
				case 7:
					num2 ^= ((Cfg.Cultivation.BubbleStory)(this)).PositionID.GetHashCode();
					goto IL_0372;
				case 18:
					if (((Cfg.Cultivation.BubbleStory)(this)).Priority != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0342;
				case 30:
					num2 ^= cancelConditionList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 26:
					if (((Cfg.Cultivation.BubbleStory)(this)).Condition != global::Cfg.Bubbledialogue.Condition.None)
					{
						num = 20;
						continue;
					}
					goto IL_04a5;
				case 11:
					num2 ^= ((Cfg.Cultivation.BubbleStory)(this)).CancelTriggerType.GetHashCode();
					goto IL_0466;
				case 14:
					num2 ^= ((Cfg.Cultivation.BubbleStory)(this)).Description.GetHashCode();
					goto IL_00c3;
				case 9:
					num2 ^= ((Cfg.Cultivation.BubbleStory)(this)).BubbleType.GetHashCode();
					goto IL_015f;
				case 31:
					num2 ^= ((Cfg.Cultivation.BubbleStory)(this)).ConditionParam.GetHashCode();
					goto IL_00cf;
				default:
					num2 = 1;
					if (((Cfg.Cultivation.BubbleStory)(this)).RowID != 0)
					{
						num = 27;
						continue;
					}
					goto IL_0257;
				case 12:
					if (((Cfg.Cultivation.BubbleStory)(this)).Description != 0)
					{
						num = 14;
						continue;
					}
					goto IL_00c3;
				case 13:
					if (((Cfg.Cultivation.BubbleStory)(this)).StoryID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0153;
				case 6:
					if (((Cfg.Cultivation.BubbleStory)(this)).TriggerType != EBubbleTriggerType.None)
					{
						num = 28;
						continue;
					}
					goto IL_0501;
				case 4:
					num2 ^= conditionList_.GetHashCode();
					if (((Cfg.Cultivation.BubbleStory)(this)).CancelTriggerType != EBubbleTriggerType.None)
					{
						num = 11;
						continue;
					}
					goto IL_0466;
				case 17:
					if (((Cfg.Cultivation.BubbleStory)(this)).Emoji != 0)
					{
						num = 21;
						continue;
					}
					goto IL_0093;
				case 23:
					num2 ^= ((Cfg.Cultivation.BubbleStory)(this)).Probability.GetHashCode();
					goto IL_035a;
				case 15:
					if (((Cfg.Cultivation.BubbleStory)(this)).ConditionParam.Length != 0)
					{
						num = 31;
						continue;
					}
					goto IL_00cf;
				case 3:
					if (((Cfg.Cultivation.BubbleStory)(this)).BubbleType != EBubbleType.Normal)
					{
						num = 9;
						continue;
					}
					goto IL_015f;
				case 25:
					if (((Cfg.Cultivation.BubbleStory)(this)).PositionID != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0372;
				case 22:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.BubbleStory)(this)).CntLimit.GetHashCode()));
					goto IL_00ab;
				case 29:
					if (((Cfg.Cultivation.BubbleStory)(this)).CharacterID != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 2;
						continue;
					}
					goto IL_0117;
				case 5:
					num2 ^= ((Cfg.Cultivation.BubbleStory)(this)).StoryID.GetHashCode();
					goto IL_0153;
				case 28:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.BubbleStory)(this)).TriggerType.GetHashCode()));
					goto IL_0501;
				case 19:
					if (((Cfg.Cultivation.BubbleStory)(this)).CntLimit != 0)
					{
						num = 22;
						continue;
					}
					goto IL_00ab;
				case 8:
					num2 ^= ((Cfg.Cultivation.BubbleStory)(this)).Priority.GetHashCode();
					goto IL_0342;
				case 21:
					num2 ^= ((Cfg.Cultivation.BubbleStory)(this)).Emoji.GetHashCode();
					goto IL_0093;
				case 27:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.BubbleStory)(this)).RowID.GetHashCode()));
					goto IL_0257;
				case 16:
					num2 ^= ((Cfg.Cultivation.BubbleStory)(this)).Icon.GetHashCode();
					goto IL_053e;
				case 10:
					if (((Cfg.Cultivation.BubbleStory)(this)).Icon.Length != 0)
					{
						num = 16;
						continue;
					}
					goto IL_053e;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 20:
					{
						num2 ^= ((Cfg.Cultivation.BubbleStory)(this)).Condition.GetHashCode();
						goto IL_04a5;
					}
					IL_0466:
					num = 30;
					continue;
					IL_053e:
					num = 17;
					continue;
					IL_0117:
					num = 12;
					continue;
					IL_00ab:
					num = 6;
					continue;
					IL_04a5:
					num = 15;
					continue;
					IL_035a:
					num = 19;
					continue;
					IL_0093:
					num = 3;
					continue;
					IL_0342:
					num = 25;
					continue;
					IL_0501:
					num = 4;
					continue;
					IL_0153:
					num = 26;
					continue;
					IL_0372:
					num = 29;
					continue;
					IL_0257:
					num = 13;
					continue;
					IL_00cf:
					num = 18;
					continue;
					IL_015f:
					num = 1;
					continue;
					IL_00c3:
					num = 10;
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
						goto __obf_state_907_default;
			__obf_state_907_1:
				if (((Cfg.Cultivation.BubbleStory)(this)).Description != 0)
				{
					goto __obf_state_907_11;
				}
				goto IL_046d;
			__obf_state_907_22:
				if (((Cfg.Cultivation.BubbleStory)(this)).Priority != 0)
				{
					goto __obf_state_907_27;
				}
				goto IL_0637;
			__obf_state_907_13:
				((RepeatedField<Cfg.Commoncondition.CultivationStatusConditionBase>)(conditionList_)).WriteTo(ref output, (FieldCodec<Cfg.Commoncondition.CultivationStatusConditionBase>)(_repeated_conditionList_codec));
				if (((Cfg.Cultivation.BubbleStory)(this)).CancelTriggerType != EBubbleTriggerType.None)
				{
					goto __obf_state_907_14;
				}
				goto IL_036b;
			__obf_state_907_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(0x21E7AF9D ^ 568831959))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Cultivation.BubbleStory)(this)).Icon));
				goto IL_01dd;
			__obf_state_907_23:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_907_30:
				if (((Cfg.Cultivation.BubbleStory)(this)).CntLimit != 0)
				{
					goto __obf_state_907_2;
				}
				goto IL_031d;
			__obf_state_907_20:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.BubbleStory)(this)).RowID));
				goto IL_0158;
			__obf_state_907_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.BubbleStory)(this)).PositionID));
				goto IL_029c;
			__obf_state_907_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Cultivation.BubbleStory)(this)).ConditionParam));
				goto IL_01d2;
			__obf_state_907_15:
				if (((Cfg.Cultivation.BubbleStory)(this)).ConditionParam.Length != 0)
				{
					goto __obf_state_907_12;
				}
				goto IL_01d2;
			__obf_state_907_17:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.BubbleStory)(this)).Emoji));
				goto IL_023c;
			__obf_state_907_5:
				if (((Cfg.Cultivation.BubbleStory)(this)).BubbleType != EBubbleType.Normal)
				{
					goto __obf_state_907_8;
				}
				goto IL_03e2;
			__obf_state_907_24:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Cultivation.BubbleStory)(this)).CharacterID));
				goto IL_03a1;
			__obf_state_907_18:
				if (((Cfg.Cultivation.BubbleStory)(this)).Emoji != 0)
				{
					goto __obf_state_907_17;
				}
				goto IL_023c;
			__obf_state_907_31:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(537900291 ^ 0x200FB563))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.BubbleStory)(this)).Probability));
				goto IL_0478;
			__obf_state_907_28:
				if (((Cfg.Cultivation.BubbleStory)(this)).PositionID != 0)
				{
					goto __obf_state_907_10;
				}
				goto IL_029c;
			__obf_state_907_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.BubbleStory)(this)).Description));
				goto IL_046d;
			__obf_state_907_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)104)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.BubbleStory)(this)).CntLimit));
				goto IL_031d;
			__obf_state_907_21:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(112))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Cultivation.BubbleStory)(this)).TriggerType));
				goto IL_0495;
			__obf_state_907_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(128))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Cultivation.BubbleStory)(this)).CancelTriggerType));
				goto IL_036b;
			__obf_state_907_9:
				if (((Cfg.Cultivation.BubbleStory)(this)).TriggerType != EBubbleTriggerType.None)
				{
					goto __obf_state_907_21;
				}
				goto IL_0495;
			__obf_state_907_26:
				if (((Cfg.Cultivation.BubbleStory)(this)).StoryID != 0)
				{
					goto __obf_state_907_3;
				}
				goto IL_01c7;
			__obf_state_907_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Cultivation.BubbleStory)(this)).Condition));
				goto IL_041b;
			__obf_state_907_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.BubbleStory)(this)).StoryID));
				goto IL_01c7;
			__obf_state_907_29:
				if (((Cfg.Cultivation.BubbleStory)(this)).Condition != global::Cfg.Bubbledialogue.Condition.None)
				{
					goto __obf_state_907_0;
				}
				goto IL_041b;
			__obf_state_907_7:
				((RepeatedField<Cfg.Commoncondition.CultivationStatusConditionBase>)(cancelConditionList_)).WriteTo(ref output, (FieldCodec<Cfg.Commoncondition.CultivationStatusConditionBase>)(_repeated_cancelConditionList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_907_23;
				}
				return;
			__obf_state_907_16:
				if (((Cfg.Cultivation.BubbleStory)(this)).CharacterID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_907_24;
				}
				goto IL_03a1;
			__obf_state_907_27:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.BubbleStory)(this)).Priority));
				goto IL_0637;
			__obf_state_907_default:
				if (((Cfg.Cultivation.BubbleStory)(this)).RowID != 0)
				{
					goto __obf_state_907_20;
				}
				goto IL_0158;
			__obf_state_907_25:
				if (((Cfg.Cultivation.BubbleStory)(this)).Icon.Length != 0)
				{
					goto __obf_state_907_4;
				}
				goto IL_01dd;
			__obf_state_907_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(88))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Cultivation.BubbleStory)(this)).BubbleType));
				goto IL_03e2;
			__obf_state_907_6:
				{
					if (((Cfg.Cultivation.BubbleStory)(this)).Probability != 0)
					{
						goto __obf_state_907_31;
					}
					goto IL_0478;
				}
			IL_0158:
				goto __obf_state_907_26;
			IL_0637:
				goto __obf_state_907_28;
			IL_031d:
				goto __obf_state_907_9;
			IL_041b:
				goto __obf_state_907_15;
			IL_01dd:
				goto __obf_state_907_18;
			IL_01c7:
				goto __obf_state_907_29;
			IL_0495:
				goto __obf_state_907_13;
			IL_0478:
				goto __obf_state_907_30;
			IL_036b:
				goto __obf_state_907_7;
			IL_03a1:
				goto __obf_state_907_1;
			IL_03e2:
				goto __obf_state_907_6;
			IL_023c:
				goto __obf_state_907_5;
			IL_046d:
				goto __obf_state_907_25;
			IL_01d2:
				goto __obf_state_907_22;
			IL_029c:
				goto __obf_state_907_16;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 17:
					if (((Cfg.Cultivation.BubbleStory)(this)).StoryID != 0)
					{
						num = 31;
						continue;
					}
					goto IL_00a7;
				case 13:
					if (((Cfg.Cultivation.BubbleStory)(this)).Description != 0)
					{
						num = 20;
						continue;
					}
					goto IL_0462;
				case 8:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.BubbleStory)(this)).CntLimit))));
					goto IL_028d;
				case 27:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Cultivation.BubbleStory)(this)).CharacterID));
					goto IL_048e;
				case 1:
					num2 += 2 + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Cultivation.BubbleStory)(this)).CancelTriggerType));
					goto IL_041a;
				case 11:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Cultivation.BubbleStory)(this)).TriggerType))));
					goto IL_0566;
				case 15:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Cultivation.BubbleStory)(this)).Icon));
					goto IL_0298;
				case 0:
					if (((Cfg.Cultivation.BubbleStory)(this)).ConditionParam.Length != 0)
					{
						num = 30;
						continue;
					}
					goto IL_02e0;
				case 18:
					if (((Cfg.Cultivation.BubbleStory)(this)).Emoji != 0)
					{
						num = 23;
						continue;
					}
					goto IL_02a3;
				case 22:
					if (((Cfg.Cultivation.BubbleStory)(this)).Condition != global::Cfg.Bubbledialogue.Condition.None)
					{
						num = 21;
						continue;
					}
					goto IL_0457;
				case 7:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.BubbleStory)(this)).PositionID))));
					goto IL_062c;
				case 2:
					if (((Cfg.Cultivation.BubbleStory)(this)).Probability != 0)
					{
						num = 26;
						continue;
					}
					goto IL_02f6;
				case 20:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.BubbleStory)(this)).Description));
					goto IL_0462;
				case 25:
					if (((Cfg.Cultivation.BubbleStory)(this)).CntLimit != 0)
					{
						num = 8;
						continue;
					}
					goto IL_028d;
				case 19:
					if (((Cfg.Cultivation.BubbleStory)(this)).Icon.Length != 0)
					{
						num = 15;
						continue;
					}
					goto IL_0298;
				case 14:
					if (((Cfg.Cultivation.BubbleStory)(this)).PositionID != 0)
					{
						num = 7;
						continue;
					}
					goto IL_062c;
				case 24:
					num2 += ((RepeatedField<Cfg.Commoncondition.CultivationStatusConditionBase>)(cancelConditionList_)).CalculateSize((FieldCodec<Cfg.Commoncondition.CultivationStatusConditionBase>)(_repeated_cancelConditionList_codec));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 6:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Cultivation.BubbleStory)(this)).BubbleType))));
					goto IL_0091;
				case 26:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.BubbleStory)(this)).Probability));
					goto IL_02f6;
				case 28:
					if (((Cfg.Cultivation.BubbleStory)(this)).BubbleType != EBubbleType.Normal)
					{
						num = 6;
						continue;
					}
					goto IL_0091;
				case 30:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Cultivation.BubbleStory)(this)).ConditionParam))));
					goto IL_02e0;
				default:
					num2 = 0;
					if (((Cfg.Cultivation.BubbleStory)(this)).RowID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00d5;
				case 21:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Cultivation.BubbleStory)(this)).Condition));
					goto IL_0457;
				case 23:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.BubbleStory)(this)).Emoji));
					goto IL_02a3;
				case 16:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.BubbleStory)(this)).Priority));
					goto IL_032d;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.BubbleStory)(this)).RowID));
					goto IL_00d5;
				case 29:
					if (((Cfg.Cultivation.BubbleStory)(this)).TriggerType != EBubbleTriggerType.None)
					{
						num = 11;
						continue;
					}
					goto IL_0566;
				case 10:
					num2 += ((RepeatedField<Cfg.Commoncondition.CultivationStatusConditionBase>)(conditionList_)).CalculateSize((FieldCodec<Cfg.Commoncondition.CultivationStatusConditionBase>)(_repeated_conditionList_codec));
					if (((Cfg.Cultivation.BubbleStory)(this)).CancelTriggerType != EBubbleTriggerType.None)
					{
						num = 1;
						continue;
					}
					goto IL_041a;
				case 12:
					if (((Cfg.Cultivation.BubbleStory)(this)).CharacterID != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 27;
						continue;
					}
					goto IL_048e;
				case 9:
					if (((Cfg.Cultivation.BubbleStory)(this)).Priority != 0)
					{
						num = 16;
						continue;
					}
					goto IL_032d;
				case 31:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.BubbleStory)(this)).StoryID));
						goto IL_00a7;
					}
					IL_0298:
					num = 18;
					continue;
					IL_0566:
					num = 10;
					continue;
					IL_032d:
					num = 14;
					continue;
					IL_041a:
					num = 24;
					continue;
					IL_00d5:
					num = 17;
					continue;
					IL_0091:
					num = 2;
					continue;
					IL_048e:
					num = 13;
					continue;
					IL_028d:
					num = 29;
					continue;
					IL_00a7:
					num = 22;
					continue;
					IL_02f6:
					num = 25;
					continue;
					IL_062c:
					num = 12;
					continue;
					IL_0462:
					num = 19;
					continue;
					IL_0457:
					num = 0;
					continue;
					IL_02a3:
					num = 28;
					continue;
					IL_02e0:
					num = 9;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(BubbleStory other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_908_default;
			__obf_state_908_13:
				((Cfg.Cultivation.BubbleStory)(this)).RowID = (((Cfg.Cultivation.BubbleStory)(other)).RowID);
				goto IL_0366;
			__obf_state_908_17:
				if (((Cfg.Cultivation.BubbleStory)(other)).TriggerType != EBubbleTriggerType.None)
				{
					goto __obf_state_908_14;
				}
				goto IL_02a4;
			__obf_state_908_11:
				if (((Cfg.Cultivation.BubbleStory)(other)).CharacterID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_908_15;
				}
				goto IL_0186;
			__obf_state_908_27:
				((Cfg.Cultivation.BubbleStory)(this)).BubbleType = (Cfg.Cultivation.EBubbleType)((int)((Cfg.Cultivation.BubbleStory)(other)).BubbleType);
				goto IL_0371;
			__obf_state_908_8:
				((RepeatedField<Cfg.Commoncondition.CultivationStatusConditionBase>)(conditionList_)).Add((IEnumerable<Cfg.Commoncondition.CultivationStatusConditionBase>)(other.conditionList_));
				if (((Cfg.Cultivation.BubbleStory)(other)).CancelTriggerType != EBubbleTriggerType.None)
				{
					goto __obf_state_908_2;
				}
				goto IL_0148;
			__obf_state_908_15:
				((Cfg.Cultivation.BubbleStory)(this)).CharacterID = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Cultivation.BubbleStory)(other)).CharacterID);
				goto IL_0186;
			__obf_state_908_24:
				((Cfg.Cultivation.BubbleStory)(this)).Description = (((Cfg.Cultivation.BubbleStory)(other)).Description);
				goto IL_01dc;
			__obf_state_908_26:
				((Cfg.Cultivation.BubbleStory)(this)).StoryID = (((Cfg.Cultivation.BubbleStory)(other)).StoryID);
				goto IL_0452;
			__obf_state_908_4:
				if (((Cfg.Cultivation.BubbleStory)(other)).StoryID != 0)
				{
					goto __obf_state_908_26;
				}
				goto IL_0452;
			__obf_state_908_10:
				if (((Cfg.Cultivation.BubbleStory)(other)).PositionID != 0)
				{
					goto __obf_state_908_30;
				}
				goto IL_03dc;
			__obf_state_908_14:
				((Cfg.Cultivation.BubbleStory)(this)).TriggerType = (Cfg.Cultivation.EBubbleTriggerType)((int)((Cfg.Cultivation.BubbleStory)(other)).TriggerType);
				goto IL_02a4;
			__obf_state_908_5:
				((Cfg.Cultivation.BubbleStory)(this)).Priority = (((Cfg.Cultivation.BubbleStory)(other)).Priority);
				goto IL_02da;
			__obf_state_908_29:
				if (((Cfg.Cultivation.BubbleStory)(other)).Icon.Length != 0)
				{
					goto __obf_state_908_18;
				}
				goto IL_0191;
			__obf_state_908_9:
				((Cfg.Cultivation.BubbleStory)(this)).Condition = (Cfg.Bubbledialogue.Condition)((int)((Cfg.Cultivation.BubbleStory)(other)).Condition);
				goto IL_01bc;
			__obf_state_908_30:
				((Cfg.Cultivation.BubbleStory)(this)).PositionID = (((Cfg.Cultivation.BubbleStory)(other)).PositionID);
				goto IL_03dc;
			__obf_state_908_7:
				if (((Cfg.Cultivation.BubbleStory)(other)).Description != 0)
				{
					goto __obf_state_908_24;
				}
				goto IL_01dc;
			__obf_state_908_21:
				if (((Cfg.Cultivation.BubbleStory)(other)).BubbleType != EBubbleType.Normal)
				{
					goto __obf_state_908_27;
				}
				goto IL_0371;
			__obf_state_908_0:
				if (((Cfg.Cultivation.BubbleStory)(other)).ConditionParam.Length != 0)
				{
					goto __obf_state_908_20;
				}
				goto IL_020d;
			__obf_state_908_18:
				((Cfg.Cultivation.BubbleStory)(this)).Icon = (string)(((Cfg.Cultivation.BubbleStory)(other)).Icon);
				goto IL_0191;
			__obf_state_908_default:
				if (((Cfg.Cultivation.BubbleStory)(other)).RowID != 0)
				{
					goto __obf_state_908_13;
				}
				goto IL_0366;
			__obf_state_908_25:
				if (((Cfg.Cultivation.BubbleStory)(other)).Emoji != 0)
				{
					goto __obf_state_908_28;
				}
				goto IL_0202;
			__obf_state_908_16:
				if (((Cfg.Cultivation.BubbleStory)(other)).Probability != 0)
				{
					goto __obf_state_908_6;
				}
				goto IL_0396;
			__obf_state_908_1:
				if (((Cfg.Cultivation.BubbleStory)(other)).Priority != 0)
				{
					goto __obf_state_908_5;
				}
				goto IL_02da;
			__obf_state_908_2:
				((Cfg.Cultivation.BubbleStory)(this)).CancelTriggerType = (Cfg.Cultivation.EBubbleTriggerType)((int)((Cfg.Cultivation.BubbleStory)(other)).CancelTriggerType);
				goto IL_0148;
			__obf_state_908_6:
				((Cfg.Cultivation.BubbleStory)(this)).Probability = (((Cfg.Cultivation.BubbleStory)(other)).Probability);
				goto IL_0396;
			__obf_state_908_20:
				((Cfg.Cultivation.BubbleStory)(this)).ConditionParam = (string)(((Cfg.Cultivation.BubbleStory)(other)).ConditionParam);
				goto IL_020d;
			__obf_state_908_28:
				((Cfg.Cultivation.BubbleStory)(this)).Emoji = (((Cfg.Cultivation.BubbleStory)(other)).Emoji);
				goto IL_0202;
			__obf_state_908_22:
				if (((Cfg.Cultivation.BubbleStory)(other)).Condition != global::Cfg.Bubbledialogue.Condition.None)
				{
					goto __obf_state_908_9;
				}
				goto IL_01bc;
			__obf_state_908_12:
				if (((Cfg.Cultivation.BubbleStory)(other)).CntLimit != 0)
				{
					goto __obf_state_908_19;
				}
				goto IL_02af;
			__obf_state_908_19:
				((Cfg.Cultivation.BubbleStory)(this)).CntLimit = (((Cfg.Cultivation.BubbleStory)(other)).CntLimit);
				goto IL_02af;
			__obf_state_908_23:
				{
					((RepeatedField<Cfg.Commoncondition.CultivationStatusConditionBase>)(cancelConditionList_)).Add((IEnumerable<Cfg.Commoncondition.CultivationStatusConditionBase>)(other.cancelConditionList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_01dc:
				goto __obf_state_908_29;
			IL_02af:
				goto __obf_state_908_17;
			IL_02a4:
				goto __obf_state_908_8;
			IL_0396:
				goto __obf_state_908_12;
			IL_0148:
				goto __obf_state_908_23;
			IL_0202:
				goto __obf_state_908_21;
			IL_0371:
				goto __obf_state_908_16;
			IL_020d:
				goto __obf_state_908_1;
			IL_01bc:
				goto __obf_state_908_0;
			IL_0186:
				goto __obf_state_908_7;
			IL_0191:
				goto __obf_state_908_25;
			IL_02da:
				goto __obf_state_908_10;
			IL_03dc:
				goto __obf_state_908_11;
			IL_0366:
				goto __obf_state_908_4;
			IL_0452:
				goto __obf_state_908_22;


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
				int num = 32;
				while (true)
				{
					switch (num)
					{
					case 24:
						num = ((num2 != (uint)ExprUtility.Add((878968331), (-878968291))) ? 22 : 39);
						continue;
					case 38:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 40:
						((Cfg.Cultivation.BubbleStory)(this)).CancelTriggerType = (Cfg.Cultivation.EBubbleTriggerType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 1:
						num = ((num2 == (uint)(122)) ? 28 : 7);
						continue;
					case 23:
						((Cfg.Cultivation.BubbleStory)(this)).BubbleType = (Cfg.Cultivation.EBubbleType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 31:
						num = ((num2 > (uint)16) ? 34 : 19);
						continue;
					case 7:
						num = ((num2 != (uint)(128)) ? 18 : 40);
						continue;
					case 2:
						((Cfg.Cultivation.BubbleStory)(this)).PositionID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						((Cfg.Cultivation.BubbleStory)(this)).Condition = (Cfg.Bubbledialogue.Condition)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 35:
						((Cfg.Cultivation.BubbleStory)(this)).RowID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 36:
						num = ((num2 <= (uint)(2107430259 ^ 0x7D9CD543)) ? 24 : 25);
						continue;
					case 6:
						((Cfg.Cultivation.BubbleStory)(this)).Icon = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 27:
						((Cfg.Cultivation.BubbleStory)(this)).ConditionParam = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 26:
						if (num2 != (uint)80)
						{
							goto IL_03e5;
						}
						num = 41;
						continue;
					case 28:
						((RepeatedField<Cfg.Commoncondition.CultivationStatusConditionBase>)(conditionList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Commoncondition.CultivationStatusConditionBase>)(_repeated_conditionList_codec));
						break;
					case 17:
						num = ((num2 > (uint)34) ? 36 : 31);
						continue;
					case 37:
						((Cfg.Cultivation.BubbleStory)(this)).StoryID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 25:
						num = ((num2 == (uint)56) ? 8 : 21);
						continue;
					case 18:
						if (num2 != (uint)(0x17CF41DD ^ 399458647))
						{
							goto IL_03e5;
						}
						num = 16;
						continue;
					case 3:
						if (num2 != (uint)ExprUtility.Multiply((-1283068237), (-1515113008)))
						{
							goto IL_03e5;
						}
						num = 33;
						continue;
					case 15:
						if (num2 != (uint)34)
						{
							goto IL_03e5;
						}
						num = 27;
						continue;
					case 34:
						num = ((num2 == (uint)(24)) ? 11 : 15);
						continue;
					case 8:
						((Cfg.Cultivation.BubbleStory)(this)).CharacterID = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 32:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 13;
							continue;
						}
						return;
					default:
						num = ((num2 <= (uint)64) ? 17 : 12);
						continue;
					case 22:
						if (num2 == (uint)(2107430259 ^ 0x7D9CD543))
						{
							num = 2;
							continue;
						}
						goto IL_03e5;
					case 0:
						if (num2 != (uint)(537900291 ^ 0x200FB563))
						{
							goto IL_03e5;
						}
						num = 42;
						continue;
					case 20:
						((Cfg.Cultivation.BubbleStory)(this)).Description = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 41:
						((Cfg.Cultivation.BubbleStory)(this)).Emoji = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						num = ((num2 == (uint)ExprUtility.Xor((568831901), (568831959))) ? 6 : 26);
						continue;
					case 4:
						num = ((num2 > (uint)ExprUtility.Multiply((-1283068237), (-1515113008))) ? 1 : 14);
						continue;
					case 29:
						((Cfg.Cultivation.BubbleStory)(this)).CntLimit = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 19:
						num = ((num2 == (uint)8) ? 35 : 9);
						continue;
					case 10:
						num = ((num2 <= (uint)80) ? 5 : 30);
						continue;
					case 12:
						num = ((num2 <= (uint)(537900291 ^ 0x200FB563)) ? 10 : 4);
						continue;
					case 9:
						if (num2 == (uint)16)
						{
							num = 37;
							continue;
						}
						goto IL_03e5;
					case 39:
						((Cfg.Cultivation.BubbleStory)(this)).Priority = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 14:
						num = ((num2 == (uint)104) ? 29 : 3);
						continue;
					case 16:
						((RepeatedField<Cfg.Commoncondition.CultivationStatusConditionBase>)(cancelConditionList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Commoncondition.CultivationStatusConditionBase>)(_repeated_cancelConditionList_codec));
						break;
					case 30:
						num = ((num2 == (uint)ExprUtility.Add((-1630708005), (1630708093))) ? 23 : 0);
						continue;
					case 21:
						if (num2 == (uint)64)
						{
							num = 20;
							continue;
						}
						goto IL_03e5;
					case 33:
						((Cfg.Cultivation.BubbleStory)(this)).TriggerType = (Cfg.Cultivation.EBubbleTriggerType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 42:
						{
							((Cfg.Cultivation.BubbleStory)(this)).Probability = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_03e5:
						num = 38;
						continue;
					}
					break;
				}
			}
		}
	}
}
