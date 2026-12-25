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

	public string Desc => ConfigDataUtils._0024Shb(DescStrKey);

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

	public string DescForNum => ConfigDataUtils._0024Shb(DescForNumStrKey);

	public ConfigDataSBSectHuanShouCrystalTermEffectInfo GetEffectInfoByRarity(SBSectHuanShouCrystalTermRarity p1)
	{
		if (m_rarity2EffectDict.ContainsKey(p1))
		{
			return m_rarity2EffectDict.get_Item(p1);
		}
		return null;
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouCrystalTermInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouCrystalTermInfo(ConfigDataSBSectHuanShouCrystalTermInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		TermGroup_ = p1.TermGroup_;
		TermFuncType_ = p1.TermFuncType_;
		SpecificCrystalType_ = p1.SpecificCrystalType_;
		RandomWeight_ = p1.RandomWeight_;
		LevelEffectList_ = p1.LevelEffectList_.Clone();
		DescStrKey_ = p1.DescStrKey_;
		DescForNumStrKey_ = p1.DescForNumStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouCrystalTermInfo Clone()
	{
		return new ConfigDataSBSectHuanShouCrystalTermInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSBSectHuanShouCrystalTermInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSBSectHuanShouCrystalTermInfo p1)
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
		if (TermGroup != p1.TermGroup)
		{
			return false;
		}
		if (TermFuncType != p1.TermFuncType)
		{
			return false;
		}
		if (SpecificCrystalType != p1.SpecificCrystalType)
		{
			return false;
		}
		if (RandomWeight != p1.RandomWeight)
		{
			return false;
		}
		if (!LevelEffectList_.Equals(p1.LevelEffectList_))
		{
			return false;
		}
		if (DescStrKey != p1.DescStrKey)
		{
			return false;
		}
		if (DescForNumStrKey != p1.DescForNumStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (TermGroup != SBSectHuanShouCrystalTermGroupType.SBSectHuanShouCrystalTermGroupType_Basic)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)TermGroup);
		}
		if (TermFuncType != SBSectHuanShouCrystalTermFuncType.SBSectHuanShouCrystalTermFuncType_None)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)TermFuncType);
		}
		if (SpecificCrystalType != SBSectHuanShouCrystalType.SBSectHuanShouCrystalType_None)
		{
			p1.WriteRawTag(40);
			p1.WriteEnum((int)SpecificCrystalType);
		}
		if (RandomWeight != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(RandomWeight);
		}
		LevelEffectList_.WriteTo(p1, _repeated_LevelEffectList_codec);
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(DescStrKey);
		}
		if (DescForNumStrKey.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(DescForNumStrKey);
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
	public void MergeFrom(ConfigDataSBSectHuanShouCrystalTermInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.TermGroup != SBSectHuanShouCrystalTermGroupType.SBSectHuanShouCrystalTermGroupType_Basic)
		{
			TermGroup = p1.TermGroup;
		}
		if (p1.TermFuncType != SBSectHuanShouCrystalTermFuncType.SBSectHuanShouCrystalTermFuncType_None)
		{
			TermFuncType = p1.TermFuncType;
		}
		if (p1.SpecificCrystalType != SBSectHuanShouCrystalType.SBSectHuanShouCrystalType_None)
		{
			SpecificCrystalType = p1.SpecificCrystalType;
		}
		if (p1.RandomWeight != 0)
		{
			RandomWeight = p1.RandomWeight;
		}
		if (LevelEffectList_ == CommonFields.DefaultInts)
		{
			LevelEffectList_ = CommonFields.TempInts;
			LevelEffectList_.Add(p1.LevelEffectList_);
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
			LevelEffectList_.Add(p1.LevelEffectList_);
		}
		if (p1.DescStrKey.Length != 0)
		{
			DescStrKey = p1.DescStrKey;
		}
		if (p1.DescForNumStrKey.Length != 0)
		{
			DescForNumStrKey = p1.DescForNumStrKey;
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
				TermGroup_ = (SBSectHuanShouCrystalTermGroupType)p1.ReadEnum();
				break;
			case 32u:
				TermFuncType_ = (SBSectHuanShouCrystalTermFuncType)p1.ReadEnum();
				break;
			case 40u:
				SpecificCrystalType_ = (SBSectHuanShouCrystalType)p1.ReadEnum();
				break;
			case 48u:
				RandomWeight = p1.ReadInt32();
				break;
			case 56u:
			case 58u:
				if (LevelEffectList_ == CommonFields.DefaultInts)
				{
					LevelEffectList_ = CommonFields.TempInts;
					LevelEffectList_.AddEntriesFrom(p1, _repeated_LevelEffectList_codec);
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
					LevelEffectList_.AddEntriesFrom(p1, _repeated_LevelEffectList_codec);
				}
				break;
			case 66u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			case 74u:
				DescForNumStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
