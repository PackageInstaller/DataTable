using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataOldRegionLevelInfo : IMessage<ConfigDataOldRegionLevelInfo>, IMessage, IEquatable<ConfigDataOldRegionLevelInfo>, IDeepCloneable<ConfigDataOldRegionLevelInfo>
{
	private List<ConfigDataCharacterInfo> m_showMonsterfos_p;

	private List<ConfigDataCharacterInfo> m_recommandCharInfos_p;

	public ConfigDataOldRegionCopyInfo m_belongCopyInfo;

	private static readonly MessageParser<ConfigDataOldRegionLevelInfo> _parser = new MessageParser<ConfigDataOldRegionLevelInfo>(() => new ConfigDataOldRegionLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int PreLevelFieldNumber = 3;

	private int PreLevel_;

	public const int CopyBattleTypeFieldNumber = 4;

	private OldRegionCopyBattleType CopyBattleType_;

	public const int FirstEnergySuccessFieldNumber = 5;

	private int FirstEnergySuccess_;

	public const int EnergySuccessFieldNumber = 6;

	private int EnergySuccess_;

	public const int EnergyFailFieldNumber = 7;

	private int EnergyFail_;

	public const int FirstRewardDropIdFieldNumber = 8;

	private int FirstRewardDropId_;

	public const int DropIdFieldNumber = 9;

	private int DropId_;

	public const int TeamPlusDropIdFieldNumber = 10;

	private int TeamPlusDropId_;

	public const int TeamRetreatEnergyFieldNumber = 11;

	private int TeamRetreatEnergy_;

	public const int FirstPlayerExpFieldNumber = 12;

	private int FirstPlayerExp_;

	public const int PlayerExpFieldNumber = 13;

	private int PlayerExp_;

	public const int FirstCharExpFieldNumber = 14;

	private int FirstCharExp_;

	public const int CharExpFieldNumber = 15;

	private int CharExp_;

	public const int MonsterLevelFieldNumber = 16;

	private int MonsterLevel_;

	public const int BattleSceneIdFieldNumber = 17;

	private int BattleSceneId_;

	public const int TeamBattleSceneIdFieldNumber = 18;

	private int TeamBattleSceneId_;

	public const int IconFieldNumber = 19;

	private string Icon_ = "";

	public const int ShowMonstersFieldNumber = 20;

	private static readonly FieldCodec<int> _repeated_ShowMonsters_codec = FieldCodec.ForInt32(162u);

	private RepeatedField<int> ShowMonsters_ = CommonFields.DefaultInts;

	public const int ModelShowMonstersFieldNumber = 21;

	private static readonly FieldCodec<int> _repeated_ModelShowMonsters_codec = FieldCodec.ForInt32(170u);

	private RepeatedField<int> ModelShowMonsters_ = CommonFields.DefaultInts;

	public const int TeamMonsterPosFieldNumber = 22;

	private string TeamMonsterPos_ = "";

	public const int RecommandPropertyFieldNumber = 23;

	private static readonly FieldCodec<int> _repeated_RecommandProperty_codec = FieldCodec.ForInt32(186u);

	private RepeatedField<int> RecommandProperty_ = CommonFields.DefaultInts;

	public const int RecommandCharFieldNumber = 24;

	private static readonly FieldCodec<int> _repeated_RecommandChar_codec = FieldCodec.ForInt32(194u);

	private RepeatedField<int> RecommandChar_ = CommonFields.DefaultInts;

	public const int NameStrKeyFieldNumber = 25;

	private string NameStrKey_ = "";

	public const int AttributeDescStrKeyFieldNumber = 26;

	private string AttributeDescStrKey_ = "";

	public List<ConfigDataCharacterInfo> m_showMonsterfos
	{
		get
		{
			if (m_showMonsterfos_p != null)
			{
				return m_showMonsterfos_p;
			}
			m_showMonsterfos_p = new List<ConfigDataCharacterInfo>();
			foreach (int showMonster in ShowMonsters)
			{
				ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(showMonster);
				if (configDataCharacterInfo != null)
				{
					m_showMonsterfos_p.Add(configDataCharacterInfo);
				}
			}
			return m_showMonsterfos_p;
		}
	}

	public List<ConfigDataCharacterInfo> m_recommandCharInfos
	{
		get
		{
			if (m_recommandCharInfos_p != null)
			{
				return m_recommandCharInfos_p;
			}
			m_recommandCharInfos_p = new List<ConfigDataCharacterInfo>();
			foreach (int item in RecommandChar)
			{
				ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(item);
				if (configDataCharacterInfo != null)
				{
					m_recommandCharInfos_p.Add(configDataCharacterInfo);
				}
			}
			return m_recommandCharInfos_p;
		}
	}

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataOldRegionLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataOldRegionLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int PreLevel
	{
		get
		{
			return PreLevel_;
		}
		set
		{
			PreLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public OldRegionCopyBattleType CopyBattleType
	{
		get
		{
			return CopyBattleType_;
		}
		set
		{
			CopyBattleType_ = value;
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
	public int DropId
	{
		get
		{
			return DropId_;
		}
		set
		{
			DropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TeamPlusDropId
	{
		get
		{
			return TeamPlusDropId_;
		}
		set
		{
			TeamPlusDropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TeamRetreatEnergy
	{
		get
		{
			return TeamRetreatEnergy_;
		}
		set
		{
			TeamRetreatEnergy_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FirstPlayerExp
	{
		get
		{
			return FirstPlayerExp_;
		}
		set
		{
			FirstPlayerExp_ = value;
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
	public int FirstCharExp
	{
		get
		{
			return FirstCharExp_;
		}
		set
		{
			FirstCharExp_ = value;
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
	public int TeamBattleSceneId
	{
		get
		{
			return TeamBattleSceneId_;
		}
		set
		{
			TeamBattleSceneId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Icon
	{
		get
		{
			return Icon_;
		}
		set
		{
			Icon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ShowMonsters => ShowMonsters_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ModelShowMonsters => ModelShowMonsters_;

	[DebuggerNonUserCode]
	public string TeamMonsterPos
	{
		get
		{
			return TeamMonsterPos_;
		}
		set
		{
			TeamMonsterPos_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> RecommandProperty => RecommandProperty_;

	[DebuggerNonUserCode]
	public RepeatedField<int> RecommandChar => RecommandChar_;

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
	public string AttributeDescStrKey
	{
		get
		{
			return AttributeDescStrKey_;
		}
		set
		{
			AttributeDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Attribute => ConfigDataUtils._0024Shb(AttributeDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataOldRegionLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataOldRegionLevelInfo(ConfigDataOldRegionLevelInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		PreLevel_ = p1.PreLevel_;
		CopyBattleType_ = p1.CopyBattleType_;
		FirstEnergySuccess_ = p1.FirstEnergySuccess_;
		EnergySuccess_ = p1.EnergySuccess_;
		EnergyFail_ = p1.EnergyFail_;
		FirstRewardDropId_ = p1.FirstRewardDropId_;
		DropId_ = p1.DropId_;
		TeamPlusDropId_ = p1.TeamPlusDropId_;
		TeamRetreatEnergy_ = p1.TeamRetreatEnergy_;
		FirstPlayerExp_ = p1.FirstPlayerExp_;
		PlayerExp_ = p1.PlayerExp_;
		FirstCharExp_ = p1.FirstCharExp_;
		CharExp_ = p1.CharExp_;
		MonsterLevel_ = p1.MonsterLevel_;
		BattleSceneId_ = p1.BattleSceneId_;
		TeamBattleSceneId_ = p1.TeamBattleSceneId_;
		Icon_ = p1.Icon_;
		ShowMonsters_ = p1.ShowMonsters_.Clone();
		ModelShowMonsters_ = p1.ModelShowMonsters_.Clone();
		TeamMonsterPos_ = p1.TeamMonsterPos_;
		RecommandProperty_ = p1.RecommandProperty_.Clone();
		RecommandChar_ = p1.RecommandChar_.Clone();
		NameStrKey_ = p1.NameStrKey_;
		AttributeDescStrKey_ = p1.AttributeDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataOldRegionLevelInfo Clone()
	{
		return new ConfigDataOldRegionLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataOldRegionLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataOldRegionLevelInfo p1)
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
		if (PreLevel != p1.PreLevel)
		{
			return false;
		}
		if (CopyBattleType != p1.CopyBattleType)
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
		if (DropId != p1.DropId)
		{
			return false;
		}
		if (TeamPlusDropId != p1.TeamPlusDropId)
		{
			return false;
		}
		if (TeamRetreatEnergy != p1.TeamRetreatEnergy)
		{
			return false;
		}
		if (FirstPlayerExp != p1.FirstPlayerExp)
		{
			return false;
		}
		if (PlayerExp != p1.PlayerExp)
		{
			return false;
		}
		if (FirstCharExp != p1.FirstCharExp)
		{
			return false;
		}
		if (CharExp != p1.CharExp)
		{
			return false;
		}
		if (MonsterLevel != p1.MonsterLevel)
		{
			return false;
		}
		if (BattleSceneId != p1.BattleSceneId)
		{
			return false;
		}
		if (TeamBattleSceneId != p1.TeamBattleSceneId)
		{
			return false;
		}
		if (Icon != p1.Icon)
		{
			return false;
		}
		if (!ShowMonsters_.Equals(p1.ShowMonsters_))
		{
			return false;
		}
		if (!ModelShowMonsters_.Equals(p1.ModelShowMonsters_))
		{
			return false;
		}
		if (TeamMonsterPos != p1.TeamMonsterPos)
		{
			return false;
		}
		if (!RecommandProperty_.Equals(p1.RecommandProperty_))
		{
			return false;
		}
		if (!RecommandChar_.Equals(p1.RecommandChar_))
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (AttributeDescStrKey != p1.AttributeDescStrKey)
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
		if (PreLevel != 0)
		{
			num ^= PreLevel.GetHashCode();
		}
		if (CopyBattleType != OldRegionCopyBattleType.OldRegionCopyBattleType_None)
		{
			num ^= CopyBattleType.GetHashCode();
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
		if (DropId != 0)
		{
			num ^= DropId.GetHashCode();
		}
		if (TeamPlusDropId != 0)
		{
			num ^= TeamPlusDropId.GetHashCode();
		}
		if (TeamRetreatEnergy != 0)
		{
			num ^= TeamRetreatEnergy.GetHashCode();
		}
		if (FirstPlayerExp != 0)
		{
			num ^= FirstPlayerExp.GetHashCode();
		}
		if (PlayerExp != 0)
		{
			num ^= PlayerExp.GetHashCode();
		}
		if (FirstCharExp != 0)
		{
			num ^= FirstCharExp.GetHashCode();
		}
		if (CharExp != 0)
		{
			num ^= CharExp.GetHashCode();
		}
		if (MonsterLevel != 0)
		{
			num ^= MonsterLevel.GetHashCode();
		}
		if (BattleSceneId != 0)
		{
			num ^= BattleSceneId.GetHashCode();
		}
		if (TeamBattleSceneId != 0)
		{
			num ^= TeamBattleSceneId.GetHashCode();
		}
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		num ^= ShowMonsters_.GetHashCode();
		num ^= ModelShowMonsters_.GetHashCode();
		if (TeamMonsterPos.Length != 0)
		{
			num ^= TeamMonsterPos.GetHashCode();
		}
		num ^= RecommandProperty_.GetHashCode();
		num ^= RecommandChar_.GetHashCode();
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (AttributeDescStrKey.Length != 0)
		{
			num ^= AttributeDescStrKey.GetHashCode();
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
		if (PreLevel != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(PreLevel);
		}
		if (CopyBattleType != OldRegionCopyBattleType.OldRegionCopyBattleType_None)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)CopyBattleType);
		}
		if (FirstEnergySuccess != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(FirstEnergySuccess);
		}
		if (EnergySuccess != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(EnergySuccess);
		}
		if (EnergyFail != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(EnergyFail);
		}
		if (FirstRewardDropId != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(FirstRewardDropId);
		}
		if (DropId != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(DropId);
		}
		if (TeamPlusDropId != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(TeamPlusDropId);
		}
		if (TeamRetreatEnergy != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(TeamRetreatEnergy);
		}
		if (FirstPlayerExp != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(FirstPlayerExp);
		}
		if (PlayerExp != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(PlayerExp);
		}
		if (FirstCharExp != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(FirstCharExp);
		}
		if (CharExp != 0)
		{
			p1.WriteRawTag(120);
			p1.WriteInt32(CharExp);
		}
		if (MonsterLevel != 0)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteInt32(MonsterLevel);
		}
		if (BattleSceneId != 0)
		{
			p1.WriteRawTag(136, 1);
			p1.WriteInt32(BattleSceneId);
		}
		if (TeamBattleSceneId != 0)
		{
			p1.WriteRawTag(144, 1);
			p1.WriteInt32(TeamBattleSceneId);
		}
		if (Icon.Length != 0)
		{
			p1.WriteRawTag(154, 1);
			p1.WriteString(Icon);
		}
		ShowMonsters_.WriteTo(p1, _repeated_ShowMonsters_codec);
		ModelShowMonsters_.WriteTo(p1, _repeated_ModelShowMonsters_codec);
		if (TeamMonsterPos.Length != 0)
		{
			p1.WriteRawTag(178, 1);
			p1.WriteString(TeamMonsterPos);
		}
		RecommandProperty_.WriteTo(p1, _repeated_RecommandProperty_codec);
		RecommandChar_.WriteTo(p1, _repeated_RecommandChar_codec);
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(202, 1);
			p1.WriteString(NameStrKey);
		}
		if (AttributeDescStrKey.Length != 0)
		{
			p1.WriteRawTag(210, 1);
			p1.WriteString(AttributeDescStrKey);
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
		if (PreLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PreLevel);
		}
		if (CopyBattleType != OldRegionCopyBattleType.OldRegionCopyBattleType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)CopyBattleType);
		}
		if (FirstEnergySuccess != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstEnergySuccess);
		}
		if (EnergySuccess != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EnergySuccess);
		}
		if (EnergyFail != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EnergyFail);
		}
		if (FirstRewardDropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstRewardDropId);
		}
		if (DropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DropId);
		}
		if (TeamPlusDropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TeamPlusDropId);
		}
		if (TeamRetreatEnergy != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TeamRetreatEnergy);
		}
		if (FirstPlayerExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstPlayerExp);
		}
		if (PlayerExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerExp);
		}
		if (FirstCharExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstCharExp);
		}
		if (CharExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharExp);
		}
		if (MonsterLevel != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(MonsterLevel);
		}
		if (BattleSceneId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BattleSceneId);
		}
		if (TeamBattleSceneId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(TeamBattleSceneId);
		}
		if (Icon.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(Icon);
		}
		num += ShowMonsters_.CalculateSize(_repeated_ShowMonsters_codec);
		num += ModelShowMonsters_.CalculateSize(_repeated_ModelShowMonsters_codec);
		if (TeamMonsterPos.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(TeamMonsterPos);
		}
		num += RecommandProperty_.CalculateSize(_repeated_RecommandProperty_codec);
		num += RecommandChar_.CalculateSize(_repeated_RecommandChar_codec);
		if (NameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (AttributeDescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(AttributeDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataOldRegionLevelInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.PreLevel != 0)
		{
			PreLevel = p1.PreLevel;
		}
		if (p1.CopyBattleType != OldRegionCopyBattleType.OldRegionCopyBattleType_None)
		{
			CopyBattleType = p1.CopyBattleType;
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
		if (p1.DropId != 0)
		{
			DropId = p1.DropId;
		}
		if (p1.TeamPlusDropId != 0)
		{
			TeamPlusDropId = p1.TeamPlusDropId;
		}
		if (p1.TeamRetreatEnergy != 0)
		{
			TeamRetreatEnergy = p1.TeamRetreatEnergy;
		}
		if (p1.FirstPlayerExp != 0)
		{
			FirstPlayerExp = p1.FirstPlayerExp;
		}
		if (p1.PlayerExp != 0)
		{
			PlayerExp = p1.PlayerExp;
		}
		if (p1.FirstCharExp != 0)
		{
			FirstCharExp = p1.FirstCharExp;
		}
		if (p1.CharExp != 0)
		{
			CharExp = p1.CharExp;
		}
		if (p1.MonsterLevel != 0)
		{
			MonsterLevel = p1.MonsterLevel;
		}
		if (p1.BattleSceneId != 0)
		{
			BattleSceneId = p1.BattleSceneId;
		}
		if (p1.TeamBattleSceneId != 0)
		{
			TeamBattleSceneId = p1.TeamBattleSceneId;
		}
		if (p1.Icon.Length != 0)
		{
			Icon = p1.Icon;
		}
		if (ShowMonsters_ == CommonFields.DefaultInts)
		{
			ShowMonsters_ = CommonFields.TempInts;
			ShowMonsters_.Add(p1.ShowMonsters_);
			if (ShowMonsters_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ShowMonsters_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ShowMonsters_.Add(p1.ShowMonsters_);
		}
		if (ModelShowMonsters_ == CommonFields.DefaultInts)
		{
			ModelShowMonsters_ = CommonFields.TempInts;
			ModelShowMonsters_.Add(p1.ModelShowMonsters_);
			if (ModelShowMonsters_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ModelShowMonsters_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ModelShowMonsters_.Add(p1.ModelShowMonsters_);
		}
		if (p1.TeamMonsterPos.Length != 0)
		{
			TeamMonsterPos = p1.TeamMonsterPos;
		}
		if (RecommandProperty_ == CommonFields.DefaultInts)
		{
			RecommandProperty_ = CommonFields.TempInts;
			RecommandProperty_.Add(p1.RecommandProperty_);
			if (RecommandProperty_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				RecommandProperty_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			RecommandProperty_.Add(p1.RecommandProperty_);
		}
		if (RecommandChar_ == CommonFields.DefaultInts)
		{
			RecommandChar_ = CommonFields.TempInts;
			RecommandChar_.Add(p1.RecommandChar_);
			if (RecommandChar_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				RecommandChar_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			RecommandChar_.Add(p1.RecommandChar_);
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.AttributeDescStrKey.Length != 0)
		{
			AttributeDescStrKey = p1.AttributeDescStrKey;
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
				PreLevel = p1.ReadInt32();
				break;
			case 32u:
				CopyBattleType_ = (OldRegionCopyBattleType)p1.ReadEnum();
				break;
			case 40u:
				FirstEnergySuccess = p1.ReadInt32();
				break;
			case 48u:
				EnergySuccess = p1.ReadInt32();
				break;
			case 56u:
				EnergyFail = p1.ReadInt32();
				break;
			case 64u:
				FirstRewardDropId = p1.ReadInt32();
				break;
			case 72u:
				DropId = p1.ReadInt32();
				break;
			case 80u:
				TeamPlusDropId = p1.ReadInt32();
				break;
			case 88u:
				TeamRetreatEnergy = p1.ReadInt32();
				break;
			case 96u:
				FirstPlayerExp = p1.ReadInt32();
				break;
			case 104u:
				PlayerExp = p1.ReadInt32();
				break;
			case 112u:
				FirstCharExp = p1.ReadInt32();
				break;
			case 120u:
				CharExp = p1.ReadInt32();
				break;
			case 128u:
				MonsterLevel = p1.ReadInt32();
				break;
			case 136u:
				BattleSceneId = p1.ReadInt32();
				break;
			case 144u:
				TeamBattleSceneId = p1.ReadInt32();
				break;
			case 154u:
				Icon = string.Intern(p1.ReadString());
				break;
			case 160u:
			case 162u:
				if (ShowMonsters_ == CommonFields.DefaultInts)
				{
					ShowMonsters_ = CommonFields.TempInts;
					ShowMonsters_.AddEntriesFrom(p1, _repeated_ShowMonsters_codec);
					if (ShowMonsters_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ShowMonsters_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ShowMonsters_.AddEntriesFrom(p1, _repeated_ShowMonsters_codec);
				}
				break;
			case 168u:
			case 170u:
				if (ModelShowMonsters_ == CommonFields.DefaultInts)
				{
					ModelShowMonsters_ = CommonFields.TempInts;
					ModelShowMonsters_.AddEntriesFrom(p1, _repeated_ModelShowMonsters_codec);
					if (ModelShowMonsters_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ModelShowMonsters_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ModelShowMonsters_.AddEntriesFrom(p1, _repeated_ModelShowMonsters_codec);
				}
				break;
			case 178u:
				TeamMonsterPos = string.Intern(p1.ReadString());
				break;
			case 184u:
			case 186u:
				if (RecommandProperty_ == CommonFields.DefaultInts)
				{
					RecommandProperty_ = CommonFields.TempInts;
					RecommandProperty_.AddEntriesFrom(p1, _repeated_RecommandProperty_codec);
					if (RecommandProperty_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						RecommandProperty_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					RecommandProperty_.AddEntriesFrom(p1, _repeated_RecommandProperty_codec);
				}
				break;
			case 192u:
			case 194u:
				if (RecommandChar_ == CommonFields.DefaultInts)
				{
					RecommandChar_ = CommonFields.TempInts;
					RecommandChar_.AddEntriesFrom(p1, _repeated_RecommandChar_codec);
					if (RecommandChar_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						RecommandChar_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					RecommandChar_.AddEntriesFrom(p1, _repeated_RecommandChar_codec);
				}
				break;
			case 202u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 210u:
				AttributeDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
