using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_BindInviteCode : IMessage<CS_BindInviteCode>, IMessage, IEquatable<CS_BindInviteCode>, IDeepCloneable<CS_BindInviteCode>
{
	private static readonly MessageParser<CS_BindInviteCode> _parser = new MessageParser<CS_BindInviteCode>(() => new CS_BindInviteCode());

	private UnknownFieldSet _unknownFields;

	public const int InviteCodeFieldNumber = 1;

	private string inviteCode_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<CS_BindInviteCode> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivitySocialFissionReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string InviteCode
	{
		get
		{
			return inviteCode_;
		}
		set
		{
			inviteCode_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public CS_BindInviteCode()
	{
	}

	[DebuggerNonUserCode]
	public CS_BindInviteCode(CS_BindInviteCode other)
		: this()
	{
		inviteCode_ = other.inviteCode_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_BindInviteCode Clone()
	{
		return new CS_BindInviteCode(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_BindInviteCode);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_BindInviteCode other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (InviteCode != other.InviteCode)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (InviteCode.Length != 0)
		{
			num ^= InviteCode.GetHashCode();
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
		if (InviteCode.Length != 0)
		{
			output.WriteRawTag(10);
			output.WriteString(InviteCode);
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
		if (InviteCode.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(InviteCode);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_BindInviteCode other)
	{
		if (other != null)
		{
			if (other.InviteCode.Length != 0)
			{
				InviteCode = other.InviteCode;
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
				InviteCode = input.ReadString();
			}
		}
	}
}
