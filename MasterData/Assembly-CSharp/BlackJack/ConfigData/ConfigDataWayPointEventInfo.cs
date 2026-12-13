using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataWayPointEventInfo : IMessage<ConfigDataWayPointEventInfo>, IMessage, IEquatable<ConfigDataWayPointEventInfo>, IDeepCloneable<ConfigDataWayPointEventInfo>
{
	public int BattleSceneId;

	private static readonly MessageParser<ConfigDataWayPointEventInfo> _parser = new MessageParser<ConfigDataWayPointEventInfo>(() => new ConfigDataWayPointEventInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int VersionTagFieldNumber = 3;

	private int VersionTag_;

	public const int EventTypeFieldNumber = 4;

	private WayPointEventType EventType_;

	public const int FuncTypeFieldNumber = 5;

	private WayPointEventFuncType FuncType_;

	public const int FuncTypeParamFieldNumber = 6;

	private int FuncTypeParam_;

	public const int FuncTypeParam2FieldNumber = 7;

	private int FuncTypeParam2_;

	public const int EventShowTypeFieldNumber = 8;

	private WayPointEventShowType EventShowType_;

	public const int WayPointIdsFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_WayPointIds_codec = FieldCodec.ForInt32(74u);

	private RepeatedField<int> WayPointIds_ = CommonFields.DefaultInts;

	public const int CharImageIdFieldNumber = 10;

	private int CharImageId_;

	public const int MotionNameFieldNumber = 11;

	private string MotionName_ = "";

	public const int EmotionNameFieldNumber = 12;

	private string EmotionName_ = "";

	public const int ModelFieldNumber = 13;

	private string Model_ = "";

	public const int CharIdFieldNumber = 14;

	private int CharId_;

	public const int MapIconFieldNumber = 15;

	private string MapIcon_ = "";

	public const int MapIconYFieldNumber = 16;

	private int MapIconY_;

	public const int TipIconFieldNumber = 17;

	private string TipIcon_ = "";

	public const int TipIconYFieldNumber = 18;

	private int TipIconY_;

	public const int ItemIconFieldNumber = 19;

	private string ItemIcon_ = "";

	public const int IsDangerFieldNumber = 20;

	private bool IsDanger_;

	public const int IsTreasureFieldNumber = 21;

	private bool IsTreasure_;

	public const int DialogEventFieldNumber = 22;

	private int DialogEvent_;

	public const int DialogBeforeIdFieldNumber = 23;

	private int DialogBeforeId_;

	public const int DialogAfterIdFieldNumber = 24;

	private int DialogAfterId_;

	public const int CutInVideoIdBeforeFieldNumber = 25;

	private int CutInVideoIdBefore_;

	public const int CutInVideoIdFieldNumber = 26;

	private int CutInVideoId_;

	public const int DisplayConditionFieldNumber = 27;

	private static readonly FieldCodec<ConditionInfo> _repeated_DisplayCondition_codec = FieldCodec.ForMessage(218u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> DisplayCondition_ = CommonFields.DefaultConditionInfos;

	public const int UnlockConditionFieldNumber = 28;

	private static readonly FieldCodec<ConditionInfo> _repeated_UnlockCondition_codec = FieldCodec.ForMessage(226u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> UnlockCondition_ = CommonFields.DefaultConditionInfos;

	public const int DisappearConditionFieldNumber = 29;

	private static readonly FieldCodec<ConditionInfo> _repeated_DisappearCondition_codec = FieldCodec.ForMessage(234u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> DisappearCondition_ = CommonFields.DefaultConditionInfos;

	public const int FirstPlayerExpRewardFieldNumber = 30;

	private int FirstPlayerExpReward_;

	public const int PlayerExpRewardFieldNumber = 31;

	private int PlayerExpReward_;

	public const int FirstCharacterExpRewardFieldNumber = 32;

	private int FirstCharacterExpReward_;

	public const int CharacterExpRewardFieldNumber = 33;

	private int CharacterExpReward_;

	public const int FirstEnergySuccessFieldNumber = 34;

	private int FirstEnergySuccess_;

	public const int EnergySuccessFieldNumber = 35;

	private int EnergySuccess_;

	public const int EnergyFailFieldNumber = 36;

	private int EnergyFail_;

	public const int FirstRewardDropIdFieldNumber = 37;

	private int FirstRewardDropId_;

	public const int RewardDropIdFieldNumber = 38;

	private int RewardDropId_;

	public const int ToCampFieldNumber = 39;

	private bool ToCamp_;

	public const int CombatIdleFieldNumber = 40;

	private bool CombatIdle_;

	public const int DisplayShowStateIdFieldNumber = 41;

	private int DisplayShowStateId_;

	public const int UnLockShowStateIdFieldNumber = 42;

	private int UnLockShowStateId_;

	public const int CompleteShowStateIdFieldNumber = 43;

	private int CompleteShowStateId_;

	public const int FindPathSkipFieldNumber = 44;

	private bool FindPathSkip_;

	public const int CompleteBackToWorldFieldNumber = 45;

	private bool CompleteBackToWorld_;

	public const int WinBuffIdFieldNumber = 46;

	private int WinBuffId_;

	public const int ShowStageCharIdFieldNumber = 47;

	private static readonly FieldCodec<int> _repeated_ShowStageCharId_codec = FieldCodec.ForInt32(378u);

	private RepeatedField<int> ShowStageCharId_ = CommonFields.DefaultInts;

	public const int NameStrKeyFieldNumber = 48;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 49;

	private string DescStrKey_ = "";

	public List<ConfigDataRandomEventCategoryInfo> RandomEventCategoryInfo { get; set; }

	public List<ConfigDataWayPointEventGroupInfo> Groups { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataWayPointEventInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataWayPointEventInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public WayPointEventType EventType
	{
		get
		{
			return EventType_;
		}
		set
		{
			EventType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public WayPointEventFuncType FuncType
	{
		get
		{
			return FuncType_;
		}
		set
		{
			FuncType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FuncTypeParam
	{
		get
		{
			return FuncTypeParam_;
		}
		set
		{
			FuncTypeParam_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FuncTypeParam2
	{
		get
		{
			return FuncTypeParam2_;
		}
		set
		{
			FuncTypeParam2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public WayPointEventShowType EventShowType
	{
		get
		{
			return EventShowType_;
		}
		set
		{
			EventShowType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> WayPointIds => WayPointIds_;

	[DebuggerNonUserCode]
	public int CharImageId
	{
		get
		{
			return CharImageId_;
		}
		set
		{
			CharImageId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string MotionName
	{
		get
		{
			return MotionName_;
		}
		set
		{
			MotionName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string EmotionName
	{
		get
		{
			return EmotionName_;
		}
		set
		{
			EmotionName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Model
	{
		get
		{
			return Model_;
		}
		set
		{
			Model_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string MapIcon
	{
		get
		{
			return MapIcon_;
		}
		set
		{
			MapIcon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int MapIconY
	{
		get
		{
			return MapIconY_;
		}
		set
		{
			MapIconY_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string TipIcon
	{
		get
		{
			return TipIcon_;
		}
		set
		{
			TipIcon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int TipIconY
	{
		get
		{
			return TipIconY_;
		}
		set
		{
			TipIconY_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string ItemIcon
	{
		get
		{
			return ItemIcon_;
		}
		set
		{
			ItemIcon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool IsDanger
	{
		get
		{
			return IsDanger_;
		}
		set
		{
			IsDanger_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsTreasure
	{
		get
		{
			return IsTreasure_;
		}
		set
		{
			IsTreasure_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DialogEvent
	{
		get
		{
			return DialogEvent_;
		}
		set
		{
			DialogEvent_ = value;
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
	public int CutInVideoIdBefore
	{
		get
		{
			return CutInVideoIdBefore_;
		}
		set
		{
			CutInVideoIdBefore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CutInVideoId
	{
		get
		{
			return CutInVideoId_;
		}
		set
		{
			CutInVideoId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> DisplayCondition => DisplayCondition_;

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> UnlockCondition => UnlockCondition_;

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> DisappearCondition => DisappearCondition_;

	[DebuggerNonUserCode]
	public int FirstPlayerExpReward
	{
		get
		{
			return FirstPlayerExpReward_;
		}
		set
		{
			FirstPlayerExpReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PlayerExpReward
	{
		get
		{
			return PlayerExpReward_;
		}
		set
		{
			PlayerExpReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FirstCharacterExpReward
	{
		get
		{
			return FirstCharacterExpReward_;
		}
		set
		{
			FirstCharacterExpReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharacterExpReward
	{
		get
		{
			return CharacterExpReward_;
		}
		set
		{
			CharacterExpReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FirstEnergySuccess
	{
		get
		{
			return FirstEnergySuccess_;
		}
		set
		{
			FirstEnergySuccess_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EnergySuccess
	{
		get
		{
			return EnergySuccess_;
		}
		set
		{
			EnergySuccess_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EnergyFail
	{
		get
		{
			return EnergyFail_;
		}
		set
		{
			EnergyFail_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FirstRewardDropId
	{
		get
		{
			return FirstRewardDropId_;
		}
		set
		{
			FirstRewardDropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RewardDropId
	{
		get
		{
			return RewardDropId_;
		}
		set
		{
			RewardDropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool ToCamp
	{
		get
		{
			return ToCamp_;
		}
		set
		{
			ToCamp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool CombatIdle
	{
		get
		{
			return CombatIdle_;
		}
		set
		{
			CombatIdle_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DisplayShowStateId
	{
		get
		{
			return DisplayShowStateId_;
		}
		set
		{
			DisplayShowStateId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UnLockShowStateId
	{
		get
		{
			return UnLockShowStateId_;
		}
		set
		{
			UnLockShowStateId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CompleteShowStateId
	{
		get
		{
			return CompleteShowStateId_;
		}
		set
		{
			CompleteShowStateId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool FindPathSkip
	{
		get
		{
			return FindPathSkip_;
		}
		set
		{
			FindPathSkip_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool CompleteBackToWorld
	{
		get
		{
			return CompleteBackToWorld_;
		}
		set
		{
			CompleteBackToWorld_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WinBuffId
	{
		get
		{
			return WinBuffId_;
		}
		set
		{
			WinBuffId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ShowStageCharId => ShowStageCharId_;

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

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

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

	public string Desc => ConfigDataUtils._0024kGb(DescStrKey);

	public int GetWayPointId()
	{
		if (EventType == WayPointEventType.WayPointEventType_Fortuitous || WayPointIds.Count == 0)
		{
			return 0;
		}
		return WayPointIds.get_Item(0);
	}

	[DebuggerNonUserCode]
	public ConfigDataWayPointEventInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataWayPointEventInfo(ConfigDataWayPointEventInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		VersionTag_ = _1.VersionTag_;
		EventType_ = _1.EventType_;
		FuncType_ = _1.FuncType_;
		FuncTypeParam_ = _1.FuncTypeParam_;
		FuncTypeParam2_ = _1.FuncTypeParam2_;
		EventShowType_ = _1.EventShowType_;
		WayPointIds_ = _1.WayPointIds_.Clone();
		CharImageId_ = _1.CharImageId_;
		MotionName_ = _1.MotionName_;
		EmotionName_ = _1.EmotionName_;
		Model_ = _1.Model_;
		CharId_ = _1.CharId_;
		MapIcon_ = _1.MapIcon_;
		MapIconY_ = _1.MapIconY_;
		TipIcon_ = _1.TipIcon_;
		TipIconY_ = _1.TipIconY_;
		ItemIcon_ = _1.ItemIcon_;
		IsDanger_ = _1.IsDanger_;
		IsTreasure_ = _1.IsTreasure_;
		DialogEvent_ = _1.DialogEvent_;
		DialogBeforeId_ = _1.DialogBeforeId_;
		DialogAfterId_ = _1.DialogAfterId_;
		CutInVideoIdBefore_ = _1.CutInVideoIdBefore_;
		CutInVideoId_ = _1.CutInVideoId_;
		DisplayCondition_ = _1.DisplayCondition_.Clone();
		UnlockCondition_ = _1.UnlockCondition_.Clone();
		DisappearCondition_ = _1.DisappearCondition_.Clone();
		FirstPlayerExpReward_ = _1.FirstPlayerExpReward_;
		PlayerExpReward_ = _1.PlayerExpReward_;
		FirstCharacterExpReward_ = _1.FirstCharacterExpReward_;
		CharacterExpReward_ = _1.CharacterExpReward_;
		FirstEnergySuccess_ = _1.FirstEnergySuccess_;
		EnergySuccess_ = _1.EnergySuccess_;
		EnergyFail_ = _1.EnergyFail_;
		FirstRewardDropId_ = _1.FirstRewardDropId_;
		RewardDropId_ = _1.RewardDropId_;
		ToCamp_ = _1.ToCamp_;
		CombatIdle_ = _1.CombatIdle_;
		DisplayShowStateId_ = _1.DisplayShowStateId_;
		UnLockShowStateId_ = _1.UnLockShowStateId_;
		CompleteShowStateId_ = _1.CompleteShowStateId_;
		FindPathSkip_ = _1.FindPathSkip_;
		CompleteBackToWorld_ = _1.CompleteBackToWorld_;
		WinBuffId_ = _1.WinBuffId_;
		ShowStageCharId_ = _1.ShowStageCharId_.Clone();
		NameStrKey_ = _1.NameStrKey_;
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataWayPointEventInfo Clone()
	{
		return new ConfigDataWayPointEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataWayPointEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataWayPointEventInfo _1)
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
		if (VersionTag != _1.VersionTag)
		{
			return false;
		}
		if (EventType != _1.EventType)
		{
			return false;
		}
		if (FuncType != _1.FuncType)
		{
			return false;
		}
		if (FuncTypeParam != _1.FuncTypeParam)
		{
			return false;
		}
		if (FuncTypeParam2 != _1.FuncTypeParam2)
		{
			return false;
		}
		if (EventShowType != _1.EventShowType)
		{
			return false;
		}
		if (!WayPointIds_.Equals(_1.WayPointIds_))
		{
			return false;
		}
		if (CharImageId != _1.CharImageId)
		{
			return false;
		}
		if (MotionName != _1.MotionName)
		{
			return false;
		}
		if (EmotionName != _1.EmotionName)
		{
			return false;
		}
		if (Model != _1.Model)
		{
			return false;
		}
		if (CharId != _1.CharId)
		{
			return false;
		}
		if (MapIcon != _1.MapIcon)
		{
			return false;
		}
		if (MapIconY != _1.MapIconY)
		{
			return false;
		}
		if (TipIcon != _1.TipIcon)
		{
			return false;
		}
		if (TipIconY != _1.TipIconY)
		{
			return false;
		}
		if (ItemIcon != _1.ItemIcon)
		{
			return false;
		}
		if (IsDanger != _1.IsDanger)
		{
			return false;
		}
		if (IsTreasure != _1.IsTreasure)
		{
			return false;
		}
		if (DialogEvent != _1.DialogEvent)
		{
			return false;
		}
		if (DialogBeforeId != _1.DialogBeforeId)
		{
			return false;
		}
		if (DialogAfterId != _1.DialogAfterId)
		{
			return false;
		}
		if (CutInVideoIdBefore != _1.CutInVideoIdBefore)
		{
			return false;
		}
		if (CutInVideoId != _1.CutInVideoId)
		{
			return false;
		}
		if (!DisplayCondition_.Equals(_1.DisplayCondition_))
		{
			return false;
		}
		if (!UnlockCondition_.Equals(_1.UnlockCondition_))
		{
			return false;
		}
		if (!DisappearCondition_.Equals(_1.DisappearCondition_))
		{
			return false;
		}
		if (FirstPlayerExpReward != _1.FirstPlayerExpReward)
		{
			return false;
		}
		if (PlayerExpReward != _1.PlayerExpReward)
		{
			return false;
		}
		if (FirstCharacterExpReward != _1.FirstCharacterExpReward)
		{
			return false;
		}
		if (CharacterExpReward != _1.CharacterExpReward)
		{
			return false;
		}
		if (FirstEnergySuccess != _1.FirstEnergySuccess)
		{
			return false;
		}
		if (EnergySuccess != _1.EnergySuccess)
		{
			return false;
		}
		if (EnergyFail != _1.EnergyFail)
		{
			return false;
		}
		if (FirstRewardDropId != _1.FirstRewardDropId)
		{
			return false;
		}
		if (RewardDropId != _1.RewardDropId)
		{
			return false;
		}
		if (ToCamp != _1.ToCamp)
		{
			return false;
		}
		if (CombatIdle != _1.CombatIdle)
		{
			return false;
		}
		if (DisplayShowStateId != _1.DisplayShowStateId)
		{
			return false;
		}
		if (UnLockShowStateId != _1.UnLockShowStateId)
		{
			return false;
		}
		if (CompleteShowStateId != _1.CompleteShowStateId)
		{
			return false;
		}
		if (FindPathSkip != _1.FindPathSkip)
		{
			return false;
		}
		if (CompleteBackToWorld != _1.CompleteBackToWorld)
		{
			return false;
		}
		if (WinBuffId != _1.WinBuffId)
		{
			return false;
		}
		if (!ShowStageCharId_.Equals(_1.ShowStageCharId_))
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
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
		if (VersionTag != 0)
		{
			num ^= VersionTag.GetHashCode();
		}
		if (EventType != WayPointEventType.WayPointEventType_Unknow)
		{
			num ^= EventType.GetHashCode();
		}
		if (FuncType != WayPointEventFuncType.WayPointEventFuncType_Unknow)
		{
			num ^= FuncType.GetHashCode();
		}
		if (FuncTypeParam != 0)
		{
			num ^= FuncTypeParam.GetHashCode();
		}
		if (FuncTypeParam2 != 0)
		{
			num ^= FuncTypeParam2.GetHashCode();
		}
		if (EventShowType != WayPointEventShowType.WayPointEventShowType_UnKnown)
		{
			num ^= EventShowType.GetHashCode();
		}
		num ^= WayPointIds_.GetHashCode();
		if (CharImageId != 0)
		{
			num ^= CharImageId.GetHashCode();
		}
		if (MotionName.Length != 0)
		{
			num ^= MotionName.GetHashCode();
		}
		if (EmotionName.Length != 0)
		{
			num ^= EmotionName.GetHashCode();
		}
		if (Model.Length != 0)
		{
			num ^= Model.GetHashCode();
		}
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (MapIcon.Length != 0)
		{
			num ^= MapIcon.GetHashCode();
		}
		if (MapIconY != 0)
		{
			num ^= MapIconY.GetHashCode();
		}
		if (TipIcon.Length != 0)
		{
			num ^= TipIcon.GetHashCode();
		}
		if (TipIconY != 0)
		{
			num ^= TipIconY.GetHashCode();
		}
		if (ItemIcon.Length != 0)
		{
			num ^= ItemIcon.GetHashCode();
		}
		if (IsDanger)
		{
			num ^= IsDanger.GetHashCode();
		}
		if (IsTreasure)
		{
			num ^= IsTreasure.GetHashCode();
		}
		if (DialogEvent != 0)
		{
			num ^= DialogEvent.GetHashCode();
		}
		if (DialogBeforeId != 0)
		{
			num ^= DialogBeforeId.GetHashCode();
		}
		if (DialogAfterId != 0)
		{
			num ^= DialogAfterId.GetHashCode();
		}
		if (CutInVideoIdBefore != 0)
		{
			num ^= CutInVideoIdBefore.GetHashCode();
		}
		if (CutInVideoId != 0)
		{
			num ^= CutInVideoId.GetHashCode();
		}
		num ^= DisplayCondition_.GetHashCode();
		num ^= UnlockCondition_.GetHashCode();
		num ^= DisappearCondition_.GetHashCode();
		if (FirstPlayerExpReward != 0)
		{
			num ^= FirstPlayerExpReward.GetHashCode();
		}
		if (PlayerExpReward != 0)
		{
			num ^= PlayerExpReward.GetHashCode();
		}
		if (FirstCharacterExpReward != 0)
		{
			num ^= FirstCharacterExpReward.GetHashCode();
		}
		if (CharacterExpReward != 0)
		{
			num ^= CharacterExpReward.GetHashCode();
		}
		if (FirstEnergySuccess != 0)
		{
			num ^= FirstEnergySuccess.GetHashCode();
		}
		if (EnergySuccess != 0)
		{
			num ^= EnergySuccess.GetHashCode();
		}
		if (EnergyFail != 0)
		{
			num ^= EnergyFail.GetHashCode();
		}
		if (FirstRewardDropId != 0)
		{
			num ^= FirstRewardDropId.GetHashCode();
		}
		if (RewardDropId != 0)
		{
			num ^= RewardDropId.GetHashCode();
		}
		if (ToCamp)
		{
			num ^= ToCamp.GetHashCode();
		}
		if (CombatIdle)
		{
			num ^= CombatIdle.GetHashCode();
		}
		if (DisplayShowStateId != 0)
		{
			num ^= DisplayShowStateId.GetHashCode();
		}
		if (UnLockShowStateId != 0)
		{
			num ^= UnLockShowStateId.GetHashCode();
		}
		if (CompleteShowStateId != 0)
		{
			num ^= CompleteShowStateId.GetHashCode();
		}
		if (FindPathSkip)
		{
			num ^= FindPathSkip.GetHashCode();
		}
		if (CompleteBackToWorld)
		{
			num ^= CompleteBackToWorld.GetHashCode();
		}
		if (WinBuffId != 0)
		{
			num ^= WinBuffId.GetHashCode();
		}
		num ^= ShowStageCharId_.GetHashCode();
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
		if (VersionTag != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(VersionTag);
		}
		if (EventType != WayPointEventType.WayPointEventType_Unknow)
		{
			_1.WriteRawTag(32);
			_1.WriteEnum((int)EventType);
		}
		if (FuncType != WayPointEventFuncType.WayPointEventFuncType_Unknow)
		{
			_1.WriteRawTag(40);
			_1.WriteEnum((int)FuncType);
		}
		if (FuncTypeParam != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(FuncTypeParam);
		}
		if (FuncTypeParam2 != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(FuncTypeParam2);
		}
		if (EventShowType != WayPointEventShowType.WayPointEventShowType_UnKnown)
		{
			_1.WriteRawTag(64);
			_1.WriteEnum((int)EventShowType);
		}
		WayPointIds_.WriteTo(_1, _repeated_WayPointIds_codec);
		if (CharImageId != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(CharImageId);
		}
		if (MotionName.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(MotionName);
		}
		if (EmotionName.Length != 0)
		{
			_1.WriteRawTag(98);
			_1.WriteString(EmotionName);
		}
		if (Model.Length != 0)
		{
			_1.WriteRawTag(106);
			_1.WriteString(Model);
		}
		if (CharId != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(CharId);
		}
		if (MapIcon.Length != 0)
		{
			_1.WriteRawTag(122);
			_1.WriteString(MapIcon);
		}
		if (MapIconY != 0)
		{
			_1.WriteRawTag(128, 1);
			_1.WriteInt32(MapIconY);
		}
		if (TipIcon.Length != 0)
		{
			_1.WriteRawTag(138, 1);
			_1.WriteString(TipIcon);
		}
		if (TipIconY != 0)
		{
			_1.WriteRawTag(144, 1);
			_1.WriteInt32(TipIconY);
		}
		if (ItemIcon.Length != 0)
		{
			_1.WriteRawTag(154, 1);
			_1.WriteString(ItemIcon);
		}
		if (IsDanger)
		{
			_1.WriteRawTag(160, 1);
			_1.WriteBool(IsDanger);
		}
		if (IsTreasure)
		{
			_1.WriteRawTag(168, 1);
			_1.WriteBool(IsTreasure);
		}
		if (DialogEvent != 0)
		{
			_1.WriteRawTag(176, 1);
			_1.WriteInt32(DialogEvent);
		}
		if (DialogBeforeId != 0)
		{
			_1.WriteRawTag(184, 1);
			_1.WriteInt32(DialogBeforeId);
		}
		if (DialogAfterId != 0)
		{
			_1.WriteRawTag(192, 1);
			_1.WriteInt32(DialogAfterId);
		}
		if (CutInVideoIdBefore != 0)
		{
			_1.WriteRawTag(200, 1);
			_1.WriteInt32(CutInVideoIdBefore);
		}
		if (CutInVideoId != 0)
		{
			_1.WriteRawTag(208, 1);
			_1.WriteInt32(CutInVideoId);
		}
		DisplayCondition_.WriteTo(_1, _repeated_DisplayCondition_codec);
		UnlockCondition_.WriteTo(_1, _repeated_UnlockCondition_codec);
		DisappearCondition_.WriteTo(_1, _repeated_DisappearCondition_codec);
		if (FirstPlayerExpReward != 0)
		{
			_1.WriteRawTag(240, 1);
			_1.WriteInt32(FirstPlayerExpReward);
		}
		if (PlayerExpReward != 0)
		{
			_1.WriteRawTag(248, 1);
			_1.WriteInt32(PlayerExpReward);
		}
		if (FirstCharacterExpReward != 0)
		{
			_1.WriteRawTag(128, 2);
			_1.WriteInt32(FirstCharacterExpReward);
		}
		if (CharacterExpReward != 0)
		{
			_1.WriteRawTag(136, 2);
			_1.WriteInt32(CharacterExpReward);
		}
		if (FirstEnergySuccess != 0)
		{
			_1.WriteRawTag(144, 2);
			_1.WriteInt32(FirstEnergySuccess);
		}
		if (EnergySuccess != 0)
		{
			_1.WriteRawTag(152, 2);
			_1.WriteInt32(EnergySuccess);
		}
		if (EnergyFail != 0)
		{
			_1.WriteRawTag(160, 2);
			_1.WriteInt32(EnergyFail);
		}
		if (FirstRewardDropId != 0)
		{
			_1.WriteRawTag(168, 2);
			_1.WriteInt32(FirstRewardDropId);
		}
		if (RewardDropId != 0)
		{
			_1.WriteRawTag(176, 2);
			_1.WriteInt32(RewardDropId);
		}
		if (ToCamp)
		{
			_1.WriteRawTag(184, 2);
			_1.WriteBool(ToCamp);
		}
		if (CombatIdle)
		{
			_1.WriteRawTag(192, 2);
			_1.WriteBool(CombatIdle);
		}
		if (DisplayShowStateId != 0)
		{
			_1.WriteRawTag(200, 2);
			_1.WriteInt32(DisplayShowStateId);
		}
		if (UnLockShowStateId != 0)
		{
			_1.WriteRawTag(208, 2);
			_1.WriteInt32(UnLockShowStateId);
		}
		if (CompleteShowStateId != 0)
		{
			_1.WriteRawTag(216, 2);
			_1.WriteInt32(CompleteShowStateId);
		}
		if (FindPathSkip)
		{
			_1.WriteRawTag(224, 2);
			_1.WriteBool(FindPathSkip);
		}
		if (CompleteBackToWorld)
		{
			_1.WriteRawTag(232, 2);
			_1.WriteBool(CompleteBackToWorld);
		}
		if (WinBuffId != 0)
		{
			_1.WriteRawTag(240, 2);
			_1.WriteInt32(WinBuffId);
		}
		ShowStageCharId_.WriteTo(_1, _repeated_ShowStageCharId_codec);
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(130, 3);
			_1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(138, 3);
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
		if (VersionTag != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(VersionTag);
		}
		if (EventType != WayPointEventType.WayPointEventType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)EventType);
		}
		if (FuncType != WayPointEventFuncType.WayPointEventFuncType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)FuncType);
		}
		if (FuncTypeParam != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FuncTypeParam);
		}
		if (FuncTypeParam2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FuncTypeParam2);
		}
		if (EventShowType != WayPointEventShowType.WayPointEventShowType_UnKnown)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)EventShowType);
		}
		num += WayPointIds_.CalculateSize(_repeated_WayPointIds_codec);
		if (CharImageId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharImageId);
		}
		if (MotionName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MotionName);
		}
		if (EmotionName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EmotionName);
		}
		if (Model.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Model);
		}
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (MapIcon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MapIcon);
		}
		if (MapIconY != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(MapIconY);
		}
		if (TipIcon.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(TipIcon);
		}
		if (TipIconY != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(TipIconY);
		}
		if (ItemIcon.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(ItemIcon);
		}
		if (IsDanger)
		{
			num += 3;
		}
		if (IsTreasure)
		{
			num += 3;
		}
		if (DialogEvent != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DialogEvent);
		}
		if (DialogBeforeId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DialogBeforeId);
		}
		if (DialogAfterId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DialogAfterId);
		}
		if (CutInVideoIdBefore != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CutInVideoIdBefore);
		}
		if (CutInVideoId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CutInVideoId);
		}
		num += DisplayCondition_.CalculateSize(_repeated_DisplayCondition_codec);
		num += UnlockCondition_.CalculateSize(_repeated_UnlockCondition_codec);
		num += DisappearCondition_.CalculateSize(_repeated_DisappearCondition_codec);
		if (FirstPlayerExpReward != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(FirstPlayerExpReward);
		}
		if (PlayerExpReward != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PlayerExpReward);
		}
		if (FirstCharacterExpReward != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(FirstCharacterExpReward);
		}
		if (CharacterExpReward != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CharacterExpReward);
		}
		if (FirstEnergySuccess != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(FirstEnergySuccess);
		}
		if (EnergySuccess != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(EnergySuccess);
		}
		if (EnergyFail != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(EnergyFail);
		}
		if (FirstRewardDropId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(FirstRewardDropId);
		}
		if (RewardDropId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(RewardDropId);
		}
		if (ToCamp)
		{
			num += 3;
		}
		if (CombatIdle)
		{
			num += 3;
		}
		if (DisplayShowStateId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DisplayShowStateId);
		}
		if (UnLockShowStateId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(UnLockShowStateId);
		}
		if (CompleteShowStateId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CompleteShowStateId);
		}
		if (FindPathSkip)
		{
			num += 3;
		}
		if (CompleteBackToWorld)
		{
			num += 3;
		}
		if (WinBuffId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(WinBuffId);
		}
		num += ShowStageCharId_.CalculateSize(_repeated_ShowStageCharId_codec);
		if (NameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NameStrKey);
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
	public void MergeFrom(ConfigDataWayPointEventInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.VersionTag != 0)
		{
			VersionTag = _1.VersionTag;
		}
		if (_1.EventType != WayPointEventType.WayPointEventType_Unknow)
		{
			EventType = _1.EventType;
		}
		if (_1.FuncType != WayPointEventFuncType.WayPointEventFuncType_Unknow)
		{
			FuncType = _1.FuncType;
		}
		if (_1.FuncTypeParam != 0)
		{
			FuncTypeParam = _1.FuncTypeParam;
		}
		if (_1.FuncTypeParam2 != 0)
		{
			FuncTypeParam2 = _1.FuncTypeParam2;
		}
		if (_1.EventShowType != WayPointEventShowType.WayPointEventShowType_UnKnown)
		{
			EventShowType = _1.EventShowType;
		}
		if (WayPointIds_ == CommonFields.DefaultInts)
		{
			WayPointIds_ = CommonFields.TempInts;
			WayPointIds_.Add(_1.WayPointIds_);
			if (WayPointIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				WayPointIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			WayPointIds_.Add(_1.WayPointIds_);
		}
		if (_1.CharImageId != 0)
		{
			CharImageId = _1.CharImageId;
		}
		if (_1.MotionName.Length != 0)
		{
			MotionName = _1.MotionName;
		}
		if (_1.EmotionName.Length != 0)
		{
			EmotionName = _1.EmotionName;
		}
		if (_1.Model.Length != 0)
		{
			Model = _1.Model;
		}
		if (_1.CharId != 0)
		{
			CharId = _1.CharId;
		}
		if (_1.MapIcon.Length != 0)
		{
			MapIcon = _1.MapIcon;
		}
		if (_1.MapIconY != 0)
		{
			MapIconY = _1.MapIconY;
		}
		if (_1.TipIcon.Length != 0)
		{
			TipIcon = _1.TipIcon;
		}
		if (_1.TipIconY != 0)
		{
			TipIconY = _1.TipIconY;
		}
		if (_1.ItemIcon.Length != 0)
		{
			ItemIcon = _1.ItemIcon;
		}
		if (_1.IsDanger)
		{
			IsDanger = _1.IsDanger;
		}
		if (_1.IsTreasure)
		{
			IsTreasure = _1.IsTreasure;
		}
		if (_1.DialogEvent != 0)
		{
			DialogEvent = _1.DialogEvent;
		}
		if (_1.DialogBeforeId != 0)
		{
			DialogBeforeId = _1.DialogBeforeId;
		}
		if (_1.DialogAfterId != 0)
		{
			DialogAfterId = _1.DialogAfterId;
		}
		if (_1.CutInVideoIdBefore != 0)
		{
			CutInVideoIdBefore = _1.CutInVideoIdBefore;
		}
		if (_1.CutInVideoId != 0)
		{
			CutInVideoId = _1.CutInVideoId;
		}
		if (DisplayCondition_ == CommonFields.DefaultConditionInfos)
		{
			DisplayCondition_ = CommonFields.TempConditionInfos;
			DisplayCondition_.Add(_1.DisplayCondition_);
			if (DisplayCondition_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				DisplayCondition_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			DisplayCondition_.Add(_1.DisplayCondition_);
		}
		if (UnlockCondition_ == CommonFields.DefaultConditionInfos)
		{
			UnlockCondition_ = CommonFields.TempConditionInfos;
			UnlockCondition_.Add(_1.UnlockCondition_);
			if (UnlockCondition_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				UnlockCondition_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			UnlockCondition_.Add(_1.UnlockCondition_);
		}
		if (DisappearCondition_ == CommonFields.DefaultConditionInfos)
		{
			DisappearCondition_ = CommonFields.TempConditionInfos;
			DisappearCondition_.Add(_1.DisappearCondition_);
			if (DisappearCondition_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				DisappearCondition_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			DisappearCondition_.Add(_1.DisappearCondition_);
		}
		if (_1.FirstPlayerExpReward != 0)
		{
			FirstPlayerExpReward = _1.FirstPlayerExpReward;
		}
		if (_1.PlayerExpReward != 0)
		{
			PlayerExpReward = _1.PlayerExpReward;
		}
		if (_1.FirstCharacterExpReward != 0)
		{
			FirstCharacterExpReward = _1.FirstCharacterExpReward;
		}
		if (_1.CharacterExpReward != 0)
		{
			CharacterExpReward = _1.CharacterExpReward;
		}
		if (_1.FirstEnergySuccess != 0)
		{
			FirstEnergySuccess = _1.FirstEnergySuccess;
		}
		if (_1.EnergySuccess != 0)
		{
			EnergySuccess = _1.EnergySuccess;
		}
		if (_1.EnergyFail != 0)
		{
			EnergyFail = _1.EnergyFail;
		}
		if (_1.FirstRewardDropId != 0)
		{
			FirstRewardDropId = _1.FirstRewardDropId;
		}
		if (_1.RewardDropId != 0)
		{
			RewardDropId = _1.RewardDropId;
		}
		if (_1.ToCamp)
		{
			ToCamp = _1.ToCamp;
		}
		if (_1.CombatIdle)
		{
			CombatIdle = _1.CombatIdle;
		}
		if (_1.DisplayShowStateId != 0)
		{
			DisplayShowStateId = _1.DisplayShowStateId;
		}
		if (_1.UnLockShowStateId != 0)
		{
			UnLockShowStateId = _1.UnLockShowStateId;
		}
		if (_1.CompleteShowStateId != 0)
		{
			CompleteShowStateId = _1.CompleteShowStateId;
		}
		if (_1.FindPathSkip)
		{
			FindPathSkip = _1.FindPathSkip;
		}
		if (_1.CompleteBackToWorld)
		{
			CompleteBackToWorld = _1.CompleteBackToWorld;
		}
		if (_1.WinBuffId != 0)
		{
			WinBuffId = _1.WinBuffId;
		}
		if (ShowStageCharId_ == CommonFields.DefaultInts)
		{
			ShowStageCharId_ = CommonFields.TempInts;
			ShowStageCharId_.Add(_1.ShowStageCharId_);
			if (ShowStageCharId_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ShowStageCharId_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ShowStageCharId_.Add(_1.ShowStageCharId_);
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.DescStrKey.Length != 0)
		{
			DescStrKey = _1.DescStrKey;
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
			case 24u:
				VersionTag = _1.ReadInt32();
				break;
			case 32u:
				EventType_ = (WayPointEventType)_1.ReadEnum();
				break;
			case 40u:
				FuncType_ = (WayPointEventFuncType)_1.ReadEnum();
				break;
			case 48u:
				FuncTypeParam = _1.ReadInt32();
				break;
			case 56u:
				FuncTypeParam2 = _1.ReadInt32();
				break;
			case 64u:
				EventShowType_ = (WayPointEventShowType)_1.ReadEnum();
				break;
			case 72u:
			case 74u:
				if (WayPointIds_ == CommonFields.DefaultInts)
				{
					WayPointIds_ = CommonFields.TempInts;
					WayPointIds_.AddEntriesFrom(_1, _repeated_WayPointIds_codec);
					if (WayPointIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						WayPointIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					WayPointIds_.AddEntriesFrom(_1, _repeated_WayPointIds_codec);
				}
				break;
			case 80u:
				CharImageId = _1.ReadInt32();
				break;
			case 90u:
				MotionName = string.Intern(_1.ReadString());
				break;
			case 98u:
				EmotionName = string.Intern(_1.ReadString());
				break;
			case 106u:
				Model = string.Intern(_1.ReadString());
				break;
			case 112u:
				CharId = _1.ReadInt32();
				break;
			case 122u:
				MapIcon = string.Intern(_1.ReadString());
				break;
			case 128u:
				MapIconY = _1.ReadInt32();
				break;
			case 138u:
				TipIcon = string.Intern(_1.ReadString());
				break;
			case 144u:
				TipIconY = _1.ReadInt32();
				break;
			case 154u:
				ItemIcon = string.Intern(_1.ReadString());
				break;
			case 160u:
				IsDanger = _1.ReadBool();
				break;
			case 168u:
				IsTreasure = _1.ReadBool();
				break;
			case 176u:
				DialogEvent = _1.ReadInt32();
				break;
			case 184u:
				DialogBeforeId = _1.ReadInt32();
				break;
			case 192u:
				DialogAfterId = _1.ReadInt32();
				break;
			case 200u:
				CutInVideoIdBefore = _1.ReadInt32();
				break;
			case 208u:
				CutInVideoId = _1.ReadInt32();
				break;
			case 218u:
				if (DisplayCondition_ == CommonFields.DefaultConditionInfos)
				{
					DisplayCondition_ = CommonFields.TempConditionInfos;
					DisplayCondition_.AddEntriesFrom(_1, _repeated_DisplayCondition_codec);
					if (DisplayCondition_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						DisplayCondition_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					DisplayCondition_.AddEntriesFrom(_1, _repeated_DisplayCondition_codec);
				}
				break;
			case 226u:
				if (UnlockCondition_ == CommonFields.DefaultConditionInfos)
				{
					UnlockCondition_ = CommonFields.TempConditionInfos;
					UnlockCondition_.AddEntriesFrom(_1, _repeated_UnlockCondition_codec);
					if (UnlockCondition_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						UnlockCondition_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					UnlockCondition_.AddEntriesFrom(_1, _repeated_UnlockCondition_codec);
				}
				break;
			case 234u:
				if (DisappearCondition_ == CommonFields.DefaultConditionInfos)
				{
					DisappearCondition_ = CommonFields.TempConditionInfos;
					DisappearCondition_.AddEntriesFrom(_1, _repeated_DisappearCondition_codec);
					if (DisappearCondition_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						DisappearCondition_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					DisappearCondition_.AddEntriesFrom(_1, _repeated_DisappearCondition_codec);
				}
				break;
			case 240u:
				FirstPlayerExpReward = _1.ReadInt32();
				break;
			case 248u:
				PlayerExpReward = _1.ReadInt32();
				break;
			case 256u:
				FirstCharacterExpReward = _1.ReadInt32();
				break;
			case 264u:
				CharacterExpReward = _1.ReadInt32();
				break;
			case 272u:
				FirstEnergySuccess = _1.ReadInt32();
				break;
			case 280u:
				EnergySuccess = _1.ReadInt32();
				break;
			case 288u:
				EnergyFail = _1.ReadInt32();
				break;
			case 296u:
				FirstRewardDropId = _1.ReadInt32();
				break;
			case 304u:
				RewardDropId = _1.ReadInt32();
				break;
			case 312u:
				ToCamp = _1.ReadBool();
				break;
			case 320u:
				CombatIdle = _1.ReadBool();
				break;
			case 328u:
				DisplayShowStateId = _1.ReadInt32();
				break;
			case 336u:
				UnLockShowStateId = _1.ReadInt32();
				break;
			case 344u:
				CompleteShowStateId = _1.ReadInt32();
				break;
			case 352u:
				FindPathSkip = _1.ReadBool();
				break;
			case 360u:
				CompleteBackToWorld = _1.ReadBool();
				break;
			case 368u:
				WinBuffId = _1.ReadInt32();
				break;
			case 376u:
			case 378u:
				if (ShowStageCharId_ == CommonFields.DefaultInts)
				{
					ShowStageCharId_ = CommonFields.TempInts;
					ShowStageCharId_.AddEntriesFrom(_1, _repeated_ShowStageCharId_codec);
					if (ShowStageCharId_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ShowStageCharId_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ShowStageCharId_.AddEntriesFrom(_1, _repeated_ShowStageCharId_codec);
				}
				break;
			case 386u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 394u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
