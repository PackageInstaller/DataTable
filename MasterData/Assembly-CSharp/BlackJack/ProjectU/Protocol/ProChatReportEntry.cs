using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProChatReportEntry : IMessage<ProChatReportEntry>, IMessage, IEquatable<ProChatReportEntry>, IDeepCloneable<ProChatReportEntry>
{
	private static readonly MessageParser<ProChatReportEntry> _parser = new MessageParser<ProChatReportEntry>(() => new ProChatReportEntry());

	private UnknownFieldSet _unknownFields;

	public const int UserIdFieldNumber = 1;

	private string UserId_ = "";

	public const int ReportItemFieldNumber = 2;

	private int ReportItem_;

	public const int ReportReasonFieldNumber = 3;

	private string ReportReason_ = "";

	public const int ReportTimeFieldNumber = 4;

	private long ReportTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ProChatReportEntry> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(180);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public long ReportTime
	{
		get
		{
			return ReportTime_;
		}
		set
		{
			ReportTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProChatReportEntry()
	{
	}

	[DebuggerNonUserCode]
	public ProChatReportEntry(ProChatReportEntry p1)
		: this()
	{
		UserId_ = p1.UserId_;
		ReportItem_ = p1.ReportItem_;
		ReportReason_ = p1.ReportReason_;
		ReportTime_ = p1.ReportTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProChatReportEntry Clone()
	{
		return new ProChatReportEntry(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProChatReportEntry);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProChatReportEntry p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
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
		if (ReportTime != p1.ReportTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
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
		if (ReportTime != 0L)
		{
			num ^= ReportTime.GetHashCode();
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
		if (UserId.Length != 0)
		{
			p1.WriteRawTag(10);
			p1.WriteString(UserId);
		}
		if (ReportItem != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ReportItem);
		}
		if (ReportReason.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(ReportReason);
		}
		if (ReportTime != 0L)
		{
			p1.WriteRawTag(32);
			p1.WriteInt64(ReportTime);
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
		if (ReportTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ReportTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProChatReportEntry p1)
	{
		if (p1 != null)
		{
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
			if (p1.ReportTime != 0L)
			{
				ReportTime = p1.ReportTime;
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
			case 10u:
				UserId = p1.ReadString();
				break;
			case 16u:
				ReportItem = p1.ReadInt32();
				break;
			case 26u:
				ReportReason = p1.ReadString();
				break;
			case 32u:
				ReportTime = p1.ReadInt64();
				break;
			}
		}
	}
}
