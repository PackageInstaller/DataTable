using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildBasicInfo : IMessage<ProGuildBasicInfo>, IMessage, IEquatable<ProGuildBasicInfo>, IDeepCloneable<ProGuildBasicInfo>
{
	private static readonly MessageParser<ProGuildBasicInfo> _parser = new MessageParser<ProGuildBasicInfo>(() => new ProGuildBasicInfo());

	private UnknownFieldSet _unknownFields;

	public const int GuildIdFieldNumber = 1;

	private ulong GuildId_;

	public const int GuildNameFieldNumber = 2;

	private string GuildName_ = "";

	public const int AnnouncementFieldNumber = 3;

	private string Announcement_ = "";

	public const int AutoJoinFieldNumber = 4;

	private bool AutoJoin_;

	public const int VersionFieldNumber = 5;

	private int Version_;

	public const int IsInDemiseProcessFieldNumber = 6;

	private bool IsInDemiseProcess_;

	public const int DemiseTargetUserIdFieldNumber = 7;

	private string DemiseTargetUserId_ = "";

	public const int NextDemiseTimeFieldNumber = 8;

	private long NextDemiseTime_;

	public const int ApplyDemiseTimeFieldNumber = 9;

	private long ApplyDemiseTime_;

	public const int IsInImpeachProcessFieldNumber = 10;

	private bool IsInImpeachProcess_;

	public const int NextImpeachTimeFieldNumber = 11;

	private long NextImpeachTime_;

	public const int ApplyImpeachTimeFieldNumber = 12;

	private long ApplyImpeachTime_;

	public const int TotalActivityPointFieldNumber = 13;

	private int TotalActivityPoint_;

	public const int RecruitCountFieldNumber = 14;

	private int RecruitCount_;

	public const int NextRecruitTimeFieldNumber = 15;

	private long NextRecruitTime_;

	public const int ChangeNameEndTimeFieldNumber = 16;

	private long ChangeNameEndTime_;

	public const int LastWeekMemberActivityFieldNumber = 17;

	private long LastWeekMemberActivity_;

	public const int LastRecruitTimeFieldNumber = 18;

	private long LastRecruitTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildBasicInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(10);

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
	public int Version
	{
		get
		{
			return Version_;
		}
		set
		{
			Version_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsInDemiseProcess
	{
		get
		{
			return IsInDemiseProcess_;
		}
		set
		{
			IsInDemiseProcess_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string DemiseTargetUserId
	{
		get
		{
			return DemiseTargetUserId_;
		}
		set
		{
			DemiseTargetUserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public long NextDemiseTime
	{
		get
		{
			return NextDemiseTime_;
		}
		set
		{
			NextDemiseTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long ApplyDemiseTime
	{
		get
		{
			return ApplyDemiseTime_;
		}
		set
		{
			ApplyDemiseTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsInImpeachProcess
	{
		get
		{
			return IsInImpeachProcess_;
		}
		set
		{
			IsInImpeachProcess_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long NextImpeachTime
	{
		get
		{
			return NextImpeachTime_;
		}
		set
		{
			NextImpeachTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long ApplyImpeachTime
	{
		get
		{
			return ApplyImpeachTime_;
		}
		set
		{
			ApplyImpeachTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TotalActivityPoint
	{
		get
		{
			return TotalActivityPoint_;
		}
		set
		{
			TotalActivityPoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RecruitCount
	{
		get
		{
			return RecruitCount_;
		}
		set
		{
			RecruitCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long NextRecruitTime
	{
		get
		{
			return NextRecruitTime_;
		}
		set
		{
			NextRecruitTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long ChangeNameEndTime
	{
		get
		{
			return ChangeNameEndTime_;
		}
		set
		{
			ChangeNameEndTime_ = value;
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
	public ProGuildBasicInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildBasicInfo(ProGuildBasicInfo p1)
		: this()
	{
		GuildId_ = p1.GuildId_;
		GuildName_ = p1.GuildName_;
		Announcement_ = p1.Announcement_;
		AutoJoin_ = p1.AutoJoin_;
		Version_ = p1.Version_;
		IsInDemiseProcess_ = p1.IsInDemiseProcess_;
		DemiseTargetUserId_ = p1.DemiseTargetUserId_;
		NextDemiseTime_ = p1.NextDemiseTime_;
		ApplyDemiseTime_ = p1.ApplyDemiseTime_;
		IsInImpeachProcess_ = p1.IsInImpeachProcess_;
		NextImpeachTime_ = p1.NextImpeachTime_;
		ApplyImpeachTime_ = p1.ApplyImpeachTime_;
		TotalActivityPoint_ = p1.TotalActivityPoint_;
		RecruitCount_ = p1.RecruitCount_;
		NextRecruitTime_ = p1.NextRecruitTime_;
		ChangeNameEndTime_ = p1.ChangeNameEndTime_;
		LastWeekMemberActivity_ = p1.LastWeekMemberActivity_;
		LastRecruitTime_ = p1.LastRecruitTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildBasicInfo Clone()
	{
		return new ProGuildBasicInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProGuildBasicInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildBasicInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (GuildId != p1.GuildId)
		{
			return false;
		}
		if (GuildName != p1.GuildName)
		{
			return false;
		}
		if (Announcement != p1.Announcement)
		{
			return false;
		}
		if (AutoJoin != p1.AutoJoin)
		{
			return false;
		}
		if (Version != p1.Version)
		{
			return false;
		}
		if (IsInDemiseProcess != p1.IsInDemiseProcess)
		{
			return false;
		}
		if (DemiseTargetUserId != p1.DemiseTargetUserId)
		{
			return false;
		}
		if (NextDemiseTime != p1.NextDemiseTime)
		{
			return false;
		}
		if (ApplyDemiseTime != p1.ApplyDemiseTime)
		{
			return false;
		}
		if (IsInImpeachProcess != p1.IsInImpeachProcess)
		{
			return false;
		}
		if (NextImpeachTime != p1.NextImpeachTime)
		{
			return false;
		}
		if (ApplyImpeachTime != p1.ApplyImpeachTime)
		{
			return false;
		}
		if (TotalActivityPoint != p1.TotalActivityPoint)
		{
			return false;
		}
		if (RecruitCount != p1.RecruitCount)
		{
			return false;
		}
		if (NextRecruitTime != p1.NextRecruitTime)
		{
			return false;
		}
		if (ChangeNameEndTime != p1.ChangeNameEndTime)
		{
			return false;
		}
		if (LastWeekMemberActivity != p1.LastWeekMemberActivity)
		{
			return false;
		}
		if (LastRecruitTime != p1.LastRecruitTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
		if (Announcement.Length != 0)
		{
			num ^= Announcement.GetHashCode();
		}
		if (AutoJoin)
		{
			num ^= AutoJoin.GetHashCode();
		}
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
		}
		if (IsInDemiseProcess)
		{
			num ^= IsInDemiseProcess.GetHashCode();
		}
		if (DemiseTargetUserId.Length != 0)
		{
			num ^= DemiseTargetUserId.GetHashCode();
		}
		if (NextDemiseTime != 0L)
		{
			num ^= NextDemiseTime.GetHashCode();
		}
		if (ApplyDemiseTime != 0L)
		{
			num ^= ApplyDemiseTime.GetHashCode();
		}
		if (IsInImpeachProcess)
		{
			num ^= IsInImpeachProcess.GetHashCode();
		}
		if (NextImpeachTime != 0L)
		{
			num ^= NextImpeachTime.GetHashCode();
		}
		if (ApplyImpeachTime != 0L)
		{
			num ^= ApplyImpeachTime.GetHashCode();
		}
		if (TotalActivityPoint != 0)
		{
			num ^= TotalActivityPoint.GetHashCode();
		}
		if (RecruitCount != 0)
		{
			num ^= RecruitCount.GetHashCode();
		}
		if (NextRecruitTime != 0L)
		{
			num ^= NextRecruitTime.GetHashCode();
		}
		if (ChangeNameEndTime != 0L)
		{
			num ^= ChangeNameEndTime.GetHashCode();
		}
		if (LastWeekMemberActivity != 0L)
		{
			num ^= LastWeekMemberActivity.GetHashCode();
		}
		if (LastRecruitTime != 0L)
		{
			num ^= LastRecruitTime.GetHashCode();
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
		if (GuildId != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt64(GuildId);
		}
		if (GuildName.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(GuildName);
		}
		if (Announcement.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(Announcement);
		}
		if (AutoJoin)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(AutoJoin);
		}
		if (Version != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Version);
		}
		if (IsInDemiseProcess)
		{
			p1.WriteRawTag(48);
			p1.WriteBool(IsInDemiseProcess);
		}
		if (DemiseTargetUserId.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(DemiseTargetUserId);
		}
		if (NextDemiseTime != 0L)
		{
			p1.WriteRawTag(64);
			p1.WriteInt64(NextDemiseTime);
		}
		if (ApplyDemiseTime != 0L)
		{
			p1.WriteRawTag(72);
			p1.WriteInt64(ApplyDemiseTime);
		}
		if (IsInImpeachProcess)
		{
			p1.WriteRawTag(80);
			p1.WriteBool(IsInImpeachProcess);
		}
		if (NextImpeachTime != 0L)
		{
			p1.WriteRawTag(88);
			p1.WriteInt64(NextImpeachTime);
		}
		if (ApplyImpeachTime != 0L)
		{
			p1.WriteRawTag(96);
			p1.WriteInt64(ApplyImpeachTime);
		}
		if (TotalActivityPoint != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(TotalActivityPoint);
		}
		if (RecruitCount != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(RecruitCount);
		}
		if (NextRecruitTime != 0L)
		{
			p1.WriteRawTag(120);
			p1.WriteInt64(NextRecruitTime);
		}
		if (ChangeNameEndTime != 0L)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteInt64(ChangeNameEndTime);
		}
		if (LastWeekMemberActivity != 0L)
		{
			p1.WriteRawTag(136, 1);
			p1.WriteInt64(LastWeekMemberActivity);
		}
		if (LastRecruitTime != 0L)
		{
			p1.WriteRawTag(144, 1);
			p1.WriteInt64(LastRecruitTime);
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
		if (GuildId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(GuildId);
		}
		if (GuildName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GuildName);
		}
		if (Announcement.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Announcement);
		}
		if (AutoJoin)
		{
			num += 2;
		}
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Version);
		}
		if (IsInDemiseProcess)
		{
			num += 2;
		}
		if (DemiseTargetUserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DemiseTargetUserId);
		}
		if (NextDemiseTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NextDemiseTime);
		}
		if (ApplyDemiseTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ApplyDemiseTime);
		}
		if (IsInImpeachProcess)
		{
			num += 2;
		}
		if (NextImpeachTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NextImpeachTime);
		}
		if (ApplyImpeachTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ApplyImpeachTime);
		}
		if (TotalActivityPoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalActivityPoint);
		}
		if (RecruitCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RecruitCount);
		}
		if (NextRecruitTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NextRecruitTime);
		}
		if (ChangeNameEndTime != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(ChangeNameEndTime);
		}
		if (LastWeekMemberActivity != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(LastWeekMemberActivity);
		}
		if (LastRecruitTime != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(LastRecruitTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGuildBasicInfo p1)
	{
		if (p1 != null)
		{
			if (p1.GuildId != 0L)
			{
				GuildId = p1.GuildId;
			}
			if (p1.GuildName.Length != 0)
			{
				GuildName = p1.GuildName;
			}
			if (p1.Announcement.Length != 0)
			{
				Announcement = p1.Announcement;
			}
			if (p1.AutoJoin)
			{
				AutoJoin = p1.AutoJoin;
			}
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			if (p1.IsInDemiseProcess)
			{
				IsInDemiseProcess = p1.IsInDemiseProcess;
			}
			if (p1.DemiseTargetUserId.Length != 0)
			{
				DemiseTargetUserId = p1.DemiseTargetUserId;
			}
			if (p1.NextDemiseTime != 0L)
			{
				NextDemiseTime = p1.NextDemiseTime;
			}
			if (p1.ApplyDemiseTime != 0L)
			{
				ApplyDemiseTime = p1.ApplyDemiseTime;
			}
			if (p1.IsInImpeachProcess)
			{
				IsInImpeachProcess = p1.IsInImpeachProcess;
			}
			if (p1.NextImpeachTime != 0L)
			{
				NextImpeachTime = p1.NextImpeachTime;
			}
			if (p1.ApplyImpeachTime != 0L)
			{
				ApplyImpeachTime = p1.ApplyImpeachTime;
			}
			if (p1.TotalActivityPoint != 0)
			{
				TotalActivityPoint = p1.TotalActivityPoint;
			}
			if (p1.RecruitCount != 0)
			{
				RecruitCount = p1.RecruitCount;
			}
			if (p1.NextRecruitTime != 0L)
			{
				NextRecruitTime = p1.NextRecruitTime;
			}
			if (p1.ChangeNameEndTime != 0L)
			{
				ChangeNameEndTime = p1.ChangeNameEndTime;
			}
			if (p1.LastWeekMemberActivity != 0L)
			{
				LastWeekMemberActivity = p1.LastWeekMemberActivity;
			}
			if (p1.LastRecruitTime != 0L)
			{
				LastRecruitTime = p1.LastRecruitTime;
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
				GuildId = p1.ReadUInt64();
				break;
			case 18u:
				GuildName = p1.ReadString();
				break;
			case 26u:
				Announcement = p1.ReadString();
				break;
			case 32u:
				AutoJoin = p1.ReadBool();
				break;
			case 40u:
				Version = p1.ReadInt32();
				break;
			case 48u:
				IsInDemiseProcess = p1.ReadBool();
				break;
			case 58u:
				DemiseTargetUserId = p1.ReadString();
				break;
			case 64u:
				NextDemiseTime = p1.ReadInt64();
				break;
			case 72u:
				ApplyDemiseTime = p1.ReadInt64();
				break;
			case 80u:
				IsInImpeachProcess = p1.ReadBool();
				break;
			case 88u:
				NextImpeachTime = p1.ReadInt64();
				break;
			case 96u:
				ApplyImpeachTime = p1.ReadInt64();
				break;
			case 104u:
				TotalActivityPoint = p1.ReadInt32();
				break;
			case 112u:
				RecruitCount = p1.ReadInt32();
				break;
			case 120u:
				NextRecruitTime = p1.ReadInt64();
				break;
			case 128u:
				ChangeNameEndTime = p1.ReadInt64();
				break;
			case 136u:
				LastWeekMemberActivity = p1.ReadInt64();
				break;
			case 144u:
				LastRecruitTime = p1.ReadInt64();
				break;
			}
		}
	}
}
