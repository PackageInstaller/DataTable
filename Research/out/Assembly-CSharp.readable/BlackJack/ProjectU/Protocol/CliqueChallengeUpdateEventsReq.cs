using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CliqueChallengeUpdateEventsReq : IMessage<CliqueChallengeUpdateEventsReq>, IMessage, IEquatable<CliqueChallengeUpdateEventsReq>, IDeepCloneable<CliqueChallengeUpdateEventsReq>
{
	private static readonly MessageParser<CliqueChallengeUpdateEventsReq> _parser = new MessageParser<CliqueChallengeUpdateEventsReq>(() => new CliqueChallengeUpdateEventsReq());

	private UnknownFieldSet _unknownFields;

	public const int EventInfoListFieldNumber = 1;

	private static readonly FieldCodec<ProCliqueChallengeEventInfo> _repeated_EventInfoList_codec = FieldCodec.ForMessage(10u, ProCliqueChallengeEventInfo.Parser);

	private readonly RepeatedField<ProCliqueChallengeEventInfo> EventInfoList_ = new RepeatedField<ProCliqueChallengeEventInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<CliqueChallengeUpdateEventsReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CliqueChallengeReflection.Descriptor.MessageTypes.get_Item(13);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProCliqueChallengeEventInfo> EventInfoList => EventInfoList_;

	[DebuggerNonUserCode]
	public CliqueChallengeUpdateEventsReq()
	{
	}

	[DebuggerNonUserCode]
	public CliqueChallengeUpdateEventsReq(CliqueChallengeUpdateEventsReq p1)
		: this()
	{
		EventInfoList_ = p1.EventInfoList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CliqueChallengeUpdateEventsReq Clone()
	{
		return new CliqueChallengeUpdateEventsReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CliqueChallengeUpdateEventsReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CliqueChallengeUpdateEventsReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!EventInfoList_.Equals(p1.EventInfoList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= EventInfoList_.GetHashCode();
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
		EventInfoList_.WriteTo(p1, _repeated_EventInfoList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += EventInfoList_.CalculateSize(_repeated_EventInfoList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CliqueChallengeUpdateEventsReq p1)
	{
		if (p1 != null)
		{
			EventInfoList_.Add(p1.EventInfoList_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
			}
			else
			{
				EventInfoList_.AddEntriesFrom(p1, _repeated_EventInfoList_codec);
			}
		}
	}
}
