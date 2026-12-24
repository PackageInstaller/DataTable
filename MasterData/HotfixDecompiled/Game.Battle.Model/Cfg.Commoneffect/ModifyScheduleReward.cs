namespace Cfg.Commoneffect
{
	public sealed class ModifyScheduleReward : IMessage<ModifyScheduleReward>, IMessage, IEquatable<ModifyScheduleReward>, IDeepCloneable<ModifyScheduleReward>, IBufferMessage
	{
		private static readonly MessageParser<ModifyScheduleReward> _parser = new MessageParser<ModifyScheduleReward>(() => new ModifyScheduleReward());

		private UnknownFieldSet _unknownFields;

		public const int ScheduleTypeFieldNumber = 1;

		private global::Cfg.Cultivation.ECharacterScheduleType scheduleType_;

		public const int ScheduleSubTypeFieldNumber = 2;

		private int scheduleSubType_;

		public const int RewardTypeFieldNumber = 3;

		private global::Cfg.Cultivation.ERewardType rewardType_;

		public const int RewardModeFieldNumber = 4;

		private int rewardMode_;

		[DebuggerNonUserCode]
		public static MessageParser<ModifyScheduleReward> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[25];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.ModifyScheduleReward.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.Cultivation.ECharacterScheduleType ScheduleType
		{
			get
			{
				return scheduleType_;
			}
			set
			{
				scheduleType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScheduleSubType
		{
			get
			{
				return scheduleSubType_;
			}
			set
			{
				scheduleSubType_ = value;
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
		public ModifyScheduleReward()
		{
		}

		[DebuggerNonUserCode]
		public ModifyScheduleReward(ModifyScheduleReward other)
			: this()
		{
			scheduleType_ = other.scheduleType_;
			scheduleSubType_ = other.scheduleSubType_;
			rewardType_ = other.rewardType_;
			rewardMode_ = other.rewardMode_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ModifyScheduleReward Clone()
		{
			return new ModifyScheduleReward(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.ModifyScheduleReward)(this)).Equals((Cfg.Commoneffect.ModifyScheduleReward)(other as ModifyScheduleReward));
		}

		[DebuggerNonUserCode]
		public bool Equals(ModifyScheduleReward other)
		{
			int num = ((other == null) ? 9 : 8);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((((Cfg.Commoneffect.ModifyScheduleReward)(this)).RewardMode != ((Cfg.Commoneffect.ModifyScheduleReward)(other)).RewardMode) ? 2 : 4);
					break;
				case 8:
					num = ((other == this) ? 11 : 10);
					break;
				case 6:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 11:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((((Cfg.Commoneffect.ModifyScheduleReward)(this)).RewardType != ((Cfg.Commoneffect.ModifyScheduleReward)(other)).RewardType) ? 6 : 3);
					break;
				case 2:
					return (byte)(0) != 0;
				case 5:
					num = ((((Cfg.Commoneffect.ModifyScheduleReward)(this)).ScheduleSubType != ((Cfg.Commoneffect.ModifyScheduleReward)(other)).ScheduleSubType) ? 1 : 7);
					break;
				case 10:
					num = ((((Cfg.Commoneffect.ModifyScheduleReward)(this)).ScheduleType != ((Cfg.Commoneffect.ModifyScheduleReward)(other)).ScheduleType) ? 0 : 5);
					break;
				case 4:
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
				case 6:
					if (((Cfg.Commoneffect.ModifyScheduleReward)(this)).ScheduleSubType != 0)
					{
						num = 3;
						continue;
					}
					goto IL_008c;
				case 0:
					num2 ^= ((Cfg.Commoneffect.ModifyScheduleReward)(this)).ScheduleType.GetHashCode();
					goto IL_013d;
				case 3:
					num2 ^= ((Cfg.Commoneffect.ModifyScheduleReward)(this)).ScheduleSubType.GetHashCode();
					goto IL_008c;
				case 4:
					if (((Cfg.Commoneffect.ModifyScheduleReward)(this)).RewardType != global::Cfg.Cultivation.ERewardType.Fans)
					{
						num = 5;
						continue;
					}
					goto IL_00f8;
				case 7:
					if (((Cfg.Commoneffect.ModifyScheduleReward)(this)).RewardMode != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0104;
				default:
					num2 = 1;
					if (((Cfg.Commoneffect.ModifyScheduleReward)(this)).ScheduleType != global::Cfg.Cultivation.ECharacterScheduleType.EmptyPlaceholder)
					{
						num = 0;
						continue;
					}
					goto IL_013d;
				case 2:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.ModifyScheduleReward)(this)).RewardMode.GetHashCode()));
					goto IL_0104;
				case 5:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.ModifyScheduleReward)(this)).RewardType.GetHashCode()));
					goto IL_00f8;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 8:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_013d:
					num = 6;
					continue;
					IL_0104:
					num = 8;
					continue;
					IL_008c:
					num = 4;
					continue;
					IL_00f8:
					num = 7;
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
						goto __obf_state_1089_default;
			__obf_state_1089_9:
				if (_unknownFields != null)
				{
					goto __obf_state_1089_2;
				}
				return;
			__obf_state_1089_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.ModifyScheduleReward)(this)).RewardMode));
				goto IL_010d;
			__obf_state_1089_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.ModifyScheduleReward)(this)).ScheduleSubType));
				goto IL_015c;
			__obf_state_1089_7:
				if (((Cfg.Commoneffect.ModifyScheduleReward)(this)).RewardMode != 0)
				{
					goto __obf_state_1089_8;
				}
				goto IL_010d;
			__obf_state_1089_6:
				if (((Cfg.Commoneffect.ModifyScheduleReward)(this)).RewardType != global::Cfg.Cultivation.ERewardType.Fans)
				{
					goto __obf_state_1089_4;
				}
				goto IL_0151;
			__obf_state_1089_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoneffect.ModifyScheduleReward)(this)).ScheduleType));
				goto IL_0172;
			__obf_state_1089_0:
				if (((Cfg.Commoneffect.ModifyScheduleReward)(this)).ScheduleSubType != 0)
				{
					goto __obf_state_1089_3;
				}
				goto IL_015c;
			__obf_state_1089_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoneffect.ModifyScheduleReward)(this)).RewardType));
				goto IL_0151;
			__obf_state_1089_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1089_default:
				{
					if (((Cfg.Commoneffect.ModifyScheduleReward)(this)).ScheduleType != global::Cfg.Cultivation.ECharacterScheduleType.EmptyPlaceholder)
					{
						goto __obf_state_1089_5;
					}
					goto IL_0172;
				}
			IL_015c:
				goto __obf_state_1089_6;
			IL_0172:
				goto __obf_state_1089_0;
			IL_010d:
				goto __obf_state_1089_9;
			IL_0151:
				goto __obf_state_1089_7;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 9;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoneffect.ModifyScheduleReward)(this)).RewardType));
					goto IL_0091;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					if (((Cfg.Commoneffect.ModifyScheduleReward)(this)).RewardMode != 0)
					{
						num = 0;
						continue;
					}
					goto IL_009c;
				case 8:
					if (((Cfg.Commoneffect.ModifyScheduleReward)(this)).RewardType != global::Cfg.Cultivation.ERewardType.Fans)
					{
						num = 2;
						continue;
					}
					goto IL_0091;
				case 3:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.ModifyScheduleReward)(this)).ScheduleSubType))));
					goto IL_0141;
				case 7:
					if (((Cfg.Commoneffect.ModifyScheduleReward)(this)).ScheduleSubType != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0141;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoneffect.ModifyScheduleReward)(this)).ScheduleType));
					goto IL_0127;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.ModifyScheduleReward)(this)).RewardMode));
					goto IL_009c;
				default:
					{
						num2 = 0;
						if (((Cfg.Commoneffect.ModifyScheduleReward)(this)).ScheduleType != global::Cfg.Cultivation.ECharacterScheduleType.EmptyPlaceholder)
						{
							num = 6;
							continue;
						}
						goto IL_0127;
					}
					IL_0091:
					num = 5;
					continue;
					IL_0127:
					num = 7;
					continue;
					IL_009c:
					num = 3;
					continue;
					IL_0141:
					num = 8;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ModifyScheduleReward other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1090_default;
			__obf_state_1090_6:
				if (((Cfg.Commoneffect.ModifyScheduleReward)(other)).RewardMode != 0)
				{
					goto __obf_state_1090_5;
				}
				goto IL_00c3;
			__obf_state_1090_5:
				((Cfg.Commoneffect.ModifyScheduleReward)(this)).RewardMode = (((Cfg.Commoneffect.ModifyScheduleReward)(other)).RewardMode);
				goto IL_00c3;
			__obf_state_1090_7:
				if (((Cfg.Commoneffect.ModifyScheduleReward)(other)).RewardType != global::Cfg.Cultivation.ERewardType.Fans)
				{
					goto __obf_state_1090_2;
				}
				goto IL_00ce;
			__obf_state_1090_1:
				((Cfg.Commoneffect.ModifyScheduleReward)(this)).ScheduleSubType = (((Cfg.Commoneffect.ModifyScheduleReward)(other)).ScheduleSubType);
				goto IL_0071;
			__obf_state_1090_3:
				((Cfg.Commoneffect.ModifyScheduleReward)(this)).ScheduleType = (Cfg.Cultivation.ECharacterScheduleType)((int)((Cfg.Commoneffect.ModifyScheduleReward)(other)).ScheduleType);
				goto IL_00d9;
			__obf_state_1090_default:
				if (((Cfg.Commoneffect.ModifyScheduleReward)(other)).ScheduleType != global::Cfg.Cultivation.ECharacterScheduleType.EmptyPlaceholder)
				{
					goto __obf_state_1090_3;
				}
				goto IL_00d9;
			__obf_state_1090_0:
				if (((Cfg.Commoneffect.ModifyScheduleReward)(other)).ScheduleSubType != 0)
				{
					goto __obf_state_1090_1;
				}
				goto IL_0071;
			__obf_state_1090_2:
				((Cfg.Commoneffect.ModifyScheduleReward)(this)).RewardType = (Cfg.Cultivation.ERewardType)((int)((Cfg.Commoneffect.ModifyScheduleReward)(other)).RewardType);
				goto IL_00ce;
			__obf_state_1090_8:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00d9:
				goto __obf_state_1090_0;
			IL_0071:
				goto __obf_state_1090_7;
			IL_00c3:
				goto __obf_state_1090_8;
			IL_00ce:
				goto __obf_state_1090_6;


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
				int num = 9;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 > (uint)16) ? 10 : 2);
						continue;
					case 3:
						((Cfg.Commoneffect.ModifyScheduleReward)(this)).ScheduleSubType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						if (num2 == (uint)32)
						{
							num = 4;
							continue;
						}
						goto IL_0078;
					case 4:
						((Cfg.Commoneffect.ModifyScheduleReward)(this)).RewardMode = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						((Cfg.Commoneffect.ModifyScheduleReward)(this)).ScheduleType = (Cfg.Cultivation.ECharacterScheduleType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 10:
						num = ((num2 != (uint)(24)) ? 1 : 5);
						continue;
					case 9:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 2:
						num = ((num2 == (uint)8) ? 6 : 8);
						continue;
					case 8:
						if (num2 != (uint)16)
						{
							goto IL_0078;
						}
						num = 3;
						continue;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						{
							((Cfg.Commoneffect.ModifyScheduleReward)(this)).RewardType = (Cfg.Cultivation.ERewardType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
							break;
						}
						IL_0078:
						num = 7;
						continue;
					}
					break;
				}
			}
		}
	}
}
