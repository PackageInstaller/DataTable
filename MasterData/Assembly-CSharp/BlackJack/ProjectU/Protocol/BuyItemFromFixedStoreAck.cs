using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BuyItemFromFixedStoreAck : IMessage<BuyItemFromFixedStoreAck>, IMessage, IEquatable<BuyItemFromFixedStoreAck>, IDeepCloneable<BuyItemFromFixedStoreAck>
{
	private static readonly MessageParser<BuyItemFromFixedStoreAck> _parser = new MessageParser<BuyItemFromFixedStoreAck>(() => new BuyItemFromFixedStoreAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int StoreIdFieldNumber = 2;

	private int StoreId_;

	public const int FixedStoreItemIdFieldNumber = 3;

	private int FixedStoreItemId_;

	public const int SelectedIndexFieldNumber = 4;

	private int SelectedIndex_;

	public const int ConfirmTimeFieldNumber = 5;

	private long ConfirmTime_;

	public const int ChangedItemsFieldNumber = 6;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_ChangedItems_codec = FieldCodec.ForMessage(50u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> ChangedItems_ = new RepeatedField<ProBagItemInfo>();

	public const int CountFieldNumber = 7;

	private int Count_;

	[DebuggerNonUserCode]
	public static MessageParser<BuyItemFromFixedStoreAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FixedStoreReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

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
	public long ConfirmTime
	{
		get
		{
			return ConfirmTime_;
		}
		set
		{
			ConfirmTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> ChangedItems => ChangedItems_;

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
	public BuyItemFromFixedStoreAck()
	{
	}

	[DebuggerNonUserCode]
	public BuyItemFromFixedStoreAck(BuyItemFromFixedStoreAck p1)
		: this()
	{
		Result_ = p1.Result_;
		StoreId_ = p1.StoreId_;
		FixedStoreItemId_ = p1.FixedStoreItemId_;
		SelectedIndex_ = p1.SelectedIndex_;
		ConfirmTime_ = p1.ConfirmTime_;
		ChangedItems_ = p1.ChangedItems_.Clone();
		Count_ = p1.Count_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BuyItemFromFixedStoreAck Clone()
	{
		return new BuyItemFromFixedStoreAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BuyItemFromFixedStoreAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BuyItemFromFixedStoreAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (StoreId != p1.StoreId)
		{
			return false;
		}
		if (FixedStoreItemId != p1.FixedStoreItemId)
		{
			return false;
		}
		if (SelectedIndex != p1.SelectedIndex)
		{
			return false;
		}
		if (ConfirmTime != p1.ConfirmTime)
		{
			return false;
		}
		if (!ChangedItems_.Equals(p1.ChangedItems_))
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
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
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
		if (ConfirmTime != 0L)
		{
			num ^= ConfirmTime.GetHashCode();
		}
		num ^= ChangedItems_.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (StoreId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(StoreId);
		}
		if (FixedStoreItemId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(FixedStoreItemId);
		}
		if (SelectedIndex != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(SelectedIndex);
		}
		if (ConfirmTime != 0L)
		{
			p1.WriteRawTag(40);
			p1.WriteInt64(ConfirmTime);
		}
		ChangedItems_.WriteTo(p1, _repeated_ChangedItems_codec);
		if (Count != 0)
		{
			p1.WriteRawTag(56);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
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
		if (ConfirmTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ConfirmTime);
		}
		num += ChangedItems_.CalculateSize(_repeated_ChangedItems_codec);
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
	public void MergeFrom(BuyItemFromFixedStoreAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.StoreId != 0)
			{
				StoreId = p1.StoreId;
			}
			if (p1.FixedStoreItemId != 0)
			{
				FixedStoreItemId = p1.FixedStoreItemId;
			}
			if (p1.SelectedIndex != 0)
			{
				SelectedIndex = p1.SelectedIndex;
			}
			if (p1.ConfirmTime != 0L)
			{
				ConfirmTime = p1.ConfirmTime;
			}
			ChangedItems_.Add(p1.ChangedItems_);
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				StoreId = p1.ReadInt32();
				break;
			case 24u:
				FixedStoreItemId = p1.ReadInt32();
				break;
			case 32u:
				SelectedIndex = p1.ReadInt32();
				break;
			case 40u:
				ConfirmTime = p1.ReadInt64();
				break;
			case 50u:
				ChangedItems_.AddEntriesFrom(p1, _repeated_ChangedItems_codec);
				break;
			case 56u:
				Count = p1.ReadInt32();
				break;
			}
		}
	}
}
