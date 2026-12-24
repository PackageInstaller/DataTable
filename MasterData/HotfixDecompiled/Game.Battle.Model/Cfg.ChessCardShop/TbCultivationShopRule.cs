namespace Cfg.ChessCardShop
{
	public sealed class TbCultivationShopRule : IMessage<TbCultivationShopRule>, IMessage, IEquatable<TbCultivationShopRule>, IDeepCloneable<TbCultivationShopRule>, IBufferMessage
	{
		private static readonly MessageParser<TbCultivationShopRule> _parser = new MessageParser<TbCultivationShopRule>(() => new TbCultivationShopRule());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CCultivationShopRule> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.ChessCardShop.CCultivationShopRule>)(Cfg.ChessCardShop.CCultivationShopRule.Parser));

		private readonly RepeatedField<CCultivationShopRule> dataList_ = new RepeatedField<CCultivationShopRule>();

		[DebuggerNonUserCode]
		public static MessageParser<TbCultivationShopRule> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgChessCardShopReflection.Descriptor)).MessageTypes[9];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.ChessCardShop.TbCultivationShopRule.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CCultivationShopRule> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbCultivationShopRule()
		{
		}

		[DebuggerNonUserCode]
		public TbCultivationShopRule(TbCultivationShopRule other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.ChessCardShop.CCultivationShopRule>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbCultivationShopRule Clone()
		{
			return new TbCultivationShopRule(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.ChessCardShop.TbCultivationShopRule)(this)).Equals((Cfg.ChessCardShop.TbCultivationShopRule)(other as TbCultivationShopRule));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbCultivationShopRule other)
		{
			int num = ((other == null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((other != this) ? 3 : 2);
					break;
				case 5:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(1) != 0;
				case 3:
					num = (((RepeatedField<Cfg.ChessCardShop.CCultivationShopRule>)(dataList_)).Equals((RepeatedField<Cfg.ChessCardShop.CCultivationShopRule>)(other.dataList_)) ? 4 : 5);
					break;
				case 4:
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
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_004b;
					}
					break;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_004b:
				num = 1;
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
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((RepeatedField<Cfg.ChessCardShop.CCultivationShopRule>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.ChessCardShop.CCultivationShopRule>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						break;
					}
					return;
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				num = 1;
			}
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
				default:
					num2 = 0;
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.ChessCardShop.CCultivationShopRule>)(dataList_)).CalculateSize((FieldCodec<Cfg.ChessCardShop.CCultivationShopRule>)(_repeated_dataList_codec))));
					if (_unknownFields != null)
					{
						goto IL_001e;
					}
					break;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_001e:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbCultivationShopRule other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.ChessCardShop.CCultivationShopRule>)(dataList_)).Add((IEnumerable<Cfg.ChessCardShop.CCultivationShopRule>)(other.dataList_));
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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((RepeatedField<Cfg.ChessCardShop.CCultivationShopRule>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.ChessCardShop.CCultivationShopRule>)(_repeated_dataList_codec));
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					default:
						num = ((num2 != (uint)(10)) ? 0 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}
