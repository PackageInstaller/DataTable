using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSelfBuildSectOrganLevelInfo : IMessage<ConfigDataSelfBuildSectOrganLevelInfo>, IMessage, IEquatable<ConfigDataSelfBuildSectOrganLevelInfo>, IDeepCloneable<ConfigDataSelfBuildSectOrganLevelInfo>
{
	private static readonly MessageParser<ConfigDataSelfBuildSectOrganLevelInfo> _parser = new MessageParser<ConfigDataSelfBuildSectOrganLevelInfo>(() => new ConfigDataSelfBuildSectOrganLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int OrganIdFieldNumber = 3;

	private int OrganId_;

	public const int OrganLevelFieldNumber = 4;

	private int OrganLevel_;

	public const int CharacterIdFieldNumber = 5;

	private int CharacterId_;

	public const int FacilitieIdFieldNumber = 6;

	private int FacilitieId_;

	public const int UpgradationConditionsFieldNumber = 7;

	private static readonly FieldCodec<ConditionInfo> _repeated_UpgradationConditions_codec = FieldCodec.ForMessage(58u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> UpgradationConditions_ = CommonFields.DefaultConditionInfos;

	public const int UpgradationCostFieldNumber = 8;

	private static readonly FieldCodec<ItemInfo> _repeated_UpgradationCost_codec = FieldCodec.ForMessage(66u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> UpgradationCost_ = CommonFields.DefaultItemInfos;

	public const int KillReputationFieldNumber = 9;

	private int KillReputation_;

	public const int PowerFieldNumber = 10;

	private int Power_;

	public const int IconFieldNumber = 11;

	private string Icon_ = "";

	public const int NameStrKeyFieldNumber = 12;

	private string NameStrKey_ = "";

	public ConfigDataCharacterInfo CharacterInfo
	{
		get
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(CharacterId);
			if (configDataCharacterInfo != null)
			{
				return configDataCharacterInfo;
			}
			ConfigDataFacilitieInfo configDataFacilitieInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieInfo(FacilitieId);
			if (configDataFacilitieInfo != null)
			{
				return ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataFacilitieInfo.CharacterID);
			}
			return null;
		}
	}

	public int Feature
	{
		get
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(CharacterId);
			ConfigDataFacilitieInfo configDataFacilitieInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieInfo(FacilitieId);
			if (configDataFacilitieInfo != null && configDataCharacterInfo == null)
			{
				configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataFacilitieInfo.CharacterID);
			}
			if (configDataCharacterInfo != null && configDataCharacterInfo.StarSkillIdList.Any())
			{
				return configDataCharacterInfo.StarSkillIdList.First();
			}
			return 0;
		}
	}

	public List<int> SkillIdList
	{
		get
		{
			List<int> list = new List<int>();
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(CharacterId);
			if (configDataCharacterInfo != null && configDataCharacterInfo.InitSkillIdList.Any())
			{
				list.AddRange(configDataCharacterInfo.InitSkillIdList);
				list.AddRange(configDataCharacterInfo.InitPassiveSkillIdList);
				return list;
			}
			return list;
		}
	}

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSelfBuildSectOrganLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSelfBuildSectOrganLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int OrganId
	{
		get
		{
			return OrganId_;
		}
		set
		{
			OrganId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int OrganLevel
	{
		get
		{
			return OrganLevel_;
		}
		set
		{
			OrganLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharacterId
	{
		get
		{
			return CharacterId_;
		}
		set
		{
			CharacterId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FacilitieId
	{
		get
		{
			return FacilitieId_;
		}
		set
		{
			FacilitieId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> UpgradationConditions => UpgradationConditions_;

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> UpgradationCost => UpgradationCost_;

	[DebuggerNonUserCode]
	public int KillReputation
	{
		get
		{
			return KillReputation_;
		}
		set
		{
			KillReputation_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Power
	{
		get
		{
			return Power_;
		}
		set
		{
			Power_ = value;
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

	public static ConfigDataSelfBuildSectOrganLevelInfo GetOrganLevelInfoByIdLevel(int _1, int _1)
	{
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectOrganLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectOrganLevelInfo())
		{
			if (item.Value.OrganId == _1 && item.Value.OrganLevel == _1)
			{
				return item.Value;
			}
		}
		return null;
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectOrganLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectOrganLevelInfo(ConfigDataSelfBuildSectOrganLevelInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		OrganId_ = _1.OrganId_;
		OrganLevel_ = _1.OrganLevel_;
		CharacterId_ = _1.CharacterId_;
		FacilitieId_ = _1.FacilitieId_;
		UpgradationConditions_ = _1.UpgradationConditions_.Clone();
		UpgradationCost_ = _1.UpgradationCost_.Clone();
		KillReputation_ = _1.KillReputation_;
		Power_ = _1.Power_;
		Icon_ = _1.Icon_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectOrganLevelInfo Clone()
	{
		return new ConfigDataSelfBuildSectOrganLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSelfBuildSectOrganLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSelfBuildSectOrganLevelInfo _1)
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
		if (OrganId != _1.OrganId)
		{
			return false;
		}
		if (OrganLevel != _1.OrganLevel)
		{
			return false;
		}
		if (CharacterId != _1.CharacterId)
		{
			return false;
		}
		if (FacilitieId != _1.FacilitieId)
		{
			return false;
		}
		if (!UpgradationConditions_.Equals(_1.UpgradationConditions_))
		{
			return false;
		}
		if (!UpgradationCost_.Equals(_1.UpgradationCost_))
		{
			return false;
		}
		if (KillReputation != _1.KillReputation)
		{
			return false;
		}
		if (Power != _1.Power)
		{
			return false;
		}
		if (Icon != _1.Icon)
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
		if (OrganId != 0)
		{
			num ^= OrganId.GetHashCode();
		}
		if (OrganLevel != 0)
		{
			num ^= OrganLevel.GetHashCode();
		}
		if (CharacterId != 0)
		{
			num ^= CharacterId.GetHashCode();
		}
		if (FacilitieId != 0)
		{
			num ^= FacilitieId.GetHashCode();
		}
		num ^= UpgradationConditions_.GetHashCode();
		num ^= UpgradationCost_.GetHashCode();
		if (KillReputation != 0)
		{
			num ^= KillReputation.GetHashCode();
		}
		if (Power != 0)
		{
			num ^= Power.GetHashCode();
		}
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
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
		if (OrganId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(OrganId);
		}
		if (OrganLevel != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(OrganLevel);
		}
		if (CharacterId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(CharacterId);
		}
		if (FacilitieId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(FacilitieId);
		}
		UpgradationConditions_.WriteTo(_1, _repeated_UpgradationConditions_codec);
		UpgradationCost_.WriteTo(_1, _repeated_UpgradationCost_codec);
		if (KillReputation != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(KillReputation);
		}
		if (Power != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(Power);
		}
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(Icon);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(98);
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
		if (OrganId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OrganId);
		}
		if (OrganLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OrganLevel);
		}
		if (CharacterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterId);
		}
		if (FacilitieId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FacilitieId);
		}
		num += UpgradationConditions_.CalculateSize(_repeated_UpgradationConditions_codec);
		num += UpgradationCost_.CalculateSize(_repeated_UpgradationCost_codec);
		if (KillReputation != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KillReputation);
		}
		if (Power != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Power);
		}
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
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
	public void MergeFrom(ConfigDataSelfBuildSectOrganLevelInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.OrganId != 0)
		{
			OrganId = _1.OrganId;
		}
		if (_1.OrganLevel != 0)
		{
			OrganLevel = _1.OrganLevel;
		}
		if (_1.CharacterId != 0)
		{
			CharacterId = _1.CharacterId;
		}
		if (_1.FacilitieId != 0)
		{
			FacilitieId = _1.FacilitieId;
		}
		if (UpgradationConditions_ == CommonFields.DefaultConditionInfos)
		{
			UpgradationConditions_ = CommonFields.TempConditionInfos;
			UpgradationConditions_.Add(_1.UpgradationConditions_);
			if (UpgradationConditions_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				UpgradationConditions_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			UpgradationConditions_.Add(_1.UpgradationConditions_);
		}
		if (UpgradationCost_ == CommonFields.DefaultItemInfos)
		{
			UpgradationCost_ = CommonFields.TempItemInfos;
			UpgradationCost_.Add(_1.UpgradationCost_);
			if (UpgradationCost_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				UpgradationCost_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			UpgradationCost_.Add(_1.UpgradationCost_);
		}
		if (_1.KillReputation != 0)
		{
			KillReputation = _1.KillReputation;
		}
		if (_1.Power != 0)
		{
			Power = _1.Power;
		}
		if (_1.Icon.Length != 0)
		{
			Icon = _1.Icon;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				OrganId = _1.ReadInt32();
				break;
			case 32u:
				OrganLevel = _1.ReadInt32();
				break;
			case 40u:
				CharacterId = _1.ReadInt32();
				break;
			case 48u:
				FacilitieId = _1.ReadInt32();
				break;
			case 58u:
				if (UpgradationConditions_ == CommonFields.DefaultConditionInfos)
				{
					UpgradationConditions_ = CommonFields.TempConditionInfos;
					UpgradationConditions_.AddEntriesFrom(_1, _repeated_UpgradationConditions_codec);
					if (UpgradationConditions_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						UpgradationConditions_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					UpgradationConditions_.AddEntriesFrom(_1, _repeated_UpgradationConditions_codec);
				}
				break;
			case 66u:
				if (UpgradationCost_ == CommonFields.DefaultItemInfos)
				{
					UpgradationCost_ = CommonFields.TempItemInfos;
					UpgradationCost_.AddEntriesFrom(_1, _repeated_UpgradationCost_codec);
					if (UpgradationCost_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						UpgradationCost_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					UpgradationCost_.AddEntriesFrom(_1, _repeated_UpgradationCost_codec);
				}
				break;
			case 72u:
				KillReputation = _1.ReadInt32();
				break;
			case 80u:
				Power = _1.ReadInt32();
				break;
			case 90u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 98u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
