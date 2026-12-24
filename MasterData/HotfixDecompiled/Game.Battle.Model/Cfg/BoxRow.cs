namespace Cfg
{
	public sealed class BoxRow : IMessage<BoxRow>, IMessage, IEquatable<BoxRow>, IDeepCloneable<BoxRow>, IBufferMessage
	{
		private static readonly MessageParser<BoxRow> _parser = new MessageParser<BoxRow>(() => new BoxRow());

		private UnknownFieldSet _unknownFields;

		public const int ElementsFieldNumber = 1;

		private static readonly FieldCodec<BoxCell> _repeated_elements_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<BoxCell>)(BoxCell.Parser));

		private readonly RepeatedField<BoxCell> elements_ = new RepeatedField<BoxCell>();

		[DebuggerNonUserCode]
		public static MessageParser<BoxRow> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CellBoxReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => BoxRow.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<BoxCell> Elements => elements_;

		[DebuggerNonUserCode]
		public BoxRow()
		{
		}

		[DebuggerNonUserCode]
		public BoxRow(BoxRow other)
			: this()
		{
			elements_ = ((RepeatedField<BoxCell>)(other.elements_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public BoxRow Clone()
		{
			return new BoxRow(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((BoxRow)(this)).Equals((BoxRow)(other as BoxRow));
		}

		[DebuggerNonUserCode]
		public bool Equals(BoxRow other)
		{
			int num = ((other == null) ? 4 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(1) != 0;
				case 2:
					num = ((other == this) ? 1 : 3);
					break;
				case 5:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((!((RepeatedField<BoxCell>)(elements_)).Equals((RepeatedField<BoxCell>)(other.elements_))) ? 5 : 0);
					break;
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
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = 1;
					num2 = ExprUtility.Xor((num2), (elements_.GetHashCode()));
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
				case 0:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				((RepeatedField<BoxCell>)(elements_)).WriteTo(ref output, (FieldCodec<BoxCell>)(_repeated_elements_codec));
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
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					num2 += ((RepeatedField<BoxCell>)(elements_)).CalculateSize((FieldCodec<BoxCell>)(_repeated_elements_codec));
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
		public void MergeFrom(BoxRow other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<BoxCell>)(elements_)).Add((IEnumerable<BoxCell>)(other.elements_));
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
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 2 : 1);
						continue;
					case 1:
						((RepeatedField<BoxCell>)(elements_)).AddEntriesFrom(ref input, (FieldCodec<BoxCell>)(_repeated_elements_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
