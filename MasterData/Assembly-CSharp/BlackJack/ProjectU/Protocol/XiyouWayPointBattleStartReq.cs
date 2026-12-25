using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class XiyouWayPointBattleStartReq : IMessage<XiyouWayPointBattleStartReq>, IMessage, IEquatable<XiyouWayPointBattleStartReq>, IDeepCloneable<XiyouWayPointBattleStartReq>
{
	private static readonly MessageParser<XiyouWayPointBattleStartReq> _parser = new MessageParser<XiyouWayPointBattleStartReq>(() => new XiyouWayPointBattleStartReq());

	private UnknownFieldSet _unknownFields;

	public const int EventIdFieldNumber = 1;

	private int EventId_;

	[DebuggerNonUserCode]
	public static MessageParser<XiyouWayPointBattleStartReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => XiyouReflection.Descriptor.MessageTypes.get_Item(6);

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
	public XiyouWayPointBattleStartReq()
	{
	}

	[DebuggerNonUserCode]
	public XiyouWayPointBattleStartReq(XiyouWayPointBattleStartReq p1)
		: this()
	{
		EventId_ = p1.EventId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public XiyouWayPointBattleStartReq Clone()
	{
		return new XiyouWayPointBattleStartReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as XiyouWayPointBattleStartReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(XiyouWayPointBattleStartReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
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
		if (EventId != 0)
		{
			p1.WriteRawTag(8);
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
	public void MergeFrom(XiyouWayPointBattleStartReq p1)
	{
		if (p1 != null)
		{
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				EventId = p1.ReadInt32();
			}
		}
	}
}
