namespace Vcm.Protocol
{
	public sealed class ZoneArenaShopTradeReq : IMessage<ZoneArenaShopTradeReq>, IMessage, IEquatable<ZoneArenaShopTradeReq>, IDeepCloneable<ZoneArenaShopTradeReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneArenaShopTradeReq> _parser = new MessageParser<ZoneArenaShopTradeReq>(() => new ZoneArenaShopTradeReq());

		private UnknownFieldSet _unknownFields;

		public const int SellCardListFieldNumber = 1;

		private static readonly FieldCodec<int> _repeated_sellCardList_codec = FieldCodec.ForInt32(((uint)(10)));

		private readonly RepeatedField<int> sellCardList_ = new RepeatedField<int>();

		public const int BuyCardListFieldNumber = 2;

		private static readonly FieldCodec<int> _repeated_buyCardList_codec = FieldCodec.ForInt32(((uint)18));

		private readonly RepeatedField<int> buyCardList_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneArenaShopTradeReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleArenaReflection.Descriptor)).MessageTypes[25];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneArenaShopTradeReq.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<int> SellCardList => sellCardList_;

		[DebuggerNonUserCode]
		public RepeatedField<int> BuyCardList => buyCardList_;

		[DebuggerNonUserCode]
		public ZoneArenaShopTradeReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneArenaShopTradeReq(ZoneArenaShopTradeReq other)
			: this()
		{
			sellCardList_ = ((RepeatedField<int>)(other.sellCardList_)).Clone();
			buyCardList_ = ((RepeatedField<int>)(other.buyCardList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneArenaShopTradeReq Clone()
		{
			return new ZoneArenaShopTradeReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneArenaShopTradeReq)(this)).Equals((ZoneArenaShopTradeReq)(other as ZoneArenaShopTradeReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneArenaShopTradeReq other)
		{
			int num = ((other != null) ? 2 : 4);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (((RepeatedField<int>)(buyCardList_)).Equals((RepeatedField<int>)(other.buyCardList_)) ? 7 : 3);
					break;
				case 3:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(1) != 0;
				case 6:
					num = ((!((RepeatedField<int>)(sellCardList_)).Equals((RepeatedField<int>)(other.sellCardList_))) ? 5 : 0);
					break;
				case 5:
					return (byte)(0) != 0;
				case 2:
					num = ((other != this) ? 6 : 1);
					break;
				case 7:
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
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 ^= sellCardList_.GetHashCode();
					num2 ^= buyCardList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0069;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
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
				default:
					((RepeatedField<int>)(sellCardList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_sellCardList_codec));
					((RepeatedField<int>)(buyCardList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_buyCardList_codec));
					if (_unknownFields != null)
					{
						break;
					}
					return;
				case 0:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				num = 0;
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
				default:
					num2 = 0;
					num2 += ((RepeatedField<int>)(sellCardList_)).CalculateSize((FieldCodec<int>)(_repeated_sellCardList_codec));
					num2 += ((RepeatedField<int>)(buyCardList_)).CalculateSize((FieldCodec<int>)(_repeated_buyCardList_codec));
					if (_unknownFields != null)
					{
						goto IL_0079;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_0079:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneArenaShopTradeReq other)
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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 <= (uint)ExprUtility.Add((-201418147), (201418157))) ? 7 : 8);
						continue;
					case 5:
						if (num2 == (uint)ExprUtility.Add((-201418147), (201418157)))
						{
							goto IL_012b;
						}
						goto IL_014c;
					case 7:
						if (num2 != (uint)8)
						{
							num = 5;
							continue;
						}
						goto IL_012b;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((RepeatedField<int>)(sellCardList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_sellCardList_codec));
						break;
					case 4:
						if (num2 == (uint)18)
						{
							goto IL_0136;
						}
						goto IL_014c;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 6;
						continue;
					case 0:
						((RepeatedField<int>)(buyCardList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_buyCardList_codec));
						break;
					case 8:
						{
							if (num2 != (uint)16)
							{
								num = 4;
								continue;
							}
							goto IL_0136;
						}
						IL_014c:
						num = 3;
						continue;
						IL_012b:
						num = 2;
						continue;
						IL_0136:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
