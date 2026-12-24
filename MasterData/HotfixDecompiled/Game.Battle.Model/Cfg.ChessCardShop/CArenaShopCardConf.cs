namespace Cfg.ChessCardShop
{
	public sealed class CArenaShopCardConf : IMessage<CArenaShopCardConf>, IMessage, IEquatable<CArenaShopCardConf>, IDeepCloneable<CArenaShopCardConf>, IBufferMessage
	{
		private static readonly MessageParser<CArenaShopCardConf> _parser = new MessageParser<CArenaShopCardConf>(() => new CArenaShopCardConf());

		private UnknownFieldSet _unknownFields;

		public const int CardGroupIDFieldNumber = 1;

		private int cardGroupID_;

		public const int CardListFieldNumber = 2;

		private static readonly FieldCodec<CChessCard> _repeated_cardList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<CChessCard>)(CChessCard.Parser));

		private readonly RepeatedField<CChessCard> cardList_ = new RepeatedField<CChessCard>();

		[DebuggerNonUserCode]
		public static MessageParser<CArenaShopCardConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgChessCardShopReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.ChessCardShop.CArenaShopCardConf.Descriptor;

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
		public CArenaShopCardConf()
		{
		}

		[DebuggerNonUserCode]
		public CArenaShopCardConf(CArenaShopCardConf other)
			: this()
		{
			cardGroupID_ = other.cardGroupID_;
			cardList_ = ((RepeatedField<CChessCard>)(other.cardList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CArenaShopCardConf Clone()
		{
			return new CArenaShopCardConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.ChessCardShop.CArenaShopCardConf)(this)).Equals((Cfg.ChessCardShop.CArenaShopCardConf)(other as CArenaShopCardConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(CArenaShopCardConf other)
		{
			int num = ((other != null) ? 7 : 4);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((((Cfg.ChessCardShop.CArenaShopCardConf)(this)).CardGroupID != ((Cfg.ChessCardShop.CArenaShopCardConf)(other)).CardGroupID) ? 6 : 1);
					break;
				case 0:
					return (byte)(0) != 0;
				case 7:
					num = ((other == this) ? 5 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					num = (((RepeatedField<CChessCard>)(cardList_)).Equals((RepeatedField<CChessCard>)(other.cardList_)) ? 3 : 0);
					break;
				case 5:
					return (byte)(1) != 0;
				case 6:
					return (byte)(0) != 0;
				case 3:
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
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.ChessCardShop.CArenaShopCardConf)(this)).CardGroupID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_005a;
				case 2:
					num2 ^= cardList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					{
						num2 ^= ((Cfg.ChessCardShop.CArenaShopCardConf)(this)).CardGroupID.GetHashCode();
						goto IL_005a;
					}
					IL_005a:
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
						goto __obf_state_1363_default;
			__obf_state_1363_default:
				if (((Cfg.ChessCardShop.CArenaShopCardConf)(this)).CardGroupID != 0)
				{
					goto __obf_state_1363_0;
				}
				goto IL_001e;
			__obf_state_1363_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1363_1:
				((RepeatedField<CChessCard>)(cardList_)).WriteTo(ref output, (FieldCodec<CChessCard>)(_repeated_cardList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_1363_2;
				}
				return;
			__obf_state_1363_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.ChessCardShop.CArenaShopCardConf)(this)).CardGroupID));
					goto IL_001e;
				}
			IL_001e:
				goto __obf_state_1363_1;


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
				case 0:
					num2 = ExprUtility.Add((num2), (((RepeatedField<CChessCard>)(cardList_)).CalculateSize((FieldCodec<CChessCard>)(_repeated_cardList_codec))));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.ChessCardShop.CArenaShopCardConf)(this)).CardGroupID));
					goto IL_001e;
				default:
					num2 = 0;
					if (((Cfg.ChessCardShop.CArenaShopCardConf)(this)).CardGroupID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_001e;
				case 1:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_001e:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CArenaShopCardConf other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1364_default;
			__obf_state_1364_default:
				if (((Cfg.ChessCardShop.CArenaShopCardConf)(other)).CardGroupID != 0)
				{
					goto __obf_state_1364_0;
				}
				goto IL_001c;
			__obf_state_1364_0:
				((Cfg.ChessCardShop.CArenaShopCardConf)(this)).CardGroupID = (((Cfg.ChessCardShop.CArenaShopCardConf)(other)).CardGroupID);
				goto IL_001c;
			__obf_state_1364_2:
				{
					((RepeatedField<CChessCard>)(cardList_)).Add((IEnumerable<CChessCard>)(other.cardList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001c:
				goto __obf_state_1364_2;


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
					case 4:
						((RepeatedField<CChessCard>)(cardList_)).AddEntriesFrom(ref input, (FieldCodec<CChessCard>)(_repeated_cardList_codec));
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						((Cfg.ChessCardShop.CArenaShopCardConf)(this)).CardGroupID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					default:
						num = ((num2 == (uint)8) ? 0 : 2);
						continue;
					case 2:
						num = ((num2 != (uint)18) ? 3 : 4);
						continue;
					}
					break;
				}
			}
		}
	}
}
