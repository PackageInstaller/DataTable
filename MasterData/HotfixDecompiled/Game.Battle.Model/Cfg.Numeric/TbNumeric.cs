namespace Cfg.Numeric
{
	public sealed class TbNumeric : IMessage<TbNumeric>, IMessage, IEquatable<TbNumeric>, IDeepCloneable<TbNumeric>, IBufferMessage
	{
		private static readonly MessageParser<TbNumeric> _parser = new MessageParser<TbNumeric>(() => new TbNumeric());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<Numeric> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<Cfg.Numeric.Numeric>)(Cfg.Numeric.Numeric.Parser));

		private readonly RepeatedField<Numeric> dataList_ = new RepeatedField<Numeric>();

		[DebuggerNonUserCode]
		public static MessageParser<TbNumeric> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgNumericReflection.Descriptor)).MessageTypes[7];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Numeric.TbNumeric.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<Numeric> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbNumeric()
		{
		}

		[DebuggerNonUserCode]
		public TbNumeric(TbNumeric other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Numeric.Numeric>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbNumeric Clone()
		{
			return new TbNumeric(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Numeric.TbNumeric)(this)).Equals((Cfg.Numeric.TbNumeric)(other as TbNumeric));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbNumeric other)
		{
			int num = ((other == null) ? 4 : 1);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 1:
					num = ((other == this) ? 0 : 3);
					break;
				case 3:
					num = (((RepeatedField<Cfg.Numeric.Numeric>)(dataList_)).Equals((RepeatedField<Cfg.Numeric.Numeric>)(other.dataList_)) ? 2 : 5);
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
					num2 ^= dataList_.GetHashCode();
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
				((RepeatedField<Cfg.Numeric.Numeric>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Numeric.Numeric>)(_repeated_dataList_codec));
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
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 += ((RepeatedField<Cfg.Numeric.Numeric>)(dataList_)).CalculateSize((FieldCodec<Cfg.Numeric.Numeric>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
					break;
				}
				break;
				IL_0016:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbNumeric other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Numeric.Numeric>)(dataList_)).Add((IEnumerable<Cfg.Numeric.Numeric>)(other.dataList_));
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
					default:
						num = ((num2 == (uint)(10)) ? 1 : 3);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((RepeatedField<Cfg.Numeric.Numeric>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Numeric.Numeric>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
