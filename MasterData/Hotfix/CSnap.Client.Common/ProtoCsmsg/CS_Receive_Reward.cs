using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_Receive_Reward : IMessage<CS_Receive_Reward>, IMessage, IEquatable<CS_Receive_Reward>, IDeepCloneable<CS_Receive_Reward>
{
	private static readonly MessageParser<CS_Receive_Reward> _parser = new MessageParser<CS_Receive_Reward>(() => new CS_Receive_Reward());

	private UnknownFieldSet _unknownFields;

	public const int MailIdFieldNumber = 1;

	private ulong mailId_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_Receive_Reward> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MailReflection.Descriptor.MessageTypes.get_Item(4);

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
	public CS_Receive_Reward()
	{
	}

	[DebuggerNonUserCode]
	public CS_Receive_Reward(CS_Receive_Reward other)
		: this()
	{
		mailId_ = other.mailId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_Receive_Reward Clone()
	{
		return new CS_Receive_Reward(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_Receive_Reward);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_Receive_Reward other)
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_Receive_Reward other)
	{
		if (other != null)
		{
			if (other.MailId != 0L)
			{
				MailId = other.MailId;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				MailId = input.ReadUInt64();
			}
		}
	}
}
