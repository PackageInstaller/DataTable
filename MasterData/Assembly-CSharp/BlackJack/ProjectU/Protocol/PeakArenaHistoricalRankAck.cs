using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PeakArenaHistoricalRankAck : IMessage<PeakArenaHistoricalRankAck>, IMessage, IEquatable<PeakArenaHistoricalRankAck>, IDeepCloneable<PeakArenaHistoricalRankAck>
{
	private static readonly MessageParser<PeakArenaHistoricalRankAck> _parser = new MessageParser<PeakArenaHistoricalRankAck>(() => new PeakArenaHistoricalRankAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int SeasonIdFieldNumber = 2;

	private int SeasonId_;

	public const int PlayOffRankFieldNumber = 3;

	private int PlayOffRank_;

	public const int PeakArenaScoreFieldNumber = 4;

	private int PeakArenaScore_;

	public const int PeakArenaRankFieldNumber = 5;

	private int PeakArenaRank_;

	[DebuggerNonUserCode]
	public static MessageParser<PeakArenaHistoricalRankAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(61);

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
	public int SeasonId
	{
		get
		{
			return SeasonId_;
		}
		set
		{
			SeasonId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PlayOffRank
	{
		get
		{
			return PlayOffRank_;
		}
		set
		{
			PlayOffRank_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PeakArenaScore
	{
		get
		{
			return PeakArenaScore_;
		}
		set
		{
			PeakArenaScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PeakArenaRank
	{
		get
		{
			return PeakArenaRank_;
		}
		set
		{
			PeakArenaRank_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PeakArenaHistoricalRankAck()
	{
	}

	[DebuggerNonUserCode]
	public PeakArenaHistoricalRankAck(PeakArenaHistoricalRankAck p1)
		: this()
	{
		Result_ = p1.Result_;
		SeasonId_ = p1.SeasonId_;
		PlayOffRank_ = p1.PlayOffRank_;
		PeakArenaScore_ = p1.PeakArenaScore_;
		PeakArenaRank_ = p1.PeakArenaRank_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaHistoricalRankAck Clone()
	{
		return new PeakArenaHistoricalRankAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PeakArenaHistoricalRankAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaHistoricalRankAck p1)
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
		if (SeasonId != p1.SeasonId)
		{
			return false;
		}
		if (PlayOffRank != p1.PlayOffRank)
		{
			return false;
		}
		if (PeakArenaScore != p1.PeakArenaScore)
		{
			return false;
		}
		if (PeakArenaRank != p1.PeakArenaRank)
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
		if (SeasonId != 0)
		{
			num ^= SeasonId.GetHashCode();
		}
		if (PlayOffRank != 0)
		{
			num ^= PlayOffRank.GetHashCode();
		}
		if (PeakArenaScore != 0)
		{
			num ^= PeakArenaScore.GetHashCode();
		}
		if (PeakArenaRank != 0)
		{
			num ^= PeakArenaRank.GetHashCode();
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
		if (SeasonId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(SeasonId);
		}
		if (PlayOffRank != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(PlayOffRank);
		}
		if (PeakArenaScore != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(PeakArenaScore);
		}
		if (PeakArenaRank != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(PeakArenaRank);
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
		if (SeasonId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SeasonId);
		}
		if (PlayOffRank != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayOffRank);
		}
		if (PeakArenaScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PeakArenaScore);
		}
		if (PeakArenaRank != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PeakArenaRank);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PeakArenaHistoricalRankAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.SeasonId != 0)
			{
				SeasonId = p1.SeasonId;
			}
			if (p1.PlayOffRank != 0)
			{
				PlayOffRank = p1.PlayOffRank;
			}
			if (p1.PeakArenaScore != 0)
			{
				PeakArenaScore = p1.PeakArenaScore;
			}
			if (p1.PeakArenaRank != 0)
			{
				PeakArenaRank = p1.PeakArenaRank;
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				SeasonId = p1.ReadInt32();
				break;
			case 24u:
				PlayOffRank = p1.ReadInt32();
				break;
			case 32u:
				PeakArenaScore = p1.ReadInt32();
				break;
			case 40u:
				PeakArenaRank = p1.ReadInt32();
				break;
			}
		}
	}
}
