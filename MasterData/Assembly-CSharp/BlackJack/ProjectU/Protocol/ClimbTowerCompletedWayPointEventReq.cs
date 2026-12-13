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
	public ClimbTowerCompletedWayPointEventReq(ClimbTowerCompletedWayPointEventReq _1)
		: this()
	{
		TowerId_ = _1.TowerId_;
		EventId_ = _1.EventId_;
		BattleEventParam_ = ((_1.BattleEventParam_ != null) ? _1.BattleEventParam_.Clone() : null);
		ChooseEventParam_ = ((_1.ChooseEventParam_ != null) ? _1.ChooseEventParam_.Clone() : null);
		TreasureCardDropEventParam_ = ((_1.TreasureCardDropEventParam_ != null) ? _1.TreasureCardDropEventParam_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ClimbTowerCompletedWayPointEventReq Clone()
	{
		return new ClimbTowerCompletedWayPointEventReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ClimbTowerCompletedWayPointEventReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ClimbTowerCompletedWayPointEventReq _1)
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
		if (!object.Equals(BattleEventParam, _1.BattleEventParam))
		{
			return false;
		}
		if (!object.Equals(ChooseEventParam, _1.ChooseEventParam))
		{
			return false;
		}
		if (!object.Equals(TreasureCardDropEventParam, _1.TreasureCardDropEventParam))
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
		if (BattleEventParam_ != null)
		{
			_1.WriteRawTag(34);
			_1.WriteMessage(BattleEventParam);
		}
		if (ChooseEventParam_ != null)
		{
			_1.WriteRawTag(42);
			_1.WriteMessage(ChooseEventParam);
		}
		if (TreasureCardDropEventParam_ != null)
		{
			_1.WriteRawTag(50);
			_1.WriteMessage(TreasureCardDropEventParam);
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
	public void MergeFrom(ClimbTowerCompletedWayPointEventReq _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.TowerId != 0)
		{
			TowerId = _1.TowerId;
		}
		if (_1.EventId != 0)
		{
			EventId = _1.EventId;
		}
		if (_1.BattleEventParam_ != null)
		{
			if (BattleEventParam_ == null)
			{
				BattleEventParam_ = new ProClimbTowerBattleEventParam();
			}
			BattleEventParam.MergeFrom(_1.BattleEventParam);
		}
		if (_1.ChooseEventParam_ != null)
		{
			if (ChooseEventParam_ == null)
			{
				ChooseEventParam_ = new ProClimbTowerChooseEventParam();
			}
			ChooseEventParam.MergeFrom(_1.ChooseEventParam);
		}
		if (_1.TreasureCardDropEventParam_ != null)
		{
			if (TreasureCardDropEventParam_ == null)
			{
				TreasureCardDropEventParam_ = new ProClimbTowerTreasureCardDropEventParam();
			}
			TreasureCardDropEventParam.MergeFrom(_1.TreasureCardDropEventParam);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
			case 34u:
				if (BattleEventParam_ == null)
				{
					BattleEventParam_ = new ProClimbTowerBattleEventParam();
				}
				_1.ReadMessage(BattleEventParam_);
				break;
			case 42u:
				if (ChooseEventParam_ == null)
				{
					ChooseEventParam_ = new ProClimbTowerChooseEventParam();
				}
				_1.ReadMessage(ChooseEventParam_);
				break;
			case 50u:
				if (TreasureCardDropEventParam_ == null)
				{
					TreasureCardDropEventParam_ = new ProClimbTowerTreasureCardDropEventParam();
				}
				_1.ReadMessage(TreasureCardDropEventParam_);
				break;
			}
		}
	}
}
