using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSelfBuildSectCityLevelInfo : IMessage<ConfigDataSelfBuildSectCityLevelInfo>, IMessage, IEquatable<ConfigDataSelfBuildSectCityLevelInfo>, IDeepCloneable<ConfigDataSelfBuildSectCityLevelInfo>
{
	private Dictionary<int, AssistTargetInfo> m_strategyInfos;

	private static Dictionary<int, Dictionary<int, ConfigDataSelfBuildSectCityLevelInfo>> m_cityLevelInfos;

	private static Dictionary<int, Dictionary<int, int>> m_cityStrategyUnlockLevelMap;

	private static readonly MessageParser<ConfigDataSelfBuildSectCityLevelInfo> _parser = new MessageParser<ConfigDataSelfBuildSectCityLevelInfo>(() => new ConfigDataSelfBuildSectCityLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CityIdFieldNumber = 3;

	private int CityId_;

	public const int LevelFieldNumber = 4;

	private int Level_;

	public const int MaxActorFieldNumber = 5;

	private int MaxActor_;

	public const int MaxOrganCostFieldNumber = 6;

	private int MaxOrganCost_;

	public const int StrategyFieldNumber = 7;

	private static readonly FieldCodec<AssistTargetInfo> _repeated_Strategy_codec = FieldCodec.ForMessage(58u, AssistTargetInfo.Parser);

	private RepeatedField<AssistTargetInfo> Strategy_ = CommonFields.DefaultAssistTargetInfos;

	public const int MajorCityAssistFieldNumber = 8;

	private static readonly FieldCodec<AssistTargetInfo> _repeated_MajorCityAssist_codec = FieldCodec.ForMessage(66u, AssistTargetInfo.Parser);

	private RepeatedField<AssistTargetInfo> MajorCityAssist_ = CommonFields.DefaultAssistTargetInfos;

	public const int MajorCityTriggerFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_MajorCityTrigger_codec = FieldCodec.ForInt32(74u);

	private RepeatedField<int> MajorCityTrigger_ = CommonFields.DefaultInts;

	public const int UnlockStrategyListFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_UnlockStrategyList_codec = FieldCodec.ForInt32(82u);

	private RepeatedField<int> UnlockStrategyList_ = CommonFields.DefaultInts;

	public const int MainHallPrefabPathFieldNumber = 11;

	private string MainHallPrefabPath_ = "";

	public const int MajorCityEffectDescStrKeyFieldNumber = 12;

	private string MajorCityEffectDescStrKey_ = "";

	public static bool AllHasInit { get; set; }

	public bool HasInit { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSelfBuildSectCityLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSelfBuildSectCityLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int CityId
	{
		get
		{
			return CityId_;
		}
		set
		{
			CityId_ = value;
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
	public int MaxActor
	{
		get
		{
			return MaxActor_;
		}
		set
		{
			MaxActor_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaxOrganCost
	{
		get
		{
			return MaxOrganCost_;
		}
		set
		{
			MaxOrganCost_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<AssistTargetInfo> Strategy => Strategy_;

	[DebuggerNonUserCode]
	public RepeatedField<AssistTargetInfo> MajorCityAssist => MajorCityAssist_;

	[DebuggerNonUserCode]
	public RepeatedField<int> MajorCityTrigger => MajorCityTrigger_;

	[DebuggerNonUserCode]
	public RepeatedField<int> UnlockStrategyList => UnlockStrategyList_;

	[DebuggerNonUserCode]
	public string MainHallPrefabPath
	{
		get
		{
			return MainHallPrefabPath_;
		}
		set
		{
			MainHallPrefabPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string MajorCityEffectDescStrKey
	{
		get
		{
			return MajorCityEffectDescStrKey_;
		}
		set
		{
			MajorCityEffectDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string MajorCityEffectDesc => ConfigDataUtils._0024Shb(MajorCityEffectDescStrKey);

	public void AddStrategyInfo(AssistTargetInfo p1)
	{
		if (m_strategyInfos == null)
		{
			m_strategyInfos = new Dictionary<int, AssistTargetInfo>();
		}
		if (!m_strategyInfos.ContainsKey(p1.AssistId))
		{
			m_strategyInfos.Add(p1.AssistId, p1);
		}
	}

	public AssistTargetInfo GetStrategyInfo(int p1)
	{
		ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectCityLevelInfo();
		if (m_strategyInfos == null)
		{
			return null;
		}
		m_strategyInfos.TryGetValue(p1, out var value);
		return value;
	}

	public static void SetCityLevelInfo(ConfigDataSelfBuildSectCityLevelInfo p1)
	{
		if (m_cityLevelInfos == null)
		{
			m_cityLevelInfos = new Dictionary<int, Dictionary<int, ConfigDataSelfBuildSectCityLevelInfo>>();
		}
		if (!m_cityLevelInfos.TryGetValue(p1.CityId, out var value))
		{
			value = new Dictionary<int, ConfigDataSelfBuildSectCityLevelInfo>();
			m_cityLevelInfos.Add(p1.CityId, value);
		}
		if (!value.ContainsKey(p1.Level))
		{
			value.Add(p1.Level, p1);
		}
	}

	public static ConfigDataSelfBuildSectCityLevelInfo GetCityLevelInfo(int p1, int p2)
	{
		ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectCityLevelInfo();
		if (m_cityLevelInfos == null)
		{
			return null;
		}
		if (!m_cityLevelInfos.TryGetValue(p1, out var value))
		{
			return null;
		}
		value.TryGetValue(p2, out var value2);
		return value2;
	}

	public static void ProcessStrategyUnlockLevel(Dictionary<int, ConfigDataSelfBuildSectCityLevelInfo> p1)
	{
		if (m_cityStrategyUnlockLevelMap == null)
		{
			m_cityStrategyUnlockLevelMap = new Dictionary<int, Dictionary<int, int>>();
		}
		Dictionary<int, List<ConfigDataSelfBuildSectCityLevelInfo>> dictionary = new Dictionary<int, List<ConfigDataSelfBuildSectCityLevelInfo>>();
		foreach (ConfigDataSelfBuildSectCityLevelInfo value in p1.Values)
		{
			if (!dictionary.ContainsKey(value.CityId))
			{
				dictionary.Add(value.CityId, new List<ConfigDataSelfBuildSectCityLevelInfo>());
			}
			dictionary.get_Item(value.CityId).Add(value);
		}
		foreach (List<ConfigDataSelfBuildSectCityLevelInfo> value2 in dictionary.Values)
		{
			value2.Sort((ConfigDataSelfBuildSectCityLevelInfo configDataSelfBuildSectCityLevelInfo, ConfigDataSelfBuildSectCityLevelInfo configDataSelfBuildSectCityLevelInfo2) => configDataSelfBuildSectCityLevelInfo.Level - configDataSelfBuildSectCityLevelInfo2.Level);
			Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
			m_cityStrategyUnlockLevelMap.Add(value2.get_Item(0).CityId, dictionary2);
			for (int num = 0; num < value2.Count; num++)
			{
				if (num == 0)
				{
					foreach (AssistTargetInfo item in value2.get_Item(0).Strategy)
					{
						dictionary2.Add(item.AssistId, value2.get_Item(0).Level);
					}
				}
				else if (value2.get_Item(num).Strategy.Count - value2.get_Item(num - 1).Strategy.Count > 0)
				{
					for (int num2 = value2.get_Item(num - 1).Strategy.Count; num2 < value2.get_Item(num).Strategy.Count; num2++)
					{
						dictionary2.Add(value2.get_Item(num).Strategy.get_Item(num2).AssistId, value2.get_Item(num).Level);
					}
				}
			}
		}
	}

	public static int GetStrategyUnlockedLevel(int p1, int p2)
	{
		if (!m_cityStrategyUnlockLevelMap.TryGetValue(p1, out var value) || value == null)
		{
			Debug.LogError($"城池id：{p1} 不存在");
			return 0;
		}
		if (!value.TryGetValue(p2, out var value2))
		{
			Debug.LogError($"策略id：{p2} 不存在");
			return 0;
		}
		return value2;
	}

	public static void ClearConfigDataCacheForGM()
	{
		AllHasInit = false;
		m_cityLevelInfos = new Dictionary<int, Dictionary<int, ConfigDataSelfBuildSectCityLevelInfo>>();
		m_cityStrategyUnlockLevelMap = new Dictionary<int, Dictionary<int, int>>();
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectCityLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectCityLevelInfo(ConfigDataSelfBuildSectCityLevelInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CityId_ = p1.CityId_;
		Level_ = p1.Level_;
		MaxActor_ = p1.MaxActor_;
		MaxOrganCost_ = p1.MaxOrganCost_;
		Strategy_ = p1.Strategy_.Clone();
		MajorCityAssist_ = p1.MajorCityAssist_.Clone();
		MajorCityTrigger_ = p1.MajorCityTrigger_.Clone();
		UnlockStrategyList_ = p1.UnlockStrategyList_.Clone();
		MainHallPrefabPath_ = p1.MainHallPrefabPath_;
		MajorCityEffectDescStrKey_ = p1.MajorCityEffectDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectCityLevelInfo Clone()
	{
		return new ConfigDataSelfBuildSectCityLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSelfBuildSectCityLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSelfBuildSectCityLevelInfo p1)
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
		if (CityId != p1.CityId)
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (MaxActor != p1.MaxActor)
		{
			return false;
		}
		if (MaxOrganCost != p1.MaxOrganCost)
		{
			return false;
		}
		if (!Strategy_.Equals(p1.Strategy_))
		{
			return false;
		}
		if (!MajorCityAssist_.Equals(p1.MajorCityAssist_))
		{
			return false;
		}
		if (!MajorCityTrigger_.Equals(p1.MajorCityTrigger_))
		{
			return false;
		}
		if (!UnlockStrategyList_.Equals(p1.UnlockStrategyList_))
		{
			return false;
		}
		if (MainHallPrefabPath != p1.MainHallPrefabPath)
		{
			return false;
		}
		if (MajorCityEffectDescStrKey != p1.MajorCityEffectDescStrKey)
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
		if (CityId != 0)
		{
			num ^= CityId.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (MaxActor != 0)
		{
			num ^= MaxActor.GetHashCode();
		}
		if (MaxOrganCost != 0)
		{
			num ^= MaxOrganCost.GetHashCode();
		}
		num ^= Strategy_.GetHashCode();
		num ^= MajorCityAssist_.GetHashCode();
		num ^= MajorCityTrigger_.GetHashCode();
		num ^= UnlockStrategyList_.GetHashCode();
		if (MainHallPrefabPath.Length != 0)
		{
			num ^= MainHallPrefabPath.GetHashCode();
		}
		if (MajorCityEffectDescStrKey.Length != 0)
		{
			num ^= MajorCityEffectDescStrKey.GetHashCode();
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
		if (CityId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CityId);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Level);
		}
		if (MaxActor != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(MaxActor);
		}
		if (MaxOrganCost != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(MaxOrganCost);
		}
		Strategy_.WriteTo(p1, _repeated_Strategy_codec);
		MajorCityAssist_.WriteTo(p1, _repeated_MajorCityAssist_codec);
		MajorCityTrigger_.WriteTo(p1, _repeated_MajorCityTrigger_codec);
		UnlockStrategyList_.WriteTo(p1, _repeated_UnlockStrategyList_codec);
		if (MainHallPrefabPath.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(MainHallPrefabPath);
		}
		if (MajorCityEffectDescStrKey.Length != 0)
		{
			p1.WriteRawTag(98);
			p1.WriteString(MajorCityEffectDescStrKey);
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
		if (CityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CityId);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (MaxActor != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxActor);
		}
		if (MaxOrganCost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxOrganCost);
		}
		num += Strategy_.CalculateSize(_repeated_Strategy_codec);
		num += MajorCityAssist_.CalculateSize(_repeated_MajorCityAssist_codec);
		num += MajorCityTrigger_.CalculateSize(_repeated_MajorCityTrigger_codec);
		num += UnlockStrategyList_.CalculateSize(_repeated_UnlockStrategyList_codec);
		if (MainHallPrefabPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MainHallPrefabPath);
		}
		if (MajorCityEffectDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MajorCityEffectDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSelfBuildSectCityLevelInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.CityId != 0)
		{
			CityId = p1.CityId;
		}
		if (p1.Level != 0)
		{
			Level = p1.Level;
		}
		if (p1.MaxActor != 0)
		{
			MaxActor = p1.MaxActor;
		}
		if (p1.MaxOrganCost != 0)
		{
			MaxOrganCost = p1.MaxOrganCost;
		}
		if (Strategy_ == CommonFields.DefaultAssistTargetInfos)
		{
			Strategy_ = CommonFields.TempAssistTargetInfos;
			Strategy_.Add(p1.Strategy_);
			if (Strategy_.Count != 0)
			{
				CommonFields.TempAssistTargetInfos = new RepeatedField<AssistTargetInfo>();
			}
			else
			{
				Strategy_ = CommonFields.DefaultAssistTargetInfos;
			}
		}
		else
		{
			Strategy_.Add(p1.Strategy_);
		}
		if (MajorCityAssist_ == CommonFields.DefaultAssistTargetInfos)
		{
			MajorCityAssist_ = CommonFields.TempAssistTargetInfos;
			MajorCityAssist_.Add(p1.MajorCityAssist_);
			if (MajorCityAssist_.Count != 0)
			{
				CommonFields.TempAssistTargetInfos = new RepeatedField<AssistTargetInfo>();
			}
			else
			{
				MajorCityAssist_ = CommonFields.DefaultAssistTargetInfos;
			}
		}
		else
		{
			MajorCityAssist_.Add(p1.MajorCityAssist_);
		}
		if (MajorCityTrigger_ == CommonFields.DefaultInts)
		{
			MajorCityTrigger_ = CommonFields.TempInts;
			MajorCityTrigger_.Add(p1.MajorCityTrigger_);
			if (MajorCityTrigger_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				MajorCityTrigger_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			MajorCityTrigger_.Add(p1.MajorCityTrigger_);
		}
		if (UnlockStrategyList_ == CommonFields.DefaultInts)
		{
			UnlockStrategyList_ = CommonFields.TempInts;
			UnlockStrategyList_.Add(p1.UnlockStrategyList_);
			if (UnlockStrategyList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				UnlockStrategyList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			UnlockStrategyList_.Add(p1.UnlockStrategyList_);
		}
		if (p1.MainHallPrefabPath.Length != 0)
		{
			MainHallPrefabPath = p1.MainHallPrefabPath;
		}
		if (p1.MajorCityEffectDescStrKey.Length != 0)
		{
			MajorCityEffectDescStrKey = p1.MajorCityEffectDescStrKey;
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
				CityId = p1.ReadInt32();
				break;
			case 32u:
				Level = p1.ReadInt32();
				break;
			case 40u:
				MaxActor = p1.ReadInt32();
				break;
			case 48u:
				MaxOrganCost = p1.ReadInt32();
				break;
			case 58u:
				if (Strategy_ == CommonFields.DefaultAssistTargetInfos)
				{
					Strategy_ = CommonFields.TempAssistTargetInfos;
					Strategy_.AddEntriesFrom(p1, _repeated_Strategy_codec);
					if (Strategy_.Count != 0)
					{
						CommonFields.TempAssistTargetInfos = new RepeatedField<AssistTargetInfo>();
					}
					else
					{
						Strategy_ = CommonFields.DefaultAssistTargetInfos;
					}
				}
				else
				{
					Strategy_.AddEntriesFrom(p1, _repeated_Strategy_codec);
				}
				break;
			case 66u:
				if (MajorCityAssist_ == CommonFields.DefaultAssistTargetInfos)
				{
					MajorCityAssist_ = CommonFields.TempAssistTargetInfos;
					MajorCityAssist_.AddEntriesFrom(p1, _repeated_MajorCityAssist_codec);
					if (MajorCityAssist_.Count != 0)
					{
						CommonFields.TempAssistTargetInfos = new RepeatedField<AssistTargetInfo>();
					}
					else
					{
						MajorCityAssist_ = CommonFields.DefaultAssistTargetInfos;
					}
				}
				else
				{
					MajorCityAssist_.AddEntriesFrom(p1, _repeated_MajorCityAssist_codec);
				}
				break;
			case 72u:
			case 74u:
				if (MajorCityTrigger_ == CommonFields.DefaultInts)
				{
					MajorCityTrigger_ = CommonFields.TempInts;
					MajorCityTrigger_.AddEntriesFrom(p1, _repeated_MajorCityTrigger_codec);
					if (MajorCityTrigger_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						MajorCityTrigger_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					MajorCityTrigger_.AddEntriesFrom(p1, _repeated_MajorCityTrigger_codec);
				}
				break;
			case 80u:
			case 82u:
				if (UnlockStrategyList_ == CommonFields.DefaultInts)
				{
					UnlockStrategyList_ = CommonFields.TempInts;
					UnlockStrategyList_.AddEntriesFrom(p1, _repeated_UnlockStrategyList_codec);
					if (UnlockStrategyList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						UnlockStrategyList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					UnlockStrategyList_.AddEntriesFrom(p1, _repeated_UnlockStrategyList_codec);
				}
				break;
			case 90u:
				MainHallPrefabPath = string.Intern(p1.ReadString());
				break;
			case 98u:
				MajorCityEffectDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
