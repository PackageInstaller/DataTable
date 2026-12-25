using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ClimbTowerCompletedWayPointEventReq : IMessage<ClimbTowerCompletedWayPointEventReq>, IMessage, IEquatable<ClimbTowerCompletedWayPointEventReq>, IDeepCloneable<ClimbTowerCompletedWayPointEventReq>
{
	private static readonly MessageParser<ClimbTowerCompletedWayPointEventReq> _parser = new MessageParser<ClimbTowerCompletedWayPointEventReq>(() => new ClimbTowerCompletedWayPointEventReq());

	private UnknownFieldSet _unknownFields;

	public const int TowerIdFieldNumber = 1;

	private int TowerId_;

	public const int EventIdFieldNumber = 2;

	private int EventId_;

	public const int BattleEventParamFieldNumber = 4;

	private ProClimbTowerBattleEventParam BattleEventParam_;

	public const int ChooseEventParamFieldNumber = 5;

	private ProClimbTowerChooseEventParam ChooseEventParam_;

	public const int TreasureCardDropEventParamFieldNumber = 6;

	private ProClimbTowerTreasureCardDropEventParam TreasureCardDropEventParam_;

	[DebuggerNonUserCode]
	public static MessageParser<ClimbTowerCompletedWayPointEventReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ClimbTowerReflection.Descriptor.MessageTypes.get_Item(19);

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
	public ProClimbTowerBattleEventParam BattleEventParam
	{
		get
		{
			return BattleEventParam_;
		}
		set
		{
			BattleEventParam_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProClimbTowerChooseEventParam ChooseEventParam
	{
		get
		{
			return ChooseEventParam_;
		}
		set
		{
			ChooseEventParam_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProClimbTowerTreasureCardDropEventParam TreasureCardDropEventParam
	{
		get
		{
			return TreasureCardDropEventParam_;
		}
		set
		{
			TreasureCardDropEventParam_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ClimbTowerCompletedWayPointEventReq()
	{
	}

	[DebuggerNonUserCode]
	public ClimbTowerCompletedWayPointEventReq(ClimbTowerCompletedWayPointEventReq p1)
		: this()
	{
		TowerId_ = p1.TowerId_;
		EventId_ = p1.EventId_;
		BattleEventParam_ = ((p1.BattleEventParam_ != null) ? p1.BattleEventParam_.Clone() : null);
		ChooseEventParam_ = ((p1.ChooseEventParam_ != null) ? p1.ChooseEventParam_.Clone() : null);
		TreasureCardDropEventParam_ = ((p1.TreasureCardDropEventParam_ != null) ? p1.TreasureCardDropEventParam_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ClimbTowerCompletedWayPointEventReq Clone()
	{
		return new ClimbTowerCompletedWayPointEventReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ClimbTowerCompletedWayPointEventReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ClimbTowerCompletedWayPointEventReq p1)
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
		if (!object.Equals(BattleEventParam, p1.BattleEventParam))
		{
			return false;
		}
		if (!object.Equals(ChooseEventParam, p1.ChooseEventParam))
		{
			return false;
		}
		if (!object.Equals(TreasureCardDropEventParam, p1.TreasureCardDropEventParam))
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
		if (BattleEventParam_ != null)
		{
			num ^= BattleEventParam.GetHashCode();
		}
		if (ChooseEventParam_ != null)
		{
			num ^= ChooseEventParam.GetHashCode();
		}
		if (TreasureCardDropEventParam_ != null)
		{
			num ^= TreasureCardDropEventParam.GetHashCode();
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
		if (BattleEventParam_ != null)
		{
			p1.WriteRawTag(34);
			p1.WriteMessage(BattleEventParam);
		}
		if (ChooseEventParam_ != null)
		{
			p1.WriteRawTag(42);
			p1.WriteMessage(ChooseEventParam);
		}
		if (TreasureCardDropEventParam_ != null)
		{
			p1.WriteRawTag(50);
			p1.WriteMessage(TreasureCardDropEventParam);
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
		if (BattleEventParam_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BattleEventParam);
		}
		if (ChooseEventParam_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ChooseEventParam);
		}
		if (TreasureCardDropEventParam_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(TreasureCardDropEventParam);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ClimbTowerCompletedWayPointEventReq p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.TowerId != 0)
		{
			TowerId = p1.TowerId;
		}
		if (p1.EventId != 0)
		{
			EventId = p1.EventId;
		}
		if (p1.BattleEventParam_ != null)
		{
			if (BattleEventParam_ == null)
			{
				BattleEventParam_ = new ProClimbTowerBattleEventParam();
			}
			BattleEventParam.MergeFrom(p1.BattleEventParam);
		}
		if (p1.ChooseEventParam_ != null)
		{
			if (ChooseEventParam_ == null)
			{
				ChooseEventParam_ = new ProClimbTowerChooseEventParam();
			}
			ChooseEventParam.MergeFrom(p1.ChooseEventParam);
		}
		if (p1.TreasureCardDropEventParam_ != null)
		{
			if (TreasureCardDropEventParam_ == null)
			{
				TreasureCardDropEventParam_ = new ProClimbTowerTreasureCardDropEventParam();
			}
			TreasureCardDropEventParam.MergeFrom(p1.TreasureCardDropEventParam);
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
				TowerId = p1.ReadInt32();
				break;
			case 16u:
				EventId = p1.ReadInt32();
				break;
			case 34u:
				if (BattleEventParam_ == null)
				{
					BattleEventParam_ = new ProClimbTowerBattleEventParam();
				}
				p1.ReadMessage(BattleEventParam_);
				break;
			case 42u:
				if (ChooseEventParam_ == null)
				{
					ChooseEventParam_ = new ProClimbTowerChooseEventParam();
				}
				p1.ReadMessage(ChooseEventParam_);
				break;
			case 50u:
				if (TreasureCardDropEventParam_ == null)
				{
					TreasureCardDropEventParam_ = new ProClimbTowerTreasureCardDropEventParam();
				}
				p1.ReadMessage(TreasureCardDropEventParam_);
				break;
			}
		}
	}
}
