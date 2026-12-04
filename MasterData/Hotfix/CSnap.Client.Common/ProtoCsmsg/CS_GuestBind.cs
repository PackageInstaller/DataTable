using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_GuestBind : IMessage<CS_GuestBind>, IMessage, IEquatable<CS_GuestBind>, IDeepCloneable<CS_GuestBind>
{
	private static readonly MessageParser<CS_GuestBind> _parser = new MessageParser<CS_GuestBind>(() => new CS_GuestBind());

	private UnknownFieldSet _unknownFields;

	public const int NewOpenIdFieldNumber = 1;

	private string newOpenId_ = "";

	public const int MailFieldNumber = 2;

	private string mail_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<CS_GuestBind> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => LoginReflection.Descriptor.MessageTypes.get_Item(10);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string NewOpenId
	{
		get
		{
			return newOpenId_;
		}
		set
		{
			newOpenId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Mail
	{
		get
		{
			return mail_;
		}
		set
		{
			mail_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public CS_GuestBind()
	{
	}

	[DebuggerNonUserCode]
	public CS_GuestBind(CS_GuestBind other)
		: this()
	{
		newOpenId_ = other.newOpenId_;
		mail_ = other.mail_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_GuestBind Clone()
	{
		return new CS_GuestBind(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_GuestBind);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_GuestBind other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (NewOpenId != other.NewOpenId)
		{
			return false;
		}
		if (Mail != other.Mail)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NewOpenId.Length != 0)
		{
			num ^= NewOpenId.GetHashCode();
		}
		if (Mail.Length != 0)
		{
			num ^= Mail.GetHashCode();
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
		if (NewOpenId.Length != 0)
		{
			output.WriteRawTag(10);
			output.WriteString(NewOpenId);
		}
		if (Mail.Length != 0)
		{
			output.WriteRawTag(18);
			output.WriteString(Mail);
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
		if (NewOpenId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NewOpenId);
		}
		if (Mail.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Mail);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_GuestBind other)
	{
		if (other != null)
		{
			if (other.NewOpenId.Length != 0)
			{
				NewOpenId = other.NewOpenId;
			}
			if (other.Mail.Length != 0)
			{
				Mail = other.Mail;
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
				NewOpenId = input.ReadString();
				break;
			case 18u:
				Mail = input.ReadString();
				break;
			}
		}
	}
}
