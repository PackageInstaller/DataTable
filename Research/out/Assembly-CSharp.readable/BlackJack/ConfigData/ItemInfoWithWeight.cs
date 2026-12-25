using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ItemInfoWithWeight : IMessage<ItemInfoWithWeight>, IMessage, IEquatable<ItemInfoWithWeight>, IDeepCloneable<ItemInfoWithWeight>
{
	private static readonly MessageParser<ItemInfoWithWeight> _parser = new MessageParser<ItemInfoWithWeight>(() => new ItemInfoWithWeight());

	private UnknownFieldSet _unknownFields;

	public const int TypeFieldNumber = 1;

	private ItemType Type_;

	public const int IdFieldNumber = 2;

	private int Id_;

	public const int CountFieldNumber = 3;

	private int Count_;

	public const int WeightFieldNumber = 4;

	private int Weight_;

	[DebuggerNonUserCode]
	public static MessageParser<ItemInfoWithWeight> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(128);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ItemType Type
	{
		get
		{
			return Type_;
		}
		set
		{
			Type_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Count
	{
		get
		{
			return Count_;
		}
		set
		{
			Count_ = value;
		}
	}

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
	public ItemInfoWithWeight()
	{
	}

	[DebuggerNonUserCode]
	public ItemInfoWithWeight(ItemInfoWithWeight p1)
		: this()
	{
		Type_ = p1.Type_;
		Id_ = p1.Id_;
		Count_ = p1.Count_;
		Weight_ = p1.Weight_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ItemInfoWithWeight Clone()
	{
		return new ItemInfoWithWeight(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ItemInfoWithWeight);
	}

	[DebuggerNonUserCode]
	public bool Equals(ItemInfoWithWeight p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Type != p1.Type)
		{
			return false;
		}
		if (Id != p1.Id)
		{
			return false;
		}
		if (Count != p1.Count)
		{
			return false;
		}
		if (Weight != p1.Weight)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Type != ItemType.ItemType_Unknow)
		{
			num ^= Type.GetHashCode();
		}
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (Count != 0)
		{
			num ^= Count.GetHashCode();
		}
		if (Weight != 0)
		{
			num ^= Weight.GetHashCode();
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
		if (Type != ItemType.ItemType_Unknow)
		{
			p1.WriteRawTag(8);
			p1.WriteEnum((int)Type);
		}
		if (Id != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Id);
		}
		if (Count != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Count);
		}
		if (Weight != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Weight);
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
		if (Type != ItemType.ItemType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (Count != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Count);
		}
		if (Weight != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Weight);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ItemInfoWithWeight p1)
	{
		if (p1 != null)
		{
			if (p1.Type != ItemType.ItemType_Unknow)
			{
				Type = p1.Type;
			}
			if (p1.Id != 0)
			{
				Id = p1.Id;
			}
			if (p1.Count != 0)
			{
				Count = p1.Count;
			}
			if (p1.Weight != 0)
			{
				Weight = p1.Weight;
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
			case 8u:
				Type_ = (ItemType)p1.ReadEnum();
				break;
			case 16u:
				Id = p1.ReadInt32();
				break;
			case 24u:
				Count = p1.ReadInt32();
				break;
			case 32u:
				Weight = p1.ReadInt32();
				break;
			}
		}
	}
}
