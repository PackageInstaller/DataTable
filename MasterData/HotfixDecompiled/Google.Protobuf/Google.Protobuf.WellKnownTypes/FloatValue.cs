namespace Google.Protobuf.WellKnownTypes
{
	public sealed class FloatValue : IMessage<FloatValue>, IMessage, IEquatable<FloatValue>, IDeepCloneable<FloatValue>, IBufferMessage
	{
		private static readonly MessageParser<FloatValue> _parser = new MessageParser<FloatValue>(() => new FloatValue());

		private UnknownFieldSet _unknownFields;

		public const int ValueFieldNumber = 1;

		private float value_;

		[DebuggerNonUserCode]
		public static MessageParser<FloatValue> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => WrappersReflection.Descriptor.MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Descriptor;

		[DebuggerNonUserCode]
		public float Value
		{
			get
			{
				return value_;
			}
			set
			{
				value_ = value;
			}
		}

		[DebuggerNonUserCode]
		public FloatValue()
		{
		}

		[DebuggerNonUserCode]
		public FloatValue(FloatValue other)
			: this()
		{
			value_ = other.value_;
			_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
		}

		[DebuggerNonUserCode]
		public FloatValue Clone()
		{
			return new FloatValue(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return Equals(other as FloatValue);
		}

		[DebuggerNonUserCode]
		public bool Equals(FloatValue other)
		{
			if (other == null)
			{
				return false;
			}
			if (other == this)
			{
				return true;
			}
			if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Value, other.Value))
			{
				return false;
			}
			return object.Equals(_unknownFields, other._unknownFields);
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 1;
			if (Value != 0f)
			{
				num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Value);
			}
			if (_unknownFields != null)
			{
				num ^= _unknownFields.GetHashCode();
			}
			return num;
		}

		[DebuggerNonUserCode]
		public override string ToString()
		{
			return JsonFormatter.ToDiagnosticString(this);
		}

		[DebuggerNonUserCode]
		public void WriteTo(CodedOutputStream output)
		{
			output.WriteRawMessage(this);
		}

		[DebuggerNonUserCode]
		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			if (Value != 0f)
			{
				output.WriteRawTag(13);
				output.WriteFloat(Value);
			}
			if (_unknownFields != null)
			{
				_unknownFields.WriteTo(ref output);
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 0;
			if (Value != 0f)
			{
				num += 5;
			}
			if (_unknownFields != null)
			{
				num += _unknownFields.CalculateSize();
			}
			return num;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(FloatValue other)
		{
			if (other != null)
			{
				if (other.Value != 0f)
				{
					Value = other.Value;
				}
				_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
			}
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CodedInputStream input)
		{
			input.ReadRawMessage(this);
		}

		[DebuggerNonUserCode]
		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			uint num;
			while ((num = input.ReadTag()) != 0)
			{
				if (num != 13)
				{
					_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				}
				else
				{
					Value = input.ReadFloat();
				}
			}
		}
	}
}
