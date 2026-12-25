using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataMissionInfo : IMessage<ConfigDataMissionInfo>, IMessage, IEquatable<ConfigDataMissionInfo>, IDeepCloneable<ConfigDataMissionInfo>
{
	public DateTime StartTime = DateTime.MinValue;

	public DateTime EndTime = DateTime.MaxValue;

	private static readonly MessageParser<ConfigDataMissionInfo> _parser = new MessageParser<ConfigDataMissionInfo>(() => new ConfigDataMissionInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int IsWeeklyFieldNumber = 3;

	private bool IsWeekly_;

	public const int RelatedActivityIdFieldNumber = 4;

	private int RelatedActivityId_;

	public const int MissionTypeFieldNumber = 5;

	private MissionType MissionType_;

	public const int GroupIdFieldNumber = 6;

	private int GroupId_;

	public const int SortIdFieldNumber = 7;

	private int SortId_;

	public const int IsClientHideFieldNumber = 8;

	private bool IsClientHide_;

	public const int IsActivateFieldNumber = 9;

	private int IsActivate_;

	public const int AcceptCondListFieldNumber = 10;

	private static readonly FieldCodec<MissionAcceptCondInfo> _repeated_AcceptCondList_codec = FieldCodec.ForMessage(82u, MissionAcceptCondInfo.Parser);

	private RepeatedField<MissionAcceptCondInfo> AcceptCondList_ = CommonFields.DefaultMissionAcceptCondInfos;

	public const int CompleteCondListFieldNumber = 11;

	private static readonly FieldCodec<MissionCompleteCondInfo> _repeated_CompleteCondList_codec = FieldCodec.ForMessage(90u, MissionCompleteCondInfo.Parser);

	private RepeatedField<MissionCompleteCondInfo> CompleteCondList_ = CommonFields.DefaultMissionCompleteCondInfos;

	public const int GoToFunctionFieldNumber = 12;

	private GameFunctionType GoToFunction_;

	public const int PostEventListFieldNumber = 13;

	private static readonly FieldCodec<MissionPostEventInfo> _repeated_PostEventList_codec = FieldCodec.ForMessage(106u, MissionPostEventInfo.Parser);

	private RepeatedField<MissionPostEventInfo> PostEventList_ = CommonFields.DefaultMissionPostEventInfos;

	public const int DropRewardFieldNumber = 14;

	private int DropReward_;

	public const int LevelRewardFieldNumber = 15;

	private int LevelReward_;

	public const int NoviceSpeedRewardFieldNumber = 16;

	private int NoviceSpeedReward_;

	public const int StartTimeStrFieldNumber = 17;

	private string StartTimeStr_ = "";

	public const int EndTimeStrFieldNumber = 18;

	private string EndTimeStr_ = "";

	public const int TitleStrKeyFieldNumber = 19;

	private string TitleStrKey_ = "";

	public const int DescStrKeyFieldNumber = 20;

	private string DescStrKey_ = "";

	public MissionStateEnum m_missionState = MissionStateEnum.IsCompleted;

	public int m_currentProgress;

	public int m_maxProgress;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataMissionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataMissionInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public bool IsWeekly
	{
		get
		{
			return IsWeekly_;
		}
		set
		{
			IsWeekly_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RelatedActivityId
	{
		get
		{
			return RelatedActivityId_;
		}
		set
		{
			RelatedActivityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MissionType MissionType
	{
		get
		{
			return MissionType_;
		}
		set
		{
			MissionType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GroupId
	{
		get
		{
			return GroupId_;
		}
		set
		{
			GroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SortId
	{
		get
		{
			return SortId_;
		}
		set
		{
			SortId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsClientHide
	{
		get
		{
			return IsClientHide_;
		}
		set
		{
			IsClientHide_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int IsActivate
	{
		get
		{
			return IsActivate_;
		}
		set
		{
			IsActivate_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<MissionAcceptCondInfo> AcceptCondList => AcceptCondList_;

	[DebuggerNonUserCode]
	public RepeatedField<MissionCompleteCondInfo> CompleteCondList => CompleteCondList_;

	[DebuggerNonUserCode]
	public GameFunctionType GoToFunction
	{
		get
		{
			return GoToFunction_;
		}
		set
		{
			GoToFunction_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<MissionPostEventInfo> PostEventList => PostEventList_;

	[DebuggerNonUserCode]
	public int DropReward
	{
		get
		{
			return DropReward_;
		}
		set
		{
			DropReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LevelReward
	{
		get
		{
			return LevelReward_;
		}
		set
		{
			LevelReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NoviceSpeedReward
	{
		get
		{
			return NoviceSpeedReward_;
		}
		set
		{
			NoviceSpeedReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string StartTimeStr
	{
		get
		{
			return StartTimeStr_;
		}
		set
		{
			StartTimeStr_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string EndTimeStr
	{
		get
		{
			return EndTimeStr_;
		}
		set
		{
			EndTimeStr_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string TitleStrKey
	{
		get
		{
			return TitleStrKey_;
		}
		set
		{
			TitleStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Title => ConfigDataUtils._0024Shb(TitleStrKey);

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

	public string Desc => ConfigDataUtils._0024Shb(DescStrKey);

	public bool IsGlobalMission()
	{
		if (MissionType == MissionType.MissionType_GlobalBossChallengeEx)
		{
			return true;
		}
		return false;
	}

	public bool HasEndTime()
	{
		return EndTime != DateTime.MaxValue;
	}

	public bool HasStartTime()
	{
		return StartTime != DateTime.MinValue;
	}

	[DebuggerNonUserCode]
	public ConfigDataMissionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMissionInfo(ConfigDataMissionInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		IsWeekly_ = p1.IsWeekly_;
		RelatedActivityId_ = p1.RelatedActivityId_;
		MissionType_ = p1.MissionType_;
		GroupId_ = p1.GroupId_;
		SortId_ = p1.SortId_;
		IsClientHide_ = p1.IsClientHide_;
		IsActivate_ = p1.IsActivate_;
		AcceptCondList_ = p1.AcceptCondList_.Clone();
		CompleteCondList_ = p1.CompleteCondList_.Clone();
		GoToFunction_ = p1.GoToFunction_;
		PostEventList_ = p1.PostEventList_.Clone();
		DropReward_ = p1.DropReward_;
		LevelReward_ = p1.LevelReward_;
		NoviceSpeedReward_ = p1.NoviceSpeedReward_;
		StartTimeStr_ = p1.StartTimeStr_;
		EndTimeStr_ = p1.EndTimeStr_;
		TitleStrKey_ = p1.TitleStrKey_;
		DescStrKey_ = p1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMissionInfo Clone()
	{
		return new ConfigDataMissionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataMissionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMissionInfo p1)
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
		if (IsWeekly != p1.IsWeekly)
		{
			return false;
		}
		if (RelatedActivityId != p1.RelatedActivityId)
		{
			return false;
		}
		if (MissionType != p1.MissionType)
		{
			return false;
		}
		if (GroupId != p1.GroupId)
		{
			return false;
		}
		if (SortId != p1.SortId)
		{
			return false;
		}
		if (IsClientHide != p1.IsClientHide)
		{
			return false;
		}
		if (IsActivate != p1.IsActivate)
		{
			return false;
		}
		if (!AcceptCondList_.Equals(p1.AcceptCondList_))
		{
			return false;
		}
		if (!CompleteCondList_.Equals(p1.CompleteCondList_))
		{
			return false;
		}
		if (GoToFunction != p1.GoToFunction)
		{
			return false;
		}
		if (!PostEventList_.Equals(p1.PostEventList_))
		{
			return false;
		}
		if (DropReward != p1.DropReward)
		{
			return false;
		}
		if (LevelReward != p1.LevelReward)
		{
			return false;
		}
		if (NoviceSpeedReward != p1.NoviceSpeedReward)
		{
			return false;
		}
		if (StartTimeStr != p1.StartTimeStr)
		{
			return false;
		}
		if (EndTimeStr != p1.EndTimeStr)
		{
			return false;
		}
		if (TitleStrKey != p1.TitleStrKey)
		{
			return false;
		}
		if (DescStrKey != p1.DescStrKey)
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
		if (IsWeekly)
		{
			num ^= IsWeekly.GetHashCode();
		}
		if (RelatedActivityId != 0)
		{
			num ^= RelatedActivityId.GetHashCode();
		}
		if (MissionType != MissionType.MissionType_None)
		{
			num ^= MissionType.GetHashCode();
		}
		if (GroupId != 0)
		{
			num ^= GroupId.GetHashCode();
		}
		if (SortId != 0)
		{
			num ^= SortId.GetHashCode();
		}
		if (IsClientHide)
		{
			num ^= IsClientHide.GetHashCode();
		}
		if (IsActivate != 0)
		{
			num ^= IsActivate.GetHashCode();
		}
		num ^= AcceptCondList_.GetHashCode();
		num ^= CompleteCondList_.GetHashCode();
		if (GoToFunction != GameFunctionType.GameFunctionType_None)
		{
			num ^= GoToFunction.GetHashCode();
		}
		num ^= PostEventList_.GetHashCode();
		if (DropReward != 0)
		{
			num ^= DropReward.GetHashCode();
		}
		if (LevelReward != 0)
		{
			num ^= LevelReward.GetHashCode();
		}
		if (NoviceSpeedReward != 0)
		{
			num ^= NoviceSpeedReward.GetHashCode();
		}
		if (StartTimeStr.Length != 0)
		{
			num ^= StartTimeStr.GetHashCode();
		}
		if (EndTimeStr.Length != 0)
		{
			num ^= EndTimeStr.GetHashCode();
		}
		if (TitleStrKey.Length != 0)
		{
			num ^= TitleStrKey.GetHashCode();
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (IsWeekly)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(IsWeekly);
		}
		if (RelatedActivityId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(RelatedActivityId);
		}
		if (MissionType != MissionType.MissionType_None)
		{
			p1.WriteRawTag(40);
			p1.WriteEnum((int)MissionType);
		}
		if (GroupId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(GroupId);
		}
		if (SortId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(SortId);
		}
		if (IsClientHide)
		{
			p1.WriteRawTag(64);
			p1.WriteBool(IsClientHide);
		}
		if (IsActivate != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(IsActivate);
		}
		AcceptCondList_.WriteTo(p1, _repeated_AcceptCondList_codec);
		CompleteCondList_.WriteTo(p1, _repeated_CompleteCondList_codec);
		if (GoToFunction != GameFunctionType.GameFunctionType_None)
		{
			p1.WriteRawTag(96);
			p1.WriteEnum((int)GoToFunction);
		}
		PostEventList_.WriteTo(p1, _repeated_PostEventList_codec);
		if (DropReward != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(DropReward);
		}
		if (LevelReward != 0)
		{
			p1.WriteRawTag(120);
			p1.WriteInt32(LevelReward);
		}
		if (NoviceSpeedReward != 0)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteInt32(NoviceSpeedReward);
		}
		if (StartTimeStr.Length != 0)
		{
			p1.WriteRawTag(138, 1);
			p1.WriteString(StartTimeStr);
		}
		if (EndTimeStr.Length != 0)
		{
			p1.WriteRawTag(146, 1);
			p1.WriteString(EndTimeStr);
		}
		if (TitleStrKey.Length != 0)
		{
			p1.WriteRawTag(154, 1);
			p1.WriteString(TitleStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(162, 1);
			p1.WriteString(DescStrKey);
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
		if (IsWeekly)
		{
			num += 2;
		}
		if (RelatedActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RelatedActivityId);
		}
		if (MissionType != MissionType.MissionType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)MissionType);
		}
		if (GroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupId);
		}
		if (SortId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SortId);
		}
		if (IsClientHide)
		{
			num += 2;
		}
		if (IsActivate != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IsActivate);
		}
		num += AcceptCondList_.CalculateSize(_repeated_AcceptCondList_codec);
		num += CompleteCondList_.CalculateSize(_repeated_CompleteCondList_codec);
		if (GoToFunction != GameFunctionType.GameFunctionType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)GoToFunction);
		}
		num += PostEventList_.CalculateSize(_repeated_PostEventList_codec);
		if (DropReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DropReward);
		}
		if (LevelReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelReward);
		}
		if (NoviceSpeedReward != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(NoviceSpeedReward);
		}
		if (StartTimeStr.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(StartTimeStr);
		}
		if (EndTimeStr.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(EndTimeStr);
		}
		if (TitleStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(TitleStrKey);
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
	public void MergeFrom(ConfigDataMissionInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.IsWeekly)
		{
			IsWeekly = p1.IsWeekly;
		}
		if (p1.RelatedActivityId != 0)
		{
			RelatedActivityId = p1.RelatedActivityId;
		}
		if (p1.MissionType != MissionType.MissionType_None)
		{
			MissionType = p1.MissionType;
		}
		if (p1.GroupId != 0)
		{
			GroupId = p1.GroupId;
		}
		if (p1.SortId != 0)
		{
			SortId = p1.SortId;
		}
		if (p1.IsClientHide)
		{
			IsClientHide = p1.IsClientHide;
		}
		if (p1.IsActivate != 0)
		{
			IsActivate = p1.IsActivate;
		}
		if (AcceptCondList_ == CommonFields.DefaultMissionAcceptCondInfos)
		{
			AcceptCondList_ = CommonFields.TempMissionAcceptCondInfos;
			AcceptCondList_.Add(p1.AcceptCondList_);
			if (AcceptCondList_.Count != 0)
			{
				CommonFields.TempMissionAcceptCondInfos = new RepeatedField<MissionAcceptCondInfo>();
			}
			else
			{
				AcceptCondList_ = CommonFields.DefaultMissionAcceptCondInfos;
			}
		}
		else
		{
			AcceptCondList_.Add(p1.AcceptCondList_);
		}
		if (CompleteCondList_ == CommonFields.DefaultMissionCompleteCondInfos)
		{
			CompleteCondList_ = CommonFields.TempMissionCompleteCondInfos;
			CompleteCondList_.Add(p1.CompleteCondList_);
			if (CompleteCondList_.Count != 0)
			{
				CommonFields.TempMissionCompleteCondInfos = new RepeatedField<MissionCompleteCondInfo>();
			}
			else
			{
				CompleteCondList_ = CommonFields.DefaultMissionCompleteCondInfos;
			}
		}
		else
		{
			CompleteCondList_.Add(p1.CompleteCondList_);
		}
		if (p1.GoToFunction != GameFunctionType.GameFunctionType_None)
		{
			GoToFunction = p1.GoToFunction;
		}
		if (PostEventList_ == CommonFields.DefaultMissionPostEventInfos)
		{
			PostEventList_ = CommonFields.TempMissionPostEventInfos;
			PostEventList_.Add(p1.PostEventList_);
			if (PostEventList_.Count != 0)
			{
				CommonFields.TempMissionPostEventInfos = new RepeatedField<MissionPostEventInfo>();
			}
			else
			{
				PostEventList_ = CommonFields.DefaultMissionPostEventInfos;
			}
		}
		else
		{
			PostEventList_.Add(p1.PostEventList_);
		}
		if (p1.DropReward != 0)
		{
			DropReward = p1.DropReward;
		}
		if (p1.LevelReward != 0)
		{
			LevelReward = p1.LevelReward;
		}
		if (p1.NoviceSpeedReward != 0)
		{
			NoviceSpeedReward = p1.NoviceSpeedReward;
		}
		if (p1.StartTimeStr.Length != 0)
		{
			StartTimeStr = p1.StartTimeStr;
		}
		if (p1.EndTimeStr.Length != 0)
		{
			EndTimeStr = p1.EndTimeStr;
		}
		if (p1.TitleStrKey.Length != 0)
		{
			TitleStrKey = p1.TitleStrKey;
		}
		if (p1.DescStrKey.Length != 0)
		{
			DescStrKey = p1.DescStrKey;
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
			case 24u:
				IsWeekly = p1.ReadBool();
				break;
			case 32u:
				RelatedActivityId = p1.ReadInt32();
				break;
			case 40u:
				MissionType_ = (MissionType)p1.ReadEnum();
				break;
			case 48u:
				GroupId = p1.ReadInt32();
				break;
			case 56u:
				SortId = p1.ReadInt32();
				break;
			case 64u:
				IsClientHide = p1.ReadBool();
				break;
			case 72u:
				IsActivate = p1.ReadInt32();
				break;
			case 82u:
				if (AcceptCondList_ == CommonFields.DefaultMissionAcceptCondInfos)
				{
					AcceptCondList_ = CommonFields.TempMissionAcceptCondInfos;
					AcceptCondList_.AddEntriesFrom(p1, _repeated_AcceptCondList_codec);
					if (AcceptCondList_.Count != 0)
					{
						CommonFields.TempMissionAcceptCondInfos = new RepeatedField<MissionAcceptCondInfo>();
					}
					else
					{
						AcceptCondList_ = CommonFields.DefaultMissionAcceptCondInfos;
					}
				}
				else
				{
					AcceptCondList_.AddEntriesFrom(p1, _repeated_AcceptCondList_codec);
				}
				break;
			case 90u:
				if (CompleteCondList_ == CommonFields.DefaultMissionCompleteCondInfos)
				{
					CompleteCondList_ = CommonFields.TempMissionCompleteCondInfos;
					CompleteCondList_.AddEntriesFrom(p1, _repeated_CompleteCondList_codec);
					if (CompleteCondList_.Count != 0)
					{
						CommonFields.TempMissionCompleteCondInfos = new RepeatedField<MissionCompleteCondInfo>();
					}
					else
					{
						CompleteCondList_ = CommonFields.DefaultMissionCompleteCondInfos;
					}
				}
				else
				{
					CompleteCondList_.AddEntriesFrom(p1, _repeated_CompleteCondList_codec);
				}
				break;
			case 96u:
				GoToFunction_ = (GameFunctionType)p1.ReadEnum();
				break;
			case 106u:
				if (PostEventList_ == CommonFields.DefaultMissionPostEventInfos)
				{
					PostEventList_ = CommonFields.TempMissionPostEventInfos;
					PostEventList_.AddEntriesFrom(p1, _repeated_PostEventList_codec);
					if (PostEventList_.Count != 0)
					{
						CommonFields.TempMissionPostEventInfos = new RepeatedField<MissionPostEventInfo>();
					}
					else
					{
						PostEventList_ = CommonFields.DefaultMissionPostEventInfos;
					}
				}
				else
				{
					PostEventList_.AddEntriesFrom(p1, _repeated_PostEventList_codec);
				}
				break;
			case 112u:
				DropReward = p1.ReadInt32();
				break;
			case 120u:
				LevelReward = p1.ReadInt32();
				break;
			case 128u:
				NoviceSpeedReward = p1.ReadInt32();
				break;
			case 138u:
				StartTimeStr = string.Intern(p1.ReadString());
				break;
			case 146u:
				EndTimeStr = string.Intern(p1.ReadString());
				break;
			case 154u:
				TitleStrKey = string.Intern(p1.ReadString());
				break;
			case 162u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
