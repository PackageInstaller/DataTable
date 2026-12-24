namespace Cfg.ChessCardShop
{
	public sealed class CChessCard : IMessage<CChessCard>, IMessage, IEquatable<CChessCard>, IDeepCloneable<CChessCard>, IBufferMessage
	{
		private static readonly MessageParser<CChessCard> _parser = new MessageParser<CChessCard>(() => new CChessCard());

		private UnknownFieldSet _unknownFields;

		public const int CardIDFieldNumber = 1;

		private int cardID_;

		public const int ShopCardIDFieldNumber = 2;

		private int shopCardID_;

		public const int OriginalPriceFieldNumber = 3;

		private int originalPrice_;

		public const int NumFieldNumber = 4;

		private int num_;

		public const int WeightFieldNumber = 5;

		private static readonly FieldCodec<int> _repeated_weight_codec = FieldCodec.ForInt32(((uint)(42)));

		private readonly RepeatedField<int> weight_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<CChessCard> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgChessCardShopReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CChessCard.Descriptor;

		[DebuggerNonUserCode]
		public int CardID
		{
			get
			{
				return cardID_;
			}
			set
			{
				cardID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ShopCardID
		{
			get
			{
				return shopCardID_;
			}
			set
			{
				shopCardID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int OriginalPrice
		{
			get
			{
				return originalPrice_;
			}
			set
			{
				originalPrice_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Num
		{
			get
			{
				return num_;
			}
			set
			{
				num_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> Weight => weight_;

		[DebuggerNonUserCode]
		public CChessCard()
		{
		}

		[DebuggerNonUserCode]
		public CChessCard(CChessCard other)
			: this()
		{
			cardID_ = other.cardID_;
			shopCardID_ = other.shopCardID_;
			originalPrice_ = other.originalPrice_;
			num_ = other.num_;
			weight_ = ((RepeatedField<int>)(other.weight_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CChessCard Clone()
		{
			return new CChessCard(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CChessCard)(this)).Equals((CChessCard)(other as CChessCard));
		}

		[DebuggerNonUserCode]
		public bool Equals(CChessCard other)
		{
			int num = ((other == null) ? 6 : 1);
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)(0) != 0;
				case 9:
					num = ((((CChessCard)(this)).ShopCardID == ((CChessCard)(other)).ShopCardID) ? 10 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 12:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					num = ((((CChessCard)(this)).OriginalPrice == ((CChessCard)(other)).OriginalPrice) ? 4 : 11);
					break;
				case 1:
					num = ((other != this) ? 3 : 8);
					break;
				case 5:
					num = (((RepeatedField<int>)(weight_)).Equals((RepeatedField<int>)(other.weight_)) ? 0 : 7);
					break;
				case 2:
					return (byte)(0) != 0;
				case 3:
					num = ((((CChessCard)(this)).CardID != ((CChessCard)(other)).CardID) ? 12 : 9);
					break;
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					return (byte)(1) != 0;
				case 4:
					num = ((((CChessCard)(this)).Num == ((CChessCard)(other)).Num) ? 5 : 13);
					break;
				case 13:
					return (byte)(0) != 0;
				case 0:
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
				case 3:
					num2 = ExprUtility.Xor((num2), (((CChessCard)(this)).OriginalPrice.GetHashCode()));
					goto IL_00ee;
				case 4:
					num2 ^= weight_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 7:
					num2 ^= ((CChessCard)(this)).ShopCardID.GetHashCode();
					goto IL_0036;
				default:
					num2 = 1;
					if (((CChessCard)(this)).CardID != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0104;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 6:
					if (((CChessCard)(this)).OriginalPrice != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00ee;
				case 5:
					if (((CChessCard)(this)).ShopCardID != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0036;
				case 8:
					num2 ^= ((CChessCard)(this)).Num.GetHashCode();
					goto IL_0176;
				case 9:
					num2 ^= ((CChessCard)(this)).CardID.GetHashCode();
					goto IL_0104;
				case 0:
					{
						if (((CChessCard)(this)).Num != 0)
						{
							num = 8;
							continue;
						}
						goto IL_0176;
					}
					IL_0036:
					num = 6;
					continue;
					IL_0176:
					num = 4;
					continue;
					IL_00ee:
					num = 0;
					continue;
					IL_0104:
					num = 5;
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
						goto __obf_state_1365_default;
			__obf_state_1365_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1365_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CChessCard)(this)).ShopCardID));
				goto IL_0144;
			__obf_state_1365_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CChessCard)(this)).Num));
				goto IL_0039;
			__obf_state_1365_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CChessCard)(this)).OriginalPrice));
				goto IL_0041;
			__obf_state_1365_5:
				if (((CChessCard)(this)).ShopCardID != 0)
				{
					goto __obf_state_1365_7;
				}
				goto IL_0144;
			__obf_state_1365_2:
				((RepeatedField<int>)(weight_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_weight_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_1365_0;
				}
				return;
			__obf_state_1365_default:
				if (((CChessCard)(this)).CardID != 0)
				{
					goto __obf_state_1365_6;
				}
				goto IL_01a3;
			__obf_state_1365_4:
				if (((CChessCard)(this)).Num != 0)
				{
					goto __obf_state_1365_9;
				}
				goto IL_0039;
			__obf_state_1365_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CChessCard)(this)).CardID));
				goto IL_01a3;
			__obf_state_1365_1:
				{
					if (((CChessCard)(this)).OriginalPrice != 0)
					{
						goto __obf_state_1365_3;
					}
					goto IL_0041;
				}
			IL_0039:
				goto __obf_state_1365_2;
			IL_01a3:
				goto __obf_state_1365_5;
			IL_0144:
				goto __obf_state_1365_1;
			IL_0041:
				goto __obf_state_1365_4;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CChessCard)(this)).CardID))));
					goto IL_0070;
				case 9:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CChessCard)(this)).OriginalPrice))));
					goto IL_0078;
				default:
					num2 = 0;
					if (((CChessCard)(this)).CardID != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0070;
				case 3:
					if (((CChessCard)(this)).ShopCardID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_01cc;
				case 1:
					if (((CChessCard)(this)).Num != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00fd;
				case 8:
					num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(weight_)).CalculateSize((FieldCodec<int>)(_repeated_weight_codec))));
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 5:
					if (((CChessCard)(this)).OriginalPrice != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0078;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CChessCard)(this)).ShopCardID));
					goto IL_01cc;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CChessCard)(this)).Num));
					goto IL_00fd;
				case 0:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0070:
					num = 3;
					continue;
					IL_0078:
					num = 1;
					continue;
					IL_00fd:
					num = 8;
					continue;
					IL_01cc:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CChessCard other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1366_default;
			__obf_state_1366_0:
				if (((CChessCard)(other)).Num != 0)
				{
					goto __obf_state_1366_7;
				}
				goto IL_00ec;
			__obf_state_1366_3:
				if (((CChessCard)(other)).OriginalPrice != 0)
				{
					goto __obf_state_1366_5;
				}
				goto IL_011f;
			__obf_state_1366_7:
				((CChessCard)(this)).Num = (((CChessCard)(other)).Num);
				goto IL_00ec;
			__obf_state_1366_default:
				if (((CChessCard)(other)).CardID != 0)
				{
					goto __obf_state_1366_2;
				}
				goto IL_0084;
			__obf_state_1366_2:
				((CChessCard)(this)).CardID = (((CChessCard)(other)).CardID);
				goto IL_0084;
			__obf_state_1366_6:
				((CChessCard)(this)).ShopCardID = (((CChessCard)(other)).ShopCardID);
				goto IL_0049;
			__obf_state_1366_8:
				if (((CChessCard)(other)).ShopCardID != 0)
				{
					goto __obf_state_1366_6;
				}
				goto IL_0049;
			__obf_state_1366_5:
				((CChessCard)(this)).OriginalPrice = (((CChessCard)(other)).OriginalPrice);
				goto IL_011f;
			__obf_state_1366_4:
				{
					((RepeatedField<int>)(weight_)).Add((IEnumerable<int>)(other.weight_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_011f:
				goto __obf_state_1366_0;
			IL_0049:
				goto __obf_state_1366_3;
			IL_0084:
				goto __obf_state_1366_8;
			IL_00ec:
				goto __obf_state_1366_4;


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
				int num = 10;
				while (true)
				{
					switch (num)
					{
					case 5:
						((CChessCard)(this)).CardID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						((CChessCard)(this)).ShopCardID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 12:
						((CChessCard)(this)).OriginalPrice = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						((RepeatedField<int>)(weight_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_weight_codec));
						break;
					case 2:
						((CChessCard)(this)).Num = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						num = ((num2 != (uint)32) ? 7 : 2);
						continue;
					case 1:
						if (num2 == (uint)ExprUtility.Add((-890109571), (890109613)))
						{
							goto IL_0069;
						}
						goto IL_01a1;
					case 13:
						if (num2 != (uint)(24))
						{
							goto IL_01a1;
						}
						num = 12;
						continue;
					case 6:
						num = ((num2 != (uint)16) ? 13 : 0);
						continue;
					case 10:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 8;
							continue;
						}
						return;
					case 7:
						if (num2 != (uint)(40))
						{
							num = 1;
							continue;
						}
						goto IL_0069;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						num = ((num2 != (uint)8) ? 6 : 5);
						continue;
					default:
						{
							num = ((num2 > (uint)(24)) ? 11 : 4);
							continue;
						}
						IL_01a1:
						num = 3;
						continue;
						IL_0069:
						num = 9;
						continue;
					}
					break;
				}
			}
		}
	}
}
