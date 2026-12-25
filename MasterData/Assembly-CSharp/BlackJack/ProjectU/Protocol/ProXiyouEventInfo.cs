using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProXiyouEventInfo : IMessage<ProXiyouEventInfo>, IMessage, IEquatable<ProXiyouEventInfo>, IDeepCloneable<ProXiyouEventInfo>
{
	private static readonly MessageParser<ProXiyouEventInfo> _parser = new MessageParser<ProXiyouEventInfo>(() => new ProXiyouEventInfo());

	private UnknownFieldSet _unknownFields;

	public const int EventIdFieldNumber = 1;

	private int EventId_;

	public const int EventTypeFieldNumber = 2;

	private int EventType_;

	[DebuggerNonUserCode]
	public static MessageParser<ProXiyouEventInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(359);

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
	public int EventType
	{
		get
		{
			return EventType_;
		}
		set
		{
			EventType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProXiyouEventInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProXiyouEventInfo(ProXiyouEventInfo p1)
		: this()
	{
		EventId_ = p1.EventId_;
		EventType_ = p1.EventType_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProXiyouEventInfo Clone()
	{
		return new ProXiyouEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProXiyouEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProXiyouEventInfo p1)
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
		if (EventType != p1.EventType)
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
		if (EventType != 0)
		{
			num ^= EventType.GetHashCode();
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
		if (EventType != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(EventType);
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
		if (EventType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EventType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProXiyouEventInfo p1)
	{
		if (p1 != null)
		{
			if (p1.EventId != 0)
			{
				EventId = p1.EventId;
			}
			if (p1.EventType != 0)
			{
				EventType = p1.EventType;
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
				EventId = p1.ReadInt32();
				break;
			case 16u:
				EventType = p1.ReadInt32();
				break;
			}
		}
	}
}
