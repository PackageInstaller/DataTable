using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProRandomEvent : IMessage<ProRandomEvent>, IMessage, IEquatable<ProRandomEvent>, IDeepCloneable<ProRandomEvent>
{
	private static readonly MessageParser<ProRandomEvent> _parser = new MessageParser<ProRandomEvent>(() => new ProRandomEvent());

	private UnknownFieldSet _unknownFields;

	public const int EventIdFieldNumber = 1;

	private int EventId_;

	public const int WayPointIdFieldNumber = 2;

	private int WayPointId_;

	public const int ExpiredTimeFieldNumber = 3;

	private long ExpiredTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ProRandomEvent> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(114);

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
	public long ExpiredTime
	{
		get
		{
			return ExpiredTime_;
		}
		set
		{
			ExpiredTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProRandomEvent()
	{
	}

	[DebuggerNonUserCode]
	public ProRandomEvent(ProRandomEvent _1)
		: this()
	{
		EventId_ = _1.EventId_;
		WayPointId_ = _1.WayPointId_;
		ExpiredTime_ = _1.ExpiredTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRandomEvent Clone()
	{
		return new ProRandomEvent(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProRandomEvent);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRandomEvent _1)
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
		if (WayPointId != _1.WayPointId)
		{
			return false;
		}
		if (ExpiredTime != _1.ExpiredTime)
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
		if (WayPointId != 0)
		{
			num ^= WayPointId.GetHashCode();
		}
		if (ExpiredTime != 0L)
		{
			num ^= ExpiredTime.GetHashCode();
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
		if (WayPointId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(WayPointId);
		}
		if (ExpiredTime != 0L)
		{
			_1.WriteRawTag(24);
			_1.WriteInt64(ExpiredTime);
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
		if (WayPointId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WayPointId);
		}
		if (ExpiredTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ExpiredTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProRandomEvent _1)
	{
		if (_1 != null)
		{
			if (_1.EventId != 0)
			{
				EventId = _1.EventId;
			}
			if (_1.WayPointId != 0)
			{
				WayPointId = _1.WayPointId;
			}
			if (_1.ExpiredTime != 0L)
			{
				ExpiredTime = _1.ExpiredTime;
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
				WayPointId = _1.ReadInt32();
				break;
			case 24u:
				ExpiredTime = _1.ReadInt64();
				break;
			}
		}
	}
}
