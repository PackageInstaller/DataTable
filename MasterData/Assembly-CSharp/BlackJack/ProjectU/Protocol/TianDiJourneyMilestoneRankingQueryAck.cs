using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TianDiJourneyMilestoneRankingQueryAck : IMessage<TianDiJourneyMilestoneRankingQueryAck>, IMessage, IEquatable<TianDiJourneyMilestoneRankingQueryAck>, IDeepCloneable<TianDiJourneyMilestoneRankingQueryAck>
{
	private static readonly MessageParser<TianDiJourneyMilestoneRankingQueryAck> _parser = new MessageParser<TianDiJourneyMilestoneRankingQueryAck>(() => new TianDiJourneyMilestoneRankingQueryAck());

	private UnknownFieldSet _unknownFields;

	public const int QueryRetListFieldNumber = 1;

	private static readonly FieldCodec<ProTianDiJourneyMilestoneRankQueryItem> _repeated_QueryRetList_codec = FieldCodec.ForMessage(10u, ProTianDiJourneyMilestoneRankQueryItem.Parser);

	private readonly RepeatedField<ProTianDiJourneyMilestoneRankQueryItem> QueryRetList_ = new RepeatedField<ProTianDiJourneyMilestoneRankQueryItem>();

	[DebuggerNonUserCode]
	public static MessageParser<TianDiJourneyMilestoneRankingQueryAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TianDiJourneyReflection.Descriptor.MessageTypes.get_Item(14);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProTianDiJourneyMilestoneRankQueryItem> QueryRetList => QueryRetList_;

	[DebuggerNonUserCode]
	public TianDiJourneyMilestoneRankingQueryAck()
	{
	}

	[DebuggerNonUserCode]
	public TianDiJourneyMilestoneRankingQueryAck(TianDiJourneyMilestoneRankingQueryAck p1)
		: this()
	{
		QueryRetList_ = p1.QueryRetList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TianDiJourneyMilestoneRankingQueryAck Clone()
	{
		return new TianDiJourneyMilestoneRankingQueryAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TianDiJourneyMilestoneRankingQueryAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(TianDiJourneyMilestoneRankingQueryAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!QueryRetList_.Equals(p1.QueryRetList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= QueryRetList_.GetHashCode();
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
		QueryRetList_.WriteTo(p1, _repeated_QueryRetList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += QueryRetList_.CalculateSize(_repeated_QueryRetList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TianDiJourneyMilestoneRankingQueryAck p1)
	{
		if (p1 != null)
		{
			QueryRetList_.Add(p1.QueryRetList_);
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
				QueryRetList_.AddEntriesFrom(p1, _repeated_QueryRetList_codec);
			}
		}
	}
}
