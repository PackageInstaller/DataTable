namespace Cfg.ReflectionCardShop
{
	public sealed class CReflectionCard : IMessage<CReflectionCard>, IMessage, IEquatable<CReflectionCard>, IDeepCloneable<CReflectionCard>, IBufferMessage
	{
		private static readonly MessageParser<CReflectionCard> _parser = new MessageParser<CReflectionCard>(() => new CReflectionCard());

		private UnknownFieldSet _unknownFields;

		public const int CardIDFieldNumber = 1;

		private int cardID_;

		public const int ShopCardIDFieldNumber = 2;

		private int shopCardID_;

		public const int OriginalPriceFieldNumber = 3;

		private int originalPrice_;

		public const int DefaultUnlockFieldNumber = 4;

		private int defaultUnlock_;

		public const int NumFieldNumber = 5;

		private int num_;

		public const int WeightFieldNumber = 6;

		private static readonly FieldCodec<int> _repeated_weight_codec = FieldCodec.ForInt32(((uint)(50)));

		private readonly RepeatedField<int> weight_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<CReflectionCard> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgReflectionCardShopReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CReflectionCard.Descriptor;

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
		public int DefaultUnlock
		{
			get
			{
				return defaultUnlock_;
			}
			set
			{
				defaultUnlock_ = value;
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
		public CReflectionCard()
		{
		}

		[DebuggerNonUserCode]
		public CReflectionCard(CReflectionCard other)
			: this()
		{
			cardID_ = other.cardID_;
			shopCardID_ = other.shopCardID_;
			originalPrice_ = other.originalPrice_;
			defaultUnlock_ = other.defaultUnlock_;
			num_ = other.num_;
			weight_ = ((RepeatedField<int>)(other.weight_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CReflectionCard Clone()
		{
			return new CReflectionCard(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CReflectionCard)(this)).Equals((CReflectionCard)(other as CReflectionCard));
		}

		[DebuggerNonUserCode]
		public bool Equals(CReflectionCard other)
		{
			int num = ((other != null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((other == this) ? 3 : 8);
					break;
				case 9:
					num = (((RepeatedField<int>)(weight_)).Equals((RepeatedField<int>)(other.weight_)) ? 10 : 7);
					break;
				case 7:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 14:
					return (byte)(0) != 0;
				case 8:
					num = ((((CReflectionCard)(this)).CardID != ((CReflectionCard)(other)).CardID) ? 5 : 12);
					break;
				case 12:
					num = ((((CReflectionCard)(this)).ShopCardID != ((CReflectionCard)(other)).ShopCardID) ? 1 : 4);
					break;
				case 6:
					num = ((((CReflectionCard)(this)).Num != ((CReflectionCard)(other)).Num) ? 14 : 9);
					break;
				case 3:
					return (byte)(1) != 0;
				case 4:
					num = ((((CReflectionCard)(this)).OriginalPrice != ((CReflectionCard)(other)).OriginalPrice) ? 11 : 15);
					break;
				case 15:
					num = ((((CReflectionCard)(this)).DefaultUnlock != ((CReflectionCard)(other)).DefaultUnlock) ? 13 : 6);
					break;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)(0) != 0;
				case 10:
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
				case 4:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 2:
					num2 ^= ((CReflectionCard)(this)).Num.GetHashCode();
					goto IL_0118;
				case 10:
					if (((CReflectionCard)(this)).Num != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0118;
				case 5:
					num2 ^= ((CReflectionCard)(this)).OriginalPrice.GetHashCode();
					goto IL_00d3;
				case 6:
					if (((CReflectionCard)(this)).DefaultUnlock != 0)
					{
						num = 7;
						continue;
					}
					goto IL_01b0;
				case 8:
					if (((CReflectionCard)(this)).ShopCardID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00a5;
				case 11:
					num2 ^= weight_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 1:
					num2 ^= ((CReflectionCard)(this)).CardID.GetHashCode();
					goto IL_0041;
				case 7:
					num2 ^= ((CReflectionCard)(this)).DefaultUnlock.GetHashCode();
					goto IL_01b0;
				case 0:
					num2 ^= ((CReflectionCard)(this)).ShopCardID.GetHashCode();
					goto IL_00a5;
				default:
					num2 = 1;
					if (((CReflectionCard)(this)).CardID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0041;
				case 9:
					{
						if (((CReflectionCard)(this)).OriginalPrice != 0)
						{
							num = 5;
							continue;
						}
						goto IL_00d3;
					}
					IL_00d3:
					num = 6;
					continue;
					IL_0041:
					num = 8;
					continue;
					IL_00a5:
					num = 9;
					continue;
					IL_0118:
					num = 11;
					continue;
					IL_01b0:
					num = 10;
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
						goto __obf_state_579_default;
			__obf_state_579_11:
				if (((CReflectionCard)(this)).DefaultUnlock != 0)
				{
					goto __obf_state_579_7;
				}
				goto IL_022d;
			__obf_state_579_8:
				((RepeatedField<int>)(weight_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_weight_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_579_1;
				}
				return;
			__obf_state_579_6:
				if (((CReflectionCard)(this)).ShopCardID != 0)
				{
					goto __obf_state_579_4;
				}
				goto IL_01c7;
			__obf_state_579_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CReflectionCard)(this)).OriginalPrice));
				goto IL_0041;
			__obf_state_579_10:
				if (((CReflectionCard)(this)).OriginalPrice != 0)
				{
					goto __obf_state_579_5;
				}
				goto IL_0041;
			__obf_state_579_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CReflectionCard)(this)).CardID));
				goto IL_01aa;
			__obf_state_579_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CReflectionCard)(this)).Num));
				goto IL_0051;
			__obf_state_579_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CReflectionCard)(this)).DefaultUnlock));
				goto IL_022d;
			__obf_state_579_default:
				if (((CReflectionCard)(this)).CardID != 0)
				{
					goto __obf_state_579_2;
				}
				goto IL_01aa;
			__obf_state_579_9:
				if (((CReflectionCard)(this)).Num != 0)
				{
					goto __obf_state_579_0;
				}
				goto IL_0051;
			__obf_state_579_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CReflectionCard)(this)).ShopCardID));
				goto IL_01c7;
			__obf_state_579_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_01c7:
				goto __obf_state_579_10;
			IL_0051:
				goto __obf_state_579_8;
			IL_01aa:
				goto __obf_state_579_6;
			IL_022d:
				goto __obf_state_579_9;
			IL_0041:
				goto __obf_state_579_11;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 10;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CReflectionCard)(this)).Num));
					goto IL_0089;
				case 3:
					if (((CReflectionCard)(this)).OriginalPrice != 0)
					{
						num = 5;
						continue;
					}
					goto IL_012e;
				case 1:
					if (((CReflectionCard)(this)).Num != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0089;
				case 6:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CReflectionCard)(this)).DefaultUnlock))));
					goto IL_0189;
				case 2:
					if (((CReflectionCard)(this)).DefaultUnlock != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0189;
				case 4:
					num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(weight_)).CalculateSize((FieldCodec<int>)(_repeated_weight_codec))));
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CReflectionCard)(this)).ShopCardID));
					goto IL_01fa;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((CReflectionCard)(this)).CardID != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0248;
				case 8:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CReflectionCard)(this)).CardID));
					goto IL_0248;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CReflectionCard)(this)).OriginalPrice));
					goto IL_012e;
				case 9:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 11:
					{
						if (((CReflectionCard)(this)).ShopCardID != 0)
						{
							num = 7;
							continue;
						}
						goto IL_01fa;
					}
					IL_0248:
					num = 11;
					continue;
					IL_01fa:
					num = 3;
					continue;
					IL_0089:
					num = 4;
					continue;
					IL_012e:
					num = 2;
					continue;
					IL_0189:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CReflectionCard other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_580_default;
			__obf_state_580_3:
				((CReflectionCard)(this)).DefaultUnlock = (((CReflectionCard)(other)).DefaultUnlock);
				goto IL_0157;
			__obf_state_580_5:
				((CReflectionCard)(this)).ShopCardID = (((CReflectionCard)(other)).ShopCardID);
				goto IL_005a;
			__obf_state_580_default:
				if (((CReflectionCard)(other)).CardID != 0)
				{
					goto __obf_state_580_4;
				}
				goto IL_0095;
			__obf_state_580_7:
				if (((CReflectionCard)(other)).Num != 0)
				{
					goto __obf_state_580_2;
				}
				goto IL_0082;
			__obf_state_580_2:
				((CReflectionCard)(this)).Num = (((CReflectionCard)(other)).Num);
				goto IL_0082;
			__obf_state_580_6:
				((CReflectionCard)(this)).OriginalPrice = (((CReflectionCard)(other)).OriginalPrice);
				goto IL_016d;
			__obf_state_580_4:
				((CReflectionCard)(this)).CardID = (((CReflectionCard)(other)).CardID);
				goto IL_0095;
			__obf_state_580_8:
				if (((CReflectionCard)(other)).OriginalPrice != 0)
				{
					goto __obf_state_580_6;
				}
				goto IL_016d;
			__obf_state_580_9:
				if (((CReflectionCard)(other)).DefaultUnlock != 0)
				{
					goto __obf_state_580_3;
				}
				goto IL_0157;
			__obf_state_580_10:
				if (((CReflectionCard)(other)).ShopCardID != 0)
				{
					goto __obf_state_580_5;
				}
				goto IL_005a;
			__obf_state_580_0:
				{
					((RepeatedField<int>)(weight_)).Add((IEnumerable<int>)(other.weight_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0095:
				goto __obf_state_580_10;
			IL_005a:
				goto __obf_state_580_8;
			IL_016d:
				goto __obf_state_580_9;
			IL_0082:
				goto __obf_state_580_0;
			IL_0157:
				goto __obf_state_580_7;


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
				int num = 11;
				while (true)
				{
					switch (num)
					{
					case 5:
						if (num2 != (uint)(24))
						{
							goto IL_0238;
						}
						num = 7;
						continue;
					case 6:
						((CReflectionCard)(this)).CardID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						num = ((num2 != (uint)16) ? 5 : 1);
						continue;
					case 4:
						num = ((num2 != (uint)32) ? 10 : 12);
						continue;
					case 15:
						num = ((num2 > (uint)(40)) ? 16 : 4);
						continue;
					case 12:
						((CReflectionCard)(this)).DefaultUnlock = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						num = ((num2 != (uint)8) ? 8 : 6);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 13:
						if (num2 == (uint)(50))
						{
							goto IL_01a4;
						}
						goto IL_0238;
					case 10:
						if (num2 != (uint)(40))
						{
							goto IL_0238;
						}
						num = 14;
						continue;
					case 16:
						if (num2 != (uint)(2107430259 ^ 0x7D9CD543))
						{
							num = 13;
							continue;
						}
						goto IL_01a4;
					case 7:
						((CReflectionCard)(this)).OriginalPrice = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 > (uint)(24)) ? 15 : 9);
						continue;
					case 11:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 1:
						((CReflectionCard)(this)).ShopCardID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 14:
						((CReflectionCard)(this)).Num = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						{
							((RepeatedField<int>)(weight_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_weight_codec));
							break;
						}
						IL_01a4:
						num = 0;
						continue;
						IL_0238:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
