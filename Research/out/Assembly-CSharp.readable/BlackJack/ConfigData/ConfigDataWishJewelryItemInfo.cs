using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataWishJewelryItemInfo : IMessage<ConfigDataWishJewelryItemInfo>, IMessage, IEquatable<ConfigDataWishJewelryItemInfo>, IDeepCloneable<ConfigDataWishJewelryItemInfo>
{
	private static readonly MessageParser<ConfigDataWishJewelryItemInfo> _parser = new MessageParser<ConfigDataWishJewelryItemInfo>(() => new ConfigDataWishJewelryItemInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ItemsFieldNumber = 3;

	private static readonly FieldCodec<ItemInfo> _repeated_Items_codec = FieldCodec.ForMessage(26u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> Items_ = CommonFields.DefaultItemInfos;

	public const int SortFieldNumber = 4;

	private int Sort_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataWishJewelryItemInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataWishJewelryItemInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<ItemInfo> Items => Items_;

	[DebuggerNonUserCode]
	public int Sort
	{
		get
		{
			return Sort_;
		}
		set
		{
			Sort_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataWishJewelryItemInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataWishJewelryItemInfo(ConfigDataWishJewelryItemInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Items_ = p1.Items_.Clone();
		Sort_ = p1.Sort_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataWishJewelryItemInfo Clone()
	{
		return new ConfigDataWishJewelryItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataWishJewelryItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataWishJewelryItemInfo p1)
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
		if (!Items_.Equals(p1.Items_))
		{
			return false;
		}
		if (Sort != p1.Sort)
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
		num ^= Items_.GetHashCode();
		if (Sort != 0)
		{
			num ^= Sort.GetHashCode();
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
		Items_.WriteTo(p1, _repeated_Items_codec);
		if (Sort != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Sort);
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
		num += Items_.CalculateSize(_repeated_Items_codec);
		if (Sort != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Sort);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataWishJewelryItemInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (Items_ == CommonFields.DefaultItemInfos)
		{
			Items_ = CommonFields.TempItemInfos;
			Items_.Add(p1.Items_);
			if (Items_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				Items_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			Items_.Add(p1.Items_);
		}
		if (p1.Sort != 0)
		{
			Sort = p1.Sort;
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
			case 26u:
				if (Items_ == CommonFields.DefaultItemInfos)
				{
					Items_ = CommonFields.TempItemInfos;
					Items_.AddEntriesFrom(p1, _repeated_Items_codec);
					if (Items_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						Items_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					Items_.AddEntriesFrom(p1, _repeated_Items_codec);
				}
				break;
			case 32u:
				Sort = p1.ReadInt32();
				break;
			}
		}
	}
}
