using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_NotifyRewardCbsItem : IMessage<SC_NotifyRewardCbsItem>, IMessage, IEquatable<SC_NotifyRewardCbsItem>, IDeepCloneable<SC_NotifyRewardCbsItem>
{
	private static readonly MessageParser<SC_NotifyRewardCbsItem> _parser = new MessageParser<SC_NotifyRewardCbsItem>(() => new SC_NotifyRewardCbsItem());

	private UnknownFieldSet _unknownFields;

	public const int ItemIdFieldNumber = 1;

	private int itemId_;

	public const int ItemNumFieldNumber = 2;

	private long itemNum_;

	public const int TransItemIdFieldNumber = 3;

	private int transItemId_;

	public const int TransItemNumFieldNumber = 4;

	private long transItemNum_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_NotifyRewardCbsItem> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ItemReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ItemId
	{
		get
		{
			return itemId_;
		}
		set
		{
			itemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long ItemNum
	{
		get
		{
			return itemNum_;
		}
		set
		{
			itemNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TransItemId
	{
		get
		{
			return transItemId_;
		}
		set
		{
			transItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long TransItemNum
	{
		get
		{
			return transItemNum_;
		}
		set
		{
			transItemNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_NotifyRewardCbsItem()
	{
	}

	[DebuggerNonUserCode]
	public SC_NotifyRewardCbsItem(SC_NotifyRewardCbsItem other)
		: this()
	{
		itemId_ = other.itemId_;
		itemNum_ = other.itemNum_;
		transItemId_ = other.transItemId_;
		transItemNum_ = other.transItemNum_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_NotifyRewardCbsItem Clone()
	{
		return new SC_NotifyRewardCbsItem(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_NotifyRewardCbsItem);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_NotifyRewardCbsItem other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ItemId != other.ItemId)
		{
			return false;
		}
		if (ItemNum != other.ItemNum)
		{
			return false;
		}
		if (TransItemId != other.TransItemId)
		{
			return false;
		}
		if (TransItemNum != other.TransItemNum)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ItemId != 0)
		{
			num ^= ItemId.GetHashCode();
		}
		if (ItemNum != 0L)
		{
			num ^= ItemNum.GetHashCode();
		}
		if (TransItemId != 0)
		{
			num ^= TransItemId.GetHashCode();
		}
		if (TransItemNum != 0L)
		{
			num ^= TransItemNum.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		if (ItemId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(ItemId);
		}
		if (ItemNum != 0L)
		{
			output.WriteRawTag(16);
			output.WriteInt64(ItemNum);
		}
		if (TransItemId != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(TransItemId);
		}
		if (TransItemNum != 0L)
		{
			output.WriteRawTag(32);
			output.WriteInt64(TransItemNum);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemId);
		}
		if (ItemNum != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ItemNum);
		}
		if (TransItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TransItemId);
		}
		if (TransItemNum != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TransItemNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_NotifyRewardCbsItem other)
	{
		if (other != null)
		{
			if (other.ItemId != 0)
			{
				ItemId = other.ItemId;
			}
			if (other.ItemNum != 0L)
			{
				ItemNum = other.ItemNum;
			}
			if (other.TransItemId != 0)
			{
				TransItemId = other.TransItemId;
			}
			if (other.TransItemNum != 0L)
			{
				TransItemNum = other.TransItemNum;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 8u:
				ItemId = input.ReadInt32();
				break;
			case 16u:
				ItemNum = input.ReadInt64();
				break;
			case 24u:
				TransItemId = input.ReadInt32();
				break;
			case 32u:
				TransItemNum = input.ReadInt64();
				break;
			}
		}
	}
}
