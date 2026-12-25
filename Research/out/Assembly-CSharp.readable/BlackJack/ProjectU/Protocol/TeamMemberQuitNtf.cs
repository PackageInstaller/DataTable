using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TeamMemberQuitNtf : IMessage<TeamMemberQuitNtf>, IMessage, IEquatable<TeamMemberQuitNtf>, IDeepCloneable<TeamMemberQuitNtf>
{
	private static readonly MessageParser<TeamMemberQuitNtf> _parser = new MessageParser<TeamMemberQuitNtf>(() => new TeamMemberQuitNtf());

	private UnknownFieldSet _unknownFields;

	public const int QuitUserIdFieldNumber = 1;

	private string QuitUserId_ = "";

	public const int LeaderFieldNumber = 2;

	private string Leader_ = "";

	public const int LeaderKickOutTimeFieldNumber = 3;

	private long LeaderKickOutTime_;

	[DebuggerNonUserCode]
	public static MessageParser<TeamMemberQuitNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TeamReflection.Descriptor.MessageTypes.get_Item(15);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string QuitUserId
	{
		get
		{
			return QuitUserId_;
		}
		set
		{
			QuitUserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Leader
	{
		get
		{
			return Leader_;
		}
		set
		{
			Leader_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public long LeaderKickOutTime
	{
		get
		{
			return LeaderKickOutTime_;
		}
		set
		{
			LeaderKickOutTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TeamMemberQuitNtf()
	{
	}

	[DebuggerNonUserCode]
	public TeamMemberQuitNtf(TeamMemberQuitNtf p1)
		: this()
	{
		QuitUserId_ = p1.QuitUserId_;
		Leader_ = p1.Leader_;
		LeaderKickOutTime_ = p1.LeaderKickOutTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TeamMemberQuitNtf Clone()
	{
		return new TeamMemberQuitNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TeamMemberQuitNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(TeamMemberQuitNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (QuitUserId != p1.QuitUserId)
		{
			return false;
		}
		if (Leader != p1.Leader)
		{
			return false;
		}
		if (LeaderKickOutTime != p1.LeaderKickOutTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (QuitUserId.Length != 0)
		{
			num ^= QuitUserId.GetHashCode();
		}
		if (Leader.Length != 0)
		{
			num ^= Leader.GetHashCode();
		}
		if (LeaderKickOutTime != 0L)
		{
			num ^= LeaderKickOutTime.GetHashCode();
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
		if (QuitUserId.Length != 0)
		{
			p1.WriteRawTag(10);
			p1.WriteString(QuitUserId);
		}
		if (Leader.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(Leader);
		}
		if (LeaderKickOutTime != 0L)
		{
			p1.WriteRawTag(24);
			p1.WriteInt64(LeaderKickOutTime);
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
		if (QuitUserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(QuitUserId);
		}
		if (Leader.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Leader);
		}
		if (LeaderKickOutTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LeaderKickOutTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TeamMemberQuitNtf p1)
	{
		if (p1 != null)
		{
			if (p1.QuitUserId.Length != 0)
			{
				QuitUserId = p1.QuitUserId;
			}
			if (p1.Leader.Length != 0)
			{
				Leader = p1.Leader;
			}
			if (p1.LeaderKickOutTime != 0L)
			{
				LeaderKickOutTime = p1.LeaderKickOutTime;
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
				QuitUserId = p1.ReadString();
				break;
			case 18u:
				Leader = p1.ReadString();
				break;
			case 24u:
				LeaderKickOutTime = p1.ReadInt64();
				break;
			}
		}
	}
}
