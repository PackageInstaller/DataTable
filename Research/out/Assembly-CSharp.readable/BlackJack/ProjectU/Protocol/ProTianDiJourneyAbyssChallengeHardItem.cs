using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTianDiJourneyAbyssChallengeHardItem : IMessage<ProTianDiJourneyAbyssChallengeHardItem>, IMessage, IEquatable<ProTianDiJourneyAbyssChallengeHardItem>, IDeepCloneable<ProTianDiJourneyAbyssChallengeHardItem>
{
	private static readonly MessageParser<ProTianDiJourneyAbyssChallengeHardItem> _parser = new MessageParser<ProTianDiJourneyAbyssChallengeHardItem>(() => new ProTianDiJourneyAbyssChallengeHardItem());

	private UnknownFieldSet _unknownFields;

	public const int LevelIdFieldNumber = 1;

	private int LevelId_;

	public const int StartTimeFieldNumber = 2;

	private long StartTime_;

	public const int EndTimeFieldNumber = 3;

	private long EndTime_;

	public const int ScoreFieldNumber = 4;

	private int Score_;

	public const int RankFieldNumber = 5;

	private int Rank_;

	public const int IsNewHardFieldNumber = 6;

	private bool IsNewHard_;

	public const int RoundFieldNumber = 7;

	private int Round_;

	[DebuggerNonUserCode]
	public static MessageParser<ProTianDiJourneyAbyssChallengeHardItem> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(329);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int LevelId
	{
		get
		{
			return LevelId_;
		}
		set
		{
			LevelId_ = value;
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
	public bool IsNewHard
	{
		get
		{
			return IsNewHard_;
		}
		set
		{
			IsNewHard_ = value;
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
	public ProTianDiJourneyAbyssChallengeHardItem()
	{
	}

	[DebuggerNonUserCode]
	public ProTianDiJourneyAbyssChallengeHardItem(ProTianDiJourneyAbyssChallengeHardItem p1)
		: this()
	{
		LevelId_ = p1.LevelId_;
		StartTime_ = p1.StartTime_;
		EndTime_ = p1.EndTime_;
		Score_ = p1.Score_;
		Rank_ = p1.Rank_;
		IsNewHard_ = p1.IsNewHard_;
		Round_ = p1.Round_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTianDiJourneyAbyssChallengeHardItem Clone()
	{
		return new ProTianDiJourneyAbyssChallengeHardItem(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProTianDiJourneyAbyssChallengeHardItem);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTianDiJourneyAbyssChallengeHardItem p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (LevelId != p1.LevelId)
		{
			return false;
		}
		if (StartTime != p1.StartTime)
		{
			return false;
		}
		if (EndTime != p1.EndTime)
		{
			return false;
		}
		if (Score != p1.Score)
		{
			return false;
		}
		if (Rank != p1.Rank)
		{
			return false;
		}
		if (IsNewHard != p1.IsNewHard)
		{
			return false;
		}
		if (Round != p1.Round)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		if (StartTime != 0L)
		{
			num ^= StartTime.GetHashCode();
		}
		if (EndTime != 0L)
		{
			num ^= EndTime.GetHashCode();
		}
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		if (Rank != 0)
		{
			num ^= Rank.GetHashCode();
		}
		if (IsNewHard)
		{
			num ^= IsNewHard.GetHashCode();
		}
		if (Round != 0)
		{
			num ^= Round.GetHashCode();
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
		if (LevelId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(LevelId);
		}
		if (StartTime != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteInt64(StartTime);
		}
		if (EndTime != 0L)
		{
			p1.WriteRawTag(24);
			p1.WriteInt64(EndTime);
		}
		if (Score != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Score);
		}
		if (Rank != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Rank);
		}
		if (IsNewHard)
		{
			p1.WriteRawTag(48);
			p1.WriteBool(IsNewHard);
		}
		if (Round != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(Round);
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
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		if (StartTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(StartTime);
		}
		if (EndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndTime);
		}
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (Rank != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Rank);
		}
		if (IsNewHard)
		{
			num += 2;
		}
		if (Round != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Round);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTianDiJourneyAbyssChallengeHardItem p1)
	{
		if (p1 != null)
		{
			if (p1.LevelId != 0)
			{
				LevelId = p1.LevelId;
			}
			if (p1.StartTime != 0L)
			{
				StartTime = p1.StartTime;
			}
			if (p1.EndTime != 0L)
			{
				EndTime = p1.EndTime;
			}
			if (p1.Score != 0)
			{
				Score = p1.Score;
			}
			if (p1.Rank != 0)
			{
				Rank = p1.Rank;
			}
			if (p1.IsNewHard)
			{
				IsNewHard = p1.IsNewHard;
			}
			if (p1.Round != 0)
			{
				Round = p1.Round;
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
				LevelId = p1.ReadInt32();
				break;
			case 16u:
				StartTime = p1.ReadInt64();
				break;
			case 24u:
				EndTime = p1.ReadInt64();
				break;
			case 32u:
				Score = p1.ReadInt32();
				break;
			case 40u:
				Rank = p1.ReadInt32();
				break;
			case 48u:
				IsNewHard = p1.ReadBool();
				break;
			case 56u:
				Round = p1.ReadInt32();
				break;
			}
		}
	}
}
