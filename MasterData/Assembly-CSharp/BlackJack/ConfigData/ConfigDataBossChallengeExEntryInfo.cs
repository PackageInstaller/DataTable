using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBossChallengeExEntryInfo : IMessage<ConfigDataBossChallengeExEntryInfo>, IMessage, IEquatable<ConfigDataBossChallengeExEntryInfo>, IDeepCloneable<ConfigDataBossChallengeExEntryInfo>
{
	public List<ConfigDataBossChallengeExLevelInfo> NormalLevelInfos = new List<ConfigDataBossChallengeExLevelInfo>();

	public List<ConfigDataBossChallengeExLevelInfo> ChallengeLevelInfos = new List<ConfigDataBossChallengeExLevelInfo>();

	public List<ConfigDataBossChallengeExRankRewardInfo> RewardInfos = new List<ConfigDataBossChallengeExRankRewardInfo>();

	private static readonly MessageParser<ConfigDataBossChallengeExEntryInfo> _parser = new MessageParser<ConfigDataBossChallengeExEntryInfo>(() => new ConfigDataBossChallengeExEntryInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int DescFieldNumber = 3;

	private string Desc_ = "";

	public const int StartTimeStrFieldNumber = 4;

	private string StartTimeStr_ = "";

	public const int EndTimeStrFieldNumber = 5;

	private string EndTimeStr_ = "";

	public const int RankCountTimeStrFieldNumber = 6;

	private string RankCountTimeStr_ = "";

	public const int AwardAcceptEndTimeStrFieldNumber = 7;

	private string AwardAcceptEndTimeStr_ = "";

	public const int EquipSeparatorTypeFieldNumber = 8;

	private EquipSeparatorType EquipSeparatorType_;

	public const int RewardCharResPathFieldNumber = 9;

	private string RewardCharResPath_ = "";

	public const int NormalLevelListFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_NormalLevelList_codec = FieldCodec.ForInt32(82u);

	private RepeatedField<int> NormalLevelList_ = CommonFields.DefaultInts;

	public const int DailySweepTimeFieldNumber = 11;

	private int DailySweepTime_;

	public const int ChallengeUnlockLevelIDFieldNumber = 12;

	private int ChallengeUnlockLevelID_;

	public const int StoreIDFieldNumber = 13;

	private int StoreID_;

	public const int LevelListFieldNumber = 14;

	private static readonly FieldCodec<int> _repeated_LevelList_codec = FieldCodec.ForInt32(114u);

	private RepeatedField<int> LevelList_ = CommonFields.DefaultInts;

	public const int EntrySignFieldNumber = 15;

	private ActorSign EntrySign_;

	public const int ActorSignIdFieldNumber = 16;

	private ActorSign ActorSignId_;

	public const int BgSignImageStrFieldNumber = 17;

	private string BgSignImageStr_ = "";

	public const int ScenePathFieldNumber = 18;

	private string ScenePath_ = "";

	public const int MissionListFieldNumber = 19;

	private static readonly FieldCodec<int> _repeated_MissionList_codec = FieldCodec.ForInt32(154u);

	private RepeatedField<int> MissionList_ = CommonFields.DefaultInts;

	public const int NameStrKeyFieldNumber = 20;

	private string NameStrKey_ = "";

	public const int ChallengeUnlockDescStrKeyFieldNumber = 21;

	private string ChallengeUnlockDescStrKey_ = "";

	public DateTime StartTime { get; set; }

	public DateTime EndTime { get; set; }

	public DateTime AwardAcceptEndTime { get; set; }

	public DateTime RankCountTime { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBossChallengeExEntryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBossChallengeExEntryInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string Desc
	{
		get
		{
			return Desc_;
		}
		set
		{
			Desc_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public string RankCountTimeStr
	{
		get
		{
			return RankCountTimeStr_;
		}
		set
		{
			RankCountTimeStr_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string AwardAcceptEndTimeStr
	{
		get
		{
			return AwardAcceptEndTimeStr_;
		}
		set
		{
			AwardAcceptEndTimeStr_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public EquipSeparatorType EquipSeparatorType
	{
		get
		{
			return EquipSeparatorType_;
		}
		set
		{
			EquipSeparatorType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string RewardCharResPath
	{
		get
		{
			return RewardCharResPath_;
		}
		set
		{
			RewardCharResPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> NormalLevelList => NormalLevelList_;

	[DebuggerNonUserCode]
	public int DailySweepTime
	{
		get
		{
			return DailySweepTime_;
		}
		set
		{
			DailySweepTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ChallengeUnlockLevelID
	{
		get
		{
			return ChallengeUnlockLevelID_;
		}
		set
		{
			ChallengeUnlockLevelID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StoreID
	{
		get
		{
			return StoreID_;
		}
		set
		{
			StoreID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> LevelList => LevelList_;

	[DebuggerNonUserCode]
	public ActorSign EntrySign
	{
		get
		{
			return EntrySign_;
		}
		set
		{
			EntrySign_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ActorSign ActorSignId
	{
		get
		{
			return ActorSignId_;
		}
		set
		{
			ActorSignId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string BgSignImageStr
	{
		get
		{
			return BgSignImageStr_;
		}
		set
		{
			BgSignImageStr_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ScenePath
	{
		get
		{
			return ScenePath_;
		}
		set
		{
			ScenePath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> MissionList => MissionList_;

	[DebuggerNonUserCode]
	public string NameStrKey
	{
		get
		{
			return NameStrKey_;
		}
		set
		{
			NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

	[DebuggerNonUserCode]
	public string ChallengeUnlockDescStrKey
	{
		get
		{
			return ChallengeUnlockDescStrKey_;
		}
		set
		{
			ChallengeUnlockDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string ChallengeUnlockDesc => ConfigDataUtils._0024MGb(ChallengeUnlockDescStrKey);

	public int LevelId2Index(int _1)
	{
		return LevelList.FindIndex((int num) => num == _1);
	}

	[DebuggerNonUserCode]
	public ConfigDataBossChallengeExEntryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBossChallengeExEntryInfo(ConfigDataBossChallengeExEntryInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Desc_ = _1.Desc_;
		StartTimeStr_ = _1.StartTimeStr_;
		EndTimeStr_ = _1.EndTimeStr_;
		RankCountTimeStr_ = _1.RankCountTimeStr_;
		AwardAcceptEndTimeStr_ = _1.AwardAcceptEndTimeStr_;
		EquipSeparatorType_ = _1.EquipSeparatorType_;
		RewardCharResPath_ = _1.RewardCharResPath_;
		NormalLevelList_ = _1.NormalLevelList_.Clone();
		DailySweepTime_ = _1.DailySweepTime_;
		ChallengeUnlockLevelID_ = _1.ChallengeUnlockLevelID_;
		StoreID_ = _1.StoreID_;
		LevelList_ = _1.LevelList_.Clone();
		EntrySign_ = _1.EntrySign_;
		ActorSignId_ = _1.ActorSignId_;
		BgSignImageStr_ = _1.BgSignImageStr_;
		ScenePath_ = _1.ScenePath_;
		MissionList_ = _1.MissionList_.Clone();
		NameStrKey_ = _1.NameStrKey_;
		ChallengeUnlockDescStrKey_ = _1.ChallengeUnlockDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBossChallengeExEntryInfo Clone()
	{
		return new ConfigDataBossChallengeExEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBossChallengeExEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBossChallengeExEntryInfo _1)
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
		if (Desc != _1.Desc)
		{
			return false;
		}
		if (StartTimeStr != _1.StartTimeStr)
		{
			return false;
		}
		if (EndTimeStr != _1.EndTimeStr)
		{
			return false;
		}
		if (RankCountTimeStr != _1.RankCountTimeStr)
		{
			return false;
		}
		if (AwardAcceptEndTimeStr != _1.AwardAcceptEndTimeStr)
		{
			return false;
		}
		if (EquipSeparatorType != _1.EquipSeparatorType)
		{
			return false;
		}
		if (RewardCharResPath != _1.RewardCharResPath)
		{
			return false;
		}
		if (!NormalLevelList_.Equals(_1.NormalLevelList_))
		{
			return false;
		}
		if (DailySweepTime != _1.DailySweepTime)
		{
			return false;
		}
		if (ChallengeUnlockLevelID != _1.ChallengeUnlockLevelID)
		{
			return false;
		}
		if (StoreID != _1.StoreID)
		{
			return false;
		}
		if (!LevelList_.Equals(_1.LevelList_))
		{
			return false;
		}
		if (EntrySign != _1.EntrySign)
		{
			return false;
		}
		if (ActorSignId != _1.ActorSignId)
		{
			return false;
		}
		if (BgSignImageStr != _1.BgSignImageStr)
		{
			return false;
		}
		if (ScenePath != _1.ScenePath)
		{
			return false;
		}
		if (!MissionList_.Equals(_1.MissionList_))
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (ChallengeUnlockDescStrKey != _1.ChallengeUnlockDescStrKey)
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
		if (Desc.Length != 0)
		{
			num ^= Desc.GetHashCode();
		}
		if (StartTimeStr.Length != 0)
		{
			num ^= StartTimeStr.GetHashCode();
		}
		if (EndTimeStr.Length != 0)
		{
			num ^= EndTimeStr.GetHashCode();
		}
		if (RankCountTimeStr.Length != 0)
		{
			num ^= RankCountTimeStr.GetHashCode();
		}
		if (AwardAcceptEndTimeStr.Length != 0)
		{
			num ^= AwardAcceptEndTimeStr.GetHashCode();
		}
		if (EquipSeparatorType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			num ^= EquipSeparatorType.GetHashCode();
		}
		if (RewardCharResPath.Length != 0)
		{
			num ^= RewardCharResPath.GetHashCode();
		}
		num ^= NormalLevelList_.GetHashCode();
		if (DailySweepTime != 0)
		{
			num ^= DailySweepTime.GetHashCode();
		}
		if (ChallengeUnlockLevelID != 0)
		{
			num ^= ChallengeUnlockLevelID.GetHashCode();
		}
		if (StoreID != 0)
		{
			num ^= StoreID.GetHashCode();
		}
		num ^= LevelList_.GetHashCode();
		if (EntrySign != ActorSign.ActorSign_Unknow)
		{
			num ^= EntrySign.GetHashCode();
		}
		if (ActorSignId != ActorSign.ActorSign_Unknow)
		{
			num ^= ActorSignId.GetHashCode();
		}
		if (BgSignImageStr.Length != 0)
		{
			num ^= BgSignImageStr.GetHashCode();
		}
		if (ScenePath.Length != 0)
		{
			num ^= ScenePath.GetHashCode();
		}
		num ^= MissionList_.GetHashCode();
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (ChallengeUnlockDescStrKey.Length != 0)
		{
			num ^= ChallengeUnlockDescStrKey.GetHashCode();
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
		if (Desc.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(Desc);
		}
		if (StartTimeStr.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(StartTimeStr);
		}
		if (EndTimeStr.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(EndTimeStr);
		}
		if (RankCountTimeStr.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(RankCountTimeStr);
		}
		if (AwardAcceptEndTimeStr.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(AwardAcceptEndTimeStr);
		}
		if (EquipSeparatorType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			_1.WriteRawTag(64);
			_1.WriteEnum((int)EquipSeparatorType);
		}
		if (RewardCharResPath.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(RewardCharResPath);
		}
		NormalLevelList_.WriteTo(_1, _repeated_NormalLevelList_codec);
		if (DailySweepTime != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(DailySweepTime);
		}
		if (ChallengeUnlockLevelID != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(ChallengeUnlockLevelID);
		}
		if (StoreID != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(StoreID);
		}
		LevelList_.WriteTo(_1, _repeated_LevelList_codec);
		if (EntrySign != ActorSign.ActorSign_Unknow)
		{
			_1.WriteRawTag(120);
			_1.WriteEnum((int)EntrySign);
		}
		if (ActorSignId != ActorSign.ActorSign_Unknow)
		{
			_1.WriteRawTag(128, 1);
			_1.WriteEnum((int)ActorSignId);
		}
		if (BgSignImageStr.Length != 0)
		{
			_1.WriteRawTag(138, 1);
			_1.WriteString(BgSignImageStr);
		}
		if (ScenePath.Length != 0)
		{
			_1.WriteRawTag(146, 1);
			_1.WriteString(ScenePath);
		}
		MissionList_.WriteTo(_1, _repeated_MissionList_codec);
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(162, 1);
			_1.WriteString(NameStrKey);
		}
		if (ChallengeUnlockDescStrKey.Length != 0)
		{
			_1.WriteRawTag(170, 1);
			_1.WriteString(ChallengeUnlockDescStrKey);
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
		if (Desc.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Desc);
		}
		if (StartTimeStr.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(StartTimeStr);
		}
		if (EndTimeStr.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EndTimeStr);
		}
		if (RankCountTimeStr.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(RankCountTimeStr);
		}
		if (AwardAcceptEndTimeStr.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AwardAcceptEndTimeStr);
		}
		if (EquipSeparatorType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)EquipSeparatorType);
		}
		if (RewardCharResPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(RewardCharResPath);
		}
		num += NormalLevelList_.CalculateSize(_repeated_NormalLevelList_codec);
		if (DailySweepTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DailySweepTime);
		}
		if (ChallengeUnlockLevelID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChallengeUnlockLevelID);
		}
		if (StoreID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StoreID);
		}
		num += LevelList_.CalculateSize(_repeated_LevelList_codec);
		if (EntrySign != ActorSign.ActorSign_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)EntrySign);
		}
		if (ActorSignId != ActorSign.ActorSign_Unknow)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)ActorSignId);
		}
		if (BgSignImageStr.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(BgSignImageStr);
		}
		if (ScenePath.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(ScenePath);
		}
		num += MissionList_.CalculateSize(_repeated_MissionList_codec);
		if (NameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (ChallengeUnlockDescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(ChallengeUnlockDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBossChallengeExEntryInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Desc.Length != 0)
		{
			Desc = _1.Desc;
		}
		if (_1.StartTimeStr.Length != 0)
		{
			StartTimeStr = _1.StartTimeStr;
		}
		if (_1.EndTimeStr.Length != 0)
		{
			EndTimeStr = _1.EndTimeStr;
		}
		if (_1.RankCountTimeStr.Length != 0)
		{
			RankCountTimeStr = _1.RankCountTimeStr;
		}
		if (_1.AwardAcceptEndTimeStr.Length != 0)
		{
			AwardAcceptEndTimeStr = _1.AwardAcceptEndTimeStr;
		}
		if (_1.EquipSeparatorType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			EquipSeparatorType = _1.EquipSeparatorType;
		}
		if (_1.RewardCharResPath.Length != 0)
		{
			RewardCharResPath = _1.RewardCharResPath;
		}
		if (NormalLevelList_ == CommonFields.DefaultInts)
		{
			NormalLevelList_ = CommonFields.TempInts;
			NormalLevelList_.Add(_1.NormalLevelList_);
			if (NormalLevelList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				NormalLevelList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			NormalLevelList_.Add(_1.NormalLevelList_);
		}
		if (_1.DailySweepTime != 0)
		{
			DailySweepTime = _1.DailySweepTime;
		}
		if (_1.ChallengeUnlockLevelID != 0)
		{
			ChallengeUnlockLevelID = _1.ChallengeUnlockLevelID;
		}
		if (_1.StoreID != 0)
		{
			StoreID = _1.StoreID;
		}
		if (LevelList_ == CommonFields.DefaultInts)
		{
			LevelList_ = CommonFields.TempInts;
			LevelList_.Add(_1.LevelList_);
			if (LevelList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				LevelList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			LevelList_.Add(_1.LevelList_);
		}
		if (_1.EntrySign != ActorSign.ActorSign_Unknow)
		{
			EntrySign = _1.EntrySign;
		}
		if (_1.ActorSignId != ActorSign.ActorSign_Unknow)
		{
			ActorSignId = _1.ActorSignId;
		}
		if (_1.BgSignImageStr.Length != 0)
		{
			BgSignImageStr = _1.BgSignImageStr;
		}
		if (_1.ScenePath.Length != 0)
		{
			ScenePath = _1.ScenePath;
		}
		if (MissionList_ == CommonFields.DefaultInts)
		{
			MissionList_ = CommonFields.TempInts;
			MissionList_.Add(_1.MissionList_);
			if (MissionList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				MissionList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			MissionList_.Add(_1.MissionList_);
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.ChallengeUnlockDescStrKey.Length != 0)
		{
			ChallengeUnlockDescStrKey = _1.ChallengeUnlockDescStrKey;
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
				Desc = string.Intern(_1.ReadString());
				break;
			case 34u:
				StartTimeStr = string.Intern(_1.ReadString());
				break;
			case 42u:
				EndTimeStr = string.Intern(_1.ReadString());
				break;
			case 50u:
				RankCountTimeStr = string.Intern(_1.ReadString());
				break;
			case 58u:
				AwardAcceptEndTimeStr = string.Intern(_1.ReadString());
				break;
			case 64u:
				EquipSeparatorType_ = (EquipSeparatorType)_1.ReadEnum();
				break;
			case 74u:
				RewardCharResPath = string.Intern(_1.ReadString());
				break;
			case 80u:
			case 82u:
				if (NormalLevelList_ == CommonFields.DefaultInts)
				{
					NormalLevelList_ = CommonFields.TempInts;
					NormalLevelList_.AddEntriesFrom(_1, _repeated_NormalLevelList_codec);
					if (NormalLevelList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						NormalLevelList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					NormalLevelList_.AddEntriesFrom(_1, _repeated_NormalLevelList_codec);
				}
				break;
			case 88u:
				DailySweepTime = _1.ReadInt32();
				break;
			case 96u:
				ChallengeUnlockLevelID = _1.ReadInt32();
				break;
			case 104u:
				StoreID = _1.ReadInt32();
				break;
			case 112u:
			case 114u:
				if (LevelList_ == CommonFields.DefaultInts)
				{
					LevelList_ = CommonFields.TempInts;
					LevelList_.AddEntriesFrom(_1, _repeated_LevelList_codec);
					if (LevelList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						LevelList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					LevelList_.AddEntriesFrom(_1, _repeated_LevelList_codec);
				}
				break;
			case 120u:
				EntrySign_ = (ActorSign)_1.ReadEnum();
				break;
			case 128u:
				ActorSignId_ = (ActorSign)_1.ReadEnum();
				break;
			case 138u:
				BgSignImageStr = string.Intern(_1.ReadString());
				break;
			case 146u:
				ScenePath = string.Intern(_1.ReadString());
				break;
			case 152u:
			case 154u:
				if (MissionList_ == CommonFields.DefaultInts)
				{
					MissionList_ = CommonFields.TempInts;
					MissionList_.AddEntriesFrom(_1, _repeated_MissionList_codec);
					if (MissionList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						MissionList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					MissionList_.AddEntriesFrom(_1, _repeated_MissionList_codec);
				}
				break;
			case 162u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 170u:
				ChallengeUnlockDescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
