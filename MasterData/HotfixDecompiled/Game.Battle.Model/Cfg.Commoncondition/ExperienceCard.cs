namespace Cfg.Commoncondition
{
	public sealed class ExperienceCard : IMessage<ExperienceCard>, IMessage, IEquatable<ExperienceCard>, IDeepCloneable<ExperienceCard>, IBufferMessage
	{
		private static readonly MessageParser<ExperienceCard> _parser = new MessageParser<ExperienceCard>(() => new ExperienceCard());

		private UnknownFieldSet _unknownFields;

		public const int ChessCardCountFieldNumber = 1;

		private int chessCardCount_;

		public const int ChessCardRarityFieldNumber = 2;

		private int chessCardRarity_;

		[DebuggerNonUserCode]
		public static MessageParser<ExperienceCard> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.ExperienceCard.Descriptor;

		[DebuggerNonUserCode]
		public int ChessCardCount
		{
			get
			{
				return chessCardCount_;
			}
			set
			{
				chessCardCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ChessCardRarity
		{
			get
			{
				return chessCardRarity_;
			}
			set
			{
				chessCardRarity_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ExperienceCard()
		{
		}

		[DebuggerNonUserCode]
		public ExperienceCard(ExperienceCard other)
			: this()
		{
			chessCardCount_ = other.chessCardCount_;
			chessCardRarity_ = other.chessCardRarity_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ExperienceCard Clone()
		{
			return new ExperienceCard(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.ExperienceCard)(this)).Equals((Cfg.Commoncondition.ExperienceCard)(other as ExperienceCard));
		}

		[DebuggerNonUserCode]
		public bool Equals(ExperienceCard other)
		{
			int num = ((other != null) ? 6 : 4);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 3:
					num = ((((Cfg.Commoncondition.ExperienceCard)(this)).ChessCardCount != ((Cfg.Commoncondition.ExperienceCard)(other)).ChessCardCount) ? 0 : 2);
					break;
				case 2:
					num = ((((Cfg.Commoncondition.ExperienceCard)(this)).ChessCardRarity != ((Cfg.Commoncondition.ExperienceCard)(other)).ChessCardRarity) ? 1 : 7);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 6:
					num = ((other == this) ? 5 : 3);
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
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.ExperienceCard)(this)).ChessCardRarity.GetHashCode()));
					goto IL_0097;
				case 4:
					num2 ^= ((Cfg.Commoncondition.ExperienceCard)(this)).ChessCardCount.GetHashCode();
					goto IL_00d3;
				case 2:
					if (((Cfg.Commoncondition.ExperienceCard)(this)).ChessCardRarity != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0097;
				default:
					num2 = 1;
					if (((Cfg.Commoncondition.ExperienceCard)(this)).ChessCardCount != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00d3;
				case 0:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_0097:
					num = 0;
					continue;
					IL_00d3:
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
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 2:
					if (((Cfg.Commoncondition.ExperienceCard)(this)).ChessCardRarity != 0)
					{
						num = 5;
						continue;
					}
					goto IL_005e;
				case 4:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					return;
				case 0:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.ExperienceCard)(this)).ChessCardCount));
					break;
				case 5:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.ExperienceCard)(this)).ChessCardRarity));
					goto IL_005e;
				default:
					{
						if (((Cfg.Commoncondition.ExperienceCard)(this)).ChessCardCount != 0)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_005e:
					num = 4;
					continue;
				}
				num = 2;
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.ExperienceCard)(this)).ChessCardRarity))));
					goto IL_0031;
				case 2:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					if (((Cfg.Commoncondition.ExperienceCard)(this)).ChessCardRarity != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0031;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.ExperienceCard)(this)).ChessCardCount));
					goto IL_0039;
				default:
					{
						num2 = 0;
						if (((Cfg.Commoncondition.ExperienceCard)(this)).ChessCardCount != 0)
						{
							num = 5;
							continue;
						}
						goto IL_0039;
					}
					IL_0031:
					num = 2;
					continue;
					IL_0039:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ExperienceCard other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1188_default;
			__obf_state_1188_4:
				if (((Cfg.Commoncondition.ExperienceCard)(other)).ChessCardRarity != 0)
				{
					goto __obf_state_1188_3;
				}
				goto IL_0089;
			__obf_state_1188_2:
				((Cfg.Commoncondition.ExperienceCard)(this)).ChessCardCount = (((Cfg.Commoncondition.ExperienceCard)(other)).ChessCardCount);
				goto IL_0032;
			__obf_state_1188_3:
				((Cfg.Commoncondition.ExperienceCard)(this)).ChessCardRarity = (((Cfg.Commoncondition.ExperienceCard)(other)).ChessCardRarity);
				goto IL_0089;
			__obf_state_1188_default:
				if (((Cfg.Commoncondition.ExperienceCard)(other)).ChessCardCount != 0)
				{
					goto __obf_state_1188_2;
				}
				goto IL_0032;
			__obf_state_1188_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0089:
				goto __obf_state_1188_0;
			IL_0032:
				goto __obf_state_1188_4;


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
					case 3:
						((Cfg.Commoncondition.ExperienceCard)(this)).ChessCardRarity = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 0 : 2);
						continue;
					case 2:
						((Cfg.Commoncondition.ExperienceCard)(this)).ChessCardCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 == (uint)16) ? 3 : 5);
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 4;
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
