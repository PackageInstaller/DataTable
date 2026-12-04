using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_ChangeSignature : IMessage<CS_ChangeSignature>, IMessage, IEquatable<CS_ChangeSignature>, IDeepCloneable<CS_ChangeSignature>
{
	private static readonly MessageParser<CS_ChangeSignature> _parser = new MessageParser<CS_ChangeSignature>(() => new CS_ChangeSignature());

	private UnknownFieldSet _unknownFields;

	public const int SignatureFieldNumber = 1;

	private string signature_ = "";

	public const int InvalidParseCodeFieldNumber = 5;

	private ErrorCode invalidParseCode_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_ChangeSignature> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => UserReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string Signature
	{
		get
		{
			return signature_;
		}
		set
		{
			signature_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ErrorCode InvalidParseCode
	{
		get
		{
			return invalidParseCode_;
		}
		set
		{
			invalidParseCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CS_ChangeSignature()
	{
	}

	[DebuggerNonUserCode]
	public CS_ChangeSignature(CS_ChangeSignature other)
		: this()
	{
		signature_ = other.signature_;
		invalidParseCode_ = other.invalidParseCode_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_ChangeSignature Clone()
	{
		return new CS_ChangeSignature(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_ChangeSignature);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_ChangeSignature other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Signature != other.Signature)
		{
			return false;
		}
		if (InvalidParseCode != other.InvalidParseCode)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Signature.Length != 0)
		{
			num ^= Signature.GetHashCode();
		}
		if (InvalidParseCode != ErrorCode.Success)
		{
			num ^= InvalidParseCode.GetHashCode();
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
		if (Signature.Length != 0)
		{
			output.WriteRawTag(10);
			output.WriteString(Signature);
		}
		if (InvalidParseCode != ErrorCode.Success)
		{
			output.WriteRawTag(40);
			output.WriteEnum((int)InvalidParseCode);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Signature.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Signature);
		}
		if (InvalidParseCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)InvalidParseCode);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_ChangeSignature other)
	{
		if (other != null)
		{
			if (other.Signature.Length != 0)
			{
				Signature = other.Signature;
			}
			if (other.InvalidParseCode != ErrorCode.Success)
			{
				InvalidParseCode = other.InvalidParseCode;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 10u:
				Signature = input.ReadString();
				break;
			case 40u:
				InvalidParseCode = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}
