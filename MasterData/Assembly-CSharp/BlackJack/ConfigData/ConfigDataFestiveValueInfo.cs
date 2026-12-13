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

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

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

	public string PageTitle => ConfigDataUtils._0024MGb(TitletrKey);

	public static void Init(ConfigDataFestiveValueInfo _1)
	{
		InitFestiveId2Infos(_1);
		InitMaxLevel(_1);
	}

	private static void InitFestiveId2Infos(ConfigDataFestiveValueInfo _1)
	{
		if (m_festiveId2Infos == null)
		{
			m_festiveId2Infos = new Dictionary<int, Dictionary<int, ConfigDataFestiveValueInfo>>();
		}
		if (!m_festiveId2Infos.TryGetValue(_1.SpringFestivalId, out var value))
		{
			value = new Dictionary<int, ConfigDataFestiveValueInfo>();
			m_festiveId2Infos.Add(_1.SpringFestivalId, value);
		}
		if (!value.ContainsKey(_1.Level))
		{
			value.Add(_1.Level, _1);
		}
	}

	private static void InitMaxLevel(ConfigDataFestiveValueInfo _1)
	{
		if (m_maxLevel == null)
		{
			m_maxLevel = new Dictionary<int, int>();
		}
		if (!m_maxLevel.TryGetValue(_1.SpringFestivalId, out var value) || value < _1.Level)
		{
			m_maxLevel.set_Item(_1.SpringFestivalId, _1.Level);
		}
	}

	public static Dictionary<int, ConfigDataFestiveValueInfo> GetAllConfig(int _1)
	{
		ConfigDataLoader.Instance.GetAllConfigDataFestiveValueInfo();
		if (m_festiveId2Infos == null)
		{
			return null;
		}
		m_festiveId2Infos.TryGetValue(_1, out var value);
		return value;
	}

	public static ConfigDataFestiveValueInfo GetConfig(int _1, int _1)
	{
		ConfigDataLoader.Instance.GetAllConfigDataFestiveValueInfo();
		if (m_festiveId2Infos == null)
		{
			return null;
		}
		if (!m_festiveId2Infos.TryGetValue(_1, out var value))
		{
			return null;
		}
		value.TryGetValue(_1, out var value2);
		return value2;
	}

	public static int GetMaxLevel(int _1)
	{
		ConfigDataLoader.Instance.GetAllConfigDataFestiveValueInfo();
		if (m_maxLevel == null)
		{
			return 0;
		}
		m_maxLevel.TryGetValue(_1, out var value);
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
	public ConfigDataFestiveValueInfo(ConfigDataFestiveValueInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Level_ = _1.Level_;
		NeedFestiveValue_ = _1.NeedFestiveValue_;
		FestiveValueRewards_ = _1.FestiveValueRewards_;
		SpringFestivalId_ = _1.SpringFestivalId_;
		ScenePath_ = _1.ScenePath_;
		StartTimeline_ = _1.StartTimeline_;
		NameStrKey_ = _1.NameStrKey_;
		TitletrKey_ = _1.TitletrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFestiveValueInfo Clone()
	{
		return new ConfigDataFestiveValueInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataFestiveValueInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFestiveValueInfo _1)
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
		if (Level != _1.Level)
		{
			return false;
		}
		if (NeedFestiveValue != _1.NeedFestiveValue)
		{
			return false;
		}
		if (FestiveValueRewards != _1.FestiveValueRewards)
		{
			return false;
		}
		if (SpringFestivalId != _1.SpringFestivalId)
		{
			return false;
		}
		if (ScenePath != _1.ScenePath)
		{
			return false;
		}
		if (StartTimeline != _1.StartTimeline)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (TitletrKey != _1.TitletrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Level);
		}
		if (NeedFestiveValue != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(NeedFestiveValue);
		}
		if (FestiveValueRewards != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(FestiveValueRewards);
		}
		if (SpringFestivalId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(SpringFestivalId);
		}
		if (ScenePath.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(ScenePath);
		}
		if (StartTimeline.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(StartTimeline);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(NameStrKey);
		}
		if (TitletrKey.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(TitletrKey);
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
	public void MergeFrom(ConfigDataFestiveValueInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Level != 0)
			{
				Level = _1.Level;
			}
			if (_1.NeedFestiveValue != 0)
			{
				NeedFestiveValue = _1.NeedFestiveValue;
			}
			if (_1.FestiveValueRewards != 0)
			{
				FestiveValueRewards = _1.FestiveValueRewards;
			}
			if (_1.SpringFestivalId != 0)
			{
				SpringFestivalId = _1.SpringFestivalId;
			}
			if (_1.ScenePath.Length != 0)
			{
				ScenePath = _1.ScenePath;
			}
			if (_1.StartTimeline.Length != 0)
			{
				StartTimeline = _1.StartTimeline;
			}
			if (_1.NameStrKey.Length != 0)
			{
				NameStrKey = _1.NameStrKey;
			}
			if (_1.TitletrKey.Length != 0)
			{
				TitletrKey = _1.TitletrKey;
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
				Level = _1.ReadInt32();
				break;
			case 32u:
				NeedFestiveValue = _1.ReadInt32();
				break;
			case 40u:
				FestiveValueRewards = _1.ReadInt32();
				break;
			case 48u:
				SpringFestivalId = _1.ReadInt32();
				break;
			case 58u:
				ScenePath = string.Intern(_1.ReadString());
				break;
			case 66u:
				StartTimeline = string.Intern(_1.ReadString());
				break;
			case 74u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 82u:
				TitletrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
