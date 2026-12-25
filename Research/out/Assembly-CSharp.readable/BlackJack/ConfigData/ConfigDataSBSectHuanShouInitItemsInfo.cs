using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSBSectHuanShouInitItemsInfo : IMessage<ConfigDataSBSectHuanShouInitItemsInfo>, IMessage, IEquatable<ConfigDataSBSectHuanShouInitItemsInfo>, IDeepCloneable<ConfigDataSBSectHuanShouInitItemsInfo>
{
	private static readonly MessageParser<ConfigDataSBSectHuanShouInitItemsInfo> _parser = new MessageParser<ConfigDataSBSectHuanShouInitItemsInfo>(() => new ConfigDataSBSectHuanShouInitItemsInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ItemListFieldNumber = 3;

	private static readonly FieldCodec<ItemInfo> _repeated_ItemList_codec = FieldCodec.ForMessage(26u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> ItemList_ = CommonFields.DefaultItemInfos;

	public const int IsSeasonalFieldNumber = 4;

	private bool IsSeasonal_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSBSectHuanShouInitItemsInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSBSectHuanShouInitItemsInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<ItemInfo> ItemList => ItemList_;

	[DebuggerNonUserCode]
	public bool IsSeasonal
	{
		get
		{
			return IsSeasonal_;
		}
		set
		{
			IsSeasonal_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouInitItemsInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouInitItemsInfo(ConfigDataSBSectHuanShouInitItemsInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ItemList_ = p1.ItemList_.Clone();
		IsSeasonal_ = p1.IsSeasonal_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouInitItemsInfo Clone()
	{
		return new ConfigDataSBSectHuanShouInitItemsInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSBSectHuanShouInitItemsInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSBSectHuanShouInitItemsInfo p1)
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
		if (!ItemList_.Equals(p1.ItemList_))
		{
			return false;
		}
		if (IsSeasonal != p1.IsSeasonal)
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
		num ^= ItemList_.GetHashCode();
		if (IsSeasonal)
		{
			num ^= IsSeasonal.GetHashCode();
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
		ItemList_.WriteTo(p1, _repeated_ItemList_codec);
		if (IsSeasonal)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(IsSeasonal);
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
		num += ItemList_.CalculateSize(_repeated_ItemList_codec);
		if (IsSeasonal)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSBSectHuanShouInitItemsInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (ItemList_ == CommonFields.DefaultItemInfos)
		{
			ItemList_ = CommonFields.TempItemInfos;
			ItemList_.Add(p1.ItemList_);
			if (ItemList_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				ItemList_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			ItemList_.Add(p1.ItemList_);
		}
		if (p1.IsSeasonal)
		{
			IsSeasonal = p1.IsSeasonal;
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
				if (ItemList_ == CommonFields.DefaultItemInfos)
				{
					ItemList_ = CommonFields.TempItemInfos;
					ItemList_.AddEntriesFrom(p1, _repeated_ItemList_codec);
					if (ItemList_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						ItemList_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					ItemList_.AddEntriesFrom(p1, _repeated_ItemList_codec);
				}
				break;
			case 32u:
				IsSeasonal = p1.ReadBool();
				break;
			}
		}
	}
}
