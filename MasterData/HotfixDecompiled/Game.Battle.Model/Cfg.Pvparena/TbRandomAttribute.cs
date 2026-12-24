namespace Cfg.Pvparena
{
	public sealed class TbRandomAttribute : IMessage<TbRandomAttribute>, IMessage, IEquatable<TbRandomAttribute>, IDeepCloneable<TbRandomAttribute>, IBufferMessage
	{
		private static readonly MessageParser<TbRandomAttribute> _parser = new MessageParser<TbRandomAttribute>(() => new TbRandomAttribute());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CRandomAttribute> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CRandomAttribute>)(CRandomAttribute.Parser));

		private readonly RepeatedField<CRandomAttribute> dataList_ = new RepeatedField<CRandomAttribute>();

		[DebuggerNonUserCode]
		public static MessageParser<TbRandomAttribute> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPvparenaReflection.Descriptor)).MessageTypes[11];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbRandomAttribute.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CRandomAttribute> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbRandomAttribute()
		{
		}

		[DebuggerNonUserCode]
		public TbRandomAttribute(TbRandomAttribute other)
			: this()
		{
			dataList_ = ((RepeatedField<CRandomAttribute>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbRandomAttribute Clone()
		{
			return new TbRandomAttribute(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbRandomAttribute)(this)).Equals((TbRandomAttribute)(other as TbRandomAttribute));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbRandomAttribute other)
		{
			int num = ((other == null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((other != this) ? 4 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					num = ((!((RepeatedField<CRandomAttribute>)(dataList_)).Equals((RepeatedField<CRandomAttribute>)(other.dataList_))) ? 3 : 0);
					break;
				case 3:
					return (byte)(0) != 0;
				case 0:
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
				((RepeatedField<CRandomAttribute>)(dataList_)).WriteTo(ref output, (FieldCodec<CRandomAttribute>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<CRandomAttribute>)(dataList_)).CalculateSize((FieldCodec<CRandomAttribute>)(_repeated_dataList_codec));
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
		public void MergeFrom(TbRandomAttribute other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CRandomAttribute>)(dataList_)).Add((IEnumerable<CRandomAttribute>)(other.dataList_));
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
						((RepeatedField<CRandomAttribute>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CRandomAttribute>)(_repeated_dataList_codec));
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)(10)) ? 3 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}
