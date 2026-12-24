namespace Cfg.Style
{
	public sealed class TBCharacterStyle : IMessage<TBCharacterStyle>, IMessage, IEquatable<TBCharacterStyle>, IDeepCloneable<TBCharacterStyle>, IBufferMessage
	{
		private static readonly MessageParser<TBCharacterStyle> _parser = new MessageParser<TBCharacterStyle>(() => new TBCharacterStyle());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CCharacterStyle> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Style.CCharacterStyle>)(Cfg.Style.CCharacterStyle.Parser));

		private readonly RepeatedField<CCharacterStyle> dataList_ = new RepeatedField<CCharacterStyle>();

		[DebuggerNonUserCode]
		public static MessageParser<TBCharacterStyle> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgStyleReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Style.TBCharacterStyle.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CCharacterStyle> DataList => dataList_;

		[DebuggerNonUserCode]
		public TBCharacterStyle()
		{
		}

		[DebuggerNonUserCode]
		public TBCharacterStyle(TBCharacterStyle other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Style.CCharacterStyle>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TBCharacterStyle Clone()
		{
			return new TBCharacterStyle(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Style.TBCharacterStyle)(this)).Equals((Cfg.Style.TBCharacterStyle)(other as TBCharacterStyle));
		}

		[DebuggerNonUserCode]
		public bool Equals(TBCharacterStyle other)
		{
			int num = ((other != null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					num = (((RepeatedField<Cfg.Style.CCharacterStyle>)(dataList_)).Equals((RepeatedField<Cfg.Style.CCharacterStyle>)(other.dataList_)) ? 4 : 1);
					break;
				case 2:
					num = ((other == this) ? 0 : 5);
					break;
				case 4:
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
						goto IL_004a;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_004a:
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
				((RepeatedField<Cfg.Style.CCharacterStyle>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Style.CCharacterStyle>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 += ((RepeatedField<Cfg.Style.CCharacterStyle>)(dataList_)).CalculateSize((FieldCodec<Cfg.Style.CCharacterStyle>)(_repeated_dataList_codec));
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
		public void MergeFrom(TBCharacterStyle other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Style.CCharacterStyle>)(dataList_)).Add((IEnumerable<Cfg.Style.CCharacterStyle>)(other.dataList_));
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
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					default:
						num = ((num2 == (uint)(10)) ? 1 : 2);
						continue;
					case 1:
						((RepeatedField<Cfg.Style.CCharacterStyle>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Style.CCharacterStyle>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
