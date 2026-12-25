using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ClimbTowerEnterWayPointAck : IMessage<ClimbTowerEnterWayPointAck>, IMessage, IEquatable<ClimbTowerEnterWayPointAck>, IDeepCloneable<ClimbTowerEnterWayPointAck>
{
	private static readonly MessageParser<ClimbTowerEnterWayPointAck> _parser = new MessageParser<ClimbTowerEnterWayPointAck>(() => new ClimbTowerEnterWayPointAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int TowerIdFieldNumber = 2;

	private int TowerId_;

	public const int MoveWayPointIdFieldNumber = 3;

	private int MoveWayPointId_;

	public const int CurrEventInfoFieldNumber = 4;

	private ProClimbTowerEventInfo CurrEventInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ClimbTowerEnterWayPointAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ClimbTowerReflection.Descriptor.MessageTypes.get_Item(3);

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
	public ProClimbTowerEventInfo CurrEventInfo
	{
		get
		{
			return CurrEventInfo_;
		}
		set
		{
			CurrEventInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ClimbTowerEnterWayPointAck()
	{
	}

	[DebuggerNonUserCode]
	public ClimbTowerEnterWayPointAck(ClimbTowerEnterWayPointAck p1)
		: this()
	{
		Result_ = p1.Result_;
		TowerId_ = p1.TowerId_;
		MoveWayPointId_ = p1.MoveWayPointId_;
		CurrEventInfo_ = ((p1.CurrEventInfo_ != null) ? p1.CurrEventInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ClimbTowerEnterWayPointAck Clone()
	{
		return new ClimbTowerEnterWayPointAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ClimbTowerEnterWayPointAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(ClimbTowerEnterWayPointAck p1)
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
		if (TowerId != p1.TowerId)
		{
			return false;
		}
		if (MoveWayPointId != p1.MoveWayPointId)
		{
			return false;
		}
		if (!object.Equals(CurrEventInfo, p1.CurrEventInfo))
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
		if (TowerId != 0)
		{
			num ^= TowerId.GetHashCode();
		}
		if (MoveWayPointId != 0)
		{
			num ^= MoveWayPointId.GetHashCode();
		}
		if (CurrEventInfo_ != null)
		{
			num ^= CurrEventInfo.GetHashCode();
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
		if (TowerId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(TowerId);
		}
		if (MoveWayPointId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(MoveWayPointId);
		}
		if (CurrEventInfo_ != null)
		{
			p1.WriteRawTag(34);
			p1.WriteMessage(CurrEventInfo);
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
		if (TowerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TowerId);
		}
		if (MoveWayPointId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MoveWayPointId);
		}
		if (CurrEventInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CurrEventInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ClimbTowerEnterWayPointAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.TowerId != 0)
		{
			TowerId = p1.TowerId;
		}
		if (p1.MoveWayPointId != 0)
		{
			MoveWayPointId = p1.MoveWayPointId;
		}
		if (p1.CurrEventInfo_ != null)
		{
			if (CurrEventInfo_ == null)
			{
				CurrEventInfo_ = new ProClimbTowerEventInfo();
			}
			CurrEventInfo.MergeFrom(p1.CurrEventInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				TowerId = p1.ReadInt32();
				break;
			case 24u:
				MoveWayPointId = p1.ReadInt32();
				break;
			case 34u:
				if (CurrEventInfo_ == null)
				{
					CurrEventInfo_ = new ProClimbTowerEventInfo();
				}
				p1.ReadMessage(CurrEventInfo_);
				break;
			}
		}
	}
}
