namespace Cfg.ReflectionCardShop
{
	public sealed class CCardGroup : IMessage<CCardGroup>, IMessage, IEquatable<CCardGroup>, IDeepCloneable<CCardGroup>, IBufferMessage
	{
		private static readonly MessageParser<CCardGroup> _parser = new MessageParser<CCardGroup>(() => new CCardGroup());

		private UnknownFieldSet _unknownFields;

		public const int CardGroupIDFieldNumber = 1;

		private int cardGroupID_;

		public const int CardListFieldNumber = 2;

		private static readonly FieldCodec<CReflectionCard> _repeated_cardList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<CReflectionCard>)(CReflectionCard.Parser));

		private readonly RepeatedField<CReflectionCard> cardList_ = new RepeatedField<CReflectionCard>();

		[DebuggerNonUserCode]
		public static MessageParser<CCardGroup> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgReflectionCardShopReflection.Descriptor)).MessageTypes[4];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.ReflectionCardShop.CCardGroup.Descriptor;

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
		public CCardGroup()
		{
		}

		[DebuggerNonUserCode]
		public CCardGroup(CCardGroup other)
			: this()
		{
			cardGroupID_ = other.cardGroupID_;
			cardList_ = ((RepeatedField<CReflectionCard>)(other.cardList_)).Clone();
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
			return ((Cfg.ReflectionCardShop.CCardGroup)(this)).Equals((Cfg.ReflectionCardShop.CCardGroup)(other as CCardGroup));
		}

		[DebuggerNonUserCode]
		public bool Equals(CCardGroup other)
		{
			int num = ((other != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					num = ((other != this) ? 4 : 6);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 7:
					num = ((!((RepeatedField<CReflectionCard>)(cardList_)).Equals((RepeatedField<CReflectionCard>)(other.cardList_))) ? 2 : 1);
					break;
				case 4:
					num = ((((Cfg.ReflectionCardShop.CCardGroup)(this)).CardGroupID != ((Cfg.ReflectionCardShop.CCardGroup)(other)).CardGroupID) ? 5 : 7);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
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
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					num2 ^= cardList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.ReflectionCardShop.CCardGroup)(this)).CardGroupID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00a0;
				case 3:
					{
						num2 ^= ((Cfg.ReflectionCardShop.CCardGroup)(this)).CardGroupID.GetHashCode();
						goto IL_00a0;
					}
					IL_00a0:
					num = 0;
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
						goto __obf_state_585_default;
			__obf_state_585_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_585_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.ReflectionCardShop.CCardGroup)(this)).CardGroupID));
				goto IL_00a3;
			__obf_state_585_0:
				((RepeatedField<CReflectionCard>)(cardList_)).WriteTo(ref output, (FieldCodec<CReflectionCard>)(_repeated_cardList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_585_1;
				}
				return;
			__obf_state_585_default:
				{
					if (((Cfg.ReflectionCardShop.CCardGroup)(this)).CardGroupID != 0)
					{
						goto __obf_state_585_3;
					}
					goto IL_00a3;
				}
			IL_00a3:
				goto __obf_state_585_0;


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
				case 3:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.ReflectionCardShop.CCardGroup)(this)).CardGroupID))));
					goto IL_0077;
				case 1:
					num2 += ((RepeatedField<CReflectionCard>)(cardList_)).CalculateSize((FieldCodec<CReflectionCard>)(_repeated_cardList_codec));
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((Cfg.ReflectionCardShop.CCardGroup)(this)).CardGroupID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0077;
				case 2:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0077:
					num = 1;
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
						goto __obf_state_586_default;
			__obf_state_586_default:
				if (((Cfg.ReflectionCardShop.CCardGroup)(other)).CardGroupID != 0)
				{
					goto __obf_state_586_2;
				}
				goto IL_001c;
			__obf_state_586_2:
				((Cfg.ReflectionCardShop.CCardGroup)(this)).CardGroupID = (((Cfg.ReflectionCardShop.CCardGroup)(other)).CardGroupID);
				goto IL_001c;
			__obf_state_586_0:
				{
					((RepeatedField<CReflectionCard>)(cardList_)).Add((IEnumerable<CReflectionCard>)(other.cardList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001c:
				goto __obf_state_586_0;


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
						num = ((num2 != (uint)8) ? 4 : 1);
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						num = ((num2 == (uint)18) ? 3 : 0);
						continue;
					case 1:
						((Cfg.ReflectionCardShop.CCardGroup)(this)).CardGroupID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 3:
						((RepeatedField<CReflectionCard>)(cardList_)).AddEntriesFrom(ref input, (FieldCodec<CReflectionCard>)(_repeated_cardList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
