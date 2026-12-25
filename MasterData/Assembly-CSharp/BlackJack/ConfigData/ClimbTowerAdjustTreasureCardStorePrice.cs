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
	public ClimbTowerAdjustTreasureCardStorePrice(ClimbTowerAdjustTreasureCardStorePrice p1)
		: this()
	{
		EventId_ = p1.EventId_;
		AdjustAmount_ = p1.AdjustAmount_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ClimbTowerAdjustTreasureCardStorePrice Clone()
	{
		return new ClimbTowerAdjustTreasureCardStorePrice(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ClimbTowerAdjustTreasureCardStorePrice);
	}

	[DebuggerNonUserCode]
	public bool Equals(ClimbTowerAdjustTreasureCardStorePrice p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (EventId != p1.EventId)
		{
			return false;
		}
		if (AdjustAmount != p1.AdjustAmount)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (EventId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(EventId);
		}
		if (AdjustAmount != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(AdjustAmount);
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
	public void MergeFrom(ClimbTowerAdjustTreasureCardStorePrice p1)
	{
		if (p1 != null)
		{
			if (p1.EventId != 0)
			{
				EventId = p1.EventId;
			}
			if (p1.AdjustAmount != 0)
			{
				AdjustAmount = p1.AdjustAmount;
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
				EventId = p1.ReadInt32();
				break;
			case 16u:
				AdjustAmount = p1.ReadInt32();
				break;
			}
		}
	}
}
