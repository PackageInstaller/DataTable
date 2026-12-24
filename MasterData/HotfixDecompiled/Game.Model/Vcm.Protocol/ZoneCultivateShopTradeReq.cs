namespace Vcm.Protocol
{
	public sealed class ZoneCultivateShopTradeReq : IMessage<ZoneCultivateShopTradeReq>, IMessage, IEquatable<ZoneCultivateShopTradeReq>, IDeepCloneable<ZoneCultivateShopTradeReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateShopTradeReq> _parser = new MessageParser<ZoneCultivateShopTradeReq>(() => new ZoneCultivateShopTradeReq());

		private UnknownFieldSet _unknownFields;

		public const int SellCardListFieldNumber = 1;

		private static readonly FieldCodec<int> _repeated_sellCardList_codec = FieldCodec.ForInt32(((uint)(10)));

		private readonly RepeatedField<int> sellCardList_ = new RepeatedField<int>();

		public const int BuyCardListFieldNumber = 2;

		private static readonly FieldCodec<int> _repeated_buyCardList_codec = FieldCodec.ForInt32(((uint)18));

		private readonly RepeatedField<int> buyCardList_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateShopTradeReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[ExprUtility.Xor((2086151994), (2086152043))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateShopTradeReq.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<int> SellCardList => sellCardList_;

		[DebuggerNonUserCode]
		public RepeatedField<int> BuyCardList => buyCardList_;

		[DebuggerNonUserCode]
		public ZoneCultivateShopTradeReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateShopTradeReq(ZoneCultivateShopTradeReq other)
			: this()
		{
			sellCardList_ = ((RepeatedField<int>)(other.sellCardList_)).Clone();
			buyCardList_ = ((RepeatedField<int>)(other.buyCardList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateShopTradeReq Clone()
		{
			return new ZoneCultivateShopTradeReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateShopTradeReq)(this)).Equals((ZoneCultivateShopTradeReq)(other as ZoneCultivateShopTradeReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateShopTradeReq other)
		{
			int num = ((other == null) ? 4 : 0);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((!((RepeatedField<int>)(buyCardList_)).Equals((RepeatedField<int>)(other.buyCardList_))) ? 7 : 3);
					break;
				case 7:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = (((RepeatedField<int>)(sellCardList_)).Equals((RepeatedField<int>)(other.sellCardList_)) ? 5 : 2);
					break;
				case 0:
					num = ((other == this) ? 6 : 1);
					break;
				case 6:
					return (byte)(1) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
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
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					num2 ^= sellCardList_.GetHashCode();
					num2 = ExprUtility.Xor((num2), (buyCardList_.GetHashCode()));
					if (_unknownFields != null)
					{
						goto IL_0069;
					}
					break;
				}
				break;
				IL_0069:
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
				((RepeatedField<int>)(sellCardList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_sellCardList_codec));
				((RepeatedField<int>)(buyCardList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_buyCardList_codec));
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
					num2 = 0;
					num2 += ((RepeatedField<int>)(sellCardList_)).CalculateSize((FieldCodec<int>)(_repeated_sellCardList_codec));
					num2 += ((RepeatedField<int>)(buyCardList_)).CalculateSize((FieldCodec<int>)(_repeated_buyCardList_codec));
					if (_unknownFields != null)
					{
						goto IL_0079;
					}
					break;
				}
				break;
				IL_0079:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateShopTradeReq other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<int>)(sellCardList_)).Add((IEnumerable<int>)(other.sellCardList_));
				((RepeatedField<int>)(buyCardList_)).Add((IEnumerable<int>)(other.buyCardList_));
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
				int num = 6;
				while (true)
				{
					switch (num)
					{
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 1:
						((RepeatedField<int>)(buyCardList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_buyCardList_codec));
						break;
					case 0:
						if (num2 != (uint)8)
						{
							num = 3;
							continue;
						}
						goto IL_00f9;
					case 8:
						if (num2 != (uint)18)
						{
							goto IL_0037;
						}
						goto IL_0149;
					case 4:
						if (num2 != (uint)16)
						{
							num = 8;
							continue;
						}
						goto IL_0149;
					case 2:
						((RepeatedField<int>)(sellCardList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_sellCardList_codec));
						break;
					case 3:
						if (num2 != (uint)(10))
						{
							goto IL_0037;
						}
						goto IL_00f9;
					default:
						num = ((num2 > (uint)ExprUtility.Add((-201418147), (201418157))) ? 4 : 0);
						continue;
					case 7:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_00f9:
						num = 2;
						continue;
						IL_0037:
						num = 7;
						continue;
						IL_0149:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
