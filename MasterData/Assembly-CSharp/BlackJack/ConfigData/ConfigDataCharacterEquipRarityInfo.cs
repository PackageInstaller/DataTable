using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCharacterEquipRarityInfo : IMessage<ConfigDataCharacterEquipRarityInfo>, IMessage, IEquatable<ConfigDataCharacterEquipRarityInfo>, IDeepCloneable<ConfigDataCharacterEquipRarityInfo>
{
	public Dictionary<int, ConfigDataCharacterEquipEnhanceInfo> Section2EnhanceInfo = new Dictionary<int, ConfigDataCharacterEquipEnhanceInfo>();

	private static readonly MessageParser<ConfigDataCharacterEquipRarityInfo> _parser = new MessageParser<ConfigDataCharacterEquipRarityInfo>(() => new ConfigDataCharacterEquipRarityInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int EquipTypeFieldNumber = 3;

	private CharacterEquipType EquipType_;

	public const int RarityFieldNumber = 4;

	private Rarity Rarity_;

	public const int MaxSectionFieldNumber = 5;

	private int MaxSection_;

	public const int IconFieldNumber = 6;

	private string Icon_ = "";

	public const int NameStrKeyFieldNumber = 7;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 8;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCharacterEquipRarityInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCharacterEquipRarityInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public CharacterEquipType EquipType
	{
		get
		{
			return EquipType_;
		}
		set
		{
			EquipType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public Rarity Rarity
	{
		get
		{
			return Rarity_;
		}
		set
		{
			Rarity_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaxSection
	{
		get
		{
			return MaxSection_;
		}
		set
		{
			MaxSection_ = value;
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

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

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

	public string Desc => ConfigDataUtils._0024kGb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataCharacterEquipRarityInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterEquipRarityInfo(ConfigDataCharacterEquipRarityInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		EquipType_ = _1.EquipType_;
		Rarity_ = _1.Rarity_;
		MaxSection_ = _1.MaxSection_;
		Icon_ = _1.Icon_;
		NameStrKey_ = _1.NameStrKey_;
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterEquipRarityInfo Clone()
	{
		return new ConfigDataCharacterEquipRarityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCharacterEquipRarityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharacterEquipRarityInfo _1)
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
		if (EquipType != _1.EquipType)
		{
			return false;
		}
		if (Rarity != _1.Rarity)
		{
			return false;
		}
		if (MaxSection != _1.MaxSection)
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
		if (DescStrKey != _1.DescStrKey)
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
		if (EquipType != CharacterEquipType.CharacterEquipType_Cuirass)
		{
			num ^= EquipType.GetHashCode();
		}
		if (Rarity != Rarity.Rarity_None)
		{
			num ^= Rarity.GetHashCode();
		}
		if (MaxSection != 0)
		{
			num ^= MaxSection.GetHashCode();
		}
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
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
		if (EquipType != CharacterEquipType.CharacterEquipType_Cuirass)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)EquipType);
		}
		if (Rarity != Rarity.Rarity_None)
		{
			_1.WriteRawTag(32);
			_1.WriteEnum((int)Rarity);
		}
		if (MaxSection != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(MaxSection);
		}
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(Icon);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(DescStrKey);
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
		if (EquipType != CharacterEquipType.CharacterEquipType_Cuirass)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)EquipType);
		}
		if (Rarity != Rarity.Rarity_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Rarity);
		}
		if (MaxSection != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxSection);
		}
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCharacterEquipRarityInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.EquipType != CharacterEquipType.CharacterEquipType_Cuirass)
			{
				EquipType = _1.EquipType;
			}
			if (_1.Rarity != Rarity.Rarity_None)
			{
				Rarity = _1.Rarity;
			}
			if (_1.MaxSection != 0)
			{
				MaxSection = _1.MaxSection;
			}
			if (_1.Icon.Length != 0)
			{
				Icon = _1.Icon;
			}
			if (_1.NameStrKey.Length != 0)
			{
				NameStrKey = _1.NameStrKey;
			}
			if (_1.DescStrKey.Length != 0)
			{
				DescStrKey = _1.DescStrKey;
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
				EquipType_ = (CharacterEquipType)_1.ReadEnum();
				break;
			case 32u:
				Rarity_ = (Rarity)_1.ReadEnum();
				break;
			case 40u:
				MaxSection = _1.ReadInt32();
				break;
			case 50u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 58u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 66u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
