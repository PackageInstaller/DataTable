namespace Vcm.Protocol
{
	public sealed class BattleSettleInfo : IMessage<BattleSettleInfo>, IMessage, IEquatable<BattleSettleInfo>, IDeepCloneable<BattleSettleInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<BattleSettleInfo> _parser = new MessageParser<BattleSettleInfo>(() => new BattleSettleInfo());

		private UnknownFieldSet _unknownFields;

		public const int DungeonIdFieldNumber = 1;

		private int dungeonId_;

		public const int RemainTimesFieldNumber = 2;

		private int remainTimes_;

		public const int RewardPointsFieldNumber = 3;

		private int rewardPoints_;

		public const int FansFieldNumber = 6;

		private int fans_;

		public const int UnlockShopLevelFieldNumber = 7;

		private int unlockShopLevel_;

		public const int ChangePressureFieldNumber = 8;

		private int changePressure_;

		public const int ScoreFieldNumber = 9;

		private int score_;

		public const int ScoreDeltaFieldNumber = 10;

		private int scoreDelta_;

		public const int CharacterSettleInfoListFieldNumber = 11;

		private static readonly FieldCodec<CharacterSettleInfo> _repeated_characterSettleInfoList_codec = FieldCodec.ForMessage(((uint)90), (MessageParser<CharacterSettleInfo>)(CharacterSettleInfo.Parser));

		private readonly RepeatedField<CharacterSettleInfo> characterSettleInfoList_ = new RepeatedField<CharacterSettleInfo>();

		public const int CharacterSettleListFieldNumber = 14;

		private static readonly FieldCodec<NightBattleSettleCharacterInfoMsg> _repeated_characterSettleList_codec = FieldCodec.ForMessage(((uint)(114)), (MessageParser<NightBattleSettleCharacterInfoMsg>)(NightBattleSettleCharacterInfoMsg.Parser));

		private readonly RepeatedField<NightBattleSettleCharacterInfoMsg> characterSettleList_ = new RepeatedField<NightBattleSettleCharacterInfoMsg>();

		public const int TeamSettleInfoFieldNumber = 15;

		private static readonly FieldCodec<TeamSettleInfo> _repeated_teamSettleInfo_codec = FieldCodec.ForMessage(((uint)(122)), (MessageParser<TeamSettleInfo>)(TeamSettleInfo.Parser));

		private readonly RepeatedField<TeamSettleInfo> teamSettleInfo_ = new RepeatedField<TeamSettleInfo>();

		public const int MatchResultFieldNumber = 21;

		private int matchResult_;

		public const int IsFinalScoreMatchFieldNumber = 22;

		private int isFinalScoreMatch_;

		public const int IsPromotionPassFieldNumber = 23;

		private int isPromotionPass_;

		public const int PromotionThresholdFieldNumber = 24;

		private int promotionThreshold_;

		[DebuggerNonUserCode]
		public static MessageParser<BattleSettleInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[120];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => BattleSettleInfo.Descriptor;

		[DebuggerNonUserCode]
		public int DungeonId
		{
			get
			{
				return dungeonId_;
			}
			set
			{
				dungeonId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RemainTimes
		{
			get
			{
				return remainTimes_;
			}
			set
			{
				remainTimes_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RewardPoints
		{
			get
			{
				return rewardPoints_;
			}
			set
			{
				rewardPoints_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Fans
		{
			get
			{
				return fans_;
			}
			set
			{
				fans_ = value;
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
		public int Score
		{
			get
			{
				return score_;
			}
			set
			{
				score_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScoreDelta
		{
			get
			{
				return scoreDelta_;
			}
			set
			{
				scoreDelta_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<CharacterSettleInfo> CharacterSettleInfoList => characterSettleInfoList_;

		[DebuggerNonUserCode]
		public RepeatedField<NightBattleSettleCharacterInfoMsg> CharacterSettleList => characterSettleList_;

		[DebuggerNonUserCode]
		public RepeatedField<TeamSettleInfo> TeamSettleInfo => teamSettleInfo_;

		[DebuggerNonUserCode]
		public int MatchResult
		{
			get
			{
				return matchResult_;
			}
			set
			{
				matchResult_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int IsFinalScoreMatch
		{
			get
			{
				return isFinalScoreMatch_;
			}
			set
			{
				isFinalScoreMatch_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int IsPromotionPass
		{
			get
			{
				return isPromotionPass_;
			}
			set
			{
				isPromotionPass_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int PromotionThreshold
		{
			get
			{
				return promotionThreshold_;
			}
			set
			{
				promotionThreshold_ = value;
			}
		}

		[DebuggerNonUserCode]
		public BattleSettleInfo()
		{
		}

		[DebuggerNonUserCode]
		public BattleSettleInfo(BattleSettleInfo other)
			: this()
		{
			dungeonId_ = other.dungeonId_;
			remainTimes_ = other.remainTimes_;
			rewardPoints_ = other.rewardPoints_;
			fans_ = other.fans_;
			unlockShopLevel_ = other.unlockShopLevel_;
			changePressure_ = other.changePressure_;
			score_ = other.score_;
			scoreDelta_ = other.scoreDelta_;
			characterSettleInfoList_ = ((RepeatedField<CharacterSettleInfo>)(other.characterSettleInfoList_)).Clone();
			characterSettleList_ = ((RepeatedField<NightBattleSettleCharacterInfoMsg>)(other.characterSettleList_)).Clone();
			teamSettleInfo_ = ((RepeatedField<TeamSettleInfo>)(other.teamSettleInfo_)).Clone();
			matchResult_ = other.matchResult_;
			isFinalScoreMatch_ = other.isFinalScoreMatch_;
			isPromotionPass_ = other.isPromotionPass_;
			promotionThreshold_ = other.promotionThreshold_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public BattleSettleInfo Clone()
		{
			return new BattleSettleInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((BattleSettleInfo)(this)).Equals((BattleSettleInfo)(other as BattleSettleInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(BattleSettleInfo other)
		{
			int num = ((other == null) ? 26 : 33);
			while (true)
			{
				switch (num)
				{
				case 18:
					num = ((((BattleSettleInfo)(this)).Fans != ((BattleSettleInfo)(other)).Fans) ? 25 : 9);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 19:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((((BattleSettleInfo)(this)).RewardPoints == ((BattleSettleInfo)(other)).RewardPoints) ? 18 : 21);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 29:
					num = (((RepeatedField<NightBattleSettleCharacterInfoMsg>)(characterSettleList_)).Equals((RepeatedField<NightBattleSettleCharacterInfoMsg>)(other.characterSettleList_)) ? 28 : 5);
					break;
				case 9:
					num = ((((BattleSettleInfo)(this)).UnlockShopLevel == ((BattleSettleInfo)(other)).UnlockShopLevel) ? 30 : 12);
					break;
				case 6:
					return (byte)(0) != 0;
				case 3:
					num = ((((BattleSettleInfo)(this)).ScoreDelta == ((BattleSettleInfo)(other)).ScoreDelta) ? 24 : 32);
					break;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)(0) != 0;
				case 24:
					num = ((!((RepeatedField<CharacterSettleInfo>)(characterSettleInfoList_)).Equals((RepeatedField<CharacterSettleInfo>)(other.characterSettleInfoList_))) ? 0 : 29);
					break;
				case 32:
					return (byte)(0) != 0;
				case 28:
					num = ((!((RepeatedField<TeamSettleInfo>)(teamSettleInfo_)).Equals((RepeatedField<TeamSettleInfo>)(other.teamSettleInfo_))) ? 7 : 15);
					break;
				case 10:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 31:
					return (byte)(0) != 0;
				case 17:
					return (byte)(0) != 0;
				case 16:
					num = ((((BattleSettleInfo)(this)).Score == ((BattleSettleInfo)(other)).Score) ? 3 : 23);
					break;
				case 15:
					num = ((((BattleSettleInfo)(this)).MatchResult == ((BattleSettleInfo)(other)).MatchResult) ? 20 : 17);
					break;
				case 23:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 30:
					num = ((((BattleSettleInfo)(this)).ChangePressure == ((BattleSettleInfo)(other)).ChangePressure) ? 16 : 31);
					break;
				case 4:
					num = ((((BattleSettleInfo)(this)).RemainTimes != ((BattleSettleInfo)(other)).RemainTimes) ? 10 : 1);
					break;
				case 27:
					num = ((((BattleSettleInfo)(this)).DungeonId != ((BattleSettleInfo)(other)).DungeonId) ? 13 : 4);
					break;
				case 2:
					num = ((((BattleSettleInfo)(this)).PromotionThreshold != ((BattleSettleInfo)(other)).PromotionThreshold) ? 11 : 8);
					break;
				case 25:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 20:
					num = ((((BattleSettleInfo)(this)).IsFinalScoreMatch != ((BattleSettleInfo)(other)).IsFinalScoreMatch) ? 19 : 14);
					break;
				case 14:
					num = ((((BattleSettleInfo)(this)).IsPromotionPass != ((BattleSettleInfo)(other)).IsPromotionPass) ? 6 : 2);
					break;
				case 11:
					return (byte)(0) != 0;
				case 12:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 22:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 21:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 33:
					num = ((other == this) ? 22 : 27);
					break;
				case 8:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 20;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((BattleSettleInfo)(this)).PromotionThreshold != 0)
					{
						num = 6;
						continue;
					}
					goto IL_030c;
				case 2:
					num2 ^= ((BattleSettleInfo)(this)).ChangePressure.GetHashCode();
					goto IL_0361;
				case 7:
					if (((BattleSettleInfo)(this)).RewardPoints != 0)
					{
						num = 3;
						continue;
					}
					goto IL_02ba;
				case 6:
					num2 ^= ((BattleSettleInfo)(this)).PromotionThreshold.GetHashCode();
					goto IL_030c;
				case 14:
					if (((BattleSettleInfo)(this)).ScoreDelta != 0)
					{
						num = 25;
						continue;
					}
					goto IL_0079;
				case 10:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 4:
					num2 ^= ((BattleSettleInfo)(this)).UnlockShopLevel.GetHashCode();
					goto IL_02af;
				case 17:
					num2 ^= ((BattleSettleInfo)(this)).Score.GetHashCode();
					goto IL_0301;
				case 23:
					if (((BattleSettleInfo)(this)).UnlockShopLevel != 0)
					{
						num = 4;
						continue;
					}
					goto IL_02af;
				case 19:
					if (_unknownFields != null)
					{
						num = 10;
						continue;
					}
					break;
				case 5:
					if (((BattleSettleInfo)(this)).Fans != 0)
					{
						num = 18;
						continue;
					}
					goto IL_03f9;
				case 12:
					num2 = ExprUtility.Xor((num2), (((BattleSettleInfo)(this)).MatchResult.GetHashCode()));
					goto IL_0146;
				case 24:
					num2 ^= ((BattleSettleInfo)(this)).DungeonId.GetHashCode();
					goto IL_0382;
				case 9:
					if (((BattleSettleInfo)(this)).Score != 0)
					{
						num = 17;
						continue;
					}
					goto IL_0301;
				case 8:
					num2 ^= ((BattleSettleInfo)(this)).IsFinalScoreMatch.GetHashCode();
					goto IL_0292;
				case 25:
					num2 ^= ((BattleSettleInfo)(this)).ScoreDelta.GetHashCode();
					goto IL_0079;
				case 13:
					if (((BattleSettleInfo)(this)).IsFinalScoreMatch != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0292;
				case 1:
					if (((BattleSettleInfo)(this)).RemainTimes != 0)
					{
						num = 21;
						continue;
					}
					goto IL_01a7;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((BattleSettleInfo)(this)).DungeonId != 0)
					{
						num = 24;
						continue;
					}
					goto IL_0382;
				case 11:
					num2 ^= characterSettleInfoList_.GetHashCode();
					num2 ^= characterSettleList_.GetHashCode();
					num2 ^= teamSettleInfo_.GetHashCode();
					if (((BattleSettleInfo)(this)).MatchResult != 0)
					{
						num = 12;
						continue;
					}
					goto IL_0146;
				case 22:
					num2 ^= ((BattleSettleInfo)(this)).IsPromotionPass.GetHashCode();
					goto IL_0377;
				case 16:
					if (((BattleSettleInfo)(this)).ChangePressure != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0361;
				case 15:
					if (((BattleSettleInfo)(this)).IsPromotionPass != 0)
					{
						num = 22;
						continue;
					}
					goto IL_0377;
				case 18:
					num2 ^= ((BattleSettleInfo)(this)).Fans.GetHashCode();
					goto IL_03f9;
				case 21:
					num2 ^= ((BattleSettleInfo)(this)).RemainTimes.GetHashCode();
					goto IL_01a7;
				case 3:
					{
						num2 = ExprUtility.Xor((num2), (((BattleSettleInfo)(this)).RewardPoints.GetHashCode()));
						goto IL_02ba;
					}
					IL_0377:
					num = 0;
					continue;
					IL_0079:
					num = 11;
					continue;
					IL_01a7:
					num = 7;
					continue;
					IL_0292:
					num = 15;
					continue;
					IL_030c:
					num = 19;
					continue;
					IL_0382:
					num = 1;
					continue;
					IL_0146:
					num = 13;
					continue;
					IL_02ba:
					num = 5;
					continue;
					IL_03f9:
					num = 23;
					continue;
					IL_0361:
					num = 9;
					continue;
					IL_0301:
					num = 14;
					continue;
					IL_02af:
					num = 16;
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
						goto __obf_state_239_default;
			__obf_state_239_22:
				if (((BattleSettleInfo)(this)).RewardPoints != 0)
				{
					goto __obf_state_239_25;
				}
				goto IL_00ec;
			__obf_state_239_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((BattleSettleInfo)(this)).RemainTimes));
				goto IL_02bb;
			__obf_state_239_14:
				if (_unknownFields != null)
				{
					goto __obf_state_239_5;
				}
				return;
			__obf_state_239_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(168))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((BattleSettleInfo)(this)).MatchResult));
				goto IL_01a0;
			__obf_state_239_default:
				if (((BattleSettleInfo)(this)).DungeonId != 0)
				{
					goto __obf_state_239_17;
				}
				goto IL_01b6;
			__obf_state_239_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)192)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((BattleSettleInfo)(this)).PromotionThreshold));
				goto IL_01e8;
			__obf_state_239_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((BattleSettleInfo)(this)).ScoreDelta));
				goto IL_00d1;
			__obf_state_239_10:
				if (((BattleSettleInfo)(this)).IsFinalScoreMatch != 0)
				{
					goto __obf_state_239_0;
				}
				goto IL_029b;
			__obf_state_239_23:
				if (((BattleSettleInfo)(this)).UnlockShopLevel != 0)
				{
					goto __obf_state_239_21;
				}
				goto IL_025f;
			__obf_state_239_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((BattleSettleInfo)(this)).Score));
				goto IL_04c3;
			__obf_state_239_17:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((BattleSettleInfo)(this)).DungeonId));
				goto IL_01b6;
			__obf_state_239_25:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((BattleSettleInfo)(this)).RewardPoints));
				goto IL_00ec;
			__obf_state_239_18:
				if (((BattleSettleInfo)(this)).ScoreDelta != 0)
				{
					goto __obf_state_239_2;
				}
				goto IL_00d1;
			__obf_state_239_19:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)184)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((BattleSettleInfo)(this)).IsPromotionPass));
				goto IL_03e6;
			__obf_state_239_11:
				if (((BattleSettleInfo)(this)).IsPromotionPass != 0)
				{
					goto __obf_state_239_19;
				}
				goto IL_03e6;
			__obf_state_239_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((BattleSettleInfo)(this)).ChangePressure));
				goto IL_0079;
			__obf_state_239_20:
				if (((BattleSettleInfo)(this)).RemainTimes != 0)
				{
					goto __obf_state_239_9;
				}
				goto IL_02bb;
			__obf_state_239_12:
				if (((BattleSettleInfo)(this)).ChangePressure != 0)
				{
					goto __obf_state_239_16;
				}
				goto IL_0079;
			__obf_state_239_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)176)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((BattleSettleInfo)(this)).IsFinalScoreMatch));
				goto IL_029b;
			__obf_state_239_3:
				if (((BattleSettleInfo)(this)).Score != 0)
				{
					goto __obf_state_239_8;
				}
				goto IL_04c3;
			__obf_state_239_4:
				((RepeatedField<CharacterSettleInfo>)(characterSettleInfoList_)).WriteTo(ref output, (FieldCodec<CharacterSettleInfo>)(_repeated_characterSettleInfoList_codec));
				((RepeatedField<NightBattleSettleCharacterInfoMsg>)(characterSettleList_)).WriteTo(ref output, (FieldCodec<NightBattleSettleCharacterInfoMsg>)(_repeated_characterSettleList_codec));
				((RepeatedField<TeamSettleInfo>)(teamSettleInfo_)).WriteTo(ref output, (FieldCodec<TeamSettleInfo>)(_repeated_teamSettleInfo_codec));
				if (((BattleSettleInfo)(this)).MatchResult != 0)
				{
					goto __obf_state_239_6;
				}
				goto IL_01a0;
			__obf_state_239_21:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((BattleSettleInfo)(this)).UnlockShopLevel));
				goto IL_025f;
			__obf_state_239_24:
				if (((BattleSettleInfo)(this)).Fans != 0)
				{
					goto __obf_state_239_13;
				}
				goto IL_0485;
			__obf_state_239_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_239_7:
				if (((BattleSettleInfo)(this)).PromotionThreshold != 0)
				{
					goto __obf_state_239_1;
				}
				goto IL_01e8;
			__obf_state_239_13:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((BattleSettleInfo)(this)).Fans));
					goto IL_0485;
				}
			IL_01e8:
				goto __obf_state_239_14;
			IL_0485:
				goto __obf_state_239_23;
			IL_01b6:
				goto __obf_state_239_20;
			IL_01a0:
				goto __obf_state_239_10;
			IL_0079:
				goto __obf_state_239_3;
			IL_03e6:
				goto __obf_state_239_7;
			IL_00ec:
				goto __obf_state_239_24;
			IL_04c3:
				goto __obf_state_239_18;
			IL_025f:
				goto __obf_state_239_12;
			IL_02bb:
				goto __obf_state_239_22;
			IL_029b:
				goto __obf_state_239_11;
			IL_00d1:
				goto __obf_state_239_4;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 25:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((BattleSettleInfo)(this)).ScoreDelta))));
					goto IL_00a8;
				case 15:
					if (((BattleSettleInfo)(this)).RewardPoints != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0176;
				case 11:
					if (((BattleSettleInfo)(this)).Fans != 0)
					{
						num = 13;
						continue;
					}
					goto IL_04dd;
				case 21:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 20:
					if (((BattleSettleInfo)(this)).ScoreDelta != 0)
					{
						num = 25;
						continue;
					}
					goto IL_00a8;
				case 18:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((BattleSettleInfo)(this)).DungeonId))));
					goto IL_01ab;
				case 23:
					if (((BattleSettleInfo)(this)).Score != 0)
					{
						num = 10;
						continue;
					}
					goto IL_00b3;
				case 16:
					if (((BattleSettleInfo)(this)).UnlockShopLevel != 0)
					{
						num = 19;
						continue;
					}
					goto IL_0477;
				case 8:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((BattleSettleInfo)(this)).IsPromotionPass));
					goto IL_02c9;
				case 24:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((BattleSettleInfo)(this)).PromotionThreshold));
					goto IL_01f9;
				case 10:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((BattleSettleInfo)(this)).Score))));
					goto IL_00b3;
				default:
					num2 = 0;
					if (((BattleSettleInfo)(this)).DungeonId != 0)
					{
						num = 18;
						continue;
					}
					goto IL_01ab;
				case 4:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((BattleSettleInfo)(this)).MatchResult));
					goto IL_0282;
				case 17:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((BattleSettleInfo)(this)).RemainTimes));
					goto IL_0277;
				case 14:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeInt32Size((((BattleSettleInfo)(this)).IsFinalScoreMatch))));
					goto IL_04d2;
				case 2:
					num2 += ((RepeatedField<CharacterSettleInfo>)(characterSettleInfoList_)).CalculateSize((FieldCodec<CharacterSettleInfo>)(_repeated_characterSettleInfoList_codec));
					num2 = ExprUtility.Add((num2), (((RepeatedField<NightBattleSettleCharacterInfoMsg>)(characterSettleList_)).CalculateSize((FieldCodec<NightBattleSettleCharacterInfoMsg>)(_repeated_characterSettleList_codec))));
					num2 += ((RepeatedField<TeamSettleInfo>)(teamSettleInfo_)).CalculateSize((FieldCodec<TeamSettleInfo>)(_repeated_teamSettleInfo_codec));
					if (((BattleSettleInfo)(this)).MatchResult != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0282;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((BattleSettleInfo)(this)).RewardPoints));
					goto IL_0176;
				case 13:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((BattleSettleInfo)(this)).Fans));
					goto IL_04dd;
				case 22:
					if (((BattleSettleInfo)(this)).RemainTimes != 0)
					{
						num = 17;
						continue;
					}
					goto IL_0277;
				case 6:
					if (((BattleSettleInfo)(this)).ChangePressure != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0366;
				case 3:
					if (((BattleSettleInfo)(this)).IsFinalScoreMatch != 0)
					{
						num = 14;
						continue;
					}
					goto IL_04d2;
				case 12:
					if (((BattleSettleInfo)(this)).IsPromotionPass != 0)
					{
						num = 8;
						continue;
					}
					goto IL_02c9;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((BattleSettleInfo)(this)).ChangePressure));
					goto IL_0366;
				case 0:
					if (((BattleSettleInfo)(this)).PromotionThreshold != 0)
					{
						num = 24;
						continue;
					}
					goto IL_01f9;
				case 9:
					if (_unknownFields != null)
					{
						num = 21;
						continue;
					}
					break;
				case 19:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((BattleSettleInfo)(this)).UnlockShopLevel));
						goto IL_0477;
					}
					IL_01ab:
					num = 22;
					continue;
					IL_0176:
					num = 11;
					continue;
					IL_0366:
					num = 23;
					continue;
					IL_04d2:
					num = 12;
					continue;
					IL_0277:
					num = 15;
					continue;
					IL_0282:
					num = 3;
					continue;
					IL_04dd:
					num = 16;
					continue;
					IL_01f9:
					num = 9;
					continue;
					IL_02c9:
					num = 0;
					continue;
					IL_0477:
					num = 6;
					continue;
					IL_00a8:
					num = 2;
					continue;
					IL_00b3:
					num = 20;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(BattleSettleInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_240_default;
			__obf_state_240_0:
				((BattleSettleInfo)(this)).MatchResult = (((BattleSettleInfo)(other)).MatchResult);
				goto IL_03c5;
			__obf_state_240_23:
				if (((BattleSettleInfo)(other)).ChangePressure != 0)
				{
					goto __obf_state_240_10;
				}
				goto IL_037e;
			__obf_state_240_17:
				if (((BattleSettleInfo)(other)).UnlockShopLevel != 0)
				{
					goto __obf_state_240_9;
				}
				goto IL_0095;
			__obf_state_240_19:
				if (((BattleSettleInfo)(other)).PromotionThreshold != 0)
				{
					goto __obf_state_240_3;
				}
				goto IL_00e4;
			__obf_state_240_5:
				((RepeatedField<CharacterSettleInfo>)(characterSettleInfoList_)).Add((IEnumerable<CharacterSettleInfo>)(other.characterSettleInfoList_));
				((RepeatedField<NightBattleSettleCharacterInfoMsg>)(characterSettleList_)).Add((IEnumerable<NightBattleSettleCharacterInfoMsg>)(other.characterSettleList_));
				((RepeatedField<TeamSettleInfo>)(teamSettleInfo_)).Add((IEnumerable<TeamSettleInfo>)(other.teamSettleInfo_));
				if (((BattleSettleInfo)(other)).MatchResult != 0)
				{
					goto __obf_state_240_0;
				}
				goto IL_03c5;
			__obf_state_240_12:
				if (((BattleSettleInfo)(other)).Fans != 0)
				{
					goto __obf_state_240_1;
				}
				goto IL_0360;
			__obf_state_240_10:
				((BattleSettleInfo)(this)).ChangePressure = (((BattleSettleInfo)(other)).ChangePressure);
				goto IL_037e;
			__obf_state_240_1:
				((BattleSettleInfo)(this)).Fans = (((BattleSettleInfo)(other)).Fans);
				goto IL_0360;
			__obf_state_240_2:
				((BattleSettleInfo)(this)).Score = (((BattleSettleInfo)(other)).Score);
				goto IL_01e6;
			__obf_state_240_9:
				((BattleSettleInfo)(this)).UnlockShopLevel = (((BattleSettleInfo)(other)).UnlockShopLevel);
				goto IL_0095;
			__obf_state_240_22:
				if (((BattleSettleInfo)(other)).IsFinalScoreMatch != 0)
				{
					goto __obf_state_240_6;
				}
				goto IL_030f;
			__obf_state_240_13:
				((BattleSettleInfo)(this)).RemainTimes = (((BattleSettleInfo)(other)).RemainTimes);
				goto IL_0217;
			__obf_state_240_24:
				((BattleSettleInfo)(this)).DungeonId = (((BattleSettleInfo)(other)).DungeonId);
				goto IL_0176;
			__obf_state_240_20:
				((BattleSettleInfo)(this)).ScoreDelta = (((BattleSettleInfo)(other)).ScoreDelta);
				goto IL_02de;
			__obf_state_240_7:
				if (((BattleSettleInfo)(other)).Score != 0)
				{
					goto __obf_state_240_2;
				}
				goto IL_01e6;
			__obf_state_240_18:
				if (((BattleSettleInfo)(other)).IsPromotionPass != 0)
				{
					goto __obf_state_240_16;
				}
				goto IL_016b;
			__obf_state_240_15:
				if (((BattleSettleInfo)(other)).RewardPoints != 0)
				{
					goto __obf_state_240_21;
				}
				goto IL_019d;
			__obf_state_240_6:
				((BattleSettleInfo)(this)).IsFinalScoreMatch = (((BattleSettleInfo)(other)).IsFinalScoreMatch);
				goto IL_030f;
			__obf_state_240_21:
				((BattleSettleInfo)(this)).RewardPoints = (((BattleSettleInfo)(other)).RewardPoints);
				goto IL_019d;
			__obf_state_240_4:
				if (((BattleSettleInfo)(other)).RemainTimes != 0)
				{
					goto __obf_state_240_13;
				}
				goto IL_0217;
			__obf_state_240_3:
				((BattleSettleInfo)(this)).PromotionThreshold = (((BattleSettleInfo)(other)).PromotionThreshold);
				goto IL_00e4;
			__obf_state_240_16:
				((BattleSettleInfo)(this)).IsPromotionPass = (((BattleSettleInfo)(other)).IsPromotionPass);
				goto IL_016b;
			__obf_state_240_8:
				if (((BattleSettleInfo)(other)).ScoreDelta != 0)
				{
					goto __obf_state_240_20;
				}
				goto IL_02de;
			__obf_state_240_default:
				if (((BattleSettleInfo)(other)).DungeonId != 0)
				{
					goto __obf_state_240_24;
				}
				goto IL_0176;
			__obf_state_240_14:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_03c5:
				goto __obf_state_240_22;
			IL_037e:
				goto __obf_state_240_7;
			IL_00e4:
				goto __obf_state_240_14;
			IL_019d:
				goto __obf_state_240_12;
			IL_016b:
				goto __obf_state_240_19;
			IL_02de:
				goto __obf_state_240_5;
			IL_0176:
				goto __obf_state_240_4;
			IL_0217:
				goto __obf_state_240_15;
			IL_0095:
				goto __obf_state_240_23;
			IL_030f:
				goto __obf_state_240_18;
			IL_01e6:
				goto __obf_state_240_8;
			IL_0360:
				goto __obf_state_240_17;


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
				int num = 27;
				while (true)
				{
					switch (num)
					{
					case 14:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 16:
						num = ((num2 != (uint)(168)) ? 13 : 29);
						continue;
					case 27:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 37;
						continue;
					case 5:
						num = ((num2 > (uint)(24)) ? 3 : 18);
						continue;
					case 35:
						((BattleSettleInfo)(this)).ChangePressure = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 24:
						if (num2 != (uint)56)
						{
							goto IL_031c;
						}
						num = 0;
						continue;
					case 15:
						((BattleSettleInfo)(this)).IsFinalScoreMatch = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 17:
						((BattleSettleInfo)(this)).IsPromotionPass = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						num = ((num2 == (uint)80) ? 20 : 30);
						continue;
					case 13:
						if (num2 != (uint)176)
						{
							goto IL_031c;
						}
						num = 15;
						continue;
					case 25:
						num = ((num2 > (uint)176) ? 12 : 16);
						continue;
					case 19:
						num = ((num2 > (uint)90) ? 31 : 9);
						continue;
					case 6:
						((BattleSettleInfo)(this)).DungeonId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 26:
						((RepeatedField<NightBattleSettleCharacterInfoMsg>)(characterSettleList_)).AddEntriesFrom(ref input, (FieldCodec<NightBattleSettleCharacterInfoMsg>)(_repeated_characterSettleList_codec));
						break;
					case 2:
						num = ((num2 > (uint)(122)) ? 25 : 19);
						continue;
					case 29:
						((BattleSettleInfo)(this)).MatchResult = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 <= (uint)72) ? 5 : 2);
						continue;
					case 22:
						((BattleSettleInfo)(this)).RewardPoints = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						num = ((num2 > (uint)56) ? 11 : 33);
						continue;
					case 10:
						num = ((num2 != (uint)16) ? 8 : 7);
						continue;
					case 4:
						if (num2 == (uint)72)
						{
							num = 34;
							continue;
						}
						goto IL_031c;
					case 23:
						if (num2 != (uint)(122))
						{
							goto IL_031c;
						}
						num = 32;
						continue;
					case 1:
						((RepeatedField<CharacterSettleInfo>)(characterSettleInfoList_)).AddEntriesFrom(ref input, (FieldCodec<CharacterSettleInfo>)(_repeated_characterSettleInfoList_codec));
						break;
					case 21:
						if (num2 != (uint)192)
						{
							goto IL_031c;
						}
						num = 36;
						continue;
					case 33:
						num = ((num2 != (uint)ExprUtility.Xor((2107430259), (2107430211))) ? 24 : 28);
						continue;
					case 36:
						((BattleSettleInfo)(this)).PromotionThreshold = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 28:
						((BattleSettleInfo)(this)).Fans = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 18:
						num = ((num2 == (uint)8) ? 6 : 10);
						continue;
					case 0:
						((BattleSettleInfo)(this)).UnlockShopLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						if (num2 != (uint)(24))
						{
							goto IL_031c;
						}
						num = 22;
						continue;
					case 30:
						if (num2 != (uint)90)
						{
							goto IL_031c;
						}
						num = 1;
						continue;
					case 11:
						num = ((num2 == (uint)64) ? 35 : 4);
						continue;
					case 31:
						num = ((num2 != (uint)(114)) ? 23 : 26);
						continue;
					case 32:
						((RepeatedField<TeamSettleInfo>)(teamSettleInfo_)).AddEntriesFrom(ref input, (FieldCodec<TeamSettleInfo>)(_repeated_teamSettleInfo_codec));
						break;
					case 34:
						((BattleSettleInfo)(this)).Score = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 20:
						((BattleSettleInfo)(this)).ScoreDelta = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 12:
						num = ((num2 == (uint)184) ? 17 : 21);
						continue;
					case 7:
						{
							((BattleSettleInfo)(this)).RemainTimes = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_031c:
						num = 14;
						continue;
					}
					break;
				}
			}
		}
	}
}
