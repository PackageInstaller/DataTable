using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class ItemSimpleData : IMessage<ItemSimpleData>, IMessage, IEquatable<ItemSimpleData>, IDeepCloneable<ItemSimpleData>
{
	private static readonly MessageParser<ItemSimpleData> _parser = new MessageParser<ItemSimpleData>(() => new ItemSimpleData());

	private UnknownFieldSet _unknownFields;

	public const int ItemIdFieldNumber = 1;

	private uint itemId_;

	public const int CountFieldNumber = 2;

	private ulong count_;

	public const int QualityFieldNumber = 4;

	private int quality_;

	[DebuggerNonUserCode]
	public static MessageParser<ItemSimpleData> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ItemReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint ItemId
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
	public ulong Count
	{
		get
		{
			return count_;
		}
		set
		{
			count_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Quality
	{
		get
		{
			return quality_;
		}
		set
		{
			quality_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ItemSimpleData()
	{
	}

	[DebuggerNonUserCode]
	public ItemSimpleData(ItemSimpleData other)
		: this()
	{
		itemId_ = other.itemId_;
		count_ = other.count_;
		quality_ = other.quality_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public ItemSimpleData Clone()
	{
		return new ItemSimpleData(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as ItemSimpleData);
	}

	[DebuggerNonUserCode]
	public bool Equals(ItemSimpleData other)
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
		if (Count != other.Count)
		{
			return false;
		}
		if (Quality != other.Quality)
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
		if (Count != 0L)
		{
			num ^= Count.GetHashCode();
		}
		if (Quality != 0)
		{
			num ^= Quality.GetHashCode();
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
			output.WriteUInt32(ItemId);
		}
		if (Count != 0L)
		{
			output.WriteRawTag(16);
			output.WriteUInt64(Count);
		}
		if (Quality != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(Quality);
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
			num += 1 + CodedOutputStream.ComputeUInt32Size(ItemId);
		}
		if (Count != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(Count);
		}
		if (Quality != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Quality);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ItemSimpleData other)
	{
		if (other != null)
		{
			if (other.ItemId != 0)
			{
				ItemId = other.ItemId;
			}
			if (other.Count != 0L)
			{
				Count = other.Count;
			}
			if (other.Quality != 0)
			{
				Quality = other.Quality;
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
				ItemId = input.ReadUInt32();
				break;
			case 16u:
				Count = input.ReadUInt64();
				break;
			case 32u:
				Quality = input.ReadInt32();
				break;
			}
		}
	}
}
