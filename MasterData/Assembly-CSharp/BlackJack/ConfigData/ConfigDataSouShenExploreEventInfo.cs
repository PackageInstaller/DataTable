using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSouShenExploreEventInfo : IMessage<ConfigDataSouShenExploreEventInfo>, IMessage, IEquatable<ConfigDataSouShenExploreEventInfo>, IDeepCloneable<ConfigDataSouShenExploreEventInfo>
{
	private static readonly MessageParser<ConfigDataSouShenExploreEventInfo> _parser = new MessageParser<ConfigDataSouShenExploreEventInfo>(() => new ConfigDataSouShenExploreEventInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int VersionTagFieldNumber = 3;

	private int VersionTag_;

	public const int UnlockConditionsFieldNumber = 4;

	private static readonly FieldCodec<SouShenExploreEventUnlockCondition> _repeated_UnlockConditions_codec = FieldCodec.ForMessage(34u, SouShenExploreEventUnlockCondition.Parser);

	private RepeatedField<SouShenExploreEventUnlockCondition> UnlockConditions_ = CommonFields.DefaultSouShenExploreEventUnlockConditions;

	public const int ActiveFixedTimeEventsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_ActiveFixedTimeEvents_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> ActiveFixedTimeEvents_ = CommonFields.DefaultInts;

	public const int IsFinishAfterFixedTimeFieldNumber = 6;

	private bool IsFinishAfterFixedTime_;

	public const int DisapperEventIdsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_DisapperEventIds_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> DisapperEventIds_ = CommonFields.DefaultInts;

	public const int AreaFieldNumber = 8;

	private int Area_;

	public const int TriggerTypeFieldNumber = 9;

	private SouShenExploreEventTriggerType TriggerType_;

	public const int Param1FieldNumber = 10;

	private int Param1_;

	public const int Param2FieldNumber = 11;

	private int Param2_;

	public const int Param3FieldNumber = 12;

	private int Param3_;

	public const int Param4FieldNumber = 13;

	private int Param4_;

	public const int IsMasterFieldNumber = 14;

	private bool IsMaster_;

	public const int RewardFieldNumber = 15;

	private int Reward_;

	public const int CostDayPeriodsFieldNumber = 16;

	private int CostDayPeriods_;

	public const int DialogBeforeIdFieldNumber = 17;

	private int DialogBeforeId_;

	public const int DialogAfterIdFieldNumber = 18;

	private int DialogAfterId_;

	public const int BubbleResPathFieldNumber = 19;

	private string BubbleResPath_ = "";

	public const int ActorResPathFieldNumber = 20;

	private string ActorResPath_ = "";

	public const int SortIdFieldNumber = 21;

	private int SortId_;

	public const int NameStrKeyFieldNumber = 22;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSouShenExploreEventInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSouShenExploreEventInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int VersionTag
	{
		get
		{
			return VersionTag_;
		}
		set
		{
			VersionTag_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<SouShenExploreEventUnlockCondition> UnlockConditions => UnlockConditions_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ActiveFixedTimeEvents => ActiveFixedTimeEvents_;

	[DebuggerNonUserCode]
	public bool IsFinishAfterFixedTime
	{
		get
		{
			return IsFinishAfterFixedTime_;
		}
		set
		{
			IsFinishAfterFixedTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> DisapperEventIds => DisapperEventIds_;

	[DebuggerNonUserCode]
	public int Area
	{
		get
		{
			return Area_;
		}
		set
		{
			Area_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SouShenExploreEventTriggerType TriggerType
	{
		get
		{
			return TriggerType_;
		}
		set
		{
			TriggerType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Param1
	{
		get
		{
			return Param1_;
		}
		set
		{
			Param1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Param2
	{
		get
		{
			return Param2_;
		}
		set
		{
			Param2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Param3
	{
		get
		{
			return Param3_;
		}
		set
		{
			Param3_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Param4
	{
		get
		{
			return Param4_;
		}
		set
		{
			Param4_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsMaster
	{
		get
		{
			return IsMaster_;
		}
		set
		{
			IsMaster_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Reward
	{
		get
		{
			return Reward_;
		}
		set
		{
			Reward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CostDayPeriods
	{
		get
		{
			return CostDayPeriods_;
		}
		set
		{
			CostDayPeriods_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DialogBeforeId
	{
		get
		{
			return DialogBeforeId_;
		}
		set
		{
			DialogBeforeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DialogAfterId
	{
		get
		{
			return DialogAfterId_;
		}
		set
		{
			DialogAfterId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string BubbleResPath
	{
		get
		{
			return BubbleResPath_;
		}
		set
		{
			BubbleResPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ActorResPath
	{
		get
		{
			return ActorResPath_;
		}
		set
		{
			ActorResPath_ = ProtoPreconditions.CheckNotNull(value, "value");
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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

	public bool IsBattleEvent()
	{
		if (TriggerType != SouShenExploreEventTriggerType.SouShenExploreEventTriggerType_BattleNormal && TriggerType != SouShenExploreEventTriggerType.SouShenExploreEventTriggerType_BattleMonsterRefiner)
		{
			return TriggerType == SouShenExploreEventTriggerType.SouShenExploreEventTriggerType_BattleBoss;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenExploreEventInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenExploreEventInfo(ConfigDataSouShenExploreEventInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		VersionTag_ = p1.VersionTag_;
		UnlockConditions_ = p1.UnlockConditions_.Clone();
		ActiveFixedTimeEvents_ = p1.ActiveFixedTimeEvents_.Clone();
		IsFinishAfterFixedTime_ = p1.IsFinishAfterFixedTime_;
		DisapperEventIds_ = p1.DisapperEventIds_.Clone();
		Area_ = p1.Area_;
		TriggerType_ = p1.TriggerType_;
		Param1_ = p1.Param1_;
		Param2_ = p1.Param2_;
		Param3_ = p1.Param3_;
		Param4_ = p1.Param4_;
		IsMaster_ = p1.IsMaster_;
		Reward_ = p1.Reward_;
		CostDayPeriods_ = p1.CostDayPeriods_;
		DialogBeforeId_ = p1.DialogBeforeId_;
		DialogAfterId_ = p1.DialogAfterId_;
		BubbleResPath_ = p1.BubbleResPath_;
		ActorResPath_ = p1.ActorResPath_;
		SortId_ = p1.SortId_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenExploreEventInfo Clone()
	{
		return new ConfigDataSouShenExploreEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSouShenExploreEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSouShenExploreEventInfo p1)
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
		if (VersionTag != p1.VersionTag)
		{
			return false;
		}
		if (!UnlockConditions_.Equals(p1.UnlockConditions_))
		{
			return false;
		}
		if (!ActiveFixedTimeEvents_.Equals(p1.ActiveFixedTimeEvents_))
		{
			return false;
		}
		if (IsFinishAfterFixedTime != p1.IsFinishAfterFixedTime)
		{
			return false;
		}
		if (!DisapperEventIds_.Equals(p1.DisapperEventIds_))
		{
			return false;
		}
		if (Area != p1.Area)
		{
			return false;
		}
		if (TriggerType != p1.TriggerType)
		{
			return false;
		}
		if (Param1 != p1.Param1)
		{
			return false;
		}
		if (Param2 != p1.Param2)
		{
			return false;
		}
		if (Param3 != p1.Param3)
		{
			return false;
		}
		if (Param4 != p1.Param4)
		{
			return false;
		}
		if (IsMaster != p1.IsMaster)
		{
			return false;
		}
		if (Reward != p1.Reward)
		{
			return false;
		}
		if (CostDayPeriods != p1.CostDayPeriods)
		{
			return false;
		}
		if (DialogBeforeId != p1.DialogBeforeId)
		{
			return false;
		}
		if (DialogAfterId != p1.DialogAfterId)
		{
			return false;
		}
		if (BubbleResPath != p1.BubbleResPath)
		{
			return false;
		}
		if (ActorResPath != p1.ActorResPath)
		{
			return false;
		}
		if (SortId != p1.SortId)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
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
		if (VersionTag != 0)
		{
			num ^= VersionTag.GetHashCode();
		}
		num ^= UnlockConditions_.GetHashCode();
		num ^= ActiveFixedTimeEvents_.GetHashCode();
		if (IsFinishAfterFixedTime)
		{
			num ^= IsFinishAfterFixedTime.GetHashCode();
		}
		num ^= DisapperEventIds_.GetHashCode();
		if (Area != 0)
		{
			num ^= Area.GetHashCode();
		}
		if (TriggerType != SouShenExploreEventTriggerType.SouShenExploreEventTriggerType_None)
		{
			num ^= TriggerType.GetHashCode();
		}
		if (Param1 != 0)
		{
			num ^= Param1.GetHashCode();
		}
		if (Param2 != 0)
		{
			num ^= Param2.GetHashCode();
		}
		if (Param3 != 0)
		{
			num ^= Param3.GetHashCode();
		}
		if (Param4 != 0)
		{
			num ^= Param4.GetHashCode();
		}
		if (IsMaster)
		{
			num ^= IsMaster.GetHashCode();
		}
		if (Reward != 0)
		{
			num ^= Reward.GetHashCode();
		}
		if (CostDayPeriods != 0)
		{
			num ^= CostDayPeriods.GetHashCode();
		}
		if (DialogBeforeId != 0)
		{
			num ^= DialogBeforeId.GetHashCode();
		}
		if (DialogAfterId != 0)
		{
			num ^= DialogAfterId.GetHashCode();
		}
		if (BubbleResPath.Length != 0)
		{
			num ^= BubbleResPath.GetHashCode();
		}
		if (ActorResPath.Length != 0)
		{
			num ^= ActorResPath.GetHashCode();
		}
		if (SortId != 0)
		{
			num ^= SortId.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
		if (VersionTag != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(VersionTag);
		}
		UnlockConditions_.WriteTo(p1, _repeated_UnlockConditions_codec);
		ActiveFixedTimeEvents_.WriteTo(p1, _repeated_ActiveFixedTimeEvents_codec);
		if (IsFinishAfterFixedTime)
		{
			p1.WriteRawTag(48);
			p1.WriteBool(IsFinishAfterFixedTime);
		}
		DisapperEventIds_.WriteTo(p1, _repeated_DisapperEventIds_codec);
		if (Area != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(Area);
		}
		if (TriggerType != SouShenExploreEventTriggerType.SouShenExploreEventTriggerType_None)
		{
			p1.WriteRawTag(72);
			p1.WriteEnum((int)TriggerType);
		}
		if (Param1 != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(Param1);
		}
		if (Param2 != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(Param2);
		}
		if (Param3 != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(Param3);
		}
		if (Param4 != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(Param4);
		}
		if (IsMaster)
		{
			p1.WriteRawTag(112);
			p1.WriteBool(IsMaster);
		}
		if (Reward != 0)
		{
			p1.WriteRawTag(120);
			p1.WriteInt32(Reward);
		}
		if (CostDayPeriods != 0)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteInt32(CostDayPeriods);
		}
		if (DialogBeforeId != 0)
		{
			p1.WriteRawTag(136, 1);
			p1.WriteInt32(DialogBeforeId);
		}
		if (DialogAfterId != 0)
		{
			p1.WriteRawTag(144, 1);
			p1.WriteInt32(DialogAfterId);
		}
		if (BubbleResPath.Length != 0)
		{
			p1.WriteRawTag(154, 1);
			p1.WriteString(BubbleResPath);
		}
		if (ActorResPath.Length != 0)
		{
			p1.WriteRawTag(162, 1);
			p1.WriteString(ActorResPath);
		}
		if (SortId != 0)
		{
			p1.WriteRawTag(168, 1);
			p1.WriteInt32(SortId);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(178, 1);
			p1.WriteString(NameStrKey);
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
		if (VersionTag != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(VersionTag);
		}
		num += UnlockConditions_.CalculateSize(_repeated_UnlockConditions_codec);
		num += ActiveFixedTimeEvents_.CalculateSize(_repeated_ActiveFixedTimeEvents_codec);
		if (IsFinishAfterFixedTime)
		{
			num += 2;
		}
		num += DisapperEventIds_.CalculateSize(_repeated_DisapperEventIds_codec);
		if (Area != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Area);
		}
		if (TriggerType != SouShenExploreEventTriggerType.SouShenExploreEventTriggerType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)TriggerType);
		}
		if (Param1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Param1);
		}
		if (Param2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Param2);
		}
		if (Param3 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Param3);
		}
		if (Param4 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Param4);
		}
		if (IsMaster)
		{
			num += 2;
		}
		if (Reward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Reward);
		}
		if (CostDayPeriods != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CostDayPeriods);
		}
		if (DialogBeforeId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DialogBeforeId);
		}
		if (DialogAfterId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DialogAfterId);
		}
		if (BubbleResPath.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(BubbleResPath);
		}
		if (ActorResPath.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(ActorResPath);
		}
		if (SortId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SortId);
		}
		if (NameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSouShenExploreEventInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.VersionTag != 0)
		{
			VersionTag = p1.VersionTag;
		}
		if (UnlockConditions_ == CommonFields.DefaultSouShenExploreEventUnlockConditions)
		{
			UnlockConditions_ = CommonFields.TempSouShenExploreEventUnlockConditions;
			UnlockConditions_.Add(p1.UnlockConditions_);
			if (UnlockConditions_.Count != 0)
			{
				CommonFields.TempSouShenExploreEventUnlockConditions = new RepeatedField<SouShenExploreEventUnlockCondition>();
			}
			else
			{
				UnlockConditions_ = CommonFields.DefaultSouShenExploreEventUnlockConditions;
			}
		}
		else
		{
			UnlockConditions_.Add(p1.UnlockConditions_);
		}
		if (ActiveFixedTimeEvents_ == CommonFields.DefaultInts)
		{
			ActiveFixedTimeEvents_ = CommonFields.TempInts;
			ActiveFixedTimeEvents_.Add(p1.ActiveFixedTimeEvents_);
			if (ActiveFixedTimeEvents_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ActiveFixedTimeEvents_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ActiveFixedTimeEvents_.Add(p1.ActiveFixedTimeEvents_);
		}
		if (p1.IsFinishAfterFixedTime)
		{
			IsFinishAfterFixedTime = p1.IsFinishAfterFixedTime;
		}
		if (DisapperEventIds_ == CommonFields.DefaultInts)
		{
			DisapperEventIds_ = CommonFields.TempInts;
			DisapperEventIds_.Add(p1.DisapperEventIds_);
			if (DisapperEventIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				DisapperEventIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			DisapperEventIds_.Add(p1.DisapperEventIds_);
		}
		if (p1.Area != 0)
		{
			Area = p1.Area;
		}
		if (p1.TriggerType != SouShenExploreEventTriggerType.SouShenExploreEventTriggerType_None)
		{
			TriggerType = p1.TriggerType;
		}
		if (p1.Param1 != 0)
		{
			Param1 = p1.Param1;
		}
		if (p1.Param2 != 0)
		{
			Param2 = p1.Param2;
		}
		if (p1.Param3 != 0)
		{
			Param3 = p1.Param3;
		}
		if (p1.Param4 != 0)
		{
			Param4 = p1.Param4;
		}
		if (p1.IsMaster)
		{
			IsMaster = p1.IsMaster;
		}
		if (p1.Reward != 0)
		{
			Reward = p1.Reward;
		}
		if (p1.CostDayPeriods != 0)
		{
			CostDayPeriods = p1.CostDayPeriods;
		}
		if (p1.DialogBeforeId != 0)
		{
			DialogBeforeId = p1.DialogBeforeId;
		}
		if (p1.DialogAfterId != 0)
		{
			DialogAfterId = p1.DialogAfterId;
		}
		if (p1.BubbleResPath.Length != 0)
		{
			BubbleResPath = p1.BubbleResPath;
		}
		if (p1.ActorResPath.Length != 0)
		{
			ActorResPath = p1.ActorResPath;
		}
		if (p1.SortId != 0)
		{
			SortId = p1.SortId;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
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
				VersionTag = p1.ReadInt32();
				break;
			case 34u:
				if (UnlockConditions_ == CommonFields.DefaultSouShenExploreEventUnlockConditions)
				{
					UnlockConditions_ = CommonFields.TempSouShenExploreEventUnlockConditions;
					UnlockConditions_.AddEntriesFrom(p1, _repeated_UnlockConditions_codec);
					if (UnlockConditions_.Count != 0)
					{
						CommonFields.TempSouShenExploreEventUnlockConditions = new RepeatedField<SouShenExploreEventUnlockCondition>();
					}
					else
					{
						UnlockConditions_ = CommonFields.DefaultSouShenExploreEventUnlockConditions;
					}
				}
				else
				{
					UnlockConditions_.AddEntriesFrom(p1, _repeated_UnlockConditions_codec);
				}
				break;
			case 40u:
			case 42u:
				if (ActiveFixedTimeEvents_ == CommonFields.DefaultInts)
				{
					ActiveFixedTimeEvents_ = CommonFields.TempInts;
					ActiveFixedTimeEvents_.AddEntriesFrom(p1, _repeated_ActiveFixedTimeEvents_codec);
					if (ActiveFixedTimeEvents_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ActiveFixedTimeEvents_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ActiveFixedTimeEvents_.AddEntriesFrom(p1, _repeated_ActiveFixedTimeEvents_codec);
				}
				break;
			case 48u:
				IsFinishAfterFixedTime = p1.ReadBool();
				break;
			case 56u:
			case 58u:
				if (DisapperEventIds_ == CommonFields.DefaultInts)
				{
					DisapperEventIds_ = CommonFields.TempInts;
					DisapperEventIds_.AddEntriesFrom(p1, _repeated_DisapperEventIds_codec);
					if (DisapperEventIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						DisapperEventIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					DisapperEventIds_.AddEntriesFrom(p1, _repeated_DisapperEventIds_codec);
				}
				break;
			case 64u:
				Area = p1.ReadInt32();
				break;
			case 72u:
				TriggerType_ = (SouShenExploreEventTriggerType)p1.ReadEnum();
				break;
			case 80u:
				Param1 = p1.ReadInt32();
				break;
			case 88u:
				Param2 = p1.ReadInt32();
				break;
			case 96u:
				Param3 = p1.ReadInt32();
				break;
			case 104u:
				Param4 = p1.ReadInt32();
				break;
			case 112u:
				IsMaster = p1.ReadBool();
				break;
			case 120u:
				Reward = p1.ReadInt32();
				break;
			case 128u:
				CostDayPeriods = p1.ReadInt32();
				break;
			case 136u:
				DialogBeforeId = p1.ReadInt32();
				break;
			case 144u:
				DialogAfterId = p1.ReadInt32();
				break;
			case 154u:
				BubbleResPath = string.Intern(p1.ReadString());
				break;
			case 162u:
				ActorResPath = string.Intern(p1.ReadString());
				break;
			case 168u:
				SortId = p1.ReadInt32();
				break;
			case 178u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
