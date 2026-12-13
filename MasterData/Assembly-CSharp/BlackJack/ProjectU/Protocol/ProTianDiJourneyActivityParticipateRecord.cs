using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTianDiJourneyActivityParticipateRecord : IMessage<ProTianDiJourneyActivityParticipateRecord>, IMessage, IEquatable<ProTianDiJourneyActivityParticipateRecord>, IDeepCloneable<ProTianDiJourneyActivityParticipateRecord>
{
	private static readonly MessageParser<ProTianDiJourneyActivityParticipateRecord> _parser = new MessageParser<ProTianDiJourneyActivityParticipateRecord>(() => new ProTianDiJourneyActivityParticipateRecord());

	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 1;

	private int ActivityId_;

	public const int LastTimeFieldNumber = 2;

	private long LastTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ProTianDiJourneyActivityParticipateRecord> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TianDiJourneyReflection.Descriptor.MessageTypes.get_Item(1);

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
	public long LastTime
	{
		get
		{
			return LastTime_;
		}
		set
		{
			LastTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTianDiJourneyActivityParticipateRecord()
	{
	}

	[DebuggerNonUserCode]
	public ProTianDiJourneyActivityParticipateRecord(ProTianDiJourneyActivityParticipateRecord _1)
		: this()
	{
		ActivityId_ = _1.ActivityId_;
		LastTime_ = _1.LastTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTianDiJourneyActivityParticipateRecord Clone()
	{
		return new ProTianDiJourneyActivityParticipateRecord(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProTianDiJourneyActivityParticipateRecord);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTianDiJourneyActivityParticipateRecord _1)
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
		if (LastTime != _1.LastTime)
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
		if (LastTime != 0L)
		{
			num ^= LastTime.GetHashCode();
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
		if (LastTime != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteInt64(LastTime);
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
		if (LastTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LastTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTianDiJourneyActivityParticipateRecord _1)
	{
		if (_1 != null)
		{
			if (_1.ActivityId != 0)
			{
				ActivityId = _1.ActivityId;
			}
			if (_1.LastTime != 0L)
			{
				LastTime = _1.LastTime;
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
				LastTime = _1.ReadInt64();
				break;
			}
		}
	}
}
