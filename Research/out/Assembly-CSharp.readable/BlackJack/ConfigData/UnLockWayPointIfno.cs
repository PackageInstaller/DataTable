using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class UnLockWayPointIfno : IMessage<UnLockWayPointIfno>, IMessage, IEquatable<UnLockWayPointIfno>, IDeepCloneable<UnLockWayPointIfno>
{
	private static readonly MessageParser<UnLockWayPointIfno> _parser = new MessageParser<UnLockWayPointIfno>(() => new UnLockWayPointIfno());

	private UnknownFieldSet _unknownFields;

	public const int WayPointIdFieldNumber = 1;

	private int WayPointId_;

	public const int EventIdFieldNumber = 2;

	private int EventId_;

	[DebuggerNonUserCode]
	public static MessageParser<UnLockWayPointIfno> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(231);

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
	public UnLockWayPointIfno()
	{
	}

	[DebuggerNonUserCode]
	public UnLockWayPointIfno(UnLockWayPointIfno p1)
		: this()
	{
		WayPointId_ = p1.WayPointId_;
		EventId_ = p1.EventId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public UnLockWayPointIfno Clone()
	{
		return new UnLockWayPointIfno(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as UnLockWayPointIfno);
	}

	[DebuggerNonUserCode]
	public bool Equals(UnLockWayPointIfno p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (WayPointId != p1.WayPointId)
		{
			return false;
		}
		if (EventId != p1.EventId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
		if (WayPointId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(WayPointId);
		}
		if (EventId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(EventId);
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
		if (WayPointId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WayPointId);
		}
		if (EventId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EventId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UnLockWayPointIfno p1)
	{
		if (p1 != null)
		{
			if (p1.WayPointId != 0)
			{
				WayPointId = p1.WayPointId;
			}
			if (p1.EventId != 0)
			{
				EventId = p1.EventId;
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
				WayPointId = p1.ReadInt32();
				break;
			case 16u:
				EventId = p1.ReadInt32();
				break;
			}
		}
	}
}
