namespace Cfg
{
	public sealed class StoryCmdInfoMsg : IMessage<StoryCmdInfoMsg>, IMessage, IEquatable<StoryCmdInfoMsg>, IDeepCloneable<StoryCmdInfoMsg>, IBufferMessage
	{
		private static readonly MessageParser<StoryCmdInfoMsg> _parser = new MessageParser<StoryCmdInfoMsg>(() => new StoryCmdInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int DataFieldNumber = 1;

		private static readonly FieldCodec<StoryCmdStoryInfo> _repeated_data_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<StoryCmdStoryInfo>)(StoryCmdStoryInfo.Parser));

		private readonly RepeatedField<StoryCmdStoryInfo> data_ = new RepeatedField<StoryCmdStoryInfo>();

		[DebuggerNonUserCode]
		public static MessageParser<StoryCmdInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(StoryCmdReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => StoryCmdInfoMsg.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<StoryCmdStoryInfo> Data => data_;

		[DebuggerNonUserCode]
		public StoryCmdInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public StoryCmdInfoMsg(StoryCmdInfoMsg other)
			: this()
		{
			data_ = ((RepeatedField<StoryCmdStoryInfo>)(other.data_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public StoryCmdInfoMsg Clone()
		{
			return new StoryCmdInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((StoryCmdInfoMsg)(this)).Equals((StoryCmdInfoMsg)(other as StoryCmdInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(StoryCmdInfoMsg other)
		{
			int num = ((other == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(1) != 0;
				case 0:
					num = ((other == this) ? 1 : 2);
					break;
				case 2:
					num = (((RepeatedField<StoryCmdStoryInfo>)(data_)).Equals((RepeatedField<StoryCmdStoryInfo>)(other.data_)) ? 5 : 4);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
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
				default:
					num2 = 1;
					num2 ^= data_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0042;
					}
					break;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_0042:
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
					((RepeatedField<StoryCmdStoryInfo>)(data_)).WriteTo(ref output, (FieldCodec<StoryCmdStoryInfo>)(_repeated_data_codec));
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
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 += ((RepeatedField<StoryCmdStoryInfo>)(data_)).CalculateSize((FieldCodec<StoryCmdStoryInfo>)(_repeated_data_codec));
					if (_unknownFields != null)
					{
						goto IL_0055;
					}
					break;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_0055:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(StoryCmdInfoMsg other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<StoryCmdStoryInfo>)(data_)).Add((IEnumerable<StoryCmdStoryInfo>)(other.data_));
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
					case 1:
						((RepeatedField<StoryCmdStoryInfo>)(data_)).AddEntriesFrom(ref input, (FieldCodec<StoryCmdStoryInfo>)(_repeated_data_codec));
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)(10)) ? 0 : 1);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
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
