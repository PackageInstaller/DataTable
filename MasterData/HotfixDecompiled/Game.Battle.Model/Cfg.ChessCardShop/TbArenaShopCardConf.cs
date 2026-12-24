namespace Cfg.ChessCardShop
{
	public sealed class TbArenaShopCardConf : IMessage<TbArenaShopCardConf>, IMessage, IEquatable<TbArenaShopCardConf>, IDeepCloneable<TbArenaShopCardConf>, IBufferMessage
	{
		private static readonly MessageParser<TbArenaShopCardConf> _parser = new MessageParser<TbArenaShopCardConf>(() => new TbArenaShopCardConf());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CArenaShopCardConf> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.ChessCardShop.CArenaShopCardConf>)(Cfg.ChessCardShop.CArenaShopCardConf.Parser));

		private readonly RepeatedField<CArenaShopCardConf> dataList_ = new RepeatedField<CArenaShopCardConf>();

		[DebuggerNonUserCode]
		public static MessageParser<TbArenaShopCardConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgChessCardShopReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.ChessCardShop.TbArenaShopCardConf.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CArenaShopCardConf> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbArenaShopCardConf()
		{
		}

		[DebuggerNonUserCode]
		public TbArenaShopCardConf(TbArenaShopCardConf other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.ChessCardShop.CArenaShopCardConf>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbArenaShopCardConf Clone()
		{
			return new TbArenaShopCardConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.ChessCardShop.TbArenaShopCardConf)(this)).Equals((Cfg.ChessCardShop.TbArenaShopCardConf)(other as TbArenaShopCardConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbArenaShopCardConf other)
		{
			int num = ((other == null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((other != this) ? 4 : 5);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				case 4:
					num = (((RepeatedField<Cfg.ChessCardShop.CArenaShopCardConf>)(dataList_)).Equals((RepeatedField<Cfg.ChessCardShop.CArenaShopCardConf>)(other.dataList_)) ? 0 : 3);
					break;
				case 0:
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
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
					break;
				}
				break;
				IL_0016:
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
				((RepeatedField<Cfg.ChessCardShop.CArenaShopCardConf>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.ChessCardShop.CArenaShopCardConf>)(_repeated_dataList_codec));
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
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 += ((RepeatedField<Cfg.ChessCardShop.CArenaShopCardConf>)(dataList_)).CalculateSize((FieldCodec<Cfg.ChessCardShop.CArenaShopCardConf>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_004d;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_004d:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbArenaShopCardConf other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.ChessCardShop.CArenaShopCardConf>)(dataList_)).Add((IEnumerable<Cfg.ChessCardShop.CArenaShopCardConf>)(other.dataList_));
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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((RepeatedField<Cfg.ChessCardShop.CArenaShopCardConf>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.ChessCardShop.CArenaShopCardConf>)(_repeated_dataList_codec));
						break;
					default:
						num = ((num2 != (uint)(10)) ? 1 : 2);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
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
