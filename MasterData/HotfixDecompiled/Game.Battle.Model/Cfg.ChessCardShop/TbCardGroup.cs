namespace Cfg.ChessCardShop
{
	public sealed class TbCardGroup : IMessage<TbCardGroup>, IMessage, IEquatable<TbCardGroup>, IDeepCloneable<TbCardGroup>, IBufferMessage
	{
		private static readonly MessageParser<TbCardGroup> _parser = new MessageParser<TbCardGroup>(() => new TbCardGroup());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CCardGroup> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<Cfg.ChessCardShop.CCardGroup>)(Cfg.ChessCardShop.CCardGroup.Parser));

		private readonly RepeatedField<CCardGroup> dataList_ = new RepeatedField<CCardGroup>();

		[DebuggerNonUserCode]
		public static MessageParser<TbCardGroup> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgChessCardShopReflection.Descriptor)).MessageTypes[8];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.ChessCardShop.TbCardGroup.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CCardGroup> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbCardGroup()
		{
		}

		[DebuggerNonUserCode]
		public TbCardGroup(TbCardGroup other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.ChessCardShop.CCardGroup>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbCardGroup Clone()
		{
			return new TbCardGroup(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.ChessCardShop.TbCardGroup)(this)).Equals((Cfg.ChessCardShop.TbCardGroup)(other as TbCardGroup));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbCardGroup other)
		{
			int num = ((other == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 5:
					num = ((!((RepeatedField<Cfg.ChessCardShop.CCardGroup>)(dataList_)).Equals((RepeatedField<Cfg.ChessCardShop.CCardGroup>)(other.dataList_))) ? 2 : 1);
					break;
				case 4:
					return (byte)(1) != 0;
				case 0:
					num = ((other == this) ? 4 : 5);
					break;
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
					num2 = ExprUtility.Xor((num2), (dataList_.GetHashCode()));
					if (_unknownFields != null)
					{
						goto IL_005b;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_005b:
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
					((RepeatedField<Cfg.ChessCardShop.CCardGroup>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.ChessCardShop.CCardGroup>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.ChessCardShop.CCardGroup>)(dataList_)).CalculateSize((FieldCodec<Cfg.ChessCardShop.CCardGroup>)(_repeated_dataList_codec))));
					if (_unknownFields != null)
					{
						goto IL_006a;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_006a:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbCardGroup other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.ChessCardShop.CCardGroup>)(dataList_)).Add((IEnumerable<Cfg.ChessCardShop.CCardGroup>)(other.dataList_));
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
					case 3:
						((RepeatedField<Cfg.ChessCardShop.CCardGroup>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.ChessCardShop.CCardGroup>)(_repeated_dataList_codec));
						break;
					default:
						num = ((num2 != (uint)(10)) ? 2 : 3);
						continue;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
