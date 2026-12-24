namespace Cfg.Pvparena
{
	public sealed class TbRandomStyle : IMessage<TbRandomStyle>, IMessage, IEquatable<TbRandomStyle>, IDeepCloneable<TbRandomStyle>, IBufferMessage
	{
		private static readonly MessageParser<TbRandomStyle> _parser = new MessageParser<TbRandomStyle>(() => new TbRandomStyle());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CRandomStyle> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<CRandomStyle>)(CRandomStyle.Parser));

		private readonly RepeatedField<CRandomStyle> dataList_ = new RepeatedField<CRandomStyle>();

		[DebuggerNonUserCode]
		public static MessageParser<TbRandomStyle> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPvparenaReflection.Descriptor)).MessageTypes[13];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbRandomStyle.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CRandomStyle> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbRandomStyle()
		{
		}

		[DebuggerNonUserCode]
		public TbRandomStyle(TbRandomStyle other)
			: this()
		{
			dataList_ = ((RepeatedField<CRandomStyle>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbRandomStyle Clone()
		{
			return new TbRandomStyle(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbRandomStyle)(this)).Equals((TbRandomStyle)(other as TbRandomStyle));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbRandomStyle other)
		{
			int num = ((other != null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((other != this) ? 1 : 4);
					break;
				case 3:
					return (byte)(0) != 0;
				case 1:
					num = (((RepeatedField<CRandomStyle>)(dataList_)).Equals((RepeatedField<CRandomStyle>)(other.dataList_)) ? 5 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)(1) != 0;
				case 5:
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
						goto IL_0053;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_0053:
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
					((RepeatedField<CRandomStyle>)(dataList_)).WriteTo(ref output, (FieldCodec<CRandomStyle>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<CRandomStyle>)(dataList_)).CalculateSize((FieldCodec<CRandomStyle>)(_repeated_dataList_codec));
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
		public void MergeFrom(TbRandomStyle other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CRandomStyle>)(dataList_)).Add((IEnumerable<CRandomStyle>)(other.dataList_));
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
					default:
						num = ((num2 == (uint)(10)) ? 2 : 1);
						continue;
					case 2:
						((RepeatedField<CRandomStyle>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CRandomStyle>)(_repeated_dataList_codec));
						break;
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
