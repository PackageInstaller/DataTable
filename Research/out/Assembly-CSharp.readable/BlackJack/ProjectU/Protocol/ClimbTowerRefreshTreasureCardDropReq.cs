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
	public ClimbTowerRefreshTreasureCardDropReq(ClimbTowerRefreshTreasureCardDropReq p1)
		: this()
	{
		TowerId_ = p1.TowerId_;
		EventId_ = p1.EventId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ClimbTowerRefreshTreasureCardDropReq Clone()
	{
		return new ClimbTowerRefreshTreasureCardDropReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ClimbTowerRefreshTreasureCardDropReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ClimbTowerRefreshTreasureCardDropReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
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
		if (TowerId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(TowerId);
		}
		if (EventId != 0)
		{
			p1.WriteRawTag(16);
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
	public void MergeFrom(ClimbTowerRefreshTreasureCardDropReq p1)
	{
		if (p1 != null)
		{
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
				TowerId = p1.ReadInt32();
				break;
			case 16u:
				EventId = p1.ReadInt32();
				break;
			}
		}
	}
}
