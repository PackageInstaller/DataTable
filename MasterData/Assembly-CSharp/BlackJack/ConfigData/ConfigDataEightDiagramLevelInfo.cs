using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataEightDiagramLevelInfo : IMessage<ConfigDataEightDiagramLevelInfo>, IMessage, IEquatable<ConfigDataEightDiagramLevelInfo>, IDeepCloneable<ConfigDataEightDiagramLevelInfo>
{
	private ConfigDataEightDiagramEntryInfo m_entryInfo;

	private static readonly MessageParser<ConfigDataEightDiagramLevelInfo> _parser = new MessageParser<ConfigDataEightDiagramLevelInfo>(() => new ConfigDataEightDiagramLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BossFieldNumber = 3;

	private bool Boss_;

	public const int ActorSignFieldNumber = 4;

	private ActorSign ActorSign_;

	public const int NormalSceneIdFieldNumber = 5;

	private int NormalSceneId_;

	public const int NormalDropIdFieldNumber = 6;

	private int NormalDropId_;

	public const int HardSceneIdFieldNumber = 7;

	private int HardSceneId_;

	public const int HardDropIdFieldNumber = 8;

	private int HardDropId_;

	public const int CostEnergyFieldNumber = 9;

	private int CostEnergy_;

	public const int PlayerExpFieldNumber = 10;

	private int PlayerExp_;

	public const int CharacterExpFieldNumber = 11;

	private int CharacterExp_;

	public const int BosImageFieldNumber = 12;

	private string BosImage_ = "";

	public const int RewardBossImageFieldNumber = 13;

	private string RewardBossImage_ = "";

	public const int OriginPrefabFieldNumber = 14;

	private string OriginPrefab_ = "";

	public const int CompletePrefabNoAssistFieldNumber = 15;

	private string CompletePrefabNoAssist_ = "";

	public const int NameStrKeyFieldNumber = 16;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 17;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataEightDiagramLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataEightDiagramLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public bool Boss
	{
		get
		{
			return Boss_;
		}
		set
		{
			Boss_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ActorSign ActorSign
	{
		get
		{
			return ActorSign_;
		}
		set
		{
			ActorSign_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NormalSceneId
	{
		get
		{
			return NormalSceneId_;
		}
		set
		{
			NormalSceneId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NormalDropId
	{
		get
		{
			return NormalDropId_;
		}
		set
		{
			NormalDropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HardSceneId
	{
		get
		{
			return HardSceneId_;
		}
		set
		{
			HardSceneId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HardDropId
	{
		get
		{
			return HardDropId_;
		}
		set
		{
			HardDropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CostEnergy
	{
		get
		{
			return CostEnergy_;
		}
		set
		{
			CostEnergy_ = value;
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
	public int CharacterExp
	{
		get
		{
			return CharacterExp_;
		}
		set
		{
			CharacterExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string BosImage
	{
		get
		{
			return BosImage_;
		}
		set
		{
			BosImage_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string RewardBossImage
	{
		get
		{
			return RewardBossImage_;
		}
		set
		{
			RewardBossImage_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string OriginPrefab
	{
		get
		{
			return OriginPrefab_;
		}
		set
		{
			OriginPrefab_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string CompletePrefabNoAssist
	{
		get
		{
			return CompletePrefabNoAssist_;
		}
		set
		{
			CompletePrefabNoAssist_ = ProtoPreconditions.CheckNotNull(value, "value");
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

	public void SetEntryInfo(ConfigDataEightDiagramEntryInfo _1)
	{
		m_entryInfo = _1;
	}

	public ConfigDataEightDiagramEntryInfo GetEntryInfo()
	{
		ConfigDataLoader.Instance.GetAllConfigDataEightDiagramEntryInfo();
		return m_entryInfo;
	}

	[DebuggerNonUserCode]
	public ConfigDataEightDiagramLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataEightDiagramLevelInfo(ConfigDataEightDiagramLevelInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Boss_ = _1.Boss_;
		ActorSign_ = _1.ActorSign_;
		NormalSceneId_ = _1.NormalSceneId_;
		NormalDropId_ = _1.NormalDropId_;
		HardSceneId_ = _1.HardSceneId_;
		HardDropId_ = _1.HardDropId_;
		CostEnergy_ = _1.CostEnergy_;
		PlayerExp_ = _1.PlayerExp_;
		CharacterExp_ = _1.CharacterExp_;
		BosImage_ = _1.BosImage_;
		RewardBossImage_ = _1.RewardBossImage_;
		OriginPrefab_ = _1.OriginPrefab_;
		CompletePrefabNoAssist_ = _1.CompletePrefabNoAssist_;
		NameStrKey_ = _1.NameStrKey_;
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataEightDiagramLevelInfo Clone()
	{
		return new ConfigDataEightDiagramLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataEightDiagramLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataEightDiagramLevelInfo _1)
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
		if (Boss != _1.Boss)
		{
			return false;
		}
		if (ActorSign != _1.ActorSign)
		{
			return false;
		}
		if (NormalSceneId != _1.NormalSceneId)
		{
			return false;
		}
		if (NormalDropId != _1.NormalDropId)
		{
			return false;
		}
		if (HardSceneId != _1.HardSceneId)
		{
			return false;
		}
		if (HardDropId != _1.HardDropId)
		{
			return false;
		}
		if (CostEnergy != _1.CostEnergy)
		{
			return false;
		}
		if (PlayerExp != _1.PlayerExp)
		{
			return false;
		}
		if (CharacterExp != _1.CharacterExp)
		{
			return false;
		}
		if (BosImage != _1.BosImage)
		{
			return false;
		}
		if (RewardBossImage != _1.RewardBossImage)
		{
			return false;
		}
		if (OriginPrefab != _1.OriginPrefab)
		{
			return false;
		}
		if (CompletePrefabNoAssist != _1.CompletePrefabNoAssist)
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
		if (Boss)
		{
			num ^= Boss.GetHashCode();
		}
		if (ActorSign != ActorSign.ActorSign_Unknow)
		{
			num ^= ActorSign.GetHashCode();
		}
		if (NormalSceneId != 0)
		{
			num ^= NormalSceneId.GetHashCode();
		}
		if (NormalDropId != 0)
		{
			num ^= NormalDropId.GetHashCode();
		}
		if (HardSceneId != 0)
		{
			num ^= HardSceneId.GetHashCode();
		}
		if (HardDropId != 0)
		{
			num ^= HardDropId.GetHashCode();
		}
		if (CostEnergy != 0)
		{
			num ^= CostEnergy.GetHashCode();
		}
		if (PlayerExp != 0)
		{
			num ^= PlayerExp.GetHashCode();
		}
		if (CharacterExp != 0)
		{
			num ^= CharacterExp.GetHashCode();
		}
		if (BosImage.Length != 0)
		{
			num ^= BosImage.GetHashCode();
		}
		if (RewardBossImage.Length != 0)
		{
			num ^= RewardBossImage.GetHashCode();
		}
		if (OriginPrefab.Length != 0)
		{
			num ^= OriginPrefab.GetHashCode();
		}
		if (CompletePrefabNoAssist.Length != 0)
		{
			num ^= CompletePrefabNoAssist.GetHashCode();
		}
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
		if (Boss)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(Boss);
		}
		if (ActorSign != ActorSign.ActorSign_Unknow)
		{
			_1.WriteRawTag(32);
			_1.WriteEnum((int)ActorSign);
		}
		if (NormalSceneId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(NormalSceneId);
		}
		if (NormalDropId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(NormalDropId);
		}
		if (HardSceneId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(HardSceneId);
		}
		if (HardDropId != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(HardDropId);
		}
		if (CostEnergy != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(CostEnergy);
		}
		if (PlayerExp != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(PlayerExp);
		}
		if (CharacterExp != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(CharacterExp);
		}
		if (BosImage.Length != 0)
		{
			_1.WriteRawTag(98);
			_1.WriteString(BosImage);
		}
		if (RewardBossImage.Length != 0)
		{
			_1.WriteRawTag(106);
			_1.WriteString(RewardBossImage);
		}
		if (OriginPrefab.Length != 0)
		{
			_1.WriteRawTag(114);
			_1.WriteString(OriginPrefab);
		}
		if (CompletePrefabNoAssist.Length != 0)
		{
			_1.WriteRawTag(122);
			_1.WriteString(CompletePrefabNoAssist);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(130, 1);
			_1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(138, 1);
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
		if (Boss)
		{
			num += 2;
		}
		if (ActorSign != ActorSign.ActorSign_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ActorSign);
		}
		if (NormalSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NormalSceneId);
		}
		if (NormalDropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NormalDropId);
		}
		if (HardSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HardSceneId);
		}
		if (HardDropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HardDropId);
		}
		if (CostEnergy != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CostEnergy);
		}
		if (PlayerExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerExp);
		}
		if (CharacterExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterExp);
		}
		if (BosImage.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BosImage);
		}
		if (RewardBossImage.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(RewardBossImage);
		}
		if (OriginPrefab.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OriginPrefab);
		}
		if (CompletePrefabNoAssist.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CompletePrefabNoAssist);
		}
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
	public void MergeFrom(ConfigDataEightDiagramLevelInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Boss)
			{
				Boss = _1.Boss;
			}
			if (_1.ActorSign != ActorSign.ActorSign_Unknow)
			{
				ActorSign = _1.ActorSign;
			}
			if (_1.NormalSceneId != 0)
			{
				NormalSceneId = _1.NormalSceneId;
			}
			if (_1.NormalDropId != 0)
			{
				NormalDropId = _1.NormalDropId;
			}
			if (_1.HardSceneId != 0)
			{
				HardSceneId = _1.HardSceneId;
			}
			if (_1.HardDropId != 0)
			{
				HardDropId = _1.HardDropId;
			}
			if (_1.CostEnergy != 0)
			{
				CostEnergy = _1.CostEnergy;
			}
			if (_1.PlayerExp != 0)
			{
				PlayerExp = _1.PlayerExp;
			}
			if (_1.CharacterExp != 0)
			{
				CharacterExp = _1.CharacterExp;
			}
			if (_1.BosImage.Length != 0)
			{
				BosImage = _1.BosImage;
			}
			if (_1.RewardBossImage.Length != 0)
			{
				RewardBossImage = _1.RewardBossImage;
			}
			if (_1.OriginPrefab.Length != 0)
			{
				OriginPrefab = _1.OriginPrefab;
			}
			if (_1.CompletePrefabNoAssist.Length != 0)
			{
				CompletePrefabNoAssist = _1.CompletePrefabNoAssist;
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
				Boss = _1.ReadBool();
				break;
			case 32u:
				ActorSign_ = (ActorSign)_1.ReadEnum();
				break;
			case 40u:
				NormalSceneId = _1.ReadInt32();
				break;
			case 48u:
				NormalDropId = _1.ReadInt32();
				break;
			case 56u:
				HardSceneId = _1.ReadInt32();
				break;
			case 64u:
				HardDropId = _1.ReadInt32();
				break;
			case 72u:
				CostEnergy = _1.ReadInt32();
				break;
			case 80u:
				PlayerExp = _1.ReadInt32();
				break;
			case 88u:
				CharacterExp = _1.ReadInt32();
				break;
			case 98u:
				BosImage = string.Intern(_1.ReadString());
				break;
			case 106u:
				RewardBossImage = string.Intern(_1.ReadString());
				break;
			case 114u:
				OriginPrefab = string.Intern(_1.ReadString());
				break;
			case 122u:
				CompletePrefabNoAssist = string.Intern(_1.ReadString());
				break;
			case 130u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 138u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
