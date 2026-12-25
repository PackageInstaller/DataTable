using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataMountainShopEventInfo : IMessage<ConfigDataMountainShopEventInfo>, IMessage, IEquatable<ConfigDataMountainShopEventInfo>, IDeepCloneable<ConfigDataMountainShopEventInfo>
{
	private static readonly MessageParser<ConfigDataMountainShopEventInfo> _parser = new MessageParser<ConfigDataMountainShopEventInfo>(() => new ConfigDataMountainShopEventInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SellQuantityFieldNumber = 3;

	private int SellQuantity_;

	public const int ItemsFieldNumber = 4;

	private static readonly FieldCodec<ItemInfoWithWeight> _repeated_Items_codec = FieldCodec.ForMessage(34u, ItemInfoWithWeight.Parser);

	private RepeatedField<ItemInfoWithWeight> Items_ = CommonFields.DefaultItemInfoWithWeights;

	public const int WeightFieldNumber = 5;

	private int Weight_;

	public const int GroupFieldNumber = 6;

	private int Group_;

	public const int ModelIdFieldNumber = 7;

	private int ModelId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataMountainShopEventInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataMountainShopEventInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int SellQuantity
	{
		get
		{
			return SellQuantity_;
		}
		set
		{
			SellQuantity_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfoWithWeight> Items => Items_;

	[DebuggerNonUserCode]
	public int Weight
	{
		get
		{
			return Weight_;
		}
		set
		{
			Weight_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Group
	{
		get
		{
			return Group_;
		}
		set
		{
			Group_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ModelId
	{
		get
		{
			return ModelId_;
		}
		set
		{
			ModelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataMountainShopEventInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMountainShopEventInfo(ConfigDataMountainShopEventInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		SellQuantity_ = p1.SellQuantity_;
		Items_ = p1.Items_.Clone();
		Weight_ = p1.Weight_;
		Group_ = p1.Group_;
		ModelId_ = p1.ModelId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMountainShopEventInfo Clone()
	{
		return new ConfigDataMountainShopEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataMountainShopEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMountainShopEventInfo p1)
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
		if (SellQuantity != p1.SellQuantity)
		{
			return false;
		}
		if (!Items_.Equals(p1.Items_))
		{
			return false;
		}
		if (Weight != p1.Weight)
		{
			return false;
		}
		if (Group != p1.Group)
		{
			return false;
		}
		if (ModelId != p1.ModelId)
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
		if (SellQuantity != 0)
		{
			num ^= SellQuantity.GetHashCode();
		}
		num ^= Items_.GetHashCode();
		if (Weight != 0)
		{
			num ^= Weight.GetHashCode();
		}
		if (Group != 0)
		{
			num ^= Group.GetHashCode();
		}
		if (ModelId != 0)
		{
			num ^= ModelId.GetHashCode();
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
		if (SellQuantity != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(SellQuantity);
		}
		Items_.WriteTo(p1, _repeated_Items_codec);
		if (Weight != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Weight);
		}
		if (Group != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(Group);
		}
		if (ModelId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(ModelId);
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
		if (SellQuantity != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SellQuantity);
		}
		num += Items_.CalculateSize(_repeated_Items_codec);
		if (Weight != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Weight);
		}
		if (Group != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Group);
		}
		if (ModelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ModelId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataMountainShopEventInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.SellQuantity != 0)
		{
			SellQuantity = p1.SellQuantity;
		}
		if (Items_ == CommonFields.DefaultItemInfoWithWeights)
		{
			Items_ = CommonFields.TempItemInfoWithWeights;
			Items_.Add(p1.Items_);
			if (Items_.Count != 0)
			{
				CommonFields.TempItemInfoWithWeights = new RepeatedField<ItemInfoWithWeight>();
			}
			else
			{
				Items_ = CommonFields.DefaultItemInfoWithWeights;
			}
		}
		else
		{
			Items_.Add(p1.Items_);
		}
		if (p1.Weight != 0)
		{
			Weight = p1.Weight;
		}
		if (p1.Group != 0)
		{
			Group = p1.Group;
		}
		if (p1.ModelId != 0)
		{
			ModelId = p1.ModelId;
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
				SellQuantity = p1.ReadInt32();
				break;
			case 34u:
				if (Items_ == CommonFields.DefaultItemInfoWithWeights)
				{
					Items_ = CommonFields.TempItemInfoWithWeights;
					Items_.AddEntriesFrom(p1, _repeated_Items_codec);
					if (Items_.Count != 0)
					{
						CommonFields.TempItemInfoWithWeights = new RepeatedField<ItemInfoWithWeight>();
					}
					else
					{
						Items_ = CommonFields.DefaultItemInfoWithWeights;
					}
				}
				else
				{
					Items_.AddEntriesFrom(p1, _repeated_Items_codec);
				}
				break;
			case 40u:
				Weight = p1.ReadInt32();
				break;
			case 48u:
				Group = p1.ReadInt32();
				break;
			case 56u:
				ModelId = p1.ReadInt32();
				break;
			}
		}
	}
}
