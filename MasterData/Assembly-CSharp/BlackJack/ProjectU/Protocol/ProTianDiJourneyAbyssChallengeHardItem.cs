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
	public ProTianDiJourneyAbyssChallengeHardItem(ProTianDiJourneyAbyssChallengeHardItem _1)
		: this()
	{
		LevelId_ = _1.LevelId_;
		StartTime_ = _1.StartTime_;
		EndTime_ = _1.EndTime_;
		Score_ = _1.Score_;
		Rank_ = _1.Rank_;
		IsNewHard_ = _1.IsNewHard_;
		Round_ = _1.Round_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTianDiJourneyAbyssChallengeHardItem Clone()
	{
		return new ProTianDiJourneyAbyssChallengeHardItem(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProTianDiJourneyAbyssChallengeHardItem);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTianDiJourneyAbyssChallengeHardItem _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (LevelId != _1.LevelId)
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
		if (Score != _1.Score)
		{
			return false;
		}
		if (Rank != _1.Rank)
		{
			return false;
		}
		if (IsNewHard != _1.IsNewHard)
		{
			return false;
		}
		if (Round != _1.Round)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (LevelId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(LevelId);
		}
		if (StartTime != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteInt64(StartTime);
		}
		if (EndTime != 0L)
		{
			_1.WriteRawTag(24);
			_1.WriteInt64(EndTime);
		}
		if (Score != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Score);
		}
		if (Rank != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Rank);
		}
		if (IsNewHard)
		{
			_1.WriteRawTag(48);
			_1.WriteBool(IsNewHard);
		}
		if (Round != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(Round);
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
	public void MergeFrom(ProTianDiJourneyAbyssChallengeHardItem _1)
	{
		if (_1 != null)
		{
			if (_1.LevelId != 0)
			{
				LevelId = _1.LevelId;
			}
			if (_1.StartTime != 0L)
			{
				StartTime = _1.StartTime;
			}
			if (_1.EndTime != 0L)
			{
				EndTime = _1.EndTime;
			}
			if (_1.Score != 0)
			{
				Score = _1.Score;
			}
			if (_1.Rank != 0)
			{
				Rank = _1.Rank;
			}
			if (_1.IsNewHard)
			{
				IsNewHard = _1.IsNewHard;
			}
			if (_1.Round != 0)
			{
				Round = _1.Round;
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
				LevelId = _1.ReadInt32();
				break;
			case 16u:
				StartTime = _1.ReadInt64();
				break;
			case 24u:
				EndTime = _1.ReadInt64();
				break;
			case 32u:
				Score = _1.ReadInt32();
				break;
			case 40u:
				Rank = _1.ReadInt32();
				break;
			case 48u:
				IsNewHard = _1.ReadBool();
				break;
			case 56u:
				Round = _1.ReadInt32();
				break;
			}
		}
	}
}
