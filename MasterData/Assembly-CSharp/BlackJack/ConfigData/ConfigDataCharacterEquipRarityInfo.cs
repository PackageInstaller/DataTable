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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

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
	public ConfigDataCharacterEquipRarityInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterEquipRarityInfo(ConfigDataCharacterEquipRarityInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		EquipType_ = p1.EquipType_;
		Rarity_ = p1.Rarity_;
		MaxSection_ = p1.MaxSection_;
		Icon_ = p1.Icon_;
		NameStrKey_ = p1.NameStrKey_;
		DescStrKey_ = p1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterEquipRarityInfo Clone()
	{
		return new ConfigDataCharacterEquipRarityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCharacterEquipRarityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharacterEquipRarityInfo p1)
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
		if (EquipType != p1.EquipType)
		{
			return false;
		}
		if (Rarity != p1.Rarity)
		{
			return false;
		}
		if (MaxSection != p1.MaxSection)
		{
			return false;
		}
		if (Icon != p1.Icon)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (DescStrKey != p1.DescStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (EquipType != CharacterEquipType.CharacterEquipType_Cuirass)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)EquipType);
		}
		if (Rarity != Rarity.Rarity_None)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)Rarity);
		}
		if (MaxSection != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(MaxSection);
		}
		if (Icon.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(Icon);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(DescStrKey);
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
	public void MergeFrom(ConfigDataCharacterEquipRarityInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.EquipType != CharacterEquipType.CharacterEquipType_Cuirass)
			{
				EquipType = p1.EquipType;
			}
			if (p1.Rarity != Rarity.Rarity_None)
			{
				Rarity = p1.Rarity;
			}
			if (p1.MaxSection != 0)
			{
				MaxSection = p1.MaxSection;
			}
			if (p1.Icon.Length != 0)
			{
				Icon = p1.Icon;
			}
			if (p1.NameStrKey.Length != 0)
			{
				NameStrKey = p1.NameStrKey;
			}
			if (p1.DescStrKey.Length != 0)
			{
				DescStrKey = p1.DescStrKey;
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
				EquipType_ = (CharacterEquipType)p1.ReadEnum();
				break;
			case 32u:
				Rarity_ = (Rarity)p1.ReadEnum();
				break;
			case 40u:
				MaxSection = p1.ReadInt32();
				break;
			case 50u:
				Icon = string.Intern(p1.ReadString());
				break;
			case 58u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 66u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
