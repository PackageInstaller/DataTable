namespace Cfg.Myidol
{
	public sealed class TbLetterTagWeight : IMessage<TbLetterTagWeight>, IMessage, IEquatable<TbLetterTagWeight>, IDeepCloneable<TbLetterTagWeight>, IBufferMessage
	{
		private static readonly MessageParser<TbLetterTagWeight> _parser = new MessageParser<TbLetterTagWeight>(() => new TbLetterTagWeight());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CLetterTagWeight> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CLetterTagWeight>)(CLetterTagWeight.Parser));

		private readonly RepeatedField<CLetterTagWeight> dataList_ = new RepeatedField<CLetterTagWeight>();

		[DebuggerNonUserCode]
		public static MessageParser<TbLetterTagWeight> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgMyidolReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1698596379), (-1555418321))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbLetterTagWeight.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CLetterTagWeight> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbLetterTagWeight()
		{
		}

		[DebuggerNonUserCode]
		public TbLetterTagWeight(TbLetterTagWeight other)
			: this()
		{
			dataList_ = ((RepeatedField<CLetterTagWeight>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbLetterTagWeight Clone()
		{
			return new TbLetterTagWeight(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbLetterTagWeight)(this)).Equals((TbLetterTagWeight)(other as TbLetterTagWeight));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbLetterTagWeight other)
		{
			int num = ((other == null) ? 0 : 4);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 4:
					num = ((other == this) ? 5 : 3);
					break;
				case 3:
					num = (((RepeatedField<CLetterTagWeight>)(dataList_)).Equals((RepeatedField<CLetterTagWeight>)(other.dataList_)) ? 2 : 1);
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
				default:
					num2 = 1;
					num2 = ExprUtility.Xor((num2), (dataList_.GetHashCode()));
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
					((RepeatedField<CLetterTagWeight>)(dataList_)).WriteTo(ref output, (FieldCodec<CLetterTagWeight>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<CLetterTagWeight>)(dataList_)).CalculateSize((FieldCodec<CLetterTagWeight>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_004c;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				}
				break;
				IL_004c:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbLetterTagWeight other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CLetterTagWeight>)(dataList_)).Add((IEnumerable<CLetterTagWeight>)(other.dataList_));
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
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 0 : 2);
						continue;
					case 2:
						((RepeatedField<CLetterTagWeight>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CLetterTagWeight>)(_repeated_dataList_codec));
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
