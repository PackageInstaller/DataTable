namespace Vcm.Protocol
{
	public sealed class FightConfigInfoMsg : IMessage<FightConfigInfoMsg>, IMessage, IEquatable<FightConfigInfoMsg>, IDeepCloneable<FightConfigInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<FightConfigInfoMsg> _parser = new MessageParser<FightConfigInfoMsg>(() => new FightConfigInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int BoardTbboardFieldNumber = 1;

		private static readonly FieldCodec<Cfg.Board.CBoard> _repeated_boardTbboard_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Board.CBoard>)(Cfg.Board.CBoard.Parser));

		private readonly RepeatedField<Cfg.Board.CBoard> boardTbboard_ = new RepeatedField<Cfg.Board.CBoard>();

		public const int BoardTbchessFieldNumber = 2;

		private static readonly FieldCodec<Cfg.Board.CChess> _repeated_boardTbchess_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<Cfg.Board.CChess>)(Cfg.Board.CChess.Parser));

		private readonly RepeatedField<Cfg.Board.CChess> boardTbchess_ = new RepeatedField<Cfg.Board.CChess>();

		public const int NumericTbnumericFieldNumber = 3;

		private static readonly FieldCodec<Cfg.Numeric.Numeric> _repeated_numericTbnumeric_codec = FieldCodec.ForMessage(((uint)(26)), (MessageParser<Cfg.Numeric.Numeric>)(Cfg.Numeric.Numeric.Parser));

		private readonly RepeatedField<Cfg.Numeric.Numeric> numericTbnumeric_ = new RepeatedField<Cfg.Numeric.Numeric>();

		public const int NumericTbcharacternumericFieldNumber = 4;

		private static readonly FieldCodec<Cfg.Numeric.CCharacterNumeric> _repeated_numericTbcharacternumeric_codec = FieldCodec.ForMessage(((uint)34), (MessageParser<Cfg.Numeric.CCharacterNumeric>)(Cfg.Numeric.CCharacterNumeric.Parser));

		private readonly RepeatedField<Cfg.Numeric.CCharacterNumeric> numericTbcharacternumeric_ = new RepeatedField<Cfg.Numeric.CCharacterNumeric>();

		public const int SkillTbdamagedefineFieldNumber = 5;

		private static readonly FieldCodec<CDamageDefine> _repeated_skillTbdamagedefine_codec = FieldCodec.ForMessage(((uint)(42)), (MessageParser<CDamageDefine>)(CDamageDefine.Parser));

		private readonly RepeatedField<CDamageDefine> skillTbdamagedefine_ = new RepeatedField<CDamageDefine>();

		public const int TokenTbtokenFieldNumber = 6;

		private static readonly FieldCodec<CToken> _repeated_tokenTbtoken_codec = FieldCodec.ForMessage(((uint)(50)), (MessageParser<CToken>)(CToken.Parser));

		private readonly RepeatedField<CToken> tokenTbtoken_ = new RepeatedField<CToken>();

		public const int PassiveskillTbfeatureFieldNumber = 7;

		private static readonly FieldCodec<CFeature> _repeated_passiveskillTbfeature_codec = FieldCodec.ForMessage(((uint)(58)), (MessageParser<CFeature>)(CFeature.Parser));

		private readonly RepeatedField<CFeature> passiveskillTbfeature_ = new RepeatedField<CFeature>();

		public const int PassiveskillTbnumericskillFieldNumber = 8;

		private static readonly FieldCodec<CNumericSkill> _repeated_passiveskillTbnumericskill_codec = FieldCodec.ForMessage(((uint)66), (MessageParser<CNumericSkill>)(CNumericSkill.Parser));

		private readonly RepeatedField<CNumericSkill> passiveskillTbnumericskill_ = new RepeatedField<CNumericSkill>();

		public const int PassiveskillTbpassiveskillFieldNumber = 9;

		private static readonly FieldCodec<PassiveSkill> _repeated_passiveskillTbpassiveskill_codec = FieldCodec.ForMessage(((uint)(0x21E7AF9D ^ 568831959)), (MessageParser<PassiveSkill>)(PassiveSkill.Parser));

		private readonly RepeatedField<PassiveSkill> passiveskillTbpassiveskill_ = new RepeatedField<PassiveSkill>();

		[DebuggerNonUserCode]
		public static MessageParser<FightConfigInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[148];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => FightConfigInfoMsg.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<Cfg.Board.CBoard> BoardTbboard => boardTbboard_;

		[DebuggerNonUserCode]
		public RepeatedField<Cfg.Board.CChess> BoardTbchess => boardTbchess_;

		[DebuggerNonUserCode]
		public RepeatedField<Cfg.Numeric.Numeric> NumericTbnumeric => numericTbnumeric_;

		[DebuggerNonUserCode]
		public RepeatedField<Cfg.Numeric.CCharacterNumeric> NumericTbcharacternumeric => numericTbcharacternumeric_;

		[DebuggerNonUserCode]
		public RepeatedField<CDamageDefine> SkillTbdamagedefine => skillTbdamagedefine_;

		[DebuggerNonUserCode]
		public RepeatedField<CToken> TokenTbtoken => tokenTbtoken_;

		[DebuggerNonUserCode]
		public RepeatedField<CFeature> PassiveskillTbfeature => passiveskillTbfeature_;

		[DebuggerNonUserCode]
		public RepeatedField<CNumericSkill> PassiveskillTbnumericskill => passiveskillTbnumericskill_;

		[DebuggerNonUserCode]
		public RepeatedField<PassiveSkill> PassiveskillTbpassiveskill => passiveskillTbpassiveskill_;

		[DebuggerNonUserCode]
		public FightConfigInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public FightConfigInfoMsg(FightConfigInfoMsg other)
			: this()
		{
			boardTbboard_ = ((RepeatedField<Cfg.Board.CBoard>)(other.boardTbboard_)).Clone();
			boardTbchess_ = ((RepeatedField<Cfg.Board.CChess>)(other.boardTbchess_)).Clone();
			numericTbnumeric_ = ((RepeatedField<Cfg.Numeric.Numeric>)(other.numericTbnumeric_)).Clone();
			numericTbcharacternumeric_ = ((RepeatedField<Cfg.Numeric.CCharacterNumeric>)(other.numericTbcharacternumeric_)).Clone();
			skillTbdamagedefine_ = ((RepeatedField<CDamageDefine>)(other.skillTbdamagedefine_)).Clone();
			tokenTbtoken_ = ((RepeatedField<CToken>)(other.tokenTbtoken_)).Clone();
			passiveskillTbfeature_ = ((RepeatedField<CFeature>)(other.passiveskillTbfeature_)).Clone();
			passiveskillTbnumericskill_ = ((RepeatedField<CNumericSkill>)(other.passiveskillTbnumericskill_)).Clone();
			passiveskillTbpassiveskill_ = ((RepeatedField<PassiveSkill>)(other.passiveskillTbpassiveskill_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public FightConfigInfoMsg Clone()
		{
			return new FightConfigInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((FightConfigInfoMsg)(this)).Equals((FightConfigInfoMsg)(other as FightConfigInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(FightConfigInfoMsg other)
		{
			int num = ((other == null) ? 6 : 4);
			while (true)
			{
				switch (num)
				{
				case 17:
					num = (((RepeatedField<Cfg.Numeric.CCharacterNumeric>)(numericTbcharacternumeric_)).Equals((RepeatedField<Cfg.Numeric.CCharacterNumeric>)(other.numericTbcharacternumeric_)) ? 0 : 20);
					break;
				case 4:
					num = ((other == this) ? 3 : 5);
					break;
				case 18:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					return (byte)(0) != 0;
				case 16:
					num = (((RepeatedField<Cfg.Board.CChess>)(boardTbchess_)).Equals((RepeatedField<Cfg.Board.CChess>)(other.boardTbchess_)) ? 21 : 12);
					break;
				case 19:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = (((RepeatedField<Cfg.Board.CBoard>)(boardTbboard_)).Equals((RepeatedField<Cfg.Board.CBoard>)(other.boardTbboard_)) ? 16 : 8);
					break;
				case 10:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 21:
					num = (((RepeatedField<Cfg.Numeric.Numeric>)(numericTbnumeric_)).Equals((RepeatedField<Cfg.Numeric.Numeric>)(other.numericTbnumeric_)) ? 17 : 1);
					break;
				case 20:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((!((RepeatedField<CNumericSkill>)(passiveskillTbnumericskill_)).Equals((RepeatedField<CNumericSkill>)(other.passiveskillTbnumericskill_))) ? 11 : 14);
					break;
				case 0:
					num = (((RepeatedField<CDamageDefine>)(skillTbdamagedefine_)).Equals((RepeatedField<CDamageDefine>)(other.skillTbdamagedefine_)) ? 13 : 10);
					break;
				case 1:
					return (byte)(0) != 0;
				case 12:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 15:
					return (byte)(0) != 0;
				case 3:
					return (byte)(1) != 0;
				case 14:
					num = ((!((RepeatedField<PassiveSkill>)(passiveskillTbpassiveskill_)).Equals((RepeatedField<PassiveSkill>)(other.passiveskillTbpassiveskill_))) ? 18 : 9);
					break;
				case 13:
					num = (((RepeatedField<CToken>)(tokenTbtoken_)).Equals((RepeatedField<CToken>)(other.tokenTbtoken_)) ? 2 : 15);
					break;
				case 2:
					num = ((!((RepeatedField<CFeature>)(passiveskillTbfeature_)).Equals((RepeatedField<CFeature>)(other.passiveskillTbfeature_))) ? 19 : 7);
					break;
				case 9:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 1;
					num2 ^= boardTbboard_.GetHashCode();
					num2 = ExprUtility.Xor((num2), (boardTbchess_.GetHashCode()));
					num2 ^= numericTbnumeric_.GetHashCode();
					num2 ^= numericTbcharacternumeric_.GetHashCode();
					num2 ^= skillTbdamagedefine_.GetHashCode();
					num2 = ExprUtility.Xor((num2), (tokenTbtoken_.GetHashCode()));
					num2 ^= passiveskillTbfeature_.GetHashCode();
					num2 ^= passiveskillTbnumericskill_.GetHashCode();
					num2 = ExprUtility.Xor((num2), (passiveskillTbpassiveskill_.GetHashCode()));
					if (_unknownFields != null)
					{
						goto IL_00d5;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_00d5:
				num = 0;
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
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				((RepeatedField<Cfg.Board.CBoard>)(boardTbboard_)).WriteTo(ref output, (FieldCodec<Cfg.Board.CBoard>)(_repeated_boardTbboard_codec));
				((RepeatedField<Cfg.Board.CChess>)(boardTbchess_)).WriteTo(ref output, (FieldCodec<Cfg.Board.CChess>)(_repeated_boardTbchess_codec));
				((RepeatedField<Cfg.Numeric.Numeric>)(numericTbnumeric_)).WriteTo(ref output, (FieldCodec<Cfg.Numeric.Numeric>)(_repeated_numericTbnumeric_codec));
				((RepeatedField<Cfg.Numeric.CCharacterNumeric>)(numericTbcharacternumeric_)).WriteTo(ref output, (FieldCodec<Cfg.Numeric.CCharacterNumeric>)(_repeated_numericTbcharacternumeric_codec));
				((RepeatedField<CDamageDefine>)(skillTbdamagedefine_)).WriteTo(ref output, (FieldCodec<CDamageDefine>)(_repeated_skillTbdamagedefine_codec));
				((RepeatedField<CToken>)(tokenTbtoken_)).WriteTo(ref output, (FieldCodec<CToken>)(_repeated_tokenTbtoken_codec));
				((RepeatedField<CFeature>)(passiveskillTbfeature_)).WriteTo(ref output, (FieldCodec<CFeature>)(_repeated_passiveskillTbfeature_codec));
				((RepeatedField<CNumericSkill>)(passiveskillTbnumericskill_)).WriteTo(ref output, (FieldCodec<CNumericSkill>)(_repeated_passiveskillTbnumericskill_codec));
				((RepeatedField<PassiveSkill>)(passiveskillTbpassiveskill_)).WriteTo(ref output, (FieldCodec<PassiveSkill>)(_repeated_passiveskillTbpassiveskill_codec));
				if (_unknownFields != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Board.CBoard>)(boardTbboard_)).CalculateSize((FieldCodec<Cfg.Board.CBoard>)(_repeated_boardTbboard_codec))));
					num2 += ((RepeatedField<Cfg.Board.CChess>)(boardTbchess_)).CalculateSize((FieldCodec<Cfg.Board.CChess>)(_repeated_boardTbchess_codec));
					num2 += ((RepeatedField<Cfg.Numeric.Numeric>)(numericTbnumeric_)).CalculateSize((FieldCodec<Cfg.Numeric.Numeric>)(_repeated_numericTbnumeric_codec));
					num2 += ((RepeatedField<Cfg.Numeric.CCharacterNumeric>)(numericTbcharacternumeric_)).CalculateSize((FieldCodec<Cfg.Numeric.CCharacterNumeric>)(_repeated_numericTbcharacternumeric_codec));
					num2 = ExprUtility.Add((num2), (((RepeatedField<CDamageDefine>)(skillTbdamagedefine_)).CalculateSize((FieldCodec<CDamageDefine>)(_repeated_skillTbdamagedefine_codec))));
					num2 = ExprUtility.Add((num2), (((RepeatedField<CToken>)(tokenTbtoken_)).CalculateSize((FieldCodec<CToken>)(_repeated_tokenTbtoken_codec))));
					num2 += ((RepeatedField<CFeature>)(passiveskillTbfeature_)).CalculateSize((FieldCodec<CFeature>)(_repeated_passiveskillTbfeature_codec));
					num2 = ExprUtility.Add((num2), (((RepeatedField<CNumericSkill>)(passiveskillTbnumericskill_)).CalculateSize((FieldCodec<CNumericSkill>)(_repeated_passiveskillTbnumericskill_codec))));
					num2 += ((RepeatedField<PassiveSkill>)(passiveskillTbpassiveskill_)).CalculateSize((FieldCodec<PassiveSkill>)(_repeated_passiveskillTbpassiveskill_codec));
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
					break;
				}
				break;
				IL_0016:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(FightConfigInfoMsg other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Board.CBoard>)(boardTbboard_)).Add((IEnumerable<Cfg.Board.CBoard>)(other.boardTbboard_));
				((RepeatedField<Cfg.Board.CChess>)(boardTbchess_)).Add((IEnumerable<Cfg.Board.CChess>)(other.boardTbchess_));
				((RepeatedField<Cfg.Numeric.Numeric>)(numericTbnumeric_)).Add((IEnumerable<Cfg.Numeric.Numeric>)(other.numericTbnumeric_));
				((RepeatedField<Cfg.Numeric.CCharacterNumeric>)(numericTbcharacternumeric_)).Add((IEnumerable<Cfg.Numeric.CCharacterNumeric>)(other.numericTbcharacternumeric_));
				((RepeatedField<CDamageDefine>)(skillTbdamagedefine_)).Add((IEnumerable<CDamageDefine>)(other.skillTbdamagedefine_));
				((RepeatedField<CToken>)(tokenTbtoken_)).Add((IEnumerable<CToken>)(other.tokenTbtoken_));
				((RepeatedField<CFeature>)(passiveskillTbfeature_)).Add((IEnumerable<CFeature>)(other.passiveskillTbfeature_));
				((RepeatedField<CNumericSkill>)(passiveskillTbnumericskill_)).Add((IEnumerable<CNumericSkill>)(other.passiveskillTbnumericskill_));
				((RepeatedField<PassiveSkill>)(passiveskillTbpassiveskill_)).Add((IEnumerable<PassiveSkill>)(other.passiveskillTbpassiveskill_));
				_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
			}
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
				int num = 21;
				while (true)
				{
					switch (num)
					{
					case 0:
						((RepeatedField<Cfg.Board.CChess>)(boardTbchess_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Board.CChess>)(_repeated_boardTbchess_codec));
						break;
					case 19:
						num = ((num2 != (uint)(42)) ? 18 : 6);
						continue;
					case 3:
						num = ((num2 <= (uint)18) ? 9 : 8);
						continue;
					case 12:
						num = ((num2 != (uint)ExprUtility.Multiply((1449687789), (-2044524574))) ? 20 : 15);
						continue;
					case 22:
						((RepeatedField<PassiveSkill>)(passiveskillTbpassiveskill_)).AddEntriesFrom(ref input, (FieldCodec<PassiveSkill>)(_repeated_passiveskillTbpassiveskill_codec));
						break;
					case 1:
						((RepeatedField<Cfg.Numeric.CCharacterNumeric>)(numericTbcharacternumeric_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Numeric.CCharacterNumeric>)(_repeated_numericTbcharacternumeric_codec));
						break;
					case 4:
						if (num2 != (uint)(0x21E7AF9D ^ 568831959))
						{
							goto IL_0166;
						}
						num = 22;
						continue;
					case 11:
						((RepeatedField<Cfg.Board.CBoard>)(boardTbboard_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Board.CBoard>)(_repeated_boardTbboard_codec));
						break;
					case 17:
						if (num2 == (uint)18)
						{
							num = 0;
							continue;
						}
						goto IL_0166;
					case 15:
						((RepeatedField<CFeature>)(passiveskillTbfeature_)).AddEntriesFrom(ref input, (FieldCodec<CFeature>)(_repeated_passiveskillTbfeature_codec));
						break;
					case 7:
						num = ((num2 > (uint)(50)) ? 12 : 19);
						continue;
					case 8:
						num = ((num2 == (uint)ExprUtility.Add((2138361805), (-2138361779))) ? 5 : 10);
						continue;
					case 9:
						num = ((num2 == (uint)(10)) ? 11 : 17);
						continue;
					case 18:
						if (num2 != (uint)(50))
						{
							goto IL_0166;
						}
						num = 13;
						continue;
					case 13:
						((RepeatedField<CToken>)(tokenTbtoken_)).AddEntriesFrom(ref input, (FieldCodec<CToken>)(_repeated_tokenTbtoken_codec));
						break;
					case 10:
						if (num2 != (uint)34)
						{
							goto IL_0166;
						}
						num = 1;
						continue;
					default:
						num = ((num2 > (uint)34) ? 7 : 3);
						continue;
					case 20:
						num = ((num2 == (uint)66) ? 2 : 4);
						continue;
					case 5:
						((RepeatedField<Cfg.Numeric.Numeric>)(numericTbnumeric_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Numeric.Numeric>)(_repeated_numericTbnumeric_codec));
						break;
					case 14:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((RepeatedField<CNumericSkill>)(passiveskillTbnumericskill_)).AddEntriesFrom(ref input, (FieldCodec<CNumericSkill>)(_repeated_passiveskillTbnumericskill_codec));
						break;
					case 21:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 16;
							continue;
						}
						return;
					case 6:
						{
							((RepeatedField<CDamageDefine>)(skillTbdamagedefine_)).AddEntriesFrom(ref input, (FieldCodec<CDamageDefine>)(_repeated_skillTbdamagedefine_codec));
							break;
						}
						IL_0166:
						num = 14;
						continue;
					}
					break;
				}
			}
		}
	}
}
