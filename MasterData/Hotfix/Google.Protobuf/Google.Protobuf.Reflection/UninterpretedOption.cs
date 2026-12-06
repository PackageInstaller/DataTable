using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf.Collections;

namespace Google.Protobuf.Reflection;

public sealed class UninterpretedOption : Object, IMessage<UninterpretedOption>, IMessage, IEquatable<UninterpretedOption>, IDeepCloneable<UninterpretedOption>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types : Object
	{
		public sealed class NamePart : Object, IMessage<NamePart>, IMessage, IEquatable<NamePart>, IDeepCloneable<NamePart>, IBufferMessage
		{
			private static readonly MessageParser<NamePart> _parser = new MessageParser<NamePart>(() => new NamePart());

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int NamePart_FieldNumber = 1;

			private static readonly string NamePart_DefaultValue = "";

			private string namePart_;

			public const int IsExtensionFieldNumber = 2;

			private static readonly bool IsExtensionDefaultValue = false;

			private bool isExtension_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<NamePart> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => UninterpretedOption.Descriptor.NestedTypes[0];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public string NamePart_
			{
				get
				{
					return namePart_ ?? NamePart_DefaultValue;
				}
				set
				{
					namePart_ = ProtoPreconditions.CheckNotNull(value, "value");
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasNamePart_ => namePart_ != null;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool IsExtension
			{
				get
				{
					if ((_hasBits0 & 1) != 0)
					{
						return isExtension_;
					}
					return IsExtensionDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					isExtension_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasIsExtension => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NamePart()
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0x78*/;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NamePart(NamePart other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				namePart_ = other.namePart_;
				isExtension_ = other.isExtension_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NamePart Clone()
			{
				return new NamePart(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearNamePart_()
			{
				namePart_ = null;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearIsExtension()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as NamePart);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(NamePart other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (NamePart_ != other.NamePart_)
				{
					return false;
				}
				if (IsExtension != other.IsExtension)
				{
					return false;
				}
				return Object.Equals((object)_unknownFields, (object)other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public unsafe override int GetHashCode()
			{
				int num = 1;
				if (HasNamePart_)
				{
					num ^= ((Object)NamePart_).GetHashCode();
				}
				if (HasIsExtension)
				{
					int num2 = num;
					bool isExtension = IsExtension;
					num = num2 ^ ((Boolean*)(&isExtension))->GetHashCode();
				}
				if (_unknownFields != null)
				{
					num ^= ((Object)_unknownFields).GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xEE*/;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream output)
			{
				output.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext output)
			{
				if (HasNamePart_)
				{
					output.WriteRawTag(10);
					output.WriteString(NamePart_);
				}
				if (HasIsExtension)
				{
					output.WriteRawTag(16);
					output.WriteBool(IsExtension);
				}
				if (_unknownFields != null)
				{
					_unknownFields.WriteTo(ref output);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (HasNamePart_)
				{
					num += 1 + CodedOutputStream.ComputeStringSize(NamePart_);
				}
				if (HasIsExtension)
				{
					num += 2;
				}
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(NamePart other)
			{
				if (other != null)
				{
					if (other.HasNamePart_)
					{
						NamePart_ = other.NamePart_;
					}
					if (other.HasIsExtension)
					{
						IsExtension = other.IsExtension;
					}
					_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream input)
			{
				input.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalMergeFrom(ref ParseContext input)
			{
				uint num;
				while ((num = input.ReadTag()) != 0)
				{
					switch (num)
					{
					default:
						_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
						break;
					case 10u:
						NamePart_ = input.ReadString();
						break;
					case 16u:
						IsExtension = input.ReadBool();
						break;
					}
				}
			}
		}
	}

	private static readonly MessageParser<UninterpretedOption> _parser = new MessageParser<UninterpretedOption>(() => new UninterpretedOption());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int NameFieldNumber = 2;

	private static readonly FieldCodec<Types.NamePart> _repeated_name_codec = FieldCodec.ForMessage(18u, Types.NamePart.Parser);

	private readonly RepeatedField<Types.NamePart> name_ = new RepeatedField<Types.NamePart>();

	public const int IdentifierValueFieldNumber = 3;

	private static readonly string IdentifierValueDefaultValue = "";

	private string identifierValue_;

	public const int PositiveIntValueFieldNumber = 4;

	private static readonly ulong PositiveIntValueDefaultValue = 0uL;

	private ulong positiveIntValue_;

	public const int NegativeIntValueFieldNumber = 5;

	private static readonly long NegativeIntValueDefaultValue = 0L;

	private long negativeIntValue_;

	public const int DoubleValueFieldNumber = 6;

	private static readonly double DoubleValueDefaultValue = 0.0;

	private double doubleValue_;

	public const int StringValueFieldNumber = 7;

	private static readonly ByteString StringValueDefaultValue = ByteString.Empty;

	private ByteString stringValue_;

	public const int AggregateValueFieldNumber = 8;

	private static readonly string AggregateValueDefaultValue = "";

	private string aggregateValue_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<UninterpretedOption> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => DescriptorReflection.Descriptor.MessageTypes[18];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Types.NamePart> Name => name_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string IdentifierValue
	{
		get
		{
			return identifierValue_ ?? IdentifierValueDefaultValue;
		}
		set
		{
			identifierValue_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasIdentifierValue => identifierValue_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong PositiveIntValue
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return positiveIntValue_;
			}
			return PositiveIntValueDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			positiveIntValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPositiveIntValue => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long NegativeIntValue
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return negativeIntValue_;
			}
			return NegativeIntValueDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			negativeIntValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNegativeIntValue => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public double DoubleValue
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return doubleValue_;
			}
			return DoubleValueDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			doubleValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDoubleValue => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ByteString StringValue
	{
		get
		{
			return stringValue_ ?? StringValueDefaultValue;
		}
		set
		{
			stringValue_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasStringValue => stringValue_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string AggregateValue
	{
		get
		{
			return aggregateValue_ ?? AggregateValueDefaultValue;
		}
		set
		{
			aggregateValue_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasAggregateValue => aggregateValue_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UninterpretedOption()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UninterpretedOption(UninterpretedOption other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		name_ = other.name_.Clone();
		identifierValue_ = other.identifierValue_;
		positiveIntValue_ = other.positiveIntValue_;
		negativeIntValue_ = other.negativeIntValue_;
		doubleValue_ = other.doubleValue_;
		stringValue_ = other.stringValue_;
		aggregateValue_ = other.aggregateValue_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UninterpretedOption Clone()
	{
		return new UninterpretedOption(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearIdentifierValue()
	{
		identifierValue_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPositiveIntValue()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNegativeIntValue()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDoubleValue()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearStringValue()
	{
		stringValue_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearAggregateValue()
	{
		aggregateValue_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as UninterpretedOption);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(UninterpretedOption other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!name_.Equals(other.name_))
		{
			return false;
		}
		if (IdentifierValue != other.IdentifierValue)
		{
			return false;
		}
		if (PositiveIntValue != other.PositiveIntValue)
		{
			return false;
		}
		if (NegativeIntValue != other.NegativeIntValue)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(DoubleValue, other.DoubleValue))
		{
			return false;
		}
		if (StringValue != other.StringValue)
		{
			return false;
		}
		if (AggregateValue != other.AggregateValue)
		{
			return false;
		}
		return Object.Equals((object)_unknownFields, (object)other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public unsafe override int GetHashCode()
	{
		int num = 1;
		num ^= ((Object)name_).GetHashCode();
		if (HasIdentifierValue)
		{
			num ^= ((Object)IdentifierValue).GetHashCode();
		}
		if (HasPositiveIntValue)
		{
			int num2 = num;
			ulong positiveIntValue = PositiveIntValue;
			num = num2 ^ ((UInt64*)(&positiveIntValue))->GetHashCode();
		}
		if (HasNegativeIntValue)
		{
			int num3 = num;
			long negativeIntValue = NegativeIntValue;
			num = num3 ^ ((Int64*)(&negativeIntValue))->GetHashCode();
		}
		if (HasDoubleValue)
		{
			num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(DoubleValue);
		}
		if (HasStringValue)
		{
			num ^= ((Object)StringValue).GetHashCode();
		}
		if (HasAggregateValue)
		{
			num ^= ((Object)AggregateValue).GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= ((Object)_unknownFields).GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return String.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		name_.WriteTo(ref output, _repeated_name_codec);
		if (HasIdentifierValue)
		{
			output.WriteRawTag(26);
			output.WriteString(IdentifierValue);
		}
		if (HasPositiveIntValue)
		{
			output.WriteRawTag(32);
			output.WriteUInt64(PositiveIntValue);
		}
		if (HasNegativeIntValue)
		{
			output.WriteRawTag(40);
			output.WriteInt64(NegativeIntValue);
		}
		if (HasDoubleValue)
		{
			output.WriteRawTag(49);
			output.WriteDouble(DoubleValue);
		}
		if (HasStringValue)
		{
			output.WriteRawTag(58);
			output.WriteBytes(StringValue);
		}
		if (HasAggregateValue)
		{
			output.WriteRawTag(66);
			output.WriteString(AggregateValue);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += name_.CalculateSize(_repeated_name_codec);
		if (HasIdentifierValue)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IdentifierValue);
		}
		if (HasPositiveIntValue)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(PositiveIntValue);
		}
		if (HasNegativeIntValue)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NegativeIntValue);
		}
		if (HasDoubleValue)
		{
			num += 9;
		}
		if (HasStringValue)
		{
			num += 1 + CodedOutputStream.ComputeBytesSize(StringValue);
		}
		if (HasAggregateValue)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AggregateValue);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(UninterpretedOption other)
	{
		if (other != null)
		{
			name_.Add(other.name_);
			if (other.HasIdentifierValue)
			{
				IdentifierValue = other.IdentifierValue;
			}
			if (other.HasPositiveIntValue)
			{
				PositiveIntValue = other.PositiveIntValue;
			}
			if (other.HasNegativeIntValue)
			{
				NegativeIntValue = other.NegativeIntValue;
			}
			if (other.HasDoubleValue)
			{
				DoubleValue = other.DoubleValue;
			}
			if (other.HasStringValue)
			{
				StringValue = other.StringValue;
			}
			if (other.HasAggregateValue)
			{
				AggregateValue = other.AggregateValue;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 18u:
				name_.AddEntriesFrom(ref input, _repeated_name_codec);
				break;
			case 26u:
				IdentifierValue = input.ReadString();
				break;
			case 32u:
				PositiveIntValue = input.ReadUInt64();
				break;
			case 40u:
				NegativeIntValue = input.ReadInt64();
				break;
			case 49u:
				DoubleValue = input.ReadDouble();
				break;
			case 58u:
				StringValue = input.ReadBytes();
				break;
			case 66u:
				AggregateValue = input.ReadString();
				break;
			}
		}
	}
}
