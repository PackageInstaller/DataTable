using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ChatReportAck : IMessage<ChatReportAck>, IMessage, IEquatable<ChatReportAck>, IDeepCloneable<ChatReportAck>
{
	private static readonly MessageParser<ChatReportAck> _parser = new MessageParser<ChatReportAck>(() => new ChatReportAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int UserIdFieldNumber = 2;

	private string UserId_ = "";

	public const int ReportItemFieldNumber = 3;

	private int ReportItem_;

	public const int ReportReasonFieldNumber = 4;

	private string ReportReason_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ChatReportAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ChatReflection.Descriptor.MessageTypes.get_Item(30);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string UserId
	{
		get
		{
			return UserId_;
		}
		set
		{
			UserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int ReportItem
	{
		get
		{
			return ReportItem_;
		}
		set
		{
			ReportItem_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string ReportReason
	{
		get
		{
			return ReportReason_;
		}
		set
		{
			ReportReason_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ChatReportAck()
	{
	}

	[DebuggerNonUserCode]
	public ChatReportAck(ChatReportAck p1)
		: this()
	{
		Result_ = p1.Result_;
		UserId_ = p1.UserId_;
		ReportItem_ = p1.ReportItem_;
		ReportReason_ = p1.ReportReason_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ChatReportAck Clone()
	{
		return new ChatReportAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ChatReportAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(ChatReportAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (UserId != p1.UserId)
		{
			return false;
		}
		if (ReportItem != p1.ReportItem)
		{
			return false;
		}
		if (ReportReason != p1.ReportReason)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (UserId.Length != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (ReportItem != 0)
		{
			num ^= ReportItem.GetHashCode();
		}
		if (ReportReason.Length != 0)
		{
			num ^= ReportReason.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (UserId.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(UserId);
		}
		if (ReportItem != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ReportItem);
		}
		if (ReportReason.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(ReportReason);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (UserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserId);
		}
		if (ReportItem != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ReportItem);
		}
		if (ReportReason.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ReportReason);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ChatReportAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.UserId.Length != 0)
			{
				UserId = p1.UserId;
			}
			if (p1.ReportItem != 0)
			{
				ReportItem = p1.ReportItem;
			}
			if (p1.ReportReason.Length != 0)
			{
				ReportReason = p1.ReportReason;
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
				Result = p1.ReadInt32();
				break;
			case 18u:
				UserId = p1.ReadString();
				break;
			case 24u:
				ReportItem = p1.ReadInt32();
				break;
			case 34u:
				ReportReason = p1.ReadString();
				break;
			}
		}
	}
}
