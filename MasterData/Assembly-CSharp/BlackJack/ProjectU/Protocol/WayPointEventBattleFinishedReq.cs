using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class WayPointEventBattleFinishedReq : IMessage<WayPointEventBattleFinishedReq>, IMessage, IEquatable<WayPointEventBattleFinishedReq>, IDeepCloneable<WayPointEventBattleFinishedReq>
{
	private static readonly MessageParser<WayPointEventBattleFinishedReq> _parser = new MessageParser<WayPointEventBattleFinishedReq>(() => new WayPointEventBattleFinishedReq());

	private UnknownFieldSet _unknownFields;

	public const int WayPointIdFieldNumber = 1;

	private int WayPointId_;

	public const int EventIdFieldNumber = 2;

	private int EventId_;

	public const int SelectIndexFieldNumber = 3;

	private int SelectIndex_;

	public const int BattleRecordFieldNumber = 4;

	private ProBattleRecord BattleRecord_;

	public const int StatisticsInfoFieldNumber = 5;

	private ProBattleStatisticsInfo StatisticsInfo_;

	public const int UseWorldRiftTicketFieldNumber = 6;

	private bool UseWorldRiftTicket_;

	[DebuggerNonUserCode]
	public static MessageParser<WayPointEventBattleFinishedReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => WorldMapReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int WayPointId
	{
		get
		{
			return WayPointId_;
		}
		set
		{
			WayPointId_ = value;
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
	public int SelectIndex
	{
		get
		{
			return SelectIndex_;
		}
		set
		{
			SelectIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBattleRecord BattleRecord
	{
		get
		{
			return BattleRecord_;
		}
		set
		{
			BattleRecord_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBattleStatisticsInfo StatisticsInfo
	{
		get
		{
			return StatisticsInfo_;
		}
		set
		{
			StatisticsInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool UseWorldRiftTicket
	{
		get
		{
			return UseWorldRiftTicket_;
		}
		set
		{
			UseWorldRiftTicket_ = value;
		}
	}

	[DebuggerNonUserCode]
	public WayPointEventBattleFinishedReq()
	{
	}

	[DebuggerNonUserCode]
	public WayPointEventBattleFinishedReq(WayPointEventBattleFinishedReq _1)
		: this()
	{
		WayPointId_ = _1.WayPointId_;
		EventId_ = _1.EventId_;
		SelectIndex_ = _1.SelectIndex_;
		BattleRecord_ = ((_1.BattleRecord_ != null) ? _1.BattleRecord_.Clone() : null);
		StatisticsInfo_ = ((_1.StatisticsInfo_ != null) ? _1.StatisticsInfo_.Clone() : null);
		UseWorldRiftTicket_ = _1.UseWorldRiftTicket_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public WayPointEventBattleFinishedReq Clone()
	{
		return new WayPointEventBattleFinishedReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as WayPointEventBattleFinishedReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(WayPointEventBattleFinishedReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (WayPointId != _1.WayPointId)
		{
			return false;
		}
		if (EventId != _1.EventId)
		{
			return false;
		}
		if (SelectIndex != _1.SelectIndex)
		{
			return false;
		}
		if (!object.Equals(BattleRecord, _1.BattleRecord))
		{
			return false;
		}
		if (!object.Equals(StatisticsInfo, _1.StatisticsInfo))
		{
			return false;
		}
		if (UseWorldRiftTicket != _1.UseWorldRiftTicket)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (WayPointId != 0)
		{
			num ^= WayPointId.GetHashCode();
		}
		if (EventId != 0)
		{
			num ^= EventId.GetHashCode();
		}
		if (SelectIndex != 0)
		{
			num ^= SelectIndex.GetHashCode();
		}
		if (BattleRecord_ != null)
		{
			num ^= BattleRecord.GetHashCode();
		}
		if (StatisticsInfo_ != null)
		{
			num ^= StatisticsInfo.GetHashCode();
		}
		if (UseWorldRiftTicket)
		{
			num ^= UseWorldRiftTicket.GetHashCode();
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
		if (WayPointId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(WayPointId);
		}
		if (EventId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(EventId);
		}
		if (SelectIndex != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(SelectIndex);
		}
		if (BattleRecord_ != null)
		{
			_1.WriteRawTag(34);
			_1.WriteMessage(BattleRecord);
		}
		if (StatisticsInfo_ != null)
		{
			_1.WriteRawTag(42);
			_1.WriteMessage(StatisticsInfo);
		}
		if (UseWorldRiftTicket)
		{
			_1.WriteRawTag(48);
			_1.WriteBool(UseWorldRiftTicket);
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
		if (WayPointId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WayPointId);
		}
		if (EventId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EventId);
		}
		if (SelectIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SelectIndex);
		}
		if (BattleRecord_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BattleRecord);
		}
		if (StatisticsInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(StatisticsInfo);
		}
		if (UseWorldRiftTicket)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(WayPointEventBattleFinishedReq _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.WayPointId != 0)
		{
			WayPointId = _1.WayPointId;
		}
		if (_1.EventId != 0)
		{
			EventId = _1.EventId;
		}
		if (_1.SelectIndex != 0)
		{
			SelectIndex = _1.SelectIndex;
		}
		if (_1.BattleRecord_ != null)
		{
			if (BattleRecord_ == null)
			{
				BattleRecord_ = new ProBattleRecord();
			}
			BattleRecord.MergeFrom(_1.BattleRecord);
		}
		if (_1.StatisticsInfo_ != null)
		{
			if (StatisticsInfo_ == null)
			{
				StatisticsInfo_ = new ProBattleStatisticsInfo();
			}
			StatisticsInfo.MergeFrom(_1.StatisticsInfo);
		}
		if (_1.UseWorldRiftTicket)
		{
			UseWorldRiftTicket = _1.UseWorldRiftTicket;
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
				WayPointId = _1.ReadInt32();
				break;
			case 16u:
				EventId = _1.ReadInt32();
				break;
			case 24u:
				SelectIndex = _1.ReadInt32();
				break;
			case 34u:
				if (BattleRecord_ == null)
				{
					BattleRecord_ = new ProBattleRecord();
				}
				_1.ReadMessage(BattleRecord_);
				break;
			case 42u:
				if (StatisticsInfo_ == null)
				{
					StatisticsInfo_ = new ProBattleStatisticsInfo();
				}
				_1.ReadMessage(StatisticsInfo_);
				break;
			case 48u:
				UseWorldRiftTicket = _1.ReadBool();
				break;
			}
		}
	}
}
