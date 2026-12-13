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
	public ProGuildBasicInfo(ProGuildBasicInfo _1)
		: this()
	{
		GuildId_ = _1.GuildId_;
		GuildName_ = _1.GuildName_;
		Announcement_ = _1.Announcement_;
		AutoJoin_ = _1.AutoJoin_;
		Version_ = _1.Version_;
		IsInDemiseProcess_ = _1.IsInDemiseProcess_;
		DemiseTargetUserId_ = _1.DemiseTargetUserId_;
		NextDemiseTime_ = _1.NextDemiseTime_;
		ApplyDemiseTime_ = _1.ApplyDemiseTime_;
		IsInImpeachProcess_ = _1.IsInImpeachProcess_;
		NextImpeachTime_ = _1.NextImpeachTime_;
		ApplyImpeachTime_ = _1.ApplyImpeachTime_;
		TotalActivityPoint_ = _1.TotalActivityPoint_;
		RecruitCount_ = _1.RecruitCount_;
		NextRecruitTime_ = _1.NextRecruitTime_;
		ChangeNameEndTime_ = _1.ChangeNameEndTime_;
		LastWeekMemberActivity_ = _1.LastWeekMemberActivity_;
		LastRecruitTime_ = _1.LastRecruitTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildBasicInfo Clone()
	{
		return new ProGuildBasicInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGuildBasicInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildBasicInfo _1)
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
		if (Announcement != _1.Announcement)
		{
			return false;
		}
		if (AutoJoin != _1.AutoJoin)
		{
			return false;
		}
		if (Version != _1.Version)
		{
			return false;
		}
		if (IsInDemiseProcess != _1.IsInDemiseProcess)
		{
			return false;
		}
		if (DemiseTargetUserId != _1.DemiseTargetUserId)
		{
			return false;
		}
		if (NextDemiseTime != _1.NextDemiseTime)
		{
			return false;
		}
		if (ApplyDemiseTime != _1.ApplyDemiseTime)
		{
			return false;
		}
		if (IsInImpeachProcess != _1.IsInImpeachProcess)
		{
			return false;
		}
		if (NextImpeachTime != _1.NextImpeachTime)
		{
			return false;
		}
		if (ApplyImpeachTime != _1.ApplyImpeachTime)
		{
			return false;
		}
		if (TotalActivityPoint != _1.TotalActivityPoint)
		{
			return false;
		}
		if (RecruitCount != _1.RecruitCount)
		{
			return false;
		}
		if (NextRecruitTime != _1.NextRecruitTime)
		{
			return false;
		}
		if (ChangeNameEndTime != _1.ChangeNameEndTime)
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
		if (Announcement.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(Announcement);
		}
		if (AutoJoin)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(AutoJoin);
		}
		if (Version != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Version);
		}
		if (IsInDemiseProcess)
		{
			_1.WriteRawTag(48);
			_1.WriteBool(IsInDemiseProcess);
		}
		if (DemiseTargetUserId.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(DemiseTargetUserId);
		}
		if (NextDemiseTime != 0L)
		{
			_1.WriteRawTag(64);
			_1.WriteInt64(NextDemiseTime);
		}
		if (ApplyDemiseTime != 0L)
		{
			_1.WriteRawTag(72);
			_1.WriteInt64(ApplyDemiseTime);
		}
		if (IsInImpeachProcess)
		{
			_1.WriteRawTag(80);
			_1.WriteBool(IsInImpeachProcess);
		}
		if (NextImpeachTime != 0L)
		{
			_1.WriteRawTag(88);
			_1.WriteInt64(NextImpeachTime);
		}
		if (ApplyImpeachTime != 0L)
		{
			_1.WriteRawTag(96);
			_1.WriteInt64(ApplyImpeachTime);
		}
		if (TotalActivityPoint != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(TotalActivityPoint);
		}
		if (RecruitCount != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(RecruitCount);
		}
		if (NextRecruitTime != 0L)
		{
			_1.WriteRawTag(120);
			_1.WriteInt64(NextRecruitTime);
		}
		if (ChangeNameEndTime != 0L)
		{
			_1.WriteRawTag(128, 1);
			_1.WriteInt64(ChangeNameEndTime);
		}
		if (LastWeekMemberActivity != 0L)
		{
			_1.WriteRawTag(136, 1);
			_1.WriteInt64(LastWeekMemberActivity);
		}
		if (LastRecruitTime != 0L)
		{
			_1.WriteRawTag(144, 1);
			_1.WriteInt64(LastRecruitTime);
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
	public void MergeFrom(ProGuildBasicInfo _1)
	{
		if (_1 != null)
		{
			if (_1.GuildId != 0L)
			{
				GuildId = _1.GuildId;
			}
			if (_1.GuildName.Length != 0)
			{
				GuildName = _1.GuildName;
			}
			if (_1.Announcement.Length != 0)
			{
				Announcement = _1.Announcement;
			}
			if (_1.AutoJoin)
			{
				AutoJoin = _1.AutoJoin;
			}
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			if (_1.IsInDemiseProcess)
			{
				IsInDemiseProcess = _1.IsInDemiseProcess;
			}
			if (_1.DemiseTargetUserId.Length != 0)
			{
				DemiseTargetUserId = _1.DemiseTargetUserId;
			}
			if (_1.NextDemiseTime != 0L)
			{
				NextDemiseTime = _1.NextDemiseTime;
			}
			if (_1.ApplyDemiseTime != 0L)
			{
				ApplyDemiseTime = _1.ApplyDemiseTime;
			}
			if (_1.IsInImpeachProcess)
			{
				IsInImpeachProcess = _1.IsInImpeachProcess;
			}
			if (_1.NextImpeachTime != 0L)
			{
				NextImpeachTime = _1.NextImpeachTime;
			}
			if (_1.ApplyImpeachTime != 0L)
			{
				ApplyImpeachTime = _1.ApplyImpeachTime;
			}
			if (_1.TotalActivityPoint != 0)
			{
				TotalActivityPoint = _1.TotalActivityPoint;
			}
			if (_1.RecruitCount != 0)
			{
				RecruitCount = _1.RecruitCount;
			}
			if (_1.NextRecruitTime != 0L)
			{
				NextRecruitTime = _1.NextRecruitTime;
			}
			if (_1.ChangeNameEndTime != 0L)
			{
				ChangeNameEndTime = _1.ChangeNameEndTime;
			}
			if (_1.LastWeekMemberActivity != 0L)
			{
				LastWeekMemberActivity = _1.LastWeekMemberActivity;
			}
			if (_1.LastRecruitTime != 0L)
			{
				LastRecruitTime = _1.LastRecruitTime;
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
			case 8u:
				GuildId = _1.ReadUInt64();
				break;
			case 18u:
				GuildName = _1.ReadString();
				break;
			case 26u:
				Announcement = _1.ReadString();
				break;
			case 32u:
				AutoJoin = _1.ReadBool();
				break;
			case 40u:
				Version = _1.ReadInt32();
				break;
			case 48u:
				IsInDemiseProcess = _1.ReadBool();
				break;
			case 58u:
				DemiseTargetUserId = _1.ReadString();
				break;
			case 64u:
				NextDemiseTime = _1.ReadInt64();
				break;
			case 72u:
				ApplyDemiseTime = _1.ReadInt64();
				break;
			case 80u:
				IsInImpeachProcess = _1.ReadBool();
				break;
			case 88u:
				NextImpeachTime = _1.ReadInt64();
				break;
			case 96u:
				ApplyImpeachTime = _1.ReadInt64();
				break;
			case 104u:
				TotalActivityPoint = _1.ReadInt32();
				break;
			case 112u:
				RecruitCount = _1.ReadInt32();
				break;
			case 120u:
				NextRecruitTime = _1.ReadInt64();
				break;
			case 128u:
				ChangeNameEndTime = _1.ReadInt64();
				break;
			case 136u:
				LastWeekMemberActivity = _1.ReadInt64();
				break;
			case 144u:
				LastRecruitTime = _1.ReadInt64();
				break;
			}
		}
	}
}
