using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CliqueChallengeCompleteEventReq : IMessage<CliqueChallengeCompleteEventReq>, IMessage, IEquatable<CliqueChallengeCompleteEventReq>, IDeepCloneable<CliqueChallengeCompleteEventReq>
{
	private static readonly MessageParser<CliqueChallengeCompleteEventReq> _parser = new MessageParser<CliqueChallengeCompleteEventReq>(() => new CliqueChallengeCompleteEventReq());

	private UnknownFieldSet _unknownFields;

	public const int EventInfoFieldNumber = 1;

	private ProCliqueChallengeEventInfo EventInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<CliqueChallengeCompleteEventReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CliqueChallengeReflection.Descriptor.MessageTypes.get_Item(11);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProCliqueChallengeEventInfo EventInfo
	{
		get
		{
			return EventInfo_;
		}
		set
		{
			EventInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CliqueChallengeCompleteEventReq()
	{
	}

	[DebuggerNonUserCode]
	public CliqueChallengeCompleteEventReq(CliqueChallengeCompleteEventReq p1)
		: this()
	{
		EventInfo_ = ((p1.EventInfo_ != null) ? p1.EventInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CliqueChallengeCompleteEventReq Clone()
	{
		return new CliqueChallengeCompleteEventReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CliqueChallengeCompleteEventReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CliqueChallengeCompleteEventReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(EventInfo, p1.EventInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EventInfo_ != null)
		{
			num ^= EventInfo.GetHashCode();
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
		if (EventInfo_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(EventInfo);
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
		if (EventInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EventInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CliqueChallengeCompleteEventReq p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.EventInfo_ != null)
		{
			if (EventInfo_ == null)
			{
				EventInfo_ = new ProCliqueChallengeEventInfo();
			}
			EventInfo.MergeFrom(p1.EventInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				continue;
			}
			if (EventInfo_ == null)
			{
				EventInfo_ = new ProCliqueChallengeEventInfo();
			}
			p1.ReadMessage(EventInfo_);
		}
	}
}
