using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CliqueChallengeCompleteEventAck : IMessage<CliqueChallengeCompleteEventAck>, IMessage, IEquatable<CliqueChallengeCompleteEventAck>, IDeepCloneable<CliqueChallengeCompleteEventAck>
{
	private static readonly MessageParser<CliqueChallengeCompleteEventAck> _parser = new MessageParser<CliqueChallengeCompleteEventAck>(() => new CliqueChallengeCompleteEventAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int EventInfoFieldNumber = 2;

	private ProCliqueChallengeEventInfo EventInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<CliqueChallengeCompleteEventAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CliqueChallengeReflection.Descriptor.MessageTypes.get_Item(12);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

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
	public CliqueChallengeCompleteEventAck()
	{
	}

	[DebuggerNonUserCode]
	public CliqueChallengeCompleteEventAck(CliqueChallengeCompleteEventAck p1)
		: this()
	{
		Result_ = p1.Result_;
		EventInfo_ = ((p1.EventInfo_ != null) ? p1.EventInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CliqueChallengeCompleteEventAck Clone()
	{
		return new CliqueChallengeCompleteEventAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CliqueChallengeCompleteEventAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(CliqueChallengeCompleteEventAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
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
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (EventInfo_ != null)
		{
			p1.WriteRawTag(18);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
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
	public void MergeFrom(CliqueChallengeCompleteEventAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				Result = p1.ReadInt32();
				break;
			case 18u:
				if (EventInfo_ == null)
				{
					EventInfo_ = new ProCliqueChallengeEventInfo();
				}
				p1.ReadMessage(EventInfo_);
				break;
			}
		}
	}
}
