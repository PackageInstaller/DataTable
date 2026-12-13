using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTianDiJourneyMilestoneOfBotGame : IMessage<ProTianDiJourneyMilestoneOfBotGame>, IMessage, IEquatable<ProTianDiJourneyMilestoneOfBotGame>, IDeepCloneable<ProTianDiJourneyMilestoneOfBotGame>
{
	private static readonly MessageParser<ProTianDiJourneyMilestoneOfBotGame> _parser = new MessageParser<ProTianDiJourneyMilestoneOfBotGame>(() => new ProTianDiJourneyMilestoneOfBotGame());

	private UnknownFieldSet _unknownFields;

	public const int RankFieldNumber = 1;

	private int Rank_;

	public const int ScoreFieldNumber = 2;

	private int Score_;

	public const int StartTimeFieldNumber = 3;

	private long StartTime_;

	public const int EndTimeFieldNumber = 4;

	private long EndTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ProTianDiJourneyMilestoneOfBotGame> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TianDiJourneyReflection.Descriptor.MessageTypes.get_Item(17);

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
	public long StartTime
	{
		get
		{
			return StartTime_;
		}
		set
		{
			StartTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long EndTime
	{
		get
		{
			return EndTime_;
		}
		set
		{
			EndTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTianDiJourneyMilestoneOfBotGame()
	{
	}

	[DebuggerNonUserCode]
	public ProTianDiJourneyMilestoneOfBotGame(ProTianDiJourneyMilestoneOfBotGame _1)
		: this()
	{
		Rank_ = _1.Rank_;
		Score_ = _1.Score_;
		StartTime_ = _1.StartTime_;
		EndTime_ = _1.EndTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTianDiJourneyMilestoneOfBotGame Clone()
	{
		return new ProTianDiJourneyMilestoneOfBotGame(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProTianDiJourneyMilestoneOfBotGame);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTianDiJourneyMilestoneOfBotGame _1)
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
		if (Score != _1.Score)
		{
			return false;
		}
		if (StartTime != _1.StartTime)
		{
			return false;
		}
		if (EndTime != _1.EndTime)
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
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		if (StartTime != 0L)
		{
			num ^= StartTime.GetHashCode();
		}
		if (EndTime != 0L)
		{
			num ^= EndTime.GetHashCode();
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
		if (Score != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Score);
		}
		if (StartTime != 0L)
		{
			_1.WriteRawTag(24);
			_1.WriteInt64(StartTime);
		}
		if (EndTime != 0L)
		{
			_1.WriteRawTag(32);
			_1.WriteInt64(EndTime);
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
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (StartTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(StartTime);
		}
		if (EndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTianDiJourneyMilestoneOfBotGame _1)
	{
		if (_1 != null)
		{
			if (_1.Rank != 0)
			{
				Rank = _1.Rank;
			}
			if (_1.Score != 0)
			{
				Score = _1.Score;
			}
			if (_1.StartTime != 0L)
			{
				StartTime = _1.StartTime;
			}
			if (_1.EndTime != 0L)
			{
				EndTime = _1.EndTime;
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
				Rank = _1.ReadInt32();
				break;
			case 16u:
				Score = _1.ReadInt32();
				break;
			case 24u:
				StartTime = _1.ReadInt64();
				break;
			case 32u:
				EndTime = _1.ReadInt64();
				break;
			}
		}
	}
}
