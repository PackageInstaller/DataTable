using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSelfBuildSectCityInfo : IMessage<ConfigDataSelfBuildSectCityInfo>, IMessage, IEquatable<ConfigDataSelfBuildSectCityInfo>, IDeepCloneable<ConfigDataSelfBuildSectCityInfo>
{
	private HashSet<int> m_defendFormationGrids;

	private static HashSet<int> m_initUnlockCityIds;

	private static readonly MessageParser<ConfigDataSelfBuildSectCityInfo> _parser = new MessageParser<ConfigDataSelfBuildSectCityInfo>(() => new ConfigDataSelfBuildSectCityInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int InitUnlockFieldNumber = 3;

	private bool InitUnlock_;

	public const int MoraleFieldNumber = 4;

	private int Morale_;

	public const int BattleSceneIdFieldNumber = 5;

	private int BattleSceneId_;

	public const int WinRewardIdFieldNumber = 6;

	private int WinRewardId_;

	public const int FailRewardIdFieldNumber = 7;

	private int FailRewardId_;

	public const int MaxLevelFieldNumber = 8;

	private int MaxLevel_;

	public const int NameStrKeyFieldNumber = 9;

	private string NameStrKey_ = "";

	public static bool AllHasInit { get; set; }

	public bool HasInit { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSelfBuildSectCityInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSelfBuildSectCityInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public bool InitUnlock
	{
		get
		{
			return InitUnlock_;
		}
		set
		{
			InitUnlock_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Morale
	{
		get
		{
			return Morale_;
		}
		set
		{
			Morale_ = value;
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
	public int WinRewardId
	{
		get
		{
			return WinRewardId_;
		}
		set
		{
			WinRewardId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FailRewardId
	{
		get
		{
			return FailRewardId_;
		}
		set
		{
			FailRewardId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaxLevel
	{
		get
		{
			return MaxLevel_;
		}
		set
		{
			MaxLevel_ = value;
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

	public void AddDefendFormationGrid(List<ConfActorPose> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return;
		}
		if (m_defendFormationGrids == null)
		{
			m_defendFormationGrids = new HashSet<int>();
		}
		foreach (ConfActorPose item in _1)
		{
			m_defendFormationGrids.Add(item.Convert2Int());
		}
	}

	public bool HasDefendFormationGrid(int _1)
	{
		ConfigDataLoader.Instance.GetConfigDataSelfBuildSectCityInfo(ID);
		if (m_defendFormationGrids == null)
		{
			return false;
		}
		return m_defendFormationGrids.Contains(_1);
	}

	public static void AddInitUnlockCity(int _1)
	{
		if (m_initUnlockCityIds == null)
		{
			m_initUnlockCityIds = new HashSet<int>();
		}
		m_initUnlockCityIds.Add(_1);
	}

	public static IEnumerable<int> GetInitUnlockCity()
	{
		ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectCityInfo();
		if (m_initUnlockCityIds == null)
		{
			yield break;
		}
		foreach (int initUnlockCityId in m_initUnlockCityIds)
		{
			yield return initUnlockCityId;
		}
	}

	public static void ClearConfigDataCacheForGM()
	{
		AllHasInit = false;
		m_initUnlockCityIds = null;
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectCityInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectCityInfo(ConfigDataSelfBuildSectCityInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		InitUnlock_ = _1.InitUnlock_;
		Morale_ = _1.Morale_;
		BattleSceneId_ = _1.BattleSceneId_;
		WinRewardId_ = _1.WinRewardId_;
		FailRewardId_ = _1.FailRewardId_;
		MaxLevel_ = _1.MaxLevel_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectCityInfo Clone()
	{
		return new ConfigDataSelfBuildSectCityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSelfBuildSectCityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSelfBuildSectCityInfo _1)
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
		if (InitUnlock != _1.InitUnlock)
		{
			return false;
		}
		if (Morale != _1.Morale)
		{
			return false;
		}
		if (BattleSceneId != _1.BattleSceneId)
		{
			return false;
		}
		if (WinRewardId != _1.WinRewardId)
		{
			return false;
		}
		if (FailRewardId != _1.FailRewardId)
		{
			return false;
		}
		if (MaxLevel != _1.MaxLevel)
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
		if (InitUnlock)
		{
			num ^= InitUnlock.GetHashCode();
		}
		if (Morale != 0)
		{
			num ^= Morale.GetHashCode();
		}
		if (BattleSceneId != 0)
		{
			num ^= BattleSceneId.GetHashCode();
		}
		if (WinRewardId != 0)
		{
			num ^= WinRewardId.GetHashCode();
		}
		if (FailRewardId != 0)
		{
			num ^= FailRewardId.GetHashCode();
		}
		if (MaxLevel != 0)
		{
			num ^= MaxLevel.GetHashCode();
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
		if (InitUnlock)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(InitUnlock);
		}
		if (Morale != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Morale);
		}
		if (BattleSceneId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(BattleSceneId);
		}
		if (WinRewardId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(WinRewardId);
		}
		if (FailRewardId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(FailRewardId);
		}
		if (MaxLevel != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(MaxLevel);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(74);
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
		if (InitUnlock)
		{
			num += 2;
		}
		if (Morale != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Morale);
		}
		if (BattleSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneId);
		}
		if (WinRewardId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WinRewardId);
		}
		if (FailRewardId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FailRewardId);
		}
		if (MaxLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxLevel);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSelfBuildSectCityInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.InitUnlock)
			{
				InitUnlock = _1.InitUnlock;
			}
			if (_1.Morale != 0)
			{
				Morale = _1.Morale;
			}
			if (_1.BattleSceneId != 0)
			{
				BattleSceneId = _1.BattleSceneId;
			}
			if (_1.WinRewardId != 0)
			{
				WinRewardId = _1.WinRewardId;
			}
			if (_1.FailRewardId != 0)
			{
				FailRewardId = _1.FailRewardId;
			}
			if (_1.MaxLevel != 0)
			{
				MaxLevel = _1.MaxLevel;
			}
			if (_1.NameStrKey.Length != 0)
			{
				NameStrKey = _1.NameStrKey;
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
				InitUnlock = _1.ReadBool();
				break;
			case 32u:
				Morale = _1.ReadInt32();
				break;
			case 40u:
				BattleSceneId = _1.ReadInt32();
				break;
			case 48u:
				WinRewardId = _1.ReadInt32();
				break;
			case 56u:
				FailRewardId = _1.ReadInt32();
				break;
			case 64u:
				MaxLevel = _1.ReadInt32();
				break;
			case 74u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
