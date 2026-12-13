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
	public ProChatReportEntry(ProChatReportEntry _1)
		: this()
	{
		UserId_ = _1.UserId_;
		ReportItem_ = _1.ReportItem_;
		ReportReason_ = _1.ReportReason_;
		ReportTime_ = _1.ReportTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProChatReportEntry Clone()
	{
		return new ProChatReportEntry(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProChatReportEntry);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProChatReportEntry _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (UserId != _1.UserId)
		{
			return false;
		}
		if (ReportItem != _1.ReportItem)
		{
			return false;
		}
		if (ReportReason != _1.ReportReason)
		{
			return false;
		}
		if (ReportTime != _1.ReportTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (UserId.Length != 0)
		{
			_1.WriteRawTag(10);
			_1.WriteString(UserId);
		}
		if (ReportItem != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ReportItem);
		}
		if (ReportReason.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(ReportReason);
		}
		if (ReportTime != 0L)
		{
			_1.WriteRawTag(32);
			_1.WriteInt64(ReportTime);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ProChatReportEntry _1)
	{
		if (_1 != null)
		{
			if (_1.UserId.Length != 0)
			{
				UserId = _1.UserId;
			}
			if (_1.ReportItem != 0)
			{
				ReportItem = _1.ReportItem;
			}
			if (_1.ReportReason.Length != 0)
			{
				ReportReason = _1.ReportReason;
			}
			if (_1.ReportTime != 0L)
			{
				ReportTime = _1.ReportTime;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 10u:
				UserId = _1.ReadString();
				break;
			case 16u:
				ReportItem = _1.ReadInt32();
				break;
			case 26u:
				ReportReason = _1.ReadString();
				break;
			case 32u:
				ReportTime = _1.ReadInt64();
				break;
			}
		}
	}
}
