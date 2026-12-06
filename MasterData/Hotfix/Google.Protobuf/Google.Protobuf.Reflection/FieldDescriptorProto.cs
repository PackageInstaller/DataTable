using System;
using System.CodeDom.Compiler;
using System.Diagnostics;

namespace Google.Protobuf.Reflection;

public sealed class FieldDescriptorProto : Object, IMessage<FieldDescriptorProto>, IMessage, IEquatable<FieldDescriptorProto>, IDeepCloneable<FieldDescriptorProto>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types : Object
	{
		public enum Type : Enum
		{
			[OriginalName("TYPE_DOUBLE")]
			Double = 1,
			[OriginalName("TYPE_FLOAT")]
			Float,
			[OriginalName("TYPE_INT64")]
			Int64,
			[OriginalName("TYPE_UINT64")]
			Uint64,
			[OriginalName("TYPE_INT32")]
			Int32,
			[OriginalName("TYPE_FIXED64")]
			Fixed64,
			[OriginalName("TYPE_FIXED32")]
			Fixed32,
			[OriginalName("TYPE_BOOL")]
			Bool,
			[OriginalName("TYPE_STRING")]
			String,
			[OriginalName("TYPE_GROUP")]
			Group,
			[OriginalName("TYPE_MESSAGE")]
			Message,
			[OriginalName("TYPE_BYTES")]
			Bytes,
			[OriginalName("TYPE_UINT32")]
			Uint32,
			[OriginalName("TYPE_ENUM")]
			Enum,
			[OriginalName("TYPE_SFIXED32")]
			Sfixed32,
			[OriginalName("TYPE_SFIXED64")]
			Sfixed64,
			[OriginalName("TYPE_SINT32")]
			Sint32,
			[OriginalName("TYPE_SINT64")]
			Sint64
		}

		public enum Label : Enum
		{
			[OriginalName("LABEL_OPTIONAL")]
			Optional = 1,
			[OriginalName("LABEL_REQUIRED")]
			Required,
			[OriginalName("LABEL_REPEATED")]
			Repeated
		}
	}

	private static readonly MessageParser<FieldDescriptorProto> _parser = new MessageParser<FieldDescriptorProto>(() => new FieldDescriptorProto());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int NameFieldNumber = 1;

	private static readonly string NameDefaultValue = "";

	private string name_;

	public const int NumberFieldNumber = 3;

	private static readonly int NumberDefaultValue = 0;

	private int number_;

	public const int LabelFieldNumber = 4;

	private static readonly Types.Label LabelDefaultValue = Types.Label.Optional;

	private Types.Label label_;

	public const int TypeFieldNumber = 5;

	private static readonly Types.Type TypeDefaultValue = Types.Type.Double;

	private Types.Type type_;

	public const int TypeNameFieldNumber = 6;

	private static readonly string TypeNameDefaultValue = "";

	private string typeName_;

	public const int ExtendeeFieldNumber = 2;

	private static readonly string ExtendeeDefaultValue = "";

	private string extendee_;

	public const int DefaultValueFieldNumber = 7;

	private static readonly string DefaultValueDefaultValue = "";

	private string defaultValue_;

	public const int OneofIndexFieldNumber = 9;

	private static readonly int OneofIndexDefaultValue = 0;

	private int oneofIndex_;

	public const int JsonNameFieldNumber = 10;

	private static readonly string JsonNameDefaultValue = "";

	private string jsonName_;

	public const int OptionsFieldNumber = 8;

	private FieldOptions options_;

	public const int Proto3OptionalFieldNumber = 17;

	private static readonly bool Proto3OptionalDefaultValue = false;

	private bool proto3Optional_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FieldDescriptorProto> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => DescriptorReflection.Descriptor.MessageTypes[4];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Name
	{
		get
		{
			return name_ ?? NameDefaultValue;
		}
		set
		{
			name_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasName => name_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Number
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return number_;
			}
			return NumberDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			number_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNumber => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.Label Label
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return label_;
			}
			return LabelDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			label_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLabel => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.Type Type
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return type_;
			}
			return TypeDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			type_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasType => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string TypeName
	{
		get
		{
			return typeName_ ?? TypeNameDefaultValue;
		}
		set
		{
			typeName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTypeName => typeName_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Extendee
	{
		get
		{
			return extendee_ ?? ExtendeeDefaultValue;
		}
		set
		{
			extendee_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasExtendee => extendee_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string DefaultValue
	{
		get
		{
			return defaultValue_ ?? DefaultValueDefaultValue;
		}
		set
		{
			defaultValue_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDefaultValue => defaultValue_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OneofIndex
	{
		get
		{
			if ((_hasBits0 & 8) != 0)
			{
				return oneofIndex_;
			}
			return OneofIndexDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			oneofIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasOneofIndex => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string JsonName
	{
		get
		{
			return jsonName_ ?? JsonNameDefaultValue;
		}
		set
		{
			jsonName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasJsonName => jsonName_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FieldOptions Options
	{
		get
		{
			return options_;
		}
		set
		{
			options_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Proto3Optional
	{
		get
		{
			if ((_hasBits0 & 0x10) != 0)
			{
				return proto3Optional_;
			}
			return Proto3OptionalDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			proto3Optional_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasProto3Optional => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FieldDescriptorProto()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0x78*/;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FieldDescriptorProto(FieldDescriptorProto other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		name_ = other.name_;
		number_ = other.number_;
		label_ = other.label_;
		type_ = other.type_;
		typeName_ = other.typeName_;
		extendee_ = other.extendee_;
		defaultValue_ = other.defaultValue_;
		oneofIndex_ = other.oneofIndex_;
		jsonName_ = other.jsonName_;
		options_ = ((other.options_ != null) ? other.options_.Clone() : null);
		proto3Optional_ = other.proto3Optional_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FieldDescriptorProto Clone()
	{
		return new FieldDescriptorProto(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearName()
	{
		name_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNumber()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLabel()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearType()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTypeName()
	{
		typeName_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearExtendee()
	{
		extendee_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDefaultValue()
	{
		defaultValue_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearOneofIndex()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearJsonName()
	{
		jsonName_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearProto3Optional()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FieldDescriptorProto);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FieldDescriptorProto other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Name != other.Name)
		{
			return false;
		}
		if (Number != other.Number)
		{
			return false;
		}
		if (Label != other.Label)
		{
			return false;
		}
		if (Type != other.Type)
		{
			return false;
		}
		if (TypeName != other.TypeName)
		{
			return false;
		}
		if (Extendee != other.Extendee)
		{
			return false;
		}
		if (DefaultValue != other.DefaultValue)
		{
			return false;
		}
		if (OneofIndex != other.OneofIndex)
		{
			return false;
		}
		if (JsonName != other.JsonName)
		{
			return false;
		}
		if (!Object.Equals((object)Options, (object)other.Options))
		{
			return false;
		}
		if (Proto3Optional != other.Proto3Optional)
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
		if (HasName)
		{
			num ^= ((Object)Name).GetHashCode();
		}
		int num3;
		if (HasNumber)
		{
			int num2 = num;
			num3 = Number;
			num = num2 ^ ((Int32*)(&num3))->GetHashCode();
		}
		if (HasLabel)
		{
			num ^= ((Object)Label/*cast due to constrained. prefix*/).GetHashCode();
		}
		if (HasType)
		{
			num ^= ((Object)Type/*cast due to constrained. prefix*/).GetHashCode();
		}
		if (HasTypeName)
		{
			num ^= ((Object)TypeName).GetHashCode();
		}
		if (HasExtendee)
		{
			num ^= ((Object)Extendee).GetHashCode();
		}
		if (HasDefaultValue)
		{
			num ^= ((Object)DefaultValue).GetHashCode();
		}
		if (HasOneofIndex)
		{
			int num4 = num;
			num3 = OneofIndex;
			num = num4 ^ ((Int32*)(&num3))->GetHashCode();
		}
		if (HasJsonName)
		{
			num ^= ((Object)JsonName).GetHashCode();
		}
		if (options_ != null)
		{
			num ^= ((Object)Options).GetHashCode();
		}
		if (HasProto3Optional)
		{
			int num5 = num;
			bool proto3Optional = Proto3Optional;
			num = num5 ^ ((Boolean*)(&proto3Optional))->GetHashCode();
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
		if (HasName)
		{
			output.WriteRawTag(10);
			output.WriteString(Name);
		}
		if (HasExtendee)
		{
			output.WriteRawTag(18);
			output.WriteString(Extendee);
		}
		if (HasNumber)
		{
			output.WriteRawTag(24);
			output.WriteInt32(Number);
		}
		if (HasLabel)
		{
			output.WriteRawTag(32);
			output.WriteEnum((int)Label);
		}
		if (HasType)
		{
			output.WriteRawTag(40);
			output.WriteEnum((int)Type);
		}
		if (HasTypeName)
		{
			output.WriteRawTag(50);
			output.WriteString(TypeName);
		}
		if (HasDefaultValue)
		{
			output.WriteRawTag(58);
			output.WriteString(DefaultValue);
		}
		if (options_ != null)
		{
			output.WriteRawTag(66);
			output.WriteMessage(Options);
		}
		if (HasOneofIndex)
		{
			output.WriteRawTag(72);
			output.WriteInt32(OneofIndex);
		}
		if (HasJsonName)
		{
			output.WriteRawTag(82);
			output.WriteString(JsonName);
		}
		if (HasProto3Optional)
		{
			output.WriteRawTag(136, 1);
			output.WriteBool(Proto3Optional);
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
		if (HasName)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (HasNumber)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Number);
		}
		if (HasLabel)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Label);
		}
		if (HasType)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (HasTypeName)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TypeName);
		}
		if (HasExtendee)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Extendee);
		}
		if (HasDefaultValue)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DefaultValue);
		}
		if (HasOneofIndex)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OneofIndex);
		}
		if (HasJsonName)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JsonName);
		}
		if (options_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Options);
		}
		if (HasProto3Optional)
		{
			num += 3;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FieldDescriptorProto other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasName)
		{
			Name = other.Name;
		}
		if (other.HasNumber)
		{
			Number = other.Number;
		}
		if (other.HasLabel)
		{
			Label = other.Label;
		}
		if (other.HasType)
		{
			Type = other.Type;
		}
		if (other.HasTypeName)
		{
			TypeName = other.TypeName;
		}
		if (other.HasExtendee)
		{
			Extendee = other.Extendee;
		}
		if (other.HasDefaultValue)
		{
			DefaultValue = other.DefaultValue;
		}
		if (other.HasOneofIndex)
		{
			OneofIndex = other.OneofIndex;
		}
		if (other.HasJsonName)
		{
			JsonName = other.JsonName;
		}
		if (other.options_ != null)
		{
			if (options_ == null)
			{
				Options = new FieldOptions();
			}
			Options.MergeFrom(other.Options);
		}
		if (other.HasProto3Optional)
		{
			Proto3Optional = other.Proto3Optional;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
				Name = input.ReadString();
				break;
			case 18u:
				Extendee = input.ReadString();
				break;
			case 24u:
				Number = input.ReadInt32();
				break;
			case 32u:
				Label = (Types.Label)input.ReadEnum();
				break;
			case 40u:
				Type = (Types.Type)input.ReadEnum();
				break;
			case 50u:
				TypeName = input.ReadString();
				break;
			case 58u:
				DefaultValue = input.ReadString();
				break;
			case 66u:
				if (options_ == null)
				{
					Options = new FieldOptions();
				}
				input.ReadMessage(Options);
				break;
			case 72u:
				OneofIndex = input.ReadInt32();
				break;
			case 82u:
				JsonName = input.ReadString();
				break;
			case 136u:
				Proto3Optional = input.ReadBool();
				break;
			}
		}
	}
}
