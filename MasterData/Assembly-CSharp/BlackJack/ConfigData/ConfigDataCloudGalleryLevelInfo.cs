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

	public void SetEntryInfo(ConfigDataCloudGalleryEntryInfo _1)
	{
		m_entryInfo = _1;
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
	public ConfigDataCloudGalleryLevelInfo(ConfigDataCloudGalleryLevelInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		BattleSceneId_ = _1.BattleSceneId_;
		EnergyCost_ = _1.EnergyCost_;
		PlayerExp_ = _1.PlayerExp_;
		CharacterExp_ = _1.CharacterExp_;
		EnemyChaId_ = _1.EnemyChaId_;
		EnemyHeight_ = _1.EnemyHeight_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCloudGalleryLevelInfo Clone()
	{
		return new ConfigDataCloudGalleryLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCloudGalleryLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCloudGalleryLevelInfo _1)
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
		if (BattleSceneId != _1.BattleSceneId)
		{
			return false;
		}
		if (EnergyCost != _1.EnergyCost)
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
		if (EnemyChaId != _1.EnemyChaId)
		{
			return false;
		}
		if (EnemyHeight != _1.EnemyHeight)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (BattleSceneId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(BattleSceneId);
		}
		if (EnergyCost != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(EnergyCost);
		}
		if (PlayerExp != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(PlayerExp);
		}
		if (CharacterExp != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(CharacterExp);
		}
		if (EnemyChaId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(EnemyChaId);
		}
		if (EnemyHeight != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(EnemyHeight);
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
	public void MergeFrom(ConfigDataCloudGalleryLevelInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.BattleSceneId != 0)
			{
				BattleSceneId = _1.BattleSceneId;
			}
			if (_1.EnergyCost != 0)
			{
				EnergyCost = _1.EnergyCost;
			}
			if (_1.PlayerExp != 0)
			{
				PlayerExp = _1.PlayerExp;
			}
			if (_1.CharacterExp != 0)
			{
				CharacterExp = _1.CharacterExp;
			}
			if (_1.EnemyChaId != 0)
			{
				EnemyChaId = _1.EnemyChaId;
			}
			if (_1.EnemyHeight != 0)
			{
				EnemyHeight = _1.EnemyHeight;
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
				BattleSceneId = _1.ReadInt32();
				break;
			case 32u:
				EnergyCost = _1.ReadInt32();
				break;
			case 40u:
				PlayerExp = _1.ReadInt32();
				break;
			case 48u:
				CharacterExp = _1.ReadInt32();
				break;
			case 56u:
				EnemyChaId = _1.ReadInt32();
				break;
			case 64u:
				EnemyHeight = _1.ReadInt32();
				break;
			}
		}
	}
}
