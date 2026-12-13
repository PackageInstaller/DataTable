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
	public PeakArenaHistoricalRankAck(PeakArenaHistoricalRankAck _1)
		: this()
	{
		Result_ = _1.Result_;
		SeasonId_ = _1.SeasonId_;
		PlayOffRank_ = _1.PlayOffRank_;
		PeakArenaScore_ = _1.PeakArenaScore_;
		PeakArenaRank_ = _1.PeakArenaRank_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaHistoricalRankAck Clone()
	{
		return new PeakArenaHistoricalRankAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PeakArenaHistoricalRankAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaHistoricalRankAck _1)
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
		if (SeasonId != _1.SeasonId)
		{
			return false;
		}
		if (PlayOffRank != _1.PlayOffRank)
		{
			return false;
		}
		if (PeakArenaScore != _1.PeakArenaScore)
		{
			return false;
		}
		if (PeakArenaRank != _1.PeakArenaRank)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (SeasonId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(SeasonId);
		}
		if (PlayOffRank != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(PlayOffRank);
		}
		if (PeakArenaScore != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(PeakArenaScore);
		}
		if (PeakArenaRank != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(PeakArenaRank);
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
	public void MergeFrom(PeakArenaHistoricalRankAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.SeasonId != 0)
			{
				SeasonId = _1.SeasonId;
			}
			if (_1.PlayOffRank != 0)
			{
				PlayOffRank = _1.PlayOffRank;
			}
			if (_1.PeakArenaScore != 0)
			{
				PeakArenaScore = _1.PeakArenaScore;
			}
			if (_1.PeakArenaRank != 0)
			{
				PeakArenaRank = _1.PeakArenaRank;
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				Result = _1.ReadInt32();
				break;
			case 16u:
				SeasonId = _1.ReadInt32();
				break;
			case 24u:
				PlayOffRank = _1.ReadInt32();
				break;
			case 32u:
				PeakArenaScore = _1.ReadInt32();
				break;
			case 40u:
				PeakArenaRank = _1.ReadInt32();
				break;
			}
		}
	}
}
