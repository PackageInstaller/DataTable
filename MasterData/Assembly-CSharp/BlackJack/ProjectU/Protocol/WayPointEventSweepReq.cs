using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class WayPointEventSweepReq : IMessage<WayPointEventSweepReq>, IMessage, IEquatable<WayPointEventSweepReq>, IDeepCloneable<WayPointEventSweepReq>
{
	private static readonly MessageParser<WayPointEventSweepReq> _parser = new MessageParser<WayPointEventSweepReq>(() => new WayPointEventSweepReq());

	private UnknownFieldSet _unknownFields;

	public const int WayPointIdFieldNumber = 1;

	private int WayPointId_;

	public const int EventIdFieldNumber = 2;

	private int EventId_;

	public const int SelectIndexFieldNumber = 3;

	private int SelectIndex_;

	[DebuggerNonUserCode]
	public static MessageParser<WayPointEventSweepReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => WorldMapReflection.Descriptor.MessageTypes.get_Item(14);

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
	public int SelectIndex
	{
		get
		{
			return SelectIndex_;
		}
		set
		{
			SelectIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public WayPointEventSweepReq()
	{
	}

	[DebuggerNonUserCode]
	public WayPointEventSweepReq(WayPointEventSweepReq _1)
		: this()
	{
		WayPointId_ = _1.WayPointId_;
		EventId_ = _1.EventId_;
		SelectIndex_ = _1.SelectIndex_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public WayPointEventSweepReq Clone()
	{
		return new WayPointEventSweepReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as WayPointEventSweepReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(WayPointEventSweepReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (WayPointId != _1.WayPointId)
		{
			return false;
		}
		if (EventId != _1.EventId)
		{
			return false;
		}
		if (SelectIndex != _1.SelectIndex)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
		if (SelectIndex != 0)
		{
			num ^= SelectIndex.GetHashCode();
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
		if (WayPointId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(WayPointId);
		}
		if (EventId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(EventId);
		}
		if (SelectIndex != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(SelectIndex);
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
		if (WayPointId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WayPointId);
		}
		if (EventId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EventId);
		}
		if (SelectIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SelectIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(WayPointEventSweepReq _1)
	{
		if (_1 != null)
		{
			if (_1.WayPointId != 0)
			{
				WayPointId = _1.WayPointId;
			}
			if (_1.EventId != 0)
			{
				EventId = _1.EventId;
			}
			if (_1.SelectIndex != 0)
			{
				SelectIndex = _1.SelectIndex;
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
				WayPointId = _1.ReadInt32();
				break;
			case 16u:
				EventId = _1.ReadInt32();
				break;
			case 24u:
				SelectIndex = _1.ReadInt32();
				break;
			}
		}
	}
}
