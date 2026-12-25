using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ActivityPlayCampTimelineAck : IMessage<ActivityPlayCampTimelineAck>, IMessage, IEquatable<ActivityPlayCampTimelineAck>, IDeepCloneable<ActivityPlayCampTimelineAck>
{
	private static readonly MessageParser<ActivityPlayCampTimelineAck> _parser = new MessageParser<ActivityPlayCampTimelineAck>(() => new ActivityPlayCampTimelineAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int TimelineIdFieldNumber = 2;

	private int TimelineId_;

	[DebuggerNonUserCode]
	public static MessageParser<ActivityPlayCampTimelineAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivityCampReflection.Descriptor.MessageTypes.get_Item(5);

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
	public int TimelineId
	{
		get
		{
			return TimelineId_;
		}
		set
		{
			TimelineId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ActivityPlayCampTimelineAck()
	{
	}

	[DebuggerNonUserCode]
	public ActivityPlayCampTimelineAck(ActivityPlayCampTimelineAck p1)
		: this()
	{
		Result_ = p1.Result_;
		TimelineId_ = p1.TimelineId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ActivityPlayCampTimelineAck Clone()
	{
		return new ActivityPlayCampTimelineAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ActivityPlayCampTimelineAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(ActivityPlayCampTimelineAck p1)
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
		if (TimelineId != p1.TimelineId)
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
		if (TimelineId != 0)
		{
			num ^= TimelineId.GetHashCode();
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
		if (TimelineId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(TimelineId);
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
		if (TimelineId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TimelineId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ActivityPlayCampTimelineAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.TimelineId != 0)
			{
				TimelineId = p1.TimelineId;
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				TimelineId = p1.ReadInt32();
				break;
			}
		}
	}
}
