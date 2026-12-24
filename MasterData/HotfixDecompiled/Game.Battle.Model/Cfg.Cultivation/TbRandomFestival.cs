namespace Cfg.Cultivation
{
	public sealed class TbRandomFestival : IMessage<TbRandomFestival>, IMessage, IEquatable<TbRandomFestival>, IDeepCloneable<TbRandomFestival>, IBufferMessage
	{
		private static readonly MessageParser<TbRandomFestival> _parser = new MessageParser<TbRandomFestival>(() => new TbRandomFestival());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CRandomFestival> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CRandomFestival>)(CRandomFestival.Parser));

		private readonly RepeatedField<CRandomFestival> dataList_ = new RepeatedField<CRandomFestival>();

		[DebuggerNonUserCode]
		public static MessageParser<TbRandomFestival> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[119];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbRandomFestival.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CRandomFestival> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbRandomFestival()
		{
		}

		[DebuggerNonUserCode]
		public TbRandomFestival(TbRandomFestival other)
			: this()
		{
			dataList_ = ((RepeatedField<CRandomFestival>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbRandomFestival Clone()
		{
			return new TbRandomFestival(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbRandomFestival)(this)).Equals((TbRandomFestival)(other as TbRandomFestival));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbRandomFestival other)
		{
			int num = ((other != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = (((RepeatedField<CRandomFestival>)(dataList_)).Equals((RepeatedField<CRandomFestival>)(other.dataList_)) ? 4 : 5);
					break;
				case 5:
					return (byte)(0) != 0;
				case 1:
					num = ((other == this) ? 2 : 3);
					break;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
						goto IL_0052;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_0052:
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
					((RepeatedField<CRandomFestival>)(dataList_)).WriteTo(ref output, (FieldCodec<CRandomFestival>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 = ExprUtility.Add((num2), (((RepeatedField<CRandomFestival>)(dataList_)).CalculateSize((FieldCodec<CRandomFestival>)(_repeated_dataList_codec))));
					if (_unknownFields != null)
					{
						goto IL_0073;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_0073:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbRandomFestival other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CRandomFestival>)(dataList_)).Add((IEnumerable<CRandomFestival>)(other.dataList_));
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
					case 3:
						((RepeatedField<CRandomFestival>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CRandomFestival>)(_repeated_dataList_codec));
						break;
					default:
						num = ((num2 != (uint)(10)) ? 1 : 3);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
