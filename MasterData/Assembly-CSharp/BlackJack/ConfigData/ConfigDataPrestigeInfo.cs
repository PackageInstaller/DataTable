using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataPrestigeInfo : IMessage<ConfigDataPrestigeInfo>, IMessage, IEquatable<ConfigDataPrestigeInfo>, IDeepCloneable<ConfigDataPrestigeInfo>
{
	private static readonly MessageParser<ConfigDataPrestigeInfo> _parser = new MessageParser<ConfigDataPrestigeInfo>(() => new ConfigDataPrestigeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int DistrictFieldNumber = 3;

	private DistrictType District_;

	public const int LevelFieldNumber = 4;

	private PrestigeLevel Level_;

	public const int PrestigeShopItemListIdFieldNumber = 5;

	private static readonly FieldCodec<ItemInfo> _repeated_PrestigeShopItemListId_codec = FieldCodec.ForMessage(42u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> PrestigeShopItemListId_ = CommonFields.DefaultItemInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataPrestigeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataPrestigeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public DistrictType District
	{
		get
		{
			return District_;
		}
		set
		{
			District_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PrestigeLevel Level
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
	public RepeatedField<ItemInfo> PrestigeShopItemListId => PrestigeShopItemListId_;

	[DebuggerNonUserCode]
	public ConfigDataPrestigeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataPrestigeInfo(ConfigDataPrestigeInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		District_ = p1.District_;
		Level_ = p1.Level_;
		PrestigeShopItemListId_ = p1.PrestigeShopItemListId_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPrestigeInfo Clone()
	{
		return new ConfigDataPrestigeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataPrestigeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPrestigeInfo p1)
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
		if (District != p1.District)
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (!PrestigeShopItemListId_.Equals(p1.PrestigeShopItemListId_))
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
		if (District != DistrictType.DistrictType_None)
		{
			num ^= District.GetHashCode();
		}
		if (Level != PrestigeLevel.PrestigeLevel_None)
		{
			num ^= Level.GetHashCode();
		}
		num ^= PrestigeShopItemListId_.GetHashCode();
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
		if (District != DistrictType.DistrictType_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)District);
		}
		if (Level != PrestigeLevel.PrestigeLevel_None)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)Level);
		}
		PrestigeShopItemListId_.WriteTo(p1, _repeated_PrestigeShopItemListId_codec);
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
		if (District != DistrictType.DistrictType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)District);
		}
		if (Level != PrestigeLevel.PrestigeLevel_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Level);
		}
		num += PrestigeShopItemListId_.CalculateSize(_repeated_PrestigeShopItemListId_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataPrestigeInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.District != DistrictType.DistrictType_None)
		{
			District = p1.District;
		}
		if (p1.Level != PrestigeLevel.PrestigeLevel_None)
		{
			Level = p1.Level;
		}
		if (PrestigeShopItemListId_ == CommonFields.DefaultItemInfos)
		{
			PrestigeShopItemListId_ = CommonFields.TempItemInfos;
			PrestigeShopItemListId_.Add(p1.PrestigeShopItemListId_);
			if (PrestigeShopItemListId_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				PrestigeShopItemListId_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			PrestigeShopItemListId_.Add(p1.PrestigeShopItemListId_);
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
				District_ = (DistrictType)p1.ReadEnum();
				break;
			case 32u:
				Level_ = (PrestigeLevel)p1.ReadEnum();
				break;
			case 42u:
				if (PrestigeShopItemListId_ == CommonFields.DefaultItemInfos)
				{
					PrestigeShopItemListId_ = CommonFields.TempItemInfos;
					PrestigeShopItemListId_.AddEntriesFrom(p1, _repeated_PrestigeShopItemListId_codec);
					if (PrestigeShopItemListId_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						PrestigeShopItemListId_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					PrestigeShopItemListId_.AddEntriesFrom(p1, _repeated_PrestigeShopItemListId_codec);
				}
				break;
			}
		}
	}
}
