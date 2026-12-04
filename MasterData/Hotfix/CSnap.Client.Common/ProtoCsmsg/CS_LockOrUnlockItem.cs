using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_LockOrUnlockItem : IMessage<CS_LockOrUnlockItem>, IMessage, IEquatable<CS_LockOrUnlockItem>, IDeepCloneable<CS_LockOrUnlockItem>
{
	private static readonly MessageParser<CS_LockOrUnlockItem> _parser = new MessageParser<CS_LockOrUnlockItem>(() => new CS_LockOrUnlockItem());

	private UnknownFieldSet _unknownFields;

	public const int ItemIdFieldNumber = 1;

	private ulong itemId_;

	public const int IsLockFieldNumber = 2;

	private bool isLock_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_LockOrUnlockItem> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ItemReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong ItemId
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
	public bool IsLock
	{
		get
		{
			return isLock_;
		}
		set
		{
			isLock_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CS_LockOrUnlockItem()
	{
	}

	[DebuggerNonUserCode]
	public CS_LockOrUnlockItem(CS_LockOrUnlockItem other)
		: this()
	{
		itemId_ = other.itemId_;
		isLock_ = other.isLock_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_LockOrUnlockItem Clone()
	{
		return new CS_LockOrUnlockItem(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_LockOrUnlockItem);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_LockOrUnlockItem other)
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
		if (IsLock != other.IsLock)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ItemId != 0L)
		{
			num ^= ItemId.GetHashCode();
		}
		if (IsLock)
		{
			num ^= IsLock.GetHashCode();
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
		if (ItemId != 0L)
		{
			output.WriteRawTag(8);
			output.WriteUInt64(ItemId);
		}
		if (IsLock)
		{
			output.WriteRawTag(16);
			output.WriteBool(IsLock);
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
		if (ItemId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(ItemId);
		}
		if (IsLock)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_LockOrUnlockItem other)
	{
		if (other != null)
		{
			if (other.ItemId != 0L)
			{
				ItemId = other.ItemId;
			}
			if (other.IsLock)
			{
				IsLock = other.IsLock;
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
				ItemId = input.ReadUInt64();
				break;
			case 16u:
				IsLock = input.ReadBool();
				break;
			}
		}
	}
}
