using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProWorldWayPointEventInfo : IMessage<ProWorldWayPointEventInfo>, IMessage, IEquatable<ProWorldWayPointEventInfo>, IDeepCloneable<ProWorldWayPointEventInfo>
{
	private static readonly MessageParser<ProWorldWayPointEventInfo> _parser = new MessageParser<ProWorldWayPointEventInfo>(() => new ProWorldWayPointEventInfo());

	private UnknownFieldSet _unknownFields;

	public const int EventIdFieldNumber = 1;

	private int EventId_;

	public const int LastSelectIndexFieldNumber = 2;

	private int LastSelectIndex_;

	public const int SelectIndexMaskFieldNumber = 3;

	private int SelectIndexMask_;

	public const int TotalCompletedTimesFieldNumber = 4;

	private int TotalCompletedTimes_;

	public const int DailyCompletesTimesFieldNumber = 5;

	private int DailyCompletesTimes_;

	public const int LastCompleteTimeFieldNumber = 6;

	private long LastCompleteTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ProWorldWayPointEventInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => WorldMapReflection.Descriptor.MessageTypes.get_Item(13);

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
	public int LastSelectIndex
	{
		get
		{
			return LastSelectIndex_;
		}
		set
		{
			LastSelectIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SelectIndexMask
	{
		get
		{
			return SelectIndexMask_;
		}
		set
		{
			SelectIndexMask_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TotalCompletedTimes
	{
		get
		{
			return TotalCompletedTimes_;
		}
		set
		{
			TotalCompletedTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DailyCompletesTimes
	{
		get
		{
			return DailyCompletesTimes_;
		}
		set
		{
			DailyCompletesTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long LastCompleteTime
	{
		get
		{
			return LastCompleteTime_;
		}
		set
		{
			LastCompleteTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProWorldWayPointEventInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProWorldWayPointEventInfo(ProWorldWayPointEventInfo _1)
		: this()
	{
		EventId_ = _1.EventId_;
		LastSelectIndex_ = _1.LastSelectIndex_;
		SelectIndexMask_ = _1.SelectIndexMask_;
		TotalCompletedTimes_ = _1.TotalCompletedTimes_;
		DailyCompletesTimes_ = _1.DailyCompletesTimes_;
		LastCompleteTime_ = _1.LastCompleteTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProWorldWayPointEventInfo Clone()
	{
		return new ProWorldWayPointEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProWorldWayPointEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProWorldWayPointEventInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (EventId != _1.EventId)
		{
			return false;
		}
		if (LastSelectIndex != _1.LastSelectIndex)
		{
			return false;
		}
		if (SelectIndexMask != _1.SelectIndexMask)
		{
			return false;
		}
		if (TotalCompletedTimes != _1.TotalCompletedTimes)
		{
			return false;
		}
		if (DailyCompletesTimes != _1.DailyCompletesTimes)
		{
			return false;
		}
		if (LastCompleteTime != _1.LastCompleteTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EventId != 0)
		{
			num ^= EventId.GetHashCode();
		}
		if (LastSelectIndex != 0)
		{
			num ^= LastSelectIndex.GetHashCode();
		}
		if (SelectIndexMask != 0)
		{
			num ^= SelectIndexMask.GetHashCode();
		}
		if (TotalCompletedTimes != 0)
		{
			num ^= TotalCompletedTimes.GetHashCode();
		}
		if (DailyCompletesTimes != 0)
		{
			num ^= DailyCompletesTimes.GetHashCode();
		}
		if (LastCompleteTime != 0L)
		{
			num ^= LastCompleteTime.GetHashCode();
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
		if (EventId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(EventId);
		}
		if (LastSelectIndex != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(LastSelectIndex);
		}
		if (SelectIndexMask != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(SelectIndexMask);
		}
		if (TotalCompletedTimes != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(TotalCompletedTimes);
		}
		if (DailyCompletesTimes != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(DailyCompletesTimes);
		}
		if (LastCompleteTime != 0L)
		{
			_1.WriteRawTag(48);
			_1.WriteInt64(LastCompleteTime);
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
		if (EventId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EventId);
		}
		if (LastSelectIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LastSelectIndex);
		}
		if (SelectIndexMask != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SelectIndexMask);
		}
		if (TotalCompletedTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalCompletedTimes);
		}
		if (DailyCompletesTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DailyCompletesTimes);
		}
		if (LastCompleteTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LastCompleteTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProWorldWayPointEventInfo _1)
	{
		if (_1 != null)
		{
			if (_1.EventId != 0)
			{
				EventId = _1.EventId;
			}
			if (_1.LastSelectIndex != 0)
			{
				LastSelectIndex = _1.LastSelectIndex;
			}
			if (_1.SelectIndexMask != 0)
			{
				SelectIndexMask = _1.SelectIndexMask;
			}
			if (_1.TotalCompletedTimes != 0)
			{
				TotalCompletedTimes = _1.TotalCompletedTimes;
			}
			if (_1.DailyCompletesTimes != 0)
			{
				DailyCompletesTimes = _1.DailyCompletesTimes;
			}
			if (_1.LastCompleteTime != 0L)
			{
				LastCompleteTime = _1.LastCompleteTime;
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
				EventId = _1.ReadInt32();
				break;
			case 16u:
				LastSelectIndex = _1.ReadInt32();
				break;
			case 24u:
				SelectIndexMask = _1.ReadInt32();
				break;
			case 32u:
				TotalCompletedTimes = _1.ReadInt32();
				break;
			case 40u:
				DailyCompletesTimes = _1.ReadInt32();
				break;
			case 48u:
				LastCompleteTime = _1.ReadInt64();
				break;
			}
		}
	}
}
