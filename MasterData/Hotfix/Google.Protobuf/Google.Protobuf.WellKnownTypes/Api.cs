using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Google.Protobuf.WellKnownTypes;

public sealed class Api : Object, IMessage<Api>, IMessage, IEquatable<Api>, IDeepCloneable<Api>, IBufferMessage
{
	private static readonly MessageParser<Api> _parser = new MessageParser<Api>(() => new Api());

	private UnknownFieldSet _unknownFields;

	public const int NameFieldNumber = 1;

	private string name_ = "";

	public const int MethodsFieldNumber = 2;

	private static readonly FieldCodec<Method> _repeated_methods_codec = FieldCodec.ForMessage(18u, Method.Parser);

	private readonly RepeatedField<Method> methods_ = new RepeatedField<Method>();

	public const int OptionsFieldNumber = 3;

	private static readonly FieldCodec<Option> _repeated_options_codec = FieldCodec.ForMessage(26u, Option.Parser);

	private readonly RepeatedField<Option> options_ = new RepeatedField<Option>();

	public const int VersionFieldNumber = 4;

	private string version_ = "";

	public const int SourceContextFieldNumber = 5;

	private SourceContext sourceContext_;

	public const int MixinsFieldNumber = 6;

	private static readonly FieldCodec<Mixin> _repeated_mixins_codec = FieldCodec.ForMessage(50u, Mixin.Parser);

	private readonly RepeatedField<Mixin> mixins_ = new RepeatedField<Mixin>();

	public const int SyntaxFieldNumber = 7;

	private Syntax syntax_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<Api> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => ApiReflection.Descriptor.MessageTypes[0];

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
	public RepeatedField<Method> Methods => methods_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Option> Options => options_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Version
	{
		get
		{
			return version_;
		}
		set
		{
			version_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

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
	public RepeatedField<Mixin> Mixins => mixins_;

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
	public Api()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Api(Api other)
		: this()
	{
		name_ = other.name_;
		methods_ = other.methods_.Clone();
		options_ = other.options_.Clone();
		version_ = other.version_;
		sourceContext_ = ((other.sourceContext_ != null) ? other.sourceContext_.Clone() : null);
		mixins_ = other.mixins_.Clone();
		syntax_ = other.syntax_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Api Clone()
	{
		return new Api(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as Api);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(Api other)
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
		if (!methods_.Equals(other.methods_))
		{
			return false;
		}
		if (!options_.Equals(other.options_))
		{
			return false;
		}
		if (Version != other.Version)
		{
			return false;
		}
		if (!Object.Equals((object)SourceContext, (object)other.SourceContext))
		{
			return false;
		}
		if (!mixins_.Equals(other.mixins_))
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
		num ^= ((Object)methods_).GetHashCode();
		num ^= ((Object)options_).GetHashCode();
		if (Version.Length != 0)
		{
			num ^= ((Object)Version).GetHashCode();
		}
		if (sourceContext_ != null)
		{
			num ^= ((Object)SourceContext).GetHashCode();
		}
		num ^= ((Object)mixins_).GetHashCode();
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
		methods_.WriteTo(ref output, _repeated_methods_codec);
		options_.WriteTo(ref output, _repeated_options_codec);
		if (Version.Length != 0)
		{
			output.WriteRawTag(34);
			output.WriteString(Version);
		}
		if (sourceContext_ != null)
		{
			output.WriteRawTag(42);
			output.WriteMessage(SourceContext);
		}
		mixins_.WriteTo(ref output, _repeated_mixins_codec);
		if (Syntax != Syntax.Proto2)
		{
			output.WriteRawTag(56);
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
		num += methods_.CalculateSize(_repeated_methods_codec);
		num += options_.CalculateSize(_repeated_options_codec);
		if (Version.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Version);
		}
		if (sourceContext_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(SourceContext);
		}
		num += mixins_.CalculateSize(_repeated_mixins_codec);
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
	public void MergeFrom(Api other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Name.Length != 0)
		{
			Name = other.Name;
		}
		methods_.Add(other.methods_);
		options_.Add(other.options_);
		if (other.Version.Length != 0)
		{
			Version = other.Version;
		}
		if (other.sourceContext_ != null)
		{
			if (sourceContext_ == null)
			{
				SourceContext = new SourceContext();
			}
			SourceContext.MergeFrom(other.SourceContext);
		}
		mixins_.Add(other.mixins_);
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
				methods_.AddEntriesFrom(ref input, _repeated_methods_codec);
				break;
			case 26u:
				options_.AddEntriesFrom(ref input, _repeated_options_codec);
				break;
			case 34u:
				Version = input.ReadString();
				break;
			case 42u:
				if (sourceContext_ == null)
				{
					SourceContext = new SourceContext();
				}
				input.ReadMessage(SourceContext);
				break;
			case 50u:
				mixins_.AddEntriesFrom(ref input, _repeated_mixins_codec);
				break;
			case 56u:
				Syntax = (Syntax)input.ReadEnum();
				break;
			}
		}
	}
}
