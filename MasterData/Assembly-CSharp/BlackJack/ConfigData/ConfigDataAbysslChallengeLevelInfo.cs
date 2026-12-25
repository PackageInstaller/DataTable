using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataAbysslChallengeLevelInfo : IMessage<ConfigDataAbysslChallengeLevelInfo>, IMessage, IEquatable<ConfigDataAbysslChallengeLevelInfo>, IDeepCloneable<ConfigDataAbysslChallengeLevelInfo>
{
	public List<ConfigDataAbysslChallengeDamageInfo> ChallengeDamageInfos = new List<ConfigDataAbysslChallengeDamageInfo>();

	private static readonly MessageParser<ConfigDataAbysslChallengeLevelInfo> _parser = new MessageParser<ConfigDataAbysslChallengeLevelInfo>(() => new ConfigDataAbysslChallengeLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ChallengeTypeFieldNumber = 3;

	private AbysslChallengeType ChallengeType_;

	public const int ConditionsFieldNumber = 4;

	private static readonly FieldCodec<ConditionInfo> _repeated_Conditions_codec = FieldCodec.ForMessage(34u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> Conditions_ = CommonFields.DefaultConditionInfos;

	public const int MonsterLevelFieldNumber = 5;

	private int MonsterLevel_;

	public const int PlayerExpFieldNumber = 6;

	private int PlayerExp_;

	public const int CharExpFieldNumber = 7;

	private int CharExp_;

	public const int EnergyFieldNumber = 8;

	private int Energy_;

	public const int SweepPlayerExpFieldNumber = 9;

	private int SweepPlayerExp_;

	public const int SweepEnergyFieldNumber = 10;

	private int SweepEnergy_;

	public const int BattleSceneIdFieldNumber = 11;

	private int BattleSceneId_;

	public const int MonsterSignActorFieldNumber = 12;

	private static readonly FieldCodec<ActorSign> _repeated_MonsterSignActor_codec = FieldCodec.ForEnum(98u, (ActorSign p1) => (int)p1, (int p1) => (ActorSign)p1);

	private RepeatedField<ActorSign> MonsterSignActor_ = CommonFields.DefaultActorSigns;

	public const int ESTypeFieldNumber = 13;

	private EquipSeparatorType ESType_;

	public const int ItemIconFieldNumber = 14;

	private string ItemIcon_ = "";

	public const int SpineCharIdFieldNumber = 15;

	private int SpineCharId_;

	public const int DropSoulGroupIDFieldNumber = 16;

	private int DropSoulGroupID_;

	public const int DamageGroupIdFieldNumber = 17;

	private int DamageGroupId_;

	public const int NameStrKeyFieldNumber = 18;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataAbysslChallengeLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataAbysslChallengeLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public AbysslChallengeType ChallengeType
	{
		get
		{
			return ChallengeType_;
		}
		set
		{
			ChallengeType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> Conditions => Conditions_;

	[DebuggerNonUserCode]
	public int MonsterLevel
	{
		get
		{
			return MonsterLevel_;
		}
		set
		{
			MonsterLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PlayerExp
	{
		get
		{
			return PlayerExp_;
		}
		set
		{
			PlayerExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharExp
	{
		get
		{
			return CharExp_;
		}
		set
		{
			CharExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Energy
	{
		get
		{
			return Energy_;
		}
		set
		{
			Energy_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SweepPlayerExp
	{
		get
		{
			return SweepPlayerExp_;
		}
		set
		{
			SweepPlayerExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SweepEnergy
	{
		get
		{
			return SweepEnergy_;
		}
		set
		{
			SweepEnergy_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleSceneId
	{
		get
		{
			return BattleSceneId_;
		}
		set
		{
			BattleSceneId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ActorSign> MonsterSignActor => MonsterSignActor_;

	[DebuggerNonUserCode]
	public EquipSeparatorType ESType
	{
		get
		{
			return ESType_;
		}
		set
		{
			ESType_ = value;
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
	public int SpineCharId
	{
		get
		{
			return SpineCharId_;
		}
		set
		{
			SpineCharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DropSoulGroupID
	{
		get
		{
			return DropSoulGroupID_;
		}
		set
		{
			DropSoulGroupID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DamageGroupId
	{
		get
		{
			return DamageGroupId_;
		}
		set
		{
			DamageGroupId_ = value;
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

	public IEnumerable<ConfigDataAbysslChallengeDamageInfo> GetChallengeDamageInfos()
	{
		return ChallengeDamageInfos;
	}

	public void InitChallengeDamageInfos(IEnumerable<ConfigDataAbysslChallengeDamageInfo> p1)
	{
		ChallengeDamageInfos.Clear();
		ChallengeDamageInfos.AddRange(p1);
		ChallengeDamageInfos.Sort((ConfigDataAbysslChallengeDamageInfo configDataAbysslChallengeDamageInfo, ConfigDataAbysslChallengeDamageInfo configDataAbysslChallengeDamageInfo2) => configDataAbysslChallengeDamageInfo.StageIndex.CompareTo(configDataAbysslChallengeDamageInfo2.StageIndex));
	}

	[DebuggerNonUserCode]
	public ConfigDataAbysslChallengeLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataAbysslChallengeLevelInfo(ConfigDataAbysslChallengeLevelInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ChallengeType_ = p1.ChallengeType_;
		Conditions_ = p1.Conditions_.Clone();
		MonsterLevel_ = p1.MonsterLevel_;
		PlayerExp_ = p1.PlayerExp_;
		CharExp_ = p1.CharExp_;
		Energy_ = p1.Energy_;
		SweepPlayerExp_ = p1.SweepPlayerExp_;
		SweepEnergy_ = p1.SweepEnergy_;
		BattleSceneId_ = p1.BattleSceneId_;
		MonsterSignActor_ = p1.MonsterSignActor_.Clone();
		ESType_ = p1.ESType_;
		ItemIcon_ = p1.ItemIcon_;
		SpineCharId_ = p1.SpineCharId_;
		DropSoulGroupID_ = p1.DropSoulGroupID_;
		DamageGroupId_ = p1.DamageGroupId_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataAbysslChallengeLevelInfo Clone()
	{
		return new ConfigDataAbysslChallengeLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataAbysslChallengeLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataAbysslChallengeLevelInfo p1)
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
		if (ChallengeType != p1.ChallengeType)
		{
			return false;
		}
		if (!Conditions_.Equals(p1.Conditions_))
		{
			return false;
		}
		if (MonsterLevel != p1.MonsterLevel)
		{
			return false;
		}
		if (PlayerExp != p1.PlayerExp)
		{
			return false;
		}
		if (CharExp != p1.CharExp)
		{
			return false;
		}
		if (Energy != p1.Energy)
		{
			return false;
		}
		if (SweepPlayerExp != p1.SweepPlayerExp)
		{
			return false;
		}
		if (SweepEnergy != p1.SweepEnergy)
		{
			return false;
		}
		if (BattleSceneId != p1.BattleSceneId)
		{
			return false;
		}
		if (!MonsterSignActor_.Equals(p1.MonsterSignActor_))
		{
			return false;
		}
		if (ESType != p1.ESType)
		{
			return false;
		}
		if (ItemIcon != p1.ItemIcon)
		{
			return false;
		}
		if (SpineCharId != p1.SpineCharId)
		{
			return false;
		}
		if (DropSoulGroupID != p1.DropSoulGroupID)
		{
			return false;
		}
		if (DamageGroupId != p1.DamageGroupId)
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
		if (ChallengeType != AbysslChallengeType.AbysslChallengeType_Normal)
		{
			num ^= ChallengeType.GetHashCode();
		}
		num ^= Conditions_.GetHashCode();
		if (MonsterLevel != 0)
		{
			num ^= MonsterLevel.GetHashCode();
		}
		if (PlayerExp != 0)
		{
			num ^= PlayerExp.GetHashCode();
		}
		if (CharExp != 0)
		{
			num ^= CharExp.GetHashCode();
		}
		if (Energy != 0)
		{
			num ^= Energy.GetHashCode();
		}
		if (SweepPlayerExp != 0)
		{
			num ^= SweepPlayerExp.GetHashCode();
		}
		if (SweepEnergy != 0)
		{
			num ^= SweepEnergy.GetHashCode();
		}
		if (BattleSceneId != 0)
		{
			num ^= BattleSceneId.GetHashCode();
		}
		num ^= MonsterSignActor_.GetHashCode();
		if (ESType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			num ^= ESType.GetHashCode();
		}
		if (ItemIcon.Length != 0)
		{
			num ^= ItemIcon.GetHashCode();
		}
		if (SpineCharId != 0)
		{
			num ^= SpineCharId.GetHashCode();
		}
		if (DropSoulGroupID != 0)
		{
			num ^= DropSoulGroupID.GetHashCode();
		}
		if (DamageGroupId != 0)
		{
			num ^= DamageGroupId.GetHashCode();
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
		if (ChallengeType != AbysslChallengeType.AbysslChallengeType_Normal)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)ChallengeType);
		}
		Conditions_.WriteTo(p1, _repeated_Conditions_codec);
		if (MonsterLevel != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(MonsterLevel);
		}
		if (PlayerExp != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(PlayerExp);
		}
		if (CharExp != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(CharExp);
		}
		if (Energy != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(Energy);
		}
		if (SweepPlayerExp != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(SweepPlayerExp);
		}
		if (SweepEnergy != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(SweepEnergy);
		}
		if (BattleSceneId != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(BattleSceneId);
		}
		MonsterSignActor_.WriteTo(p1, _repeated_MonsterSignActor_codec);
		if (ESType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			p1.WriteRawTag(104);
			p1.WriteEnum((int)ESType);
		}
		if (ItemIcon.Length != 0)
		{
			p1.WriteRawTag(114);
			p1.WriteString(ItemIcon);
		}
		if (SpineCharId != 0)
		{
			p1.WriteRawTag(120);
			p1.WriteInt32(SpineCharId);
		}
		if (DropSoulGroupID != 0)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteInt32(DropSoulGroupID);
		}
		if (DamageGroupId != 0)
		{
			p1.WriteRawTag(136, 1);
			p1.WriteInt32(DamageGroupId);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(146, 1);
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
		if (ChallengeType != AbysslChallengeType.AbysslChallengeType_Normal)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ChallengeType);
		}
		num += Conditions_.CalculateSize(_repeated_Conditions_codec);
		if (MonsterLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MonsterLevel);
		}
		if (PlayerExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerExp);
		}
		if (CharExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharExp);
		}
		if (Energy != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Energy);
		}
		if (SweepPlayerExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SweepPlayerExp);
		}
		if (SweepEnergy != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SweepEnergy);
		}
		if (BattleSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneId);
		}
		num += MonsterSignActor_.CalculateSize(_repeated_MonsterSignActor_codec);
		if (ESType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ESType);
		}
		if (ItemIcon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ItemIcon);
		}
		if (SpineCharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SpineCharId);
		}
		if (DropSoulGroupID != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DropSoulGroupID);
		}
		if (DamageGroupId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DamageGroupId);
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
	public void MergeFrom(ConfigDataAbysslChallengeLevelInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.ChallengeType != AbysslChallengeType.AbysslChallengeType_Normal)
		{
			ChallengeType = p1.ChallengeType;
		}
		if (Conditions_ == CommonFields.DefaultConditionInfos)
		{
			Conditions_ = CommonFields.TempConditionInfos;
			Conditions_.Add(p1.Conditions_);
			if (Conditions_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				Conditions_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			Conditions_.Add(p1.Conditions_);
		}
		if (p1.MonsterLevel != 0)
		{
			MonsterLevel = p1.MonsterLevel;
		}
		if (p1.PlayerExp != 0)
		{
			PlayerExp = p1.PlayerExp;
		}
		if (p1.CharExp != 0)
		{
			CharExp = p1.CharExp;
		}
		if (p1.Energy != 0)
		{
			Energy = p1.Energy;
		}
		if (p1.SweepPlayerExp != 0)
		{
			SweepPlayerExp = p1.SweepPlayerExp;
		}
		if (p1.SweepEnergy != 0)
		{
			SweepEnergy = p1.SweepEnergy;
		}
		if (p1.BattleSceneId != 0)
		{
			BattleSceneId = p1.BattleSceneId;
		}
		if (MonsterSignActor_ == CommonFields.DefaultActorSigns)
		{
			MonsterSignActor_ = CommonFields.TempActorSigns;
			MonsterSignActor_.Add(p1.MonsterSignActor_);
			if (MonsterSignActor_.Count != 0)
			{
				CommonFields.TempActorSigns = new RepeatedField<ActorSign>();
			}
			else
			{
				MonsterSignActor_ = CommonFields.DefaultActorSigns;
			}
		}
		else
		{
			MonsterSignActor_.Add(p1.MonsterSignActor_);
		}
		if (p1.ESType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			ESType = p1.ESType;
		}
		if (p1.ItemIcon.Length != 0)
		{
			ItemIcon = p1.ItemIcon;
		}
		if (p1.SpineCharId != 0)
		{
			SpineCharId = p1.SpineCharId;
		}
		if (p1.DropSoulGroupID != 0)
		{
			DropSoulGroupID = p1.DropSoulGroupID;
		}
		if (p1.DamageGroupId != 0)
		{
			DamageGroupId = p1.DamageGroupId;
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
				ChallengeType_ = (AbysslChallengeType)p1.ReadEnum();
				break;
			case 34u:
				if (Conditions_ == CommonFields.DefaultConditionInfos)
				{
					Conditions_ = CommonFields.TempConditionInfos;
					Conditions_.AddEntriesFrom(p1, _repeated_Conditions_codec);
					if (Conditions_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						Conditions_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					Conditions_.AddEntriesFrom(p1, _repeated_Conditions_codec);
				}
				break;
			case 40u:
				MonsterLevel = p1.ReadInt32();
				break;
			case 48u:
				PlayerExp = p1.ReadInt32();
				break;
			case 56u:
				CharExp = p1.ReadInt32();
				break;
			case 64u:
				Energy = p1.ReadInt32();
				break;
			case 72u:
				SweepPlayerExp = p1.ReadInt32();
				break;
			case 80u:
				SweepEnergy = p1.ReadInt32();
				break;
			case 88u:
				BattleSceneId = p1.ReadInt32();
				break;
			case 96u:
			case 98u:
				if (MonsterSignActor_ == CommonFields.DefaultActorSigns)
				{
					MonsterSignActor_ = CommonFields.TempActorSigns;
					MonsterSignActor_.AddEntriesFrom(p1, _repeated_MonsterSignActor_codec);
					if (MonsterSignActor_.Count != 0)
					{
						CommonFields.TempActorSigns = new RepeatedField<ActorSign>();
					}
					else
					{
						MonsterSignActor_ = CommonFields.DefaultActorSigns;
					}
				}
				else
				{
					MonsterSignActor_.AddEntriesFrom(p1, _repeated_MonsterSignActor_codec);
				}
				break;
			case 104u:
				ESType_ = (EquipSeparatorType)p1.ReadEnum();
				break;
			case 114u:
				ItemIcon = string.Intern(p1.ReadString());
				break;
			case 120u:
				SpineCharId = p1.ReadInt32();
				break;
			case 128u:
				DropSoulGroupID = p1.ReadInt32();
				break;
			case 136u:
				DamageGroupId = p1.ReadInt32();
				break;
			case 146u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
