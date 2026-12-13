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

	private static readonly FieldCodec<ActorSign> _repeated_MonsterSignActor_codec = FieldCodec.ForEnum(98u, (ActorSign result) => (int)result, (int result) => (ActorSign)result);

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

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

	public IEnumerable<ConfigDataAbysslChallengeDamageInfo> GetChallengeDamageInfos()
	{
		return ChallengeDamageInfos;
	}

	public void InitChallengeDamageInfos(IEnumerable<ConfigDataAbysslChallengeDamageInfo> _1)
	{
		ChallengeDamageInfos.Clear();
		ChallengeDamageInfos.AddRange(_1);
		ChallengeDamageInfos.Sort((ConfigDataAbysslChallengeDamageInfo configDataAbysslChallengeDamageInfo, ConfigDataAbysslChallengeDamageInfo configDataAbysslChallengeDamageInfo2) => configDataAbysslChallengeDamageInfo.StageIndex.CompareTo(configDataAbysslChallengeDamageInfo2.StageIndex));
	}

	[DebuggerNonUserCode]
	public ConfigDataAbysslChallengeLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataAbysslChallengeLevelInfo(ConfigDataAbysslChallengeLevelInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ChallengeType_ = _1.ChallengeType_;
		Conditions_ = _1.Conditions_.Clone();
		MonsterLevel_ = _1.MonsterLevel_;
		PlayerExp_ = _1.PlayerExp_;
		CharExp_ = _1.CharExp_;
		Energy_ = _1.Energy_;
		SweepPlayerExp_ = _1.SweepPlayerExp_;
		SweepEnergy_ = _1.SweepEnergy_;
		BattleSceneId_ = _1.BattleSceneId_;
		MonsterSignActor_ = _1.MonsterSignActor_.Clone();
		ESType_ = _1.ESType_;
		ItemIcon_ = _1.ItemIcon_;
		SpineCharId_ = _1.SpineCharId_;
		DropSoulGroupID_ = _1.DropSoulGroupID_;
		DamageGroupId_ = _1.DamageGroupId_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataAbysslChallengeLevelInfo Clone()
	{
		return new ConfigDataAbysslChallengeLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataAbysslChallengeLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataAbysslChallengeLevelInfo _1)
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
		if (ChallengeType != _1.ChallengeType)
		{
			return false;
		}
		if (!Conditions_.Equals(_1.Conditions_))
		{
			return false;
		}
		if (MonsterLevel != _1.MonsterLevel)
		{
			return false;
		}
		if (PlayerExp != _1.PlayerExp)
		{
			return false;
		}
		if (CharExp != _1.CharExp)
		{
			return false;
		}
		if (Energy != _1.Energy)
		{
			return false;
		}
		if (SweepPlayerExp != _1.SweepPlayerExp)
		{
			return false;
		}
		if (SweepEnergy != _1.SweepEnergy)
		{
			return false;
		}
		if (BattleSceneId != _1.BattleSceneId)
		{
			return false;
		}
		if (!MonsterSignActor_.Equals(_1.MonsterSignActor_))
		{
			return false;
		}
		if (ESType != _1.ESType)
		{
			return false;
		}
		if (ItemIcon != _1.ItemIcon)
		{
			return false;
		}
		if (SpineCharId != _1.SpineCharId)
		{
			return false;
		}
		if (DropSoulGroupID != _1.DropSoulGroupID)
		{
			return false;
		}
		if (DamageGroupId != _1.DamageGroupId)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (ChallengeType != AbysslChallengeType.AbysslChallengeType_Normal)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)ChallengeType);
		}
		Conditions_.WriteTo(_1, _repeated_Conditions_codec);
		if (MonsterLevel != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(MonsterLevel);
		}
		if (PlayerExp != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(PlayerExp);
		}
		if (CharExp != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(CharExp);
		}
		if (Energy != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(Energy);
		}
		if (SweepPlayerExp != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(SweepPlayerExp);
		}
		if (SweepEnergy != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(SweepEnergy);
		}
		if (BattleSceneId != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(BattleSceneId);
		}
		MonsterSignActor_.WriteTo(_1, _repeated_MonsterSignActor_codec);
		if (ESType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			_1.WriteRawTag(104);
			_1.WriteEnum((int)ESType);
		}
		if (ItemIcon.Length != 0)
		{
			_1.WriteRawTag(114);
			_1.WriteString(ItemIcon);
		}
		if (SpineCharId != 0)
		{
			_1.WriteRawTag(120);
			_1.WriteInt32(SpineCharId);
		}
		if (DropSoulGroupID != 0)
		{
			_1.WriteRawTag(128, 1);
			_1.WriteInt32(DropSoulGroupID);
		}
		if (DamageGroupId != 0)
		{
			_1.WriteRawTag(136, 1);
			_1.WriteInt32(DamageGroupId);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(146, 1);
			_1.WriteString(NameStrKey);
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
	public void MergeFrom(ConfigDataAbysslChallengeLevelInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.ChallengeType != AbysslChallengeType.AbysslChallengeType_Normal)
		{
			ChallengeType = _1.ChallengeType;
		}
		if (Conditions_ == CommonFields.DefaultConditionInfos)
		{
			Conditions_ = CommonFields.TempConditionInfos;
			Conditions_.Add(_1.Conditions_);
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
			Conditions_.Add(_1.Conditions_);
		}
		if (_1.MonsterLevel != 0)
		{
			MonsterLevel = _1.MonsterLevel;
		}
		if (_1.PlayerExp != 0)
		{
			PlayerExp = _1.PlayerExp;
		}
		if (_1.CharExp != 0)
		{
			CharExp = _1.CharExp;
		}
		if (_1.Energy != 0)
		{
			Energy = _1.Energy;
		}
		if (_1.SweepPlayerExp != 0)
		{
			SweepPlayerExp = _1.SweepPlayerExp;
		}
		if (_1.SweepEnergy != 0)
		{
			SweepEnergy = _1.SweepEnergy;
		}
		if (_1.BattleSceneId != 0)
		{
			BattleSceneId = _1.BattleSceneId;
		}
		if (MonsterSignActor_ == CommonFields.DefaultActorSigns)
		{
			MonsterSignActor_ = CommonFields.TempActorSigns;
			MonsterSignActor_.Add(_1.MonsterSignActor_);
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
			MonsterSignActor_.Add(_1.MonsterSignActor_);
		}
		if (_1.ESType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			ESType = _1.ESType;
		}
		if (_1.ItemIcon.Length != 0)
		{
			ItemIcon = _1.ItemIcon;
		}
		if (_1.SpineCharId != 0)
		{
			SpineCharId = _1.SpineCharId;
		}
		if (_1.DropSoulGroupID != 0)
		{
			DropSoulGroupID = _1.DropSoulGroupID;
		}
		if (_1.DamageGroupId != 0)
		{
			DamageGroupId = _1.DamageGroupId;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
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
				ChallengeType_ = (AbysslChallengeType)_1.ReadEnum();
				break;
			case 34u:
				if (Conditions_ == CommonFields.DefaultConditionInfos)
				{
					Conditions_ = CommonFields.TempConditionInfos;
					Conditions_.AddEntriesFrom(_1, _repeated_Conditions_codec);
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
					Conditions_.AddEntriesFrom(_1, _repeated_Conditions_codec);
				}
				break;
			case 40u:
				MonsterLevel = _1.ReadInt32();
				break;
			case 48u:
				PlayerExp = _1.ReadInt32();
				break;
			case 56u:
				CharExp = _1.ReadInt32();
				break;
			case 64u:
				Energy = _1.ReadInt32();
				break;
			case 72u:
				SweepPlayerExp = _1.ReadInt32();
				break;
			case 80u:
				SweepEnergy = _1.ReadInt32();
				break;
			case 88u:
				BattleSceneId = _1.ReadInt32();
				break;
			case 96u:
			case 98u:
				if (MonsterSignActor_ == CommonFields.DefaultActorSigns)
				{
					MonsterSignActor_ = CommonFields.TempActorSigns;
					MonsterSignActor_.AddEntriesFrom(_1, _repeated_MonsterSignActor_codec);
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
					MonsterSignActor_.AddEntriesFrom(_1, _repeated_MonsterSignActor_codec);
				}
				break;
			case 104u:
				ESType_ = (EquipSeparatorType)_1.ReadEnum();
				break;
			case 114u:
				ItemIcon = string.Intern(_1.ReadString());
				break;
			case 120u:
				SpineCharId = _1.ReadInt32();
				break;
			case 128u:
				DropSoulGroupID = _1.ReadInt32();
				break;
			case 136u:
				DamageGroupId = _1.ReadInt32();
				break;
			case 146u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
