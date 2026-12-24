namespace Cfg.Commoneffect
{
	public sealed class BattleResultExtraChessCard : IMessage<BattleResultExtraChessCard>, IMessage, IEquatable<BattleResultExtraChessCard>, IDeepCloneable<BattleResultExtraChessCard>, IBufferMessage
	{
		private static readonly MessageParser<BattleResultExtraChessCard> _parser = new MessageParser<BattleResultExtraChessCard>(() => new BattleResultExtraChessCard());

		private UnknownFieldSet _unknownFields;

		public const int ResultTypeFieldNumber = 1;

		private global::Cfg.Dungeonconf.EBattleResultType resultType_;

		public const int RewardIdFieldNumber = 2;

		private int rewardId_;

		public const int CountFieldNumber = 3;

		private int count_;

		[DebuggerNonUserCode]
		public static MessageParser<BattleResultExtraChessCard> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-1358065151), (-1358065105))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.BattleResultExtraChessCard.Descriptor;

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
		public int Count
		{
			get
			{
				return count_;
			}
			set
			{
				count_ = value;
			}
		}

		[DebuggerNonUserCode]
		public BattleResultExtraChessCard()
		{
		}

		[DebuggerNonUserCode]
		public BattleResultExtraChessCard(BattleResultExtraChessCard other)
			: this()
		{
			resultType_ = other.resultType_;
			rewardId_ = other.rewardId_;
			count_ = other.count_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public BattleResultExtraChessCard Clone()
		{
			return new BattleResultExtraChessCard(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.BattleResultExtraChessCard)(this)).Equals((Cfg.Commoneffect.BattleResultExtraChessCard)(other as BattleResultExtraChessCard));
		}

		[DebuggerNonUserCode]
		public bool Equals(BattleResultExtraChessCard other)
		{
			int num = ((other != null) ? 4 : 9);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((((Cfg.Commoneffect.BattleResultExtraChessCard)(this)).ResultType == ((Cfg.Commoneffect.BattleResultExtraChessCard)(other)).ResultType) ? 8 : 6);
					break;
				case 5:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 7:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					num = ((((Cfg.Commoneffect.BattleResultExtraChessCard)(this)).Count != ((Cfg.Commoneffect.BattleResultExtraChessCard)(other)).Count) ? 5 : 2);
					break;
				case 8:
					num = ((((Cfg.Commoneffect.BattleResultExtraChessCard)(this)).RewardId != ((Cfg.Commoneffect.BattleResultExtraChessCard)(other)).RewardId) ? 0 : 1);
					break;
				case 6:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 4:
					num = ((other != this) ? 3 : 7);
					break;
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
				case 3:
					if (((Cfg.Commoneffect.BattleResultExtraChessCard)(this)).Count != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0102;
				case 4:
					num2 ^= ((Cfg.Commoneffect.BattleResultExtraChessCard)(this)).ResultType.GetHashCode();
					goto IL_009e;
				case 6:
					if (((Cfg.Commoneffect.BattleResultExtraChessCard)(this)).RewardId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_010d;
				default:
					num2 = 1;
					if (((Cfg.Commoneffect.BattleResultExtraChessCard)(this)).ResultType != global::Cfg.Dungeonconf.EBattleResultType.NotCare)
					{
						num = 4;
						continue;
					}
					goto IL_009e;
				case 7:
					num2 ^= ((Cfg.Commoneffect.BattleResultExtraChessCard)(this)).Count.GetHashCode();
					goto IL_0102;
				case 0:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.BattleResultExtraChessCard)(this)).RewardId.GetHashCode()));
					goto IL_010d;
				case 2:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_009e:
					num = 6;
					continue;
					IL_0102:
					num = 0;
					continue;
					IL_010d:
					num = 3;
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
						goto __obf_state_1115_default;
			__obf_state_1115_4:
				if (((Cfg.Commoneffect.BattleResultExtraChessCard)(this)).Count != 0)
				{
					goto __obf_state_1115_7;
				}
				goto IL_013c;
			__obf_state_1115_2:
				if (_unknownFields != null)
				{
					goto __obf_state_1115_6;
				}
				return;
			__obf_state_1115_6:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1115_default:
				if (((Cfg.Commoneffect.BattleResultExtraChessCard)(this)).ResultType != global::Cfg.Dungeonconf.EBattleResultType.NotCare)
				{
					goto __obf_state_1115_3;
				}
				goto IL_0058;
			__obf_state_1115_0:
				if (((Cfg.Commoneffect.BattleResultExtraChessCard)(this)).RewardId != 0)
				{
					goto __obf_state_1115_1;
				}
				goto IL_0050;
			__obf_state_1115_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.BattleResultExtraChessCard)(this)).RewardId));
				goto IL_0050;
			__obf_state_1115_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoneffect.BattleResultExtraChessCard)(this)).ResultType));
				goto IL_0058;
			__obf_state_1115_7:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.BattleResultExtraChessCard)(this)).Count));
					goto IL_013c;
				}
			IL_013c:
				goto __obf_state_1115_2;
			IL_0050:
				goto __obf_state_1115_4;
			IL_0058:
				goto __obf_state_1115_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (((Cfg.Commoneffect.BattleResultExtraChessCard)(this)).Count != 0)
					{
						num = 4;
						continue;
					}
					goto IL_010a;
				case 1:
					if (((Cfg.Commoneffect.BattleResultExtraChessCard)(this)).RewardId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_004b;
				default:
					num2 = 0;
					if (((Cfg.Commoneffect.BattleResultExtraChessCard)(this)).ResultType != global::Cfg.Dungeonconf.EBattleResultType.NotCare)
					{
						num = 7;
						continue;
					}
					goto IL_0120;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 7:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoneffect.BattleResultExtraChessCard)(this)).ResultType));
					goto IL_0120;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.BattleResultExtraChessCard)(this)).Count));
					goto IL_010a;
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.BattleResultExtraChessCard)(this)).RewardId))));
						goto IL_004b;
					}
					IL_004b:
					num = 6;
					continue;
					IL_0120:
					num = 1;
					continue;
					IL_010a:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(BattleResultExtraChessCard other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1116_default;
			__obf_state_1116_5:
				((Cfg.Commoneffect.BattleResultExtraChessCard)(this)).RewardId = (((Cfg.Commoneffect.BattleResultExtraChessCard)(other)).RewardId);
				goto IL_005c;
			__obf_state_1116_0:
				((Cfg.Commoneffect.BattleResultExtraChessCard)(this)).Count = (((Cfg.Commoneffect.BattleResultExtraChessCard)(other)).Count);
				goto IL_0054;
			__obf_state_1116_2:
				((Cfg.Commoneffect.BattleResultExtraChessCard)(this)).ResultType = (Cfg.Dungeonconf.EBattleResultType)((int)((Cfg.Commoneffect.BattleResultExtraChessCard)(other)).ResultType);
				goto IL_00a3;
			__obf_state_1116_default:
				if (((Cfg.Commoneffect.BattleResultExtraChessCard)(other)).ResultType != global::Cfg.Dungeonconf.EBattleResultType.NotCare)
				{
					goto __obf_state_1116_2;
				}
				goto IL_00a3;
			__obf_state_1116_1:
				if (((Cfg.Commoneffect.BattleResultExtraChessCard)(other)).RewardId != 0)
				{
					goto __obf_state_1116_5;
				}
				goto IL_005c;
			__obf_state_1116_3:
				if (((Cfg.Commoneffect.BattleResultExtraChessCard)(other)).Count != 0)
				{
					goto __obf_state_1116_0;
				}
				goto IL_0054;
			__obf_state_1116_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0054:
				goto __obf_state_1116_6;
			IL_005c:
				goto __obf_state_1116_3;
			IL_00a3:
				goto __obf_state_1116_1;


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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 3:
						num = ((num2 != (uint)16) ? 5 : 0);
						continue;
					case 0:
						((Cfg.Commoneffect.BattleResultExtraChessCard)(this)).RewardId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 7 : 4);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					default:
						num = ((num2 != (uint)8) ? 3 : 6);
						continue;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						((Cfg.Commoneffect.BattleResultExtraChessCard)(this)).Count = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						((Cfg.Commoneffect.BattleResultExtraChessCard)(this)).ResultType = (Cfg.Dungeonconf.EBattleResultType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					}
					break;
				}
			}
		}
	}
}
