namespace Cfg.ChessCardShop
{
	public sealed class CCardGroup : IMessage<CCardGroup>, IMessage, IEquatable<CCardGroup>, IDeepCloneable<CCardGroup>, IBufferMessage
	{
		private static readonly MessageParser<CCardGroup> _parser = new MessageParser<CCardGroup>(() => new CCardGroup());

		private UnknownFieldSet _unknownFields;

		public const int CardGroupIDFieldNumber = 1;

		private int cardGroupID_;

		public const int CardListFieldNumber = 2;

		private static readonly FieldCodec<CChessCard> _repeated_cardList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<CChessCard>)(CChessCard.Parser));

		private readonly RepeatedField<CChessCard> cardList_ = new RepeatedField<CChessCard>();

		[DebuggerNonUserCode]
		public static MessageParser<CCardGroup> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgChessCardShopReflection.Descriptor)).MessageTypes[4];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.ChessCardShop.CCardGroup.Descriptor;

		[DebuggerNonUserCode]
		public int CardGroupID
		{
			get
			{
				return cardGroupID_;
			}
			set
			{
				cardGroupID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<CChessCard> CardList => cardList_;

		[DebuggerNonUserCode]
		public CCardGroup()
		{
		}

		[DebuggerNonUserCode]
		public CCardGroup(CCardGroup other)
			: this()
		{
			cardGroupID_ = other.cardGroupID_;
			cardList_ = ((RepeatedField<CChessCard>)(other.cardList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CCardGroup Clone()
		{
			return new CCardGroup(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.ChessCardShop.CCardGroup)(this)).Equals((Cfg.ChessCardShop.CCardGroup)(other as CCardGroup));
		}

		[DebuggerNonUserCode]
		public bool Equals(CCardGroup other)
		{
			int num = ((other != null) ? 6 : 3);
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)(0) != 0;
				case 1:
					return (byte)(1) != 0;
				case 5:
					num = ((((Cfg.ChessCardShop.CCardGroup)(this)).CardGroupID == ((Cfg.ChessCardShop.CCardGroup)(other)).CardGroupID) ? 4 : 7);
					break;
				default:
					return (byte)(0) != 0;
				case 6:
					num = ((other == this) ? 1 : 5);
					break;
				case 0:
					return (byte)(0) != 0;
				case 4:
					num = ((!((RepeatedField<CChessCard>)(cardList_)).Equals((RepeatedField<CChessCard>)(other.cardList_))) ? 0 : 2);
					break;
				case 2:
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
				case 2:
					num2 ^= ((Cfg.ChessCardShop.CCardGroup)(this)).CardGroupID.GetHashCode();
					goto IL_0046;
				case 3:
					num2 ^= cardList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((Cfg.ChessCardShop.CCardGroup)(this)).CardGroupID != 0)
						{
							num = 2;
							continue;
						}
						goto IL_0046;
					}
					IL_0046:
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
						goto __obf_state_1371_default;
			__obf_state_1371_3:
				((RepeatedField<CChessCard>)(cardList_)).WriteTo(ref output, (FieldCodec<CChessCard>)(_repeated_cardList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_1371_1;
				}
				return;
			__obf_state_1371_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.ChessCardShop.CCardGroup)(this)).CardGroupID));
				goto IL_0026;
			__obf_state_1371_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1371_default:
				{
					if (((Cfg.ChessCardShop.CCardGroup)(this)).CardGroupID != 0)
					{
						goto __obf_state_1371_0;
					}
					goto IL_0026;
				}
			IL_0026:
				goto __obf_state_1371_3;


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
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.ChessCardShop.CCardGroup)(this)).CardGroupID));
					goto IL_005c;
				default:
					num2 = 0;
					if (((Cfg.ChessCardShop.CCardGroup)(this)).CardGroupID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_005c;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 3:
					{
						num2 = ExprUtility.Add((num2), (((RepeatedField<CChessCard>)(cardList_)).CalculateSize((FieldCodec<CChessCard>)(_repeated_cardList_codec))));
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_005c:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CCardGroup other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1372_default;
			__obf_state_1372_1:
				((Cfg.ChessCardShop.CCardGroup)(this)).CardGroupID = (((Cfg.ChessCardShop.CCardGroup)(other)).CardGroupID);
				goto IL_0025;
			__obf_state_1372_default:
				if (((Cfg.ChessCardShop.CCardGroup)(other)).CardGroupID != 0)
				{
					goto __obf_state_1372_1;
				}
				goto IL_0025;
			__obf_state_1372_0:
				{
					((RepeatedField<CChessCard>)(cardList_)).Add((IEnumerable<CChessCard>)(other.cardList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0025:
				goto __obf_state_1372_0;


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
						num = 5;
						continue;
					case 2:
						((RepeatedField<CChessCard>)(cardList_)).AddEntriesFrom(ref input, (FieldCodec<CChessCard>)(_repeated_cardList_codec));
						break;
					case 4:
						((Cfg.ChessCardShop.CCardGroup)(this)).CardGroupID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						num = ((num2 == (uint)18) ? 2 : 1);
						continue;
					default:
						num = ((num2 != (uint)8) ? 0 : 4);
						continue;
					}
					break;
				}
			}
		}
	}
}
