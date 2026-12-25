using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ClimbTowerEnterWayPointReq : IMessage<ClimbTowerEnterWayPointReq>, IMessage, IEquatable<ClimbTowerEnterWayPointReq>, IDeepCloneable<ClimbTowerEnterWayPointReq>
{
	private static readonly MessageParser<ClimbTowerEnterWayPointReq> _parser = new MessageParser<ClimbTowerEnterWayPointReq>(() => new ClimbTowerEnterWayPointReq());

	private UnknownFieldSet _unknownFields;

	public const int TowerIdFieldNumber = 1;

	private int TowerId_;

	public const int MoveWayPointIdFieldNumber = 2;

	private int MoveWayPointId_;

	[DebuggerNonUserCode]
	public static MessageParser<ClimbTowerEnterWayPointReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ClimbTowerReflection.Descriptor.MessageTypes.get_Item(2);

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
	public int MoveWayPointId
	{
		get
		{
			return MoveWayPointId_;
		}
		set
		{
			MoveWayPointId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ClimbTowerEnterWayPointReq()
	{
	}

	[DebuggerNonUserCode]
	public ClimbTowerEnterWayPointReq(ClimbTowerEnterWayPointReq p1)
		: this()
	{
		TowerId_ = p1.TowerId_;
		MoveWayPointId_ = p1.MoveWayPointId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ClimbTowerEnterWayPointReq Clone()
	{
		return new ClimbTowerEnterWayPointReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ClimbTowerEnterWayPointReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ClimbTowerEnterWayPointReq p1)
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
		if (MoveWayPointId != p1.MoveWayPointId)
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
		if (MoveWayPointId != 0)
		{
			num ^= MoveWayPointId.GetHashCode();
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
		if (MoveWayPointId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(MoveWayPointId);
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
		if (MoveWayPointId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MoveWayPointId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ClimbTowerEnterWayPointReq p1)
	{
		if (p1 != null)
		{
			if (p1.TowerId != 0)
			{
				TowerId = p1.TowerId;
			}
			if (p1.MoveWayPointId != 0)
			{
				MoveWayPointId = p1.MoveWayPointId;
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
				MoveWayPointId = p1.ReadInt32();
				break;
			}
		}
	}
}
