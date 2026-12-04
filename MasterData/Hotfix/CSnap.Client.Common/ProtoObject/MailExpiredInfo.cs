using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class MailExpiredInfo : IMessage<MailExpiredInfo>, IMessage, IEquatable<MailExpiredInfo>, IDeepCloneable<MailExpiredInfo>
{
	private static readonly MessageParser<MailExpiredInfo> _parser = new MessageParser<MailExpiredInfo>(() => new MailExpiredInfo());

	private UnknownFieldSet _unknownFields;

	public const int DurationFieldNumber = 1;

	private long duration_;

	public const int ExpiredTmFieldNumber = 2;

	private long expiredTm_;

	[DebuggerNonUserCode]
	public static MessageParser<MailExpiredInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MailReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public long Duration
	{
		get
		{
			return duration_;
		}
		set
		{
			duration_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long ExpiredTm
	{
		get
		{
			return expiredTm_;
		}
		set
		{
			expiredTm_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MailExpiredInfo()
	{
	}

	[DebuggerNonUserCode]
	public MailExpiredInfo(MailExpiredInfo other)
		: this()
	{
		duration_ = other.duration_;
		expiredTm_ = other.expiredTm_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public MailExpiredInfo Clone()
	{
		return new MailExpiredInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as MailExpiredInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(MailExpiredInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Duration != other.Duration)
		{
			return false;
		}
		if (ExpiredTm != other.ExpiredTm)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Duration != 0L)
		{
			num ^= Duration.GetHashCode();
		}
		if (ExpiredTm != 0L)
		{
			num ^= ExpiredTm.GetHashCode();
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
		if (Duration != 0L)
		{
			output.WriteRawTag(8);
			output.WriteInt64(Duration);
		}
		if (ExpiredTm != 0L)
		{
			output.WriteRawTag(16);
			output.WriteInt64(ExpiredTm);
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
		if (Duration != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Duration);
		}
		if (ExpiredTm != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ExpiredTm);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MailExpiredInfo other)
	{
		if (other != null)
		{
			if (other.Duration != 0L)
			{
				Duration = other.Duration;
			}
			if (other.ExpiredTm != 0L)
			{
				ExpiredTm = other.ExpiredTm;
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
				Duration = input.ReadInt64();
				break;
			case 16u:
				ExpiredTm = input.ReadInt64();
				break;
			}
		}
	}
}
