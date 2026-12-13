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
	public ProGiftStoreItem(ProGiftStoreItem _1)
		: this()
	{
		GoodsId_ = _1.GoodsId_;
		NextFlushTime_ = _1.NextFlushTime_;
		BoughtNums_ = _1.BoughtNums_;
		BoughtTime_ = _1.BoughtTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGiftStoreItem Clone()
	{
		return new ProGiftStoreItem(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGiftStoreItem);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGiftStoreItem _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (GoodsId != _1.GoodsId)
		{
			return false;
		}
		if (NextFlushTime != _1.NextFlushTime)
		{
			return false;
		}
		if (BoughtNums != _1.BoughtNums)
		{
			return false;
		}
		if (BoughtTime != _1.BoughtTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (GoodsId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(GoodsId);
		}
		if (NextFlushTime != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteInt64(NextFlushTime);
		}
		if (BoughtNums != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(BoughtNums);
		}
		if (BoughtTime != 0L)
		{
			_1.WriteRawTag(32);
			_1.WriteInt64(BoughtTime);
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
	public void MergeFrom(ProGiftStoreItem _1)
	{
		if (_1 != null)
		{
			if (_1.GoodsId != 0)
			{
				GoodsId = _1.GoodsId;
			}
			if (_1.NextFlushTime != 0L)
			{
				NextFlushTime = _1.NextFlushTime;
			}
			if (_1.BoughtNums != 0)
			{
				BoughtNums = _1.BoughtNums;
			}
			if (_1.BoughtTime != 0L)
			{
				BoughtTime = _1.BoughtTime;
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
				GoodsId = _1.ReadInt32();
				break;
			case 16u:
				NextFlushTime = _1.ReadInt64();
				break;
			case 24u:
				BoughtNums = _1.ReadInt32();
				break;
			case 32u:
				BoughtTime = _1.ReadInt64();
				break;
			}
		}
	}
}
