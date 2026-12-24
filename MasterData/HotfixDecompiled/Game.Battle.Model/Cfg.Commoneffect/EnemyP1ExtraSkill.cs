namespace Cfg.Commoneffect
{
	public sealed class EnemyP1ExtraSkill : IMessage<EnemyP1ExtraSkill>, IMessage, IEquatable<EnemyP1ExtraSkill>, IDeepCloneable<EnemyP1ExtraSkill>, IBufferMessage
	{
		private static readonly MessageParser<EnemyP1ExtraSkill> _parser = new MessageParser<EnemyP1ExtraSkill>(() => new EnemyP1ExtraSkill());

		private UnknownFieldSet _unknownFields;

		public const int NumericListFieldNumber = 1;

		private static readonly FieldCodec<ChessNumericPair> _repeated_numericList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Commoneffect.ChessNumericPair>)(Cfg.Commoneffect.ChessNumericPair.Parser));

		private readonly RepeatedField<ChessNumericPair> numericList_ = new RepeatedField<ChessNumericPair>();

		public const int PSkillListFieldNumber = 2;

		private static readonly FieldCodec<ChessPSkillPair> _repeated_pSkillList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<Cfg.Commoneffect.ChessPSkillPair>)(Cfg.Commoneffect.ChessPSkillPair.Parser));

		private readonly RepeatedField<ChessPSkillPair> pSkillList_ = new RepeatedField<ChessPSkillPair>();

		[DebuggerNonUserCode]
		public static MessageParser<EnemyP1ExtraSkill> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[19];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.EnemyP1ExtraSkill.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<ChessNumericPair> NumericList => numericList_;

		[DebuggerNonUserCode]
		public RepeatedField<ChessPSkillPair> PSkillList => pSkillList_;

		[DebuggerNonUserCode]
		public EnemyP1ExtraSkill()
		{
		}

		[DebuggerNonUserCode]
		public EnemyP1ExtraSkill(EnemyP1ExtraSkill other)
			: this()
		{
			numericList_ = ((RepeatedField<Cfg.Commoneffect.ChessNumericPair>)(other.numericList_)).Clone();
			pSkillList_ = ((RepeatedField<Cfg.Commoneffect.ChessPSkillPair>)(other.pSkillList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public EnemyP1ExtraSkill Clone()
		{
			return new EnemyP1ExtraSkill(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.EnemyP1ExtraSkill)(this)).Equals((Cfg.Commoneffect.EnemyP1ExtraSkill)(other as EnemyP1ExtraSkill));
		}

		[DebuggerNonUserCode]
		public bool Equals(EnemyP1ExtraSkill other)
		{
			int num = ((other != null) ? 5 : 4);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				case 6:
					num = ((!((RepeatedField<Cfg.Commoneffect.ChessPSkillPair>)(pSkillList_)).Equals((RepeatedField<Cfg.Commoneffect.ChessPSkillPair>)(other.pSkillList_))) ? 7 : 0);
					break;
				case 5:
					num = ((other != this) ? 2 : 3);
					break;
				case 2:
					num = (((RepeatedField<Cfg.Commoneffect.ChessNumericPair>)(numericList_)).Equals((RepeatedField<Cfg.Commoneffect.ChessNumericPair>)(other.numericList_)) ? 6 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				case 0:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 ^= numericList_.GetHashCode();
					num2 ^= pSkillList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
					break;
				}
				break;
				IL_0016:
				num = 1;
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
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				((RepeatedField<Cfg.Commoneffect.ChessNumericPair>)(numericList_)).WriteTo(ref output, (FieldCodec<Cfg.Commoneffect.ChessNumericPair>)(_repeated_numericList_codec));
				((RepeatedField<Cfg.Commoneffect.ChessPSkillPair>)(pSkillList_)).WriteTo(ref output, (FieldCodec<Cfg.Commoneffect.ChessPSkillPair>)(_repeated_pSkillList_codec));
				if (_unknownFields != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Commoneffect.ChessNumericPair>)(numericList_)).CalculateSize((FieldCodec<Cfg.Commoneffect.ChessNumericPair>)(_repeated_numericList_codec))));
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Commoneffect.ChessPSkillPair>)(pSkillList_)).CalculateSize((FieldCodec<Cfg.Commoneffect.ChessPSkillPair>)(_repeated_pSkillList_codec))));
					if (_unknownFields != null)
					{
						goto IL_0033;
					}
					break;
				}
				break;
				IL_0033:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(EnemyP1ExtraSkill other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Commoneffect.ChessNumericPair>)(numericList_)).Add((IEnumerable<Cfg.Commoneffect.ChessNumericPair>)(other.numericList_));
				((RepeatedField<Cfg.Commoneffect.ChessPSkillPair>)(pSkillList_)).Add((IEnumerable<Cfg.Commoneffect.ChessPSkillPair>)(other.pSkillList_));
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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 4;
						continue;
					case 5:
						((RepeatedField<Cfg.Commoneffect.ChessPSkillPair>)(pSkillList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Commoneffect.ChessPSkillPair>)(_repeated_pSkillList_codec));
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)(10)) ? 0 : 2);
						continue;
					case 2:
						((RepeatedField<Cfg.Commoneffect.ChessNumericPair>)(numericList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Commoneffect.ChessNumericPair>)(_repeated_numericList_codec));
						break;
					case 0:
						num = ((num2 == (uint)18) ? 5 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}
