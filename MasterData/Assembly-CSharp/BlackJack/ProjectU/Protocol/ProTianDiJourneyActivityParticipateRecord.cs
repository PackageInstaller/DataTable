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
	public ProTianDiJourneyActivityParticipateRecord(ProTianDiJourneyActivityParticipateRecord p1)
		: this()
	{
		ActivityId_ = p1.ActivityId_;
		LastTime_ = p1.LastTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTianDiJourneyActivityParticipateRecord Clone()
	{
		return new ProTianDiJourneyActivityParticipateRecord(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProTianDiJourneyActivityParticipateRecord);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTianDiJourneyActivityParticipateRecord p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ActivityId != p1.ActivityId)
		{
			return false;
		}
		if (LastTime != p1.LastTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ActivityId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ActivityId);
		}
		if (LastTime != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteInt64(LastTime);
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
	public void MergeFrom(ProTianDiJourneyActivityParticipateRecord p1)
	{
		if (p1 != null)
		{
			if (p1.ActivityId != 0)
			{
				ActivityId = p1.ActivityId;
			}
			if (p1.LastTime != 0L)
			{
				LastTime = p1.LastTime;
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
				ActivityId = p1.ReadInt32();
				break;
			case 16u:
				LastTime = p1.ReadInt64();
				break;
			}
		}
	}
}
