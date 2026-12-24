namespace Cfg.ChessCardShop
{
	public sealed class TbArenaShopConf : IMessage<TbArenaShopConf>, IMessage, IEquatable<TbArenaShopConf>, IDeepCloneable<TbArenaShopConf>, IBufferMessage
	{
		private static readonly MessageParser<TbArenaShopConf> _parser = new MessageParser<TbArenaShopConf>(() => new TbArenaShopConf());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CArenaShopConf> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.ChessCardShop.CArenaShopConf>)(Cfg.ChessCardShop.CArenaShopConf.Parser));

		private readonly RepeatedField<CArenaShopConf> dataList_ = new RepeatedField<CArenaShopConf>();

		[DebuggerNonUserCode]
		public static MessageParser<TbArenaShopConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgChessCardShopReflection.Descriptor)).MessageTypes[7];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.ChessCardShop.TbArenaShopConf.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CArenaShopConf> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbArenaShopConf()
		{
		}

		[DebuggerNonUserCode]
		public TbArenaShopConf(TbArenaShopConf other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.ChessCardShop.CArenaShopConf>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbArenaShopConf Clone()
		{
			return new TbArenaShopConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.ChessCardShop.TbArenaShopConf)(this)).Equals((Cfg.ChessCardShop.TbArenaShopConf)(other as TbArenaShopConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbArenaShopConf other)
		{
			int num = ((other != null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((other != this) ? 5 : 3);
					break;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					num = (((RepeatedField<Cfg.ChessCardShop.CArenaShopConf>)(dataList_)).Equals((RepeatedField<Cfg.ChessCardShop.CArenaShopConf>)(other.dataList_)) ? 1 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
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
					num2 = 1;
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_003a;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_003a:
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
					((RepeatedField<Cfg.ChessCardShop.CArenaShopConf>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.ChessCardShop.CArenaShopConf>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.ChessCardShop.CArenaShopConf>)(dataList_)).CalculateSize((FieldCodec<Cfg.ChessCardShop.CArenaShopConf>)(_repeated_dataList_codec))));
					if (_unknownFields != null)
					{
						goto IL_004d;
					}
					break;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				}
				break;
				IL_004d:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbArenaShopConf other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.ChessCardShop.CArenaShopConf>)(dataList_)).Add((IEnumerable<Cfg.ChessCardShop.CArenaShopConf>)(other.dataList_));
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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						((RepeatedField<Cfg.ChessCardShop.CArenaShopConf>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.ChessCardShop.CArenaShopConf>)(_repeated_dataList_codec));
						break;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 1 : 0);
						continue;
					case 2:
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
