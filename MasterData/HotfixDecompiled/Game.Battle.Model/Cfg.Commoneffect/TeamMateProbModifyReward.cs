namespace Cfg.Commoneffect
{
	public sealed class TeamMateProbModifyReward : IMessage<TeamMateProbModifyReward>, IMessage, IEquatable<TeamMateProbModifyReward>, IDeepCloneable<TeamMateProbModifyReward>, IBufferMessage
	{
		private static readonly MessageParser<TeamMateProbModifyReward> _parser = new MessageParser<TeamMateProbModifyReward>(() => new TeamMateProbModifyReward());

		private UnknownFieldSet _unknownFields;

		public const int TeamProbPermyriadListFieldNumber = 1;

		private static readonly FieldCodec<int> _repeated_teamProbPermyriadList_codec = FieldCodec.ForInt32(((uint)(10)));

		private readonly RepeatedField<int> teamProbPermyriadList_ = new RepeatedField<int>();

		public const int TriggerUnifiedModeFieldNumber = 2;

		private bool triggerUnifiedMode_;

		public const int RewardTypeFieldNumber = 3;

		private global::Cfg.Cultivation.ERewardType rewardType_;

		public const int RewardModeFieldNumber = 4;

		private int rewardMode_;

		public const int ModifierTypeFieldNumber = 5;

		private global::Cfg.Cultivation.EValueModifierType modifierType_;

		public const int ValueFieldNumber = 6;

		private int value_;

		[DebuggerNonUserCode]
		public static MessageParser<TeamMateProbModifyReward> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[77];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.TeamMateProbModifyReward.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<int> TeamProbPermyriadList => teamProbPermyriadList_;

		[DebuggerNonUserCode]
		public bool TriggerUnifiedMode
		{
			get
			{
				return triggerUnifiedMode_;
			}
			set
			{
				triggerUnifiedMode_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Cultivation.ERewardType RewardType
		{
			get
			{
				return rewardType_;
			}
			set
			{
				rewardType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RewardMode
		{
			get
			{
				return rewardMode_;
			}
			set
			{
				rewardMode_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Cultivation.EValueModifierType ModifierType
		{
			get
			{
				return modifierType_;
			}
			set
			{
				modifierType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Value
		{
			get
			{
				return value_;
			}
			set
			{
				value_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TeamMateProbModifyReward()
		{
		}

		[DebuggerNonUserCode]
		public TeamMateProbModifyReward(TeamMateProbModifyReward other)
			: this()
		{
			teamProbPermyriadList_ = ((RepeatedField<int>)(other.teamProbPermyriadList_)).Clone();
			triggerUnifiedMode_ = other.triggerUnifiedMode_;
			rewardType_ = other.rewardType_;
			rewardMode_ = other.rewardMode_;
			modifierType_ = other.modifierType_;
			value_ = other.value_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TeamMateProbModifyReward Clone()
		{
			return new TeamMateProbModifyReward(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.TeamMateProbModifyReward)(this)).Equals((Cfg.Commoneffect.TeamMateProbModifyReward)(other as TeamMateProbModifyReward));
		}

		[DebuggerNonUserCode]
		public bool Equals(TeamMateProbModifyReward other)
		{
			int num = ((other != null) ? 7 : 6);
			while (true)
			{
				switch (num)
				{
				case 15:
					num = ((((Cfg.Commoneffect.TeamMateProbModifyReward)(this)).TriggerUnifiedMode == ((Cfg.Commoneffect.TeamMateProbModifyReward)(other)).TriggerUnifiedMode) ? 9 : 10);
					break;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					num = ((((Cfg.Commoneffect.TeamMateProbModifyReward)(this)).ModifierType == ((Cfg.Commoneffect.TeamMateProbModifyReward)(other)).ModifierType) ? 11 : 8);
					break;
				case 14:
					num = ((((Cfg.Commoneffect.TeamMateProbModifyReward)(this)).RewardMode == ((Cfg.Commoneffect.TeamMateProbModifyReward)(other)).RewardMode) ? 5 : 12);
					break;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((other == this) ? 3 : 0);
					break;
				case 11:
					num = ((((Cfg.Commoneffect.TeamMateProbModifyReward)(this)).Value != ((Cfg.Commoneffect.TeamMateProbModifyReward)(other)).Value) ? 1 : 2);
					break;
				case 9:
					num = ((((Cfg.Commoneffect.TeamMateProbModifyReward)(this)).RewardType != ((Cfg.Commoneffect.TeamMateProbModifyReward)(other)).RewardType) ? 13 : 14);
					break;
				case 12:
					return (byte)(0) != 0;
				case 0:
					num = (((RepeatedField<int>)(teamProbPermyriadList_)).Equals((RepeatedField<int>)(other.teamProbPermyriadList_)) ? 15 : 4);
					break;
				case 4:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 0:
					if (((Cfg.Commoneffect.TeamMateProbModifyReward)(this)).Value != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00b0;
				case 9:
					num2 ^= ((Cfg.Commoneffect.TeamMateProbModifyReward)(this)).RewardMode.GetHashCode();
					goto IL_016c;
				case 10:
					num2 ^= ((Cfg.Commoneffect.TeamMateProbModifyReward)(this)).TriggerUnifiedMode.GetHashCode();
					goto IL_0178;
				case 6:
					if (((Cfg.Commoneffect.TeamMateProbModifyReward)(this)).RewardMode != 0)
					{
						num = 9;
						continue;
					}
					goto IL_016c;
				case 7:
					if (((Cfg.Commoneffect.TeamMateProbModifyReward)(this)).ModifierType != global::Cfg.Cultivation.EValueModifierType.EmptyPlaceholder)
					{
						num = 11;
						continue;
					}
					goto IL_0071;
				case 1:
					num2 ^= ((Cfg.Commoneffect.TeamMateProbModifyReward)(this)).Value.GetHashCode();
					goto IL_00b0;
				case 11:
					num2 ^= ((Cfg.Commoneffect.TeamMateProbModifyReward)(this)).ModifierType.GetHashCode();
					goto IL_0071;
				case 3:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 8:
					if (((Cfg.Commoneffect.TeamMateProbModifyReward)(this)).RewardType != global::Cfg.Cultivation.ERewardType.Fans)
					{
						num = 4;
						continue;
					}
					goto IL_010d;
				default:
					num2 = 1;
					num2 ^= teamProbPermyriadList_.GetHashCode();
					if (((Cfg.Commoneffect.TeamMateProbModifyReward)(this)).TriggerUnifiedMode)
					{
						num = 10;
						continue;
					}
					goto IL_0178;
				case 4:
					{
						num2 ^= ((Cfg.Commoneffect.TeamMateProbModifyReward)(this)).RewardType.GetHashCode();
						goto IL_010d;
					}
					IL_016c:
					num = 7;
					continue;
					IL_010d:
					num = 6;
					continue;
					IL_0071:
					num = 0;
					continue;
					IL_00b0:
					num = 3;
					continue;
					IL_0178:
					num = 8;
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
						goto __obf_state_1168_default;
			__obf_state_1168_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.TeamMateProbModifyReward)(this)).RewardMode));
				goto IL_015b;
			__obf_state_1168_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Commoneffect.TeamMateProbModifyReward)(this)).TriggerUnifiedMode ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0166;
			__obf_state_1168_7:
				if (((Cfg.Commoneffect.TeamMateProbModifyReward)(this)).ModifierType != global::Cfg.Cultivation.EValueModifierType.EmptyPlaceholder)
				{
					goto __obf_state_1168_11;
				}
				goto IL_013b;
			__obf_state_1168_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoneffect.TeamMateProbModifyReward)(this)).RewardType));
				goto IL_01eb;
			__obf_state_1168_8:
				if (_unknownFields != null)
				{
					goto __obf_state_1168_10;
				}
				return;
			__obf_state_1168_10:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1168_3:
				if (((Cfg.Commoneffect.TeamMateProbModifyReward)(this)).Value != 0)
				{
					goto __obf_state_1168_0;
				}
				goto IL_00e8;
			__obf_state_1168_2:
				if (((Cfg.Commoneffect.TeamMateProbModifyReward)(this)).RewardType != global::Cfg.Cultivation.ERewardType.Fans)
				{
					goto __obf_state_1168_9;
				}
				goto IL_01eb;
			__obf_state_1168_default:
				((RepeatedField<int>)(teamProbPermyriadList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_teamProbPermyriadList_codec));
				if (((Cfg.Commoneffect.TeamMateProbModifyReward)(this)).TriggerUnifiedMode)
				{
					goto __obf_state_1168_6;
				}
				goto IL_0166;
			__obf_state_1168_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.TeamMateProbModifyReward)(this)).Value));
				goto IL_00e8;
			__obf_state_1168_5:
				if (((Cfg.Commoneffect.TeamMateProbModifyReward)(this)).RewardMode != 0)
				{
					goto __obf_state_1168_1;
				}
				goto IL_015b;
			__obf_state_1168_11:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoneffect.TeamMateProbModifyReward)(this)).ModifierType));
					goto IL_013b;
				}
			IL_015b:
				goto __obf_state_1168_7;
			IL_013b:
				goto __obf_state_1168_3;
			IL_0166:
				goto __obf_state_1168_2;
			IL_00e8:
				goto __obf_state_1168_8;
			IL_01eb:
				goto __obf_state_1168_5;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 10;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoneffect.TeamMateProbModifyReward)(this)).RewardType));
					goto IL_00b7;
				default:
					num2 = 0;
					num2 += ((RepeatedField<int>)(teamProbPermyriadList_)).CalculateSize((FieldCodec<int>)(_repeated_teamProbPermyriadList_codec));
					if (((Cfg.Commoneffect.TeamMateProbModifyReward)(this)).TriggerUnifiedMode)
					{
						num = 8;
						continue;
					}
					goto IL_014a;
				case 3:
					if (((Cfg.Commoneffect.TeamMateProbModifyReward)(this)).Value != 0)
					{
						num = 9;
						continue;
					}
					goto IL_01c5;
				case 8:
					num2 += 2;
					goto IL_014a;
				case 2:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 5:
					if (((Cfg.Commoneffect.TeamMateProbModifyReward)(this)).RewardMode != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00ed;
				case 6:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.TeamMateProbModifyReward)(this)).RewardMode))));
					goto IL_00ed;
				case 11:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoneffect.TeamMateProbModifyReward)(this)).ModifierType))));
					goto IL_01b0;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 7:
					if (((Cfg.Commoneffect.TeamMateProbModifyReward)(this)).RewardType != global::Cfg.Cultivation.ERewardType.Fans)
					{
						num = 0;
						continue;
					}
					goto IL_00b7;
				case 4:
					if (((Cfg.Commoneffect.TeamMateProbModifyReward)(this)).ModifierType != global::Cfg.Cultivation.EValueModifierType.EmptyPlaceholder)
					{
						num = 11;
						continue;
					}
					goto IL_01b0;
				case 9:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.TeamMateProbModifyReward)(this)).Value))));
						goto IL_01c5;
					}
					IL_01c5:
					num = 1;
					continue;
					IL_00b7:
					num = 5;
					continue;
					IL_01b0:
					num = 3;
					continue;
					IL_014a:
					num = 7;
					continue;
					IL_00ed:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TeamMateProbModifyReward other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1169_default;
			__obf_state_1169_default:
				((RepeatedField<int>)(teamProbPermyriadList_)).Add((IEnumerable<int>)(other.teamProbPermyriadList_));
				if (((Cfg.Commoneffect.TeamMateProbModifyReward)(other)).TriggerUnifiedMode)
				{
					goto __obf_state_1169_8;
				}
				goto IL_0193;
			__obf_state_1169_2:
				if (((Cfg.Commoneffect.TeamMateProbModifyReward)(other)).RewardType != global::Cfg.Cultivation.ERewardType.Fans)
				{
					goto __obf_state_1169_5;
				}
				goto IL_004f;
			__obf_state_1169_0:
				((Cfg.Commoneffect.TeamMateProbModifyReward)(this)).RewardMode = (((Cfg.Commoneffect.TeamMateProbModifyReward)(other)).RewardMode);
				goto IL_016d;
			__obf_state_1169_8:
				((Cfg.Commoneffect.TeamMateProbModifyReward)(this)).TriggerUnifiedMode = ((((Cfg.Commoneffect.TeamMateProbModifyReward)(other)).TriggerUnifiedMode ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0193;
			__obf_state_1169_4:
				if (((Cfg.Commoneffect.TeamMateProbModifyReward)(other)).RewardMode != 0)
				{
					goto __obf_state_1169_0;
				}
				goto IL_016d;
			__obf_state_1169_1:
				if (((Cfg.Commoneffect.TeamMateProbModifyReward)(other)).ModifierType != global::Cfg.Cultivation.EValueModifierType.EmptyPlaceholder)
				{
					goto __obf_state_1169_6;
				}
				goto IL_019e;
			__obf_state_1169_10:
				if (((Cfg.Commoneffect.TeamMateProbModifyReward)(other)).Value != 0)
				{
					goto __obf_state_1169_7;
				}
				goto IL_009a;
			__obf_state_1169_6:
				((Cfg.Commoneffect.TeamMateProbModifyReward)(this)).ModifierType = (Cfg.Cultivation.EValueModifierType)((int)((Cfg.Commoneffect.TeamMateProbModifyReward)(other)).ModifierType);
				goto IL_019e;
			__obf_state_1169_5:
				((Cfg.Commoneffect.TeamMateProbModifyReward)(this)).RewardType = (Cfg.Cultivation.ERewardType)((int)((Cfg.Commoneffect.TeamMateProbModifyReward)(other)).RewardType);
				goto IL_004f;
			__obf_state_1169_7:
				((Cfg.Commoneffect.TeamMateProbModifyReward)(this)).Value = (((Cfg.Commoneffect.TeamMateProbModifyReward)(other)).Value);
				goto IL_009a;
			__obf_state_1169_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0193:
				goto __obf_state_1169_2;
			IL_009a:
				goto __obf_state_1169_3;
			IL_004f:
				goto __obf_state_1169_4;
			IL_019e:
				goto __obf_state_1169_10;
			IL_016d:
				goto __obf_state_1169_1;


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
				int num = 8;
				while (true)
				{
					switch (num)
					{
					case 1:
						((Cfg.Commoneffect.TeamMateProbModifyReward)(this)).TriggerUnifiedMode = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 4:
						if (num2 != (uint)ExprUtility.Xor((2107430259), (2107430211)))
						{
							goto IL_01a9;
						}
						num = 14;
						continue;
					case 3:
						if (num2 != (uint)8)
						{
							num = 11;
							continue;
						}
						goto IL_0288;
					case 13:
						num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 0 : 9);
						continue;
					case 11:
						if (num2 != (uint)(10))
						{
							num = 10;
							continue;
						}
						goto IL_0288;
					case 16:
						((Cfg.Commoneffect.TeamMateProbModifyReward)(this)).ModifierType = (Cfg.Cultivation.EValueModifierType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 15:
						((Cfg.Commoneffect.TeamMateProbModifyReward)(this)).RewardMode = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 <= (uint)16) ? 3 : 6);
						continue;
					case 0:
						((Cfg.Commoneffect.TeamMateProbModifyReward)(this)).RewardType = (Cfg.Cultivation.ERewardType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 12:
						num = ((num2 == (uint)ExprUtility.Add((878968331), (-878968291))) ? 16 : 4);
						continue;
					case 10:
						if (num2 != (uint)16)
						{
							goto IL_01a9;
						}
						num = 1;
						continue;
					case 14:
						((Cfg.Commoneffect.TeamMateProbModifyReward)(this)).Value = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						if (num2 == (uint)32)
						{
							num = 15;
							continue;
						}
						goto IL_01a9;
					case 7:
						((RepeatedField<int>)(teamProbPermyriadList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_teamProbPermyriadList_codec));
						break;
					case 8:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 6:
						num = ((num2 <= (uint)32) ? 13 : 12);
						continue;
					case 5:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_0288:
						num = 7;
						continue;
						IL_01a9:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
