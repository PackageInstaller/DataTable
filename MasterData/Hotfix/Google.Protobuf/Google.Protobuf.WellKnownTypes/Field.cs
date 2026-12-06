using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Google.Protobuf.WellKnownTypes;

public sealed class Field : Object, IMessage<Field>, IMessage, IEquatable<Field>, IDeepCloneable<Field>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types : Object
	{
		public enum Kind : Enum
		{
			[OriginalName("TYPE_UNKNOWN")]
			TypeUnknown,
			[OriginalName("TYPE_DOUBLE")]
			TypeDouble,
			[OriginalName("TYPE_FLOAT")]
			TypeFloat,
			[OriginalName("TYPE_INT64")]
			TypeInt64,
			[OriginalName("TYPE_UINT64")]
			TypeUint64,
			[OriginalName("TYPE_INT32")]
			TypeInt32,
			[OriginalName("TYPE_FIXED64")]
			TypeFixed64,
			[OriginalName("TYPE_FIXED32")]
			TypeFixed32,
			[OriginalName("TYPE_BOOL")]
			TypeBool,
			[OriginalName("TYPE_STRING")]
			TypeString,
			[OriginalName("TYPE_GROUP")]
			TypeGroup,
			[OriginalName("TYPE_MESSAGE")]
			TypeMessage,
			[OriginalName("TYPE_BYTES")]
			TypeBytes,
			[OriginalName("TYPE_UINT32")]
			TypeUint32,
			[OriginalName("TYPE_ENUM")]
			TypeEnum,
			[OriginalName("TYPE_SFIXED32")]
			TypeSfixed32,
			[OriginalName("TYPE_SFIXED64")]
			TypeSfixed64,
			[OriginalName("TYPE_SINT32")]
			TypeSint32,
			[OriginalName("TYPE_SINT64")]
			TypeSint64
		}

		public enum Cardinality : Enum
		{
			[OriginalName("CARDINALITY_UNKNOWN")]
			Unknown,
			[OriginalName("CARDINALITY_OPTIONAL")]
			Optional,
			[OriginalName("CARDINALITY_REQUIRED")]
			Required,
			[OriginalName("CARDINALITY_REPEATED")]
			Repeated
		}
	}

	private static readonly MessageParser<Field> _parser = new MessageParser<Field>(() => new Field());

	private UnknownFieldSet _unknownFields;

	public const int KindFieldNumber = 1;

	private Types.Kind kind_;

	public const int CardinalityFieldNumber = 2;

	private Types.Cardinality cardinality_;

	public const int NumberFieldNumber = 3;

	private int number_;

	public const int NameFieldNumber = 4;

	private string name_ = "";

	public const int TypeUrlFieldNumber = 6;

	private string typeUrl_ = "";

	public const int OneofIndexFieldNumber = 7;

	private int oneofIndex_;

	public const int PackedFieldNumber = 8;

	private bool packed_;

	public const int OptionsFieldNumber = 9;

	private static readonly FieldCodec<Option> _repeated_options_codec = FieldCodec.ForMessage(74u, Option.Parser);

	private readonly RepeatedField<Option> options_ = new RepeatedField<Option>();

	public const int JsonNameFieldNumber = 10;

	private string jsonName_ = "";

	public const int DefaultValueFieldNumber = 11;

	private string defaultValue_ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<Field> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => TypeReflection.Descriptor.MessageTypes[1];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.Kind Kind
	{
		get
		{
			return kind_;
		}
		set
		{
			kind_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.Cardinality Cardinality
	{
		get
		{
			return cardinality_;
		}
		set
		{
			cardinality_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Number
	{
		get
		{
			return number_;
		}
		set
		{
			number_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Name
	{
		get
		{
			return name_;
		}
		set
		{
			name_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string TypeUrl
	{
		get
		{
			return typeUrl_;
		}
		set
		{
			typeUrl_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OneofIndex
	{
		get
		{
			return oneofIndex_;
		}
		set
		{
			oneofIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Packed
	{
		get
		{
			return packed_;
		}
		set
		{
			packed_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Option> Options => options_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string JsonName
	{
		get
		{
			return jsonName_;
		}
		set
		{
			jsonName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string DefaultValue
	{
		get
		{
			return defaultValue_;
		}
		set
		{
			defaultValue_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Field()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Field(Field other)
		: this()
	{
		kind_ = other.kind_;
		cardinality_ = other.cardinality_;
		number_ = other.number_;
		name_ = other.name_;
		typeUrl_ = other.typeUrl_;
		oneofIndex_ = other.oneofIndex_;
		packed_ = other.packed_;
		options_ = other.options_.Clone();
		jsonName_ = other.jsonName_;
		defaultValue_ = other.defaultValue_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Field Clone()
	{
		return new Field(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as Field);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(Field other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Kind != other.Kind)
		{
			return false;
		}
		if (Cardinality != other.Cardinality)
		{
			return false;
		}
		if (Number != other.Number)
		{
			return false;
		}
		if (Name != other.Name)
		{
			return false;
		}
		if (TypeUrl != other.TypeUrl)
		{
			return false;
		}
		if (OneofIndex != other.OneofIndex)
		{
			return false;
		}
		if (Packed != other.Packed)
		{
			return false;
		}
		if (!options_.Equals(other.options_))
		{
			return false;
		}
		if (JsonName != other.JsonName)
		{
			return false;
		}
		if (DefaultValue != other.DefaultValue)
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
		if (Kind != Types.Kind.TypeUnknown)
		{
			num ^= ((Object)Kind/*cast due to constrained. prefix*/).GetHashCode();
		}
		if (Cardinality != Types.Cardinality.Unknown)
		{
			num ^= ((Object)Cardinality/*cast due to constrained. prefix*/).GetHashCode();
		}
		int num3;
		if (Number != 0)
		{
			int num2 = num;
			num3 = Number;
			num = num2 ^ ((Int32*)(&num3))->GetHashCode();
		}
		if (Name.Length != 0)
		{
			num ^= ((Object)Name).GetHashCode();
		}
		if (TypeUrl.Length != 0)
		{
			num ^= ((Object)TypeUrl).GetHashCode();
		}
		if (OneofIndex != 0)
		{
			int num4 = num;
			num3 = OneofIndex;
			num = num4 ^ ((Int32*)(&num3))->GetHashCode();
		}
		if (Packed)
		{
			int num5 = num;
			bool packed = Packed;
			num = num5 ^ ((Boolean*)(&packed))->GetHashCode();
		}
		num ^= ((Object)options_).GetHashCode();
		if (JsonName.Length != 0)
		{
			num ^= ((Object)JsonName).GetHashCode();
		}
		if (DefaultValue.Length != 0)
		{
			num ^= ((Object)DefaultValue).GetHashCode();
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
		if (Kind != Types.Kind.TypeUnknown)
		{
			output.WriteRawTag(8);
			output.WriteEnum((int)Kind);
		}
		if (Cardinality != Types.Cardinality.Unknown)
		{
			output.WriteRawTag(16);
			output.WriteEnum((int)Cardinality);
		}
		if (Number != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(Number);
		}
		if (Name.Length != 0)
		{
			output.WriteRawTag(34);
			output.WriteString(Name);
		}
		if (TypeUrl.Length != 0)
		{
			output.WriteRawTag(50);
			output.WriteString(TypeUrl);
		}
		if (OneofIndex != 0)
		{
			output.WriteRawTag(56);
			output.WriteInt32(OneofIndex);
		}
		if (Packed)
		{
			output.WriteRawTag(64);
			output.WriteBool(Packed);
		}
		options_.WriteTo(ref output, _repeated_options_codec);
		if (JsonName.Length != 0)
		{
			output.WriteRawTag(82);
			output.WriteString(JsonName);
		}
		if (DefaultValue.Length != 0)
		{
			output.WriteRawTag(90);
			output.WriteString(DefaultValue);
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
		if (Kind != Types.Kind.TypeUnknown)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Kind);
		}
		if (Cardinality != Types.Cardinality.Unknown)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Cardinality);
		}
		if (Number != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Number);
		}
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (TypeUrl.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TypeUrl);
		}
		if (OneofIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OneofIndex);
		}
		if (Packed)
		{
			num += 2;
		}
		num += options_.CalculateSize(_repeated_options_codec);
		if (JsonName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JsonName);
		}
		if (DefaultValue.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DefaultValue);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(Field other)
	{
		if (other != null)
		{
			if (other.Kind != Types.Kind.TypeUnknown)
			{
				Kind = other.Kind;
			}
			if (other.Cardinality != Types.Cardinality.Unknown)
			{
				Cardinality = other.Cardinality;
			}
			if (other.Number != 0)
			{
				Number = other.Number;
			}
			if (other.Name.Length != 0)
			{
				Name = other.Name;
			}
			if (other.TypeUrl.Length != 0)
			{
				TypeUrl = other.TypeUrl;
			}
			if (other.OneofIndex != 0)
			{
				OneofIndex = other.OneofIndex;
			}
			if (other.Packed)
			{
				Packed = other.Packed;
			}
			options_.Add(other.options_);
			if (other.JsonName.Length != 0)
			{
				JsonName = other.JsonName;
			}
			if (other.DefaultValue.Length != 0)
			{
				DefaultValue = other.DefaultValue;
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
			case 8u:
				Kind = (Types.Kind)input.ReadEnum();
				break;
			case 16u:
				Cardinality = (Types.Cardinality)input.ReadEnum();
				break;
			case 24u:
				Number = input.ReadInt32();
				break;
			case 34u:
				Name = input.ReadString();
				break;
			case 50u:
				TypeUrl = input.ReadString();
				break;
			case 56u:
				OneofIndex = input.ReadInt32();
				break;
			case 64u:
				Packed = input.ReadBool();
				break;
			case 74u:
				options_.AddEntriesFrom(ref input, _repeated_options_codec);
				break;
			case 82u:
				JsonName = input.ReadString();
				break;
			case 90u:
				DefaultValue = input.ReadString();
				break;
			}
		}
	}
}
