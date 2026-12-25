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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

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
	public ConfigDataWayPointEventInfo(ConfigDataWayPointEventInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		VersionTag_ = p1.VersionTag_;
		EventType_ = p1.EventType_;
		FuncType_ = p1.FuncType_;
		FuncTypeParam_ = p1.FuncTypeParam_;
		FuncTypeParam2_ = p1.FuncTypeParam2_;
		EventShowType_ = p1.EventShowType_;
		WayPointIds_ = p1.WayPointIds_.Clone();
		CharImageId_ = p1.CharImageId_;
		MotionName_ = p1.MotionName_;
		EmotionName_ = p1.EmotionName_;
		Model_ = p1.Model_;
		CharId_ = p1.CharId_;
		MapIcon_ = p1.MapIcon_;
		MapIconY_ = p1.MapIconY_;
		TipIcon_ = p1.TipIcon_;
		TipIconY_ = p1.TipIconY_;
		ItemIcon_ = p1.ItemIcon_;
		IsDanger_ = p1.IsDanger_;
		IsTreasure_ = p1.IsTreasure_;
		DialogEvent_ = p1.DialogEvent_;
		DialogBeforeId_ = p1.DialogBeforeId_;
		DialogAfterId_ = p1.DialogAfterId_;
		CutInVideoIdBefore_ = p1.CutInVideoIdBefore_;
		CutInVideoId_ = p1.CutInVideoId_;
		DisplayCondition_ = p1.DisplayCondition_.Clone();
		UnlockCondition_ = p1.UnlockCondition_.Clone();
		DisappearCondition_ = p1.DisappearCondition_.Clone();
		FirstPlayerExpReward_ = p1.FirstPlayerExpReward_;
		PlayerExpReward_ = p1.PlayerExpReward_;
		FirstCharacterExpReward_ = p1.FirstCharacterExpReward_;
		CharacterExpReward_ = p1.CharacterExpReward_;
		FirstEnergySuccess_ = p1.FirstEnergySuccess_;
		EnergySuccess_ = p1.EnergySuccess_;
		EnergyFail_ = p1.EnergyFail_;
		FirstRewardDropId_ = p1.FirstRewardDropId_;
		RewardDropId_ = p1.RewardDropId_;
		ToCamp_ = p1.ToCamp_;
		CombatIdle_ = p1.CombatIdle_;
		DisplayShowStateId_ = p1.DisplayShowStateId_;
		UnLockShowStateId_ = p1.UnLockShowStateId_;
		CompleteShowStateId_ = p1.CompleteShowStateId_;
		FindPathSkip_ = p1.FindPathSkip_;
		CompleteBackToWorld_ = p1.CompleteBackToWorld_;
		WinBuffId_ = p1.WinBuffId_;
		ShowStageCharId_ = p1.ShowStageCharId_.Clone();
		NameStrKey_ = p1.NameStrKey_;
		DescStrKey_ = p1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataWayPointEventInfo Clone()
	{
		return new ConfigDataWayPointEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataWayPointEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataWayPointEventInfo p1)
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
		if (EventType != p1.EventType)
		{
			return false;
		}
		if (FuncType != p1.FuncType)
		{
			return false;
		}
		if (FuncTypeParam != p1.FuncTypeParam)
		{
			return false;
		}
		if (FuncTypeParam2 != p1.FuncTypeParam2)
		{
			return false;
		}
		if (EventShowType != p1.EventShowType)
		{
			return false;
		}
		if (!WayPointIds_.Equals(p1.WayPointIds_))
		{
			return false;
		}
		if (CharImageId != p1.CharImageId)
		{
			return false;
		}
		if (MotionName != p1.MotionName)
		{
			return false;
		}
		if (EmotionName != p1.EmotionName)
		{
			return false;
		}
		if (Model != p1.Model)
		{
			return false;
		}
		if (CharId != p1.CharId)
		{
			return false;
		}
		if (MapIcon != p1.MapIcon)
		{
			return false;
		}
		if (MapIconY != p1.MapIconY)
		{
			return false;
		}
		if (TipIcon != p1.TipIcon)
		{
			return false;
		}
		if (TipIconY != p1.TipIconY)
		{
			return false;
		}
		if (ItemIcon != p1.ItemIcon)
		{
			return false;
		}
		if (IsDanger != p1.IsDanger)
		{
			return false;
		}
		if (IsTreasure != p1.IsTreasure)
		{
			return false;
		}
		if (DialogEvent != p1.DialogEvent)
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
		if (CutInVideoIdBefore != p1.CutInVideoIdBefore)
		{
			return false;
		}
		if (CutInVideoId != p1.CutInVideoId)
		{
			return false;
		}
		if (!DisplayCondition_.Equals(p1.DisplayCondition_))
		{
			return false;
		}
		if (!UnlockCondition_.Equals(p1.UnlockCondition_))
		{
			return false;
		}
		if (!DisappearCondition_.Equals(p1.DisappearCondition_))
		{
			return false;
		}
		if (FirstPlayerExpReward != p1.FirstPlayerExpReward)
		{
			return false;
		}
		if (PlayerExpReward != p1.PlayerExpReward)
		{
			return false;
		}
		if (FirstCharacterExpReward != p1.FirstCharacterExpReward)
		{
			return false;
		}
		if (CharacterExpReward != p1.CharacterExpReward)
		{
			return false;
		}
		if (FirstEnergySuccess != p1.FirstEnergySuccess)
		{
			return false;
		}
		if (EnergySuccess != p1.EnergySuccess)
		{
			return false;
		}
		if (EnergyFail != p1.EnergyFail)
		{
			return false;
		}
		if (FirstRewardDropId != p1.FirstRewardDropId)
		{
			return false;
		}
		if (RewardDropId != p1.RewardDropId)
		{
			return false;
		}
		if (ToCamp != p1.ToCamp)
		{
			return false;
		}
		if (CombatIdle != p1.CombatIdle)
		{
			return false;
		}
		if (DisplayShowStateId != p1.DisplayShowStateId)
		{
			return false;
		}
		if (UnLockShowStateId != p1.UnLockShowStateId)
		{
			return false;
		}
		if (CompleteShowStateId != p1.CompleteShowStateId)
		{
			return false;
		}
		if (FindPathSkip != p1.FindPathSkip)
		{
			return false;
		}
		if (CompleteBackToWorld != p1.CompleteBackToWorld)
		{
			return false;
		}
		if (WinBuffId != p1.WinBuffId)
		{
			return false;
		}
		if (!ShowStageCharId_.Equals(p1.ShowStageCharId_))
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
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
		if (EventType != WayPointEventType.WayPointEventType_Unknow)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)EventType);
		}
		if (FuncType != WayPointEventFuncType.WayPointEventFuncType_Unknow)
		{
			p1.WriteRawTag(40);
			p1.WriteEnum((int)FuncType);
		}
		if (FuncTypeParam != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(FuncTypeParam);
		}
		if (FuncTypeParam2 != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(FuncTypeParam2);
		}
		if (EventShowType != WayPointEventShowType.WayPointEventShowType_UnKnown)
		{
			p1.WriteRawTag(64);
			p1.WriteEnum((int)EventShowType);
		}
		WayPointIds_.WriteTo(p1, _repeated_WayPointIds_codec);
		if (CharImageId != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(CharImageId);
		}
		if (MotionName.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(MotionName);
		}
		if (EmotionName.Length != 0)
		{
			p1.WriteRawTag(98);
			p1.WriteString(EmotionName);
		}
		if (Model.Length != 0)
		{
			p1.WriteRawTag(106);
			p1.WriteString(Model);
		}
		if (CharId != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(CharId);
		}
		if (MapIcon.Length != 0)
		{
			p1.WriteRawTag(122);
			p1.WriteString(MapIcon);
		}
		if (MapIconY != 0)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteInt32(MapIconY);
		}
		if (TipIcon.Length != 0)
		{
			p1.WriteRawTag(138, 1);
			p1.WriteString(TipIcon);
		}
		if (TipIconY != 0)
		{
			p1.WriteRawTag(144, 1);
			p1.WriteInt32(TipIconY);
		}
		if (ItemIcon.Length != 0)
		{
			p1.WriteRawTag(154, 1);
			p1.WriteString(ItemIcon);
		}
		if (IsDanger)
		{
			p1.WriteRawTag(160, 1);
			p1.WriteBool(IsDanger);
		}
		if (IsTreasure)
		{
			p1.WriteRawTag(168, 1);
			p1.WriteBool(IsTreasure);
		}
		if (DialogEvent != 0)
		{
			p1.WriteRawTag(176, 1);
			p1.WriteInt32(DialogEvent);
		}
		if (DialogBeforeId != 0)
		{
			p1.WriteRawTag(184, 1);
			p1.WriteInt32(DialogBeforeId);
		}
		if (DialogAfterId != 0)
		{
			p1.WriteRawTag(192, 1);
			p1.WriteInt32(DialogAfterId);
		}
		if (CutInVideoIdBefore != 0)
		{
			p1.WriteRawTag(200, 1);
			p1.WriteInt32(CutInVideoIdBefore);
		}
		if (CutInVideoId != 0)
		{
			p1.WriteRawTag(208, 1);
			p1.WriteInt32(CutInVideoId);
		}
		DisplayCondition_.WriteTo(p1, _repeated_DisplayCondition_codec);
		UnlockCondition_.WriteTo(p1, _repeated_UnlockCondition_codec);
		DisappearCondition_.WriteTo(p1, _repeated_DisappearCondition_codec);
		if (FirstPlayerExpReward != 0)
		{
			p1.WriteRawTag(240, 1);
			p1.WriteInt32(FirstPlayerExpReward);
		}
		if (PlayerExpReward != 0)
		{
			p1.WriteRawTag(248, 1);
			p1.WriteInt32(PlayerExpReward);
		}
		if (FirstCharacterExpReward != 0)
		{
			p1.WriteRawTag(128, 2);
			p1.WriteInt32(FirstCharacterExpReward);
		}
		if (CharacterExpReward != 0)
		{
			p1.WriteRawTag(136, 2);
			p1.WriteInt32(CharacterExpReward);
		}
		if (FirstEnergySuccess != 0)
		{
			p1.WriteRawTag(144, 2);
			p1.WriteInt32(FirstEnergySuccess);
		}
		if (EnergySuccess != 0)
		{
			p1.WriteRawTag(152, 2);
			p1.WriteInt32(EnergySuccess);
		}
		if (EnergyFail != 0)
		{
			p1.WriteRawTag(160, 2);
			p1.WriteInt32(EnergyFail);
		}
		if (FirstRewardDropId != 0)
		{
			p1.WriteRawTag(168, 2);
			p1.WriteInt32(FirstRewardDropId);
		}
		if (RewardDropId != 0)
		{
			p1.WriteRawTag(176, 2);
			p1.WriteInt32(RewardDropId);
		}
		if (ToCamp)
		{
			p1.WriteRawTag(184, 2);
			p1.WriteBool(ToCamp);
		}
		if (CombatIdle)
		{
			p1.WriteRawTag(192, 2);
			p1.WriteBool(CombatIdle);
		}
		if (DisplayShowStateId != 0)
		{
			p1.WriteRawTag(200, 2);
			p1.WriteInt32(DisplayShowStateId);
		}
		if (UnLockShowStateId != 0)
		{
			p1.WriteRawTag(208, 2);
			p1.WriteInt32(UnLockShowStateId);
		}
		if (CompleteShowStateId != 0)
		{
			p1.WriteRawTag(216, 2);
			p1.WriteInt32(CompleteShowStateId);
		}
		if (FindPathSkip)
		{
			p1.WriteRawTag(224, 2);
			p1.WriteBool(FindPathSkip);
		}
		if (CompleteBackToWorld)
		{
			p1.WriteRawTag(232, 2);
			p1.WriteBool(CompleteBackToWorld);
		}
		if (WinBuffId != 0)
		{
			p1.WriteRawTag(240, 2);
			p1.WriteInt32(WinBuffId);
		}
		ShowStageCharId_.WriteTo(p1, _repeated_ShowStageCharId_codec);
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(130, 3);
			p1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(138, 3);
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
	public void MergeFrom(ConfigDataWayPointEventInfo p1)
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
		if (p1.EventType != WayPointEventType.WayPointEventType_Unknow)
		{
			EventType = p1.EventType;
		}
		if (p1.FuncType != WayPointEventFuncType.WayPointEventFuncType_Unknow)
		{
			FuncType = p1.FuncType;
		}
		if (p1.FuncTypeParam != 0)
		{
			FuncTypeParam = p1.FuncTypeParam;
		}
		if (p1.FuncTypeParam2 != 0)
		{
			FuncTypeParam2 = p1.FuncTypeParam2;
		}
		if (p1.EventShowType != WayPointEventShowType.WayPointEventShowType_UnKnown)
		{
			EventShowType = p1.EventShowType;
		}
		if (WayPointIds_ == CommonFields.DefaultInts)
		{
			WayPointIds_ = CommonFields.TempInts;
			WayPointIds_.Add(p1.WayPointIds_);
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
			WayPointIds_.Add(p1.WayPointIds_);
		}
		if (p1.CharImageId != 0)
		{
			CharImageId = p1.CharImageId;
		}
		if (p1.MotionName.Length != 0)
		{
			MotionName = p1.MotionName;
		}
		if (p1.EmotionName.Length != 0)
		{
			EmotionName = p1.EmotionName;
		}
		if (p1.Model.Length != 0)
		{
			Model = p1.Model;
		}
		if (p1.CharId != 0)
		{
			CharId = p1.CharId;
		}
		if (p1.MapIcon.Length != 0)
		{
			MapIcon = p1.MapIcon;
		}
		if (p1.MapIconY != 0)
		{
			MapIconY = p1.MapIconY;
		}
		if (p1.TipIcon.Length != 0)
		{
			TipIcon = p1.TipIcon;
		}
		if (p1.TipIconY != 0)
		{
			TipIconY = p1.TipIconY;
		}
		if (p1.ItemIcon.Length != 0)
		{
			ItemIcon = p1.ItemIcon;
		}
		if (p1.IsDanger)
		{
			IsDanger = p1.IsDanger;
		}
		if (p1.IsTreasure)
		{
			IsTreasure = p1.IsTreasure;
		}
		if (p1.DialogEvent != 0)
		{
			DialogEvent = p1.DialogEvent;
		}
		if (p1.DialogBeforeId != 0)
		{
			DialogBeforeId = p1.DialogBeforeId;
		}
		if (p1.DialogAfterId != 0)
		{
			DialogAfterId = p1.DialogAfterId;
		}
		if (p1.CutInVideoIdBefore != 0)
		{
			CutInVideoIdBefore = p1.CutInVideoIdBefore;
		}
		if (p1.CutInVideoId != 0)
		{
			CutInVideoId = p1.CutInVideoId;
		}
		if (DisplayCondition_ == CommonFields.DefaultConditionInfos)
		{
			DisplayCondition_ = CommonFields.TempConditionInfos;
			DisplayCondition_.Add(p1.DisplayCondition_);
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
			DisplayCondition_.Add(p1.DisplayCondition_);
		}
		if (UnlockCondition_ == CommonFields.DefaultConditionInfos)
		{
			UnlockCondition_ = CommonFields.TempConditionInfos;
			UnlockCondition_.Add(p1.UnlockCondition_);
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
			UnlockCondition_.Add(p1.UnlockCondition_);
		}
		if (DisappearCondition_ == CommonFields.DefaultConditionInfos)
		{
			DisappearCondition_ = CommonFields.TempConditionInfos;
			DisappearCondition_.Add(p1.DisappearCondition_);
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
			DisappearCondition_.Add(p1.DisappearCondition_);
		}
		if (p1.FirstPlayerExpReward != 0)
		{
			FirstPlayerExpReward = p1.FirstPlayerExpReward;
		}
		if (p1.PlayerExpReward != 0)
		{
			PlayerExpReward = p1.PlayerExpReward;
		}
		if (p1.FirstCharacterExpReward != 0)
		{
			FirstCharacterExpReward = p1.FirstCharacterExpReward;
		}
		if (p1.CharacterExpReward != 0)
		{
			CharacterExpReward = p1.CharacterExpReward;
		}
		if (p1.FirstEnergySuccess != 0)
		{
			FirstEnergySuccess = p1.FirstEnergySuccess;
		}
		if (p1.EnergySuccess != 0)
		{
			EnergySuccess = p1.EnergySuccess;
		}
		if (p1.EnergyFail != 0)
		{
			EnergyFail = p1.EnergyFail;
		}
		if (p1.FirstRewardDropId != 0)
		{
			FirstRewardDropId = p1.FirstRewardDropId;
		}
		if (p1.RewardDropId != 0)
		{
			RewardDropId = p1.RewardDropId;
		}
		if (p1.ToCamp)
		{
			ToCamp = p1.ToCamp;
		}
		if (p1.CombatIdle)
		{
			CombatIdle = p1.CombatIdle;
		}
		if (p1.DisplayShowStateId != 0)
		{
			DisplayShowStateId = p1.DisplayShowStateId;
		}
		if (p1.UnLockShowStateId != 0)
		{
			UnLockShowStateId = p1.UnLockShowStateId;
		}
		if (p1.CompleteShowStateId != 0)
		{
			CompleteShowStateId = p1.CompleteShowStateId;
		}
		if (p1.FindPathSkip)
		{
			FindPathSkip = p1.FindPathSkip;
		}
		if (p1.CompleteBackToWorld)
		{
			CompleteBackToWorld = p1.CompleteBackToWorld;
		}
		if (p1.WinBuffId != 0)
		{
			WinBuffId = p1.WinBuffId;
		}
		if (ShowStageCharId_ == CommonFields.DefaultInts)
		{
			ShowStageCharId_ = CommonFields.TempInts;
			ShowStageCharId_.Add(p1.ShowStageCharId_);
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
			ShowStageCharId_.Add(p1.ShowStageCharId_);
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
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
				VersionTag = p1.ReadInt32();
				break;
			case 32u:
				EventType_ = (WayPointEventType)p1.ReadEnum();
				break;
			case 40u:
				FuncType_ = (WayPointEventFuncType)p1.ReadEnum();
				break;
			case 48u:
				FuncTypeParam = p1.ReadInt32();
				break;
			case 56u:
				FuncTypeParam2 = p1.ReadInt32();
				break;
			case 64u:
				EventShowType_ = (WayPointEventShowType)p1.ReadEnum();
				break;
			case 72u:
			case 74u:
				if (WayPointIds_ == CommonFields.DefaultInts)
				{
					WayPointIds_ = CommonFields.TempInts;
					WayPointIds_.AddEntriesFrom(p1, _repeated_WayPointIds_codec);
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
					WayPointIds_.AddEntriesFrom(p1, _repeated_WayPointIds_codec);
				}
				break;
			case 80u:
				CharImageId = p1.ReadInt32();
				break;
			case 90u:
				MotionName = string.Intern(p1.ReadString());
				break;
			case 98u:
				EmotionName = string.Intern(p1.ReadString());
				break;
			case 106u:
				Model = string.Intern(p1.ReadString());
				break;
			case 112u:
				CharId = p1.ReadInt32();
				break;
			case 122u:
				MapIcon = string.Intern(p1.ReadString());
				break;
			case 128u:
				MapIconY = p1.ReadInt32();
				break;
			case 138u:
				TipIcon = string.Intern(p1.ReadString());
				break;
			case 144u:
				TipIconY = p1.ReadInt32();
				break;
			case 154u:
				ItemIcon = string.Intern(p1.ReadString());
				break;
			case 160u:
				IsDanger = p1.ReadBool();
				break;
			case 168u:
				IsTreasure = p1.ReadBool();
				break;
			case 176u:
				DialogEvent = p1.ReadInt32();
				break;
			case 184u:
				DialogBeforeId = p1.ReadInt32();
				break;
			case 192u:
				DialogAfterId = p1.ReadInt32();
				break;
			case 200u:
				CutInVideoIdBefore = p1.ReadInt32();
				break;
			case 208u:
				CutInVideoId = p1.ReadInt32();
				break;
			case 218u:
				if (DisplayCondition_ == CommonFields.DefaultConditionInfos)
				{
					DisplayCondition_ = CommonFields.TempConditionInfos;
					DisplayCondition_.AddEntriesFrom(p1, _repeated_DisplayCondition_codec);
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
					DisplayCondition_.AddEntriesFrom(p1, _repeated_DisplayCondition_codec);
				}
				break;
			case 226u:
				if (UnlockCondition_ == CommonFields.DefaultConditionInfos)
				{
					UnlockCondition_ = CommonFields.TempConditionInfos;
					UnlockCondition_.AddEntriesFrom(p1, _repeated_UnlockCondition_codec);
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
					UnlockCondition_.AddEntriesFrom(p1, _repeated_UnlockCondition_codec);
				}
				break;
			case 234u:
				if (DisappearCondition_ == CommonFields.DefaultConditionInfos)
				{
					DisappearCondition_ = CommonFields.TempConditionInfos;
					DisappearCondition_.AddEntriesFrom(p1, _repeated_DisappearCondition_codec);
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
					DisappearCondition_.AddEntriesFrom(p1, _repeated_DisappearCondition_codec);
				}
				break;
			case 240u:
				FirstPlayerExpReward = p1.ReadInt32();
				break;
			case 248u:
				PlayerExpReward = p1.ReadInt32();
				break;
			case 256u:
				FirstCharacterExpReward = p1.ReadInt32();
				break;
			case 264u:
				CharacterExpReward = p1.ReadInt32();
				break;
			case 272u:
				FirstEnergySuccess = p1.ReadInt32();
				break;
			case 280u:
				EnergySuccess = p1.ReadInt32();
				break;
			case 288u:
				EnergyFail = p1.ReadInt32();
				break;
			case 296u:
				FirstRewardDropId = p1.ReadInt32();
				break;
			case 304u:
				RewardDropId = p1.ReadInt32();
				break;
			case 312u:
				ToCamp = p1.ReadBool();
				break;
			case 320u:
				CombatIdle = p1.ReadBool();
				break;
			case 328u:
				DisplayShowStateId = p1.ReadInt32();
				break;
			case 336u:
				UnLockShowStateId = p1.ReadInt32();
				break;
			case 344u:
				CompleteShowStateId = p1.ReadInt32();
				break;
			case 352u:
				FindPathSkip = p1.ReadBool();
				break;
			case 360u:
				CompleteBackToWorld = p1.ReadBool();
				break;
			case 368u:
				WinBuffId = p1.ReadInt32();
				break;
			case 376u:
			case 378u:
				if (ShowStageCharId_ == CommonFields.DefaultInts)
				{
					ShowStageCharId_ = CommonFields.TempInts;
					ShowStageCharId_.AddEntriesFrom(p1, _repeated_ShowStageCharId_codec);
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
					ShowStageCharId_.AddEntriesFrom(p1, _repeated_ShowStageCharId_codec);
				}
				break;
			case 386u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 394u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
