using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ItemCountLimitFixInfo : IMessage<ItemCountLimitFixInfo>, IMessage, IEquatable<ItemCountLimitFixInfo>, IDeepCloneable<ItemCountLimitFixInfo>
{
	private static readonly MessageParser<ItemCountLimitFixInfo> _parser = new MessageParser<ItemCountLimitFixInfo>(() => new ItemCountLimitFixInfo());

	private UnknownFieldSet _unknownFields;

	public const int ItemIdFieldNumber = 1;

	private int ItemId_;

	public const int FixCountFieldNumber = 2;

	private int FixCount_;

	[DebuggerNonUserCode]
	public static MessageParser<ItemCountLimitFixInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(125);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ItemId
	{
		get
		{
			return ItemId_;
		}
		set
		{
			ItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FixCount
	{
		get
		{
			return FixCount_;
		}
		set
		{
			FixCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ItemCountLimitFixInfo()
	{
	}

	[DebuggerNonUserCode]
	public ItemCountLimitFixInfo(ItemCountLimitFixInfo p1)
		: this()
	{
		ItemId_ = p1.ItemId_;
		FixCount_ = p1.FixCount_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ItemCountLimitFixInfo Clone()
	{
		return new ItemCountLimitFixInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ItemCountLimitFixInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ItemCountLimitFixInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ItemId != p1.ItemId)
		{
			return false;
		}
		if (FixCount != p1.FixCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ItemId != 0)
		{
			num ^= ItemId.GetHashCode();
		}
		if (FixCount != 0)
		{
			num ^= FixCount.GetHashCode();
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
		if (ItemId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ItemId);
		}
		if (FixCount != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(FixCount);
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
		if (ItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemId);
		}
		if (FixCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FixCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ItemCountLimitFixInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ItemId != 0)
			{
				ItemId = p1.ItemId;
			}
			if (p1.FixCount != 0)
			{
				FixCount = p1.FixCount;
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
				ItemId = p1.ReadInt32();
				break;
			case 16u:
				FixCount = p1.ReadInt32();
				break;
			}
		}
	}
}
