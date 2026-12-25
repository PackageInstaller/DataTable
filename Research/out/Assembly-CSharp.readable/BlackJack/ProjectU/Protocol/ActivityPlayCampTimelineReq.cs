using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ActivityPlayCampTimelineReq : IMessage<ActivityPlayCampTimelineReq>, IMessage, IEquatable<ActivityPlayCampTimelineReq>, IDeepCloneable<ActivityPlayCampTimelineReq>
{
	private static readonly MessageParser<ActivityPlayCampTimelineReq> _parser = new MessageParser<ActivityPlayCampTimelineReq>(() => new ActivityPlayCampTimelineReq());

	private UnknownFieldSet _unknownFields;

	public const int TimelineIdFieldNumber = 1;

	private int TimelineId_;

	[DebuggerNonUserCode]
	public static MessageParser<ActivityPlayCampTimelineReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivityCampReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public ActivityPlayCampTimelineReq()
	{
	}

	[DebuggerNonUserCode]
	public ActivityPlayCampTimelineReq(ActivityPlayCampTimelineReq p1)
		: this()
	{
		TimelineId_ = p1.TimelineId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ActivityPlayCampTimelineReq Clone()
	{
		return new ActivityPlayCampTimelineReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ActivityPlayCampTimelineReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ActivityPlayCampTimelineReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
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
		if (TimelineId != 0)
		{
			p1.WriteRawTag(8);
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
	public void MergeFrom(ActivityPlayCampTimelineReq p1)
	{
		if (p1 != null)
		{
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				TimelineId = p1.ReadInt32();
			}
		}
	}
}
