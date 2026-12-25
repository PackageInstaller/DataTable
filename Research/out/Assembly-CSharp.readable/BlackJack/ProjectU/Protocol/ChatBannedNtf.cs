using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ChatBannedNtf : IMessage<ChatBannedNtf>, IMessage, IEquatable<ChatBannedNtf>, IDeepCloneable<ChatBannedNtf>
{
	private static readonly MessageParser<ChatBannedNtf> _parser = new MessageParser<ChatBannedNtf>(() => new ChatBannedNtf());

	private UnknownFieldSet _unknownFields;

	public const int BannedTypeFieldNumber = 1;

	private int BannedType_;

	public const int BannedTimeFieldNumber = 2;

	private long BannedTime_;

	public const int BannedReasonFieldNumber = 3;

	private string BannedReason_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ChatBannedNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ChatReflection.Descriptor.MessageTypes.get_Item(22);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int BannedType
	{
		get
		{
			return BannedType_;
		}
		set
		{
			BannedType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long BannedTime
	{
		get
		{
			return BannedTime_;
		}
		set
		{
			BannedTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string BannedReason
	{
		get
		{
			return BannedReason_;
		}
		set
		{
			BannedReason_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ChatBannedNtf()
	{
	}

	[DebuggerNonUserCode]
	public ChatBannedNtf(ChatBannedNtf p1)
		: this()
	{
		BannedType_ = p1.BannedType_;
		BannedTime_ = p1.BannedTime_;
		BannedReason_ = p1.BannedReason_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ChatBannedNtf Clone()
	{
		return new ChatBannedNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ChatBannedNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(ChatBannedNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (BannedType != p1.BannedType)
		{
			return false;
		}
		if (BannedTime != p1.BannedTime)
		{
			return false;
		}
		if (BannedReason != p1.BannedReason)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BannedType != 0)
		{
			num ^= BannedType.GetHashCode();
		}
		if (BannedTime != 0L)
		{
			num ^= BannedTime.GetHashCode();
		}
		if (BannedReason.Length != 0)
		{
			num ^= BannedReason.GetHashCode();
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (BannedType != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(BannedType);
		}
		if (BannedTime != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteInt64(BannedTime);
		}
		if (BannedReason.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(BannedReason);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BannedType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BannedType);
		}
		if (BannedTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BannedTime);
		}
		if (BannedReason.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BannedReason);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ChatBannedNtf p1)
	{
		if (p1 != null)
		{
			if (p1.BannedType != 0)
			{
				BannedType = p1.BannedType;
			}
			if (p1.BannedTime != 0L)
			{
				BannedTime = p1.BannedTime;
			}
			if (p1.BannedReason.Length != 0)
			{
				BannedReason = p1.BannedReason;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				BannedType = p1.ReadInt32();
				break;
			case 16u:
				BannedTime = p1.ReadInt64();
				break;
			case 26u:
				BannedReason = p1.ReadString();
				break;
			}
		}
	}
}
