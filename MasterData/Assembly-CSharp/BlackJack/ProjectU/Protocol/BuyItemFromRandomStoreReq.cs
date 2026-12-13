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
	public BuyItemFromRandomStoreReq(BuyItemFromRandomStoreReq _1)
		: this()
	{
		StoreId_ = _1.StoreId_;
		Index_ = _1.Index_;
		SelectedIndex_ = _1.SelectedIndex_;
		Count_ = _1.Count_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BuyItemFromRandomStoreReq Clone()
	{
		return new BuyItemFromRandomStoreReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BuyItemFromRandomStoreReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(BuyItemFromRandomStoreReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (StoreId != _1.StoreId)
		{
			return false;
		}
		if (Index != _1.Index)
		{
			return false;
		}
		if (SelectedIndex != _1.SelectedIndex)
		{
			return false;
		}
		if (Count != _1.Count)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (StoreId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(StoreId);
		}
		if (Index != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Index);
		}
		if (SelectedIndex != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(SelectedIndex);
		}
		if (Count != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Count);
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
	public void MergeFrom(BuyItemFromRandomStoreReq _1)
	{
		if (_1 != null)
		{
			if (_1.StoreId != 0)
			{
				StoreId = _1.StoreId;
			}
			if (_1.Index != 0)
			{
				Index = _1.Index;
			}
			if (_1.SelectedIndex != 0)
			{
				SelectedIndex = _1.SelectedIndex;
			}
			if (_1.Count != 0)
			{
				Count = _1.Count;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
			case 8u:
				StoreId = _1.ReadInt32();
				break;
			case 16u:
				Index = _1.ReadInt32();
				break;
			case 24u:
				SelectedIndex = _1.ReadInt32();
				break;
			case 32u:
				Count = _1.ReadInt32();
				break;
			}
		}
	}
}
