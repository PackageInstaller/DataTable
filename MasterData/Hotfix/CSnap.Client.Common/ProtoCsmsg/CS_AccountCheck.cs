using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_AccountCheck : IMessage<CS_AccountCheck>, IMessage, IEquatable<CS_AccountCheck>, IDeepCloneable<CS_AccountCheck>
{
	private static readonly MessageParser<CS_AccountCheck> _parser = new MessageParser<CS_AccountCheck>(() => new CS_AccountCheck());

	private UnknownFieldSet _unknownFields;

	public const int OpenIdFieldNumber = 1;

	private string openId_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<CS_AccountCheck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => LoginReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string OpenId
	{
		get
		{
			return openId_;
		}
		set
		{
			openId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public CS_AccountCheck()
	{
	}

	[DebuggerNonUserCode]
	public CS_AccountCheck(CS_AccountCheck other)
		: this()
	{
		openId_ = other.openId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_AccountCheck Clone()
	{
		return new CS_AccountCheck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_AccountCheck);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_AccountCheck other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (OpenId != other.OpenId)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OpenId.Length != 0)
		{
			num ^= OpenId.GetHashCode();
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
		if (OpenId.Length != 0)
		{
			output.WriteRawTag(10);
			output.WriteString(OpenId);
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
		if (OpenId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OpenId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_AccountCheck other)
	{
		if (other != null)
		{
			if (other.OpenId.Length != 0)
			{
				OpenId = other.OpenId;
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				OpenId = input.ReadString();
			}
		}
	}
}
