using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ClimbTowerRefreshTreasureCardDropReq : IMessage<ClimbTowerRefreshTreasureCardDropReq>, IMessage, IEquatable<ClimbTowerRefreshTreasureCardDropReq>, IDeepCloneable<ClimbTowerRefreshTreasureCardDropReq>
{
	private static readonly MessageParser<ClimbTowerRefreshTreasureCardDropReq> _parser = new MessageParser<ClimbTowerRefreshTreasureCardDropReq>(() => new ClimbTowerRefreshTreasureCardDropReq());

	private UnknownFieldSet _unknownFields;

	public const int TowerIdFieldNumber = 1;

	private int TowerId_;

	public const int EventIdFieldNumber = 2;

	private int EventId_;

	[DebuggerNonUserCode]
	public static MessageParser<ClimbTowerRefreshTreasureCardDropReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ClimbTowerReflection.Descriptor.MessageTypes.get_Item(10);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public ClimbTowerRefreshTreasureCardDropReq()
	{
	}

	[DebuggerNonUserCode]
	public ClimbTowerRefreshTreasureCardDropReq(ClimbTowerRefreshTreasureCardDropReq _1)
		: this()
	{
		TowerId_ = _1.TowerId_;
		EventId_ = _1.EventId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ClimbTowerRefreshTreasureCardDropReq Clone()
	{
		return new ClimbTowerRefreshTreasureCardDropReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ClimbTowerRefreshTreasureCardDropReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ClimbTowerRefreshTreasureCardDropReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (TowerId != _1.TowerId)
		{
			return false;
		}
		if (EventId != _1.EventId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (TowerId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(TowerId);
		}
		if (EventId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(EventId);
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
	public void MergeFrom(ClimbTowerRefreshTreasureCardDropReq _1)
	{
		if (_1 != null)
		{
			if (_1.TowerId != 0)
			{
				TowerId = _1.TowerId;
			}
			if (_1.EventId != 0)
			{
				EventId = _1.EventId;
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
				TowerId = _1.ReadInt32();
				break;
			case 16u:
				EventId = _1.ReadInt32();
				break;
			}
		}
	}
}
