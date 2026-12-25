using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTianDiJourneyMilestoneOfPeakArenaPlayoff : IMessage<ProTianDiJourneyMilestoneOfPeakArenaPlayoff>, IMessage, IEquatable<ProTianDiJourneyMilestoneOfPeakArenaPlayoff>, IDeepCloneable<ProTianDiJourneyMilestoneOfPeakArenaPlayoff>
{
	private static readonly MessageParser<ProTianDiJourneyMilestoneOfPeakArenaPlayoff> _parser = new MessageParser<ProTianDiJourneyMilestoneOfPeakArenaPlayoff>(() => new ProTianDiJourneyMilestoneOfPeakArenaPlayoff());

	private UnknownFieldSet _unknownFields;

	public const int RankFieldNumber = 1;

	private int Rank_;

	[DebuggerNonUserCode]
	public static MessageParser<ProTianDiJourneyMilestoneOfPeakArenaPlayoff> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TianDiJourneyReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Rank
	{
		get
		{
			return Rank_;
		}
		set
		{
			Rank_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTianDiJourneyMilestoneOfPeakArenaPlayoff()
	{
	}

	[DebuggerNonUserCode]
	public ProTianDiJourneyMilestoneOfPeakArenaPlayoff(ProTianDiJourneyMilestoneOfPeakArenaPlayoff p1)
		: this()
	{
		Rank_ = p1.Rank_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTianDiJourneyMilestoneOfPeakArenaPlayoff Clone()
	{
		return new ProTianDiJourneyMilestoneOfPeakArenaPlayoff(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProTianDiJourneyMilestoneOfPeakArenaPlayoff);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTianDiJourneyMilestoneOfPeakArenaPlayoff p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Rank != p1.Rank)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Rank != 0)
		{
			num ^= Rank.GetHashCode();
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
		if (Rank != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Rank);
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
		if (Rank != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Rank);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTianDiJourneyMilestoneOfPeakArenaPlayoff p1)
	{
		if (p1 != null)
		{
			if (p1.Rank != 0)
			{
				Rank = p1.Rank;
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
				Rank = p1.ReadInt32();
			}
		}
	}
}
