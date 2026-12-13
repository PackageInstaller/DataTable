using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTianDiJourneyActivityHistory : IMessage<ProTianDiJourneyActivityHistory>, IMessage, IEquatable<ProTianDiJourneyActivityHistory>, IDeepCloneable<ProTianDiJourneyActivityHistory>
{
	private static readonly MessageParser<ProTianDiJourneyActivityHistory> _parser = new MessageParser<ProTianDiJourneyActivityHistory>(() => new ProTianDiJourneyActivityHistory());

	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 1;

	private int ActivityId_;

	public const int StartTimeFieldNumber = 2;

	private long StartTime_;

	public const int EndTimeFieldNumber = 3;

	private long EndTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ProTianDiJourneyActivityHistory> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TianDiJourneyReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ActivityId
	{
		get
		{
			return ActivityId_;
		}
		set
		{
			ActivityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long StartTime
	{
		get
		{
			return StartTime_;
		}
		set
		{
			StartTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long EndTime
	{
		get
		{
			return EndTime_;
		}
		set
		{
			EndTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTianDiJourneyActivityHistory()
	{
	}

	[DebuggerNonUserCode]
	public ProTianDiJourneyActivityHistory(ProTianDiJourneyActivityHistory _1)
		: this()
	{
		ActivityId_ = _1.ActivityId_;
		StartTime_ = _1.StartTime_;
		EndTime_ = _1.EndTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTianDiJourneyActivityHistory Clone()
	{
		return new ProTianDiJourneyActivityHistory(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProTianDiJourneyActivityHistory);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTianDiJourneyActivityHistory _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ActivityId != _1.ActivityId)
		{
			return false;
		}
		if (StartTime != _1.StartTime)
		{
			return false;
		}
		if (EndTime != _1.EndTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (StartTime != 0L)
		{
			num ^= StartTime.GetHashCode();
		}
		if (EndTime != 0L)
		{
			num ^= EndTime.GetHashCode();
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
		if (ActivityId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(ActivityId);
		}
		if (StartTime != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteInt64(StartTime);
		}
		if (EndTime != 0L)
		{
			_1.WriteRawTag(24);
			_1.WriteInt64(EndTime);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (StartTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(StartTime);
		}
		if (EndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTianDiJourneyActivityHistory _1)
	{
		if (_1 != null)
		{
			if (_1.ActivityId != 0)
			{
				ActivityId = _1.ActivityId;
			}
			if (_1.StartTime != 0L)
			{
				StartTime = _1.StartTime;
			}
			if (_1.EndTime != 0L)
			{
				EndTime = _1.EndTime;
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
				ActivityId = _1.ReadInt32();
				break;
			case 16u:
				StartTime = _1.ReadInt64();
				break;
			case 24u:
				EndTime = _1.ReadInt64();
				break;
			}
		}
	}
}
