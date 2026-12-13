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
	public ProTianDiJourneyMilestoneOfPeakArenaPlayoff(ProTianDiJourneyMilestoneOfPeakArenaPlayoff _1)
		: this()
	{
		Rank_ = _1.Rank_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTianDiJourneyMilestoneOfPeakArenaPlayoff Clone()
	{
		return new ProTianDiJourneyMilestoneOfPeakArenaPlayoff(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProTianDiJourneyMilestoneOfPeakArenaPlayoff);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTianDiJourneyMilestoneOfPeakArenaPlayoff _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Rank != _1.Rank)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Rank != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Rank);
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
	public void MergeFrom(ProTianDiJourneyMilestoneOfPeakArenaPlayoff _1)
	{
		if (_1 != null)
		{
			if (_1.Rank != 0)
			{
				Rank = _1.Rank;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				Rank = _1.ReadInt32();
			}
		}
	}
}
