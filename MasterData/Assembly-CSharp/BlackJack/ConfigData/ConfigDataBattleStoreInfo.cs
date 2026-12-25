using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBattleStoreInfo : IMessage<ConfigDataBattleStoreInfo>, IMessage, IEquatable<ConfigDataBattleStoreInfo>, IDeepCloneable<ConfigDataBattleStoreInfo>
{
	private static readonly MessageParser<ConfigDataBattleStoreInfo> _parser = new MessageParser<ConfigDataBattleStoreInfo>(() => new ConfigDataBattleStoreInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ItemListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_ItemList_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> ItemList_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBattleStoreInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBattleStoreInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> ItemList => ItemList_;

	[DebuggerNonUserCode]
	public ConfigDataBattleStoreInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleStoreInfo(ConfigDataBattleStoreInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ItemList_ = p1.ItemList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleStoreInfo Clone()
	{
		return new ConfigDataBattleStoreInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBattleStoreInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleStoreInfo p1)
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBattleStoreInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (ItemList_ == CommonFields.DefaultInts)
		{
			ItemList_ = CommonFields.TempInts;
			ItemList_.Add(p1.ItemList_);
			if (ItemList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ItemList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ItemList_.Add(p1.ItemList_);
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
			case 26u:
				if (ItemList_ == CommonFields.DefaultInts)
				{
					ItemList_ = CommonFields.TempInts;
					ItemList_.AddEntriesFrom(p1, _repeated_ItemList_codec);
					if (ItemList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ItemList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ItemList_.AddEntriesFrom(p1, _repeated_ItemList_codec);
				}
				break;
			}
		}
	}
}
