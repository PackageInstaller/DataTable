using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_LockOrUnlockItem : IMessage<SC_LockOrUnlockItem>, IMessage, IEquatable<SC_LockOrUnlockItem>, IDeepCloneable<SC_LockOrUnlockItem>
{
	private static readonly MessageParser<SC_LockOrUnlockItem> _parser = new MessageParser<SC_LockOrUnlockItem>(() => new SC_LockOrUnlockItem());

	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 1;

	private int errorCode_;

	public const int ItemIdFieldNumber = 2;

	private ulong itemId_;

	public const int IsLockFieldNumber = 3;

	private bool isLock_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_LockOrUnlockItem> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ItemReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
		}
	}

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
	public SC_LockOrUnlockItem()
	{
	}

	[DebuggerNonUserCode]
	public SC_LockOrUnlockItem(SC_LockOrUnlockItem other)
		: this()
	{
		errorCode_ = other.errorCode_;
		itemId_ = other.itemId_;
		isLock_ = other.isLock_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_LockOrUnlockItem Clone()
	{
		return new SC_LockOrUnlockItem(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_LockOrUnlockItem);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_LockOrUnlockItem other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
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
		if (ErrorCode != 0)
		{
			num ^= ErrorCode.GetHashCode();
		}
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
		if (ErrorCode != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(ErrorCode);
		}
		if (ItemId != 0L)
		{
			output.WriteRawTag(16);
			output.WriteUInt64(ItemId);
		}
		if (IsLock)
		{
			output.WriteRawTag(24);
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
		if (ErrorCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ErrorCode);
		}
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
	public void MergeFrom(SC_LockOrUnlockItem other)
	{
		if (other != null)
		{
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
			}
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
				ErrorCode = input.ReadInt32();
				break;
			case 16u:
				ItemId = input.ReadUInt64();
				break;
			case 24u:
				IsLock = input.ReadBool();
				break;
			}
		}
	}
}
