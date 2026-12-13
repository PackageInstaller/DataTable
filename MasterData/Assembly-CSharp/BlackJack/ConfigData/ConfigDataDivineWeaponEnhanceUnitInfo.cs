using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataDivineWeaponEnhanceUnitInfo : IMessage<ConfigDataDivineWeaponEnhanceUnitInfo>, IMessage, IEquatable<ConfigDataDivineWeaponEnhanceUnitInfo>, IDeepCloneable<ConfigDataDivineWeaponEnhanceUnitInfo>
{
	public List<ConfigDataDivineWeaponEnhanceUnitLevelInfo> UnitLevelInfos = new List<ConfigDataDivineWeaponEnhanceUnitLevelInfo>();

	private static readonly MessageParser<ConfigDataDivineWeaponEnhanceUnitInfo> _parser = new MessageParser<ConfigDataDivineWeaponEnhanceUnitInfo>(() => new ConfigDataDivineWeaponEnhanceUnitInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int UnitTypeFieldNumber = 3;

	private DivineWeaponEnhanceUnitType UnitType_;

	public const int UnlockConditionsFieldNumber = 4;

	private static readonly FieldCodec<DivineWeaponEnhanceUnitUnlockCond> _repeated_UnlockConditions_codec = FieldCodec.ForMessage(34u, DivineWeaponEnhanceUnitUnlockCond.Parser);

	private RepeatedField<DivineWeaponEnhanceUnitUnlockCond> UnlockConditions_ = CommonFields.DefaultDivineWeaponEnhanceUnitUnlockConds;

	public const int SlotTypeFieldNumber = 5;

	private StarCrystalSlotType SlotType_;

	public const int IndexFieldNumber = 6;

	private int Index_;

	public const int SlotRecommend1FieldNumber = 7;

	private int SlotRecommend1_;

	public const int SlotRecommend2FieldNumber = 8;

	private int SlotRecommend2_;

	public const int SlotRecommend3FieldNumber = 9;

	private int SlotRecommend3_;

	public const int SlotRecommend4FieldNumber = 10;

	private int SlotRecommend4_;

	public const int NameStrKeyFieldNumber = 11;

	private string NameStrKey_ = "";

	public DivineWeaponEnhanceGroupType GroupType { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataDivineWeaponEnhanceUnitInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataDivineWeaponEnhanceUnitInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public DivineWeaponEnhanceUnitType UnitType
	{
		get
		{
			return UnitType_;
		}
		set
		{
			UnitType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<DivineWeaponEnhanceUnitUnlockCond> UnlockConditions => UnlockConditions_;

	[DebuggerNonUserCode]
	public StarCrystalSlotType SlotType
	{
		get
		{
			return SlotType_;
		}
		set
		{
			SlotType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Index
	{
		get
		{
			return Index_;
		}
		set
		{
			Index_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SlotRecommend1
	{
		get
		{
			return SlotRecommend1_;
		}
		set
		{
			SlotRecommend1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SlotRecommend2
	{
		get
		{
			return SlotRecommend2_;
		}
		set
		{
			SlotRecommend2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SlotRecommend3
	{
		get
		{
			return SlotRecommend3_;
		}
		set
		{
			SlotRecommend3_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SlotRecommend4
	{
		get
		{
			return SlotRecommend4_;
		}
		set
		{
			SlotRecommend4_ = value;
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
	public ConfigDataDivineWeaponEnhanceUnitInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataDivineWeaponEnhanceUnitInfo(ConfigDataDivineWeaponEnhanceUnitInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		UnitType_ = _1.UnitType_;
		UnlockConditions_ = _1.UnlockConditions_.Clone();
		SlotType_ = _1.SlotType_;
		Index_ = _1.Index_;
		SlotRecommend1_ = _1.SlotRecommend1_;
		SlotRecommend2_ = _1.SlotRecommend2_;
		SlotRecommend3_ = _1.SlotRecommend3_;
		SlotRecommend4_ = _1.SlotRecommend4_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataDivineWeaponEnhanceUnitInfo Clone()
	{
		return new ConfigDataDivineWeaponEnhanceUnitInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataDivineWeaponEnhanceUnitInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataDivineWeaponEnhanceUnitInfo _1)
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
		if (UnitType != _1.UnitType)
		{
			return false;
		}
		if (!UnlockConditions_.Equals(_1.UnlockConditions_))
		{
			return false;
		}
		if (SlotType != _1.SlotType)
		{
			return false;
		}
		if (Index != _1.Index)
		{
			return false;
		}
		if (SlotRecommend1 != _1.SlotRecommend1)
		{
			return false;
		}
		if (SlotRecommend2 != _1.SlotRecommend2)
		{
			return false;
		}
		if (SlotRecommend3 != _1.SlotRecommend3)
		{
			return false;
		}
		if (SlotRecommend4 != _1.SlotRecommend4)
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
		if (UnitType != DivineWeaponEnhanceUnitType.DivineWeaponEnhanceUnitType_Unknow)
		{
			num ^= UnitType.GetHashCode();
		}
		num ^= UnlockConditions_.GetHashCode();
		if (SlotType != StarCrystalSlotType.StarCrystalSlotType_None)
		{
			num ^= SlotType.GetHashCode();
		}
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
		}
		if (SlotRecommend1 != 0)
		{
			num ^= SlotRecommend1.GetHashCode();
		}
		if (SlotRecommend2 != 0)
		{
			num ^= SlotRecommend2.GetHashCode();
		}
		if (SlotRecommend3 != 0)
		{
			num ^= SlotRecommend3.GetHashCode();
		}
		if (SlotRecommend4 != 0)
		{
			num ^= SlotRecommend4.GetHashCode();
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
		if (UnitType != DivineWeaponEnhanceUnitType.DivineWeaponEnhanceUnitType_Unknow)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)UnitType);
		}
		UnlockConditions_.WriteTo(_1, _repeated_UnlockConditions_codec);
		if (SlotType != StarCrystalSlotType.StarCrystalSlotType_None)
		{
			_1.WriteRawTag(40);
			_1.WriteEnum((int)SlotType);
		}
		if (Index != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(Index);
		}
		if (SlotRecommend1 != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(SlotRecommend1);
		}
		if (SlotRecommend2 != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(SlotRecommend2);
		}
		if (SlotRecommend3 != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(SlotRecommend3);
		}
		if (SlotRecommend4 != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(SlotRecommend4);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(90);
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
		if (UnitType != DivineWeaponEnhanceUnitType.DivineWeaponEnhanceUnitType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)UnitType);
		}
		num += UnlockConditions_.CalculateSize(_repeated_UnlockConditions_codec);
		if (SlotType != StarCrystalSlotType.StarCrystalSlotType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)SlotType);
		}
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		if (SlotRecommend1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlotRecommend1);
		}
		if (SlotRecommend2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlotRecommend2);
		}
		if (SlotRecommend3 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlotRecommend3);
		}
		if (SlotRecommend4 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlotRecommend4);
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
	public void MergeFrom(ConfigDataDivineWeaponEnhanceUnitInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.UnitType != DivineWeaponEnhanceUnitType.DivineWeaponEnhanceUnitType_Unknow)
		{
			UnitType = _1.UnitType;
		}
		if (UnlockConditions_ == CommonFields.DefaultDivineWeaponEnhanceUnitUnlockConds)
		{
			UnlockConditions_ = CommonFields.TempDivineWeaponEnhanceUnitUnlockConds;
			UnlockConditions_.Add(_1.UnlockConditions_);
			if (UnlockConditions_.Count != 0)
			{
				CommonFields.TempDivineWeaponEnhanceUnitUnlockConds = new RepeatedField<DivineWeaponEnhanceUnitUnlockCond>();
			}
			else
			{
				UnlockConditions_ = CommonFields.DefaultDivineWeaponEnhanceUnitUnlockConds;
			}
		}
		else
		{
			UnlockConditions_.Add(_1.UnlockConditions_);
		}
		if (_1.SlotType != StarCrystalSlotType.StarCrystalSlotType_None)
		{
			SlotType = _1.SlotType;
		}
		if (_1.Index != 0)
		{
			Index = _1.Index;
		}
		if (_1.SlotRecommend1 != 0)
		{
			SlotRecommend1 = _1.SlotRecommend1;
		}
		if (_1.SlotRecommend2 != 0)
		{
			SlotRecommend2 = _1.SlotRecommend2;
		}
		if (_1.SlotRecommend3 != 0)
		{
			SlotRecommend3 = _1.SlotRecommend3;
		}
		if (_1.SlotRecommend4 != 0)
		{
			SlotRecommend4 = _1.SlotRecommend4;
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
				UnitType_ = (DivineWeaponEnhanceUnitType)_1.ReadEnum();
				break;
			case 34u:
				if (UnlockConditions_ == CommonFields.DefaultDivineWeaponEnhanceUnitUnlockConds)
				{
					UnlockConditions_ = CommonFields.TempDivineWeaponEnhanceUnitUnlockConds;
					UnlockConditions_.AddEntriesFrom(_1, _repeated_UnlockConditions_codec);
					if (UnlockConditions_.Count != 0)
					{
						CommonFields.TempDivineWeaponEnhanceUnitUnlockConds = new RepeatedField<DivineWeaponEnhanceUnitUnlockCond>();
					}
					else
					{
						UnlockConditions_ = CommonFields.DefaultDivineWeaponEnhanceUnitUnlockConds;
					}
				}
				else
				{
					UnlockConditions_.AddEntriesFrom(_1, _repeated_UnlockConditions_codec);
				}
				break;
			case 40u:
				SlotType_ = (StarCrystalSlotType)_1.ReadEnum();
				break;
			case 48u:
				Index = _1.ReadInt32();
				break;
			case 56u:
				SlotRecommend1 = _1.ReadInt32();
				break;
			case 64u:
				SlotRecommend2 = _1.ReadInt32();
				break;
			case 72u:
				SlotRecommend3 = _1.ReadInt32();
				break;
			case 80u:
				SlotRecommend4 = _1.ReadInt32();
				break;
			case 90u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
