using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class ExpireItemData : IMessage<ExpireItemData>, IMessage, IEquatable<ExpireItemData>, IDeepCloneable<ExpireItemData>
{
	private static readonly MessageParser<ExpireItemData> _parser = new MessageParser<ExpireItemData>(() => new ExpireItemData());

	private UnknownFieldSet _unknownFields;

	public const int ItemIdFieldNumber = 1;

	private int itemId_;

	public const int CountFieldNumber = 2;

	private long count_;

	public const int TransformFieldNumber = 3;

	private static readonly MapField<int, long>.Codec _map_transform_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 26u);

	private readonly MapField<int, long> transform_ = new MapField<int, long>();

	public const int ExpireTypeFieldNumber = 4;

	private int expireType_;

	[DebuggerNonUserCode]
	public static MessageParser<ExpireItemData> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ItemReflection.Descriptor.MessageTypes.get_Item(5);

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
	public MapField<int, long> Transform => transform_;

	[DebuggerNonUserCode]
	public int ExpireType
	{
		get
		{
			return expireType_;
		}
		set
		{
			expireType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ExpireItemData()
	{
	}

	[DebuggerNonUserCode]
	public ExpireItemData(ExpireItemData other)
		: this()
	{
		itemId_ = other.itemId_;
		count_ = other.count_;
		transform_ = other.transform_.Clone();
		expireType_ = other.expireType_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public ExpireItemData Clone()
	{
		return new ExpireItemData(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as ExpireItemData);
	}

	[DebuggerNonUserCode]
	public bool Equals(ExpireItemData other)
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
		if (!Transform.Equals(other.Transform))
		{
			return false;
		}
		if (ExpireType != other.ExpireType)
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
		num ^= Transform.GetHashCode();
		if (ExpireType != 0)
		{
			num ^= ExpireType.GetHashCode();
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
		if (Count != 0L)
		{
			output.WriteRawTag(16);
			output.WriteInt64(Count);
		}
		transform_.WriteTo(output, _map_transform_codec);
		if (ExpireType != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(ExpireType);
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
		if (Count != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Count);
		}
		num += transform_.CalculateSize(_map_transform_codec);
		if (ExpireType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExpireType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ExpireItemData other)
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
			transform_.Add(other.transform_);
			if (other.ExpireType != 0)
			{
				ExpireType = other.ExpireType;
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
				Count = input.ReadInt64();
				break;
			case 26u:
				transform_.AddEntriesFrom(input, _map_transform_codec);
				break;
			case 32u:
				ExpireType = input.ReadInt32();
				break;
			}
		}
	}
}
