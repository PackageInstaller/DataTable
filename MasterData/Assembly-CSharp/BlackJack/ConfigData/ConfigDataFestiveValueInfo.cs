using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFestiveValueInfo : IMessage<ConfigDataFestiveValueInfo>, IMessage, IEquatable<ConfigDataFestiveValueInfo>, IDeepCloneable<ConfigDataFestiveValueInfo>
{
	private static Dictionary<int, Dictionary<int, ConfigDataFestiveValueInfo>> m_festiveId2Infos;

	private static Dictionary<int, int> m_maxLevel;

	private static readonly MessageParser<ConfigDataFestiveValueInfo> _parser = new MessageParser<ConfigDataFestiveValueInfo>(() => new ConfigDataFestiveValueInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LevelFieldNumber = 3;

	private int Level_;

	public const int NeedFestiveValueFieldNumber = 4;

	private int NeedFestiveValue_;

	public const int FestiveValueRewardsFieldNumber = 5;

	private int FestiveValueRewards_;

	public const int SpringFestivalIdFieldNumber = 6;

	private int SpringFestivalId_;

	public const int ScenePathFieldNumber = 7;

	private string ScenePath_ = "";

	public const int StartTimelineFieldNumber = 8;

	private string StartTimeline_ = "";

	public const int NameStrKeyFieldNumber = 9;

	private string NameStrKey_ = "";

	public const int TitletrKeyFieldNumber = 10;

	private string TitletrKey_ = "";

	public static bool AllHasInit { get; set; }

	public bool HasInit { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFestiveValueInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFestiveValueInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NeedFestiveValue
	{
		get
		{
			return NeedFestiveValue_;
		}
		set
		{
			NeedFestiveValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FestiveValueRewards
	{
		get
		{
			return FestiveValueRewards_;
		}
		set
		{
			FestiveValueRewards_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SpringFestivalId
	{
		get
		{
			return SpringFestivalId_;
		}
		set
		{
			SpringFestivalId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string ScenePath
	{
		get
		{
			return ScenePath_;
		}
		set
		{
			ScenePath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string StartTimeline
	{
		get
		{
			return StartTimeline_;
		}
		set
		{
			StartTimeline_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public string TitletrKey
	{
		get
		{
			return TitletrKey_;
		}
		set
		{
			TitletrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string PageTitle => ConfigDataUtils._0024Shb(TitletrKey);

	public static void Init(ConfigDataFestiveValueInfo p1)
	{
		InitFestiveId2Infos(p1);
		InitMaxLevel(p1);
	}

	private static void InitFestiveId2Infos(ConfigDataFestiveValueInfo p1)
	{
		if (m_festiveId2Infos == null)
		{
			m_festiveId2Infos = new Dictionary<int, Dictionary<int, ConfigDataFestiveValueInfo>>();
		}
		if (!m_festiveId2Infos.TryGetValue(p1.SpringFestivalId, out var value))
		{
			value = new Dictionary<int, ConfigDataFestiveValueInfo>();
			m_festiveId2Infos.Add(p1.SpringFestivalId, value);
		}
		if (!value.ContainsKey(p1.Level))
		{
			value.Add(p1.Level, p1);
		}
	}

	private static void InitMaxLevel(ConfigDataFestiveValueInfo p1)
	{
		if (m_maxLevel == null)
		{
			m_maxLevel = new Dictionary<int, int>();
		}
		if (!m_maxLevel.TryGetValue(p1.SpringFestivalId, out var value) || value < p1.Level)
		{
			m_maxLevel.set_Item(p1.SpringFestivalId, p1.Level);
		}
	}

	public static Dictionary<int, ConfigDataFestiveValueInfo> GetAllConfig(int p1)
	{
		ConfigDataLoader.Instance.GetAllConfigDataFestiveValueInfo();
		if (m_festiveId2Infos == null)
		{
			return null;
		}
		m_festiveId2Infos.TryGetValue(p1, out var value);
		return value;
	}

	public static ConfigDataFestiveValueInfo GetConfig(int p1, int p2)
	{
		ConfigDataLoader.Instance.GetAllConfigDataFestiveValueInfo();
		if (m_festiveId2Infos == null)
		{
			return null;
		}
		if (!m_festiveId2Infos.TryGetValue(p1, out var value))
		{
			return null;
		}
		value.TryGetValue(p2, out var value2);
		return value2;
	}

	public static int GetMaxLevel(int p1)
	{
		ConfigDataLoader.Instance.GetAllConfigDataFestiveValueInfo();
		if (m_maxLevel == null)
		{
			return 0;
		}
		m_maxLevel.TryGetValue(p1, out var value);
		return value;
	}

	public static void ClearConfigDataCacheForGM()
	{
		AllHasInit = false;
		m_festiveId2Infos = null;
		m_maxLevel = null;
	}

	[DebuggerNonUserCode]
	public ConfigDataFestiveValueInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFestiveValueInfo(ConfigDataFestiveValueInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Level_ = p1.Level_;
		NeedFestiveValue_ = p1.NeedFestiveValue_;
		FestiveValueRewards_ = p1.FestiveValueRewards_;
		SpringFestivalId_ = p1.SpringFestivalId_;
		ScenePath_ = p1.ScenePath_;
		StartTimeline_ = p1.StartTimeline_;
		NameStrKey_ = p1.NameStrKey_;
		TitletrKey_ = p1.TitletrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFestiveValueInfo Clone()
	{
		return new ConfigDataFestiveValueInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFestiveValueInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFestiveValueInfo p1)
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
		if (Level != p1.Level)
		{
			return false;
		}
		if (NeedFestiveValue != p1.NeedFestiveValue)
		{
			return false;
		}
		if (FestiveValueRewards != p1.FestiveValueRewards)
		{
			return false;
		}
		if (SpringFestivalId != p1.SpringFestivalId)
		{
			return false;
		}
		if (ScenePath != p1.ScenePath)
		{
			return false;
		}
		if (StartTimeline != p1.StartTimeline)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (TitletrKey != p1.TitletrKey)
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
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (NeedFestiveValue != 0)
		{
			num ^= NeedFestiveValue.GetHashCode();
		}
		if (FestiveValueRewards != 0)
		{
			num ^= FestiveValueRewards.GetHashCode();
		}
		if (SpringFestivalId != 0)
		{
			num ^= SpringFestivalId.GetHashCode();
		}
		if (ScenePath.Length != 0)
		{
			num ^= ScenePath.GetHashCode();
		}
		if (StartTimeline.Length != 0)
		{
			num ^= StartTimeline.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (TitletrKey.Length != 0)
		{
			num ^= TitletrKey.GetHashCode();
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
		if (Level != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Level);
		}
		if (NeedFestiveValue != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(NeedFestiveValue);
		}
		if (FestiveValueRewards != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(FestiveValueRewards);
		}
		if (SpringFestivalId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(SpringFestivalId);
		}
		if (ScenePath.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(ScenePath);
		}
		if (StartTimeline.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(StartTimeline);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(NameStrKey);
		}
		if (TitletrKey.Length != 0)
		{
			p1.WriteRawTag(82);
			p1.WriteString(TitletrKey);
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
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (NeedFestiveValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NeedFestiveValue);
		}
		if (FestiveValueRewards != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FestiveValueRewards);
		}
		if (SpringFestivalId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SpringFestivalId);
		}
		if (ScenePath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ScenePath);
		}
		if (StartTimeline.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(StartTimeline);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (TitletrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TitletrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFestiveValueInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Level != 0)
			{
				Level = p1.Level;
			}
			if (p1.NeedFestiveValue != 0)
			{
				NeedFestiveValue = p1.NeedFestiveValue;
			}
			if (p1.FestiveValueRewards != 0)
			{
				FestiveValueRewards = p1.FestiveValueRewards;
			}
			if (p1.SpringFestivalId != 0)
			{
				SpringFestivalId = p1.SpringFestivalId;
			}
			if (p1.ScenePath.Length != 0)
			{
				ScenePath = p1.ScenePath;
			}
			if (p1.StartTimeline.Length != 0)
			{
				StartTimeline = p1.StartTimeline;
			}
			if (p1.NameStrKey.Length != 0)
			{
				NameStrKey = p1.NameStrKey;
			}
			if (p1.TitletrKey.Length != 0)
			{
				TitletrKey = p1.TitletrKey;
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
				Level = p1.ReadInt32();
				break;
			case 32u:
				NeedFestiveValue = p1.ReadInt32();
				break;
			case 40u:
				FestiveValueRewards = p1.ReadInt32();
				break;
			case 48u:
				SpringFestivalId = p1.ReadInt32();
				break;
			case 58u:
				ScenePath = string.Intern(p1.ReadString());
				break;
			case 66u:
				StartTimeline = string.Intern(p1.ReadString());
				break;
			case 74u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 82u:
				TitletrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
