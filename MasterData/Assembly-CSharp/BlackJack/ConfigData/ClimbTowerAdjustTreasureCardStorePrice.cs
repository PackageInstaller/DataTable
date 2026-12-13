using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ClimbTowerAdjustTreasureCardStorePrice : IMessage<ClimbTowerAdjustTreasureCardStorePrice>, IMessage, IEquatable<ClimbTowerAdjustTreasureCardStorePrice>, IDeepCloneable<ClimbTowerAdjustTreasureCardStorePrice>
{
	private static readonly MessageParser<ClimbTowerAdjustTreasureCardStorePrice> _parser = new MessageParser<ClimbTowerAdjustTreasureCardStorePrice>(() => new ClimbTowerAdjustTreasureCardStorePrice());

	private UnknownFieldSet _unknownFields;

	public const int EventIdFieldNumber = 1;

	private int EventId_;

	public const int AdjustAmountFieldNumber = 2;

	private int AdjustAmount_;

	[DebuggerNonUserCode]
	public static MessageParser<ClimbTowerAdjustTreasureCardStorePrice> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(48);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int EventId
	{
		get
		{
			return EventId_;
		}
		set
		{
			EventId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AdjustAmount
	{
		get
		{
			return AdjustAmount_;
		}
		set
		{
			AdjustAmount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ClimbTowerAdjustTreasureCardStorePrice()
	{
	}

	[DebuggerNonUserCode]
	public ClimbTowerAdjustTreasureCardStorePrice(ClimbTowerAdjustTreasureCardStorePrice _1)
		: this()
	{
		EventId_ = _1.EventId_;
		AdjustAmount_ = _1.AdjustAmount_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ClimbTowerAdjustTreasureCardStorePrice Clone()
	{
		return new ClimbTowerAdjustTreasureCardStorePrice(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ClimbTowerAdjustTreasureCardStorePrice);
	}

	[DebuggerNonUserCode]
	public bool Equals(ClimbTowerAdjustTreasureCardStorePrice _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (EventId != _1.EventId)
		{
			return false;
		}
		if (AdjustAmount != _1.AdjustAmount)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EventId != 0)
		{
			num ^= EventId.GetHashCode();
		}
		if (AdjustAmount != 0)
		{
			num ^= AdjustAmount.GetHashCode();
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
		if (EventId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(EventId);
		}
		if (AdjustAmount != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(AdjustAmount);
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
		if (EventId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EventId);
		}
		if (AdjustAmount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AdjustAmount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ClimbTowerAdjustTreasureCardStorePrice _1)
	{
		if (_1 != null)
		{
			if (_1.EventId != 0)
			{
				EventId = _1.EventId;
			}
			if (_1.AdjustAmount != 0)
			{
				AdjustAmount = _1.AdjustAmount;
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
				EventId = _1.ReadInt32();
				break;
			case 16u:
				AdjustAmount = _1.ReadInt32();
				break;
			}
		}
	}
}
