using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class SupplyExtraCostItem : IMessage<SupplyExtraCostItem>, IMessage, IEquatable<SupplyExtraCostItem>, IDeepCloneable<SupplyExtraCostItem>
{
	private static readonly MessageParser<SupplyExtraCostItem> _parser = new MessageParser<SupplyExtraCostItem>(() => new SupplyExtraCostItem());

	private UnknownFieldSet _unknownFields;

	public const int CountFieldNumber = 1;

	private int Count_;

	public const int CostFieldNumber = 2;

	private int Cost_;

	[DebuggerNonUserCode]
	public static MessageParser<SupplyExtraCostItem> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(211);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public int Cost
	{
		get
		{
			return Cost_;
		}
		set
		{
			Cost_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SupplyExtraCostItem()
	{
	}

	[DebuggerNonUserCode]
	public SupplyExtraCostItem(SupplyExtraCostItem p1)
		: this()
	{
		Count_ = p1.Count_;
		Cost_ = p1.Cost_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SupplyExtraCostItem Clone()
	{
		return new SupplyExtraCostItem(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SupplyExtraCostItem);
	}

	[DebuggerNonUserCode]
	public bool Equals(SupplyExtraCostItem p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Count != p1.Count)
		{
			return false;
		}
		if (Cost != p1.Cost)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Count != 0)
		{
			num ^= Count.GetHashCode();
		}
		if (Cost != 0)
		{
			num ^= Cost.GetHashCode();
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
		if (Count != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Count);
		}
		if (Cost != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Cost);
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
		if (Count != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Count);
		}
		if (Cost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Cost);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SupplyExtraCostItem p1)
	{
		if (p1 != null)
		{
			if (p1.Count != 0)
			{
				Count = p1.Count;
			}
			if (p1.Cost != 0)
			{
				Cost = p1.Cost;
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
				Count = p1.ReadInt32();
				break;
			case 16u:
				Cost = p1.ReadInt32();
				break;
			}
		}
	}
}
