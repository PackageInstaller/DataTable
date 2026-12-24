namespace Cfg.Token
{
	public sealed class TbTokenTemplete : IMessage<TbTokenTemplete>, IMessage, IEquatable<TbTokenTemplete>, IDeepCloneable<TbTokenTemplete>, IBufferMessage
	{
		private static readonly MessageParser<TbTokenTemplete> _parser = new MessageParser<TbTokenTemplete>(() => new TbTokenTemplete());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CTokenTemplete> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Token.CTokenTemplete>)(Cfg.Token.CTokenTemplete.Parser));

		private readonly RepeatedField<CTokenTemplete> dataList_ = new RepeatedField<CTokenTemplete>();

		[DebuggerNonUserCode]
		public static MessageParser<TbTokenTemplete> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTokenReflection.Descriptor)).MessageTypes[4];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Token.TbTokenTemplete.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CTokenTemplete> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbTokenTemplete()
		{
		}

		[DebuggerNonUserCode]
		public TbTokenTemplete(TbTokenTemplete other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Token.CTokenTemplete>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbTokenTemplete Clone()
		{
			return new TbTokenTemplete(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Token.TbTokenTemplete)(this)).Equals((Cfg.Token.TbTokenTemplete)(other as TbTokenTemplete));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbTokenTemplete other)
		{
			int num = ((other == null) ? 5 : 4);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((other != this) ? 3 : 0);
					break;
				case 0:
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = (((RepeatedField<Cfg.Token.CTokenTemplete>)(dataList_)).Equals((RepeatedField<Cfg.Token.CTokenTemplete>)(other.dataList_)) ? 2 : 1);
					break;
				case 2:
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
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					num2 = ExprUtility.Xor((num2), (dataList_.GetHashCode()));
					if (_unknownFields != null)
					{
						goto IL_002e;
					}
					break;
				}
				break;
				IL_002e:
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
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				((RepeatedField<Cfg.Token.CTokenTemplete>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Token.CTokenTemplete>)(_repeated_dataList_codec));
				if (_unknownFields != null)
				{
					num = 1;
					continue;
				}
				return;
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
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 += ((RepeatedField<Cfg.Token.CTokenTemplete>)(dataList_)).CalculateSize((FieldCodec<Cfg.Token.CTokenTemplete>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_001e;
					}
					break;
				}
				break;
				IL_001e:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbTokenTemplete other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Token.CTokenTemplete>)(dataList_)).Add((IEnumerable<Cfg.Token.CTokenTemplete>)(other.dataList_));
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
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 1:
						((RepeatedField<Cfg.Token.CTokenTemplete>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Token.CTokenTemplete>)(_repeated_dataList_codec));
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)(10)) ? 3 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}
