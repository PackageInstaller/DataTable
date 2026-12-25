using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ClimbTowerBuyTreasureCardAck : IMessage<ClimbTowerBuyTreasureCardAck>, IMessage, IEquatable<ClimbTowerBuyTreasureCardAck>, IDeepCloneable<ClimbTowerBuyTreasureCardAck>
{
	private static readonly MessageParser<ClimbTowerBuyTreasureCardAck> _parser = new MessageParser<ClimbTowerBuyTreasureCardAck>(() => new ClimbTowerBuyTreasureCardAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int StoreItemIdFieldNumber = 2;

	private int StoreItemId_;

	public const int TowerIdFieldNumber = 3;

	private int TowerId_;

	public const int EventIdFieldNumber = 4;

	private int EventId_;

	[DebuggerNonUserCode]
	public static MessageParser<ClimbTowerBuyTreasureCardAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ClimbTowerReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StoreItemId
	{
		get
		{
			return StoreItemId_;
		}
		set
		{
			StoreItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TowerId
	{
		get
		{
			return TowerId_;
		}
		set
		{
			TowerId_ = value;
		}
	}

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
	public ClimbTowerBuyTreasureCardAck()
	{
	}

	[DebuggerNonUserCode]
	public ClimbTowerBuyTreasureCardAck(ClimbTowerBuyTreasureCardAck p1)
		: this()
	{
		Result_ = p1.Result_;
		StoreItemId_ = p1.StoreItemId_;
		TowerId_ = p1.TowerId_;
		EventId_ = p1.EventId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ClimbTowerBuyTreasureCardAck Clone()
	{
		return new ClimbTowerBuyTreasureCardAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ClimbTowerBuyTreasureCardAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(ClimbTowerBuyTreasureCardAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (StoreItemId != p1.StoreItemId)
		{
			return false;
		}
		if (TowerId != p1.TowerId)
		{
			return false;
		}
		if (EventId != p1.EventId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (StoreItemId != 0)
		{
			num ^= StoreItemId.GetHashCode();
		}
		if (TowerId != 0)
		{
			num ^= TowerId.GetHashCode();
		}
		if (EventId != 0)
		{
			num ^= EventId.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (StoreItemId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(StoreItemId);
		}
		if (TowerId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(TowerId);
		}
		if (EventId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(EventId);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (StoreItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StoreItemId);
		}
		if (TowerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TowerId);
		}
		if (EventId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EventId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ClimbTowerBuyTreasureCardAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.StoreItemId != 0)
			{
				StoreItemId = p1.StoreItemId;
			}
			if (p1.TowerId != 0)
			{
				TowerId = p1.TowerId;
			}
			if (p1.EventId != 0)
			{
				EventId = p1.EventId;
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				StoreItemId = p1.ReadInt32();
				break;
			case 24u:
				TowerId = p1.ReadInt32();
				break;
			case 32u:
				EventId = p1.ReadInt32();
				break;
			}
		}
	}
}
