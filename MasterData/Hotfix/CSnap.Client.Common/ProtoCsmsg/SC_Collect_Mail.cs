using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_Collect_Mail : IMessage<SC_Collect_Mail>, IMessage, IEquatable<SC_Collect_Mail>, IDeepCloneable<SC_Collect_Mail>
{
	private static readonly MessageParser<SC_Collect_Mail> _parser = new MessageParser<SC_Collect_Mail>(() => new SC_Collect_Mail());

	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 1;

	private int errorCode_;

	public const int MailIdFieldNumber = 2;

	private ulong mailId_;

	public const int ToCollectFieldNumber = 3;

	private bool toCollect_;

	public const int NewExpireTimeFieldNumber = 4;

	private long newExpireTime_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_Collect_Mail> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MailReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
		}
	}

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
	public long NewExpireTime
	{
		get
		{
			return newExpireTime_;
		}
		set
		{
			newExpireTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_Collect_Mail()
	{
	}

	[DebuggerNonUserCode]
	public SC_Collect_Mail(SC_Collect_Mail other)
		: this()
	{
		errorCode_ = other.errorCode_;
		mailId_ = other.mailId_;
		toCollect_ = other.toCollect_;
		newExpireTime_ = other.newExpireTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_Collect_Mail Clone()
	{
		return new SC_Collect_Mail(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_Collect_Mail);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_Collect_Mail other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		if (MailId != other.MailId)
		{
			return false;
		}
		if (ToCollect != other.ToCollect)
		{
			return false;
		}
		if (NewExpireTime != other.NewExpireTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ErrorCode != 0)
		{
			num ^= ErrorCode.GetHashCode();
		}
		if (MailId != 0L)
		{
			num ^= MailId.GetHashCode();
		}
		if (ToCollect)
		{
			num ^= ToCollect.GetHashCode();
		}
		if (NewExpireTime != 0L)
		{
			num ^= NewExpireTime.GetHashCode();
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
		if (ErrorCode != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(ErrorCode);
		}
		if (MailId != 0L)
		{
			output.WriteRawTag(16);
			output.WriteUInt64(MailId);
		}
		if (ToCollect)
		{
			output.WriteRawTag(24);
			output.WriteBool(ToCollect);
		}
		if (NewExpireTime != 0L)
		{
			output.WriteRawTag(32);
			output.WriteInt64(NewExpireTime);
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
		if (ErrorCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ErrorCode);
		}
		if (MailId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(MailId);
		}
		if (ToCollect)
		{
			num += 2;
		}
		if (NewExpireTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NewExpireTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_Collect_Mail other)
	{
		if (other != null)
		{
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.MailId != 0L)
			{
				MailId = other.MailId;
			}
			if (other.ToCollect)
			{
				ToCollect = other.ToCollect;
			}
			if (other.NewExpireTime != 0L)
			{
				NewExpireTime = other.NewExpireTime;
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
				ErrorCode = input.ReadInt32();
				break;
			case 16u:
				MailId = input.ReadUInt64();
				break;
			case 24u:
				ToCollect = input.ReadBool();
				break;
			case 32u:
				NewExpireTime = input.ReadInt64();
				break;
			}
		}
	}
}
