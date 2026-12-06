using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Google.Protobuf.WellKnownTypes;

public sealed class Type : Object, IMessage<Type>, IMessage, IEquatable<Type>, IDeepCloneable<Type>, IBufferMessage
{
	private static readonly MessageParser<Type> _parser = new MessageParser<Type>(() => new Type());

	private UnknownFieldSet _unknownFields;

	public const int NameFieldNumber = 1;

	private string name_ = "";

	public const int FieldsFieldNumber = 2;

	private static readonly FieldCodec<Field> _repeated_fields_codec = FieldCodec.ForMessage(18u, Field.Parser);

	private readonly RepeatedField<Field> fields_ = new RepeatedField<Field>();

	public const int OneofsFieldNumber = 3;

	private static readonly FieldCodec<string> _repeated_oneofs_codec = FieldCodec.ForString(26u);

	private readonly RepeatedField<string> oneofs_ = new RepeatedField<string>();

	public const int OptionsFieldNumber = 4;

	private static readonly FieldCodec<Option> _repeated_options_codec = FieldCodec.ForMessage(34u, Option.Parser);

	private readonly RepeatedField<Option> options_ = new RepeatedField<Option>();

	public const int SourceContextFieldNumber = 5;

	private SourceContext sourceContext_;

	public const int SyntaxFieldNumber = 6;

	private Syntax syntax_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<Type> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => TypeReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public RepeatedField<Field> Fields => fields_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> Oneofs => oneofs_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Option> Options => options_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SourceContext SourceContext
	{
		get
		{
			return sourceContext_;
		}
		set
		{
			sourceContext_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Syntax Syntax
	{
		get
		{
			return syntax_;
		}
		set
		{
			syntax_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Type()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Type(Type other)
		: this()
	{
		name_ = other.name_;
		fields_ = other.fields_.Clone();
		oneofs_ = other.oneofs_.Clone();
		options_ = other.options_.Clone();
		sourceContext_ = ((other.sourceContext_ != null) ? other.sourceContext_.Clone() : null);
		syntax_ = other.syntax_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Type Clone()
	{
		return new Type(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as Type);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(Type other)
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
		if (!fields_.Equals(other.fields_))
		{
			return false;
		}
		if (!oneofs_.Equals(other.oneofs_))
		{
			return false;
		}
		if (!options_.Equals(other.options_))
		{
			return false;
		}
		if (!Object.Equals((object)SourceContext, (object)other.SourceContext))
		{
			return false;
		}
		if (Syntax != other.Syntax)
		{
			return false;
		}
		return Object.Equals((object)_unknownFields, (object)other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (Name.Length != 0)
		{
			num ^= ((Object)Name).GetHashCode();
		}
		num ^= ((Object)fields_).GetHashCode();
		num ^= ((Object)oneofs_).GetHashCode();
		num ^= ((Object)options_).GetHashCode();
		if (sourceContext_ != null)
		{
			num ^= ((Object)SourceContext).GetHashCode();
		}
		if (Syntax != Syntax.Proto2)
		{
			num ^= ((Object)Syntax/*cast due to constrained. prefix*/).GetHashCode();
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
		if (Name.Length != 0)
		{
			output.WriteRawTag(10);
			output.WriteString(Name);
		}
		fields_.WriteTo(ref output, _repeated_fields_codec);
		oneofs_.WriteTo(ref output, _repeated_oneofs_codec);
		options_.WriteTo(ref output, _repeated_options_codec);
		if (sourceContext_ != null)
		{
			output.WriteRawTag(42);
			output.WriteMessage(SourceContext);
		}
		if (Syntax != Syntax.Proto2)
		{
			output.WriteRawTag(48);
			output.WriteEnum((int)Syntax);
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
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		num += fields_.CalculateSize(_repeated_fields_codec);
		num += oneofs_.CalculateSize(_repeated_oneofs_codec);
		num += options_.CalculateSize(_repeated_options_codec);
		if (sourceContext_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(SourceContext);
		}
		if (Syntax != Syntax.Proto2)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Syntax);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(Type other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Name.Length != 0)
		{
			Name = other.Name;
		}
		fields_.Add(other.fields_);
		oneofs_.Add(other.oneofs_);
		options_.Add(other.options_);
		if (other.sourceContext_ != null)
		{
			if (sourceContext_ == null)
			{
				SourceContext = new SourceContext();
			}
			SourceContext.MergeFrom(other.SourceContext);
		}
		if (other.Syntax != Syntax.Proto2)
		{
			Syntax = other.Syntax;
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
				fields_.AddEntriesFrom(ref input, _repeated_fields_codec);
				break;
			case 26u:
				oneofs_.AddEntriesFrom(ref input, _repeated_oneofs_codec);
				break;
			case 34u:
				options_.AddEntriesFrom(ref input, _repeated_options_codec);
				break;
			case 42u:
				if (sourceContext_ == null)
				{
					SourceContext = new SourceContext();
				}
				input.ReadMessage(SourceContext);
				break;
			case 48u:
				Syntax = (Syntax)input.ReadEnum();
				break;
			}
		}
	}
}
