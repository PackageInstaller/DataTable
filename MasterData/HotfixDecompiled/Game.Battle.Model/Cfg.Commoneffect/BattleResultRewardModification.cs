namespace Cfg.Commoneffect
{
	public sealed class BattleResultRewardModification : IMessage<BattleResultRewardModification>, IMessage, IEquatable<BattleResultRewardModification>, IDeepCloneable<BattleResultRewardModification>, IBufferMessage
	{
		private static readonly MessageParser<BattleResultRewardModification> _parser = new MessageParser<BattleResultRewardModification>(() => new BattleResultRewardModification());

		private UnknownFieldSet _unknownFields;

		public const int ResultTypeFieldNumber = 1;

		private global::Cfg.Dungeonconf.EBattleResultType resultType_;

		public const int RewardTypeFieldNumber = 2;

		private global::Cfg.Cultivation.ERewardType rewardType_;

		[DebuggerNonUserCode]
		public static MessageParser<BattleResultRewardModification> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-2142949513), (1299177083))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.BattleResultRewardModification.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.Dungeonconf.EBattleResultType ResultType
		{
			get
			{
				return resultType_;
			}
			set
			{
				resultType_ = value;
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
		public BattleResultRewardModification()
		{
		}

		[DebuggerNonUserCode]
		public BattleResultRewardModification(BattleResultRewardModification other)
			: this()
		{
			resultType_ = other.resultType_;
			rewardType_ = other.rewardType_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public BattleResultRewardModification Clone()
		{
			return new BattleResultRewardModification(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.BattleResultRewardModification)(this)).Equals((Cfg.Commoneffect.BattleResultRewardModification)(other as BattleResultRewardModification));
		}

		[DebuggerNonUserCode]
		public bool Equals(BattleResultRewardModification other)
		{
			int num = ((other == null) ? 4 : 1);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((other == this) ? 5 : 3);
					break;
				case 0:
					return (byte)(0) != 0;
				case 3:
					num = ((((Cfg.Commoneffect.BattleResultRewardModification)(this)).ResultType != ((Cfg.Commoneffect.BattleResultRewardModification)(other)).ResultType) ? 0 : 6);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)(1) != 0;
				case 6:
					num = ((((Cfg.Commoneffect.BattleResultRewardModification)(this)).RewardType == ((Cfg.Commoneffect.BattleResultRewardModification)(other)).RewardType) ? 7 : 2);
					break;
				case 7:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((Cfg.Commoneffect.BattleResultRewardModification)(this)).RewardType != global::Cfg.Cultivation.ERewardType.Fans)
					{
						num = 1;
						continue;
					}
					goto IL_0083;
				case 1:
					num2 ^= ((Cfg.Commoneffect.BattleResultRewardModification)(this)).RewardType.GetHashCode();
					goto IL_0083;
				case 2:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 4:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.BattleResultRewardModification)(this)).ResultType.GetHashCode()));
					goto IL_008e;
				case 5:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					{
						num2 = 1;
						if (((Cfg.Commoneffect.BattleResultRewardModification)(this)).ResultType != global::Cfg.Dungeonconf.EBattleResultType.NotCare)
						{
							num = 4;
							continue;
						}
						goto IL_008e;
					}
					IL_008e:
					num = 0;
					continue;
					IL_0083:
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
						goto __obf_state_1113_default;
			__obf_state_1113_1:
				if (((Cfg.Commoneffect.BattleResultRewardModification)(this)).RewardType != global::Cfg.Cultivation.ERewardType.Fans)
				{
					goto __obf_state_1113_2;
				}
				goto IL_0026;
			__obf_state_1113_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoneffect.BattleResultRewardModification)(this)).ResultType));
				goto IL_00af;
			__obf_state_1113_default:
				if (((Cfg.Commoneffect.BattleResultRewardModification)(this)).ResultType != global::Cfg.Dungeonconf.EBattleResultType.NotCare)
				{
					goto __obf_state_1113_5;
				}
				goto IL_00af;
			__obf_state_1113_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoneffect.BattleResultRewardModification)(this)).RewardType));
				goto IL_0026;
			__obf_state_1113_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1113_0:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_1113_4;
					}
					return;
				}
			IL_0026:
				goto __obf_state_1113_0;
			IL_00af:
				goto __obf_state_1113_1;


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
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoneffect.BattleResultRewardModification)(this)).RewardType))));
					goto IL_0059;
				case 1:
					if (((Cfg.Commoneffect.BattleResultRewardModification)(this)).RewardType != global::Cfg.Cultivation.ERewardType.Fans)
					{
						num = 2;
						continue;
					}
					goto IL_0059;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoneffect.BattleResultRewardModification)(this)).ResultType))));
					goto IL_0049;
				default:
					{
						num2 = 0;
						if (((Cfg.Commoneffect.BattleResultRewardModification)(this)).ResultType != global::Cfg.Dungeonconf.EBattleResultType.NotCare)
						{
							num = 5;
							continue;
						}
						goto IL_0049;
					}
					IL_0049:
					num = 1;
					continue;
					IL_0059:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(BattleResultRewardModification other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1114_default;
			__obf_state_1114_3:
				((Cfg.Commoneffect.BattleResultRewardModification)(this)).RewardType = (Cfg.Cultivation.ERewardType)((int)((Cfg.Commoneffect.BattleResultRewardModification)(other)).RewardType);
				goto IL_0058;
			__obf_state_1114_4:
				if (((Cfg.Commoneffect.BattleResultRewardModification)(other)).RewardType != global::Cfg.Cultivation.ERewardType.Fans)
				{
					goto __obf_state_1114_3;
				}
				goto IL_0058;
			__obf_state_1114_0:
				((Cfg.Commoneffect.BattleResultRewardModification)(this)).ResultType = (Cfg.Dungeonconf.EBattleResultType)((int)((Cfg.Commoneffect.BattleResultRewardModification)(other)).ResultType);
				goto IL_0087;
			__obf_state_1114_default:
				if (((Cfg.Commoneffect.BattleResultRewardModification)(other)).ResultType != global::Cfg.Dungeonconf.EBattleResultType.NotCare)
				{
					goto __obf_state_1114_0;
				}
				goto IL_0087;
			__obf_state_1114_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0087:
				goto __obf_state_1114_4;
			IL_0058:
				goto __obf_state_1114_1;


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
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					default:
						num = ((num2 == (uint)8) ? 4 : 0);
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						num = ((num2 != (uint)16) ? 5 : 2);
						continue;
					case 2:
						((Cfg.Commoneffect.BattleResultRewardModification)(this)).RewardType = (Cfg.Cultivation.ERewardType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 4:
						((Cfg.Commoneffect.BattleResultRewardModification)(this)).ResultType = (Cfg.Dungeonconf.EBattleResultType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					}
					break;
				}
			}
		}
	}
}
