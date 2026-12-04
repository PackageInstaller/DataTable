using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class ItemData : IMessage<ItemData>, IMessage, IEquatable<ItemData>, IDeepCloneable<ItemData>
{
	private static readonly MessageParser<ItemData> _parser = new MessageParser<ItemData>(() => new ItemData());

	private UnknownFieldSet _unknownFields;

	public const int ItemGuidFieldNumber = 1;

	private ulong itemGuid_;

	public const int CfgIdFieldNumber = 2;

	private uint cfgId_;

	public const int CountFieldNumber = 3;

	private long count_;

	public const int IsNewFieldNumber = 4;

	private bool isNew_;

	public const int IsLockFieldNumber = 5;

	private bool isLock_;

	public const int ExpireTimeFieldNumber = 6;

	private long expireTime_;

	public const int AutoIncreaseItemInfoFieldNumber = 8;

	private AutogrowItemData autoIncreaseItemInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ItemData> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ItemReflection.Descriptor.MessageTypes.get_Item(1);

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
	public long ExpireTime
	{
		get
		{
			return expireTime_;
		}
		set
		{
			expireTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public AutogrowItemData AutoIncreaseItemInfo
	{
		get
		{
			return autoIncreaseItemInfo_;
		}
		set
		{
			autoIncreaseItemInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ItemData()
	{
	}

	[DebuggerNonUserCode]
	public ItemData(ItemData other)
		: this()
	{
		itemGuid_ = other.itemGuid_;
		cfgId_ = other.cfgId_;
		count_ = other.count_;
		isNew_ = other.isNew_;
		isLock_ = other.isLock_;
		expireTime_ = other.expireTime_;
		autoIncreaseItemInfo_ = ((other.autoIncreaseItemInfo_ != null) ? other.autoIncreaseItemInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public ItemData Clone()
	{
		return new ItemData(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as ItemData);
	}

	[DebuggerNonUserCode]
	public bool Equals(ItemData other)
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
		if (ExpireTime != other.ExpireTime)
		{
			return false;
		}
		if (!object.Equals(AutoIncreaseItemInfo, other.AutoIncreaseItemInfo))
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
		if (ExpireTime != 0L)
		{
			num ^= ExpireTime.GetHashCode();
		}
		if (autoIncreaseItemInfo_ != null)
		{
			num ^= AutoIncreaseItemInfo.GetHashCode();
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
		if (ExpireTime != 0L)
		{
			output.WriteRawTag(48);
			output.WriteInt64(ExpireTime);
		}
		if (autoIncreaseItemInfo_ != null)
		{
			output.WriteRawTag(66);
			output.WriteMessage(AutoIncreaseItemInfo);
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
		if (ExpireTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ExpireTime);
		}
		if (autoIncreaseItemInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AutoIncreaseItemInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ItemData other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ItemGuid != 0L)
		{
			ItemGuid = other.ItemGuid;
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
		if (other.ExpireTime != 0L)
		{
			ExpireTime = other.ExpireTime;
		}
		if (other.autoIncreaseItemInfo_ != null)
		{
			if (autoIncreaseItemInfo_ == null)
			{
				AutoIncreaseItemInfo = new AutogrowItemData();
			}
			AutoIncreaseItemInfo.MergeFrom(other.AutoIncreaseItemInfo);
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
				ItemGuid = input.ReadUInt64();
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
				ExpireTime = input.ReadInt64();
				break;
			case 66u:
				if (autoIncreaseItemInfo_ == null)
				{
					AutoIncreaseItemInfo = new AutogrowItemData();
				}
				input.ReadMessage(AutoIncreaseItemInfo);
				break;
			}
		}
	}
}
