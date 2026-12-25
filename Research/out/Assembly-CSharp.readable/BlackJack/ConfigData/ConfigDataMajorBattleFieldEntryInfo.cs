using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataMajorBattleFieldEntryInfo : IMessage<ConfigDataMajorBattleFieldEntryInfo>, IMessage, IEquatable<ConfigDataMajorBattleFieldEntryInfo>, IDeepCloneable<ConfigDataMajorBattleFieldEntryInfo>
{
	private static readonly MessageParser<ConfigDataMajorBattleFieldEntryInfo> _parser = new MessageParser<ConfigDataMajorBattleFieldEntryInfo>(() => new ConfigDataMajorBattleFieldEntryInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int OperationalActivityIdFieldNumber = 3;

	private int OperationalActivityId_;

	public const int MapIdFieldNumber = 4;

	private int MapId_;

	public const int CommanderCountFieldNumber = 5;

	private int CommanderCount_;

	public const int MinDeputyCountFieldNumber = 6;

	private int MinDeputyCount_;

	public const int MaxDeputyCountFieldNumber = 7;

	private int MaxDeputyCount_;

	public const int BaseDailyActionCountFieldNumber = 8;

	private int BaseDailyActionCount_;

	public const int BaseMoveCostFieldNumber = 9;

	private int BaseMoveCost_;

	public const int MinDeployDeputyCountFieldNumber = 10;

	private int MinDeployDeputyCount_;

	public const int AllowedDifficultiesFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_AllowedDifficulties_codec = FieldCodec.ForInt32(90u);

	private RepeatedField<int> AllowedDifficulties_ = CommonFields.DefaultInts;

	public const int DifficultiesFromLevelFieldNumber = 12;

	private static readonly FieldCodec<int> _repeated_DifficultiesFromLevel_codec = FieldCodec.ForInt32(98u);

	private RepeatedField<int> DifficultiesFromLevel_ = CommonFields.DefaultInts;

	public const int SingleSupplyCostFieldNumber = 13;

	private int SingleSupplyCost_;

	public const int CommanderEffectGroupIdFieldNumber = 14;

	private int CommanderEffectGroupId_;

	public const int FeaturedCharacterGroupIdFieldNumber = 15;

	private int FeaturedCharacterGroupId_;

	public const int MapGridCountXFieldNumber = 16;

	private int MapGridCountX_;

	public const int MapGridCountYFieldNumber = 17;

	private int MapGridCountY_;

	public const int FriendlyGridMoveCostFieldNumber = 18;

	private int FriendlyGridMoveCost_;

	public const int EnemyGridMoveCostFieldNumber = 19;

	private int EnemyGridMoveCost_;

	public const int InitialSupplyFieldNumber = 20;

	private int InitialSupply_;

	public const int EquipSeparatorTypeFieldNumber = 21;

	private EquipSeparatorType EquipSeparatorType_;

	public const int MaxTeamDeputyCountFieldNumber = 22;

	private int MaxTeamDeputyCount_;

	public const int MaxSupplyFieldNumber = 23;

	private int MaxSupply_;

	public const int BattleSupplyBaseCostFieldNumber = 24;

	private int BattleSupplyBaseCost_;

	public const int BattleSupplyExtraCostFieldNumber = 25;

	private static readonly FieldCodec<SupplyExtraCostItem> _repeated_BattleSupplyExtraCost_codec = FieldCodec.ForMessage(202u, SupplyExtraCostItem.Parser);

	private RepeatedField<SupplyExtraCostItem> BattleSupplyExtraCost_ = CommonFields.DefaultSupplyExtraCostItems;

	public const int BattleSupplyTurnCostFieldNumber = 26;

	private static readonly FieldCodec<SupplyTurnCostItem> _repeated_BattleSupplyTurnCost_codec = FieldCodec.ForMessage(210u, SupplyTurnCostItem.Parser);

	private RepeatedField<SupplyTurnCostItem> BattleSupplyTurnCost_ = CommonFields.DefaultSupplyTurnCostItems;

	public const int BattleHpInheritMinPercentFieldNumber = 27;

	private int BattleHpInheritMinPercent_;

	public const int BattleDefendNpcActorIdBaseFieldNumber = 28;

	private int BattleDefendNpcActorIdBase_;

	public const int SubTitleStrKeyFieldNumber = 29;

	private string SubTitleStrKey_ = "";

	public const int BattleNameStrKeyFieldNumber = 30;

	private string BattleNameStrKey_ = "";

	public const int TeamNameAStrKeyFieldNumber = 31;

	private string TeamNameAStrKey_ = "";

	public const int TeamNameBStrKeyFieldNumber = 32;

	private string TeamNameBStrKey_ = "";

	public const int TargetTextStrKeyFieldNumber = 33;

	private string TargetTextStrKey_ = "";

	public const int BackTextStrKeyFieldNumber = 34;

	private string BackTextStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataMajorBattleFieldEntryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataMajorBattleFieldEntryInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int OperationalActivityId
	{
		get
		{
			return OperationalActivityId_;
		}
		set
		{
			OperationalActivityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MapId
	{
		get
		{
			return MapId_;
		}
		set
		{
			MapId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CommanderCount
	{
		get
		{
			return CommanderCount_;
		}
		set
		{
			CommanderCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MinDeputyCount
	{
		get
		{
			return MinDeputyCount_;
		}
		set
		{
			MinDeputyCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaxDeputyCount
	{
		get
		{
			return MaxDeputyCount_;
		}
		set
		{
			MaxDeputyCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BaseDailyActionCount
	{
		get
		{
			return BaseDailyActionCount_;
		}
		set
		{
			BaseDailyActionCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BaseMoveCost
	{
		get
		{
			return BaseMoveCost_;
		}
		set
		{
			BaseMoveCost_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MinDeployDeputyCount
	{
		get
		{
			return MinDeployDeputyCount_;
		}
		set
		{
			MinDeployDeputyCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> AllowedDifficulties => AllowedDifficulties_;

	[DebuggerNonUserCode]
	public RepeatedField<int> DifficultiesFromLevel => DifficultiesFromLevel_;

	[DebuggerNonUserCode]
	public int SingleSupplyCost
	{
		get
		{
			return SingleSupplyCost_;
		}
		set
		{
			SingleSupplyCost_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CommanderEffectGroupId
	{
		get
		{
			return CommanderEffectGroupId_;
		}
		set
		{
			CommanderEffectGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FeaturedCharacterGroupId
	{
		get
		{
			return FeaturedCharacterGroupId_;
		}
		set
		{
			FeaturedCharacterGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MapGridCountX
	{
		get
		{
			return MapGridCountX_;
		}
		set
		{
			MapGridCountX_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MapGridCountY
	{
		get
		{
			return MapGridCountY_;
		}
		set
		{
			MapGridCountY_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FriendlyGridMoveCost
	{
		get
		{
			return FriendlyGridMoveCost_;
		}
		set
		{
			FriendlyGridMoveCost_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EnemyGridMoveCost
	{
		get
		{
			return EnemyGridMoveCost_;
		}
		set
		{
			EnemyGridMoveCost_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int InitialSupply
	{
		get
		{
			return InitialSupply_;
		}
		set
		{
			InitialSupply_ = value;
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
	public int MaxTeamDeputyCount
	{
		get
		{
			return MaxTeamDeputyCount_;
		}
		set
		{
			MaxTeamDeputyCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaxSupply
	{
		get
		{
			return MaxSupply_;
		}
		set
		{
			MaxSupply_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleSupplyBaseCost
	{
		get
		{
			return BattleSupplyBaseCost_;
		}
		set
		{
			BattleSupplyBaseCost_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<SupplyExtraCostItem> BattleSupplyExtraCost => BattleSupplyExtraCost_;

	[DebuggerNonUserCode]
	public RepeatedField<SupplyTurnCostItem> BattleSupplyTurnCost => BattleSupplyTurnCost_;

	[DebuggerNonUserCode]
	public int BattleHpInheritMinPercent
	{
		get
		{
			return BattleHpInheritMinPercent_;
		}
		set
		{
			BattleHpInheritMinPercent_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleDefendNpcActorIdBase
	{
		get
		{
			return BattleDefendNpcActorIdBase_;
		}
		set
		{
			BattleDefendNpcActorIdBase_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string SubTitleStrKey
	{
		get
		{
			return SubTitleStrKey_;
		}
		set
		{
			SubTitleStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string SubTitle => ConfigDataUtils._0024Shb(SubTitleStrKey);

	[DebuggerNonUserCode]
	public string BattleNameStrKey
	{
		get
		{
			return BattleNameStrKey_;
		}
		set
		{
			BattleNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string BattleName => ConfigDataUtils._0024Shb(BattleNameStrKey);

	[DebuggerNonUserCode]
	public string TeamNameAStrKey
	{
		get
		{
			return TeamNameAStrKey_;
		}
		set
		{
			TeamNameAStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string TeamNameA => ConfigDataUtils._0024Shb(TeamNameAStrKey);

	[DebuggerNonUserCode]
	public string TeamNameBStrKey
	{
		get
		{
			return TeamNameBStrKey_;
		}
		set
		{
			TeamNameBStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string TeamNameB => ConfigDataUtils._0024Shb(TeamNameBStrKey);

	[DebuggerNonUserCode]
	public string TargetTextStrKey
	{
		get
		{
			return TargetTextStrKey_;
		}
		set
		{
			TargetTextStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string TargetText => ConfigDataUtils._0024Shb(TargetTextStrKey);

	[DebuggerNonUserCode]
	public string BackTextStrKey
	{
		get
		{
			return BackTextStrKey_;
		}
		set
		{
			BackTextStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string BackText => ConfigDataUtils._0024Shb(BackTextStrKey);

	[DebuggerNonUserCode]
	public ConfigDataMajorBattleFieldEntryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMajorBattleFieldEntryInfo(ConfigDataMajorBattleFieldEntryInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		OperationalActivityId_ = p1.OperationalActivityId_;
		MapId_ = p1.MapId_;
		CommanderCount_ = p1.CommanderCount_;
		MinDeputyCount_ = p1.MinDeputyCount_;
		MaxDeputyCount_ = p1.MaxDeputyCount_;
		BaseDailyActionCount_ = p1.BaseDailyActionCount_;
		BaseMoveCost_ = p1.BaseMoveCost_;
		MinDeployDeputyCount_ = p1.MinDeployDeputyCount_;
		AllowedDifficulties_ = p1.AllowedDifficulties_.Clone();
		DifficultiesFromLevel_ = p1.DifficultiesFromLevel_.Clone();
		SingleSupplyCost_ = p1.SingleSupplyCost_;
		CommanderEffectGroupId_ = p1.CommanderEffectGroupId_;
		FeaturedCharacterGroupId_ = p1.FeaturedCharacterGroupId_;
		MapGridCountX_ = p1.MapGridCountX_;
		MapGridCountY_ = p1.MapGridCountY_;
		FriendlyGridMoveCost_ = p1.FriendlyGridMoveCost_;
		EnemyGridMoveCost_ = p1.EnemyGridMoveCost_;
		InitialSupply_ = p1.InitialSupply_;
		EquipSeparatorType_ = p1.EquipSeparatorType_;
		MaxTeamDeputyCount_ = p1.MaxTeamDeputyCount_;
		MaxSupply_ = p1.MaxSupply_;
		BattleSupplyBaseCost_ = p1.BattleSupplyBaseCost_;
		BattleSupplyExtraCost_ = p1.BattleSupplyExtraCost_.Clone();
		BattleSupplyTurnCost_ = p1.BattleSupplyTurnCost_.Clone();
		BattleHpInheritMinPercent_ = p1.BattleHpInheritMinPercent_;
		BattleDefendNpcActorIdBase_ = p1.BattleDefendNpcActorIdBase_;
		SubTitleStrKey_ = p1.SubTitleStrKey_;
		BattleNameStrKey_ = p1.BattleNameStrKey_;
		TeamNameAStrKey_ = p1.TeamNameAStrKey_;
		TeamNameBStrKey_ = p1.TeamNameBStrKey_;
		TargetTextStrKey_ = p1.TargetTextStrKey_;
		BackTextStrKey_ = p1.BackTextStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMajorBattleFieldEntryInfo Clone()
	{
		return new ConfigDataMajorBattleFieldEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataMajorBattleFieldEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMajorBattleFieldEntryInfo p1)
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
		if (OperationalActivityId != p1.OperationalActivityId)
		{
			return false;
		}
		if (MapId != p1.MapId)
		{
			return false;
		}
		if (CommanderCount != p1.CommanderCount)
		{
			return false;
		}
		if (MinDeputyCount != p1.MinDeputyCount)
		{
			return false;
		}
		if (MaxDeputyCount != p1.MaxDeputyCount)
		{
			return false;
		}
		if (BaseDailyActionCount != p1.BaseDailyActionCount)
		{
			return false;
		}
		if (BaseMoveCost != p1.BaseMoveCost)
		{
			return false;
		}
		if (MinDeployDeputyCount != p1.MinDeployDeputyCount)
		{
			return false;
		}
		if (!AllowedDifficulties_.Equals(p1.AllowedDifficulties_))
		{
			return false;
		}
		if (!DifficultiesFromLevel_.Equals(p1.DifficultiesFromLevel_))
		{
			return false;
		}
		if (SingleSupplyCost != p1.SingleSupplyCost)
		{
			return false;
		}
		if (CommanderEffectGroupId != p1.CommanderEffectGroupId)
		{
			return false;
		}
		if (FeaturedCharacterGroupId != p1.FeaturedCharacterGroupId)
		{
			return false;
		}
		if (MapGridCountX != p1.MapGridCountX)
		{
			return false;
		}
		if (MapGridCountY != p1.MapGridCountY)
		{
			return false;
		}
		if (FriendlyGridMoveCost != p1.FriendlyGridMoveCost)
		{
			return false;
		}
		if (EnemyGridMoveCost != p1.EnemyGridMoveCost)
		{
			return false;
		}
		if (InitialSupply != p1.InitialSupply)
		{
			return false;
		}
		if (EquipSeparatorType != p1.EquipSeparatorType)
		{
			return false;
		}
		if (MaxTeamDeputyCount != p1.MaxTeamDeputyCount)
		{
			return false;
		}
		if (MaxSupply != p1.MaxSupply)
		{
			return false;
		}
		if (BattleSupplyBaseCost != p1.BattleSupplyBaseCost)
		{
			return false;
		}
		if (!BattleSupplyExtraCost_.Equals(p1.BattleSupplyExtraCost_))
		{
			return false;
		}
		if (!BattleSupplyTurnCost_.Equals(p1.BattleSupplyTurnCost_))
		{
			return false;
		}
		if (BattleHpInheritMinPercent != p1.BattleHpInheritMinPercent)
		{
			return false;
		}
		if (BattleDefendNpcActorIdBase != p1.BattleDefendNpcActorIdBase)
		{
			return false;
		}
		if (SubTitleStrKey != p1.SubTitleStrKey)
		{
			return false;
		}
		if (BattleNameStrKey != p1.BattleNameStrKey)
		{
			return false;
		}
		if (TeamNameAStrKey != p1.TeamNameAStrKey)
		{
			return false;
		}
		if (TeamNameBStrKey != p1.TeamNameBStrKey)
		{
			return false;
		}
		if (TargetTextStrKey != p1.TargetTextStrKey)
		{
			return false;
		}
		if (BackTextStrKey != p1.BackTextStrKey)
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
		if (OperationalActivityId != 0)
		{
			num ^= OperationalActivityId.GetHashCode();
		}
		if (MapId != 0)
		{
			num ^= MapId.GetHashCode();
		}
		if (CommanderCount != 0)
		{
			num ^= CommanderCount.GetHashCode();
		}
		if (MinDeputyCount != 0)
		{
			num ^= MinDeputyCount.GetHashCode();
		}
		if (MaxDeputyCount != 0)
		{
			num ^= MaxDeputyCount.GetHashCode();
		}
		if (BaseDailyActionCount != 0)
		{
			num ^= BaseDailyActionCount.GetHashCode();
		}
		if (BaseMoveCost != 0)
		{
			num ^= BaseMoveCost.GetHashCode();
		}
		if (MinDeployDeputyCount != 0)
		{
			num ^= MinDeployDeputyCount.GetHashCode();
		}
		num ^= AllowedDifficulties_.GetHashCode();
		num ^= DifficultiesFromLevel_.GetHashCode();
		if (SingleSupplyCost != 0)
		{
			num ^= SingleSupplyCost.GetHashCode();
		}
		if (CommanderEffectGroupId != 0)
		{
			num ^= CommanderEffectGroupId.GetHashCode();
		}
		if (FeaturedCharacterGroupId != 0)
		{
			num ^= FeaturedCharacterGroupId.GetHashCode();
		}
		if (MapGridCountX != 0)
		{
			num ^= MapGridCountX.GetHashCode();
		}
		if (MapGridCountY != 0)
		{
			num ^= MapGridCountY.GetHashCode();
		}
		if (FriendlyGridMoveCost != 0)
		{
			num ^= FriendlyGridMoveCost.GetHashCode();
		}
		if (EnemyGridMoveCost != 0)
		{
			num ^= EnemyGridMoveCost.GetHashCode();
		}
		if (InitialSupply != 0)
		{
			num ^= InitialSupply.GetHashCode();
		}
		if (EquipSeparatorType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			num ^= EquipSeparatorType.GetHashCode();
		}
		if (MaxTeamDeputyCount != 0)
		{
			num ^= MaxTeamDeputyCount.GetHashCode();
		}
		if (MaxSupply != 0)
		{
			num ^= MaxSupply.GetHashCode();
		}
		if (BattleSupplyBaseCost != 0)
		{
			num ^= BattleSupplyBaseCost.GetHashCode();
		}
		num ^= BattleSupplyExtraCost_.GetHashCode();
		num ^= BattleSupplyTurnCost_.GetHashCode();
		if (BattleHpInheritMinPercent != 0)
		{
			num ^= BattleHpInheritMinPercent.GetHashCode();
		}
		if (BattleDefendNpcActorIdBase != 0)
		{
			num ^= BattleDefendNpcActorIdBase.GetHashCode();
		}
		if (SubTitleStrKey.Length != 0)
		{
			num ^= SubTitleStrKey.GetHashCode();
		}
		if (BattleNameStrKey.Length != 0)
		{
			num ^= BattleNameStrKey.GetHashCode();
		}
		if (TeamNameAStrKey.Length != 0)
		{
			num ^= TeamNameAStrKey.GetHashCode();
		}
		if (TeamNameBStrKey.Length != 0)
		{
			num ^= TeamNameBStrKey.GetHashCode();
		}
		if (TargetTextStrKey.Length != 0)
		{
			num ^= TargetTextStrKey.GetHashCode();
		}
		if (BackTextStrKey.Length != 0)
		{
			num ^= BackTextStrKey.GetHashCode();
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
		if (OperationalActivityId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(OperationalActivityId);
		}
		if (MapId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(MapId);
		}
		if (CommanderCount != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(CommanderCount);
		}
		if (MinDeputyCount != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(MinDeputyCount);
		}
		if (MaxDeputyCount != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(MaxDeputyCount);
		}
		if (BaseDailyActionCount != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(BaseDailyActionCount);
		}
		if (BaseMoveCost != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(BaseMoveCost);
		}
		if (MinDeployDeputyCount != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(MinDeployDeputyCount);
		}
		AllowedDifficulties_.WriteTo(p1, _repeated_AllowedDifficulties_codec);
		DifficultiesFromLevel_.WriteTo(p1, _repeated_DifficultiesFromLevel_codec);
		if (SingleSupplyCost != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(SingleSupplyCost);
		}
		if (CommanderEffectGroupId != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(CommanderEffectGroupId);
		}
		if (FeaturedCharacterGroupId != 0)
		{
			p1.WriteRawTag(120);
			p1.WriteInt32(FeaturedCharacterGroupId);
		}
		if (MapGridCountX != 0)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteInt32(MapGridCountX);
		}
		if (MapGridCountY != 0)
		{
			p1.WriteRawTag(136, 1);
			p1.WriteInt32(MapGridCountY);
		}
		if (FriendlyGridMoveCost != 0)
		{
			p1.WriteRawTag(144, 1);
			p1.WriteInt32(FriendlyGridMoveCost);
		}
		if (EnemyGridMoveCost != 0)
		{
			p1.WriteRawTag(152, 1);
			p1.WriteInt32(EnemyGridMoveCost);
		}
		if (InitialSupply != 0)
		{
			p1.WriteRawTag(160, 1);
			p1.WriteInt32(InitialSupply);
		}
		if (EquipSeparatorType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			p1.WriteRawTag(168, 1);
			p1.WriteEnum((int)EquipSeparatorType);
		}
		if (MaxTeamDeputyCount != 0)
		{
			p1.WriteRawTag(176, 1);
			p1.WriteInt32(MaxTeamDeputyCount);
		}
		if (MaxSupply != 0)
		{
			p1.WriteRawTag(184, 1);
			p1.WriteInt32(MaxSupply);
		}
		if (BattleSupplyBaseCost != 0)
		{
			p1.WriteRawTag(192, 1);
			p1.WriteInt32(BattleSupplyBaseCost);
		}
		BattleSupplyExtraCost_.WriteTo(p1, _repeated_BattleSupplyExtraCost_codec);
		BattleSupplyTurnCost_.WriteTo(p1, _repeated_BattleSupplyTurnCost_codec);
		if (BattleHpInheritMinPercent != 0)
		{
			p1.WriteRawTag(216, 1);
			p1.WriteInt32(BattleHpInheritMinPercent);
		}
		if (BattleDefendNpcActorIdBase != 0)
		{
			p1.WriteRawTag(224, 1);
			p1.WriteInt32(BattleDefendNpcActorIdBase);
		}
		if (SubTitleStrKey.Length != 0)
		{
			p1.WriteRawTag(234, 1);
			p1.WriteString(SubTitleStrKey);
		}
		if (BattleNameStrKey.Length != 0)
		{
			p1.WriteRawTag(242, 1);
			p1.WriteString(BattleNameStrKey);
		}
		if (TeamNameAStrKey.Length != 0)
		{
			p1.WriteRawTag(250, 1);
			p1.WriteString(TeamNameAStrKey);
		}
		if (TeamNameBStrKey.Length != 0)
		{
			p1.WriteRawTag(130, 2);
			p1.WriteString(TeamNameBStrKey);
		}
		if (TargetTextStrKey.Length != 0)
		{
			p1.WriteRawTag(138, 2);
			p1.WriteString(TargetTextStrKey);
		}
		if (BackTextStrKey.Length != 0)
		{
			p1.WriteRawTag(146, 2);
			p1.WriteString(BackTextStrKey);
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
		if (OperationalActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OperationalActivityId);
		}
		if (MapId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MapId);
		}
		if (CommanderCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CommanderCount);
		}
		if (MinDeputyCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MinDeputyCount);
		}
		if (MaxDeputyCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxDeputyCount);
		}
		if (BaseDailyActionCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BaseDailyActionCount);
		}
		if (BaseMoveCost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BaseMoveCost);
		}
		if (MinDeployDeputyCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MinDeployDeputyCount);
		}
		num += AllowedDifficulties_.CalculateSize(_repeated_AllowedDifficulties_codec);
		num += DifficultiesFromLevel_.CalculateSize(_repeated_DifficultiesFromLevel_codec);
		if (SingleSupplyCost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SingleSupplyCost);
		}
		if (CommanderEffectGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CommanderEffectGroupId);
		}
		if (FeaturedCharacterGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FeaturedCharacterGroupId);
		}
		if (MapGridCountX != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(MapGridCountX);
		}
		if (MapGridCountY != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(MapGridCountY);
		}
		if (FriendlyGridMoveCost != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(FriendlyGridMoveCost);
		}
		if (EnemyGridMoveCost != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(EnemyGridMoveCost);
		}
		if (InitialSupply != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(InitialSupply);
		}
		if (EquipSeparatorType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)EquipSeparatorType);
		}
		if (MaxTeamDeputyCount != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(MaxTeamDeputyCount);
		}
		if (MaxSupply != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(MaxSupply);
		}
		if (BattleSupplyBaseCost != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BattleSupplyBaseCost);
		}
		num += BattleSupplyExtraCost_.CalculateSize(_repeated_BattleSupplyExtraCost_codec);
		num += BattleSupplyTurnCost_.CalculateSize(_repeated_BattleSupplyTurnCost_codec);
		if (BattleHpInheritMinPercent != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BattleHpInheritMinPercent);
		}
		if (BattleDefendNpcActorIdBase != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BattleDefendNpcActorIdBase);
		}
		if (SubTitleStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(SubTitleStrKey);
		}
		if (BattleNameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(BattleNameStrKey);
		}
		if (TeamNameAStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(TeamNameAStrKey);
		}
		if (TeamNameBStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(TeamNameBStrKey);
		}
		if (TargetTextStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(TargetTextStrKey);
		}
		if (BackTextStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(BackTextStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataMajorBattleFieldEntryInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.OperationalActivityId != 0)
		{
			OperationalActivityId = p1.OperationalActivityId;
		}
		if (p1.MapId != 0)
		{
			MapId = p1.MapId;
		}
		if (p1.CommanderCount != 0)
		{
			CommanderCount = p1.CommanderCount;
		}
		if (p1.MinDeputyCount != 0)
		{
			MinDeputyCount = p1.MinDeputyCount;
		}
		if (p1.MaxDeputyCount != 0)
		{
			MaxDeputyCount = p1.MaxDeputyCount;
		}
		if (p1.BaseDailyActionCount != 0)
		{
			BaseDailyActionCount = p1.BaseDailyActionCount;
		}
		if (p1.BaseMoveCost != 0)
		{
			BaseMoveCost = p1.BaseMoveCost;
		}
		if (p1.MinDeployDeputyCount != 0)
		{
			MinDeployDeputyCount = p1.MinDeployDeputyCount;
		}
		if (AllowedDifficulties_ == CommonFields.DefaultInts)
		{
			AllowedDifficulties_ = CommonFields.TempInts;
			AllowedDifficulties_.Add(p1.AllowedDifficulties_);
			if (AllowedDifficulties_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				AllowedDifficulties_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			AllowedDifficulties_.Add(p1.AllowedDifficulties_);
		}
		if (DifficultiesFromLevel_ == CommonFields.DefaultInts)
		{
			DifficultiesFromLevel_ = CommonFields.TempInts;
			DifficultiesFromLevel_.Add(p1.DifficultiesFromLevel_);
			if (DifficultiesFromLevel_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				DifficultiesFromLevel_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			DifficultiesFromLevel_.Add(p1.DifficultiesFromLevel_);
		}
		if (p1.SingleSupplyCost != 0)
		{
			SingleSupplyCost = p1.SingleSupplyCost;
		}
		if (p1.CommanderEffectGroupId != 0)
		{
			CommanderEffectGroupId = p1.CommanderEffectGroupId;
		}
		if (p1.FeaturedCharacterGroupId != 0)
		{
			FeaturedCharacterGroupId = p1.FeaturedCharacterGroupId;
		}
		if (p1.MapGridCountX != 0)
		{
			MapGridCountX = p1.MapGridCountX;
		}
		if (p1.MapGridCountY != 0)
		{
			MapGridCountY = p1.MapGridCountY;
		}
		if (p1.FriendlyGridMoveCost != 0)
		{
			FriendlyGridMoveCost = p1.FriendlyGridMoveCost;
		}
		if (p1.EnemyGridMoveCost != 0)
		{
			EnemyGridMoveCost = p1.EnemyGridMoveCost;
		}
		if (p1.InitialSupply != 0)
		{
			InitialSupply = p1.InitialSupply;
		}
		if (p1.EquipSeparatorType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			EquipSeparatorType = p1.EquipSeparatorType;
		}
		if (p1.MaxTeamDeputyCount != 0)
		{
			MaxTeamDeputyCount = p1.MaxTeamDeputyCount;
		}
		if (p1.MaxSupply != 0)
		{
			MaxSupply = p1.MaxSupply;
		}
		if (p1.BattleSupplyBaseCost != 0)
		{
			BattleSupplyBaseCost = p1.BattleSupplyBaseCost;
		}
		if (BattleSupplyExtraCost_ == CommonFields.DefaultSupplyExtraCostItems)
		{
			BattleSupplyExtraCost_ = CommonFields.TempSupplyExtraCostItems;
			BattleSupplyExtraCost_.Add(p1.BattleSupplyExtraCost_);
			if (BattleSupplyExtraCost_.Count != 0)
			{
				CommonFields.TempSupplyExtraCostItems = new RepeatedField<SupplyExtraCostItem>();
			}
			else
			{
				BattleSupplyExtraCost_ = CommonFields.DefaultSupplyExtraCostItems;
			}
		}
		else
		{
			BattleSupplyExtraCost_.Add(p1.BattleSupplyExtraCost_);
		}
		if (BattleSupplyTurnCost_ == CommonFields.DefaultSupplyTurnCostItems)
		{
			BattleSupplyTurnCost_ = CommonFields.TempSupplyTurnCostItems;
			BattleSupplyTurnCost_.Add(p1.BattleSupplyTurnCost_);
			if (BattleSupplyTurnCost_.Count != 0)
			{
				CommonFields.TempSupplyTurnCostItems = new RepeatedField<SupplyTurnCostItem>();
			}
			else
			{
				BattleSupplyTurnCost_ = CommonFields.DefaultSupplyTurnCostItems;
			}
		}
		else
		{
			BattleSupplyTurnCost_.Add(p1.BattleSupplyTurnCost_);
		}
		if (p1.BattleHpInheritMinPercent != 0)
		{
			BattleHpInheritMinPercent = p1.BattleHpInheritMinPercent;
		}
		if (p1.BattleDefendNpcActorIdBase != 0)
		{
			BattleDefendNpcActorIdBase = p1.BattleDefendNpcActorIdBase;
		}
		if (p1.SubTitleStrKey.Length != 0)
		{
			SubTitleStrKey = p1.SubTitleStrKey;
		}
		if (p1.BattleNameStrKey.Length != 0)
		{
			BattleNameStrKey = p1.BattleNameStrKey;
		}
		if (p1.TeamNameAStrKey.Length != 0)
		{
			TeamNameAStrKey = p1.TeamNameAStrKey;
		}
		if (p1.TeamNameBStrKey.Length != 0)
		{
			TeamNameBStrKey = p1.TeamNameBStrKey;
		}
		if (p1.TargetTextStrKey.Length != 0)
		{
			TargetTextStrKey = p1.TargetTextStrKey;
		}
		if (p1.BackTextStrKey.Length != 0)
		{
			BackTextStrKey = p1.BackTextStrKey;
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
				OperationalActivityId = p1.ReadInt32();
				break;
			case 32u:
				MapId = p1.ReadInt32();
				break;
			case 40u:
				CommanderCount = p1.ReadInt32();
				break;
			case 48u:
				MinDeputyCount = p1.ReadInt32();
				break;
			case 56u:
				MaxDeputyCount = p1.ReadInt32();
				break;
			case 64u:
				BaseDailyActionCount = p1.ReadInt32();
				break;
			case 72u:
				BaseMoveCost = p1.ReadInt32();
				break;
			case 80u:
				MinDeployDeputyCount = p1.ReadInt32();
				break;
			case 88u:
			case 90u:
				if (AllowedDifficulties_ == CommonFields.DefaultInts)
				{
					AllowedDifficulties_ = CommonFields.TempInts;
					AllowedDifficulties_.AddEntriesFrom(p1, _repeated_AllowedDifficulties_codec);
					if (AllowedDifficulties_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						AllowedDifficulties_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					AllowedDifficulties_.AddEntriesFrom(p1, _repeated_AllowedDifficulties_codec);
				}
				break;
			case 96u:
			case 98u:
				if (DifficultiesFromLevel_ == CommonFields.DefaultInts)
				{
					DifficultiesFromLevel_ = CommonFields.TempInts;
					DifficultiesFromLevel_.AddEntriesFrom(p1, _repeated_DifficultiesFromLevel_codec);
					if (DifficultiesFromLevel_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						DifficultiesFromLevel_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					DifficultiesFromLevel_.AddEntriesFrom(p1, _repeated_DifficultiesFromLevel_codec);
				}
				break;
			case 104u:
				SingleSupplyCost = p1.ReadInt32();
				break;
			case 112u:
				CommanderEffectGroupId = p1.ReadInt32();
				break;
			case 120u:
				FeaturedCharacterGroupId = p1.ReadInt32();
				break;
			case 128u:
				MapGridCountX = p1.ReadInt32();
				break;
			case 136u:
				MapGridCountY = p1.ReadInt32();
				break;
			case 144u:
				FriendlyGridMoveCost = p1.ReadInt32();
				break;
			case 152u:
				EnemyGridMoveCost = p1.ReadInt32();
				break;
			case 160u:
				InitialSupply = p1.ReadInt32();
				break;
			case 168u:
				EquipSeparatorType_ = (EquipSeparatorType)p1.ReadEnum();
				break;
			case 176u:
				MaxTeamDeputyCount = p1.ReadInt32();
				break;
			case 184u:
				MaxSupply = p1.ReadInt32();
				break;
			case 192u:
				BattleSupplyBaseCost = p1.ReadInt32();
				break;
			case 202u:
				if (BattleSupplyExtraCost_ == CommonFields.DefaultSupplyExtraCostItems)
				{
					BattleSupplyExtraCost_ = CommonFields.TempSupplyExtraCostItems;
					BattleSupplyExtraCost_.AddEntriesFrom(p1, _repeated_BattleSupplyExtraCost_codec);
					if (BattleSupplyExtraCost_.Count != 0)
					{
						CommonFields.TempSupplyExtraCostItems = new RepeatedField<SupplyExtraCostItem>();
					}
					else
					{
						BattleSupplyExtraCost_ = CommonFields.DefaultSupplyExtraCostItems;
					}
				}
				else
				{
					BattleSupplyExtraCost_.AddEntriesFrom(p1, _repeated_BattleSupplyExtraCost_codec);
				}
				break;
			case 210u:
				if (BattleSupplyTurnCost_ == CommonFields.DefaultSupplyTurnCostItems)
				{
					BattleSupplyTurnCost_ = CommonFields.TempSupplyTurnCostItems;
					BattleSupplyTurnCost_.AddEntriesFrom(p1, _repeated_BattleSupplyTurnCost_codec);
					if (BattleSupplyTurnCost_.Count != 0)
					{
						CommonFields.TempSupplyTurnCostItems = new RepeatedField<SupplyTurnCostItem>();
					}
					else
					{
						BattleSupplyTurnCost_ = CommonFields.DefaultSupplyTurnCostItems;
					}
				}
				else
				{
					BattleSupplyTurnCost_.AddEntriesFrom(p1, _repeated_BattleSupplyTurnCost_codec);
				}
				break;
			case 216u:
				BattleHpInheritMinPercent = p1.ReadInt32();
				break;
			case 224u:
				BattleDefendNpcActorIdBase = p1.ReadInt32();
				break;
			case 234u:
				SubTitleStrKey = string.Intern(p1.ReadString());
				break;
			case 242u:
				BattleNameStrKey = string.Intern(p1.ReadString());
				break;
			case 250u:
				TeamNameAStrKey = string.Intern(p1.ReadString());
				break;
			case 258u:
				TeamNameBStrKey = string.Intern(p1.ReadString());
				break;
			case 266u:
				TargetTextStrKey = string.Intern(p1.ReadString());
				break;
			case 274u:
				BackTextStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
