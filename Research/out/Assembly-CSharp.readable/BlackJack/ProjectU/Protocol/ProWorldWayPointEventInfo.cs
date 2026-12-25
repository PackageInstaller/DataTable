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
	public ProWorldWayPointEventInfo(ProWorldWayPointEventInfo p1)
		: this()
	{
		EventId_ = p1.EventId_;
		LastSelectIndex_ = p1.LastSelectIndex_;
		SelectIndexMask_ = p1.SelectIndexMask_;
		TotalCompletedTimes_ = p1.TotalCompletedTimes_;
		DailyCompletesTimes_ = p1.DailyCompletesTimes_;
		LastCompleteTime_ = p1.LastCompleteTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProWorldWayPointEventInfo Clone()
	{
		return new ProWorldWayPointEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProWorldWayPointEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProWorldWayPointEventInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (EventId != p1.EventId)
		{
			return false;
		}
		if (LastSelectIndex != p1.LastSelectIndex)
		{
			return false;
		}
		if (SelectIndexMask != p1.SelectIndexMask)
		{
			return false;
		}
		if (TotalCompletedTimes != p1.TotalCompletedTimes)
		{
			return false;
		}
		if (DailyCompletesTimes != p1.DailyCompletesTimes)
		{
			return false;
		}
		if (LastCompleteTime != p1.LastCompleteTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (EventId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(EventId);
		}
		if (LastSelectIndex != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(LastSelectIndex);
		}
		if (SelectIndexMask != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(SelectIndexMask);
		}
		if (TotalCompletedTimes != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(TotalCompletedTimes);
		}
		if (DailyCompletesTimes != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(DailyCompletesTimes);
		}
		if (LastCompleteTime != 0L)
		{
			p1.WriteRawTag(48);
			p1.WriteInt64(LastCompleteTime);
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
	public void MergeFrom(ProWorldWayPointEventInfo p1)
	{
		if (p1 != null)
		{
			if (p1.EventId != 0)
			{
				EventId = p1.EventId;
			}
			if (p1.LastSelectIndex != 0)
			{
				LastSelectIndex = p1.LastSelectIndex;
			}
			if (p1.SelectIndexMask != 0)
			{
				SelectIndexMask = p1.SelectIndexMask;
			}
			if (p1.TotalCompletedTimes != 0)
			{
				TotalCompletedTimes = p1.TotalCompletedTimes;
			}
			if (p1.DailyCompletesTimes != 0)
			{
				DailyCompletesTimes = p1.DailyCompletesTimes;
			}
			if (p1.LastCompleteTime != 0L)
			{
				LastCompleteTime = p1.LastCompleteTime;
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
				EventId = p1.ReadInt32();
				break;
			case 16u:
				LastSelectIndex = p1.ReadInt32();
				break;
			case 24u:
				SelectIndexMask = p1.ReadInt32();
				break;
			case 32u:
				TotalCompletedTimes = p1.ReadInt32();
				break;
			case 40u:
				DailyCompletesTimes = p1.ReadInt32();
				break;
			case 48u:
				LastCompleteTime = p1.ReadInt64();
				break;
			}
		}
	}
}
