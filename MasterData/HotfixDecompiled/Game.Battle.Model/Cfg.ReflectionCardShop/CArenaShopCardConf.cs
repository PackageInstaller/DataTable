namespace Cfg.ReflectionCardShop
{
	public sealed class CArenaShopCardConf : IMessage<CArenaShopCardConf>, IMessage, IEquatable<CArenaShopCardConf>, IDeepCloneable<CArenaShopCardConf>, IBufferMessage
	{
		private static readonly MessageParser<CArenaShopCardConf> _parser = new MessageParser<CArenaShopCardConf>(() => new CArenaShopCardConf());

		private UnknownFieldSet _unknownFields;

		public const int CardGroupIDFieldNumber = 1;

		private int cardGroupID_;

		public const int CardListFieldNumber = 2;

		private static readonly FieldCodec<CReflectionCard> _repeated_cardList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<CReflectionCard>)(CReflectionCard.Parser));

		private readonly RepeatedField<CReflectionCard> cardList_ = new RepeatedField<CReflectionCard>();

		[DebuggerNonUserCode]
		public static MessageParser<CArenaShopCardConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgReflectionCardShopReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.ReflectionCardShop.CArenaShopCardConf.Descriptor;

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
		public RepeatedField<CReflectionCard> CardList => cardList_;

		[DebuggerNonUserCode]
		public CArenaShopCardConf()
		{
		}

		[DebuggerNonUserCode]
		public CArenaShopCardConf(CArenaShopCardConf other)
			: this()
		{
			cardGroupID_ = other.cardGroupID_;
			cardList_ = ((RepeatedField<CReflectionCard>)(other.cardList_)).Clone();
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
			return ((Cfg.ReflectionCardShop.CArenaShopCardConf)(this)).Equals((Cfg.ReflectionCardShop.CArenaShopCardConf)(other as CArenaShopCardConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(CArenaShopCardConf other)
		{
			int num = ((other != null) ? 0 : 4);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					num = ((((Cfg.ReflectionCardShop.CArenaShopCardConf)(this)).CardGroupID != ((Cfg.ReflectionCardShop.CArenaShopCardConf)(other)).CardGroupID) ? 1 : 5);
					break;
				case 5:
					num = (((RepeatedField<CReflectionCard>)(cardList_)).Equals((RepeatedField<CReflectionCard>)(other.cardList_)) ? 6 : 3);
					break;
				case 3:
					return (byte)(0) != 0;
				case 0:
					num = ((other == this) ? 7 : 2);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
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
				default:
					num2 = 1;
					if (((Cfg.ReflectionCardShop.CArenaShopCardConf)(this)).CardGroupID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0092;
				case 2:
					num2 = ExprUtility.Xor((num2), (cardList_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					num2 ^= ((Cfg.ReflectionCardShop.CArenaShopCardConf)(this)).CardGroupID.GetHashCode();
					goto IL_0092;
				case 3:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0092:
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
						goto __obf_state_577_default;
			__obf_state_577_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_577_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.ReflectionCardShop.CArenaShopCardConf)(this)).CardGroupID));
				goto IL_0078;
			__obf_state_577_default:
				if (((Cfg.ReflectionCardShop.CArenaShopCardConf)(this)).CardGroupID != 0)
				{
					goto __obf_state_577_2;
				}
				goto IL_0078;
			__obf_state_577_1:
				{
					((RepeatedField<CReflectionCard>)(cardList_)).WriteTo(ref output, (FieldCodec<CReflectionCard>)(_repeated_cardList_codec));
					if (_unknownFields != null)
					{
						goto __obf_state_577_3;
					}
					return;
				}
			IL_0078:
				goto __obf_state_577_1;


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
					num2 += ((RepeatedField<CReflectionCard>)(cardList_)).CalculateSize((FieldCodec<CReflectionCard>)(_repeated_cardList_codec));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.ReflectionCardShop.CArenaShopCardConf)(this)).CardGroupID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_006f;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.ReflectionCardShop.CArenaShopCardConf)(this)).CardGroupID));
					goto IL_006f;
				case 3:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_006f:
					num = 1;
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
						goto __obf_state_578_default;
			__obf_state_578_2:
				((Cfg.ReflectionCardShop.CArenaShopCardConf)(this)).CardGroupID = (((Cfg.ReflectionCardShop.CArenaShopCardConf)(other)).CardGroupID);
				goto IL_0034;
			__obf_state_578_default:
				if (((Cfg.ReflectionCardShop.CArenaShopCardConf)(other)).CardGroupID != 0)
				{
					goto __obf_state_578_2;
				}
				goto IL_0034;
			__obf_state_578_1:
				{
					((RepeatedField<CReflectionCard>)(cardList_)).Add((IEnumerable<CReflectionCard>)(other.cardList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0034:
				goto __obf_state_578_1;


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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 == (uint)8) ? 4 : 2);
						continue;
					case 3:
						((RepeatedField<CReflectionCard>)(cardList_)).AddEntriesFrom(ref input, (FieldCodec<CReflectionCard>)(_repeated_cardList_codec));
						break;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						num = ((num2 != (uint)18) ? 1 : 3);
						continue;
					case 4:
						((Cfg.ReflectionCardShop.CArenaShopCardConf)(this)).CardGroupID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
