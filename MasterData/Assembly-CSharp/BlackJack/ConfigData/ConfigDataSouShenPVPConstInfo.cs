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

	public string Description => ConfigDataUtils._0024MGb(DescriptionStrKey);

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

	public string MatchDesc => ConfigDataUtils._0024MGb(MatchDescStrKey);

	public bool IsMatchmakingOpen(DateTime _1)
	{
		if (_1 < PVPStart || _1 > PVPEnd)
		{
			return false;
		}
		if (MatchTimes.Count == 0)
		{
			return false;
		}
		foreach (MatchTimeInfo matchTime in MatchTimes)
		{
			if (MatchOnePeriod(matchTime, _1))
			{
				return true;
			}
		}
		return false;
	}

	private bool MatchOnePeriod(MatchTimeInfo _1, DateTime _1)
	{
		if (_1 == null)
		{
			return false;
		}
		int num = (int)_1.DayOfWeek;
		if (num == 0)
		{
			num = 7;
		}
		if (num >= _1.BeginWeekDay && num <= _1.EndWeekDay)
		{
			DateTime dateTime = BuildDateTime(_1, _1.BeginWeekDay, _1.BeginTime);
			DateTime dateTime2 = BuildDateTime(_1, _1.EndWeekDay, _1.EndTime);
			if (_1 >= dateTime && _1 <= dateTime2)
			{
				return true;
			}
		}
		return false;
	}

	private DateTime BuildDateTime(DateTime _1, int _1, int _1)
	{
		int num = _1 / 100;
		int minute = _1 - num * 100;
		int num2 = (int)_1.DayOfWeek;
		if (num2 == 0)
		{
			num2 = 7;
		}
		int num3 = _1 - num2;
		DateTime dateTime = _1.AddDays(num3);
		return new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, num, minute, 0);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenPVPConstInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenPVPConstInfo(ConfigDataSouShenPVPConstInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		PVPStartDate_ = _1.PVPStartDate_;
		PVPEndDate_ = _1.PVPEndDate_;
		MatchTimes_ = _1.MatchTimes_.Clone();
		battleSceneIds_ = _1.battleSceneIds_.Clone();
		AlterEffectBeginTime_ = _1.AlterEffectBeginTime_;
		alterEffectGroupId_ = _1.alterEffectGroupId_;
		matchStepSecond_ = _1.matchStepSecond_;
		matchWaitMax_ = _1.matchWaitMax_;
		WeekFirstWinDate_ = _1.WeekFirstWinDate_;
		weekFirstWinReward_ = _1.weekFirstWinReward_;
		weekFirstWinMailId_ = _1.weekFirstWinMailId_;
		reportSaveMax_ = _1.reportSaveMax_;
		LoadingTimeout_ = _1.LoadingTimeout_;
		FormationTimeout_ = _1.FormationTimeout_;
		TeamInputTimeout_ = _1.TeamInputTimeout_;
		TeamInputFireTimeout_ = _1.TeamInputFireTimeout_;
		AutoActionTime_ = _1.AutoActionTime_;
		MaxOfflineTimeout_ = _1.MaxOfflineTimeout_;
		DescriptionStrKey_ = _1.DescriptionStrKey_;
		MatchDescStrKey_ = _1.MatchDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenPVPConstInfo Clone()
	{
		return new ConfigDataSouShenPVPConstInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSouShenPVPConstInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSouShenPVPConstInfo _1)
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
		if (PVPStartDate != _1.PVPStartDate)
		{
			return false;
		}
		if (PVPEndDate != _1.PVPEndDate)
		{
			return false;
		}
		if (!MatchTimes_.Equals(_1.MatchTimes_))
		{
			return false;
		}
		if (!battleSceneIds_.Equals(_1.battleSceneIds_))
		{
			return false;
		}
		if (AlterEffectBeginTime != _1.AlterEffectBeginTime)
		{
			return false;
		}
		if (alterEffectGroupId != _1.alterEffectGroupId)
		{
			return false;
		}
		if (matchStepSecond != _1.matchStepSecond)
		{
			return false;
		}
		if (matchWaitMax != _1.matchWaitMax)
		{
			return false;
		}
		if (WeekFirstWinDate != _1.WeekFirstWinDate)
		{
			return false;
		}
		if (weekFirstWinReward != _1.weekFirstWinReward)
		{
			return false;
		}
		if (weekFirstWinMailId != _1.weekFirstWinMailId)
		{
			return false;
		}
		if (reportSaveMax != _1.reportSaveMax)
		{
			return false;
		}
		if (LoadingTimeout != _1.LoadingTimeout)
		{
			return false;
		}
		if (FormationTimeout != _1.FormationTimeout)
		{
			return false;
		}
		if (TeamInputTimeout != _1.TeamInputTimeout)
		{
			return false;
		}
		if (TeamInputFireTimeout != _1.TeamInputFireTimeout)
		{
			return false;
		}
		if (AutoActionTime != _1.AutoActionTime)
		{
			return false;
		}
		if (MaxOfflineTimeout != _1.MaxOfflineTimeout)
		{
			return false;
		}
		if (DescriptionStrKey != _1.DescriptionStrKey)
		{
			return false;
		}
		if (MatchDescStrKey != _1.MatchDescStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (PVPStartDate.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(PVPStartDate);
		}
		if (PVPEndDate.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(PVPEndDate);
		}
		MatchTimes_.WriteTo(_1, _repeated_MatchTimes_codec);
		battleSceneIds_.WriteTo(_1, _repeated_battleSceneIds_codec);
		if (AlterEffectBeginTime.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(AlterEffectBeginTime);
		}
		if (alterEffectGroupId != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(alterEffectGroupId);
		}
		if (matchStepSecond != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(matchStepSecond);
		}
		if (matchWaitMax != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(matchWaitMax);
		}
		if (WeekFirstWinDate.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(WeekFirstWinDate);
		}
		if (weekFirstWinReward != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(weekFirstWinReward);
		}
		if (weekFirstWinMailId != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(weekFirstWinMailId);
		}
		if (reportSaveMax != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(reportSaveMax);
		}
		if (LoadingTimeout != 0)
		{
			_1.WriteRawTag(120);
			_1.WriteInt32(LoadingTimeout);
		}
		if (FormationTimeout != 0)
		{
			_1.WriteRawTag(128, 1);
			_1.WriteInt32(FormationTimeout);
		}
		if (TeamInputTimeout != 0)
		{
			_1.WriteRawTag(136, 1);
			_1.WriteInt32(TeamInputTimeout);
		}
		if (TeamInputFireTimeout != 0)
		{
			_1.WriteRawTag(144, 1);
			_1.WriteInt32(TeamInputFireTimeout);
		}
		if (AutoActionTime != 0)
		{
			_1.WriteRawTag(152, 1);
			_1.WriteInt32(AutoActionTime);
		}
		if (MaxOfflineTimeout != 0)
		{
			_1.WriteRawTag(160, 1);
			_1.WriteInt32(MaxOfflineTimeout);
		}
		if (DescriptionStrKey.Length != 0)
		{
			_1.WriteRawTag(170, 1);
			_1.WriteString(DescriptionStrKey);
		}
		if (MatchDescStrKey.Length != 0)
		{
			_1.WriteRawTag(178, 1);
			_1.WriteString(MatchDescStrKey);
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
	public void MergeFrom(ConfigDataSouShenPVPConstInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.PVPStartDate.Length != 0)
		{
			PVPStartDate = _1.PVPStartDate;
		}
		if (_1.PVPEndDate.Length != 0)
		{
			PVPEndDate = _1.PVPEndDate;
		}
		if (MatchTimes_ == CommonFields.DefaultMatchTimeInfos)
		{
			MatchTimes_ = CommonFields.TempMatchTimeInfos;
			MatchTimes_.Add(_1.MatchTimes_);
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
			MatchTimes_.Add(_1.MatchTimes_);
		}
		if (battleSceneIds_ == CommonFields.DefaultInts)
		{
			battleSceneIds_ = CommonFields.TempInts;
			battleSceneIds_.Add(_1.battleSceneIds_);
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
			battleSceneIds_.Add(_1.battleSceneIds_);
		}
		if (_1.AlterEffectBeginTime.Length != 0)
		{
			AlterEffectBeginTime = _1.AlterEffectBeginTime;
		}
		if (_1.alterEffectGroupId != 0)
		{
			alterEffectGroupId = _1.alterEffectGroupId;
		}
		if (_1.matchStepSecond != 0)
		{
			matchStepSecond = _1.matchStepSecond;
		}
		if (_1.matchWaitMax != 0)
		{
			matchWaitMax = _1.matchWaitMax;
		}
		if (_1.WeekFirstWinDate.Length != 0)
		{
			WeekFirstWinDate = _1.WeekFirstWinDate;
		}
		if (_1.weekFirstWinReward != 0)
		{
			weekFirstWinReward = _1.weekFirstWinReward;
		}
		if (_1.weekFirstWinMailId != 0)
		{
			weekFirstWinMailId = _1.weekFirstWinMailId;
		}
		if (_1.reportSaveMax != 0)
		{
			reportSaveMax = _1.reportSaveMax;
		}
		if (_1.LoadingTimeout != 0)
		{
			LoadingTimeout = _1.LoadingTimeout;
		}
		if (_1.FormationTimeout != 0)
		{
			FormationTimeout = _1.FormationTimeout;
		}
		if (_1.TeamInputTimeout != 0)
		{
			TeamInputTimeout = _1.TeamInputTimeout;
		}
		if (_1.TeamInputFireTimeout != 0)
		{
			TeamInputFireTimeout = _1.TeamInputFireTimeout;
		}
		if (_1.AutoActionTime != 0)
		{
			AutoActionTime = _1.AutoActionTime;
		}
		if (_1.MaxOfflineTimeout != 0)
		{
			MaxOfflineTimeout = _1.MaxOfflineTimeout;
		}
		if (_1.DescriptionStrKey.Length != 0)
		{
			DescriptionStrKey = _1.DescriptionStrKey;
		}
		if (_1.MatchDescStrKey.Length != 0)
		{
			MatchDescStrKey = _1.MatchDescStrKey;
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 26u:
				PVPStartDate = string.Intern(_1.ReadString());
				break;
			case 34u:
				PVPEndDate = string.Intern(_1.ReadString());
				break;
			case 42u:
				if (MatchTimes_ == CommonFields.DefaultMatchTimeInfos)
				{
					MatchTimes_ = CommonFields.TempMatchTimeInfos;
					MatchTimes_.AddEntriesFrom(_1, _repeated_MatchTimes_codec);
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
					MatchTimes_.AddEntriesFrom(_1, _repeated_MatchTimes_codec);
				}
				break;
			case 48u:
			case 50u:
				if (battleSceneIds_ == CommonFields.DefaultInts)
				{
					battleSceneIds_ = CommonFields.TempInts;
					battleSceneIds_.AddEntriesFrom(_1, _repeated_battleSceneIds_codec);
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
					battleSceneIds_.AddEntriesFrom(_1, _repeated_battleSceneIds_codec);
				}
				break;
			case 58u:
				AlterEffectBeginTime = string.Intern(_1.ReadString());
				break;
			case 64u:
				alterEffectGroupId = _1.ReadInt32();
				break;
			case 72u:
				matchStepSecond = _1.ReadInt32();
				break;
			case 80u:
				matchWaitMax = _1.ReadInt32();
				break;
			case 90u:
				WeekFirstWinDate = string.Intern(_1.ReadString());
				break;
			case 96u:
				weekFirstWinReward = _1.ReadInt32();
				break;
			case 104u:
				weekFirstWinMailId = _1.ReadInt32();
				break;
			case 112u:
				reportSaveMax = _1.ReadInt32();
				break;
			case 120u:
				LoadingTimeout = _1.ReadInt32();
				break;
			case 128u:
				FormationTimeout = _1.ReadInt32();
				break;
			case 136u:
				TeamInputTimeout = _1.ReadInt32();
				break;
			case 144u:
				TeamInputFireTimeout = _1.ReadInt32();
				break;
			case 152u:
				AutoActionTime = _1.ReadInt32();
				break;
			case 160u:
				MaxOfflineTimeout = _1.ReadInt32();
				break;
			case 170u:
				DescriptionStrKey = string.Intern(_1.ReadString());
				break;
			case 178u:
				MatchDescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
