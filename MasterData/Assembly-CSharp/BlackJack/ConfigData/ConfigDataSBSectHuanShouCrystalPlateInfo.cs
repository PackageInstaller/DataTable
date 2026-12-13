using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSBSectHuanShouCrystalPlateInfo : IMessage<ConfigDataSBSectHuanShouCrystalPlateInfo>, IMessage, IEquatable<ConfigDataSBSectHuanShouCrystalPlateInfo>, IDeepCloneable<ConfigDataSBSectHuanShouCrystalPlateInfo>
{
	public static Dictionary<int, List<ConfigDataSBSectHuanShouCrystalPlateInfo>> s_SeasonHuanShouCrystalPlateList = new Dictionary<int, List<ConfigDataSBSectHuanShouCrystalPlateInfo>>();

	private static readonly MessageParser<ConfigDataSBSectHuanShouCrystalPlateInfo> _parser = new MessageParser<ConfigDataSBSectHuanShouCrystalPlateInfo>(() => new ConfigDataSBSectHuanShouCrystalPlateInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SeasonIdFieldNumber = 3;

	private int SeasonId_;

	public const int UnlockSectLevelFieldNumber = 4;

	private int UnlockSectLevel_;

	public const int FeatureActiveConditionsFieldNumber = 5;

	private static readonly FieldCodec<ActiveCondition> _repeated_FeatureActiveConditions_codec = FieldCodec.ForMessage(42u, ActiveCondition.Parser);

	private RepeatedField<ActiveCondition> FeatureActiveConditions_ = CommonFields.DefaultActiveConditions;

	public const int FeatureBuffFieldNumber = 6;

	private int FeatureBuff_;

	public const int IconFieldNumber = 7;

	private string Icon_ = "";

	public const int BigPrefabFieldNumber = 8;

	private string BigPrefab_ = "";

	public const int NameKeyFieldNumber = 9;

	private string NameKey_ = "";

	public const int ActiveConditionStrKeyFieldNumber = 10;

	private string ActiveConditionStrKey_ = "";

	public const int FeatureTermStrKeyFieldNumber = 11;

	private string FeatureTermStrKey_ = "";

	public static bool AllHasInit { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSBSectHuanShouCrystalPlateInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSBSectHuanShouCrystalPlateInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int SeasonId
	{
		get
		{
			return SeasonId_;
		}
		set
		{
			SeasonId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UnlockSectLevel
	{
		get
		{
			return UnlockSectLevel_;
		}
		set
		{
			UnlockSectLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ActiveCondition> FeatureActiveConditions => FeatureActiveConditions_;

	[DebuggerNonUserCode]
	public int FeatureBuff
	{
		get
		{
			return FeatureBuff_;
		}
		set
		{
			FeatureBuff_ = value;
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
	public string BigPrefab
	{
		get
		{
			return BigPrefab_;
		}
		set
		{
			BigPrefab_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NameKey
	{
		get
		{
			return NameKey_;
		}
		set
		{
			NameKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024MGb(NameKey);

	[DebuggerNonUserCode]
	public string ActiveConditionStrKey
	{
		get
		{
			return ActiveConditionStrKey_;
		}
		set
		{
			ActiveConditionStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string ActiveConditionStr => ConfigDataUtils._0024MGb(ActiveConditionStrKey);

	[DebuggerNonUserCode]
	public string FeatureTermStrKey
	{
		get
		{
			return FeatureTermStrKey_;
		}
		set
		{
			FeatureTermStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string FeatureTermStr => ConfigDataUtils._0024MGb(FeatureTermStrKey);

	public static List<ConfigDataSBSectHuanShouCrystalPlateInfo> GetSeasonAllHuanShouCrystalPlate(int _1)
	{
		if (!AllHasInit)
		{
			ConfigDataLoader.Instance.GetAllConfigDataSBSectHuanShouCrystalPlateInfo();
		}
		if (s_SeasonHuanShouCrystalPlateList.ContainsKey(_1))
		{
			return s_SeasonHuanShouCrystalPlateList.get_Item(_1);
		}
		return null;
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouCrystalPlateInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouCrystalPlateInfo(ConfigDataSBSectHuanShouCrystalPlateInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		SeasonId_ = _1.SeasonId_;
		UnlockSectLevel_ = _1.UnlockSectLevel_;
		FeatureActiveConditions_ = _1.FeatureActiveConditions_.Clone();
		FeatureBuff_ = _1.FeatureBuff_;
		Icon_ = _1.Icon_;
		BigPrefab_ = _1.BigPrefab_;
		NameKey_ = _1.NameKey_;
		ActiveConditionStrKey_ = _1.ActiveConditionStrKey_;
		FeatureTermStrKey_ = _1.FeatureTermStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouCrystalPlateInfo Clone()
	{
		return new ConfigDataSBSectHuanShouCrystalPlateInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSBSectHuanShouCrystalPlateInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSBSectHuanShouCrystalPlateInfo _1)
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
		if (SeasonId != _1.SeasonId)
		{
			return false;
		}
		if (UnlockSectLevel != _1.UnlockSectLevel)
		{
			return false;
		}
		if (!FeatureActiveConditions_.Equals(_1.FeatureActiveConditions_))
		{
			return false;
		}
		if (FeatureBuff != _1.FeatureBuff)
		{
			return false;
		}
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (BigPrefab != _1.BigPrefab)
		{
			return false;
		}
		if (NameKey != _1.NameKey)
		{
			return false;
		}
		if (ActiveConditionStrKey != _1.ActiveConditionStrKey)
		{
			return false;
		}
		if (FeatureTermStrKey != _1.FeatureTermStrKey)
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
		if (SeasonId != 0)
		{
			num ^= SeasonId.GetHashCode();
		}
		if (UnlockSectLevel != 0)
		{
			num ^= UnlockSectLevel.GetHashCode();
		}
		num ^= FeatureActiveConditions_.GetHashCode();
		if (FeatureBuff != 0)
		{
			num ^= FeatureBuff.GetHashCode();
		}
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (BigPrefab.Length != 0)
		{
			num ^= BigPrefab.GetHashCode();
		}
		if (NameKey.Length != 0)
		{
			num ^= NameKey.GetHashCode();
		}
		if (ActiveConditionStrKey.Length != 0)
		{
			num ^= ActiveConditionStrKey.GetHashCode();
		}
		if (FeatureTermStrKey.Length != 0)
		{
			num ^= FeatureTermStrKey.GetHashCode();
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
		if (SeasonId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(SeasonId);
		}
		if (UnlockSectLevel != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(UnlockSectLevel);
		}
		FeatureActiveConditions_.WriteTo(_1, _repeated_FeatureActiveConditions_codec);
		if (FeatureBuff != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(FeatureBuff);
		}
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(Icon);
		}
		if (BigPrefab.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(BigPrefab);
		}
		if (NameKey.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(NameKey);
		}
		if (ActiveConditionStrKey.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(ActiveConditionStrKey);
		}
		if (FeatureTermStrKey.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(FeatureTermStrKey);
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
		if (SeasonId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SeasonId);
		}
		if (UnlockSectLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockSectLevel);
		}
		num += FeatureActiveConditions_.CalculateSize(_repeated_FeatureActiveConditions_codec);
		if (FeatureBuff != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FeatureBuff);
		}
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (BigPrefab.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BigPrefab);
		}
		if (NameKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameKey);
		}
		if (ActiveConditionStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ActiveConditionStrKey);
		}
		if (FeatureTermStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FeatureTermStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSBSectHuanShouCrystalPlateInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.SeasonId != 0)
		{
			SeasonId = _1.SeasonId;
		}
		if (_1.UnlockSectLevel != 0)
		{
			UnlockSectLevel = _1.UnlockSectLevel;
		}
		if (FeatureActiveConditions_ == CommonFields.DefaultActiveConditions)
		{
			FeatureActiveConditions_ = CommonFields.TempActiveConditions;
			FeatureActiveConditions_.Add(_1.FeatureActiveConditions_);
			if (FeatureActiveConditions_.Count != 0)
			{
				CommonFields.TempActiveConditions = new RepeatedField<ActiveCondition>();
			}
			else
			{
				FeatureActiveConditions_ = CommonFields.DefaultActiveConditions;
			}
		}
		else
		{
			FeatureActiveConditions_.Add(_1.FeatureActiveConditions_);
		}
		if (_1.FeatureBuff != 0)
		{
			FeatureBuff = _1.FeatureBuff;
		}
		if (_1.Icon.Length != 0)
		{
			Icon = _1.Icon;
		}
		if (_1.BigPrefab.Length != 0)
		{
			BigPrefab = _1.BigPrefab;
		}
		if (_1.NameKey.Length != 0)
		{
			NameKey = _1.NameKey;
		}
		if (_1.ActiveConditionStrKey.Length != 0)
		{
			ActiveConditionStrKey = _1.ActiveConditionStrKey;
		}
		if (_1.FeatureTermStrKey.Length != 0)
		{
			FeatureTermStrKey = _1.FeatureTermStrKey;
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
				SeasonId = _1.ReadInt32();
				break;
			case 32u:
				UnlockSectLevel = _1.ReadInt32();
				break;
			case 42u:
				if (FeatureActiveConditions_ == CommonFields.DefaultActiveConditions)
				{
					FeatureActiveConditions_ = CommonFields.TempActiveConditions;
					FeatureActiveConditions_.AddEntriesFrom(_1, _repeated_FeatureActiveConditions_codec);
					if (FeatureActiveConditions_.Count != 0)
					{
						CommonFields.TempActiveConditions = new RepeatedField<ActiveCondition>();
					}
					else
					{
						FeatureActiveConditions_ = CommonFields.DefaultActiveConditions;
					}
				}
				else
				{
					FeatureActiveConditions_.AddEntriesFrom(_1, _repeated_FeatureActiveConditions_codec);
				}
				break;
			case 48u:
				FeatureBuff = _1.ReadInt32();
				break;
			case 58u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 66u:
				BigPrefab = string.Intern(_1.ReadString());
				break;
			case 74u:
				NameKey = string.Intern(_1.ReadString());
				break;
			case 82u:
				ActiveConditionStrKey = string.Intern(_1.ReadString());
				break;
			case 90u:
				FeatureTermStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
