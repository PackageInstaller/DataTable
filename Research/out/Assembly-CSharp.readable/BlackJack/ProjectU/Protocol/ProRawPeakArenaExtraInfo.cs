using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProRawPeakArenaExtraInfo : IMessage<ProRawPeakArenaExtraInfo>, IMessage, IEquatable<ProRawPeakArenaExtraInfo>, IDeepCloneable<ProRawPeakArenaExtraInfo>
{
	private static readonly MessageParser<ProRawPeakArenaExtraInfo> _parser = new MessageParser<ProRawPeakArenaExtraInfo>(() => new ProRawPeakArenaExtraInfo());

	private UnknownFieldSet _unknownFields;

	public const int GradeFieldNumber = 1;

	private int Grade_;

	public const int ScoreFieldNumber = 2;

	private int Score_;

	public const int StarFieldNumber = 3;

	private int Star_;

	public const int WaitingTimeFieldNumber = 4;

	private long WaitingTime_;

	public const int SelfPlayerBoxFieldNumber = 5;

	private static readonly FieldCodec<ProCharInstanceInfo> _repeated_SelfPlayerBox_codec = FieldCodec.ForMessage(42u, ProCharInstanceInfo.Parser);

	private readonly RepeatedField<ProCharInstanceInfo> SelfPlayerBox_ = new RepeatedField<ProCharInstanceInfo>();

	public const int PublicPlayerBoxFieldNumber = 6;

	private static readonly FieldCodec<ProCharInstanceInfo> _repeated_PublicPlayerBox_codec = FieldCodec.ForMessage(50u, ProCharInstanceInfo.Parser);

	private readonly RepeatedField<ProCharInstanceInfo> PublicPlayerBox_ = new RepeatedField<ProCharInstanceInfo>();

	public const int RankFieldNumber = 7;

	private int Rank_;

	public const int PrepareTeamBoxFieldNumber = 8;

	private static readonly FieldCodec<ProCharInstanceInfo> _repeated_PrepareTeamBox_codec = FieldCodec.ForMessage(66u, ProCharInstanceInfo.Parser);

	private readonly RepeatedField<ProCharInstanceInfo> PrepareTeamBox_ = new RepeatedField<ProCharInstanceInfo>();

	public const int MatchWinCountFieldNumber = 9;

	private int MatchWinCount_;

	public const int InitSelfCharIdsFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_InitSelfCharIds_codec = FieldCodec.ForInt32(82u);

	private readonly RepeatedField<int> InitSelfCharIds_ = new RepeatedField<int>();

	public const int InitPublicCharIdsFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_InitPublicCharIds_codec = FieldCodec.ForInt32(90u);

	private readonly RepeatedField<int> InitPublicCharIds_ = new RepeatedField<int>();

	public const int InitPrepareCharIdsFieldNumber = 12;

	private static readonly FieldCodec<int> _repeated_InitPrepareCharIds_codec = FieldCodec.ForInt32(98u);

	private readonly RepeatedField<int> InitPrepareCharIds_ = new RepeatedField<int>();

	public const int AllPublicPlayerBoxFieldNumber = 13;

	private static readonly FieldCodec<ProCharInstanceInfo> _repeated_AllPublicPlayerBox_codec = FieldCodec.ForMessage(106u, ProCharInstanceInfo.Parser);

	private readonly RepeatedField<ProCharInstanceInfo> AllPublicPlayerBox_ = new RepeatedField<ProCharInstanceInfo>();

	public const int AchieveTagIdsFieldNumber = 14;

	private static readonly FieldCodec<int> _repeated_AchieveTagIds_codec = FieldCodec.ForInt32(114u);

	private readonly RepeatedField<int> AchieveTagIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProRawPeakArenaExtraInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(125);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Grade
	{
		get
		{
			return Grade_;
		}
		set
		{
			Grade_ = value;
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
	public int Star
	{
		get
		{
			return Star_;
		}
		set
		{
			Star_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long WaitingTime
	{
		get
		{
			return WaitingTime_;
		}
		set
		{
			WaitingTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProCharInstanceInfo> SelfPlayerBox => SelfPlayerBox_;

	[DebuggerNonUserCode]
	public RepeatedField<ProCharInstanceInfo> PublicPlayerBox => PublicPlayerBox_;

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
	public RepeatedField<ProCharInstanceInfo> PrepareTeamBox => PrepareTeamBox_;

	[DebuggerNonUserCode]
	public int MatchWinCount
	{
		get
		{
			return MatchWinCount_;
		}
		set
		{
			MatchWinCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> InitSelfCharIds => InitSelfCharIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> InitPublicCharIds => InitPublicCharIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> InitPrepareCharIds => InitPrepareCharIds_;

	[DebuggerNonUserCode]
	public RepeatedField<ProCharInstanceInfo> AllPublicPlayerBox => AllPublicPlayerBox_;

	[DebuggerNonUserCode]
	public RepeatedField<int> AchieveTagIds => AchieveTagIds_;

	[DebuggerNonUserCode]
	public ProRawPeakArenaExtraInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProRawPeakArenaExtraInfo(ProRawPeakArenaExtraInfo p1)
		: this()
	{
		Grade_ = p1.Grade_;
		Score_ = p1.Score_;
		Star_ = p1.Star_;
		WaitingTime_ = p1.WaitingTime_;
		SelfPlayerBox_ = p1.SelfPlayerBox_.Clone();
		PublicPlayerBox_ = p1.PublicPlayerBox_.Clone();
		Rank_ = p1.Rank_;
		PrepareTeamBox_ = p1.PrepareTeamBox_.Clone();
		MatchWinCount_ = p1.MatchWinCount_;
		InitSelfCharIds_ = p1.InitSelfCharIds_.Clone();
		InitPublicCharIds_ = p1.InitPublicCharIds_.Clone();
		InitPrepareCharIds_ = p1.InitPrepareCharIds_.Clone();
		AllPublicPlayerBox_ = p1.AllPublicPlayerBox_.Clone();
		AchieveTagIds_ = p1.AchieveTagIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRawPeakArenaExtraInfo Clone()
	{
		return new ProRawPeakArenaExtraInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProRawPeakArenaExtraInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRawPeakArenaExtraInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Grade != p1.Grade)
		{
			return false;
		}
		if (Score != p1.Score)
		{
			return false;
		}
		if (Star != p1.Star)
		{
			return false;
		}
		if (WaitingTime != p1.WaitingTime)
		{
			return false;
		}
		if (!SelfPlayerBox_.Equals(p1.SelfPlayerBox_))
		{
			return false;
		}
		if (!PublicPlayerBox_.Equals(p1.PublicPlayerBox_))
		{
			return false;
		}
		if (Rank != p1.Rank)
		{
			return false;
		}
		if (!PrepareTeamBox_.Equals(p1.PrepareTeamBox_))
		{
			return false;
		}
		if (MatchWinCount != p1.MatchWinCount)
		{
			return false;
		}
		if (!InitSelfCharIds_.Equals(p1.InitSelfCharIds_))
		{
			return false;
		}
		if (!InitPublicCharIds_.Equals(p1.InitPublicCharIds_))
		{
			return false;
		}
		if (!InitPrepareCharIds_.Equals(p1.InitPrepareCharIds_))
		{
			return false;
		}
		if (!AllPublicPlayerBox_.Equals(p1.AllPublicPlayerBox_))
		{
			return false;
		}
		if (!AchieveTagIds_.Equals(p1.AchieveTagIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Grade != 0)
		{
			num ^= Grade.GetHashCode();
		}
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		if (Star != 0)
		{
			num ^= Star.GetHashCode();
		}
		if (WaitingTime != 0L)
		{
			num ^= WaitingTime.GetHashCode();
		}
		num ^= SelfPlayerBox_.GetHashCode();
		num ^= PublicPlayerBox_.GetHashCode();
		if (Rank != 0)
		{
			num ^= Rank.GetHashCode();
		}
		num ^= PrepareTeamBox_.GetHashCode();
		if (MatchWinCount != 0)
		{
			num ^= MatchWinCount.GetHashCode();
		}
		num ^= InitSelfCharIds_.GetHashCode();
		num ^= InitPublicCharIds_.GetHashCode();
		num ^= InitPrepareCharIds_.GetHashCode();
		num ^= AllPublicPlayerBox_.GetHashCode();
		num ^= AchieveTagIds_.GetHashCode();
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
		if (Grade != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Grade);
		}
		if (Score != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Score);
		}
		if (Star != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Star);
		}
		if (WaitingTime != 0L)
		{
			p1.WriteRawTag(32);
			p1.WriteInt64(WaitingTime);
		}
		SelfPlayerBox_.WriteTo(p1, _repeated_SelfPlayerBox_codec);
		PublicPlayerBox_.WriteTo(p1, _repeated_PublicPlayerBox_codec);
		if (Rank != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(Rank);
		}
		PrepareTeamBox_.WriteTo(p1, _repeated_PrepareTeamBox_codec);
		if (MatchWinCount != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(MatchWinCount);
		}
		InitSelfCharIds_.WriteTo(p1, _repeated_InitSelfCharIds_codec);
		InitPublicCharIds_.WriteTo(p1, _repeated_InitPublicCharIds_codec);
		InitPrepareCharIds_.WriteTo(p1, _repeated_InitPrepareCharIds_codec);
		AllPublicPlayerBox_.WriteTo(p1, _repeated_AllPublicPlayerBox_codec);
		AchieveTagIds_.WriteTo(p1, _repeated_AchieveTagIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Grade != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Grade);
		}
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (Star != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Star);
		}
		if (WaitingTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(WaitingTime);
		}
		num += SelfPlayerBox_.CalculateSize(_repeated_SelfPlayerBox_codec);
		num += PublicPlayerBox_.CalculateSize(_repeated_PublicPlayerBox_codec);
		if (Rank != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Rank);
		}
		num += PrepareTeamBox_.CalculateSize(_repeated_PrepareTeamBox_codec);
		if (MatchWinCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MatchWinCount);
		}
		num += InitSelfCharIds_.CalculateSize(_repeated_InitSelfCharIds_codec);
		num += InitPublicCharIds_.CalculateSize(_repeated_InitPublicCharIds_codec);
		num += InitPrepareCharIds_.CalculateSize(_repeated_InitPrepareCharIds_codec);
		num += AllPublicPlayerBox_.CalculateSize(_repeated_AllPublicPlayerBox_codec);
		num += AchieveTagIds_.CalculateSize(_repeated_AchieveTagIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProRawPeakArenaExtraInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Grade != 0)
			{
				Grade = p1.Grade;
			}
			if (p1.Score != 0)
			{
				Score = p1.Score;
			}
			if (p1.Star != 0)
			{
				Star = p1.Star;
			}
			if (p1.WaitingTime != 0L)
			{
				WaitingTime = p1.WaitingTime;
			}
			SelfPlayerBox_.Add(p1.SelfPlayerBox_);
			PublicPlayerBox_.Add(p1.PublicPlayerBox_);
			if (p1.Rank != 0)
			{
				Rank = p1.Rank;
			}
			PrepareTeamBox_.Add(p1.PrepareTeamBox_);
			if (p1.MatchWinCount != 0)
			{
				MatchWinCount = p1.MatchWinCount;
			}
			InitSelfCharIds_.Add(p1.InitSelfCharIds_);
			InitPublicCharIds_.Add(p1.InitPublicCharIds_);
			InitPrepareCharIds_.Add(p1.InitPrepareCharIds_);
			AllPublicPlayerBox_.Add(p1.AllPublicPlayerBox_);
			AchieveTagIds_.Add(p1.AchieveTagIds_);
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
				Grade = p1.ReadInt32();
				break;
			case 16u:
				Score = p1.ReadInt32();
				break;
			case 24u:
				Star = p1.ReadInt32();
				break;
			case 32u:
				WaitingTime = p1.ReadInt64();
				break;
			case 42u:
				SelfPlayerBox_.AddEntriesFrom(p1, _repeated_SelfPlayerBox_codec);
				break;
			case 50u:
				PublicPlayerBox_.AddEntriesFrom(p1, _repeated_PublicPlayerBox_codec);
				break;
			case 56u:
				Rank = p1.ReadInt32();
				break;
			case 66u:
				PrepareTeamBox_.AddEntriesFrom(p1, _repeated_PrepareTeamBox_codec);
				break;
			case 72u:
				MatchWinCount = p1.ReadInt32();
				break;
			case 80u:
			case 82u:
				InitSelfCharIds_.AddEntriesFrom(p1, _repeated_InitSelfCharIds_codec);
				break;
			case 88u:
			case 90u:
				InitPublicCharIds_.AddEntriesFrom(p1, _repeated_InitPublicCharIds_codec);
				break;
			case 96u:
			case 98u:
				InitPrepareCharIds_.AddEntriesFrom(p1, _repeated_InitPrepareCharIds_codec);
				break;
			case 106u:
				AllPublicPlayerBox_.AddEntriesFrom(p1, _repeated_AllPublicPlayerBox_codec);
				break;
			case 112u:
			case 114u:
				AchieveTagIds_.AddEntriesFrom(p1, _repeated_AchieveTagIds_codec);
				break;
			}
		}
	}
}
