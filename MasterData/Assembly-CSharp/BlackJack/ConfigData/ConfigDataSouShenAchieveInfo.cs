using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSouShenAchieveInfo : IMessage<ConfigDataSouShenAchieveInfo>, IMessage, IEquatable<ConfigDataSouShenAchieveInfo>, IDeepCloneable<ConfigDataSouShenAchieveInfo>
{
	public ConfigDataSouShenAchieveRarityTypeInfo RarityConfCache;

	private static readonly MessageParser<ConfigDataSouShenAchieveInfo> _parser = new MessageParser<ConfigDataSouShenAchieveInfo>(() => new ConfigDataSouShenAchieveInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int AchieveTypeFieldNumber = 3;

	private SouShenAchieveType AchieveType_;

	public const int RarityFieldNumber = 4;

	private SouShenAchieveRarityType Rarity_;

	public const int RelateMissionFieldNumber = 5;

	private int RelateMission_;

	public const int NameStrKeyFieldNumber = 6;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSouShenAchieveInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSouShenAchieveInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public SouShenAchieveType AchieveType
	{
		get
		{
			return AchieveType_;
		}
		set
		{
			AchieveType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SouShenAchieveRarityType Rarity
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
	public int RelateMission
	{
		get
		{
			return RelateMission_;
		}
		set
		{
			RelateMission_ = value;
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
	public ConfigDataSouShenAchieveInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenAchieveInfo(ConfigDataSouShenAchieveInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		AchieveType_ = p1.AchieveType_;
		Rarity_ = p1.Rarity_;
		RelateMission_ = p1.RelateMission_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenAchieveInfo Clone()
	{
		return new ConfigDataSouShenAchieveInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSouShenAchieveInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSouShenAchieveInfo p1)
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
		if (AchieveType != p1.AchieveType)
		{
			return false;
		}
		if (Rarity != p1.Rarity)
		{
			return false;
		}
		if (RelateMission != p1.RelateMission)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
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
		if (AchieveType != SouShenAchieveType.SouShenAchieveType_None)
		{
			num ^= AchieveType.GetHashCode();
		}
		if (Rarity != SouShenAchieveRarityType.SouShenAchieveRarityType_Tier1)
		{
			num ^= Rarity.GetHashCode();
		}
		if (RelateMission != 0)
		{
			num ^= RelateMission.GetHashCode();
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (AchieveType != SouShenAchieveType.SouShenAchieveType_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)AchieveType);
		}
		if (Rarity != SouShenAchieveRarityType.SouShenAchieveRarityType_Tier1)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)Rarity);
		}
		if (RelateMission != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(RelateMission);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(NameStrKey);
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
		if (AchieveType != SouShenAchieveType.SouShenAchieveType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)AchieveType);
		}
		if (Rarity != SouShenAchieveRarityType.SouShenAchieveRarityType_Tier1)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Rarity);
		}
		if (RelateMission != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RelateMission);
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
	public void MergeFrom(ConfigDataSouShenAchieveInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.AchieveType != SouShenAchieveType.SouShenAchieveType_None)
			{
				AchieveType = p1.AchieveType;
			}
			if (p1.Rarity != SouShenAchieveRarityType.SouShenAchieveRarityType_Tier1)
			{
				Rarity = p1.Rarity;
			}
			if (p1.RelateMission != 0)
			{
				RelateMission = p1.RelateMission;
			}
			if (p1.NameStrKey.Length != 0)
			{
				NameStrKey = p1.NameStrKey;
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
				AchieveType_ = (SouShenAchieveType)p1.ReadEnum();
				break;
			case 32u:
				Rarity_ = (SouShenAchieveRarityType)p1.ReadEnum();
				break;
			case 40u:
				RelateMission = p1.ReadInt32();
				break;
			case 50u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
