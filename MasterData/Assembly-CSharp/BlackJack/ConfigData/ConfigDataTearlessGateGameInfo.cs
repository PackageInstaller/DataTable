using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTearlessGateGameInfo : IMessage<ConfigDataTearlessGateGameInfo>, IMessage, IEquatable<ConfigDataTearlessGateGameInfo>, IDeepCloneable<ConfigDataTearlessGateGameInfo>
{
	private static readonly MessageParser<ConfigDataTearlessGateGameInfo> _parser = new MessageParser<ConfigDataTearlessGateGameInfo>(() => new ConfigDataTearlessGateGameInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int InitGroupInfoIdFieldNumber = 3;

	private int InitGroupInfoId_;

	public const int FatigueRuleGroupFieldNumber = 4;

	private int FatigueRuleGroup_;

	public const int FatigueCostRuleGroupFieldNumber = 5;

	private int FatigueCostRuleGroup_;

	public const int MaxFatigueValueFieldNumber = 6;

	private int MaxFatigueValue_;

	public const int BattleGridHpRuleGroupFieldNumber = 7;

	private int BattleGridHpRuleGroup_;

	public const int WeeklyRewardRuleGroupFieldNumber = 8;

	private int WeeklyRewardRuleGroup_;

	public const int OpenLevelShopFieldNumber = 9;

	private bool OpenLevelShop_;

	public const int EnergyCostListFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_EnergyCostList_codec = FieldCodec.ForInt32(82u);

	private RepeatedField<int> EnergyCostList_ = CommonFields.DefaultInts;

	public const int MissionListFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_MissionList_codec = FieldCodec.ForInt32(90u);

	private RepeatedField<int> MissionList_ = CommonFields.DefaultInts;

	public const int VersionTypeFieldNumber = 12;

	private TearlessGateGameVersionType VersionType_;

	public const int UnlockCondListFieldNumber = 13;

	private static readonly FieldCodec<ConditionInfo> _repeated_UnlockCondList_codec = FieldCodec.ForMessage(106u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> UnlockCondList_ = CommonFields.DefaultConditionInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTearlessGateGameInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTearlessGateGameInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int InitGroupInfoId
	{
		get
		{
			return InitGroupInfoId_;
		}
		set
		{
			InitGroupInfoId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FatigueRuleGroup
	{
		get
		{
			return FatigueRuleGroup_;
		}
		set
		{
			FatigueRuleGroup_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FatigueCostRuleGroup
	{
		get
		{
			return FatigueCostRuleGroup_;
		}
		set
		{
			FatigueCostRuleGroup_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaxFatigueValue
	{
		get
		{
			return MaxFatigueValue_;
		}
		set
		{
			MaxFatigueValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleGridHpRuleGroup
	{
		get
		{
			return BattleGridHpRuleGroup_;
		}
		set
		{
			BattleGridHpRuleGroup_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WeeklyRewardRuleGroup
	{
		get
		{
			return WeeklyRewardRuleGroup_;
		}
		set
		{
			WeeklyRewardRuleGroup_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool OpenLevelShop
	{
		get
		{
			return OpenLevelShop_;
		}
		set
		{
			OpenLevelShop_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> EnergyCostList => EnergyCostList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> MissionList => MissionList_;

	[DebuggerNonUserCode]
	public TearlessGateGameVersionType VersionType
	{
		get
		{
			return VersionType_;
		}
		set
		{
			VersionType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> UnlockCondList => UnlockCondList_;

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateGameInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateGameInfo(ConfigDataTearlessGateGameInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		InitGroupInfoId_ = p1.InitGroupInfoId_;
		FatigueRuleGroup_ = p1.FatigueRuleGroup_;
		FatigueCostRuleGroup_ = p1.FatigueCostRuleGroup_;
		MaxFatigueValue_ = p1.MaxFatigueValue_;
		BattleGridHpRuleGroup_ = p1.BattleGridHpRuleGroup_;
		WeeklyRewardRuleGroup_ = p1.WeeklyRewardRuleGroup_;
		OpenLevelShop_ = p1.OpenLevelShop_;
		EnergyCostList_ = p1.EnergyCostList_.Clone();
		MissionList_ = p1.MissionList_.Clone();
		VersionType_ = p1.VersionType_;
		UnlockCondList_ = p1.UnlockCondList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateGameInfo Clone()
	{
		return new ConfigDataTearlessGateGameInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataTearlessGateGameInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTearlessGateGameInfo p1)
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
		if (InitGroupInfoId != p1.InitGroupInfoId)
		{
			return false;
		}
		if (FatigueRuleGroup != p1.FatigueRuleGroup)
		{
			return false;
		}
		if (FatigueCostRuleGroup != p1.FatigueCostRuleGroup)
		{
			return false;
		}
		if (MaxFatigueValue != p1.MaxFatigueValue)
		{
			return false;
		}
		if (BattleGridHpRuleGroup != p1.BattleGridHpRuleGroup)
		{
			return false;
		}
		if (WeeklyRewardRuleGroup != p1.WeeklyRewardRuleGroup)
		{
			return false;
		}
		if (OpenLevelShop != p1.OpenLevelShop)
		{
			return false;
		}
		if (!EnergyCostList_.Equals(p1.EnergyCostList_))
		{
			return false;
		}
		if (!MissionList_.Equals(p1.MissionList_))
		{
			return false;
		}
		if (VersionType != p1.VersionType)
		{
			return false;
		}
		if (!UnlockCondList_.Equals(p1.UnlockCondList_))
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
		if (InitGroupInfoId != 0)
		{
			num ^= InitGroupInfoId.GetHashCode();
		}
		if (FatigueRuleGroup != 0)
		{
			num ^= FatigueRuleGroup.GetHashCode();
		}
		if (FatigueCostRuleGroup != 0)
		{
			num ^= FatigueCostRuleGroup.GetHashCode();
		}
		if (MaxFatigueValue != 0)
		{
			num ^= MaxFatigueValue.GetHashCode();
		}
		if (BattleGridHpRuleGroup != 0)
		{
			num ^= BattleGridHpRuleGroup.GetHashCode();
		}
		if (WeeklyRewardRuleGroup != 0)
		{
			num ^= WeeklyRewardRuleGroup.GetHashCode();
		}
		if (OpenLevelShop)
		{
			num ^= OpenLevelShop.GetHashCode();
		}
		num ^= EnergyCostList_.GetHashCode();
		num ^= MissionList_.GetHashCode();
		if (VersionType != TearlessGateGameVersionType.TearlessGateGameVersionType_None)
		{
			num ^= VersionType.GetHashCode();
		}
		num ^= UnlockCondList_.GetHashCode();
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
		if (InitGroupInfoId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(InitGroupInfoId);
		}
		if (FatigueRuleGroup != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(FatigueRuleGroup);
		}
		if (FatigueCostRuleGroup != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(FatigueCostRuleGroup);
		}
		if (MaxFatigueValue != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(MaxFatigueValue);
		}
		if (BattleGridHpRuleGroup != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(BattleGridHpRuleGroup);
		}
		if (WeeklyRewardRuleGroup != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(WeeklyRewardRuleGroup);
		}
		if (OpenLevelShop)
		{
			p1.WriteRawTag(72);
			p1.WriteBool(OpenLevelShop);
		}
		EnergyCostList_.WriteTo(p1, _repeated_EnergyCostList_codec);
		MissionList_.WriteTo(p1, _repeated_MissionList_codec);
		if (VersionType != TearlessGateGameVersionType.TearlessGateGameVersionType_None)
		{
			p1.WriteRawTag(96);
			p1.WriteEnum((int)VersionType);
		}
		UnlockCondList_.WriteTo(p1, _repeated_UnlockCondList_codec);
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
		if (InitGroupInfoId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InitGroupInfoId);
		}
		if (FatigueRuleGroup != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FatigueRuleGroup);
		}
		if (FatigueCostRuleGroup != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FatigueCostRuleGroup);
		}
		if (MaxFatigueValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxFatigueValue);
		}
		if (BattleGridHpRuleGroup != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleGridHpRuleGroup);
		}
		if (WeeklyRewardRuleGroup != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeeklyRewardRuleGroup);
		}
		if (OpenLevelShop)
		{
			num += 2;
		}
		num += EnergyCostList_.CalculateSize(_repeated_EnergyCostList_codec);
		num += MissionList_.CalculateSize(_repeated_MissionList_codec);
		if (VersionType != TearlessGateGameVersionType.TearlessGateGameVersionType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)VersionType);
		}
		num += UnlockCondList_.CalculateSize(_repeated_UnlockCondList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTearlessGateGameInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.InitGroupInfoId != 0)
		{
			InitGroupInfoId = p1.InitGroupInfoId;
		}
		if (p1.FatigueRuleGroup != 0)
		{
			FatigueRuleGroup = p1.FatigueRuleGroup;
		}
		if (p1.FatigueCostRuleGroup != 0)
		{
			FatigueCostRuleGroup = p1.FatigueCostRuleGroup;
		}
		if (p1.MaxFatigueValue != 0)
		{
			MaxFatigueValue = p1.MaxFatigueValue;
		}
		if (p1.BattleGridHpRuleGroup != 0)
		{
			BattleGridHpRuleGroup = p1.BattleGridHpRuleGroup;
		}
		if (p1.WeeklyRewardRuleGroup != 0)
		{
			WeeklyRewardRuleGroup = p1.WeeklyRewardRuleGroup;
		}
		if (p1.OpenLevelShop)
		{
			OpenLevelShop = p1.OpenLevelShop;
		}
		if (EnergyCostList_ == CommonFields.DefaultInts)
		{
			EnergyCostList_ = CommonFields.TempInts;
			EnergyCostList_.Add(p1.EnergyCostList_);
			if (EnergyCostList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				EnergyCostList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			EnergyCostList_.Add(p1.EnergyCostList_);
		}
		if (MissionList_ == CommonFields.DefaultInts)
		{
			MissionList_ = CommonFields.TempInts;
			MissionList_.Add(p1.MissionList_);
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
			MissionList_.Add(p1.MissionList_);
		}
		if (p1.VersionType != TearlessGateGameVersionType.TearlessGateGameVersionType_None)
		{
			VersionType = p1.VersionType;
		}
		if (UnlockCondList_ == CommonFields.DefaultConditionInfos)
		{
			UnlockCondList_ = CommonFields.TempConditionInfos;
			UnlockCondList_.Add(p1.UnlockCondList_);
			if (UnlockCondList_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				UnlockCondList_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			UnlockCondList_.Add(p1.UnlockCondList_);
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
				InitGroupInfoId = p1.ReadInt32();
				break;
			case 32u:
				FatigueRuleGroup = p1.ReadInt32();
				break;
			case 40u:
				FatigueCostRuleGroup = p1.ReadInt32();
				break;
			case 48u:
				MaxFatigueValue = p1.ReadInt32();
				break;
			case 56u:
				BattleGridHpRuleGroup = p1.ReadInt32();
				break;
			case 64u:
				WeeklyRewardRuleGroup = p1.ReadInt32();
				break;
			case 72u:
				OpenLevelShop = p1.ReadBool();
				break;
			case 80u:
			case 82u:
				if (EnergyCostList_ == CommonFields.DefaultInts)
				{
					EnergyCostList_ = CommonFields.TempInts;
					EnergyCostList_.AddEntriesFrom(p1, _repeated_EnergyCostList_codec);
					if (EnergyCostList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						EnergyCostList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					EnergyCostList_.AddEntriesFrom(p1, _repeated_EnergyCostList_codec);
				}
				break;
			case 88u:
			case 90u:
				if (MissionList_ == CommonFields.DefaultInts)
				{
					MissionList_ = CommonFields.TempInts;
					MissionList_.AddEntriesFrom(p1, _repeated_MissionList_codec);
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
					MissionList_.AddEntriesFrom(p1, _repeated_MissionList_codec);
				}
				break;
			case 96u:
				VersionType_ = (TearlessGateGameVersionType)p1.ReadEnum();
				break;
			case 106u:
				if (UnlockCondList_ == CommonFields.DefaultConditionInfos)
				{
					UnlockCondList_ = CommonFields.TempConditionInfos;
					UnlockCondList_.AddEntriesFrom(p1, _repeated_UnlockCondList_codec);
					if (UnlockCondList_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						UnlockCondList_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					UnlockCondList_.AddEntriesFrom(p1, _repeated_UnlockCondList_codec);
				}
				break;
			}
		}
	}
}
