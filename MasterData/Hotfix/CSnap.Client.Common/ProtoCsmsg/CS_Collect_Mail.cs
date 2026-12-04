using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_Collect_Mail : IMessage<CS_Collect_Mail>, IMessage, IEquatable<CS_Collect_Mail>, IDeepCloneable<CS_Collect_Mail>
{
	private static readonly MessageParser<CS_Collect_Mail> _parser = new MessageParser<CS_Collect_Mail>(() => new CS_Collect_Mail());

	private UnknownFieldSet _unknownFields;

	public const int MailIdFieldNumber = 1;

	private ulong mailId_;

	public const int ToCollectFieldNumber = 2;

	private bool toCollect_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_Collect_Mail> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MailReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong MailId
	{
		get
		{
			return mailId_;
		}
		set
		{
			mailId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool ToCollect
	{
		get
		{
			return toCollect_;
		}
		set
		{
			toCollect_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CS_Collect_Mail()
	{
	}

	[DebuggerNonUserCode]
	public CS_Collect_Mail(CS_Collect_Mail other)
		: this()
	{
		mailId_ = other.mailId_;
		toCollect_ = other.toCollect_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_Collect_Mail Clone()
	{
		return new CS_Collect_Mail(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_Collect_Mail);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_Collect_Mail other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (MailId != other.MailId)
		{
			return false;
		}
		if (ToCollect != other.ToCollect)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MailId != 0L)
		{
			num ^= MailId.GetHashCode();
		}
		if (ToCollect)
		{
			num ^= ToCollect.GetHashCode();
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
		if (MailId != 0L)
		{
			output.WriteRawTag(8);
			output.WriteUInt64(MailId);
		}
		if (ToCollect)
		{
			output.WriteRawTag(16);
			output.WriteBool(ToCollect);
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
		if (MailId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(MailId);
		}
		if (ToCollect)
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
	public void MergeFrom(CS_Collect_Mail other)
	{
		if (other != null)
		{
			if (other.MailId != 0L)
			{
				MailId = other.MailId;
			}
			if (other.ToCollect)
			{
				ToCollect = other.ToCollect;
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
			case 8u:
				MailId = input.ReadUInt64();
				break;
			case 16u:
				ToCollect = input.ReadBool();
				break;
			}
		}
	}
}
