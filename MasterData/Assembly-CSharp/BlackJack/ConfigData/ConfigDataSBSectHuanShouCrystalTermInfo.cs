using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSBSectHuanShouCrystalTermInfo : IMessage<ConfigDataSBSectHuanShouCrystalTermInfo>, IMessage, IEquatable<ConfigDataSBSectHuanShouCrystalTermInfo>, IDeepCloneable<ConfigDataSBSectHuanShouCrystalTermInfo>
{
	public Dictionary<SBSectHuanShouCrystalTermRarity, ConfigDataSBSectHuanShouCrystalTermEffectInfo> m_rarity2EffectDict = new Dictionary<SBSectHuanShouCrystalTermRarity, ConfigDataSBSectHuanShouCrystalTermEffectInfo>();

	private static readonly MessageParser<ConfigDataSBSectHuanShouCrystalTermInfo> _parser = new MessageParser<ConfigDataSBSectHuanShouCrystalTermInfo>(() => new ConfigDataSBSectHuanShouCrystalTermInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TermGroupFieldNumber = 3;

	private SBSectHuanShouCrystalTermGroupType TermGroup_;

	public const int TermFuncTypeFieldNumber = 4;

	private SBSectHuanShouCrystalTermFuncType TermFuncType_;

	public const int SpecificCrystalTypeFieldNumber = 5;

	private SBSectHuanShouCrystalType SpecificCrystalType_;

	public const int RandomWeightFieldNumber = 6;

	private int RandomWeight_;

	public const int LevelEffectListFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_LevelEffectList_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> LevelEffectList_ = CommonFields.DefaultInts;

	public const int DescStrKeyFieldNumber = 8;

	private string DescStrKey_ = "";

	public const int DescForNumStrKeyFieldNumber = 9;

	private string DescForNumStrKey_ = "";

	public static bool AllHasInit { get; set; }

	public bool HasInit { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSBSectHuanShouCrystalTermInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSBSectHuanShouCrystalTermInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public SBSectHuanShouCrystalTermGroupType TermGroup
	{
		get
		{
			return TermGroup_;
		}
		set
		{
			TermGroup_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalTermFuncType TermFuncType
	{
		get
		{
			return TermFuncType_;
		}
		set
		{
			TermFuncType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalType SpecificCrystalType
	{
		get
		{
			return SpecificCrystalType_;
		}
		set
		{
			SpecificCrystalType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RandomWeight
	{
		get
		{
			return RandomWeight_;
		}
		set
		{
			RandomWeight_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> LevelEffectList => LevelEffectList_;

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

	public string Desc => ConfigDataUtils._0024MGb(DescStrKey);

	[DebuggerNonUserCode]
	public string DescForNumStrKey
	{
		get
		{
			return DescForNumStrKey_;
		}
		set
		{
			DescForNumStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string DescForNum => ConfigDataUtils._0024MGb(DescForNumStrKey);

	public ConfigDataSBSectHuanShouCrystalTermEffectInfo GetEffectInfoByRarity(SBSectHuanShouCrystalTermRarity _1)
	{
		if (m_rarity2EffectDict.ContainsKey(_1))
		{
			return m_rarity2EffectDict.get_Item(_1);
		}
		return null;
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouCrystalTermInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouCrystalTermInfo(ConfigDataSBSectHuanShouCrystalTermInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		TermGroup_ = _1.TermGroup_;
		TermFuncType_ = _1.TermFuncType_;
		SpecificCrystalType_ = _1.SpecificCrystalType_;
		RandomWeight_ = _1.RandomWeight_;
		LevelEffectList_ = _1.LevelEffectList_.Clone();
		DescStrKey_ = _1.DescStrKey_;
		DescForNumStrKey_ = _1.DescForNumStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouCrystalTermInfo Clone()
	{
		return new ConfigDataSBSectHuanShouCrystalTermInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSBSectHuanShouCrystalTermInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSBSectHuanShouCrystalTermInfo _1)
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
		if (TermGroup != _1.TermGroup)
		{
			return false;
		}
		if (TermFuncType != _1.TermFuncType)
		{
			return false;
		}
		if (SpecificCrystalType != _1.SpecificCrystalType)
		{
			return false;
		}
		if (RandomWeight != _1.RandomWeight)
		{
			return false;
		}
		if (!LevelEffectList_.Equals(_1.LevelEffectList_))
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
		{
			return false;
		}
		if (DescForNumStrKey != _1.DescForNumStrKey)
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
		if (TermGroup != SBSectHuanShouCrystalTermGroupType.SBSectHuanShouCrystalTermGroupType_Basic)
		{
			num ^= TermGroup.GetHashCode();
		}
		if (TermFuncType != SBSectHuanShouCrystalTermFuncType.SBSectHuanShouCrystalTermFuncType_None)
		{
			num ^= TermFuncType.GetHashCode();
		}
		if (SpecificCrystalType != SBSectHuanShouCrystalType.SBSectHuanShouCrystalType_None)
		{
			num ^= SpecificCrystalType.GetHashCode();
		}
		if (RandomWeight != 0)
		{
			num ^= RandomWeight.GetHashCode();
		}
		num ^= LevelEffectList_.GetHashCode();
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
		}
		if (DescForNumStrKey.Length != 0)
		{
			num ^= DescForNumStrKey.GetHashCode();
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
		if (TermGroup != SBSectHuanShouCrystalTermGroupType.SBSectHuanShouCrystalTermGroupType_Basic)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)TermGroup);
		}
		if (TermFuncType != SBSectHuanShouCrystalTermFuncType.SBSectHuanShouCrystalTermFuncType_None)
		{
			_1.WriteRawTag(32);
			_1.WriteEnum((int)TermFuncType);
		}
		if (SpecificCrystalType != SBSectHuanShouCrystalType.SBSectHuanShouCrystalType_None)
		{
			_1.WriteRawTag(40);
			_1.WriteEnum((int)SpecificCrystalType);
		}
		if (RandomWeight != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(RandomWeight);
		}
		LevelEffectList_.WriteTo(_1, _repeated_LevelEffectList_codec);
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(DescStrKey);
		}
		if (DescForNumStrKey.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(DescForNumStrKey);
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
		if (TermGroup != SBSectHuanShouCrystalTermGroupType.SBSectHuanShouCrystalTermGroupType_Basic)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)TermGroup);
		}
		if (TermFuncType != SBSectHuanShouCrystalTermFuncType.SBSectHuanShouCrystalTermFuncType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)TermFuncType);
		}
		if (SpecificCrystalType != SBSectHuanShouCrystalType.SBSectHuanShouCrystalType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)SpecificCrystalType);
		}
		if (RandomWeight != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RandomWeight);
		}
		num += LevelEffectList_.CalculateSize(_repeated_LevelEffectList_codec);
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (DescForNumStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescForNumStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSBSectHuanShouCrystalTermInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.TermGroup != SBSectHuanShouCrystalTermGroupType.SBSectHuanShouCrystalTermGroupType_Basic)
		{
			TermGroup = _1.TermGroup;
		}
		if (_1.TermFuncType != SBSectHuanShouCrystalTermFuncType.SBSectHuanShouCrystalTermFuncType_None)
		{
			TermFuncType = _1.TermFuncType;
		}
		if (_1.SpecificCrystalType != SBSectHuanShouCrystalType.SBSectHuanShouCrystalType_None)
		{
			SpecificCrystalType = _1.SpecificCrystalType;
		}
		if (_1.RandomWeight != 0)
		{
			RandomWeight = _1.RandomWeight;
		}
		if (LevelEffectList_ == CommonFields.DefaultInts)
		{
			LevelEffectList_ = CommonFields.TempInts;
			LevelEffectList_.Add(_1.LevelEffectList_);
			if (LevelEffectList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				LevelEffectList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			LevelEffectList_.Add(_1.LevelEffectList_);
		}
		if (_1.DescStrKey.Length != 0)
		{
			DescStrKey = _1.DescStrKey;
		}
		if (_1.DescForNumStrKey.Length != 0)
		{
			DescForNumStrKey = _1.DescForNumStrKey;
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
				TermGroup_ = (SBSectHuanShouCrystalTermGroupType)_1.ReadEnum();
				break;
			case 32u:
				TermFuncType_ = (SBSectHuanShouCrystalTermFuncType)_1.ReadEnum();
				break;
			case 40u:
				SpecificCrystalType_ = (SBSectHuanShouCrystalType)_1.ReadEnum();
				break;
			case 48u:
				RandomWeight = _1.ReadInt32();
				break;
			case 56u:
			case 58u:
				if (LevelEffectList_ == CommonFields.DefaultInts)
				{
					LevelEffectList_ = CommonFields.TempInts;
					LevelEffectList_.AddEntriesFrom(_1, _repeated_LevelEffectList_codec);
					if (LevelEffectList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						LevelEffectList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					LevelEffectList_.AddEntriesFrom(_1, _repeated_LevelEffectList_codec);
				}
				break;
			case 66u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			case 74u:
				DescForNumStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
