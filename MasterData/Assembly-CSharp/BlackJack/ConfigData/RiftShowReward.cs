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
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(176);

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
	public RiftShowReward(RiftShowReward _1)
		: this()
	{
		ItemId_ = _1.ItemId_;
		MaxCount_ = _1.MaxCount_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public RiftShowReward Clone()
	{
		return new RiftShowReward(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as RiftShowReward);
	}

	[DebuggerNonUserCode]
	public bool Equals(RiftShowReward _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ItemId != _1.ItemId)
		{
			return false;
		}
		if (MaxCount != _1.MaxCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ItemId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(ItemId);
		}
		if (MaxCount != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(MaxCount);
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
	public void MergeFrom(RiftShowReward _1)
	{
		if (_1 != null)
		{
			if (_1.ItemId != 0)
			{
				ItemId = _1.ItemId;
			}
			if (_1.MaxCount != 0)
			{
				MaxCount = _1.MaxCount;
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
				ItemId = _1.ReadInt32();
				break;
			case 16u:
				MaxCount = _1.ReadInt32();
				break;
			}
		}
	}
}
