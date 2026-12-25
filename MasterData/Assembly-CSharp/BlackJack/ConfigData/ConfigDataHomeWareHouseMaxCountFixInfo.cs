using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataHomeWareHouseMaxCountFixInfo : IMessage<ConfigDataHomeWareHouseMaxCountFixInfo>, IMessage, IEquatable<ConfigDataHomeWareHouseMaxCountFixInfo>, IDeepCloneable<ConfigDataHomeWareHouseMaxCountFixInfo>
{
	private static readonly MessageParser<ConfigDataHomeWareHouseMaxCountFixInfo> _parser = new MessageParser<ConfigDataHomeWareHouseMaxCountFixInfo>(() => new ConfigDataHomeWareHouseMaxCountFixInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ItemCountLimitFixFieldNumber = 3;

	private static readonly FieldCodec<ItemCountLimitFixInfo> _repeated_ItemCountLimitFix_codec = FieldCodec.ForMessage(26u, ItemCountLimitFixInfo.Parser);

	private RepeatedField<ItemCountLimitFixInfo> ItemCountLimitFix_ = CommonFields.DefaultItemCountLimitFixInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataHomeWareHouseMaxCountFixInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataHomeWareHouseMaxCountFixInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<ItemCountLimitFixInfo> ItemCountLimitFix => ItemCountLimitFix_;

	[DebuggerNonUserCode]
	public ConfigDataHomeWareHouseMaxCountFixInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeWareHouseMaxCountFixInfo(ConfigDataHomeWareHouseMaxCountFixInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ItemCountLimitFix_ = p1.ItemCountLimitFix_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeWareHouseMaxCountFixInfo Clone()
	{
		return new ConfigDataHomeWareHouseMaxCountFixInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataHomeWareHouseMaxCountFixInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHomeWareHouseMaxCountFixInfo p1)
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
		if (!ItemCountLimitFix_.Equals(p1.ItemCountLimitFix_))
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
		num ^= ItemCountLimitFix_.GetHashCode();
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
		ItemCountLimitFix_.WriteTo(p1, _repeated_ItemCountLimitFix_codec);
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
		num += ItemCountLimitFix_.CalculateSize(_repeated_ItemCountLimitFix_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataHomeWareHouseMaxCountFixInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (ItemCountLimitFix_ == CommonFields.DefaultItemCountLimitFixInfos)
		{
			ItemCountLimitFix_ = CommonFields.TempItemCountLimitFixInfos;
			ItemCountLimitFix_.Add(p1.ItemCountLimitFix_);
			if (ItemCountLimitFix_.Count != 0)
			{
				CommonFields.TempItemCountLimitFixInfos = new RepeatedField<ItemCountLimitFixInfo>();
			}
			else
			{
				ItemCountLimitFix_ = CommonFields.DefaultItemCountLimitFixInfos;
			}
		}
		else
		{
			ItemCountLimitFix_.Add(p1.ItemCountLimitFix_);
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
				if (ItemCountLimitFix_ == CommonFields.DefaultItemCountLimitFixInfos)
				{
					ItemCountLimitFix_ = CommonFields.TempItemCountLimitFixInfos;
					ItemCountLimitFix_.AddEntriesFrom(p1, _repeated_ItemCountLimitFix_codec);
					if (ItemCountLimitFix_.Count != 0)
					{
						CommonFields.TempItemCountLimitFixInfos = new RepeatedField<ItemCountLimitFixInfo>();
					}
					else
					{
						ItemCountLimitFix_ = CommonFields.DefaultItemCountLimitFixInfos;
					}
				}
				else
				{
					ItemCountLimitFix_.AddEntriesFrom(p1, _repeated_ItemCountLimitFix_codec);
				}
				break;
			}
		}
	}
}
