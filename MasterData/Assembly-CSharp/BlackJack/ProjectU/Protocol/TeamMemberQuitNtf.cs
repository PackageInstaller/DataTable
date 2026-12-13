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
	public TeamMemberQuitNtf(TeamMemberQuitNtf _1)
		: this()
	{
		QuitUserId_ = _1.QuitUserId_;
		Leader_ = _1.Leader_;
		LeaderKickOutTime_ = _1.LeaderKickOutTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TeamMemberQuitNtf Clone()
	{
		return new TeamMemberQuitNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as TeamMemberQuitNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(TeamMemberQuitNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (QuitUserId != _1.QuitUserId)
		{
			return false;
		}
		if (Leader != _1.Leader)
		{
			return false;
		}
		if (LeaderKickOutTime != _1.LeaderKickOutTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (QuitUserId.Length != 0)
		{
			_1.WriteRawTag(10);
			_1.WriteString(QuitUserId);
		}
		if (Leader.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(Leader);
		}
		if (LeaderKickOutTime != 0L)
		{
			_1.WriteRawTag(24);
			_1.WriteInt64(LeaderKickOutTime);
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
	public void MergeFrom(TeamMemberQuitNtf _1)
	{
		if (_1 != null)
		{
			if (_1.QuitUserId.Length != 0)
			{
				QuitUserId = _1.QuitUserId;
			}
			if (_1.Leader.Length != 0)
			{
				Leader = _1.Leader;
			}
			if (_1.LeaderKickOutTime != 0L)
			{
				LeaderKickOutTime = _1.LeaderKickOutTime;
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
				QuitUserId = _1.ReadString();
				break;
			case 18u:
				Leader = _1.ReadString();
				break;
			case 24u:
				LeaderKickOutTime = _1.ReadInt64();
				break;
			}
		}
	}
}
