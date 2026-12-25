using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSouShenPVPConstInfo : IMessage<ConfigDataSouShenPVPConstInfo>, IMessage, IEquatable<ConfigDataSouShenPVPConstInfo>, IDeepCloneable<ConfigDataSouShenPVPConstInfo>
{
	private static readonly MessageParser<ConfigDataSouShenPVPConstInfo> _parser = new MessageParser<ConfigDataSouShenPVPConstInfo>(() => new ConfigDataSouShenPVPConstInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int PVPStartDateFieldNumber = 3;

	private string PVPStartDate_ = "";

	public const int PVPEndDateFieldNumber = 4;

	private string PVPEndDate_ = "";

	public const int MatchTimesFieldNumber = 5;

	private static readonly FieldCodec<MatchTimeInfo> _repeated_MatchTimes_codec = FieldCodec.ForMessage(42u, MatchTimeInfo.Parser);

	private RepeatedField<MatchTimeInfo> MatchTimes_ = CommonFields.DefaultMatchTimeInfos;

	public const int battleSceneIdsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_battleSceneIds_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> battleSceneIds_ = CommonFields.DefaultInts;

	public const int AlterEffectBeginTimeFieldNumber = 7;

	private string AlterEffectBeginTime_ = "";

	public const int alterEffectGroupIdFieldNumber = 8;

	private int alterEffectGroupId_;

	public const int matchStepSecondFieldNumber = 9;

	private int matchStepSecond_;

	public const int matchWaitMaxFieldNumber = 10;

	private int matchWaitMax_;

	public const int WeekFirstWinDateFieldNumber = 11;

	private string WeekFirstWinDate_ = "";

	public const int weekFirstWinRewardFieldNumber = 12;

	private int weekFirstWinReward_;

	public const int weekFirstWinMailIdFieldNumber = 13;

	private int weekFirstWinMailId_;

	public const int reportSaveMaxFieldNumber = 14;

	private int reportSaveMax_;

	public const int LoadingTimeoutFieldNumber = 15;

	private int LoadingTimeout_;

	public const int FormationTimeoutFieldNumber = 16;

	private int FormationTimeout_;

	public const int TeamInputTimeoutFieldNumber = 17;

	private int TeamInputTimeout_;

	public const int TeamInputFireTimeoutFieldNumber = 18;

	private int TeamInputFireTimeout_;

	public const int AutoActionTimeFieldNumber = 19;

	private int AutoActionTime_;

	public const int MaxOfflineTimeoutFieldNumber = 20;

	private int MaxOfflineTimeout_;

	public const int DescriptionStrKeyFieldNumber = 21;

	private string DescriptionStrKey_ = "";

	public const int MatchDescStrKeyFieldNumber = 22;

	private string MatchDescStrKey_ = "";

	public DateTime PVPStart { get; set; }

	public DateTime PVPEnd { get; set; }

	public DayOfWeek WeekRewardDay { get; set; }

	public int WeekRewardHour { get; set; }

	public DateTime AlterEffectInitTime { get; set; }

	public static ConfigDataSouShenPVPConstInfo ConstValue { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSouShenPVPConstInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSouShenPVPConstInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string PVPStartDate
	{
		get
		{
			return PVPStartDate_;
		}
		set
		{
			PVPStartDate_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string PVPEndDate
	{
		get
		{
			return PVPEndDate_;
		}
		set
		{
			PVPEndDate_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<MatchTimeInfo> MatchTimes => MatchTimes_;

	[DebuggerNonUserCode]
	public RepeatedField<int> battleSceneIds => battleSceneIds_;

	[DebuggerNonUserCode]
	public string AlterEffectBeginTime
	{
		get
		{
			return AlterEffectBeginTime_;
		}
		set
		{
			AlterEffectBeginTime_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int alterEffectGroupId
	{
		get
		{
			return alterEffectGroupId_;
		}
		set
		{
			alterEffectGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int matchStepSecond
	{
		get
		{
			return matchStepSecond_;
		}
		set
		{
			matchStepSecond_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int matchWaitMax
	{
		get
		{
			return matchWaitMax_;
		}
		set
		{
			matchWaitMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string WeekFirstWinDate
	{
		get
		{
			return WeekFirstWinDate_;
		}
		set
		{
			WeekFirstWinDate_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int weekFirstWinReward
	{
		get
		{
			return weekFirstWinReward_;
		}
		set
		{
			weekFirstWinReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int weekFirstWinMailId
	{
		get
		{
			return weekFirstWinMailId_;
		}
		set
		{
			weekFirstWinMailId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int reportSaveMax
	{
		get
		{
			return reportSaveMax_;
		}
		set
		{
			reportSaveMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LoadingTimeout
	{
		get
		{
			return LoadingTimeout_;
		}
		set
		{
			LoadingTimeout_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FormationTimeout
	{
		get
		{
			return FormationTimeout_;
		}
		set
		{
			FormationTimeout_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TeamInputTimeout
	{
		get
		{
			return TeamInputTimeout_;
		}
		set
		{
			TeamInputTimeout_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TeamInputFireTimeout
	{
		get
		{
			return TeamInputFireTimeout_;
		}
		set
		{
			TeamInputFireTimeout_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AutoActionTime
	{
		get
		{
			return AutoActionTime_;
		}
		set
		{
			AutoActionTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaxOfflineTimeout
	{
		get
		{
			return MaxOfflineTimeout_;
		}
		set
		{
			MaxOfflineTimeout_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string DescriptionStrKey
	{
		get
		{
			return DescriptionStrKey_;
		}
		set
		{
			DescriptionStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Description => ConfigDataUtils._0024Shb(DescriptionStrKey);

	[DebuggerNonUserCode]
	public string MatchDescStrKey
	{
		get
		{
			return MatchDescStrKey_;
		}
		set
		{
			MatchDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string MatchDesc => ConfigDataUtils._0024Shb(MatchDescStrKey);

	public bool IsMatchmakingOpen(DateTime p1)
	{
		if (p1 < PVPStart || p1 > PVPEnd)
		{
			return false;
		}
		if (MatchTimes.Count == 0)
		{
			return false;
		}
		foreach (MatchTimeInfo matchTime in MatchTimes)
		{
			if (MatchOnePeriod(matchTime, p1))
			{
				return true;
			}
		}
		return false;
	}

	private bool MatchOnePeriod(MatchTimeInfo p1, DateTime p2)
	{
		if (p1 == null)
		{
			return false;
		}
		int num = (int)p2.DayOfWeek;
		if (num == 0)
		{
			num = 7;
		}
		if (num >= p1.BeginWeekDay && num <= p1.EndWeekDay)
		{
			DateTime dateTime = BuildDateTime(p2, p1.BeginWeekDay, p1.BeginTime);
			DateTime dateTime2 = BuildDateTime(p2, p1.EndWeekDay, p1.EndTime);
			if (p2 >= dateTime && p2 <= dateTime2)
			{
				return true;
			}
		}
		return false;
	}

	private DateTime BuildDateTime(DateTime p1, int p2, int p3)
	{
		int num = p3 / 100;
		int minute = p3 - num * 100;
		int num2 = (int)p1.DayOfWeek;
		if (num2 == 0)
		{
			num2 = 7;
		}
		int num3 = p2 - num2;
		DateTime dateTime = p1.AddDays(num3);
		return new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, num, minute, 0);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenPVPConstInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenPVPConstInfo(ConfigDataSouShenPVPConstInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		PVPStartDate_ = p1.PVPStartDate_;
		PVPEndDate_ = p1.PVPEndDate_;
		MatchTimes_ = p1.MatchTimes_.Clone();
		battleSceneIds_ = p1.battleSceneIds_.Clone();
		AlterEffectBeginTime_ = p1.AlterEffectBeginTime_;
		alterEffectGroupId_ = p1.alterEffectGroupId_;
		matchStepSecond_ = p1.matchStepSecond_;
		matchWaitMax_ = p1.matchWaitMax_;
		WeekFirstWinDate_ = p1.WeekFirstWinDate_;
		weekFirstWinReward_ = p1.weekFirstWinReward_;
		weekFirstWinMailId_ = p1.weekFirstWinMailId_;
		reportSaveMax_ = p1.reportSaveMax_;
		LoadingTimeout_ = p1.LoadingTimeout_;
		FormationTimeout_ = p1.FormationTimeout_;
		TeamInputTimeout_ = p1.TeamInputTimeout_;
		TeamInputFireTimeout_ = p1.TeamInputFireTimeout_;
		AutoActionTime_ = p1.AutoActionTime_;
		MaxOfflineTimeout_ = p1.MaxOfflineTimeout_;
		DescriptionStrKey_ = p1.DescriptionStrKey_;
		MatchDescStrKey_ = p1.MatchDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenPVPConstInfo Clone()
	{
		return new ConfigDataSouShenPVPConstInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSouShenPVPConstInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSouShenPVPConstInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (PVPStartDate != p1.PVPStartDate)
		{
			return false;
		}
		if (PVPEndDate != p1.PVPEndDate)
		{
			return false;
		}
		if (!MatchTimes_.Equals(p1.MatchTimes_))
		{
			return false;
		}
		if (!battleSceneIds_.Equals(p1.battleSceneIds_))
		{
			return false;
		}
		if (AlterEffectBeginTime != p1.AlterEffectBeginTime)
		{
			return false;
		}
		if (alterEffectGroupId != p1.alterEffectGroupId)
		{
			return false;
		}
		if (matchStepSecond != p1.matchStepSecond)
		{
			return false;
		}
		if (matchWaitMax != p1.matchWaitMax)
		{
			return false;
		}
		if (WeekFirstWinDate != p1.WeekFirstWinDate)
		{
			return false;
		}
		if (weekFirstWinReward != p1.weekFirstWinReward)
		{
			return false;
		}
		if (weekFirstWinMailId != p1.weekFirstWinMailId)
		{
			return false;
		}
		if (reportSaveMax != p1.reportSaveMax)
		{
			return false;
		}
		if (LoadingTimeout != p1.LoadingTimeout)
		{
			return false;
		}
		if (FormationTimeout != p1.FormationTimeout)
		{
			return false;
		}
		if (TeamInputTimeout != p1.TeamInputTimeout)
		{
			return false;
		}
		if (TeamInputFireTimeout != p1.TeamInputFireTimeout)
		{
			return false;
		}
		if (AutoActionTime != p1.AutoActionTime)
		{
			return false;
		}
		if (MaxOfflineTimeout != p1.MaxOfflineTimeout)
		{
			return false;
		}
		if (DescriptionStrKey != p1.DescriptionStrKey)
		{
			return false;
		}
		if (MatchDescStrKey != p1.MatchDescStrKey)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (PVPStartDate.Length != 0)
		{
			num ^= PVPStartDate.GetHashCode();
		}
		if (PVPEndDate.Length != 0)
		{
			num ^= PVPEndDate.GetHashCode();
		}
		num ^= MatchTimes_.GetHashCode();
		num ^= battleSceneIds_.GetHashCode();
		if (AlterEffectBeginTime.Length != 0)
		{
			num ^= AlterEffectBeginTime.GetHashCode();
		}
		if (alterEffectGroupId != 0)
		{
			num ^= alterEffectGroupId.GetHashCode();
		}
		if (matchStepSecond != 0)
		{
			num ^= matchStepSecond.GetHashCode();
		}
		if (matchWaitMax != 0)
		{
			num ^= matchWaitMax.GetHashCode();
		}
		if (WeekFirstWinDate.Length != 0)
		{
			num ^= WeekFirstWinDate.GetHashCode();
		}
		if (weekFirstWinReward != 0)
		{
			num ^= weekFirstWinReward.GetHashCode();
		}
		if (weekFirstWinMailId != 0)
		{
			num ^= weekFirstWinMailId.GetHashCode();
		}
		if (reportSaveMax != 0)
		{
			num ^= reportSaveMax.GetHashCode();
		}
		if (LoadingTimeout != 0)
		{
			num ^= LoadingTimeout.GetHashCode();
		}
		if (FormationTimeout != 0)
		{
			num ^= FormationTimeout.GetHashCode();
		}
		if (TeamInputTimeout != 0)
		{
			num ^= TeamInputTimeout.GetHashCode();
		}
		if (TeamInputFireTimeout != 0)
		{
			num ^= TeamInputFireTimeout.GetHashCode();
		}
		if (AutoActionTime != 0)
		{
			num ^= AutoActionTime.GetHashCode();
		}
		if (MaxOfflineTimeout != 0)
		{
			num ^= MaxOfflineTimeout.GetHashCode();
		}
		if (DescriptionStrKey.Length != 0)
		{
			num ^= DescriptionStrKey.GetHashCode();
		}
		if (MatchDescStrKey.Length != 0)
		{
			num ^= MatchDescStrKey.GetHashCode();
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
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (PVPStartDate.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(PVPStartDate);
		}
		if (PVPEndDate.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(PVPEndDate);
		}
		MatchTimes_.WriteTo(p1, _repeated_MatchTimes_codec);
		battleSceneIds_.WriteTo(p1, _repeated_battleSceneIds_codec);
		if (AlterEffectBeginTime.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(AlterEffectBeginTime);
		}
		if (alterEffectGroupId != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(alterEffectGroupId);
		}
		if (matchStepSecond != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(matchStepSecond);
		}
		if (matchWaitMax != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(matchWaitMax);
		}
		if (WeekFirstWinDate.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(WeekFirstWinDate);
		}
		if (weekFirstWinReward != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(weekFirstWinReward);
		}
		if (weekFirstWinMailId != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(weekFirstWinMailId);
		}
		if (reportSaveMax != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(reportSaveMax);
		}
		if (LoadingTimeout != 0)
		{
			p1.WriteRawTag(120);
			p1.WriteInt32(LoadingTimeout);
		}
		if (FormationTimeout != 0)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteInt32(FormationTimeout);
		}
		if (TeamInputTimeout != 0)
		{
			p1.WriteRawTag(136, 1);
			p1.WriteInt32(TeamInputTimeout);
		}
		if (TeamInputFireTimeout != 0)
		{
			p1.WriteRawTag(144, 1);
			p1.WriteInt32(TeamInputFireTimeout);
		}
		if (AutoActionTime != 0)
		{
			p1.WriteRawTag(152, 1);
			p1.WriteInt32(AutoActionTime);
		}
		if (MaxOfflineTimeout != 0)
		{
			p1.WriteRawTag(160, 1);
			p1.WriteInt32(MaxOfflineTimeout);
		}
		if (DescriptionStrKey.Length != 0)
		{
			p1.WriteRawTag(170, 1);
			p1.WriteString(DescriptionStrKey);
		}
		if (MatchDescStrKey.Length != 0)
		{
			p1.WriteRawTag(178, 1);
			p1.WriteString(MatchDescStrKey);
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
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (PVPStartDate.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PVPStartDate);
		}
		if (PVPEndDate.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PVPEndDate);
		}
		num += MatchTimes_.CalculateSize(_repeated_MatchTimes_codec);
		num += battleSceneIds_.CalculateSize(_repeated_battleSceneIds_codec);
		if (AlterEffectBeginTime.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AlterEffectBeginTime);
		}
		if (alterEffectGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(alterEffectGroupId);
		}
		if (matchStepSecond != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(matchStepSecond);
		}
		if (matchWaitMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(matchWaitMax);
		}
		if (WeekFirstWinDate.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(WeekFirstWinDate);
		}
		if (weekFirstWinReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(weekFirstWinReward);
		}
		if (weekFirstWinMailId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(weekFirstWinMailId);
		}
		if (reportSaveMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(reportSaveMax);
		}
		if (LoadingTimeout != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LoadingTimeout);
		}
		if (FormationTimeout != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(FormationTimeout);
		}
		if (TeamInputTimeout != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(TeamInputTimeout);
		}
		if (TeamInputFireTimeout != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(TeamInputFireTimeout);
		}
		if (AutoActionTime != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(AutoActionTime);
		}
		if (MaxOfflineTimeout != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(MaxOfflineTimeout);
		}
		if (DescriptionStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DescriptionStrKey);
		}
		if (MatchDescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(MatchDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSouShenPVPConstInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.PVPStartDate.Length != 0)
		{
			PVPStartDate = p1.PVPStartDate;
		}
		if (p1.PVPEndDate.Length != 0)
		{
			PVPEndDate = p1.PVPEndDate;
		}
		if (MatchTimes_ == CommonFields.DefaultMatchTimeInfos)
		{
			MatchTimes_ = CommonFields.TempMatchTimeInfos;
			MatchTimes_.Add(p1.MatchTimes_);
			if (MatchTimes_.Count != 0)
			{
				CommonFields.TempMatchTimeInfos = new RepeatedField<MatchTimeInfo>();
			}
			else
			{
				MatchTimes_ = CommonFields.DefaultMatchTimeInfos;
			}
		}
		else
		{
			MatchTimes_.Add(p1.MatchTimes_);
		}
		if (battleSceneIds_ == CommonFields.DefaultInts)
		{
			battleSceneIds_ = CommonFields.TempInts;
			battleSceneIds_.Add(p1.battleSceneIds_);
			if (battleSceneIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				battleSceneIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			battleSceneIds_.Add(p1.battleSceneIds_);
		}
		if (p1.AlterEffectBeginTime.Length != 0)
		{
			AlterEffectBeginTime = p1.AlterEffectBeginTime;
		}
		if (p1.alterEffectGroupId != 0)
		{
			alterEffectGroupId = p1.alterEffectGroupId;
		}
		if (p1.matchStepSecond != 0)
		{
			matchStepSecond = p1.matchStepSecond;
		}
		if (p1.matchWaitMax != 0)
		{
			matchWaitMax = p1.matchWaitMax;
		}
		if (p1.WeekFirstWinDate.Length != 0)
		{
			WeekFirstWinDate = p1.WeekFirstWinDate;
		}
		if (p1.weekFirstWinReward != 0)
		{
			weekFirstWinReward = p1.weekFirstWinReward;
		}
		if (p1.weekFirstWinMailId != 0)
		{
			weekFirstWinMailId = p1.weekFirstWinMailId;
		}
		if (p1.reportSaveMax != 0)
		{
			reportSaveMax = p1.reportSaveMax;
		}
		if (p1.LoadingTimeout != 0)
		{
			LoadingTimeout = p1.LoadingTimeout;
		}
		if (p1.FormationTimeout != 0)
		{
			FormationTimeout = p1.FormationTimeout;
		}
		if (p1.TeamInputTimeout != 0)
		{
			TeamInputTimeout = p1.TeamInputTimeout;
		}
		if (p1.TeamInputFireTimeout != 0)
		{
			TeamInputFireTimeout = p1.TeamInputFireTimeout;
		}
		if (p1.AutoActionTime != 0)
		{
			AutoActionTime = p1.AutoActionTime;
		}
		if (p1.MaxOfflineTimeout != 0)
		{
			MaxOfflineTimeout = p1.MaxOfflineTimeout;
		}
		if (p1.DescriptionStrKey.Length != 0)
		{
			DescriptionStrKey = p1.DescriptionStrKey;
		}
		if (p1.MatchDescStrKey.Length != 0)
		{
			MatchDescStrKey = p1.MatchDescStrKey;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 26u:
				PVPStartDate = string.Intern(p1.ReadString());
				break;
			case 34u:
				PVPEndDate = string.Intern(p1.ReadString());
				break;
			case 42u:
				if (MatchTimes_ == CommonFields.DefaultMatchTimeInfos)
				{
					MatchTimes_ = CommonFields.TempMatchTimeInfos;
					MatchTimes_.AddEntriesFrom(p1, _repeated_MatchTimes_codec);
					if (MatchTimes_.Count != 0)
					{
						CommonFields.TempMatchTimeInfos = new RepeatedField<MatchTimeInfo>();
					}
					else
					{
						MatchTimes_ = CommonFields.DefaultMatchTimeInfos;
					}
				}
				else
				{
					MatchTimes_.AddEntriesFrom(p1, _repeated_MatchTimes_codec);
				}
				break;
			case 48u:
			case 50u:
				if (battleSceneIds_ == CommonFields.DefaultInts)
				{
					battleSceneIds_ = CommonFields.TempInts;
					battleSceneIds_.AddEntriesFrom(p1, _repeated_battleSceneIds_codec);
					if (battleSceneIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						battleSceneIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					battleSceneIds_.AddEntriesFrom(p1, _repeated_battleSceneIds_codec);
				}
				break;
			case 58u:
				AlterEffectBeginTime = string.Intern(p1.ReadString());
				break;
			case 64u:
				alterEffectGroupId = p1.ReadInt32();
				break;
			case 72u:
				matchStepSecond = p1.ReadInt32();
				break;
			case 80u:
				matchWaitMax = p1.ReadInt32();
				break;
			case 90u:
				WeekFirstWinDate = string.Intern(p1.ReadString());
				break;
			case 96u:
				weekFirstWinReward = p1.ReadInt32();
				break;
			case 104u:
				weekFirstWinMailId = p1.ReadInt32();
				break;
			case 112u:
				reportSaveMax = p1.ReadInt32();
				break;
			case 120u:
				LoadingTimeout = p1.ReadInt32();
				break;
			case 128u:
				FormationTimeout = p1.ReadInt32();
				break;
			case 136u:
				TeamInputTimeout = p1.ReadInt32();
				break;
			case 144u:
				TeamInputFireTimeout = p1.ReadInt32();
				break;
			case 152u:
				AutoActionTime = p1.ReadInt32();
				break;
			case 160u:
				MaxOfflineTimeout = p1.ReadInt32();
				break;
			case 170u:
				DescriptionStrKey = string.Intern(p1.ReadString());
				break;
			case 178u:
				MatchDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
