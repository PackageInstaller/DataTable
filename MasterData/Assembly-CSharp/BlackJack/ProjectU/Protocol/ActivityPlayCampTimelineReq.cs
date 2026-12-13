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
	public ActivityPlayCampTimelineReq(ActivityPlayCampTimelineReq _1)
		: this()
	{
		TimelineId_ = _1.TimelineId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ActivityPlayCampTimelineReq Clone()
	{
		return new ActivityPlayCampTimelineReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ActivityPlayCampTimelineReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ActivityPlayCampTimelineReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (TimelineId != _1.TimelineId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (TimelineId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(TimelineId);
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
	public void MergeFrom(ActivityPlayCampTimelineReq _1)
	{
		if (_1 != null)
		{
			if (_1.TimelineId != 0)
			{
				TimelineId = _1.TimelineId;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				TimelineId = _1.ReadInt32();
			}
		}
	}
}
