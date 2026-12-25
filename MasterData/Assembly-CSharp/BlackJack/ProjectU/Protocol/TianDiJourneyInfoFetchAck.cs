using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TianDiJourneyInfoFetchAck : IMessage<TianDiJourneyInfoFetchAck>, IMessage, IEquatable<TianDiJourneyInfoFetchAck>, IDeepCloneable<TianDiJourneyInfoFetchAck>
{
	private static readonly MessageParser<TianDiJourneyInfoFetchAck> _parser = new MessageParser<TianDiJourneyInfoFetchAck>(() => new TianDiJourneyInfoFetchAck());

	private UnknownFieldSet _unknownFields;

	public const int AbyssChallengeHardItemsFieldNumber = 1;

	private static readonly FieldCodec<ProTianDiJourneyAbyssChallengeHardItem> _repeated_AbyssChallengeHardItems_codec = FieldCodec.ForMessage(10u, ProTianDiJourneyAbyssChallengeHardItem.Parser);

	private readonly RepeatedField<ProTianDiJourneyAbyssChallengeHardItem> AbyssChallengeHardItems_ = new RepeatedField<ProTianDiJourneyAbyssChallengeHardItem>();

	[DebuggerNonUserCode]
	public static MessageParser<TianDiJourneyInfoFetchAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TianDiJourneyReflection.Descriptor.MessageTypes.get_Item(16);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProTianDiJourneyAbyssChallengeHardItem> AbyssChallengeHardItems => AbyssChallengeHardItems_;

	[DebuggerNonUserCode]
	public TianDiJourneyInfoFetchAck()
	{
	}

	[DebuggerNonUserCode]
	public TianDiJourneyInfoFetchAck(TianDiJourneyInfoFetchAck p1)
		: this()
	{
		AbyssChallengeHardItems_ = p1.AbyssChallengeHardItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TianDiJourneyInfoFetchAck Clone()
	{
		return new TianDiJourneyInfoFetchAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TianDiJourneyInfoFetchAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(TianDiJourneyInfoFetchAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!AbyssChallengeHardItems_.Equals(p1.AbyssChallengeHardItems_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= AbyssChallengeHardItems_.GetHashCode();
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
		AbyssChallengeHardItems_.WriteTo(p1, _repeated_AbyssChallengeHardItems_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += AbyssChallengeHardItems_.CalculateSize(_repeated_AbyssChallengeHardItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TianDiJourneyInfoFetchAck p1)
	{
		if (p1 != null)
		{
			AbyssChallengeHardItems_.Add(p1.AbyssChallengeHardItems_);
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
				AbyssChallengeHardItems_.AddEntriesFrom(p1, _repeated_AbyssChallengeHardItems_codec);
			}
		}
	}
}
