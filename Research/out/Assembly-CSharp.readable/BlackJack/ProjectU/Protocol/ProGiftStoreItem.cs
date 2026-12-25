using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGiftStoreItem : IMessage<ProGiftStoreItem>, IMessage, IEquatable<ProGiftStoreItem>, IDeepCloneable<ProGiftStoreItem>
{
	private static readonly MessageParser<ProGiftStoreItem> _parser = new MessageParser<ProGiftStoreItem>(() => new ProGiftStoreItem());

	private UnknownFieldSet _unknownFields;

	public const int GoodsIdFieldNumber = 1;

	private int GoodsId_;

	public const int NextFlushTimeFieldNumber = 2;

	private long NextFlushTime_;

	public const int BoughtNumsFieldNumber = 3;

	private int BoughtNums_;

	public const int BoughtTimeFieldNumber = 4;

	private long BoughtTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ProGiftStoreItem> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(183);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int GoodsId
	{
		get
		{
			return GoodsId_;
		}
		set
		{
			GoodsId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long NextFlushTime
	{
		get
		{
			return NextFlushTime_;
		}
		set
		{
			NextFlushTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BoughtNums
	{
		get
		{
			return BoughtNums_;
		}
		set
		{
			BoughtNums_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long BoughtTime
	{
		get
		{
			return BoughtTime_;
		}
		set
		{
			BoughtTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGiftStoreItem()
	{
	}

	[DebuggerNonUserCode]
	public ProGiftStoreItem(ProGiftStoreItem p1)
		: this()
	{
		GoodsId_ = p1.GoodsId_;
		NextFlushTime_ = p1.NextFlushTime_;
		BoughtNums_ = p1.BoughtNums_;
		BoughtTime_ = p1.BoughtTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGiftStoreItem Clone()
	{
		return new ProGiftStoreItem(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProGiftStoreItem);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGiftStoreItem p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (GoodsId != p1.GoodsId)
		{
			return false;
		}
		if (NextFlushTime != p1.NextFlushTime)
		{
			return false;
		}
		if (BoughtNums != p1.BoughtNums)
		{
			return false;
		}
		if (BoughtTime != p1.BoughtTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GoodsId != 0)
		{
			num ^= GoodsId.GetHashCode();
		}
		if (NextFlushTime != 0L)
		{
			num ^= NextFlushTime.GetHashCode();
		}
		if (BoughtNums != 0)
		{
			num ^= BoughtNums.GetHashCode();
		}
		if (BoughtTime != 0L)
		{
			num ^= BoughtTime.GetHashCode();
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
		if (GoodsId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(GoodsId);
		}
		if (NextFlushTime != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteInt64(NextFlushTime);
		}
		if (BoughtNums != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(BoughtNums);
		}
		if (BoughtTime != 0L)
		{
			p1.WriteRawTag(32);
			p1.WriteInt64(BoughtTime);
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
		if (GoodsId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GoodsId);
		}
		if (NextFlushTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NextFlushTime);
		}
		if (BoughtNums != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BoughtNums);
		}
		if (BoughtTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BoughtTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGiftStoreItem p1)
	{
		if (p1 != null)
		{
			if (p1.GoodsId != 0)
			{
				GoodsId = p1.GoodsId;
			}
			if (p1.NextFlushTime != 0L)
			{
				NextFlushTime = p1.NextFlushTime;
			}
			if (p1.BoughtNums != 0)
			{
				BoughtNums = p1.BoughtNums;
			}
			if (p1.BoughtTime != 0L)
			{
				BoughtTime = p1.BoughtTime;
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
				GoodsId = p1.ReadInt32();
				break;
			case 16u:
				NextFlushTime = p1.ReadInt64();
				break;
			case 24u:
				BoughtNums = p1.ReadInt32();
				break;
			case 32u:
				BoughtTime = p1.ReadInt64();
				break;
			}
		}
	}
}
