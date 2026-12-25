using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTianDiJourneyMilestoneOfArena : IMessage<ProTianDiJourneyMilestoneOfArena>, IMessage, IEquatable<ProTianDiJourneyMilestoneOfArena>, IDeepCloneable<ProTianDiJourneyMilestoneOfArena>
{
	private static readonly MessageParser<ProTianDiJourneyMilestoneOfArena> _parser = new MessageParser<ProTianDiJourneyMilestoneOfArena>(() => new ProTianDiJourneyMilestoneOfArena());

	private UnknownFieldSet _unknownFields;

	public const int SeasonIdFieldNumber = 1;

	private int SeasonId_;

	public const int RoundFieldNumber = 2;

	private int Round_;

	public const int RankFieldNumber = 3;

	private int Rank_;

	public const int ScoreFieldNumber = 4;

	private int Score_;

	[DebuggerNonUserCode]
	public static MessageParser<ProTianDiJourneyMilestoneOfArena> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TianDiJourneyReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public int Round
	{
		get
		{
			return Round_;
		}
		set
		{
			Round_ = value;
		}
	}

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
	public int Score
	{
		get
		{
			return Score_;
		}
		set
		{
			Score_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTianDiJourneyMilestoneOfArena()
	{
	}

	[DebuggerNonUserCode]
	public ProTianDiJourneyMilestoneOfArena(ProTianDiJourneyMilestoneOfArena p1)
		: this()
	{
		SeasonId_ = p1.SeasonId_;
		Round_ = p1.Round_;
		Rank_ = p1.Rank_;
		Score_ = p1.Score_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTianDiJourneyMilestoneOfArena Clone()
	{
		return new ProTianDiJourneyMilestoneOfArena(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProTianDiJourneyMilestoneOfArena);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTianDiJourneyMilestoneOfArena p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (SeasonId != p1.SeasonId)
		{
			return false;
		}
		if (Round != p1.Round)
		{
			return false;
		}
		if (Rank != p1.Rank)
		{
			return false;
		}
		if (Score != p1.Score)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SeasonId != 0)
		{
			num ^= SeasonId.GetHashCode();
		}
		if (Round != 0)
		{
			num ^= Round.GetHashCode();
		}
		if (Rank != 0)
		{
			num ^= Rank.GetHashCode();
		}
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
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
		if (SeasonId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(SeasonId);
		}
		if (Round != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Round);
		}
		if (Rank != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Rank);
		}
		if (Score != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Score);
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
		if (SeasonId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SeasonId);
		}
		if (Round != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Round);
		}
		if (Rank != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Rank);
		}
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTianDiJourneyMilestoneOfArena p1)
	{
		if (p1 != null)
		{
			if (p1.SeasonId != 0)
			{
				SeasonId = p1.SeasonId;
			}
			if (p1.Round != 0)
			{
				Round = p1.Round;
			}
			if (p1.Rank != 0)
			{
				Rank = p1.Rank;
			}
			if (p1.Score != 0)
			{
				Score = p1.Score;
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
				SeasonId = p1.ReadInt32();
				break;
			case 16u:
				Round = p1.ReadInt32();
				break;
			case 24u:
				Rank = p1.ReadInt32();
				break;
			case 32u:
				Score = p1.ReadInt32();
				break;
			}
		}
	}
}
