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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

	public void AddDefendFormationGrid(List<ConfActorPose> p1)
	{
		if (p1 == null || p1.Count == 0)
		{
			return;
		}
		if (m_defendFormationGrids == null)
		{
			m_defendFormationGrids = new HashSet<int>();
		}
		foreach (ConfActorPose item in p1)
		{
			m_defendFormationGrids.Add(item.Convert2Int());
		}
	}

	public bool HasDefendFormationGrid(int p1)
	{
		ConfigDataLoader.Instance.GetConfigDataSelfBuildSectCityInfo(ID);
		if (m_defendFormationGrids == null)
		{
			return false;
		}
		return m_defendFormationGrids.Contains(p1);
	}

	public static void AddInitUnlockCity(int p1)
	{
		if (m_initUnlockCityIds == null)
		{
			m_initUnlockCityIds = new HashSet<int>();
		}
		m_initUnlockCityIds.Add(p1);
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
	public ConfigDataSelfBuildSectCityInfo(ConfigDataSelfBuildSectCityInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		InitUnlock_ = p1.InitUnlock_;
		Morale_ = p1.Morale_;
		BattleSceneId_ = p1.BattleSceneId_;
		WinRewardId_ = p1.WinRewardId_;
		FailRewardId_ = p1.FailRewardId_;
		MaxLevel_ = p1.MaxLevel_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectCityInfo Clone()
	{
		return new ConfigDataSelfBuildSectCityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSelfBuildSectCityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSelfBuildSectCityInfo p1)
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
		if (InitUnlock != p1.InitUnlock)
		{
			return false;
		}
		if (Morale != p1.Morale)
		{
			return false;
		}
		if (BattleSceneId != p1.BattleSceneId)
		{
			return false;
		}
		if (WinRewardId != p1.WinRewardId)
		{
			return false;
		}
		if (FailRewardId != p1.FailRewardId)
		{
			return false;
		}
		if (MaxLevel != p1.MaxLevel)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (InitUnlock)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(InitUnlock);
		}
		if (Morale != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Morale);
		}
		if (BattleSceneId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(BattleSceneId);
		}
		if (WinRewardId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(WinRewardId);
		}
		if (FailRewardId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(FailRewardId);
		}
		if (MaxLevel != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(MaxLevel);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(74);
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
	public void MergeFrom(ConfigDataSelfBuildSectCityInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.InitUnlock)
			{
				InitUnlock = p1.InitUnlock;
			}
			if (p1.Morale != 0)
			{
				Morale = p1.Morale;
			}
			if (p1.BattleSceneId != 0)
			{
				BattleSceneId = p1.BattleSceneId;
			}
			if (p1.WinRewardId != 0)
			{
				WinRewardId = p1.WinRewardId;
			}
			if (p1.FailRewardId != 0)
			{
				FailRewardId = p1.FailRewardId;
			}
			if (p1.MaxLevel != 0)
			{
				MaxLevel = p1.MaxLevel;
			}
			if (p1.NameStrKey.Length != 0)
			{
				NameStrKey = p1.NameStrKey;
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
				InitUnlock = p1.ReadBool();
				break;
			case 32u:
				Morale = p1.ReadInt32();
				break;
			case 40u:
				BattleSceneId = p1.ReadInt32();
				break;
			case 48u:
				WinRewardId = p1.ReadInt32();
				break;
			case 56u:
				FailRewardId = p1.ReadInt32();
				break;
			case 64u:
				MaxLevel = p1.ReadInt32();
				break;
			case 74u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
