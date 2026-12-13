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
	public CliqueChallengeCompleteEventReq(CliqueChallengeCompleteEventReq _1)
		: this()
	{
		EventInfo_ = ((_1.EventInfo_ != null) ? _1.EventInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CliqueChallengeCompleteEventReq Clone()
	{
		return new CliqueChallengeCompleteEventReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CliqueChallengeCompleteEventReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CliqueChallengeCompleteEventReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(EventInfo, _1.EventInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (EventInfo_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(EventInfo);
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
	public void MergeFrom(CliqueChallengeCompleteEventReq _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.EventInfo_ != null)
		{
			if (EventInfo_ == null)
			{
				EventInfo_ = new ProCliqueChallengeEventInfo();
			}
			EventInfo.MergeFrom(_1.EventInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				continue;
			}
			if (EventInfo_ == null)
			{
				EventInfo_ = new ProCliqueChallengeEventInfo();
			}
			_1.ReadMessage(EventInfo_);
		}
	}
}
