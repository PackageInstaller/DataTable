using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Google.Protobuf.WellKnownTypes;

public sealed class Method : Object, IMessage<Method>, IMessage, IEquatable<Method>, IDeepCloneable<Method>, IBufferMessage
{
	private static readonly MessageParser<Method> _parser = new MessageParser<Method>(() => new Method());

	private UnknownFieldSet _unknownFields;

	public const int NameFieldNumber = 1;

	private string name_ = "";

	public const int RequestTypeUrlFieldNumber = 2;

	private string requestTypeUrl_ = "";

	public const int RequestStreamingFieldNumber = 3;

	private bool requestStreaming_;

	public const int ResponseTypeUrlFieldNumber = 4;

	private string responseTypeUrl_ = "";

	public const int ResponseStreamingFieldNumber = 5;

	private bool responseStreaming_;

	public const int OptionsFieldNumber = 6;

	private static readonly FieldCodec<Option> _repeated_options_codec = FieldCodec.ForMessage(50u, Option.Parser);

	private readonly RepeatedField<Option> options_ = new RepeatedField<Option>();

	public const int SyntaxFieldNumber = 7;

	private Syntax syntax_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<Method> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => ApiReflection.Descriptor.MessageTypes[1];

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
	public string RequestTypeUrl
	{
		get
		{
			return requestTypeUrl_;
		}
		set
		{
			requestTypeUrl_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool RequestStreaming
	{
		get
		{
			return requestStreaming_;
		}
		set
		{
			requestStreaming_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ResponseTypeUrl
	{
		get
		{
			return responseTypeUrl_;
		}
		set
		{
			responseTypeUrl_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ResponseStreaming
	{
		get
		{
			return responseStreaming_;
		}
		set
		{
			responseStreaming_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Option> Options => options_;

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
	public Method()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Method(Method other)
		: this()
	{
		name_ = other.name_;
		requestTypeUrl_ = other.requestTypeUrl_;
		requestStreaming_ = other.requestStreaming_;
		responseTypeUrl_ = other.responseTypeUrl_;
		responseStreaming_ = other.responseStreaming_;
		options_ = other.options_.Clone();
		syntax_ = other.syntax_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Method Clone()
	{
		return new Method(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as Method);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(Method other)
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
		if (RequestTypeUrl != other.RequestTypeUrl)
		{
			return false;
		}
		if (RequestStreaming != other.RequestStreaming)
		{
			return false;
		}
		if (ResponseTypeUrl != other.ResponseTypeUrl)
		{
			return false;
		}
		if (ResponseStreaming != other.ResponseStreaming)
		{
			return false;
		}
		if (!options_.Equals(other.options_))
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
	public unsafe override int GetHashCode()
	{
		int num = 1;
		if (Name.Length != 0)
		{
			num ^= ((Object)Name).GetHashCode();
		}
		if (RequestTypeUrl.Length != 0)
		{
			num ^= ((Object)RequestTypeUrl).GetHashCode();
		}
		bool flag;
		if (RequestStreaming)
		{
			int num2 = num;
			flag = RequestStreaming;
			num = num2 ^ ((Boolean*)(&flag))->GetHashCode();
		}
		if (ResponseTypeUrl.Length != 0)
		{
			num ^= ((Object)ResponseTypeUrl).GetHashCode();
		}
		if (ResponseStreaming)
		{
			int num3 = num;
			flag = ResponseStreaming;
			num = num3 ^ ((Boolean*)(&flag))->GetHashCode();
		}
		num ^= ((Object)options_).GetHashCode();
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
		if (RequestTypeUrl.Length != 0)
		{
			output.WriteRawTag(18);
			output.WriteString(RequestTypeUrl);
		}
		if (RequestStreaming)
		{
			output.WriteRawTag(24);
			output.WriteBool(RequestStreaming);
		}
		if (ResponseTypeUrl.Length != 0)
		{
			output.WriteRawTag(34);
			output.WriteString(ResponseTypeUrl);
		}
		if (ResponseStreaming)
		{
			output.WriteRawTag(40);
			output.WriteBool(ResponseStreaming);
		}
		options_.WriteTo(ref output, _repeated_options_codec);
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
		if (RequestTypeUrl.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(RequestTypeUrl);
		}
		if (RequestStreaming)
		{
			num += 2;
		}
		if (ResponseTypeUrl.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ResponseTypeUrl);
		}
		if (ResponseStreaming)
		{
			num += 2;
		}
		num += options_.CalculateSize(_repeated_options_codec);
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
	public void MergeFrom(Method other)
	{
		if (other != null)
		{
			if (other.Name.Length != 0)
			{
				Name = other.Name;
			}
			if (other.RequestTypeUrl.Length != 0)
			{
				RequestTypeUrl = other.RequestTypeUrl;
			}
			if (other.RequestStreaming)
			{
				RequestStreaming = other.RequestStreaming;
			}
			if (other.ResponseTypeUrl.Length != 0)
			{
				ResponseTypeUrl = other.ResponseTypeUrl;
			}
			if (other.ResponseStreaming)
			{
				ResponseStreaming = other.ResponseStreaming;
			}
			options_.Add(other.options_);
			if (other.Syntax != Syntax.Proto2)
			{
				Syntax = other.Syntax;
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
				Name = input.ReadString();
				break;
			case 18u:
				RequestTypeUrl = input.ReadString();
				break;
			case 24u:
				RequestStreaming = input.ReadBool();
				break;
			case 34u:
				ResponseTypeUrl = input.ReadString();
				break;
			case 40u:
				ResponseStreaming = input.ReadBool();
				break;
			case 50u:
				options_.AddEntriesFrom(ref input, _repeated_options_codec);
				break;
			case 56u:
				Syntax = (Syntax)input.ReadEnum();
				break;
			}
		}
	}
}
