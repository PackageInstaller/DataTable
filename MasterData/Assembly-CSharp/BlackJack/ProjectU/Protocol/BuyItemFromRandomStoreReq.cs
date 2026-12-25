using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BuyItemFromRandomStoreReq : IMessage<BuyItemFromRandomStoreReq>, IMessage, IEquatable<BuyItemFromRandomStoreReq>, IDeepCloneable<BuyItemFromRandomStoreReq>
{
	private static readonly MessageParser<BuyItemFromRandomStoreReq> _parser = new MessageParser<BuyItemFromRandomStoreReq>(() => new BuyItemFromRandomStoreReq());

	private UnknownFieldSet _unknownFields;

	public const int StoreIdFieldNumber = 1;

	private int StoreId_;

	public const int IndexFieldNumber = 2;

	private int Index_;

	public const int SelectedIndexFieldNumber = 3;

	private int SelectedIndex_;

	public const int CountFieldNumber = 4;

	private int Count_;

	[DebuggerNonUserCode]
	public static MessageParser<BuyItemFromRandomStoreReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => RandomStoreReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int StoreId
	{
		get
		{
			return StoreId_;
		}
		set
		{
			StoreId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Index
	{
		get
		{
			return Index_;
		}
		set
		{
			Index_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SelectedIndex
	{
		get
		{
			return SelectedIndex_;
		}
		set
		{
			SelectedIndex_ = value;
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
	public BuyItemFromRandomStoreReq()
	{
	}

	[DebuggerNonUserCode]
	public BuyItemFromRandomStoreReq(BuyItemFromRandomStoreReq p1)
		: this()
	{
		StoreId_ = p1.StoreId_;
		Index_ = p1.Index_;
		SelectedIndex_ = p1.SelectedIndex_;
		Count_ = p1.Count_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BuyItemFromRandomStoreReq Clone()
	{
		return new BuyItemFromRandomStoreReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BuyItemFromRandomStoreReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(BuyItemFromRandomStoreReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (StoreId != p1.StoreId)
		{
			return false;
		}
		if (Index != p1.Index)
		{
			return false;
		}
		if (SelectedIndex != p1.SelectedIndex)
		{
			return false;
		}
		if (Count != p1.Count)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (StoreId != 0)
		{
			num ^= StoreId.GetHashCode();
		}
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
		}
		if (SelectedIndex != 0)
		{
			num ^= SelectedIndex.GetHashCode();
		}
		if (Count != 0)
		{
			num ^= Count.GetHashCode();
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
		if (StoreId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(StoreId);
		}
		if (Index != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Index);
		}
		if (SelectedIndex != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(SelectedIndex);
		}
		if (Count != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Count);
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
		if (StoreId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StoreId);
		}
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		if (SelectedIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SelectedIndex);
		}
		if (Count != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Count);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BuyItemFromRandomStoreReq p1)
	{
		if (p1 != null)
		{
			if (p1.StoreId != 0)
			{
				StoreId = p1.StoreId;
			}
			if (p1.Index != 0)
			{
				Index = p1.Index;
			}
			if (p1.SelectedIndex != 0)
			{
				SelectedIndex = p1.SelectedIndex;
			}
			if (p1.Count != 0)
			{
				Count = p1.Count;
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
				StoreId = p1.ReadInt32();
				break;
			case 16u:
				Index = p1.ReadInt32();
				break;
			case 24u:
				SelectedIndex = p1.ReadInt32();
				break;
			case 32u:
				Count = p1.ReadInt32();
				break;
			}
		}
	}
}
