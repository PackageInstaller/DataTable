using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class WayPointEventStartReq : IMessage<WayPointEventStartReq>, IMessage, IEquatable<WayPointEventStartReq>, IDeepCloneable<WayPointEventStartReq>
{
	private static readonly MessageParser<WayPointEventStartReq> _parser = new MessageParser<WayPointEventStartReq>(() => new WayPointEventStartReq());

	private UnknownFieldSet _unknownFields;

	public const int WayPointIdFieldNumber = 1;

	private int WayPointId_;

	public const int EventIdFieldNumber = 2;

	private int EventId_;

	public const int SelectIndexFieldNumber = 3;

	private int SelectIndex_;

	[DebuggerNonUserCode]
	public static MessageParser<WayPointEventStartReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => WorldMapReflection.Descriptor.MessageTypes.get_Item(2);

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
	public WayPointEventStartReq()
	{
	}

	[DebuggerNonUserCode]
	public WayPointEventStartReq(WayPointEventStartReq p1)
		: this()
	{
		WayPointId_ = p1.WayPointId_;
		EventId_ = p1.EventId_;
		SelectIndex_ = p1.SelectIndex_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public WayPointEventStartReq Clone()
	{
		return new WayPointEventStartReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as WayPointEventStartReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(WayPointEventStartReq p1)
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
		if (SelectIndex != p1.SelectIndex)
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
		if (SelectIndex != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(SelectIndex);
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
	public void MergeFrom(WayPointEventStartReq p1)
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
			if (p1.SelectIndex != 0)
			{
				SelectIndex = p1.SelectIndex;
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
			case 24u:
				SelectIndex = p1.ReadInt32();
				break;
			}
		}
	}
}
