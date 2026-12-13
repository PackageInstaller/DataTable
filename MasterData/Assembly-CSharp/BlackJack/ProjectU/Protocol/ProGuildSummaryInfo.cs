using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildSummaryInfo : IMessage<ProGuildSummaryInfo>, IMessage, IEquatable<ProGuildSummaryInfo>, IDeepCloneable<ProGuildSummaryInfo>
{
	private static readonly MessageParser<ProGuildSummaryInfo> _parser = new MessageParser<ProGuildSummaryInfo>(() => new ProGuildSummaryInfo());

	private UnknownFieldSet _unknownFields;

	public const int GuildIdFieldNumber = 1;

	private ulong GuildId_;

	public const int GuildNameFieldNumber = 2;

	private string GuildName_ = "";

	public const int FightFieldNumber = 3;

	private int Fight_;

	public const int LastWeekActivitiesFieldNumber = 5;

	private int LastWeekActivities_;

	public const int AnnouncementFieldNumber = 6;

	private string Announcement_ = "";

	public const int ChairmanFieldNumber = 7;

	private ProGuildMemberInfo Chairman_;

	public const int HaveSendJoinReqFieldNumber = 8;

	private bool HaveSendJoinReq_;

	public const int MemberCountFieldNumber = 9;

	private int MemberCount_;

	public const int AutoJoinFieldNumber = 10;

	private bool AutoJoin_;

	public const int IsMemberFlowFrequentlyFieldNumber = 11;

	private bool IsMemberFlowFrequently_;

	public const int LastWeekMemberActivityFieldNumber = 12;

	private long LastWeekMemberActivity_;

	public const int LastRecruitTimeFieldNumber = 13;

	private long LastRecruitTime_;

	public const int CompleteExpeditionCountFieldNumber = 14;

	private int CompleteExpeditionCount_;

	public const int GuildBattleGradeScoreFieldNumber = 15;

	private int GuildBattleGradeScore_;

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildSummaryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(28);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong GuildId
	{
		get
		{
			return GuildId_;
		}
		set
		{
			GuildId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string GuildName
	{
		get
		{
			return GuildName_;
		}
		set
		{
			GuildName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int Fight
	{
		get
		{
			return Fight_;
		}
		set
		{
			Fight_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LastWeekActivities
	{
		get
		{
			return LastWeekActivities_;
		}
		set
		{
			LastWeekActivities_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Announcement
	{
		get
		{
			return Announcement_;
		}
		set
		{
			Announcement_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ProGuildMemberInfo Chairman
	{
		get
		{
			return Chairman_;
		}
		set
		{
			Chairman_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool HaveSendJoinReq
	{
		get
		{
			return HaveSendJoinReq_;
		}
		set
		{
			HaveSendJoinReq_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MemberCount
	{
		get
		{
			return MemberCount_;
		}
		set
		{
			MemberCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool AutoJoin
	{
		get
		{
			return AutoJoin_;
		}
		set
		{
			AutoJoin_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsMemberFlowFrequently
	{
		get
		{
			return IsMemberFlowFrequently_;
		}
		set
		{
			IsMemberFlowFrequently_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long LastWeekMemberActivity
	{
		get
		{
			return LastWeekMemberActivity_;
		}
		set
		{
			LastWeekMemberActivity_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long LastRecruitTime
	{
		get
		{
			return LastRecruitTime_;
		}
		set
		{
			LastRecruitTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CompleteExpeditionCount
	{
		get
		{
			return CompleteExpeditionCount_;
		}
		set
		{
			CompleteExpeditionCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GuildBattleGradeScore
	{
		get
		{
			return GuildBattleGradeScore_;
		}
		set
		{
			GuildBattleGradeScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildSummaryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildSummaryInfo(ProGuildSummaryInfo _1)
		: this()
	{
		GuildId_ = _1.GuildId_;
		GuildName_ = _1.GuildName_;
		Fight_ = _1.Fight_;
		LastWeekActivities_ = _1.LastWeekActivities_;
		Announcement_ = _1.Announcement_;
		Chairman_ = ((_1.Chairman_ != null) ? _1.Chairman_.Clone() : null);
		HaveSendJoinReq_ = _1.HaveSendJoinReq_;
		MemberCount_ = _1.MemberCount_;
		AutoJoin_ = _1.AutoJoin_;
		IsMemberFlowFrequently_ = _1.IsMemberFlowFrequently_;
		LastWeekMemberActivity_ = _1.LastWeekMemberActivity_;
		LastRecruitTime_ = _1.LastRecruitTime_;
		CompleteExpeditionCount_ = _1.CompleteExpeditionCount_;
		GuildBattleGradeScore_ = _1.GuildBattleGradeScore_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildSummaryInfo Clone()
	{
		return new ProGuildSummaryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGuildSummaryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildSummaryInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (GuildId != _1.GuildId)
		{
			return false;
		}
		if (GuildName != _1.GuildName)
		{
			return false;
		}
		if (Fight != _1.Fight)
		{
			return false;
		}
		if (LastWeekActivities != _1.LastWeekActivities)
		{
			return false;
		}
		if (Announcement != _1.Announcement)
		{
			return false;
		}
		if (!object.Equals(Chairman, _1.Chairman))
		{
			return false;
		}
		if (HaveSendJoinReq != _1.HaveSendJoinReq)
		{
			return false;
		}
		if (MemberCount != _1.MemberCount)
		{
			return false;
		}
		if (AutoJoin != _1.AutoJoin)
		{
			return false;
		}
		if (IsMemberFlowFrequently != _1.IsMemberFlowFrequently)
		{
			return false;
		}
		if (LastWeekMemberActivity != _1.LastWeekMemberActivity)
		{
			return false;
		}
		if (LastRecruitTime != _1.LastRecruitTime)
		{
			return false;
		}
		if (CompleteExpeditionCount != _1.CompleteExpeditionCount)
		{
			return false;
		}
		if (GuildBattleGradeScore != _1.GuildBattleGradeScore)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GuildId != 0L)
		{
			num ^= GuildId.GetHashCode();
		}
		if (GuildName.Length != 0)
		{
			num ^= GuildName.GetHashCode();
		}
		if (Fight != 0)
		{
			num ^= Fight.GetHashCode();
		}
		if (LastWeekActivities != 0)
		{
			num ^= LastWeekActivities.GetHashCode();
		}
		if (Announcement.Length != 0)
		{
			num ^= Announcement.GetHashCode();
		}
		if (Chairman_ != null)
		{
			num ^= Chairman.GetHashCode();
		}
		if (HaveSendJoinReq)
		{
			num ^= HaveSendJoinReq.GetHashCode();
		}
		if (MemberCount != 0)
		{
			num ^= MemberCount.GetHashCode();
		}
		if (AutoJoin)
		{
			num ^= AutoJoin.GetHashCode();
		}
		if (IsMemberFlowFrequently)
		{
			num ^= IsMemberFlowFrequently.GetHashCode();
		}
		if (LastWeekMemberActivity != 0L)
		{
			num ^= LastWeekMemberActivity.GetHashCode();
		}
		if (LastRecruitTime != 0L)
		{
			num ^= LastRecruitTime.GetHashCode();
		}
		if (CompleteExpeditionCount != 0)
		{
			num ^= CompleteExpeditionCount.GetHashCode();
		}
		if (GuildBattleGradeScore != 0)
		{
			num ^= GuildBattleGradeScore.GetHashCode();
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
		if (GuildId != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt64(GuildId);
		}
		if (GuildName.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(GuildName);
		}
		if (Fight != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Fight);
		}
		if (LastWeekActivities != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(LastWeekActivities);
		}
		if (Announcement.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(Announcement);
		}
		if (Chairman_ != null)
		{
			_1.WriteRawTag(58);
			_1.WriteMessage(Chairman);
		}
		if (HaveSendJoinReq)
		{
			_1.WriteRawTag(64);
			_1.WriteBool(HaveSendJoinReq);
		}
		if (MemberCount != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(MemberCount);
		}
		if (AutoJoin)
		{
			_1.WriteRawTag(80);
			_1.WriteBool(AutoJoin);
		}
		if (IsMemberFlowFrequently)
		{
			_1.WriteRawTag(88);
			_1.WriteBool(IsMemberFlowFrequently);
		}
		if (LastWeekMemberActivity != 0L)
		{
			_1.WriteRawTag(96);
			_1.WriteInt64(LastWeekMemberActivity);
		}
		if (LastRecruitTime != 0L)
		{
			_1.WriteRawTag(104);
			_1.WriteInt64(LastRecruitTime);
		}
		if (CompleteExpeditionCount != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(CompleteExpeditionCount);
		}
		if (GuildBattleGradeScore != 0)
		{
			_1.WriteRawTag(120);
			_1.WriteInt32(GuildBattleGradeScore);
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
		if (GuildId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(GuildId);
		}
		if (GuildName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GuildName);
		}
		if (Fight != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Fight);
		}
		if (LastWeekActivities != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LastWeekActivities);
		}
		if (Announcement.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Announcement);
		}
		if (Chairman_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Chairman);
		}
		if (HaveSendJoinReq)
		{
			num += 2;
		}
		if (MemberCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MemberCount);
		}
		if (AutoJoin)
		{
			num += 2;
		}
		if (IsMemberFlowFrequently)
		{
			num += 2;
		}
		if (LastWeekMemberActivity != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LastWeekMemberActivity);
		}
		if (LastRecruitTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LastRecruitTime);
		}
		if (CompleteExpeditionCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CompleteExpeditionCount);
		}
		if (GuildBattleGradeScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GuildBattleGradeScore);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGuildSummaryInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.GuildId != 0L)
		{
			GuildId = _1.GuildId;
		}
		if (_1.GuildName.Length != 0)
		{
			GuildName = _1.GuildName;
		}
		if (_1.Fight != 0)
		{
			Fight = _1.Fight;
		}
		if (_1.LastWeekActivities != 0)
		{
			LastWeekActivities = _1.LastWeekActivities;
		}
		if (_1.Announcement.Length != 0)
		{
			Announcement = _1.Announcement;
		}
		if (_1.Chairman_ != null)
		{
			if (Chairman_ == null)
			{
				Chairman_ = new ProGuildMemberInfo();
			}
			Chairman.MergeFrom(_1.Chairman);
		}
		if (_1.HaveSendJoinReq)
		{
			HaveSendJoinReq = _1.HaveSendJoinReq;
		}
		if (_1.MemberCount != 0)
		{
			MemberCount = _1.MemberCount;
		}
		if (_1.AutoJoin)
		{
			AutoJoin = _1.AutoJoin;
		}
		if (_1.IsMemberFlowFrequently)
		{
			IsMemberFlowFrequently = _1.IsMemberFlowFrequently;
		}
		if (_1.LastWeekMemberActivity != 0L)
		{
			LastWeekMemberActivity = _1.LastWeekMemberActivity;
		}
		if (_1.LastRecruitTime != 0L)
		{
			LastRecruitTime = _1.LastRecruitTime;
		}
		if (_1.CompleteExpeditionCount != 0)
		{
			CompleteExpeditionCount = _1.CompleteExpeditionCount;
		}
		if (_1.GuildBattleGradeScore != 0)
		{
			GuildBattleGradeScore = _1.GuildBattleGradeScore;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
			case 8u:
				GuildId = _1.ReadUInt64();
				break;
			case 18u:
				GuildName = _1.ReadString();
				break;
			case 24u:
				Fight = _1.ReadInt32();
				break;
			case 40u:
				LastWeekActivities = _1.ReadInt32();
				break;
			case 50u:
				Announcement = _1.ReadString();
				break;
			case 58u:
				if (Chairman_ == null)
				{
					Chairman_ = new ProGuildMemberInfo();
				}
				_1.ReadMessage(Chairman_);
				break;
			case 64u:
				HaveSendJoinReq = _1.ReadBool();
				break;
			case 72u:
				MemberCount = _1.ReadInt32();
				break;
			case 80u:
				AutoJoin = _1.ReadBool();
				break;
			case 88u:
				IsMemberFlowFrequently = _1.ReadBool();
				break;
			case 96u:
				LastWeekMemberActivity = _1.ReadInt64();
				break;
			case 104u:
				LastRecruitTime = _1.ReadInt64();
				break;
			case 112u:
				CompleteExpeditionCount = _1.ReadInt32();
				break;
			case 120u:
				GuildBattleGradeScore = _1.ReadInt32();
				break;
			}
		}
	}
}
