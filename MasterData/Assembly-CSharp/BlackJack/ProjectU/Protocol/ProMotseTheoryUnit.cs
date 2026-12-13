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
	public ProMotseTheoryUnit(ProMotseTheoryUnit _1)
		: this()
	{
		Id_ = _1.Id_;
		Complete2ScenarioId_ = _1.Complete2ScenarioId_;
		GotHighestScore_ = _1.GotHighestScore_;
		ReceivedRewardIds_ = _1.ReceivedRewardIds_.Clone();
		DailyChallengeTimes_ = _1.DailyChallengeTimes_;
		ReceivedMissionScoreRewardIds_ = _1.ReceivedMissionScoreRewardIds_.Clone();
		MissionScores_ = _1.MissionScores_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProMotseTheoryUnit Clone()
	{
		return new ProMotseTheoryUnit(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProMotseTheoryUnit);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProMotseTheoryUnit _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Id != _1.Id)
		{
			return false;
		}
		if (Complete2ScenarioId != _1.Complete2ScenarioId)
		{
			return false;
		}
		if (GotHighestScore != _1.GotHighestScore)
		{
			return false;
		}
		if (!ReceivedRewardIds_.Equals(_1.ReceivedRewardIds_))
		{
			return false;
		}
		if (DailyChallengeTimes != _1.DailyChallengeTimes)
		{
			return false;
		}
		if (!ReceivedMissionScoreRewardIds_.Equals(_1.ReceivedMissionScoreRewardIds_))
		{
			return false;
		}
		if (MissionScores != _1.MissionScores)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Id != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Id);
		}
		if (Complete2ScenarioId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Complete2ScenarioId);
		}
		if (GotHighestScore != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(GotHighestScore);
		}
		ReceivedRewardIds_.WriteTo(_1, _repeated_ReceivedRewardIds_codec);
		if (DailyChallengeTimes != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(DailyChallengeTimes);
		}
		ReceivedMissionScoreRewardIds_.WriteTo(_1, _repeated_ReceivedMissionScoreRewardIds_codec);
		if (MissionScores != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(MissionScores);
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
	public void MergeFrom(ProMotseTheoryUnit _1)
	{
		if (_1 != null)
		{
			if (_1.Id != 0)
			{
				Id = _1.Id;
			}
			if (_1.Complete2ScenarioId != 0)
			{
				Complete2ScenarioId = _1.Complete2ScenarioId;
			}
			if (_1.GotHighestScore != 0)
			{
				GotHighestScore = _1.GotHighestScore;
			}
			ReceivedRewardIds_.Add(_1.ReceivedRewardIds_);
			if (_1.DailyChallengeTimes != 0)
			{
				DailyChallengeTimes = _1.DailyChallengeTimes;
			}
			ReceivedMissionScoreRewardIds_.Add(_1.ReceivedMissionScoreRewardIds_);
			if (_1.MissionScores != 0)
			{
				MissionScores = _1.MissionScores;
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
				Id = _1.ReadInt32();
				break;
			case 16u:
				Complete2ScenarioId = _1.ReadInt32();
				break;
			case 24u:
				GotHighestScore = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				ReceivedRewardIds_.AddEntriesFrom(_1, _repeated_ReceivedRewardIds_codec);
				break;
			case 40u:
				DailyChallengeTimes = _1.ReadInt32();
				break;
			case 48u:
			case 50u:
				ReceivedMissionScoreRewardIds_.AddEntriesFrom(_1, _repeated_ReceivedMissionScoreRewardIds_codec);
				break;
			case 56u:
				MissionScores = _1.ReadInt32();
				break;
			}
		}
	}
}
