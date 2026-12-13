using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ClimbTowerCompletedWayPointEventAck : IMessage<ClimbTowerCompletedWayPointEventAck>, IMessage, IEquatable<ClimbTowerCompletedWayPointEventAck>, IDeepCloneable<ClimbTowerCompletedWayPointEventAck>
{
	private static readonly MessageParser<ClimbTowerCompletedWayPointEventAck> _parser = new MessageParser<ClimbTowerCompletedWayPointEventAck>(() => new ClimbTowerCompletedWayPointEventAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int TowerIdFieldNumber = 2;

	private int TowerId_;

	public const int EventIdFieldNumber = 3;

	private int EventId_;

	public const int NewEventInfoFieldNumber = 5;

	private ProClimbTowerEventInfo NewEventInfo_;

	public const int BattleEventResultFieldNumber = 6;

	private ProClimbTowerBattleEventResult BattleEventResult_;

	public const int TreaureBoxEventResultFieldNumber = 7;

	private ProClimbTowerTreaureBoxEventResult TreaureBoxEventResult_;

	public const int TreasureCardDropEventResultFieldNumber = 8;

	private ProClimbTowerTreasureCardDropEventResult TreasureCardDropEventResult_;

	public const int ChooseEventResultFieldNumber = 9;

	private ProClimbTowerChooseEventResult ChooseEventResult_;

	public const int NextFloorWayPointInitInfosFieldNumber = 10;

	private static readonly FieldCodec<ProClimbTowerWayPointInitInfo> _repeated_NextFloorWayPointInitInfos_codec = FieldCodec.ForMessage(82u, ProClimbTowerWayPointInitInfo.Parser);

	private readonly RepeatedField<ProClimbTowerWayPointInitInfo> NextFloorWayPointInitInfos_ = new RepeatedField<ProClimbTowerWayPointInitInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ClimbTowerCompletedWayPointEventAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ClimbTowerReflection.Descriptor.MessageTypes.get_Item(20);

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
	public ProClimbTowerEventInfo NewEventInfo
	{
		get
		{
			return NewEventInfo_;
		}
		set
		{
			NewEventInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProClimbTowerBattleEventResult BattleEventResult
	{
		get
		{
			return BattleEventResult_;
		}
		set
		{
			BattleEventResult_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProClimbTowerTreaureBoxEventResult TreaureBoxEventResult
	{
		get
		{
			return TreaureBoxEventResult_;
		}
		set
		{
			TreaureBoxEventResult_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProClimbTowerTreasureCardDropEventResult TreasureCardDropEventResult
	{
		get
		{
			return TreasureCardDropEventResult_;
		}
		set
		{
			TreasureCardDropEventResult_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProClimbTowerChooseEventResult ChooseEventResult
	{
		get
		{
			return ChooseEventResult_;
		}
		set
		{
			ChooseEventResult_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProClimbTowerWayPointInitInfo> NextFloorWayPointInitInfos => NextFloorWayPointInitInfos_;

	[DebuggerNonUserCode]
	public ClimbTowerCompletedWayPointEventAck()
	{
	}

	[DebuggerNonUserCode]
	public ClimbTowerCompletedWayPointEventAck(ClimbTowerCompletedWayPointEventAck _1)
		: this()
	{
		Result_ = _1.Result_;
		TowerId_ = _1.TowerId_;
		EventId_ = _1.EventId_;
		NewEventInfo_ = ((_1.NewEventInfo_ != null) ? _1.NewEventInfo_.Clone() : null);
		BattleEventResult_ = ((_1.BattleEventResult_ != null) ? _1.BattleEventResult_.Clone() : null);
		TreaureBoxEventResult_ = ((_1.TreaureBoxEventResult_ != null) ? _1.TreaureBoxEventResult_.Clone() : null);
		TreasureCardDropEventResult_ = ((_1.TreasureCardDropEventResult_ != null) ? _1.TreasureCardDropEventResult_.Clone() : null);
		ChooseEventResult_ = ((_1.ChooseEventResult_ != null) ? _1.ChooseEventResult_.Clone() : null);
		NextFloorWayPointInitInfos_ = _1.NextFloorWayPointInitInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ClimbTowerCompletedWayPointEventAck Clone()
	{
		return new ClimbTowerCompletedWayPointEventAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ClimbTowerCompletedWayPointEventAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(ClimbTowerCompletedWayPointEventAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (TowerId != _1.TowerId)
		{
			return false;
		}
		if (EventId != _1.EventId)
		{
			return false;
		}
		if (!object.Equals(NewEventInfo, _1.NewEventInfo))
		{
			return false;
		}
		if (!object.Equals(BattleEventResult, _1.BattleEventResult))
		{
			return false;
		}
		if (!object.Equals(TreaureBoxEventResult, _1.TreaureBoxEventResult))
		{
			return false;
		}
		if (!object.Equals(TreasureCardDropEventResult, _1.TreasureCardDropEventResult))
		{
			return false;
		}
		if (!object.Equals(ChooseEventResult, _1.ChooseEventResult))
		{
			return false;
		}
		if (!NextFloorWayPointInitInfos_.Equals(_1.NextFloorWayPointInitInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
		if (EventId != 0)
		{
			num ^= EventId.GetHashCode();
		}
		if (NewEventInfo_ != null)
		{
			num ^= NewEventInfo.GetHashCode();
		}
		if (BattleEventResult_ != null)
		{
			num ^= BattleEventResult.GetHashCode();
		}
		if (TreaureBoxEventResult_ != null)
		{
			num ^= TreaureBoxEventResult.GetHashCode();
		}
		if (TreasureCardDropEventResult_ != null)
		{
			num ^= TreasureCardDropEventResult.GetHashCode();
		}
		if (ChooseEventResult_ != null)
		{
			num ^= ChooseEventResult.GetHashCode();
		}
		num ^= NextFloorWayPointInitInfos_.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (TowerId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(TowerId);
		}
		if (EventId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(EventId);
		}
		if (NewEventInfo_ != null)
		{
			_1.WriteRawTag(42);
			_1.WriteMessage(NewEventInfo);
		}
		if (BattleEventResult_ != null)
		{
			_1.WriteRawTag(50);
			_1.WriteMessage(BattleEventResult);
		}
		if (TreaureBoxEventResult_ != null)
		{
			_1.WriteRawTag(58);
			_1.WriteMessage(TreaureBoxEventResult);
		}
		if (TreasureCardDropEventResult_ != null)
		{
			_1.WriteRawTag(66);
			_1.WriteMessage(TreasureCardDropEventResult);
		}
		if (ChooseEventResult_ != null)
		{
			_1.WriteRawTag(74);
			_1.WriteMessage(ChooseEventResult);
		}
		NextFloorWayPointInitInfos_.WriteTo(_1, _repeated_NextFloorWayPointInitInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
		if (EventId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EventId);
		}
		if (NewEventInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NewEventInfo);
		}
		if (BattleEventResult_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BattleEventResult);
		}
		if (TreaureBoxEventResult_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(TreaureBoxEventResult);
		}
		if (TreasureCardDropEventResult_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(TreasureCardDropEventResult);
		}
		if (ChooseEventResult_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ChooseEventResult);
		}
		num += NextFloorWayPointInitInfos_.CalculateSize(_repeated_NextFloorWayPointInitInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ClimbTowerCompletedWayPointEventAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.TowerId != 0)
		{
			TowerId = _1.TowerId;
		}
		if (_1.EventId != 0)
		{
			EventId = _1.EventId;
		}
		if (_1.NewEventInfo_ != null)
		{
			if (NewEventInfo_ == null)
			{
				NewEventInfo_ = new ProClimbTowerEventInfo();
			}
			NewEventInfo.MergeFrom(_1.NewEventInfo);
		}
		if (_1.BattleEventResult_ != null)
		{
			if (BattleEventResult_ == null)
			{
				BattleEventResult_ = new ProClimbTowerBattleEventResult();
			}
			BattleEventResult.MergeFrom(_1.BattleEventResult);
		}
		if (_1.TreaureBoxEventResult_ != null)
		{
			if (TreaureBoxEventResult_ == null)
			{
				TreaureBoxEventResult_ = new ProClimbTowerTreaureBoxEventResult();
			}
			TreaureBoxEventResult.MergeFrom(_1.TreaureBoxEventResult);
		}
		if (_1.TreasureCardDropEventResult_ != null)
		{
			if (TreasureCardDropEventResult_ == null)
			{
				TreasureCardDropEventResult_ = new ProClimbTowerTreasureCardDropEventResult();
			}
			TreasureCardDropEventResult.MergeFrom(_1.TreasureCardDropEventResult);
		}
		if (_1.ChooseEventResult_ != null)
		{
			if (ChooseEventResult_ == null)
			{
				ChooseEventResult_ = new ProClimbTowerChooseEventResult();
			}
			ChooseEventResult.MergeFrom(_1.ChooseEventResult);
		}
		NextFloorWayPointInitInfos_.Add(_1.NextFloorWayPointInitInfos_);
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				TowerId = _1.ReadInt32();
				break;
			case 24u:
				EventId = _1.ReadInt32();
				break;
			case 42u:
				if (NewEventInfo_ == null)
				{
					NewEventInfo_ = new ProClimbTowerEventInfo();
				}
				_1.ReadMessage(NewEventInfo_);
				break;
			case 50u:
				if (BattleEventResult_ == null)
				{
					BattleEventResult_ = new ProClimbTowerBattleEventResult();
				}
				_1.ReadMessage(BattleEventResult_);
				break;
			case 58u:
				if (TreaureBoxEventResult_ == null)
				{
					TreaureBoxEventResult_ = new ProClimbTowerTreaureBoxEventResult();
				}
				_1.ReadMessage(TreaureBoxEventResult_);
				break;
			case 66u:
				if (TreasureCardDropEventResult_ == null)
				{
					TreasureCardDropEventResult_ = new ProClimbTowerTreasureCardDropEventResult();
				}
				_1.ReadMessage(TreasureCardDropEventResult_);
				break;
			case 74u:
				if (ChooseEventResult_ == null)
				{
					ChooseEventResult_ = new ProClimbTowerChooseEventResult();
				}
				_1.ReadMessage(ChooseEventResult_);
				break;
			case 82u:
				NextFloorWayPointInitInfos_.AddEntriesFrom(_1, _repeated_NextFloorWayPointInitInfos_codec);
				break;
			}
		}
	}
}
