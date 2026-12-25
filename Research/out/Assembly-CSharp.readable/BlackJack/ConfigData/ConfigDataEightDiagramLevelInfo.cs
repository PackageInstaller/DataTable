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

	public void SetEntryInfo(ConfigDataEightDiagramEntryInfo p1)
	{
		m_entryInfo = p1;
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
	public ConfigDataEightDiagramLevelInfo(ConfigDataEightDiagramLevelInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Boss_ = p1.Boss_;
		ActorSign_ = p1.ActorSign_;
		NormalSceneId_ = p1.NormalSceneId_;
		NormalDropId_ = p1.NormalDropId_;
		HardSceneId_ = p1.HardSceneId_;
		HardDropId_ = p1.HardDropId_;
		CostEnergy_ = p1.CostEnergy_;
		PlayerExp_ = p1.PlayerExp_;
		CharacterExp_ = p1.CharacterExp_;
		BosImage_ = p1.BosImage_;
		RewardBossImage_ = p1.RewardBossImage_;
		OriginPrefab_ = p1.OriginPrefab_;
		CompletePrefabNoAssist_ = p1.CompletePrefabNoAssist_;
		NameStrKey_ = p1.NameStrKey_;
		DescStrKey_ = p1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataEightDiagramLevelInfo Clone()
	{
		return new ConfigDataEightDiagramLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataEightDiagramLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataEightDiagramLevelInfo p1)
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
		if (Boss != p1.Boss)
		{
			return false;
		}
		if (ActorSign != p1.ActorSign)
		{
			return false;
		}
		if (NormalSceneId != p1.NormalSceneId)
		{
			return false;
		}
		if (NormalDropId != p1.NormalDropId)
		{
			return false;
		}
		if (HardSceneId != p1.HardSceneId)
		{
			return false;
		}
		if (HardDropId != p1.HardDropId)
		{
			return false;
		}
		if (CostEnergy != p1.CostEnergy)
		{
			return false;
		}
		if (PlayerExp != p1.PlayerExp)
		{
			return false;
		}
		if (CharacterExp != p1.CharacterExp)
		{
			return false;
		}
		if (BosImage != p1.BosImage)
		{
			return false;
		}
		if (RewardBossImage != p1.RewardBossImage)
		{
			return false;
		}
		if (OriginPrefab != p1.OriginPrefab)
		{
			return false;
		}
		if (CompletePrefabNoAssist != p1.CompletePrefabNoAssist)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (Boss)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(Boss);
		}
		if (ActorSign != ActorSign.ActorSign_Unknow)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)ActorSign);
		}
		if (NormalSceneId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(NormalSceneId);
		}
		if (NormalDropId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(NormalDropId);
		}
		if (HardSceneId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(HardSceneId);
		}
		if (HardDropId != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(HardDropId);
		}
		if (CostEnergy != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(CostEnergy);
		}
		if (PlayerExp != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(PlayerExp);
		}
		if (CharacterExp != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(CharacterExp);
		}
		if (BosImage.Length != 0)
		{
			p1.WriteRawTag(98);
			p1.WriteString(BosImage);
		}
		if (RewardBossImage.Length != 0)
		{
			p1.WriteRawTag(106);
			p1.WriteString(RewardBossImage);
		}
		if (OriginPrefab.Length != 0)
		{
			p1.WriteRawTag(114);
			p1.WriteString(OriginPrefab);
		}
		if (CompletePrefabNoAssist.Length != 0)
		{
			p1.WriteRawTag(122);
			p1.WriteString(CompletePrefabNoAssist);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(130, 1);
			p1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(138, 1);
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
	public void MergeFrom(ConfigDataEightDiagramLevelInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Boss)
			{
				Boss = p1.Boss;
			}
			if (p1.ActorSign != ActorSign.ActorSign_Unknow)
			{
				ActorSign = p1.ActorSign;
			}
			if (p1.NormalSceneId != 0)
			{
				NormalSceneId = p1.NormalSceneId;
			}
			if (p1.NormalDropId != 0)
			{
				NormalDropId = p1.NormalDropId;
			}
			if (p1.HardSceneId != 0)
			{
				HardSceneId = p1.HardSceneId;
			}
			if (p1.HardDropId != 0)
			{
				HardDropId = p1.HardDropId;
			}
			if (p1.CostEnergy != 0)
			{
				CostEnergy = p1.CostEnergy;
			}
			if (p1.PlayerExp != 0)
			{
				PlayerExp = p1.PlayerExp;
			}
			if (p1.CharacterExp != 0)
			{
				CharacterExp = p1.CharacterExp;
			}
			if (p1.BosImage.Length != 0)
			{
				BosImage = p1.BosImage;
			}
			if (p1.RewardBossImage.Length != 0)
			{
				RewardBossImage = p1.RewardBossImage;
			}
			if (p1.OriginPrefab.Length != 0)
			{
				OriginPrefab = p1.OriginPrefab;
			}
			if (p1.CompletePrefabNoAssist.Length != 0)
			{
				CompletePrefabNoAssist = p1.CompletePrefabNoAssist;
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
				Boss = p1.ReadBool();
				break;
			case 32u:
				ActorSign_ = (ActorSign)p1.ReadEnum();
				break;
			case 40u:
				NormalSceneId = p1.ReadInt32();
				break;
			case 48u:
				NormalDropId = p1.ReadInt32();
				break;
			case 56u:
				HardSceneId = p1.ReadInt32();
				break;
			case 64u:
				HardDropId = p1.ReadInt32();
				break;
			case 72u:
				CostEnergy = p1.ReadInt32();
				break;
			case 80u:
				PlayerExp = p1.ReadInt32();
				break;
			case 88u:
				CharacterExp = p1.ReadInt32();
				break;
			case 98u:
				BosImage = string.Intern(p1.ReadString());
				break;
			case 106u:
				RewardBossImage = string.Intern(p1.ReadString());
				break;
			case 114u:
				OriginPrefab = string.Intern(p1.ReadString());
				break;
			case 122u:
				CompletePrefabNoAssist = string.Intern(p1.ReadString());
				break;
			case 130u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 138u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
