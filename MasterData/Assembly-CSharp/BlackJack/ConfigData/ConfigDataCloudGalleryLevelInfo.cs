using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCloudGalleryLevelInfo : IMessage<ConfigDataCloudGalleryLevelInfo>, IMessage, IEquatable<ConfigDataCloudGalleryLevelInfo>, IDeepCloneable<ConfigDataCloudGalleryLevelInfo>
{
	private ConfigDataCloudGalleryEntryInfo m_entryInfo;

	private static readonly MessageParser<ConfigDataCloudGalleryLevelInfo> _parser = new MessageParser<ConfigDataCloudGalleryLevelInfo>(() => new ConfigDataCloudGalleryLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BattleSceneIdFieldNumber = 3;

	private int BattleSceneId_;

	public const int EnergyCostFieldNumber = 4;

	private int EnergyCost_;

	public const int PlayerExpFieldNumber = 5;

	private int PlayerExp_;

	public const int CharacterExpFieldNumber = 6;

	private int CharacterExp_;

	public const int EnemyChaIdFieldNumber = 7;

	private int EnemyChaId_;

	public const int EnemyHeightFieldNumber = 8;

	private int EnemyHeight_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCloudGalleryLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCloudGalleryLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int EnergyCost
	{
		get
		{
			return EnergyCost_;
		}
		set
		{
			EnergyCost_ = value;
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
	public int EnemyChaId
	{
		get
		{
			return EnemyChaId_;
		}
		set
		{
			EnemyChaId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EnemyHeight
	{
		get
		{
			return EnemyHeight_;
		}
		set
		{
			EnemyHeight_ = value;
		}
	}

	public void SetEntryInfo(ConfigDataCloudGalleryEntryInfo p1)
	{
		m_entryInfo = p1;
	}

	public ConfigDataCloudGalleryEntryInfo GetEntryInfo()
	{
		ConfigDataLoader.Instance.GetAllConfigDataEightDiagramEntryInfo();
		return m_entryInfo;
	}

	[DebuggerNonUserCode]
	public ConfigDataCloudGalleryLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCloudGalleryLevelInfo(ConfigDataCloudGalleryLevelInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		BattleSceneId_ = p1.BattleSceneId_;
		EnergyCost_ = p1.EnergyCost_;
		PlayerExp_ = p1.PlayerExp_;
		CharacterExp_ = p1.CharacterExp_;
		EnemyChaId_ = p1.EnemyChaId_;
		EnemyHeight_ = p1.EnemyHeight_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCloudGalleryLevelInfo Clone()
	{
		return new ConfigDataCloudGalleryLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCloudGalleryLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCloudGalleryLevelInfo p1)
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
		if (BattleSceneId != p1.BattleSceneId)
		{
			return false;
		}
		if (EnergyCost != p1.EnergyCost)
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
		if (EnemyChaId != p1.EnemyChaId)
		{
			return false;
		}
		if (EnemyHeight != p1.EnemyHeight)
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
		if (BattleSceneId != 0)
		{
			num ^= BattleSceneId.GetHashCode();
		}
		if (EnergyCost != 0)
		{
			num ^= EnergyCost.GetHashCode();
		}
		if (PlayerExp != 0)
		{
			num ^= PlayerExp.GetHashCode();
		}
		if (CharacterExp != 0)
		{
			num ^= CharacterExp.GetHashCode();
		}
		if (EnemyChaId != 0)
		{
			num ^= EnemyChaId.GetHashCode();
		}
		if (EnemyHeight != 0)
		{
			num ^= EnemyHeight.GetHashCode();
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
		if (BattleSceneId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(BattleSceneId);
		}
		if (EnergyCost != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(EnergyCost);
		}
		if (PlayerExp != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(PlayerExp);
		}
		if (CharacterExp != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(CharacterExp);
		}
		if (EnemyChaId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(EnemyChaId);
		}
		if (EnemyHeight != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(EnemyHeight);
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
		if (BattleSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneId);
		}
		if (EnergyCost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EnergyCost);
		}
		if (PlayerExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerExp);
		}
		if (CharacterExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterExp);
		}
		if (EnemyChaId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EnemyChaId);
		}
		if (EnemyHeight != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EnemyHeight);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCloudGalleryLevelInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.BattleSceneId != 0)
			{
				BattleSceneId = p1.BattleSceneId;
			}
			if (p1.EnergyCost != 0)
			{
				EnergyCost = p1.EnergyCost;
			}
			if (p1.PlayerExp != 0)
			{
				PlayerExp = p1.PlayerExp;
			}
			if (p1.CharacterExp != 0)
			{
				CharacterExp = p1.CharacterExp;
			}
			if (p1.EnemyChaId != 0)
			{
				EnemyChaId = p1.EnemyChaId;
			}
			if (p1.EnemyHeight != 0)
			{
				EnemyHeight = p1.EnemyHeight;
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
				BattleSceneId = p1.ReadInt32();
				break;
			case 32u:
				EnergyCost = p1.ReadInt32();
				break;
			case 40u:
				PlayerExp = p1.ReadInt32();
				break;
			case 48u:
				CharacterExp = p1.ReadInt32();
				break;
			case 56u:
				EnemyChaId = p1.ReadInt32();
				break;
			case 64u:
				EnemyHeight = p1.ReadInt32();
				break;
			}
		}
	}
}
