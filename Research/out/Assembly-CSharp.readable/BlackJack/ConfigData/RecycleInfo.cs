using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class RecycleInfo : IMessage<RecycleInfo>, IMessage, IEquatable<RecycleInfo>, IDeepCloneable<RecycleInfo>
{
	private static readonly MessageParser<RecycleInfo> _parser = new MessageParser<RecycleInfo>(() => new RecycleInfo());

	private UnknownFieldSet _unknownFields;

	public const int MaterialItemIdFieldNumber = 1;

	private int MaterialItemId_;

	public const int ItemTypeFieldNumber = 2;

	private ItemType ItemType_;

	public const int ItemIdFieldNumber = 3;

	private int ItemId_;

	public const int CountFieldNumber = 4;

	private int Count_;

	[DebuggerNonUserCode]
	public static MessageParser<RecycleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(173);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int MaterialItemId
	{
		get
		{
			return MaterialItemId_;
		}
		set
		{
			MaterialItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ItemType ItemType
	{
		get
		{
			return ItemType_;
		}
		set
		{
			ItemType_ = value;
		}
	}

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
	public RecycleInfo()
	{
	}

	[DebuggerNonUserCode]
	public RecycleInfo(RecycleInfo p1)
		: this()
	{
		MaterialItemId_ = p1.MaterialItemId_;
		ItemType_ = p1.ItemType_;
		ItemId_ = p1.ItemId_;
		Count_ = p1.Count_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public RecycleInfo Clone()
	{
		return new RecycleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as RecycleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(RecycleInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (MaterialItemId != p1.MaterialItemId)
		{
			return false;
		}
		if (ItemType != p1.ItemType)
		{
			return false;
		}
		if (ItemId != p1.ItemId)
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
		if (MaterialItemId != 0)
		{
			num ^= MaterialItemId.GetHashCode();
		}
		if (ItemType != ItemType.ItemType_Unknow)
		{
			num ^= ItemType.GetHashCode();
		}
		if (ItemId != 0)
		{
			num ^= ItemId.GetHashCode();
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (MaterialItemId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(MaterialItemId);
		}
		if (ItemType != ItemType.ItemType_Unknow)
		{
			p1.WriteRawTag(16);
			p1.WriteEnum((int)ItemType);
		}
		if (ItemId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ItemId);
		}
		if (Count != 0)
		{
			p1.WriteRawTag(32);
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
		if (MaterialItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaterialItemId);
		}
		if (ItemType != ItemType.ItemType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ItemType);
		}
		if (ItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemId);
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
	public void MergeFrom(RecycleInfo p1)
	{
		if (p1 != null)
		{
			if (p1.MaterialItemId != 0)
			{
				MaterialItemId = p1.MaterialItemId;
			}
			if (p1.ItemType != ItemType.ItemType_Unknow)
			{
				ItemType = p1.ItemType;
			}
			if (p1.ItemId != 0)
			{
				ItemId = p1.ItemId;
			}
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
				MaterialItemId = p1.ReadInt32();
				break;
			case 16u:
				ItemType_ = (ItemType)p1.ReadEnum();
				break;
			case 24u:
				ItemId = p1.ReadInt32();
				break;
			case 32u:
				Count = p1.ReadInt32();
				break;
			}
		}
	}
}
