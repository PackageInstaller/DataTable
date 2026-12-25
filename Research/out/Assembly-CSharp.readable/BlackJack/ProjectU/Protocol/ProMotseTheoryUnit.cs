using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProMotseTheoryUnit : IMessage<ProMotseTheoryUnit>, IMessage, IEquatable<ProMotseTheoryUnit>, IDeepCloneable<ProMotseTheoryUnit>
{
	private static readonly MessageParser<ProMotseTheoryUnit> _parser = new MessageParser<ProMotseTheoryUnit>(() => new ProMotseTheoryUnit());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int Id_;

	public const int Complete2ScenarioIdFieldNumber = 2;

	private int Complete2ScenarioId_;

	public const int GotHighestScoreFieldNumber = 3;

	private int GotHighestScore_;

	public const int ReceivedRewardIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_ReceivedRewardIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> ReceivedRewardIds_ = new RepeatedField<int>();

	public const int DailyChallengeTimesFieldNumber = 5;

	private int DailyChallengeTimes_;

	public const int ReceivedMissionScoreRewardIdsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_ReceivedMissionScoreRewardIds_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> ReceivedMissionScoreRewardIds_ = new RepeatedField<int>();

	public const int MissionScoresFieldNumber = 7;

	private int MissionScores_;

	[DebuggerNonUserCode]
	public static MessageParser<ProMotseTheoryUnit> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MotseTheoryReflection.Descriptor.MessageTypes.get_Item(10);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Complete2ScenarioId
	{
		get
		{
			return Complete2ScenarioId_;
		}
		set
		{
			Complete2ScenarioId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GotHighestScore
	{
		get
		{
			return GotHighestScore_;
		}
		set
		{
			GotHighestScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ReceivedRewardIds => ReceivedRewardIds_;

	[DebuggerNonUserCode]
	public int DailyChallengeTimes
	{
		get
		{
			return DailyChallengeTimes_;
		}
		set
		{
			DailyChallengeTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ReceivedMissionScoreRewardIds => ReceivedMissionScoreRewardIds_;

	[DebuggerNonUserCode]
	public int MissionScores
	{
		get
		{
			return MissionScores_;
		}
		set
		{
			MissionScores_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProMotseTheoryUnit()
	{
	}

	[DebuggerNonUserCode]
	public ProMotseTheoryUnit(ProMotseTheoryUnit p1)
		: this()
	{
		Id_ = p1.Id_;
		Complete2ScenarioId_ = p1.Complete2ScenarioId_;
		GotHighestScore_ = p1.GotHighestScore_;
		ReceivedRewardIds_ = p1.ReceivedRewardIds_.Clone();
		DailyChallengeTimes_ = p1.DailyChallengeTimes_;
		ReceivedMissionScoreRewardIds_ = p1.ReceivedMissionScoreRewardIds_.Clone();
		MissionScores_ = p1.MissionScores_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProMotseTheoryUnit Clone()
	{
		return new ProMotseTheoryUnit(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProMotseTheoryUnit);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProMotseTheoryUnit p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Id != p1.Id)
		{
			return false;
		}
		if (Complete2ScenarioId != p1.Complete2ScenarioId)
		{
			return false;
		}
		if (GotHighestScore != p1.GotHighestScore)
		{
			return false;
		}
		if (!ReceivedRewardIds_.Equals(p1.ReceivedRewardIds_))
		{
			return false;
		}
		if (DailyChallengeTimes != p1.DailyChallengeTimes)
		{
			return false;
		}
		if (!ReceivedMissionScoreRewardIds_.Equals(p1.ReceivedMissionScoreRewardIds_))
		{
			return false;
		}
		if (MissionScores != p1.MissionScores)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (Complete2ScenarioId != 0)
		{
			num ^= Complete2ScenarioId.GetHashCode();
		}
		if (GotHighestScore != 0)
		{
			num ^= GotHighestScore.GetHashCode();
		}
		num ^= ReceivedRewardIds_.GetHashCode();
		if (DailyChallengeTimes != 0)
		{
			num ^= DailyChallengeTimes.GetHashCode();
		}
		num ^= ReceivedMissionScoreRewardIds_.GetHashCode();
		if (MissionScores != 0)
		{
			num ^= MissionScores.GetHashCode();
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
		if (Id != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Id);
		}
		if (Complete2ScenarioId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Complete2ScenarioId);
		}
		if (GotHighestScore != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(GotHighestScore);
		}
		ReceivedRewardIds_.WriteTo(p1, _repeated_ReceivedRewardIds_codec);
		if (DailyChallengeTimes != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(DailyChallengeTimes);
		}
		ReceivedMissionScoreRewardIds_.WriteTo(p1, _repeated_ReceivedMissionScoreRewardIds_codec);
		if (MissionScores != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(MissionScores);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (Complete2ScenarioId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Complete2ScenarioId);
		}
		if (GotHighestScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GotHighestScore);
		}
		num += ReceivedRewardIds_.CalculateSize(_repeated_ReceivedRewardIds_codec);
		if (DailyChallengeTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DailyChallengeTimes);
		}
		num += ReceivedMissionScoreRewardIds_.CalculateSize(_repeated_ReceivedMissionScoreRewardIds_codec);
		if (MissionScores != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MissionScores);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProMotseTheoryUnit p1)
	{
		if (p1 != null)
		{
			if (p1.Id != 0)
			{
				Id = p1.Id;
			}
			if (p1.Complete2ScenarioId != 0)
			{
				Complete2ScenarioId = p1.Complete2ScenarioId;
			}
			if (p1.GotHighestScore != 0)
			{
				GotHighestScore = p1.GotHighestScore;
			}
			ReceivedRewardIds_.Add(p1.ReceivedRewardIds_);
			if (p1.DailyChallengeTimes != 0)
			{
				DailyChallengeTimes = p1.DailyChallengeTimes;
			}
			ReceivedMissionScoreRewardIds_.Add(p1.ReceivedMissionScoreRewardIds_);
			if (p1.MissionScores != 0)
			{
				MissionScores = p1.MissionScores;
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
				Id = p1.ReadInt32();
				break;
			case 16u:
				Complete2ScenarioId = p1.ReadInt32();
				break;
			case 24u:
				GotHighestScore = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				ReceivedRewardIds_.AddEntriesFrom(p1, _repeated_ReceivedRewardIds_codec);
				break;
			case 40u:
				DailyChallengeTimes = p1.ReadInt32();
				break;
			case 48u:
			case 50u:
				ReceivedMissionScoreRewardIds_.AddEntriesFrom(p1, _repeated_ReceivedMissionScoreRewardIds_codec);
				break;
			case 56u:
				MissionScores = p1.ReadInt32();
				break;
			}
		}
	}
}
