using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_ItemUse : IMessage<CS_ItemUse>, IMessage, IEquatable<CS_ItemUse>, IDeepCloneable<CS_ItemUse>
{
	private static readonly MessageParser<CS_ItemUse> _parser = new MessageParser<CS_ItemUse>(() => new CS_ItemUse());

	private UnknownFieldSet _unknownFields;

	public const int ItemGuidFieldNumber = 1;

	private ulong itemGuid_;

	public const int CountFieldNumber = 2;

	private ulong count_;

	public const int IndexFieldNumber = 3;

	private uint index_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_ItemUse> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ItemReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong ItemGuid
	{
		get
		{
			return itemGuid_;
		}
		set
		{
			itemGuid_ = value;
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
	public uint Index
	{
		get
		{
			return index_;
		}
		set
		{
			index_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CS_ItemUse()
	{
	}

	[DebuggerNonUserCode]
	public CS_ItemUse(CS_ItemUse other)
		: this()
	{
		itemGuid_ = other.itemGuid_;
		count_ = other.count_;
		index_ = other.index_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_ItemUse Clone()
	{
		return new CS_ItemUse(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_ItemUse);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_ItemUse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ItemGuid != other.ItemGuid)
		{
			return false;
		}
		if (Count != other.Count)
		{
			return false;
		}
		if (Index != other.Index)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ItemGuid != 0L)
		{
			num ^= ItemGuid.GetHashCode();
		}
		if (Count != 0L)
		{
			num ^= Count.GetHashCode();
		}
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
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
		if (ItemGuid != 0L)
		{
			output.WriteRawTag(8);
			output.WriteUInt64(ItemGuid);
		}
		if (Count != 0L)
		{
			output.WriteRawTag(16);
			output.WriteUInt64(Count);
		}
		if (Index != 0)
		{
			output.WriteRawTag(24);
			output.WriteUInt32(Index);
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
		if (ItemGuid != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(ItemGuid);
		}
		if (Count != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(Count);
		}
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Index);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_ItemUse other)
	{
		if (other != null)
		{
			if (other.ItemGuid != 0L)
			{
				ItemGuid = other.ItemGuid;
			}
			if (other.Count != 0L)
			{
				Count = other.Count;
			}
			if (other.Index != 0)
			{
				Index = other.Index;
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
				ItemGuid = input.ReadUInt64();
				break;
			case 16u:
				Count = input.ReadUInt64();
				break;
			case 24u:
				Index = input.ReadUInt32();
				break;
			}
		}
	}
}
