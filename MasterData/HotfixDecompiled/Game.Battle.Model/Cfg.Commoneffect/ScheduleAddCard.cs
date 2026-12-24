namespace Cfg.Commoneffect
{
	public sealed class ScheduleAddCard : IMessage<ScheduleAddCard>, IMessage, IEquatable<ScheduleAddCard>, IDeepCloneable<ScheduleAddCard>, IBufferMessage
	{
		private static readonly MessageParser<ScheduleAddCard> _parser = new MessageParser<ScheduleAddCard>(() => new ScheduleAddCard());

		private UnknownFieldSet _unknownFields;

		public const int ScheduleTypeFieldNumber = 1;

		private global::Cfg.Cultivation.ECharacterScheduleType scheduleType_;

		public const int ScheduleSubTypeFieldNumber = 2;

		private int scheduleSubType_;

		public const int RewardIdFieldNumber = 3;

		private int rewardId_;

		[DebuggerNonUserCode]
		public static MessageParser<ScheduleAddCard> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[24];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.ScheduleAddCard.Descriptor;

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
		public int RewardId
		{
			get
			{
				return rewardId_;
			}
			set
			{
				rewardId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ScheduleAddCard()
		{
		}

		[DebuggerNonUserCode]
		public ScheduleAddCard(ScheduleAddCard other)
			: this()
		{
			scheduleType_ = other.scheduleType_;
			scheduleSubType_ = other.scheduleSubType_;
			rewardId_ = other.rewardId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ScheduleAddCard Clone()
		{
			return new ScheduleAddCard(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.ScheduleAddCard)(this)).Equals((Cfg.Commoneffect.ScheduleAddCard)(other as ScheduleAddCard));
		}

		[DebuggerNonUserCode]
		public bool Equals(ScheduleAddCard other)
		{
			int num = ((other == null) ? 2 : 9);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((((Cfg.Commoneffect.ScheduleAddCard)(this)).RewardId != ((Cfg.Commoneffect.ScheduleAddCard)(other)).RewardId) ? 8 : 1);
					break;
				case 3:
					return (byte)(0) != 0;
				case 6:
					return (byte)(1) != 0;
				case 0:
					num = ((((Cfg.Commoneffect.ScheduleAddCard)(this)).ScheduleSubType == ((Cfg.Commoneffect.ScheduleAddCard)(other)).ScheduleSubType) ? 4 : 3);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((((Cfg.Commoneffect.ScheduleAddCard)(this)).ScheduleType == ((Cfg.Commoneffect.ScheduleAddCard)(other)).ScheduleType) ? 0 : 5);
					break;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					num = ((other != this) ? 7 : 6);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Commoneffect.ScheduleAddCard)(this)).ScheduleType != global::Cfg.Cultivation.ECharacterScheduleType.EmptyPlaceholder)
					{
						num = 5;
						continue;
					}
					goto IL_002e;
				case 7:
					if (((Cfg.Commoneffect.ScheduleAddCard)(this)).ScheduleSubType != 0)
					{
						num = 1;
						continue;
					}
					goto IL_004e;
				case 0:
					num2 ^= ((Cfg.Commoneffect.ScheduleAddCard)(this)).RewardId.GetHashCode();
					goto IL_0072;
				case 2:
					if (((Cfg.Commoneffect.ScheduleAddCard)(this)).RewardId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0072;
				case 5:
					num2 ^= ((Cfg.Commoneffect.ScheduleAddCard)(this)).ScheduleType.GetHashCode();
					goto IL_002e;
				case 1:
					{
						num2 ^= ((Cfg.Commoneffect.ScheduleAddCard)(this)).ScheduleSubType.GetHashCode();
						goto IL_004e;
					}
					IL_002e:
					num = 7;
					continue;
					IL_0072:
					num = 6;
					continue;
					IL_004e:
					num = 2;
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
						goto __obf_state_1087_default;
			__obf_state_1087_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoneffect.ScheduleAddCard)(this)).ScheduleType));
				goto IL_0039;
			__obf_state_1087_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.ScheduleAddCard)(this)).RewardId));
				goto IL_00dd;
			__obf_state_1087_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1087_default:
				if (((Cfg.Commoneffect.ScheduleAddCard)(this)).ScheduleType != global::Cfg.Cultivation.ECharacterScheduleType.EmptyPlaceholder)
				{
					goto __obf_state_1087_0;
				}
				goto IL_0039;
			__obf_state_1087_4:
				if (_unknownFields != null)
				{
					goto __obf_state_1087_3;
				}
				return;
			__obf_state_1087_7:
				if (((Cfg.Commoneffect.ScheduleAddCard)(this)).ScheduleSubType != 0)
				{
					goto __obf_state_1087_1;
				}
				goto IL_0100;
			__obf_state_1087_2:
				if (((Cfg.Commoneffect.ScheduleAddCard)(this)).RewardId != 0)
				{
					goto __obf_state_1087_5;
				}
				goto IL_00dd;
			__obf_state_1087_1:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.ScheduleAddCard)(this)).ScheduleSubType));
					goto IL_0100;
				}
			IL_00dd:
				goto __obf_state_1087_4;
			IL_0100:
				goto __obf_state_1087_2;
			IL_0039:
				goto __obf_state_1087_7;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((Cfg.Commoneffect.ScheduleAddCard)(this)).RewardId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0072;
				case 7:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((Cfg.Commoneffect.ScheduleAddCard)(this)).ScheduleType != global::Cfg.Cultivation.ECharacterScheduleType.EmptyPlaceholder)
					{
						num = 4;
						continue;
					}
					goto IL_0045;
				case 6:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					if (((Cfg.Commoneffect.ScheduleAddCard)(this)).ScheduleSubType != 0)
					{
						num = 1;
						continue;
					}
					goto IL_002e;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoneffect.ScheduleAddCard)(this)).ScheduleType));
					goto IL_0045;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.ScheduleAddCard)(this)).ScheduleSubType));
					goto IL_002e;
				case 5:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.ScheduleAddCard)(this)).RewardId));
						goto IL_0072;
					}
					IL_0072:
					num = 7;
					continue;
					IL_002e:
					num = 0;
					continue;
					IL_0045:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ScheduleAddCard other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1088_default;
			__obf_state_1088_4:
				((Cfg.Commoneffect.ScheduleAddCard)(this)).RewardId = (((Cfg.Commoneffect.ScheduleAddCard)(other)).RewardId);
				goto IL_003f;
			__obf_state_1088_3:
				((Cfg.Commoneffect.ScheduleAddCard)(this)).ScheduleSubType = (((Cfg.Commoneffect.ScheduleAddCard)(other)).ScheduleSubType);
				goto IL_005f;
			__obf_state_1088_default:
				if (((Cfg.Commoneffect.ScheduleAddCard)(other)).ScheduleType != global::Cfg.Cultivation.ECharacterScheduleType.EmptyPlaceholder)
				{
					goto __obf_state_1088_0;
				}
				goto IL_002f;
			__obf_state_1088_0:
				((Cfg.Commoneffect.ScheduleAddCard)(this)).ScheduleType = (Cfg.Cultivation.ECharacterScheduleType)((int)((Cfg.Commoneffect.ScheduleAddCard)(other)).ScheduleType);
				goto IL_002f;
			__obf_state_1088_6:
				if (((Cfg.Commoneffect.ScheduleAddCard)(other)).ScheduleSubType != 0)
				{
					goto __obf_state_1088_3;
				}
				goto IL_005f;
			__obf_state_1088_5:
				if (((Cfg.Commoneffect.ScheduleAddCard)(other)).RewardId != 0)
				{
					goto __obf_state_1088_4;
				}
				goto IL_003f;
			__obf_state_1088_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_005f:
				goto __obf_state_1088_5;
			IL_003f:
				goto __obf_state_1088_1;
			IL_002f:
				goto __obf_state_1088_6;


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
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 0:
						((Cfg.Commoneffect.ScheduleAddCard)(this)).ScheduleType = (Cfg.Cultivation.ECharacterScheduleType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 7:
						num = ((num2 != (uint)(24)) ? 5 : 2);
						continue;
					case 6:
						((Cfg.Commoneffect.ScheduleAddCard)(this)).ScheduleSubType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						num = ((num2 != (uint)16) ? 7 : 6);
						continue;
					default:
						num = ((num2 != (uint)8) ? 1 : 0);
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((Cfg.Commoneffect.ScheduleAddCard)(this)).RewardId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					}
					break;
				}
			}
		}
	}
}
