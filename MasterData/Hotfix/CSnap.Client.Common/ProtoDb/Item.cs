using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class Item : IMessage<Item>, IMessage, IEquatable<Item>, IDeepCloneable<Item>
{
	private static readonly MessageParser<Item> _parser = new MessageParser<Item>(() => new Item());

	private UnknownFieldSet _unknownFields;

	public const int GuidFieldNumber = 1;

	private ulong guid_;

	public const int CfgIdFieldNumber = 2;

	private uint cfgId_;

	public const int CountFieldNumber = 3;

	private long count_;

	public const int IsNewFieldNumber = 4;

	private bool isNew_;

	public const int IsLockFieldNumber = 5;

	private bool isLock_;

	public const int ExpireFieldNumber = 6;

	private long expire_;

	public const int AutogrowInfoFieldNumber = 7;

	private AutogrowItem autogrowInfo_;

	public const int AvailableAtFieldNumber = 8;

	private long availableAt_;

	[DebuggerNonUserCode]
	public static MessageParser<Item> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ItemReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong Guid
	{
		get
		{
			return guid_;
		}
		set
		{
			guid_ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CfgId
	{
		get
		{
			return cfgId_;
		}
		set
		{
			cfgId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long Count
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
	public bool IsNew
	{
		get
		{
			return isNew_;
		}
		set
		{
			isNew_ = value;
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
	public long Expire
	{
		get
		{
			return expire_;
		}
		set
		{
			expire_ = value;
		}
	}

	[DebuggerNonUserCode]
	public AutogrowItem AutogrowInfo
	{
		get
		{
			return autogrowInfo_;
		}
		set
		{
			autogrowInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long AvailableAt
	{
		get
		{
			return availableAt_;
		}
		set
		{
			availableAt_ = value;
		}
	}

	[DebuggerNonUserCode]
	public Item()
	{
	}

	[DebuggerNonUserCode]
	public Item(Item other)
		: this()
	{
		guid_ = other.guid_;
		cfgId_ = other.cfgId_;
		count_ = other.count_;
		isNew_ = other.isNew_;
		isLock_ = other.isLock_;
		expire_ = other.expire_;
		autogrowInfo_ = ((other.autogrowInfo_ != null) ? other.autogrowInfo_.Clone() : null);
		availableAt_ = other.availableAt_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public Item Clone()
	{
		return new Item(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as Item);
	}

	[DebuggerNonUserCode]
	public bool Equals(Item other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Guid != other.Guid)
		{
			return false;
		}
		if (CfgId != other.CfgId)
		{
			return false;
		}
		if (Count != other.Count)
		{
			return false;
		}
		if (IsNew != other.IsNew)
		{
			return false;
		}
		if (IsLock != other.IsLock)
		{
			return false;
		}
		if (Expire != other.Expire)
		{
			return false;
		}
		if (!object.Equals(AutogrowInfo, other.AutogrowInfo))
		{
			return false;
		}
		if (AvailableAt != other.AvailableAt)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Guid != 0L)
		{
			num ^= Guid.GetHashCode();
		}
		if (CfgId != 0)
		{
			num ^= CfgId.GetHashCode();
		}
		if (Count != 0L)
		{
			num ^= Count.GetHashCode();
		}
		if (IsNew)
		{
			num ^= IsNew.GetHashCode();
		}
		if (IsLock)
		{
			num ^= IsLock.GetHashCode();
		}
		if (Expire != 0L)
		{
			num ^= Expire.GetHashCode();
		}
		if (autogrowInfo_ != null)
		{
			num ^= AutogrowInfo.GetHashCode();
		}
		if (AvailableAt != 0L)
		{
			num ^= AvailableAt.GetHashCode();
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
		if (Guid != 0L)
		{
			output.WriteRawTag(8);
			output.WriteUInt64(Guid);
		}
		if (CfgId != 0)
		{
			output.WriteRawTag(16);
			output.WriteUInt32(CfgId);
		}
		if (Count != 0L)
		{
			output.WriteRawTag(24);
			output.WriteInt64(Count);
		}
		if (IsNew)
		{
			output.WriteRawTag(32);
			output.WriteBool(IsNew);
		}
		if (IsLock)
		{
			output.WriteRawTag(40);
			output.WriteBool(IsLock);
		}
		if (Expire != 0L)
		{
			output.WriteRawTag(48);
			output.WriteInt64(Expire);
		}
		if (autogrowInfo_ != null)
		{
			output.WriteRawTag(58);
			output.WriteMessage(AutogrowInfo);
		}
		if (AvailableAt != 0L)
		{
			output.WriteRawTag(64);
			output.WriteInt64(AvailableAt);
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
		if (Guid != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(Guid);
		}
		if (CfgId != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CfgId);
		}
		if (Count != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Count);
		}
		if (IsNew)
		{
			num += 2;
		}
		if (IsLock)
		{
			num += 2;
		}
		if (Expire != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Expire);
		}
		if (autogrowInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AutogrowInfo);
		}
		if (AvailableAt != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(AvailableAt);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(Item other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Guid != 0L)
		{
			Guid = other.Guid;
		}
		if (other.CfgId != 0)
		{
			CfgId = other.CfgId;
		}
		if (other.Count != 0L)
		{
			Count = other.Count;
		}
		if (other.IsNew)
		{
			IsNew = other.IsNew;
		}
		if (other.IsLock)
		{
			IsLock = other.IsLock;
		}
		if (other.Expire != 0L)
		{
			Expire = other.Expire;
		}
		if (other.autogrowInfo_ != null)
		{
			if (autogrowInfo_ == null)
			{
				AutogrowInfo = new AutogrowItem();
			}
			AutogrowInfo.MergeFrom(other.AutogrowInfo);
		}
		if (other.AvailableAt != 0L)
		{
			AvailableAt = other.AvailableAt;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
				Guid = input.ReadUInt64();
				break;
			case 16u:
				CfgId = input.ReadUInt32();
				break;
			case 24u:
				Count = input.ReadInt64();
				break;
			case 32u:
				IsNew = input.ReadBool();
				break;
			case 40u:
				IsLock = input.ReadBool();
				break;
			case 48u:
				Expire = input.ReadInt64();
				break;
			case 58u:
				if (autogrowInfo_ == null)
				{
					AutogrowInfo = new AutogrowItem();
				}
				input.ReadMessage(AutogrowInfo);
				break;
			case 64u:
				AvailableAt = input.ReadInt64();
				break;
			}
		}
	}
}
