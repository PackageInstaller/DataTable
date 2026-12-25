using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProChatContentArenaSharedReport : IMessage<ProChatContentArenaSharedReport>, IMessage, IEquatable<ProChatContentArenaSharedReport>, IDeepCloneable<ProChatContentArenaSharedReport>
{
	private static readonly MessageParser<ProChatContentArenaSharedReport> _parser = new MessageParser<ProChatContentArenaSharedReport>(() => new ProChatContentArenaSharedReport());

	private UnknownFieldSet _unknownFields;

	public const int ReportInstanceIdFieldNumber = 1;

	private ulong ReportInstanceId_;

	public const int TargetNameFieldNumber = 2;

	private string TargetName_ = "";

	public const int RecordTypeFieldNumber = 3;

	private int RecordType_;

	[DebuggerNonUserCode]
	public static MessageParser<ProChatContentArenaSharedReport> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ChatReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong ReportInstanceId
	{
		get
		{
			return ReportInstanceId_;
		}
		set
		{
			ReportInstanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string TargetName
	{
		get
		{
			return TargetName_;
		}
		set
		{
			TargetName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int RecordType
	{
		get
		{
			return RecordType_;
		}
		set
		{
			RecordType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProChatContentArenaSharedReport()
	{
	}

	[DebuggerNonUserCode]
	public ProChatContentArenaSharedReport(ProChatContentArenaSharedReport p1)
		: this()
	{
		ReportInstanceId_ = p1.ReportInstanceId_;
		TargetName_ = p1.TargetName_;
		RecordType_ = p1.RecordType_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProChatContentArenaSharedReport Clone()
	{
		return new ProChatContentArenaSharedReport(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProChatContentArenaSharedReport);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProChatContentArenaSharedReport p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ReportInstanceId != p1.ReportInstanceId)
		{
			return false;
		}
		if (TargetName != p1.TargetName)
		{
			return false;
		}
		if (RecordType != p1.RecordType)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ReportInstanceId != 0L)
		{
			num ^= ReportInstanceId.GetHashCode();
		}
		if (TargetName.Length != 0)
		{
			num ^= TargetName.GetHashCode();
		}
		if (RecordType != 0)
		{
			num ^= RecordType.GetHashCode();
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
		if (ReportInstanceId != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt64(ReportInstanceId);
		}
		if (TargetName.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(TargetName);
		}
		if (RecordType != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(RecordType);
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
		if (ReportInstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(ReportInstanceId);
		}
		if (TargetName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TargetName);
		}
		if (RecordType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RecordType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProChatContentArenaSharedReport p1)
	{
		if (p1 != null)
		{
			if (p1.ReportInstanceId != 0L)
			{
				ReportInstanceId = p1.ReportInstanceId;
			}
			if (p1.TargetName.Length != 0)
			{
				TargetName = p1.TargetName;
			}
			if (p1.RecordType != 0)
			{
				RecordType = p1.RecordType;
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
				ReportInstanceId = p1.ReadUInt64();
				break;
			case 18u:
				TargetName = p1.ReadString();
				break;
			case 24u:
				RecordType = p1.ReadInt32();
				break;
			}
		}
	}
}
