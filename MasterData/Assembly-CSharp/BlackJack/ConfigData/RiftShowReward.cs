using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class RiftShowReward : IMessage<RiftShowReward>, IMessage, IEquatable<RiftShowReward>, IDeepCloneable<RiftShowReward>
{
	private static readonly MessageParser<RiftShowReward> _parser = new MessageParser<RiftShowReward>(() => new RiftShowReward());

	private UnknownFieldSet _unknownFields;

	public const int ItemIdFieldNumber = 1;

	private int ItemId_;

	public const int MaxCountFieldNumber = 2;

	private int MaxCount_;

	[DebuggerNonUserCode]
	public static MessageParser<RiftShowReward> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(179);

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
	public int MaxCount
	{
		get
		{
			return MaxCount_;
		}
		set
		{
			MaxCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RiftShowReward()
	{
	}

	[DebuggerNonUserCode]
	public RiftShowReward(RiftShowReward p1)
		: this()
	{
		ItemId_ = p1.ItemId_;
		MaxCount_ = p1.MaxCount_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public RiftShowReward Clone()
	{
		return new RiftShowReward(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as RiftShowReward);
	}

	[DebuggerNonUserCode]
	public bool Equals(RiftShowReward p1)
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
		if (MaxCount != p1.MaxCount)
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
		if (MaxCount != 0)
		{
			num ^= MaxCount.GetHashCode();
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
		if (MaxCount != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(MaxCount);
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
		if (MaxCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(RiftShowReward p1)
	{
		if (p1 != null)
		{
			if (p1.ItemId != 0)
			{
				ItemId = p1.ItemId;
			}
			if (p1.MaxCount != 0)
			{
				MaxCount = p1.MaxCount;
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
				MaxCount = p1.ReadInt32();
				break;
			}
		}
	}
}
