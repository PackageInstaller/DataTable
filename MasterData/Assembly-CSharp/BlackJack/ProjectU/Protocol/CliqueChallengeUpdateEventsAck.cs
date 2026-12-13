using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CliqueChallengeUpdateEventsAck : IMessage<CliqueChallengeUpdateEventsAck>, IMessage, IEquatable<CliqueChallengeUpdateEventsAck>, IDeepCloneable<CliqueChallengeUpdateEventsAck>
{
	private static readonly MessageParser<CliqueChallengeUpdateEventsAck> _parser = new MessageParser<CliqueChallengeUpdateEventsAck>(() => new CliqueChallengeUpdateEventsAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int EventInfoListFieldNumber = 2;

	private static readonly FieldCodec<ProCliqueChallengeEventInfo> _repeated_EventInfoList_codec = FieldCodec.ForMessage(18u, ProCliqueChallengeEventInfo.Parser);

	private readonly RepeatedField<ProCliqueChallengeEventInfo> EventInfoList_ = new RepeatedField<ProCliqueChallengeEventInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<CliqueChallengeUpdateEventsAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CliqueChallengeReflection.Descriptor.MessageTypes.get_Item(14);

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
	public RepeatedField<ProCliqueChallengeEventInfo> EventInfoList => EventInfoList_;

	[DebuggerNonUserCode]
	public CliqueChallengeUpdateEventsAck()
	{
	}

	[DebuggerNonUserCode]
	public CliqueChallengeUpdateEventsAck(CliqueChallengeUpdateEventsAck _1)
		: this()
	{
		Result_ = _1.Result_;
		EventInfoList_ = _1.EventInfoList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CliqueChallengeUpdateEventsAck Clone()
	{
		return new CliqueChallengeUpdateEventsAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CliqueChallengeUpdateEventsAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(CliqueChallengeUpdateEventsAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (!EventInfoList_.Equals(_1.EventInfoList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		EventInfoList_.WriteTo(_1, _repeated_EventInfoList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
		num += EventInfoList_.CalculateSize(_repeated_EventInfoList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CliqueChallengeUpdateEventsAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			EventInfoList_.Add(_1.EventInfoList_);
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
				Result = _1.ReadInt32();
				break;
			case 18u:
				EventInfoList_.AddEntriesFrom(_1, _repeated_EventInfoList_codec);
				break;
			}
		}
	}
}
