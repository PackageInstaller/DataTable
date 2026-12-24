namespace Cfg.Dungeonconf
{
	public sealed class PveReward : IMessage<PveReward>, IMessage, IEquatable<PveReward>, IDeepCloneable<PveReward>, IBufferMessage
	{
		private static readonly MessageParser<PveReward> _parser = new MessageParser<PveReward>(() => new PveReward());

		private UnknownFieldSet _unknownFields;

		public const int BattleResultFieldNumber = 1;

		private EBattleResultType battleResult_;

		public const int UnlockShopLevelFieldNumber = 2;

		private int unlockShopLevel_;

		public const int UseCharacterIDFieldNumber = 3;

		private int useCharacterID_;

		public const int AwardIDFieldNumber = 4;

		private int awardID_;

		public const int AwardCountFieldNumber = 5;

		private int awardCount_;

		public const int ChangePressureFieldNumber = 6;

		private int changePressure_;

		public const int RewardIDFieldNumber = 7;

		private int rewardID_;

		[DebuggerNonUserCode]
		public static MessageParser<PveReward> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgDungeonconfReflection.Descriptor)).MessageTypes[4];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => PveReward.Descriptor;

		[DebuggerNonUserCode]
		public EBattleResultType BattleResult
		{
			get
			{
				return battleResult_;
			}
			set
			{
				battleResult_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int UnlockShopLevel
		{
			get
			{
				return unlockShopLevel_;
			}
			set
			{
				unlockShopLevel_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int UseCharacterID
		{
			get
			{
				return useCharacterID_;
			}
			set
			{
				useCharacterID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int AwardID
		{
			get
			{
				return awardID_;
			}
			set
			{
				awardID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int AwardCount
		{
			get
			{
				return awardCount_;
			}
			set
			{
				awardCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ChangePressure
		{
			get
			{
				return changePressure_;
			}
			set
			{
				changePressure_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RewardID
		{
			get
			{
				return rewardID_;
			}
			set
			{
				rewardID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PveReward()
		{
		}

		[DebuggerNonUserCode]
		public PveReward(PveReward other)
			: this()
		{
			battleResult_ = other.battleResult_;
			unlockShopLevel_ = other.unlockShopLevel_;
			useCharacterID_ = other.useCharacterID_;
			awardID_ = other.awardID_;
			awardCount_ = other.awardCount_;
			changePressure_ = other.changePressure_;
			rewardID_ = other.rewardID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public PveReward Clone()
		{
			return new PveReward(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((PveReward)(this)).Equals((PveReward)(other as PveReward));
		}

		[DebuggerNonUserCode]
		public bool Equals(PveReward other)
		{
			int num = ((other == null) ? 14 : 12);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((((PveReward)(this)).UnlockShopLevel == ((PveReward)(other)).UnlockShopLevel) ? 11 : 2);
					break;
				case 9:
					return (byte)(0) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					num = ((((PveReward)(this)).UseCharacterID != ((PveReward)(other)).UseCharacterID) ? 3 : 16);
					break;
				case 16:
					num = ((((PveReward)(this)).AwardID == ((PveReward)(other)).AwardID) ? 6 : 5);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 12:
					num = ((other == this) ? 7 : 17);
					break;
				case 13:
					num = ((((PveReward)(this)).RewardID != ((PveReward)(other)).RewardID) ? 9 : 10);
					break;
				case 1:
					num = ((((PveReward)(this)).ChangePressure == ((PveReward)(other)).ChangePressure) ? 13 : 8);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					return (byte)(0) != 0;
				case 6:
					num = ((((PveReward)(this)).AwardCount == ((PveReward)(other)).AwardCount) ? 1 : 4);
					break;
				case 7:
					return (byte)(1) != 0;
				case 17:
					num = ((((PveReward)(this)).BattleResult == ((PveReward)(other)).BattleResult) ? 0 : 15);
					break;
				case 5:
					return (byte)(0) != 0;
				case 15:
					return (byte)(0) != 0;
				case 10:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					if (((PveReward)(this)).AwardID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_020c;
				case 3:
					if (((PveReward)(this)).UnlockShopLevel != 0)
					{
						num = 14;
						continue;
					}
					goto IL_01d6;
				case 13:
					if (((PveReward)(this)).UseCharacterID != 0)
					{
						num = 15;
						continue;
					}
					goto IL_0201;
				case 10:
					num2 ^= ((PveReward)(this)).ChangePressure.GetHashCode();
					goto IL_004e;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((PveReward)(this)).BattleResult != EBattleResultType.NotCare)
					{
						num = 12;
						continue;
					}
					goto IL_01c0;
				case 5:
					num2 ^= ((PveReward)(this)).RewardID.GetHashCode();
					goto IL_01cb;
				case 0:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 6:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 14:
					num2 ^= ((PveReward)(this)).UnlockShopLevel.GetHashCode();
					goto IL_01d6;
				case 1:
					num2 = ExprUtility.Xor((num2), (((PveReward)(this)).AwardID.GetHashCode()));
					goto IL_020c;
				case 12:
					num2 ^= ((PveReward)(this)).BattleResult.GetHashCode();
					goto IL_01c0;
				case 9:
					if (((PveReward)(this)).RewardID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_01cb;
				case 4:
					if (((PveReward)(this)).ChangePressure != 0)
					{
						num = 10;
						continue;
					}
					goto IL_004e;
				case 15:
					num2 = ExprUtility.Xor((num2), (((PveReward)(this)).UseCharacterID.GetHashCode()));
					goto IL_0201;
				case 11:
					if (((PveReward)(this)).AwardCount != 0)
					{
						num = 7;
						continue;
					}
					goto IL_011a;
				case 7:
					{
						num2 ^= ((PveReward)(this)).AwardCount.GetHashCode();
						goto IL_011a;
					}
					IL_011a:
					num = 4;
					continue;
					IL_0201:
					num = 8;
					continue;
					IL_020c:
					num = 11;
					continue;
					IL_01cb:
					num = 0;
					continue;
					IL_01d6:
					num = 13;
					continue;
					IL_01c0:
					num = 3;
					continue;
					IL_004e:
					num = 9;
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
						goto __obf_state_897_default;
			__obf_state_897_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PveReward)(this)).AwardID));
				goto IL_01fc;
			__obf_state_897_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PveReward)(this)).RewardID));
				goto IL_0275;
			__obf_state_897_8:
				if (((PveReward)(this)).AwardID != 0)
				{
					goto __obf_state_897_2;
				}
				goto IL_01fc;
			__obf_state_897_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PveReward)(this)).UnlockShopLevel));
				goto IL_0241;
			__obf_state_897_14:
				if (((PveReward)(this)).UnlockShopLevel != 0)
				{
					goto __obf_state_897_1;
				}
				goto IL_0241;
			__obf_state_897_5:
				if (((PveReward)(this)).UseCharacterID != 0)
				{
					goto __obf_state_897_15;
				}
				goto IL_0156;
			__obf_state_897_default:
				if (((PveReward)(this)).BattleResult != EBattleResultType.NotCare)
				{
					goto __obf_state_897_7;
				}
				goto IL_01e6;
			__obf_state_897_13:
				if (_unknownFields != null)
				{
					goto __obf_state_897_9;
				}
				return;
			__obf_state_897_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PveReward)(this)).UseCharacterID));
				goto IL_0156;
			__obf_state_897_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PveReward)(this)).AwardCount));
				goto IL_02b1;
			__obf_state_897_11:
				if (((PveReward)(this)).AwardCount != 0)
				{
					goto __obf_state_897_10;
				}
				goto IL_02b1;
			__obf_state_897_0:
				if (((PveReward)(this)).RewardID != 0)
				{
					goto __obf_state_897_3;
				}
				goto IL_0275;
			__obf_state_897_12:
				if (((PveReward)(this)).ChangePressure != 0)
				{
					goto __obf_state_897_4;
				}
				goto IL_013b;
			__obf_state_897_9:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_897_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PveReward)(this)).ChangePressure));
				goto IL_013b;
			__obf_state_897_7:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((PveReward)(this)).BattleResult));
					goto IL_01e6;
				}
			IL_013b:
				goto __obf_state_897_0;
			IL_0241:
				goto __obf_state_897_5;
			IL_02b1:
				goto __obf_state_897_12;
			IL_01fc:
				goto __obf_state_897_11;
			IL_01e6:
				goto __obf_state_897_14;
			IL_0275:
				goto __obf_state_897_13;
			IL_0156:
				goto __obf_state_897_8;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 13;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 15:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((PveReward)(this)).BattleResult))));
					goto IL_01ea;
				case 14:
					if (((PveReward)(this)).RewardID != 0)
					{
						num = 10;
						continue;
					}
					goto IL_020d;
				case 10:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((PveReward)(this)).RewardID))));
					goto IL_020d;
				case 12:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((PveReward)(this)).UseCharacterID))));
					goto IL_0274;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					if (((PveReward)(this)).UseCharacterID != 0)
					{
						num = 12;
						continue;
					}
					goto IL_0274;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((PveReward)(this)).AwardID));
					goto IL_0218;
				case 5:
					if (((PveReward)(this)).UnlockShopLevel != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0269;
				case 7:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((PveReward)(this)).AwardCount))))));
					goto IL_00fc;
				case 9:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((PveReward)(this)).BattleResult != EBattleResultType.NotCare)
					{
						num = 15;
						continue;
					}
					goto IL_01ea;
				case 11:
					if (((PveReward)(this)).AwardCount != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00fc;
				case 6:
					if (((PveReward)(this)).AwardID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0218;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((PveReward)(this)).ChangePressure));
					goto IL_0192;
				case 4:
					if (((PveReward)(this)).ChangePressure != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0192;
				case 8:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((PveReward)(this)).UnlockShopLevel))))));
						goto IL_0269;
					}
					IL_0192:
					num = 14;
					continue;
					IL_0274:
					num = 6;
					continue;
					IL_01ea:
					num = 5;
					continue;
					IL_00fc:
					num = 4;
					continue;
					IL_020d:
					num = 9;
					continue;
					IL_0269:
					num = 0;
					continue;
					IL_0218:
					num = 11;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PveReward other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_898_default;
			__obf_state_898_2:
				((PveReward)(this)).AwardCount = (((PveReward)(other)).AwardCount);
				goto IL_01c2;
			__obf_state_898_13:
				((PveReward)(this)).UnlockShopLevel = (((PveReward)(other)).UnlockShopLevel);
				goto IL_013d;
			__obf_state_898_1:
				if (((PveReward)(other)).AwardCount != 0)
				{
					goto __obf_state_898_2;
				}
				goto IL_01c2;
			__obf_state_898_4:
				if (((PveReward)(other)).AwardID != 0)
				{
					goto __obf_state_898_5;
				}
				goto IL_00d1;
			__obf_state_898_9:
				if (((PveReward)(other)).UseCharacterID != 0)
				{
					goto __obf_state_898_8;
				}
				goto IL_00bb;
			__obf_state_898_12:
				((PveReward)(this)).BattleResult = (Cfg.Dungeonconf.EBattleResultType)((int)((PveReward)(other)).BattleResult);
				goto IL_00fd;
			__obf_state_898_6:
				if (((PveReward)(other)).ChangePressure != 0)
				{
					goto __obf_state_898_14;
				}
				goto IL_00c6;
			__obf_state_898_10:
				if (((PveReward)(other)).UnlockShopLevel != 0)
				{
					goto __obf_state_898_13;
				}
				goto IL_013d;
			__obf_state_898_14:
				((PveReward)(this)).ChangePressure = (((PveReward)(other)).ChangePressure);
				goto IL_00c6;
			__obf_state_898_8:
				((PveReward)(this)).UseCharacterID = (((PveReward)(other)).UseCharacterID);
				goto IL_00bb;
			__obf_state_898_5:
				((PveReward)(this)).AwardID = (((PveReward)(other)).AwardID);
				goto IL_00d1;
			__obf_state_898_7:
				((PveReward)(this)).RewardID = (((PveReward)(other)).RewardID);
				goto IL_0189;
			__obf_state_898_default:
				if (((PveReward)(other)).BattleResult != EBattleResultType.NotCare)
				{
					goto __obf_state_898_12;
				}
				goto IL_00fd;
			__obf_state_898_0:
				if (((PveReward)(other)).RewardID != 0)
				{
					goto __obf_state_898_7;
				}
				goto IL_0189;
			__obf_state_898_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00d1:
				goto __obf_state_898_1;
			IL_0189:
				goto __obf_state_898_3;
			IL_01c2:
				goto __obf_state_898_6;
			IL_00c6:
				goto __obf_state_898_0;
			IL_00fd:
				goto __obf_state_898_10;
			IL_013d:
				goto __obf_state_898_9;
			IL_00bb:
				goto __obf_state_898_4;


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
					case 12:
						((PveReward)(this)).ChangePressure = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 13:
						num = ((num2 != (uint)16) ? 4 : 0);
						continue;
					case 6:
						num = ((num2 > (uint)ExprUtility.Add((878968331), (-878968291))) ? 11 : 16);
						continue;
					case 1:
						((PveReward)(this)).RewardID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 15:
						if (num2 == (uint)56)
						{
							num = 1;
							continue;
						}
						goto IL_006e;
					default:
						num = ((num2 <= (uint)(24)) ? 7 : 6);
						continue;
					case 4:
						if (num2 == (uint)(24))
						{
							num = 10;
							continue;
						}
						goto IL_006e;
					case 8:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 5:
						if (num2 == (uint)ExprUtility.Add((878968331), (-878968291)))
						{
							num = 9;
							continue;
						}
						goto IL_006e;
					case 10:
						((PveReward)(this)).UseCharacterID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 17:
						((PveReward)(this)).AwardID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						((PveReward)(this)).UnlockShopLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						num = ((num2 == (uint)8) ? 14 : 13);
						continue;
					case 11:
						num = ((num2 == (uint)ExprUtility.Xor((2107430259), (2107430211))) ? 12 : 15);
						continue;
					case 14:
						((PveReward)(this)).BattleResult = (Cfg.Dungeonconf.EBattleResultType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 9:
						((PveReward)(this)).AwardCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 16:
						{
							num = ((num2 == (uint)32) ? 17 : 5);
							continue;
						}
						IL_006e:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
