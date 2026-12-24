namespace Cfg
{
	public sealed class StoryRandomChoiceInfoMsg : IMessage<StoryRandomChoiceInfoMsg>, IMessage, IEquatable<StoryRandomChoiceInfoMsg>, IDeepCloneable<StoryRandomChoiceInfoMsg>, IBufferMessage
	{
		private static readonly MessageParser<StoryRandomChoiceInfoMsg> _parser = new MessageParser<StoryRandomChoiceInfoMsg>(() => new StoryRandomChoiceInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int DataFieldNumber = 1;

		private static readonly FieldCodec<StoryRandomChoiceData> _repeated_data_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<StoryRandomChoiceData>)(StoryRandomChoiceData.Parser));

		private readonly RepeatedField<StoryRandomChoiceData> data_ = new RepeatedField<StoryRandomChoiceData>();

		[DebuggerNonUserCode]
		public static MessageParser<StoryRandomChoiceInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(StoryRandomChoiceReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => StoryRandomChoiceInfoMsg.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<StoryRandomChoiceData> Data => data_;

		[DebuggerNonUserCode]
		public StoryRandomChoiceInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public StoryRandomChoiceInfoMsg(StoryRandomChoiceInfoMsg other)
			: this()
		{
			data_ = ((RepeatedField<StoryRandomChoiceData>)(other.data_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public StoryRandomChoiceInfoMsg Clone()
		{
			return new StoryRandomChoiceInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((StoryRandomChoiceInfoMsg)(this)).Equals((StoryRandomChoiceInfoMsg)(other as StoryRandomChoiceInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(StoryRandomChoiceInfoMsg other)
		{
			int num = ((other == null) ? 4 : 2);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((other != this) ? 1 : 0);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)(1) != 0;
				case 1:
					num = (((RepeatedField<StoryRandomChoiceData>)(data_)).Equals((RepeatedField<StoryRandomChoiceData>)(other.data_)) ? 5 : 3);
					break;
				case 5:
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
					num2 = ExprUtility.Xor((num2), (data_.GetHashCode()));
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
				((RepeatedField<StoryRandomChoiceData>)(data_)).WriteTo(ref output, (FieldCodec<StoryRandomChoiceData>)(_repeated_data_codec));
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
					num2 += ((RepeatedField<StoryRandomChoiceData>)(data_)).CalculateSize((FieldCodec<StoryRandomChoiceData>)(_repeated_data_codec));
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
		public void MergeFrom(StoryRandomChoiceInfoMsg other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<StoryRandomChoiceData>)(data_)).Add((IEnumerable<StoryRandomChoiceData>)(other.data_));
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
					case 1:
						((RepeatedField<StoryRandomChoiceData>)(data_)).AddEntriesFrom(ref input, (FieldCodec<StoryRandomChoiceData>)(_repeated_data_codec));
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
