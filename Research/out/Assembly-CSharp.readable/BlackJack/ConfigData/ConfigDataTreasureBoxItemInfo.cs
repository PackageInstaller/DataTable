using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTreasureBoxItemInfo : IMessage<ConfigDataTreasureBoxItemInfo>, IMessage, IEquatable<ConfigDataTreasureBoxItemInfo>, IDeepCloneable<ConfigDataTreasureBoxItemInfo>
{
	private static readonly MessageParser<ConfigDataTreasureBoxItemInfo> _parser = new MessageParser<ConfigDataTreasureBoxItemInfo>(() => new ConfigDataTreasureBoxItemInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SelectCountFieldNumber = 3;

	private int SelectCount_;

	public const int ItemsFieldNumber = 4;

	private static readonly FieldCodec<ItemInfo> _repeated_Items_codec = FieldCodec.ForMessage(34u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> Items_ = CommonFields.DefaultItemInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTreasureBoxItemInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTreasureBoxItemInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int SelectCount
	{
		get
		{
			return SelectCount_;
		}
		set
		{
			SelectCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> Items => Items_;

	[DebuggerNonUserCode]
	public ConfigDataTreasureBoxItemInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTreasureBoxItemInfo(ConfigDataTreasureBoxItemInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		SelectCount_ = p1.SelectCount_;
		Items_ = p1.Items_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTreasureBoxItemInfo Clone()
	{
		return new ConfigDataTreasureBoxItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataTreasureBoxItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTreasureBoxItemInfo p1)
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
		if (SelectCount != p1.SelectCount)
		{
			return false;
		}
		if (!Items_.Equals(p1.Items_))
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
		if (SelectCount != 0)
		{
			num ^= SelectCount.GetHashCode();
		}
		num ^= Items_.GetHashCode();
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
		if (SelectCount != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(SelectCount);
		}
		Items_.WriteTo(p1, _repeated_Items_codec);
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
		if (SelectCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SelectCount);
		}
		num += Items_.CalculateSize(_repeated_Items_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTreasureBoxItemInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.SelectCount != 0)
		{
			SelectCount = p1.SelectCount;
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
				SelectCount = p1.ReadInt32();
				break;
			case 34u:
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
			}
		}
	}
}
