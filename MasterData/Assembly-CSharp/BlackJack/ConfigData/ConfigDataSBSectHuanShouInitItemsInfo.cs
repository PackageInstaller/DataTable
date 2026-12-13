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
	public ConfigDataSBSectHuanShouInitItemsInfo(ConfigDataSBSectHuanShouInitItemsInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ItemList_ = _1.ItemList_.Clone();
		IsSeasonal_ = _1.IsSeasonal_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouInitItemsInfo Clone()
	{
		return new ConfigDataSBSectHuanShouInitItemsInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSBSectHuanShouInitItemsInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSBSectHuanShouInitItemsInfo _1)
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
		if (!ItemList_.Equals(_1.ItemList_))
		{
			return false;
		}
		if (IsSeasonal != _1.IsSeasonal)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		ItemList_.WriteTo(_1, _repeated_ItemList_codec);
		if (IsSeasonal)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(IsSeasonal);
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
	public void MergeFrom(ConfigDataSBSectHuanShouInitItemsInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (ItemList_ == CommonFields.DefaultItemInfos)
		{
			ItemList_ = CommonFields.TempItemInfos;
			ItemList_.Add(_1.ItemList_);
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
			ItemList_.Add(_1.ItemList_);
		}
		if (_1.IsSeasonal)
		{
			IsSeasonal = _1.IsSeasonal;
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
			case 26u:
				if (ItemList_ == CommonFields.DefaultItemInfos)
				{
					ItemList_ = CommonFields.TempItemInfos;
					ItemList_.AddEntriesFrom(_1, _repeated_ItemList_codec);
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
					ItemList_.AddEntriesFrom(_1, _repeated_ItemList_codec);
				}
				break;
			case 32u:
				IsSeasonal = _1.ReadBool();
				break;
			}
		}
	}
}
