namespace Cfg.Numeric
{
	public sealed class TbNumericCodeMap : IMessage<TbNumericCodeMap>, IMessage, IEquatable<TbNumericCodeMap>, IDeepCloneable<TbNumericCodeMap>, IBufferMessage
	{
		private static readonly MessageParser<TbNumericCodeMap> _parser = new MessageParser<TbNumericCodeMap>(() => new TbNumericCodeMap());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CNumericCodeMap> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Numeric.CNumericCodeMap>)(Cfg.Numeric.CNumericCodeMap.Parser));

		private readonly RepeatedField<CNumericCodeMap> dataList_ = new RepeatedField<CNumericCodeMap>();

		[DebuggerNonUserCode]
		public static MessageParser<TbNumericCodeMap> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgNumericReflection.Descriptor)).MessageTypes[8];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Numeric.TbNumericCodeMap.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CNumericCodeMap> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbNumericCodeMap()
		{
		}

		[DebuggerNonUserCode]
		public TbNumericCodeMap(TbNumericCodeMap other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Numeric.CNumericCodeMap>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbNumericCodeMap Clone()
		{
			return new TbNumericCodeMap(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Numeric.TbNumericCodeMap)(this)).Equals((Cfg.Numeric.TbNumericCodeMap)(other as TbNumericCodeMap));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbNumericCodeMap other)
		{
			int num = ((other == null) ? 2 : 4);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!((RepeatedField<Cfg.Numeric.CNumericCodeMap>)(dataList_)).Equals((RepeatedField<Cfg.Numeric.CNumericCodeMap>)(other.dataList_))) ? 3 : 0);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((other != this) ? 1 : 5);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)(1) != 0;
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
					num2 = ExprUtility.Xor((num2), (dataList_.GetHashCode()));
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
				default:
					((RepeatedField<Cfg.Numeric.CNumericCodeMap>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Numeric.CNumericCodeMap>)(_repeated_dataList_codec));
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
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					num2 += ((RepeatedField<Cfg.Numeric.CNumericCodeMap>)(dataList_)).CalculateSize((FieldCodec<Cfg.Numeric.CNumericCodeMap>)(_repeated_dataList_codec));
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
		public void MergeFrom(TbNumericCodeMap other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Numeric.CNumericCodeMap>)(dataList_)).Add((IEnumerable<Cfg.Numeric.CNumericCodeMap>)(other.dataList_));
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
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 0 : 1);
						continue;
					case 0:
						((RepeatedField<Cfg.Numeric.CNumericCodeMap>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Numeric.CNumericCodeMap>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
