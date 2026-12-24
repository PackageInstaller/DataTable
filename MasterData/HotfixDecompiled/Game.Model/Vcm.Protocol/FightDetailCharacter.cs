namespace Vcm.Protocol
{
	public sealed class FightDetailCharacter : IMessage<FightDetailCharacter>, IMessage, IEquatable<FightDetailCharacter>, IDeepCloneable<FightDetailCharacter>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<FightDetailCharacter> _parser = new MessageParser<FightDetailCharacter>(() => new FightDetailCharacter());

		private UnknownFieldSet _unknownFields;

		public const int CharacterIdFieldNumber = 1;

		private int characterId_;

		public const int RemainStressFieldNumber = 3;

		private int remainStress_;

		public const int OutputDamageFieldNumber = 4;

		private int outputDamage_;

		public const int SufferDamageFieldNumber = 5;

		private int sufferDamage_;

		public const int HitCntFieldNumber = 6;

		private int hitCnt_;

		public const int SkillUseCntFieldNumber = 7;

		private int skillUseCnt_;

		public const int HealHpFieldNumber = 8;

		private int healHp_;

		public const int MaxOneDamageFieldNumber = 9;

		private int maxOneDamage_;

		public const int StyleIdFieldNumber = 10;

		private int styleId_;

		public const int CharacterRoundListFieldNumber = 11;

		private static readonly FieldCodec<FightDetailCharacterRound> _repeated_characterRoundList_codec = FieldCodec.ForMessage(((uint)90), (MessageParser<FightDetailCharacterRound>)(FightDetailCharacterRound.Parser));

		private readonly RepeatedField<FightDetailCharacterRound> characterRoundList_ = new RepeatedField<FightDetailCharacterRound>();

		public const int PairListFieldNumber = 12;

		private static readonly FieldCodec<IntKV> _repeated_pairList_codec = FieldCodec.ForMessage(((uint)98), (MessageParser<IntKV>)(IntKV.Parser));

		private readonly RepeatedField<IntKV> pairList_ = new RepeatedField<IntKV>();

		public const int SkillUseCntListFieldNumber = 13;

		private static readonly FieldCodec<IntKV> _repeated_skillUseCntList_codec = FieldCodec.ForMessage(((uint)106), (MessageParser<IntKV>)(IntKV.Parser));

		private readonly RepeatedField<IntKV> skillUseCntList_ = new RepeatedField<IntKV>();

		public const int BattleScoreFieldNumber = 21;

		private long battleScore_;

		[DebuggerNonUserCode]
		public static MessageParser<FightDetailCharacter> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[40];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => FightDetailCharacter.Descriptor;

		[DebuggerNonUserCode]
		public int CharacterId
		{
			get
			{
				return characterId_;
			}
			set
			{
				characterId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RemainStress
		{
			get
			{
				return remainStress_;
			}
			set
			{
				remainStress_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int OutputDamage
		{
			get
			{
				return outputDamage_;
			}
			set
			{
				outputDamage_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SufferDamage
		{
			get
			{
				return sufferDamage_;
			}
			set
			{
				sufferDamage_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int HitCnt
		{
			get
			{
				return hitCnt_;
			}
			set
			{
				hitCnt_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SkillUseCnt
		{
			get
			{
				return skillUseCnt_;
			}
			set
			{
				skillUseCnt_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int HealHp
		{
			get
			{
				return healHp_;
			}
			set
			{
				healHp_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MaxOneDamage
		{
			get
			{
				return maxOneDamage_;
			}
			set
			{
				maxOneDamage_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int StyleId
		{
			get
			{
				return styleId_;
			}
			set
			{
				styleId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<FightDetailCharacterRound> CharacterRoundList => characterRoundList_;

		[DebuggerNonUserCode]
		public RepeatedField<IntKV> PairList => pairList_;

		[DebuggerNonUserCode]
		public RepeatedField<IntKV> SkillUseCntList => skillUseCntList_;

		[DebuggerNonUserCode]
		public long BattleScore
		{
			get
			{
				return battleScore_;
			}
			set
			{
				battleScore_ = value;
			}
		}

		[DebuggerNonUserCode]
		public FightDetailCharacter()
		{
		}

		[DebuggerNonUserCode]
		public FightDetailCharacter(FightDetailCharacter other)
			: this()
		{
			characterId_ = other.characterId_;
			remainStress_ = other.remainStress_;
			outputDamage_ = other.outputDamage_;
			sufferDamage_ = other.sufferDamage_;
			hitCnt_ = other.hitCnt_;
			skillUseCnt_ = other.skillUseCnt_;
			healHp_ = other.healHp_;
			maxOneDamage_ = other.maxOneDamage_;
			styleId_ = other.styleId_;
			characterRoundList_ = ((RepeatedField<FightDetailCharacterRound>)(other.characterRoundList_)).Clone();
			pairList_ = ((RepeatedField<IntKV>)(other.pairList_)).Clone();
			skillUseCntList_ = ((RepeatedField<IntKV>)(other.skillUseCntList_)).Clone();
			battleScore_ = other.battleScore_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public FightDetailCharacter Clone()
		{
			return new FightDetailCharacter(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((FightDetailCharacter)(this)).Equals((FightDetailCharacter)(other as FightDetailCharacter));
		}

		[DebuggerNonUserCode]
		public bool Equals(FightDetailCharacter other)
		{
			int num = ((other == null) ? 21 : 23);
			while (true)
			{
				switch (num)
				{
				case 29:
					return (byte)(0) != 0;
				case 25:
					return (byte)(0) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 13:
					num = ((((FightDetailCharacter)(this)).OutputDamage != ((FightDetailCharacter)(other)).OutputDamage) ? 6 : 26);
					break;
				case 1:
					num = ((((FightDetailCharacter)(this)).HitCnt != ((FightDetailCharacter)(other)).HitCnt) ? 18 : 9);
					break;
				case 6:
					return (byte)(0) != 0;
				case 9:
					num = ((((FightDetailCharacter)(this)).SkillUseCnt != ((FightDetailCharacter)(other)).SkillUseCnt) ? 20 : 19);
					break;
				case 7:
					num = ((((FightDetailCharacter)(this)).RemainStress == ((FightDetailCharacter)(other)).RemainStress) ? 13 : 29);
					break;
				case 24:
					return (byte)(0) != 0;
				case 28:
					return (byte)(0) != 0;
				case 22:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 15:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 11:
					return (byte)(0) != 0;
				case 26:
					num = ((((FightDetailCharacter)(this)).SufferDamage == ((FightDetailCharacter)(other)).SufferDamage) ? 1 : 22);
					break;
				case 19:
					num = ((((FightDetailCharacter)(this)).HealHp != ((FightDetailCharacter)(other)).HealHp) ? 24 : 14);
					break;
				case 18:
					return (byte)(0) != 0;
				case 16:
					num = ((((FightDetailCharacter)(this)).BattleScore != ((FightDetailCharacter)(other)).BattleScore) ? 11 : 4);
					break;
				case 10:
					return (byte)(0) != 0;
				case 23:
					num = ((other == this) ? 15 : 8);
					break;
				case 12:
					return (byte)(0) != 0;
				case 20:
					return (byte)(0) != 0;
				case 2:
					num = ((!((RepeatedField<FightDetailCharacterRound>)(characterRoundList_)).Equals((RepeatedField<FightDetailCharacterRound>)(other.characterRoundList_))) ? 12 : 27);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((((FightDetailCharacter)(this)).StyleId != ((FightDetailCharacter)(other)).StyleId) ? 10 : 2);
					break;
				case 14:
					num = ((((FightDetailCharacter)(this)).MaxOneDamage == ((FightDetailCharacter)(other)).MaxOneDamage) ? 0 : 5);
					break;
				case 27:
					num = ((!((RepeatedField<IntKV>)(pairList_)).Equals((RepeatedField<IntKV>)(other.pairList_))) ? 17 : 3);
					break;
				case 17:
					return (byte)(0) != 0;
				case 8:
					num = ((((FightDetailCharacter)(this)).CharacterId == ((FightDetailCharacter)(other)).CharacterId) ? 7 : 25);
					break;
				case 3:
					num = (((RepeatedField<IntKV>)(skillUseCntList_)).Equals((RepeatedField<IntKV>)(other.skillUseCntList_)) ? 16 : 28);
					break;
				case 4:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (((FightDetailCharacter)(this)).MaxOneDamage != 0)
					{
						num = 20;
						continue;
					}
					goto IL_0080;
				case 7:
					if (((FightDetailCharacter)(this)).SufferDamage != 0)
					{
						num = 16;
						continue;
					}
					goto IL_0069;
				case 18:
					if (((FightDetailCharacter)(this)).RemainStress != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0126;
				case 17:
					if (((FightDetailCharacter)(this)).StyleId != 0)
					{
						num = 12;
						continue;
					}
					goto IL_025e;
				case 0:
					num2 ^= ((FightDetailCharacter)(this)).CharacterId.GetHashCode();
					goto IL_011b;
				case 3:
					num2 = ExprUtility.Xor((num2), (((FightDetailCharacter)(this)).SkillUseCnt.GetHashCode()));
					goto IL_00f8;
				case 15:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 8:
					num2 = ExprUtility.Xor((num2), (((FightDetailCharacter)(this)).OutputDamage.GetHashCode()));
					goto IL_0253;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((FightDetailCharacter)(this)).CharacterId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_011b;
				case 16:
					num2 ^= ((FightDetailCharacter)(this)).SufferDamage.GetHashCode();
					goto IL_0069;
				case 19:
					num2 ^= ((FightDetailCharacter)(this)).HealHp.GetHashCode();
					goto IL_0310;
				case 4:
					num2 ^= ((FightDetailCharacter)(this)).HitCnt.GetHashCode();
					goto IL_0248;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 14:
					num2 ^= characterRoundList_.GetHashCode();
					num2 ^= pairList_.GetHashCode();
					num2 ^= skillUseCntList_.GetHashCode();
					if (((FightDetailCharacter)(this)).BattleScore != 0L)
					{
						num = 1;
						continue;
					}
					goto IL_031b;
				case 20:
					num2 ^= ((FightDetailCharacter)(this)).MaxOneDamage.GetHashCode();
					goto IL_0080;
				case 21:
					if (((FightDetailCharacter)(this)).HitCnt != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0248;
				case 13:
					if (((FightDetailCharacter)(this)).SkillUseCnt != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00f8;
				case 11:
					num2 ^= ((FightDetailCharacter)(this)).RemainStress.GetHashCode();
					goto IL_0126;
				case 1:
					num2 ^= ((FightDetailCharacter)(this)).BattleScore.GetHashCode();
					goto IL_031b;
				case 10:
					if (((FightDetailCharacter)(this)).HealHp != 0)
					{
						num = 19;
						continue;
					}
					goto IL_0310;
				case 9:
					if (((FightDetailCharacter)(this)).OutputDamage != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0253;
				case 12:
					{
						num2 ^= ((FightDetailCharacter)(this)).StyleId.GetHashCode();
						goto IL_025e;
					}
					IL_0069:
					num = 21;
					continue;
					IL_025e:
					num = 14;
					continue;
					IL_0126:
					num = 9;
					continue;
					IL_031b:
					num = 15;
					continue;
					IL_0248:
					num = 13;
					continue;
					IL_0310:
					num = 5;
					continue;
					IL_0253:
					num = 7;
					continue;
					IL_0080:
					num = 17;
					continue;
					IL_00f8:
					num = 10;
					continue;
					IL_011b:
					num = 18;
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
						goto __obf_state_102_default;
			__obf_state_102_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((FightDetailCharacter)(this)).HealHp));
				goto IL_03b3;
			__obf_state_102_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((FightDetailCharacter)(this)).RemainStress));
				goto IL_041f;
			__obf_state_102_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((FightDetailCharacter)(this)).SufferDamage));
				goto IL_0094;
			__obf_state_102_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((FightDetailCharacter)(this)).MaxOneDamage));
				goto IL_029a;
			__obf_state_102_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((FightDetailCharacter)(this)).HitCnt));
				goto IL_011d;
			__obf_state_102_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((FightDetailCharacter)(this)).SkillUseCnt));
				goto IL_0376;
			__obf_state_102_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((FightDetailCharacter)(this)).StyleId));
				goto IL_0112;
			__obf_state_102_default:
				if (((FightDetailCharacter)(this)).CharacterId != 0)
				{
					goto __obf_state_102_19;
				}
				goto IL_02da;
			__obf_state_102_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((FightDetailCharacter)(this)).OutputDamage));
				goto IL_0381;
			__obf_state_102_18:
				if (((FightDetailCharacter)(this)).OutputDamage != 0)
				{
					goto __obf_state_102_1;
				}
				goto IL_0381;
			__obf_state_102_7:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_102_13:
				if (((FightDetailCharacter)(this)).SkillUseCnt != 0)
				{
					goto __obf_state_102_8;
				}
				goto IL_0376;
			__obf_state_102_16:
				if (((FightDetailCharacter)(this)).RemainStress != 0)
				{
					goto __obf_state_102_11;
				}
				goto IL_041f;
			__obf_state_102_20:
				if (((FightDetailCharacter)(this)).HitCnt != 0)
				{
					goto __obf_state_102_10;
				}
				goto IL_011d;
			__obf_state_102_5:
				((RepeatedField<FightDetailCharacterRound>)(characterRoundList_)).WriteTo(ref output, (FieldCodec<FightDetailCharacterRound>)(_repeated_characterRoundList_codec));
				((RepeatedField<IntKV>)(pairList_)).WriteTo(ref output, (FieldCodec<IntKV>)(_repeated_pairList_codec));
				((RepeatedField<IntKV>)(skillUseCntList_)).WriteTo(ref output, (FieldCodec<IntKV>)(_repeated_skillUseCntList_codec));
				if (((FightDetailCharacter)(this)).BattleScore != 0L)
				{
					goto __obf_state_102_2;
				}
				goto IL_015e;
			__obf_state_102_21:
				if (((FightDetailCharacter)(this)).SufferDamage != 0)
				{
					goto __obf_state_102_4;
				}
				goto IL_0094;
			__obf_state_102_3:
				if (_unknownFields != null)
				{
					goto __obf_state_102_7;
				}
				return;
			__obf_state_102_0:
				if (((FightDetailCharacter)(this)).MaxOneDamage != 0)
				{
					goto __obf_state_102_15;
				}
				goto IL_029a;
			__obf_state_102_12:
				if (((FightDetailCharacter)(this)).HealHp != 0)
				{
					goto __obf_state_102_14;
				}
				goto IL_03b3;
			__obf_state_102_19:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((FightDetailCharacter)(this)).CharacterId));
				goto IL_02da;
			__obf_state_102_9:
				if (((FightDetailCharacter)(this)).StyleId != 0)
				{
					goto __obf_state_102_6;
				}
				goto IL_0112;
			__obf_state_102_2:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((1479648651), (-1479648483)))), (((byte)(1))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((FightDetailCharacter)(this)).BattleScore));
					goto IL_015e;
				}
			IL_0376:
				goto __obf_state_102_12;
			IL_011d:
				goto __obf_state_102_13;
			IL_029a:
				goto __obf_state_102_9;
			IL_015e:
				goto __obf_state_102_3;
			IL_0094:
				goto __obf_state_102_20;
			IL_041f:
				goto __obf_state_102_18;
			IL_0381:
				goto __obf_state_102_21;
			IL_03b3:
				goto __obf_state_102_0;
			IL_02da:
				goto __obf_state_102_16;
			IL_0112:
				goto __obf_state_102_5;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 20;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((FightDetailCharacter)(this)).OutputDamage));
					goto IL_0200;
				case 5:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeInt64Size((((FightDetailCharacter)(this)).BattleScore))));
					goto IL_0382;
				case 17:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 19:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((FightDetailCharacter)(this)).HealHp));
					goto IL_00be;
				case 14:
					if (((FightDetailCharacter)(this)).OutputDamage != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0200;
				case 12:
					if (((FightDetailCharacter)(this)).HitCnt != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0170;
				case 10:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((FightDetailCharacter)(this)).StyleId));
					goto IL_02b7;
				case 6:
					if (((FightDetailCharacter)(this)).SkillUseCnt != 0)
					{
						num = 15;
						continue;
					}
					goto IL_01ad;
				case 1:
					if (((FightDetailCharacter)(this)).MaxOneDamage != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0232;
				case 11:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((FightDetailCharacter)(this)).SufferDamage))));
					goto IL_03bc;
				case 7:
					if (((FightDetailCharacter)(this)).RemainStress != 0)
					{
						num = 18;
						continue;
					}
					goto IL_038d;
				case 21:
					if (((FightDetailCharacter)(this)).SufferDamage != 0)
					{
						num = 11;
						continue;
					}
					goto IL_03bc;
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((FightDetailCharacter)(this)).HitCnt))));
					goto IL_0170;
				case 18:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((FightDetailCharacter)(this)).RemainStress));
					goto IL_038d;
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((FightDetailCharacter)(this)).CharacterId))));
					goto IL_02c2;
				case 8:
					num2 += ((RepeatedField<FightDetailCharacterRound>)(characterRoundList_)).CalculateSize((FieldCodec<FightDetailCharacterRound>)(_repeated_characterRoundList_codec));
					num2 = ExprUtility.Add((num2), (((RepeatedField<IntKV>)(pairList_)).CalculateSize((FieldCodec<IntKV>)(_repeated_pairList_codec))));
					num2 += ((RepeatedField<IntKV>)(skillUseCntList_)).CalculateSize((FieldCodec<IntKV>)(_repeated_skillUseCntList_codec));
					if (((FightDetailCharacter)(this)).BattleScore != 0L)
					{
						num = 5;
						continue;
					}
					goto IL_0382;
				case 13:
					if (_unknownFields != null)
					{
						num = 17;
						continue;
					}
					break;
				case 9:
					if (((FightDetailCharacter)(this)).StyleId != 0)
					{
						num = 10;
						continue;
					}
					goto IL_02b7;
				case 16:
					if (((FightDetailCharacter)(this)).HealHp != 0)
					{
						num = 19;
						continue;
					}
					goto IL_00be;
				default:
					num2 = 0;
					if (((FightDetailCharacter)(this)).CharacterId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_02c2;
				case 15:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((FightDetailCharacter)(this)).SkillUseCnt))));
					goto IL_01ad;
				case 2:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((FightDetailCharacter)(this)).MaxOneDamage));
						goto IL_0232;
					}
					IL_0170:
					num = 6;
					continue;
					IL_0200:
					num = 21;
					continue;
					IL_02c2:
					num = 7;
					continue;
					IL_00be:
					num = 1;
					continue;
					IL_038d:
					num = 14;
					continue;
					IL_03bc:
					num = 12;
					continue;
					IL_0232:
					num = 9;
					continue;
					IL_0382:
					num = 13;
					continue;
					IL_01ad:
					num = 16;
					continue;
					IL_02b7:
					num = 8;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(FightDetailCharacter other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_103_default;
			__obf_state_103_3:
				if (((FightDetailCharacter)(other)).MaxOneDamage != 0)
				{
					goto __obf_state_103_14;
				}
				goto IL_0067;
			__obf_state_103_15:
				((FightDetailCharacter)(this)).SufferDamage = (((FightDetailCharacter)(other)).SufferDamage);
				goto IL_01ce;
			__obf_state_103_default:
				if (((FightDetailCharacter)(other)).CharacterId != 0)
				{
					goto __obf_state_103_6;
				}
				goto IL_021f;
			__obf_state_103_12:
				if (((FightDetailCharacter)(other)).RemainStress != 0)
				{
					goto __obf_state_103_18;
				}
				goto IL_01b8;
			__obf_state_103_2:
				((FightDetailCharacter)(this)).SkillUseCnt = (((FightDetailCharacter)(other)).SkillUseCnt);
				goto IL_01a2;
			__obf_state_103_19:
				((FightDetailCharacter)(this)).BattleScore = (((FightDetailCharacter)(other)).BattleScore);
				goto IL_006f;
			__obf_state_103_10:
				((RepeatedField<FightDetailCharacterRound>)(characterRoundList_)).Add((IEnumerable<FightDetailCharacterRound>)(other.characterRoundList_));
				((RepeatedField<IntKV>)(pairList_)).Add((IEnumerable<IntKV>)(other.pairList_));
				((RepeatedField<IntKV>)(skillUseCntList_)).Add((IEnumerable<IntKV>)(other.skillUseCntList_));
				if (((FightDetailCharacter)(other)).BattleScore != 0L)
				{
					goto __obf_state_103_19;
				}
				goto IL_006f;
			__obf_state_103_0:
				if (((FightDetailCharacter)(other)).OutputDamage != 0)
				{
					goto __obf_state_103_7;
				}
				goto IL_034f;
			__obf_state_103_11:
				((FightDetailCharacter)(this)).HitCnt = (((FightDetailCharacter)(other)).HitCnt);
				goto IL_0091;
			__obf_state_103_6:
				((FightDetailCharacter)(this)).CharacterId = (((FightDetailCharacter)(other)).CharacterId);
				goto IL_021f;
			__obf_state_103_13:
				((FightDetailCharacter)(this)).StyleId = (((FightDetailCharacter)(other)).StyleId);
				goto IL_01f9;
			__obf_state_103_8:
				if (((FightDetailCharacter)(other)).StyleId != 0)
				{
					goto __obf_state_103_13;
				}
				goto IL_01f9;
			__obf_state_103_14:
				((FightDetailCharacter)(this)).MaxOneDamage = (((FightDetailCharacter)(other)).MaxOneDamage);
				goto IL_0067;
			__obf_state_103_4:
				if (((FightDetailCharacter)(other)).HealHp != 0)
				{
					goto __obf_state_103_5;
				}
				goto IL_032f;
			__obf_state_103_5:
				((FightDetailCharacter)(this)).HealHp = (((FightDetailCharacter)(other)).HealHp);
				goto IL_032f;
			__obf_state_103_7:
				((FightDetailCharacter)(this)).OutputDamage = (((FightDetailCharacter)(other)).OutputDamage);
				goto IL_034f;
			__obf_state_103_18:
				((FightDetailCharacter)(this)).RemainStress = (((FightDetailCharacter)(other)).RemainStress);
				goto IL_01b8;
			__obf_state_103_9:
				if (((FightDetailCharacter)(other)).SufferDamage != 0)
				{
					goto __obf_state_103_15;
				}
				goto IL_01ce;
			__obf_state_103_17:
				if (((FightDetailCharacter)(other)).HitCnt != 0)
				{
					goto __obf_state_103_11;
				}
				goto IL_0091;
			__obf_state_103_16:
				if (((FightDetailCharacter)(other)).SkillUseCnt != 0)
				{
					goto __obf_state_103_2;
				}
				goto IL_01a2;
			__obf_state_103_20:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_01b8:
				goto __obf_state_103_0;
			IL_0067:
				goto __obf_state_103_8;
			IL_032f:
				goto __obf_state_103_3;
			IL_021f:
				goto __obf_state_103_12;
			IL_01f9:
				goto __obf_state_103_10;
			IL_0091:
				goto __obf_state_103_16;
			IL_034f:
				goto __obf_state_103_9;
			IL_01ce:
				goto __obf_state_103_17;
			IL_006f:
				goto __obf_state_103_20;
			IL_01a2:
				goto __obf_state_103_4;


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
				int num = 7;
				while (true)
				{
					switch (num)
					{
					case 5:
						num = ((num2 != (uint)72) ? 1 : 12);
						continue;
					case 13:
						((RepeatedField<IntKV>)(skillUseCntList_)).AddEntriesFrom(ref input, (FieldCodec<IntKV>)(_repeated_skillUseCntList_codec));
						break;
					case 3:
						((RepeatedField<FightDetailCharacterRound>)(characterRoundList_)).AddEntriesFrom(ref input, (FieldCodec<FightDetailCharacterRound>)(_repeated_characterRoundList_codec));
						break;
					case 28:
						if (num2 != (uint)56)
						{
							goto IL_0286;
						}
						num = 24;
						continue;
					case 10:
						num = ((num2 <= (uint)32) ? 20 : 16);
						continue;
					case 9:
						num = ((num2 != (uint)(24)) ? 8 : 17);
						continue;
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 25;
						continue;
					case 0:
						num = ((num2 == (uint)106) ? 13 : 21);
						continue;
					case 31:
						if (num2 != (uint)98)
						{
							goto IL_0286;
						}
						num = 22;
						continue;
					default:
						num = ((num2 <= (uint)56) ? 10 : 6);
						continue;
					case 27:
						((FightDetailCharacter)(this)).OutputDamage = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 16:
						num = ((num2 == (uint)ExprUtility.Add((878968331), (-878968291))) ? 29 : 15);
						continue;
					case 30:
						((FightDetailCharacter)(this)).StyleId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 22:
						((RepeatedField<IntKV>)(pairList_)).AddEntriesFrom(ref input, (FieldCodec<IntKV>)(_repeated_pairList_codec));
						break;
					case 15:
						num = ((num2 != (uint)ExprUtility.Xor((2107430259), (2107430211))) ? 28 : 23);
						continue;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 21:
						if (num2 != (uint)ExprUtility.Add((1479648651), (-1479648483)))
						{
							goto IL_0286;
						}
						num = 2;
						continue;
					case 23:
						((FightDetailCharacter)(this)).HitCnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 19:
						((FightDetailCharacter)(this)).CharacterId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 20:
						num = ((num2 != (uint)8) ? 9 : 19);
						continue;
					case 18:
						num = ((num2 != (uint)64) ? 5 : 11);
						continue;
					case 26:
						num = ((num2 <= (uint)98) ? 14 : 0);
						continue;
					case 29:
						((FightDetailCharacter)(this)).SufferDamage = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						if (num2 == (uint)80)
						{
							num = 30;
							continue;
						}
						goto IL_0286;
					case 17:
						((FightDetailCharacter)(this)).RemainStress = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						if (num2 == (uint)32)
						{
							num = 27;
							continue;
						}
						goto IL_0286;
					case 12:
						((FightDetailCharacter)(this)).MaxOneDamage = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						num = ((num2 <= (uint)80) ? 18 : 26);
						continue;
					case 2:
						((FightDetailCharacter)(this)).BattleScore = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 11:
						((FightDetailCharacter)(this)).HealHp = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 14:
						num = ((num2 != (uint)90) ? 31 : 3);
						continue;
					case 24:
						{
							((FightDetailCharacter)(this)).SkillUseCnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_0286:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}
