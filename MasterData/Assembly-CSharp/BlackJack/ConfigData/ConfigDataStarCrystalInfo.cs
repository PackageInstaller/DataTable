using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataStarCrystalInfo : IMessage<ConfigDataStarCrystalInfo>, IMessage, IEquatable<ConfigDataStarCrystalInfo>, IDeepCloneable<ConfigDataStarCrystalInfo>
{
	private static readonly MessageParser<ConfigDataStarCrystalInfo> _parser = new MessageParser<ConfigDataStarCrystalInfo>(() => new ConfigDataStarCrystalInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SparkleLevelUpGroupIDFieldNumber = 3;

	private int SparkleLevelUpGroupID_;

	public const int LevelFieldNumber = 4;

	private int Level_;

	public const int RarityFieldNumber = 5;

	private Rarity Rarity_;

	public const int PropertiesListFieldNumber = 6;

	private static readonly FieldCodec<CommonPropertyInfo> _repeated_PropertiesList_codec = FieldCodec.ForMessage(50u, CommonPropertyInfo.Parser);

	private RepeatedField<CommonPropertyInfo> PropertiesList_ = CommonFields.DefaultCommonPropertyInfos;

	public const int SparkleRandomLevelUpFieldNumber = 7;

	private static readonly FieldCodec<LevelUpWeight> _repeated_SparkleRandomLevelUp_codec = FieldCodec.ForMessage(58u, LevelUpWeight.Parser);

	private RepeatedField<LevelUpWeight> SparkleRandomLevelUp_ = CommonFields.DefaultLevelUpWeights;

	public const int IconFieldNumber = 8;

	private string Icon_ = "";

	public const int RarityBgFieldNumber = 9;

	private string RarityBg_ = "";

	public const int NameStrKeyFieldNumber = 10;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 11;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataStarCrystalInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataStarCrystalInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int SparkleLevelUpGroupID
	{
		get
		{
			return SparkleLevelUpGroupID_;
		}
		set
		{
			SparkleLevelUpGroupID_ = value;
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
	public RepeatedField<CommonPropertyInfo> PropertiesList => PropertiesList_;

	[DebuggerNonUserCode]
	public RepeatedField<LevelUpWeight> SparkleRandomLevelUp => SparkleRandomLevelUp_;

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
	public string RarityBg
	{
		get
		{
			return RarityBg_;
		}
		set
		{
			RarityBg_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public ConfigDataStarCrystalInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataStarCrystalInfo(ConfigDataStarCrystalInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		SparkleLevelUpGroupID_ = _1.SparkleLevelUpGroupID_;
		Level_ = _1.Level_;
		Rarity_ = _1.Rarity_;
		PropertiesList_ = _1.PropertiesList_.Clone();
		SparkleRandomLevelUp_ = _1.SparkleRandomLevelUp_.Clone();
		Icon_ = _1.Icon_;
		RarityBg_ = _1.RarityBg_;
		NameStrKey_ = _1.NameStrKey_;
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataStarCrystalInfo Clone()
	{
		return new ConfigDataStarCrystalInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataStarCrystalInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataStarCrystalInfo _1)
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
		if (SparkleLevelUpGroupID != _1.SparkleLevelUpGroupID)
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (Rarity != _1.Rarity)
		{
			return false;
		}
		if (!PropertiesList_.Equals(_1.PropertiesList_))
		{
			return false;
		}
		if (!SparkleRandomLevelUp_.Equals(_1.SparkleRandomLevelUp_))
		{
			return false;
		}
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (RarityBg != _1.RarityBg)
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
		if (SparkleLevelUpGroupID != 0)
		{
			num ^= SparkleLevelUpGroupID.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (Rarity != Rarity.Rarity_None)
		{
			num ^= Rarity.GetHashCode();
		}
		num ^= PropertiesList_.GetHashCode();
		num ^= SparkleRandomLevelUp_.GetHashCode();
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (RarityBg.Length != 0)
		{
			num ^= RarityBg.GetHashCode();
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
		if (SparkleLevelUpGroupID != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(SparkleLevelUpGroupID);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Level);
		}
		if (Rarity != Rarity.Rarity_None)
		{
			_1.WriteRawTag(40);
			_1.WriteEnum((int)Rarity);
		}
		PropertiesList_.WriteTo(_1, _repeated_PropertiesList_codec);
		SparkleRandomLevelUp_.WriteTo(_1, _repeated_SparkleRandomLevelUp_codec);
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(Icon);
		}
		if (RarityBg.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(RarityBg);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(90);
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
		if (SparkleLevelUpGroupID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SparkleLevelUpGroupID);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (Rarity != Rarity.Rarity_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Rarity);
		}
		num += PropertiesList_.CalculateSize(_repeated_PropertiesList_codec);
		num += SparkleRandomLevelUp_.CalculateSize(_repeated_SparkleRandomLevelUp_codec);
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (RarityBg.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(RarityBg);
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
	public void MergeFrom(ConfigDataStarCrystalInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.SparkleLevelUpGroupID != 0)
		{
			SparkleLevelUpGroupID = _1.SparkleLevelUpGroupID;
		}
		if (_1.Level != 0)
		{
			Level = _1.Level;
		}
		if (_1.Rarity != Rarity.Rarity_None)
		{
			Rarity = _1.Rarity;
		}
		if (PropertiesList_ == CommonFields.DefaultCommonPropertyInfos)
		{
			PropertiesList_ = CommonFields.TempCommonPropertyInfos;
			PropertiesList_.Add(_1.PropertiesList_);
			if (PropertiesList_.Count != 0)
			{
				CommonFields.TempCommonPropertyInfos = new RepeatedField<CommonPropertyInfo>();
			}
			else
			{
				PropertiesList_ = CommonFields.DefaultCommonPropertyInfos;
			}
		}
		else
		{
			PropertiesList_.Add(_1.PropertiesList_);
		}
		if (SparkleRandomLevelUp_ == CommonFields.DefaultLevelUpWeights)
		{
			SparkleRandomLevelUp_ = CommonFields.TempLevelUpWeights;
			SparkleRandomLevelUp_.Add(_1.SparkleRandomLevelUp_);
			if (SparkleRandomLevelUp_.Count != 0)
			{
				CommonFields.TempLevelUpWeights = new RepeatedField<LevelUpWeight>();
			}
			else
			{
				SparkleRandomLevelUp_ = CommonFields.DefaultLevelUpWeights;
			}
		}
		else
		{
			SparkleRandomLevelUp_.Add(_1.SparkleRandomLevelUp_);
		}
		if (_1.Icon.Length != 0)
		{
			Icon = _1.Icon;
		}
		if (_1.RarityBg.Length != 0)
		{
			RarityBg = _1.RarityBg;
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
				SparkleLevelUpGroupID = _1.ReadInt32();
				break;
			case 32u:
				Level = _1.ReadInt32();
				break;
			case 40u:
				Rarity_ = (Rarity)_1.ReadEnum();
				break;
			case 50u:
				if (PropertiesList_ == CommonFields.DefaultCommonPropertyInfos)
				{
					PropertiesList_ = CommonFields.TempCommonPropertyInfos;
					PropertiesList_.AddEntriesFrom(_1, _repeated_PropertiesList_codec);
					if (PropertiesList_.Count != 0)
					{
						CommonFields.TempCommonPropertyInfos = new RepeatedField<CommonPropertyInfo>();
					}
					else
					{
						PropertiesList_ = CommonFields.DefaultCommonPropertyInfos;
					}
				}
				else
				{
					PropertiesList_.AddEntriesFrom(_1, _repeated_PropertiesList_codec);
				}
				break;
			case 58u:
				if (SparkleRandomLevelUp_ == CommonFields.DefaultLevelUpWeights)
				{
					SparkleRandomLevelUp_ = CommonFields.TempLevelUpWeights;
					SparkleRandomLevelUp_.AddEntriesFrom(_1, _repeated_SparkleRandomLevelUp_codec);
					if (SparkleRandomLevelUp_.Count != 0)
					{
						CommonFields.TempLevelUpWeights = new RepeatedField<LevelUpWeight>();
					}
					else
					{
						SparkleRandomLevelUp_ = CommonFields.DefaultLevelUpWeights;
					}
				}
				else
				{
					SparkleRandomLevelUp_.AddEntriesFrom(_1, _repeated_SparkleRandomLevelUp_codec);
				}
				break;
			case 66u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 74u:
				RarityBg = string.Intern(_1.ReadString());
				break;
			case 82u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 90u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
