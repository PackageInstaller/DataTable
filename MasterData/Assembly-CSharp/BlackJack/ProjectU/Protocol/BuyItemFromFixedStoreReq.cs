using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BuyItemFromFixedStoreReq : IMessage<BuyItemFromFixedStoreReq>, IMessage, IEquatable<BuyItemFromFixedStoreReq>, IDeepCloneable<BuyItemFromFixedStoreReq>
{
	private static readonly MessageParser<BuyItemFromFixedStoreReq> _parser = new MessageParser<BuyItemFromFixedStoreReq>(() => new BuyItemFromFixedStoreReq());

	private UnknownFieldSet _unknownFields;

	public const int StoreIdFieldNumber = 1;

	private int StoreId_;

	public const int FixedStoreItemIdFieldNumber = 2;

	private int FixedStoreItemId_;

	public const int SelectedIndexFieldNumber = 3;

	private int SelectedIndex_;

	public const int CountFieldNumber = 4;

	private int Count_;

	[DebuggerNonUserCode]
	public static MessageParser<BuyItemFromFixedStoreReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FixedStoreReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int FixedStoreItemId
	{
		get
		{
			return FixedStoreItemId_;
		}
		set
		{
			FixedStoreItemId_ = value;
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
	public BuyItemFromFixedStoreReq()
	{
	}

	[DebuggerNonUserCode]
	public BuyItemFromFixedStoreReq(BuyItemFromFixedStoreReq _1)
		: this()
	{
		StoreId_ = _1.StoreId_;
		FixedStoreItemId_ = _1.FixedStoreItemId_;
		SelectedIndex_ = _1.SelectedIndex_;
		Count_ = _1.Count_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BuyItemFromFixedStoreReq Clone()
	{
		return new BuyItemFromFixedStoreReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BuyItemFromFixedStoreReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(BuyItemFromFixedStoreReq _1)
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
		if (FixedStoreItemId != _1.FixedStoreItemId)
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
		if (FixedStoreItemId != 0)
		{
			num ^= FixedStoreItemId.GetHashCode();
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
		if (FixedStoreItemId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(FixedStoreItemId);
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
		if (FixedStoreItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FixedStoreItemId);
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
	public void MergeFrom(BuyItemFromFixedStoreReq _1)
	{
		if (_1 != null)
		{
			if (_1.StoreId != 0)
			{
				StoreId = _1.StoreId;
			}
			if (_1.FixedStoreItemId != 0)
			{
				FixedStoreItemId = _1.FixedStoreItemId;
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
				FixedStoreItemId = _1.ReadInt32();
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
