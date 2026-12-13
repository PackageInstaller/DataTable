using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataPeakArenaSeasonInfo : IMessage<ConfigDataPeakArenaSeasonInfo>, IMessage, IEquatable<ConfigDataPeakArenaSeasonInfo>, IDeepCloneable<ConfigDataPeakArenaSeasonInfo>
{
	private static readonly MessageParser<ConfigDataPeakArenaSeasonInfo> _parser = new MessageParser<ConfigDataPeakArenaSeasonInfo>(() => new ConfigDataPeakArenaSeasonInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int PlayOffSeasonNumFieldNumber = 3;

	private int PlayOffSeasonNum_;

	public const int SeasonSkinFieldNumber = 4;

	private int SeasonSkin_;

	public const int SkinUnlockItemIdFieldNumber = 5;

	private int SkinUnlockItemId_;

	public const int DailyAfkRangeFieldNumber = 6;

	private int DailyAfkRange_;

	public const int AfkTimeFieldNumber = 7;

	private int AfkTime_;

	public const int SSRNumberFieldNumber = 8;

	private int SSRNumber_;

	public const int SRNumberFieldNumber = 9;

	private int SRNumber_;

	public const int MercenaryDropFieldNumber = 10;

	private int MercenaryDrop_;

	public const int MaxTeamMemberFieldNumber = 11;

	private int MaxTeamMember_;

	public const int MaxBackupTeamMemberFieldNumber = 12;

	private int MaxBackupTeamMember_;

	public const int MaxMercenaryFieldNumber = 13;

	private int MaxMercenary_;

	public const int MultipleMatchIsOpenFieldNumber = 14;

	private bool MultipleMatchIsOpen_;

	public const int MultipleNeedGradeFieldNumber = 15;

	private int MultipleNeedGrade_;

	public const int OldWorldModeIsOpenFieldNumber = 16;

	private bool OldWorldModeIsOpen_;

	public const int PlusModeIsOpenFieldNumber = 17;

	private bool PlusModeIsOpen_;

	public const int PlusMaxTeamMemberFieldNumber = 18;

	private int PlusMaxTeamMember_;

	public const int PointRaceWeeksFieldNumber = 19;

	private int PointRaceWeeks_;

	public const int SeasonStartTimeFieldNumber = 20;

	private string SeasonStartTime_ = "";

	public const int SeasonFinishTimeFieldNumber = 21;

	private string SeasonFinishTime_ = "";

	public const int IsInheritFieldNumber = 22;

	private bool IsInherit_;

	public const int MatchStartTimeFieldNumber = 23;

	private string MatchStartTime_ = "";

	public const int MatchFinishTimeFieldNumber = 24;

	private string MatchFinishTime_ = "";

	public const int OldWorldNeedGradeFieldNumber = 25;

	private int OldWorldNeedGrade_;

	public const int PlusNeedGradeFieldNumber = 26;

	private int PlusNeedGrade_;

	public const int PlayOffRewardTimeFieldNumber = 27;

	private string PlayOffRewardTime_ = "";

	public const int PlayOff256StartTimeFieldNumber = 28;

	private string PlayOff256StartTime_ = "";

	public const int PlayOff128StartTimeFieldNumber = 29;

	private string PlayOff128StartTime_ = "";

	public const int PlayOff64StartTimeFieldNumber = 30;

	private string PlayOff64StartTime_ = "";

	public const int PlayOff32StartTimeFieldNumber = 31;

	private string PlayOff32StartTime_ = "";

	public const int PlayOff16StartTimeFieldNumber = 32;

	private string PlayOff16StartTime_ = "";

	public const int PlayOff8StartTimeFieldNumber = 33;

	private string PlayOff8StartTime_ = "";

	public const int PlayOff4StartTimeFieldNumber = 34;

	private string PlayOff4StartTime_ = "";

	public const int PlayOff2StartTimeFieldNumber = 35;

	private string PlayOff2StartTime_ = "";

	public const int PlayOff256BattlesNumberFieldNumber = 36;

	private int PlayOff256BattlesNumber_;

	public const int PlayOff128BattlesNumberFieldNumber = 37;

	private int PlayOff128BattlesNumber_;

	public const int PlayOff64BattlesNumberFieldNumber = 38;

	private int PlayOff64BattlesNumber_;

	public const int PlayOff32BattlesNumberFieldNumber = 39;

	private int PlayOff32BattlesNumber_;

	public const int PlayOff16BattlesNumberFieldNumber = 40;

	private int PlayOff16BattlesNumber_;

	public const int PlayOff8BattlesNumberFieldNumber = 41;

	private int PlayOff8BattlesNumber_;

	public const int PlayOff4BattlesNumberFieldNumber = 42;

	private int PlayOff4BattlesNumber_;

	public const int PlayOff2BattlesNumberFieldNumber = 43;

	private int PlayOff2BattlesNumber_;

	public const int DescStrKeyFieldNumber = 44;

	private string DescStrKey_ = "";

	public DateTime StartDate { get; set; }

	public DateTime FinishDate { get; set; }

	public DateTime LadderFinishDate => StartDate.AddDays(PointRaceWeeks * 7);

	public TimeSpan MatchStartHour { get; set; }

	public TimeSpan MatchFinishHour { get; set; }

	public DateTime PlayOffRewardDateTime { get; set; }

	public DateTime PlayOff256StartDateTime { get; set; }

	public DateTime PlayOff128StartDateTime { get; set; }

	public DateTime PlayOff64StartDateTime { get; set; }

	public DateTime PlayOff32StartDateTime { get; set; }

	public DateTime PlayOff16StartDateTime { get; set; }

	public DateTime PlayOff8StartDateTime { get; set; }

	public DateTime PlayOff4StartDateTime { get; set; }

	public DateTime PlayOff2StartDateTime { get; set; }

	public int ConfigPointRaceWeeks { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataPeakArenaSeasonInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataPeakArenaSeasonInfoReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PlayOffSeasonNum
	{
		get
		{
			return PlayOffSeasonNum_;
		}
		set
		{
			PlayOffSeasonNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SeasonSkin
	{
		get
		{
			return SeasonSkin_;
		}
		set
		{
			SeasonSkin_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SkinUnlockItemId
	{
		get
		{
			return SkinUnlockItemId_;
		}
		set
		{
			SkinUnlockItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DailyAfkRange
	{
		get
		{
			return DailyAfkRange_;
		}
		set
		{
			DailyAfkRange_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AfkTime
	{
		get
		{
			return AfkTime_;
		}
		set
		{
			AfkTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SSRNumber
	{
		get
		{
			return SSRNumber_;
		}
		set
		{
			SSRNumber_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SRNumber
	{
		get
		{
			return SRNumber_;
		}
		set
		{
			SRNumber_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MercenaryDrop
	{
		get
		{
			return MercenaryDrop_;
		}
		set
		{
			MercenaryDrop_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaxTeamMember
	{
		get
		{
			return MaxTeamMember_;
		}
		set
		{
			MaxTeamMember_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaxBackupTeamMember
	{
		get
		{
			return MaxBackupTeamMember_;
		}
		set
		{
			MaxBackupTeamMember_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaxMercenary
	{
		get
		{
			return MaxMercenary_;
		}
		set
		{
			MaxMercenary_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool MultipleMatchIsOpen
	{
		get
		{
			return MultipleMatchIsOpen_;
		}
		set
		{
			MultipleMatchIsOpen_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MultipleNeedGrade
	{
		get
		{
			return MultipleNeedGrade_;
		}
		set
		{
			MultipleNeedGrade_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool OldWorldModeIsOpen
	{
		get
		{
			return OldWorldModeIsOpen_;
		}
		set
		{
			OldWorldModeIsOpen_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool PlusModeIsOpen
	{
		get
		{
			return PlusModeIsOpen_;
		}
		set
		{
			PlusModeIsOpen_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PlusMaxTeamMember
	{
		get
		{
			return PlusMaxTeamMember_;
		}
		set
		{
			PlusMaxTeamMember_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PointRaceWeeks
	{
		get
		{
			return PointRaceWeeks_;
		}
		set
		{
			PointRaceWeeks_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string SeasonStartTime
	{
		get
		{
			return SeasonStartTime_;
		}
		set
		{
			SeasonStartTime_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string SeasonFinishTime
	{
		get
		{
			return SeasonFinishTime_;
		}
		set
		{
			SeasonFinishTime_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool IsInherit
	{
		get
		{
			return IsInherit_;
		}
		set
		{
			IsInherit_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string MatchStartTime
	{
		get
		{
			return MatchStartTime_;
		}
		set
		{
			MatchStartTime_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string MatchFinishTime
	{
		get
		{
			return MatchFinishTime_;
		}
		set
		{
			MatchFinishTime_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int OldWorldNeedGrade
	{
		get
		{
			return OldWorldNeedGrade_;
		}
		set
		{
			OldWorldNeedGrade_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PlusNeedGrade
	{
		get
		{
			return PlusNeedGrade_;
		}
		set
		{
			PlusNeedGrade_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string PlayOffRewardTime
	{
		get
		{
			return PlayOffRewardTime_;
		}
		set
		{
			PlayOffRewardTime_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string PlayOff256StartTime
	{
		get
		{
			return PlayOff256StartTime_;
		}
		set
		{
			PlayOff256StartTime_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string PlayOff128StartTime
	{
		get
		{
			return PlayOff128StartTime_;
		}
		set
		{
			PlayOff128StartTime_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string PlayOff64StartTime
	{
		get
		{
			return PlayOff64StartTime_;
		}
		set
		{
			PlayOff64StartTime_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string PlayOff32StartTime
	{
		get
		{
			return PlayOff32StartTime_;
		}
		set
		{
			PlayOff32StartTime_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string PlayOff16StartTime
	{
		get
		{
			return PlayOff16StartTime_;
		}
		set
		{
			PlayOff16StartTime_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string PlayOff8StartTime
	{
		get
		{
			return PlayOff8StartTime_;
		}
		set
		{
			PlayOff8StartTime_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string PlayOff4StartTime
	{
		get
		{
			return PlayOff4StartTime_;
		}
		set
		{
			PlayOff4StartTime_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string PlayOff2StartTime
	{
		get
		{
			return PlayOff2StartTime_;
		}
		set
		{
			PlayOff2StartTime_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int PlayOff256BattlesNumber
	{
		get
		{
			return PlayOff256BattlesNumber_;
		}
		set
		{
			PlayOff256BattlesNumber_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PlayOff128BattlesNumber
	{
		get
		{
			return PlayOff128BattlesNumber_;
		}
		set
		{
			PlayOff128BattlesNumber_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PlayOff64BattlesNumber
	{
		get
		{
			return PlayOff64BattlesNumber_;
		}
		set
		{
			PlayOff64BattlesNumber_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PlayOff32BattlesNumber
	{
		get
		{
			return PlayOff32BattlesNumber_;
		}
		set
		{
			PlayOff32BattlesNumber_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PlayOff16BattlesNumber
	{
		get
		{
			return PlayOff16BattlesNumber_;
		}
		set
		{
			PlayOff16BattlesNumber_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PlayOff8BattlesNumber
	{
		get
		{
			return PlayOff8BattlesNumber_;
		}
		set
		{
			PlayOff8BattlesNumber_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PlayOff4BattlesNumber
	{
		get
		{
			return PlayOff4BattlesNumber_;
		}
		set
		{
			PlayOff4BattlesNumber_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PlayOff2BattlesNumber
	{
		get
		{
			return PlayOff2BattlesNumber_;
		}
		set
		{
			PlayOff2BattlesNumber_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string DescStrKey
	{
		get
		{
			return DescStrKey_;
		}
		set
		{
			DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc => ConfigDataUtils._0024MGb(DescStrKey);

	public void ParseStartDateTime()
	{
		if (DateTime.TryParse(PlayOffRewardTime, out var result))
		{
			PlayOffRewardDateTime = result;
		}
		if (DateTime.TryParse(PlayOff256StartTime, out result))
		{
			PlayOff256StartDateTime = result;
		}
		if (DateTime.TryParse(PlayOff128StartTime, out result))
		{
			PlayOff128StartDateTime = result;
		}
		if (DateTime.TryParse(PlayOff64StartTime, out result))
		{
			PlayOff64StartDateTime = result;
		}
		if (DateTime.TryParse(PlayOff32StartTime, out result))
		{
			PlayOff32StartDateTime = result;
		}
		if (DateTime.TryParse(PlayOff16StartTime, out result))
		{
			PlayOff16StartDateTime = result;
		}
		if (DateTime.TryParse(PlayOff8StartTime, out result))
		{
			PlayOff8StartDateTime = result;
		}
		if (DateTime.TryParse(PlayOff4StartTime, out result))
		{
			PlayOff4StartDateTime = result;
		}
		if (DateTime.TryParse(PlayOff2StartTime, out result))
		{
			PlayOff2StartDateTime = result;
		}
		PointRaceWeeks = ConfigPointRaceWeeks;
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaSeasonInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaSeasonInfo(ConfigDataPeakArenaSeasonInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		PlayOffSeasonNum_ = _1.PlayOffSeasonNum_;
		SeasonSkin_ = _1.SeasonSkin_;
		SkinUnlockItemId_ = _1.SkinUnlockItemId_;
		DailyAfkRange_ = _1.DailyAfkRange_;
		AfkTime_ = _1.AfkTime_;
		SSRNumber_ = _1.SSRNumber_;
		SRNumber_ = _1.SRNumber_;
		MercenaryDrop_ = _1.MercenaryDrop_;
		MaxTeamMember_ = _1.MaxTeamMember_;
		MaxBackupTeamMember_ = _1.MaxBackupTeamMember_;
		MaxMercenary_ = _1.MaxMercenary_;
		MultipleMatchIsOpen_ = _1.MultipleMatchIsOpen_;
		MultipleNeedGrade_ = _1.MultipleNeedGrade_;
		OldWorldModeIsOpen_ = _1.OldWorldModeIsOpen_;
		PlusModeIsOpen_ = _1.PlusModeIsOpen_;
		PlusMaxTeamMember_ = _1.PlusMaxTeamMember_;
		PointRaceWeeks_ = _1.PointRaceWeeks_;
		SeasonStartTime_ = _1.SeasonStartTime_;
		SeasonFinishTime_ = _1.SeasonFinishTime_;
		IsInherit_ = _1.IsInherit_;
		MatchStartTime_ = _1.MatchStartTime_;
		MatchFinishTime_ = _1.MatchFinishTime_;
		OldWorldNeedGrade_ = _1.OldWorldNeedGrade_;
		PlusNeedGrade_ = _1.PlusNeedGrade_;
		PlayOffRewardTime_ = _1.PlayOffRewardTime_;
		PlayOff256StartTime_ = _1.PlayOff256StartTime_;
		PlayOff128StartTime_ = _1.PlayOff128StartTime_;
		PlayOff64StartTime_ = _1.PlayOff64StartTime_;
		PlayOff32StartTime_ = _1.PlayOff32StartTime_;
		PlayOff16StartTime_ = _1.PlayOff16StartTime_;
		PlayOff8StartTime_ = _1.PlayOff8StartTime_;
		PlayOff4StartTime_ = _1.PlayOff4StartTime_;
		PlayOff2StartTime_ = _1.PlayOff2StartTime_;
		PlayOff256BattlesNumber_ = _1.PlayOff256BattlesNumber_;
		PlayOff128BattlesNumber_ = _1.PlayOff128BattlesNumber_;
		PlayOff64BattlesNumber_ = _1.PlayOff64BattlesNumber_;
		PlayOff32BattlesNumber_ = _1.PlayOff32BattlesNumber_;
		PlayOff16BattlesNumber_ = _1.PlayOff16BattlesNumber_;
		PlayOff8BattlesNumber_ = _1.PlayOff8BattlesNumber_;
		PlayOff4BattlesNumber_ = _1.PlayOff4BattlesNumber_;
		PlayOff2BattlesNumber_ = _1.PlayOff2BattlesNumber_;
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaSeasonInfo Clone()
	{
		return new ConfigDataPeakArenaSeasonInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataPeakArenaSeasonInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPeakArenaSeasonInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (PlayOffSeasonNum != _1.PlayOffSeasonNum)
		{
			return false;
		}
		if (SeasonSkin != _1.SeasonSkin)
		{
			return false;
		}
		if (SkinUnlockItemId != _1.SkinUnlockItemId)
		{
			return false;
		}
		if (DailyAfkRange != _1.DailyAfkRange)
		{
			return false;
		}
		if (AfkTime != _1.AfkTime)
		{
			return false;
		}
		if (SSRNumber != _1.SSRNumber)
		{
			return false;
		}
		if (SRNumber != _1.SRNumber)
		{
			return false;
		}
		if (MercenaryDrop != _1.MercenaryDrop)
		{
			return false;
		}
		if (MaxTeamMember != _1.MaxTeamMember)
		{
			return false;
		}
		if (MaxBackupTeamMember != _1.MaxBackupTeamMember)
		{
			return false;
		}
		if (MaxMercenary != _1.MaxMercenary)
		{
			return false;
		}
		if (MultipleMatchIsOpen != _1.MultipleMatchIsOpen)
		{
			return false;
		}
		if (MultipleNeedGrade != _1.MultipleNeedGrade)
		{
			return false;
		}
		if (OldWorldModeIsOpen != _1.OldWorldModeIsOpen)
		{
			return false;
		}
		if (PlusModeIsOpen != _1.PlusModeIsOpen)
		{
			return false;
		}
		if (PlusMaxTeamMember != _1.PlusMaxTeamMember)
		{
			return false;
		}
		if (PointRaceWeeks != _1.PointRaceWeeks)
		{
			return false;
		}
		if (SeasonStartTime != _1.SeasonStartTime)
		{
			return false;
		}
		if (SeasonFinishTime != _1.SeasonFinishTime)
		{
			return false;
		}
		if (IsInherit != _1.IsInherit)
		{
			return false;
		}
		if (MatchStartTime != _1.MatchStartTime)
		{
			return false;
		}
		if (MatchFinishTime != _1.MatchFinishTime)
		{
			return false;
		}
		if (OldWorldNeedGrade != _1.OldWorldNeedGrade)
		{
			return false;
		}
		if (PlusNeedGrade != _1.PlusNeedGrade)
		{
			return false;
		}
		if (PlayOffRewardTime != _1.PlayOffRewardTime)
		{
			return false;
		}
		if (PlayOff256StartTime != _1.PlayOff256StartTime)
		{
			return false;
		}
		if (PlayOff128StartTime != _1.PlayOff128StartTime)
		{
			return false;
		}
		if (PlayOff64StartTime != _1.PlayOff64StartTime)
		{
			return false;
		}
		if (PlayOff32StartTime != _1.PlayOff32StartTime)
		{
			return false;
		}
		if (PlayOff16StartTime != _1.PlayOff16StartTime)
		{
			return false;
		}
		if (PlayOff8StartTime != _1.PlayOff8StartTime)
		{
			return false;
		}
		if (PlayOff4StartTime != _1.PlayOff4StartTime)
		{
			return false;
		}
		if (PlayOff2StartTime != _1.PlayOff2StartTime)
		{
			return false;
		}
		if (PlayOff256BattlesNumber != _1.PlayOff256BattlesNumber)
		{
			return false;
		}
		if (PlayOff128BattlesNumber != _1.PlayOff128BattlesNumber)
		{
			return false;
		}
		if (PlayOff64BattlesNumber != _1.PlayOff64BattlesNumber)
		{
			return false;
		}
		if (PlayOff32BattlesNumber != _1.PlayOff32BattlesNumber)
		{
			return false;
		}
		if (PlayOff16BattlesNumber != _1.PlayOff16BattlesNumber)
		{
			return false;
		}
		if (PlayOff8BattlesNumber != _1.PlayOff8BattlesNumber)
		{
			return false;
		}
		if (PlayOff4BattlesNumber != _1.PlayOff4BattlesNumber)
		{
			return false;
		}
		if (PlayOff2BattlesNumber != _1.PlayOff2BattlesNumber)
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (PlayOffSeasonNum != 0)
		{
			num ^= PlayOffSeasonNum.GetHashCode();
		}
		if (SeasonSkin != 0)
		{
			num ^= SeasonSkin.GetHashCode();
		}
		if (SkinUnlockItemId != 0)
		{
			num ^= SkinUnlockItemId.GetHashCode();
		}
		if (DailyAfkRange != 0)
		{
			num ^= DailyAfkRange.GetHashCode();
		}
		if (AfkTime != 0)
		{
			num ^= AfkTime.GetHashCode();
		}
		if (SSRNumber != 0)
		{
			num ^= SSRNumber.GetHashCode();
		}
		if (SRNumber != 0)
		{
			num ^= SRNumber.GetHashCode();
		}
		if (MercenaryDrop != 0)
		{
			num ^= MercenaryDrop.GetHashCode();
		}
		if (MaxTeamMember != 0)
		{
			num ^= MaxTeamMember.GetHashCode();
		}
		if (MaxBackupTeamMember != 0)
		{
			num ^= MaxBackupTeamMember.GetHashCode();
		}
		if (MaxMercenary != 0)
		{
			num ^= MaxMercenary.GetHashCode();
		}
		if (MultipleMatchIsOpen)
		{
			num ^= MultipleMatchIsOpen.GetHashCode();
		}
		if (MultipleNeedGrade != 0)
		{
			num ^= MultipleNeedGrade.GetHashCode();
		}
		if (OldWorldModeIsOpen)
		{
			num ^= OldWorldModeIsOpen.GetHashCode();
		}
		if (PlusModeIsOpen)
		{
			num ^= PlusModeIsOpen.GetHashCode();
		}
		if (PlusMaxTeamMember != 0)
		{
			num ^= PlusMaxTeamMember.GetHashCode();
		}
		if (PointRaceWeeks != 0)
		{
			num ^= PointRaceWeeks.GetHashCode();
		}
		if (SeasonStartTime.Length != 0)
		{
			num ^= SeasonStartTime.GetHashCode();
		}
		if (SeasonFinishTime.Length != 0)
		{
			num ^= SeasonFinishTime.GetHashCode();
		}
		if (IsInherit)
		{
			num ^= IsInherit.GetHashCode();
		}
		if (MatchStartTime.Length != 0)
		{
			num ^= MatchStartTime.GetHashCode();
		}
		if (MatchFinishTime.Length != 0)
		{
			num ^= MatchFinishTime.GetHashCode();
		}
		if (OldWorldNeedGrade != 0)
		{
			num ^= OldWorldNeedGrade.GetHashCode();
		}
		if (PlusNeedGrade != 0)
		{
			num ^= PlusNeedGrade.GetHashCode();
		}
		if (PlayOffRewardTime.Length != 0)
		{
			num ^= PlayOffRewardTime.GetHashCode();
		}
		if (PlayOff256StartTime.Length != 0)
		{
			num ^= PlayOff256StartTime.GetHashCode();
		}
		if (PlayOff128StartTime.Length != 0)
		{
			num ^= PlayOff128StartTime.GetHashCode();
		}
		if (PlayOff64StartTime.Length != 0)
		{
			num ^= PlayOff64StartTime.GetHashCode();
		}
		if (PlayOff32StartTime.Length != 0)
		{
			num ^= PlayOff32StartTime.GetHashCode();
		}
		if (PlayOff16StartTime.Length != 0)
		{
			num ^= PlayOff16StartTime.GetHashCode();
		}
		if (PlayOff8StartTime.Length != 0)
		{
			num ^= PlayOff8StartTime.GetHashCode();
		}
		if (PlayOff4StartTime.Length != 0)
		{
			num ^= PlayOff4StartTime.GetHashCode();
		}
		if (PlayOff2StartTime.Length != 0)
		{
			num ^= PlayOff2StartTime.GetHashCode();
		}
		if (PlayOff256BattlesNumber != 0)
		{
			num ^= PlayOff256BattlesNumber.GetHashCode();
		}
		if (PlayOff128BattlesNumber != 0)
		{
			num ^= PlayOff128BattlesNumber.GetHashCode();
		}
		if (PlayOff64BattlesNumber != 0)
		{
			num ^= PlayOff64BattlesNumber.GetHashCode();
		}
		if (PlayOff32BattlesNumber != 0)
		{
			num ^= PlayOff32BattlesNumber.GetHashCode();
		}
		if (PlayOff16BattlesNumber != 0)
		{
			num ^= PlayOff16BattlesNumber.GetHashCode();
		}
		if (PlayOff8BattlesNumber != 0)
		{
			num ^= PlayOff8BattlesNumber.GetHashCode();
		}
		if (PlayOff4BattlesNumber != 0)
		{
			num ^= PlayOff4BattlesNumber.GetHashCode();
		}
		if (PlayOff2BattlesNumber != 0)
		{
			num ^= PlayOff2BattlesNumber.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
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
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (PlayOffSeasonNum != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(PlayOffSeasonNum);
		}
		if (SeasonSkin != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(SeasonSkin);
		}
		if (SkinUnlockItemId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(SkinUnlockItemId);
		}
		if (DailyAfkRange != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(DailyAfkRange);
		}
		if (AfkTime != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(AfkTime);
		}
		if (SSRNumber != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(SSRNumber);
		}
		if (SRNumber != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(SRNumber);
		}
		if (MercenaryDrop != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(MercenaryDrop);
		}
		if (MaxTeamMember != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(MaxTeamMember);
		}
		if (MaxBackupTeamMember != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(MaxBackupTeamMember);
		}
		if (MaxMercenary != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(MaxMercenary);
		}
		if (MultipleMatchIsOpen)
		{
			_1.WriteRawTag(112);
			_1.WriteBool(MultipleMatchIsOpen);
		}
		if (MultipleNeedGrade != 0)
		{
			_1.WriteRawTag(120);
			_1.WriteInt32(MultipleNeedGrade);
		}
		if (OldWorldModeIsOpen)
		{
			_1.WriteRawTag(128, 1);
			_1.WriteBool(OldWorldModeIsOpen);
		}
		if (PlusModeIsOpen)
		{
			_1.WriteRawTag(136, 1);
			_1.WriteBool(PlusModeIsOpen);
		}
		if (PlusMaxTeamMember != 0)
		{
			_1.WriteRawTag(144, 1);
			_1.WriteInt32(PlusMaxTeamMember);
		}
		if (PointRaceWeeks != 0)
		{
			_1.WriteRawTag(152, 1);
			_1.WriteInt32(PointRaceWeeks);
		}
		if (SeasonStartTime.Length != 0)
		{
			_1.WriteRawTag(162, 1);
			_1.WriteString(SeasonStartTime);
		}
		if (SeasonFinishTime.Length != 0)
		{
			_1.WriteRawTag(170, 1);
			_1.WriteString(SeasonFinishTime);
		}
		if (IsInherit)
		{
			_1.WriteRawTag(176, 1);
			_1.WriteBool(IsInherit);
		}
		if (MatchStartTime.Length != 0)
		{
			_1.WriteRawTag(186, 1);
			_1.WriteString(MatchStartTime);
		}
		if (MatchFinishTime.Length != 0)
		{
			_1.WriteRawTag(194, 1);
			_1.WriteString(MatchFinishTime);
		}
		if (OldWorldNeedGrade != 0)
		{
			_1.WriteRawTag(200, 1);
			_1.WriteInt32(OldWorldNeedGrade);
		}
		if (PlusNeedGrade != 0)
		{
			_1.WriteRawTag(208, 1);
			_1.WriteInt32(PlusNeedGrade);
		}
		if (PlayOffRewardTime.Length != 0)
		{
			_1.WriteRawTag(218, 1);
			_1.WriteString(PlayOffRewardTime);
		}
		if (PlayOff256StartTime.Length != 0)
		{
			_1.WriteRawTag(226, 1);
			_1.WriteString(PlayOff256StartTime);
		}
		if (PlayOff128StartTime.Length != 0)
		{
			_1.WriteRawTag(234, 1);
			_1.WriteString(PlayOff128StartTime);
		}
		if (PlayOff64StartTime.Length != 0)
		{
			_1.WriteRawTag(242, 1);
			_1.WriteString(PlayOff64StartTime);
		}
		if (PlayOff32StartTime.Length != 0)
		{
			_1.WriteRawTag(250, 1);
			_1.WriteString(PlayOff32StartTime);
		}
		if (PlayOff16StartTime.Length != 0)
		{
			_1.WriteRawTag(130, 2);
			_1.WriteString(PlayOff16StartTime);
		}
		if (PlayOff8StartTime.Length != 0)
		{
			_1.WriteRawTag(138, 2);
			_1.WriteString(PlayOff8StartTime);
		}
		if (PlayOff4StartTime.Length != 0)
		{
			_1.WriteRawTag(146, 2);
			_1.WriteString(PlayOff4StartTime);
		}
		if (PlayOff2StartTime.Length != 0)
		{
			_1.WriteRawTag(154, 2);
			_1.WriteString(PlayOff2StartTime);
		}
		if (PlayOff256BattlesNumber != 0)
		{
			_1.WriteRawTag(160, 2);
			_1.WriteInt32(PlayOff256BattlesNumber);
		}
		if (PlayOff128BattlesNumber != 0)
		{
			_1.WriteRawTag(168, 2);
			_1.WriteInt32(PlayOff128BattlesNumber);
		}
		if (PlayOff64BattlesNumber != 0)
		{
			_1.WriteRawTag(176, 2);
			_1.WriteInt32(PlayOff64BattlesNumber);
		}
		if (PlayOff32BattlesNumber != 0)
		{
			_1.WriteRawTag(184, 2);
			_1.WriteInt32(PlayOff32BattlesNumber);
		}
		if (PlayOff16BattlesNumber != 0)
		{
			_1.WriteRawTag(192, 2);
			_1.WriteInt32(PlayOff16BattlesNumber);
		}
		if (PlayOff8BattlesNumber != 0)
		{
			_1.WriteRawTag(200, 2);
			_1.WriteInt32(PlayOff8BattlesNumber);
		}
		if (PlayOff4BattlesNumber != 0)
		{
			_1.WriteRawTag(208, 2);
			_1.WriteInt32(PlayOff4BattlesNumber);
		}
		if (PlayOff2BattlesNumber != 0)
		{
			_1.WriteRawTag(216, 2);
			_1.WriteInt32(PlayOff2BattlesNumber);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(226, 2);
			_1.WriteString(DescStrKey);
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
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (PlayOffSeasonNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayOffSeasonNum);
		}
		if (SeasonSkin != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SeasonSkin);
		}
		if (SkinUnlockItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkinUnlockItemId);
		}
		if (DailyAfkRange != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DailyAfkRange);
		}
		if (AfkTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AfkTime);
		}
		if (SSRNumber != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SSRNumber);
		}
		if (SRNumber != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SRNumber);
		}
		if (MercenaryDrop != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MercenaryDrop);
		}
		if (MaxTeamMember != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxTeamMember);
		}
		if (MaxBackupTeamMember != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxBackupTeamMember);
		}
		if (MaxMercenary != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxMercenary);
		}
		if (MultipleMatchIsOpen)
		{
			num += 2;
		}
		if (MultipleNeedGrade != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MultipleNeedGrade);
		}
		if (OldWorldModeIsOpen)
		{
			num += 3;
		}
		if (PlusModeIsOpen)
		{
			num += 3;
		}
		if (PlusMaxTeamMember != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PlusMaxTeamMember);
		}
		if (PointRaceWeeks != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PointRaceWeeks);
		}
		if (SeasonStartTime.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(SeasonStartTime);
		}
		if (SeasonFinishTime.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(SeasonFinishTime);
		}
		if (IsInherit)
		{
			num += 3;
		}
		if (MatchStartTime.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(MatchStartTime);
		}
		if (MatchFinishTime.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(MatchFinishTime);
		}
		if (OldWorldNeedGrade != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(OldWorldNeedGrade);
		}
		if (PlusNeedGrade != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PlusNeedGrade);
		}
		if (PlayOffRewardTime.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(PlayOffRewardTime);
		}
		if (PlayOff256StartTime.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(PlayOff256StartTime);
		}
		if (PlayOff128StartTime.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(PlayOff128StartTime);
		}
		if (PlayOff64StartTime.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(PlayOff64StartTime);
		}
		if (PlayOff32StartTime.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(PlayOff32StartTime);
		}
		if (PlayOff16StartTime.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(PlayOff16StartTime);
		}
		if (PlayOff8StartTime.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(PlayOff8StartTime);
		}
		if (PlayOff4StartTime.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(PlayOff4StartTime);
		}
		if (PlayOff2StartTime.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(PlayOff2StartTime);
		}
		if (PlayOff256BattlesNumber != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PlayOff256BattlesNumber);
		}
		if (PlayOff128BattlesNumber != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PlayOff128BattlesNumber);
		}
		if (PlayOff64BattlesNumber != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PlayOff64BattlesNumber);
		}
		if (PlayOff32BattlesNumber != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PlayOff32BattlesNumber);
		}
		if (PlayOff16BattlesNumber != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PlayOff16BattlesNumber);
		}
		if (PlayOff8BattlesNumber != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PlayOff8BattlesNumber);
		}
		if (PlayOff4BattlesNumber != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PlayOff4BattlesNumber);
		}
		if (PlayOff2BattlesNumber != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PlayOff2BattlesNumber);
		}
		if (DescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataPeakArenaSeasonInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.PlayOffSeasonNum != 0)
			{
				PlayOffSeasonNum = _1.PlayOffSeasonNum;
			}
			if (_1.SeasonSkin != 0)
			{
				SeasonSkin = _1.SeasonSkin;
			}
			if (_1.SkinUnlockItemId != 0)
			{
				SkinUnlockItemId = _1.SkinUnlockItemId;
			}
			if (_1.DailyAfkRange != 0)
			{
				DailyAfkRange = _1.DailyAfkRange;
			}
			if (_1.AfkTime != 0)
			{
				AfkTime = _1.AfkTime;
			}
			if (_1.SSRNumber != 0)
			{
				SSRNumber = _1.SSRNumber;
			}
			if (_1.SRNumber != 0)
			{
				SRNumber = _1.SRNumber;
			}
			if (_1.MercenaryDrop != 0)
			{
				MercenaryDrop = _1.MercenaryDrop;
			}
			if (_1.MaxTeamMember != 0)
			{
				MaxTeamMember = _1.MaxTeamMember;
			}
			if (_1.MaxBackupTeamMember != 0)
			{
				MaxBackupTeamMember = _1.MaxBackupTeamMember;
			}
			if (_1.MaxMercenary != 0)
			{
				MaxMercenary = _1.MaxMercenary;
			}
			if (_1.MultipleMatchIsOpen)
			{
				MultipleMatchIsOpen = _1.MultipleMatchIsOpen;
			}
			if (_1.MultipleNeedGrade != 0)
			{
				MultipleNeedGrade = _1.MultipleNeedGrade;
			}
			if (_1.OldWorldModeIsOpen)
			{
				OldWorldModeIsOpen = _1.OldWorldModeIsOpen;
			}
			if (_1.PlusModeIsOpen)
			{
				PlusModeIsOpen = _1.PlusModeIsOpen;
			}
			if (_1.PlusMaxTeamMember != 0)
			{
				PlusMaxTeamMember = _1.PlusMaxTeamMember;
			}
			if (_1.PointRaceWeeks != 0)
			{
				PointRaceWeeks = _1.PointRaceWeeks;
			}
			if (_1.SeasonStartTime.Length != 0)
			{
				SeasonStartTime = _1.SeasonStartTime;
			}
			if (_1.SeasonFinishTime.Length != 0)
			{
				SeasonFinishTime = _1.SeasonFinishTime;
			}
			if (_1.IsInherit)
			{
				IsInherit = _1.IsInherit;
			}
			if (_1.MatchStartTime.Length != 0)
			{
				MatchStartTime = _1.MatchStartTime;
			}
			if (_1.MatchFinishTime.Length != 0)
			{
				MatchFinishTime = _1.MatchFinishTime;
			}
			if (_1.OldWorldNeedGrade != 0)
			{
				OldWorldNeedGrade = _1.OldWorldNeedGrade;
			}
			if (_1.PlusNeedGrade != 0)
			{
				PlusNeedGrade = _1.PlusNeedGrade;
			}
			if (_1.PlayOffRewardTime.Length != 0)
			{
				PlayOffRewardTime = _1.PlayOffRewardTime;
			}
			if (_1.PlayOff256StartTime.Length != 0)
			{
				PlayOff256StartTime = _1.PlayOff256StartTime;
			}
			if (_1.PlayOff128StartTime.Length != 0)
			{
				PlayOff128StartTime = _1.PlayOff128StartTime;
			}
			if (_1.PlayOff64StartTime.Length != 0)
			{
				PlayOff64StartTime = _1.PlayOff64StartTime;
			}
			if (_1.PlayOff32StartTime.Length != 0)
			{
				PlayOff32StartTime = _1.PlayOff32StartTime;
			}
			if (_1.PlayOff16StartTime.Length != 0)
			{
				PlayOff16StartTime = _1.PlayOff16StartTime;
			}
			if (_1.PlayOff8StartTime.Length != 0)
			{
				PlayOff8StartTime = _1.PlayOff8StartTime;
			}
			if (_1.PlayOff4StartTime.Length != 0)
			{
				PlayOff4StartTime = _1.PlayOff4StartTime;
			}
			if (_1.PlayOff2StartTime.Length != 0)
			{
				PlayOff2StartTime = _1.PlayOff2StartTime;
			}
			if (_1.PlayOff256BattlesNumber != 0)
			{
				PlayOff256BattlesNumber = _1.PlayOff256BattlesNumber;
			}
			if (_1.PlayOff128BattlesNumber != 0)
			{
				PlayOff128BattlesNumber = _1.PlayOff128BattlesNumber;
			}
			if (_1.PlayOff64BattlesNumber != 0)
			{
				PlayOff64BattlesNumber = _1.PlayOff64BattlesNumber;
			}
			if (_1.PlayOff32BattlesNumber != 0)
			{
				PlayOff32BattlesNumber = _1.PlayOff32BattlesNumber;
			}
			if (_1.PlayOff16BattlesNumber != 0)
			{
				PlayOff16BattlesNumber = _1.PlayOff16BattlesNumber;
			}
			if (_1.PlayOff8BattlesNumber != 0)
			{
				PlayOff8BattlesNumber = _1.PlayOff8BattlesNumber;
			}
			if (_1.PlayOff4BattlesNumber != 0)
			{
				PlayOff4BattlesNumber = _1.PlayOff4BattlesNumber;
			}
			if (_1.PlayOff2BattlesNumber != 0)
			{
				PlayOff2BattlesNumber = _1.PlayOff2BattlesNumber;
			}
			if (_1.DescStrKey.Length != 0)
			{
				DescStrKey = _1.DescStrKey;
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 24u:
				PlayOffSeasonNum = _1.ReadInt32();
				break;
			case 32u:
				SeasonSkin = _1.ReadInt32();
				break;
			case 40u:
				SkinUnlockItemId = _1.ReadInt32();
				break;
			case 48u:
				DailyAfkRange = _1.ReadInt32();
				break;
			case 56u:
				AfkTime = _1.ReadInt32();
				break;
			case 64u:
				SSRNumber = _1.ReadInt32();
				break;
			case 72u:
				SRNumber = _1.ReadInt32();
				break;
			case 80u:
				MercenaryDrop = _1.ReadInt32();
				break;
			case 88u:
				MaxTeamMember = _1.ReadInt32();
				break;
			case 96u:
				MaxBackupTeamMember = _1.ReadInt32();
				break;
			case 104u:
				MaxMercenary = _1.ReadInt32();
				break;
			case 112u:
				MultipleMatchIsOpen = _1.ReadBool();
				break;
			case 120u:
				MultipleNeedGrade = _1.ReadInt32();
				break;
			case 128u:
				OldWorldModeIsOpen = _1.ReadBool();
				break;
			case 136u:
				PlusModeIsOpen = _1.ReadBool();
				break;
			case 144u:
				PlusMaxTeamMember = _1.ReadInt32();
				break;
			case 152u:
				PointRaceWeeks = _1.ReadInt32();
				break;
			case 162u:
				SeasonStartTime = string.Intern(_1.ReadString());
				break;
			case 170u:
				SeasonFinishTime = string.Intern(_1.ReadString());
				break;
			case 176u:
				IsInherit = _1.ReadBool();
				break;
			case 186u:
				MatchStartTime = string.Intern(_1.ReadString());
				break;
			case 194u:
				MatchFinishTime = string.Intern(_1.ReadString());
				break;
			case 200u:
				OldWorldNeedGrade = _1.ReadInt32();
				break;
			case 208u:
				PlusNeedGrade = _1.ReadInt32();
				break;
			case 218u:
				PlayOffRewardTime = string.Intern(_1.ReadString());
				break;
			case 226u:
				PlayOff256StartTime = string.Intern(_1.ReadString());
				break;
			case 234u:
				PlayOff128StartTime = string.Intern(_1.ReadString());
				break;
			case 242u:
				PlayOff64StartTime = string.Intern(_1.ReadString());
				break;
			case 250u:
				PlayOff32StartTime = string.Intern(_1.ReadString());
				break;
			case 258u:
				PlayOff16StartTime = string.Intern(_1.ReadString());
				break;
			case 266u:
				PlayOff8StartTime = string.Intern(_1.ReadString());
				break;
			case 274u:
				PlayOff4StartTime = string.Intern(_1.ReadString());
				break;
			case 282u:
				PlayOff2StartTime = string.Intern(_1.ReadString());
				break;
			case 288u:
				PlayOff256BattlesNumber = _1.ReadInt32();
				break;
			case 296u:
				PlayOff128BattlesNumber = _1.ReadInt32();
				break;
			case 304u:
				PlayOff64BattlesNumber = _1.ReadInt32();
				break;
			case 312u:
				PlayOff32BattlesNumber = _1.ReadInt32();
				break;
			case 320u:
				PlayOff16BattlesNumber = _1.ReadInt32();
				break;
			case 328u:
				PlayOff8BattlesNumber = _1.ReadInt32();
				break;
			case 336u:
				PlayOff4BattlesNumber = _1.ReadInt32();
				break;
			case 344u:
				PlayOff2BattlesNumber = _1.ReadInt32();
				break;
			case 354u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
