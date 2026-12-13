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
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(170);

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
	public RecycleInfo(RecycleInfo _1)
		: this()
	{
		MaterialItemId_ = _1.MaterialItemId_;
		ItemType_ = _1.ItemType_;
		ItemId_ = _1.ItemId_;
		Count_ = _1.Count_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public RecycleInfo Clone()
	{
		return new RecycleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as RecycleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(RecycleInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (MaterialItemId != _1.MaterialItemId)
		{
			return false;
		}
		if (ItemType != _1.ItemType)
		{
			return false;
		}
		if (ItemId != _1.ItemId)
		{
			return false;
		}
		if (Count != _1.Count)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (MaterialItemId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(MaterialItemId);
		}
		if (ItemType != ItemType.ItemType_Unknow)
		{
			_1.WriteRawTag(16);
			_1.WriteEnum((int)ItemType);
		}
		if (ItemId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ItemId);
		}
		if (Count != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Count);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(RecycleInfo _1)
	{
		if (_1 != null)
		{
			if (_1.MaterialItemId != 0)
			{
				MaterialItemId = _1.MaterialItemId;
			}
			if (_1.ItemType != ItemType.ItemType_Unknow)
			{
				ItemType = _1.ItemType;
			}
			if (_1.ItemId != 0)
			{
				ItemId = _1.ItemId;
			}
			if (_1.Count != 0)
			{
				Count = _1.Count;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				MaterialItemId = _1.ReadInt32();
				break;
			case 16u:
				ItemType_ = (ItemType)_1.ReadEnum();
				break;
			case 24u:
				ItemId = _1.ReadInt32();
				break;
			case 32u:
				Count = _1.ReadInt32();
				break;
			}
		}
	}
}
