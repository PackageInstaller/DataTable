using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProAbyssChallengeCurRoundInfo : IMessage<ProAbyssChallengeCurRoundInfo>, IMessage, IEquatable<ProAbyssChallengeCurRoundInfo>, IDeepCloneable<ProAbyssChallengeCurRoundInfo>
{
	private static readonly MessageParser<ProAbyssChallengeCurRoundInfo> _parser = new MessageParser<ProAbyssChallengeCurRoundInfo>(() => new ProAbyssChallengeCurRoundInfo());

	private UnknownFieldSet _unknownFields;

	public const int BaseInfoFieldNumber = 1;

	private ProAbyssChallengeRoundGlobalInfo BaseInfo_;

	public const int FirstHalfPassFieldNumber = 2;

	private bool FirstHalfPass_;

	public const int FirstHalfRewardGetFieldNumber = 3;

	private bool FirstHalfRewardGet_;

	public const int FirstHalfCharSimpleInfosFieldNumber = 4;

	private static readonly FieldCodec<ProCharSimpleInfo> _repeated_FirstHalfCharSimpleInfos_codec = FieldCodec.ForMessage(34u, ProCharSimpleInfo.Parser);

	private readonly RepeatedField<ProCharSimpleInfo> FirstHalfCharSimpleInfos_ = new RepeatedField<ProCharSimpleInfo>();

	public const int FirstHalfAchievementIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_FirstHalfAchievementIds_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> FirstHalfAchievementIds_ = new RepeatedField<int>();

	public const int SecondTopDamageFieldNumber = 6;

	private int SecondTopDamage_;

	public const int SecondFormationCharIdsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_SecondFormationCharIds_codec = FieldCodec.ForInt32(58u);

	private readonly RepeatedField<int> SecondFormationCharIds_ = new RepeatedField<int>();

	public const int SecondCompetedInfoFieldNumber = 8;

	private ProAbysslChallengeNewHardCompletedInfo SecondCompetedInfo_;

	public const int WeekSweepTimesFieldNumber = 9;

	private int WeekSweepTimes_;

	public const int TotalSweepTimesFieldNumber = 10;

	private int TotalSweepTimes_;

	public const int SweepRewardNumFieldNumber = 11;

	private int SweepRewardNum_;

	public const int NextWeeklyRefreshTimeFieldNumber = 12;

	private long NextWeeklyRefreshTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ProAbyssChallengeCurRoundInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(315);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProAbyssChallengeRoundGlobalInfo BaseInfo
	{
		get
		{
			return BaseInfo_;
		}
		set
		{
			BaseInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool FirstHalfPass
	{
		get
		{
			return FirstHalfPass_;
		}
		set
		{
			FirstHalfPass_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool FirstHalfRewardGet
	{
		get
		{
			return FirstHalfRewardGet_;
		}
		set
		{
			FirstHalfRewardGet_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProCharSimpleInfo> FirstHalfCharSimpleInfos => FirstHalfCharSimpleInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<int> FirstHalfAchievementIds => FirstHalfAchievementIds_;

	[DebuggerNonUserCode]
	public int SecondTopDamage
	{
		get
		{
			return SecondTopDamage_;
		}
		set
		{
			SecondTopDamage_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> SecondFormationCharIds => SecondFormationCharIds_;

	[DebuggerNonUserCode]
	public ProAbysslChallengeNewHardCompletedInfo SecondCompetedInfo
	{
		get
		{
			return SecondCompetedInfo_;
		}
		set
		{
			SecondCompetedInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WeekSweepTimes
	{
		get
		{
			return WeekSweepTimes_;
		}
		set
		{
			WeekSweepTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TotalSweepTimes
	{
		get
		{
			return TotalSweepTimes_;
		}
		set
		{
			TotalSweepTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SweepRewardNum
	{
		get
		{
			return SweepRewardNum_;
		}
		set
		{
			SweepRewardNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long NextWeeklyRefreshTime
	{
		get
		{
			return NextWeeklyRefreshTime_;
		}
		set
		{
			NextWeeklyRefreshTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProAbyssChallengeCurRoundInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProAbyssChallengeCurRoundInfo(ProAbyssChallengeCurRoundInfo p1)
		: this()
	{
		BaseInfo_ = ((p1.BaseInfo_ != null) ? p1.BaseInfo_.Clone() : null);
		FirstHalfPass_ = p1.FirstHalfPass_;
		FirstHalfRewardGet_ = p1.FirstHalfRewardGet_;
		FirstHalfCharSimpleInfos_ = p1.FirstHalfCharSimpleInfos_.Clone();
		FirstHalfAchievementIds_ = p1.FirstHalfAchievementIds_.Clone();
		SecondTopDamage_ = p1.SecondTopDamage_;
		SecondFormationCharIds_ = p1.SecondFormationCharIds_.Clone();
		SecondCompetedInfo_ = ((p1.SecondCompetedInfo_ != null) ? p1.SecondCompetedInfo_.Clone() : null);
		WeekSweepTimes_ = p1.WeekSweepTimes_;
		TotalSweepTimes_ = p1.TotalSweepTimes_;
		SweepRewardNum_ = p1.SweepRewardNum_;
		NextWeeklyRefreshTime_ = p1.NextWeeklyRefreshTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProAbyssChallengeCurRoundInfo Clone()
	{
		return new ProAbyssChallengeCurRoundInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProAbyssChallengeCurRoundInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProAbyssChallengeCurRoundInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(BaseInfo, p1.BaseInfo))
		{
			return false;
		}
		if (FirstHalfPass != p1.FirstHalfPass)
		{
			return false;
		}
		if (FirstHalfRewardGet != p1.FirstHalfRewardGet)
		{
			return false;
		}
		if (!FirstHalfCharSimpleInfos_.Equals(p1.FirstHalfCharSimpleInfos_))
		{
			return false;
		}
		if (!FirstHalfAchievementIds_.Equals(p1.FirstHalfAchievementIds_))
		{
			return false;
		}
		if (SecondTopDamage != p1.SecondTopDamage)
		{
			return false;
		}
		if (!SecondFormationCharIds_.Equals(p1.SecondFormationCharIds_))
		{
			return false;
		}
		if (!object.Equals(SecondCompetedInfo, p1.SecondCompetedInfo))
		{
			return false;
		}
		if (WeekSweepTimes != p1.WeekSweepTimes)
		{
			return false;
		}
		if (TotalSweepTimes != p1.TotalSweepTimes)
		{
			return false;
		}
		if (SweepRewardNum != p1.SweepRewardNum)
		{
			return false;
		}
		if (NextWeeklyRefreshTime != p1.NextWeeklyRefreshTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BaseInfo_ != null)
		{
			num ^= BaseInfo.GetHashCode();
		}
		if (FirstHalfPass)
		{
			num ^= FirstHalfPass.GetHashCode();
		}
		if (FirstHalfRewardGet)
		{
			num ^= FirstHalfRewardGet.GetHashCode();
		}
		num ^= FirstHalfCharSimpleInfos_.GetHashCode();
		num ^= FirstHalfAchievementIds_.GetHashCode();
		if (SecondTopDamage != 0)
		{
			num ^= SecondTopDamage.GetHashCode();
		}
		num ^= SecondFormationCharIds_.GetHashCode();
		if (SecondCompetedInfo_ != null)
		{
			num ^= SecondCompetedInfo.GetHashCode();
		}
		if (WeekSweepTimes != 0)
		{
			num ^= WeekSweepTimes.GetHashCode();
		}
		if (TotalSweepTimes != 0)
		{
			num ^= TotalSweepTimes.GetHashCode();
		}
		if (SweepRewardNum != 0)
		{
			num ^= SweepRewardNum.GetHashCode();
		}
		if (NextWeeklyRefreshTime != 0L)
		{
			num ^= NextWeeklyRefreshTime.GetHashCode();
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
		if (BaseInfo_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(BaseInfo);
		}
		if (FirstHalfPass)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(FirstHalfPass);
		}
		if (FirstHalfRewardGet)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(FirstHalfRewardGet);
		}
		FirstHalfCharSimpleInfos_.WriteTo(p1, _repeated_FirstHalfCharSimpleInfos_codec);
		FirstHalfAchievementIds_.WriteTo(p1, _repeated_FirstHalfAchievementIds_codec);
		if (SecondTopDamage != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(SecondTopDamage);
		}
		SecondFormationCharIds_.WriteTo(p1, _repeated_SecondFormationCharIds_codec);
		if (SecondCompetedInfo_ != null)
		{
			p1.WriteRawTag(66);
			p1.WriteMessage(SecondCompetedInfo);
		}
		if (WeekSweepTimes != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(WeekSweepTimes);
		}
		if (TotalSweepTimes != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(TotalSweepTimes);
		}
		if (SweepRewardNum != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(SweepRewardNum);
		}
		if (NextWeeklyRefreshTime != 0L)
		{
			p1.WriteRawTag(96);
			p1.WriteInt64(NextWeeklyRefreshTime);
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
		if (BaseInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BaseInfo);
		}
		if (FirstHalfPass)
		{
			num += 2;
		}
		if (FirstHalfRewardGet)
		{
			num += 2;
		}
		num += FirstHalfCharSimpleInfos_.CalculateSize(_repeated_FirstHalfCharSimpleInfos_codec);
		num += FirstHalfAchievementIds_.CalculateSize(_repeated_FirstHalfAchievementIds_codec);
		if (SecondTopDamage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SecondTopDamage);
		}
		num += SecondFormationCharIds_.CalculateSize(_repeated_SecondFormationCharIds_codec);
		if (SecondCompetedInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(SecondCompetedInfo);
		}
		if (WeekSweepTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeekSweepTimes);
		}
		if (TotalSweepTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalSweepTimes);
		}
		if (SweepRewardNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SweepRewardNum);
		}
		if (NextWeeklyRefreshTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NextWeeklyRefreshTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProAbyssChallengeCurRoundInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.BaseInfo_ != null)
		{
			if (BaseInfo_ == null)
			{
				BaseInfo_ = new ProAbyssChallengeRoundGlobalInfo();
			}
			BaseInfo.MergeFrom(p1.BaseInfo);
		}
		if (p1.FirstHalfPass)
		{
			FirstHalfPass = p1.FirstHalfPass;
		}
		if (p1.FirstHalfRewardGet)
		{
			FirstHalfRewardGet = p1.FirstHalfRewardGet;
		}
		FirstHalfCharSimpleInfos_.Add(p1.FirstHalfCharSimpleInfos_);
		FirstHalfAchievementIds_.Add(p1.FirstHalfAchievementIds_);
		if (p1.SecondTopDamage != 0)
		{
			SecondTopDamage = p1.SecondTopDamage;
		}
		SecondFormationCharIds_.Add(p1.SecondFormationCharIds_);
		if (p1.SecondCompetedInfo_ != null)
		{
			if (SecondCompetedInfo_ == null)
			{
				SecondCompetedInfo_ = new ProAbysslChallengeNewHardCompletedInfo();
			}
			SecondCompetedInfo.MergeFrom(p1.SecondCompetedInfo);
		}
		if (p1.WeekSweepTimes != 0)
		{
			WeekSweepTimes = p1.WeekSweepTimes;
		}
		if (p1.TotalSweepTimes != 0)
		{
			TotalSweepTimes = p1.TotalSweepTimes;
		}
		if (p1.SweepRewardNum != 0)
		{
			SweepRewardNum = p1.SweepRewardNum;
		}
		if (p1.NextWeeklyRefreshTime != 0L)
		{
			NextWeeklyRefreshTime = p1.NextWeeklyRefreshTime;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
			case 10u:
				if (BaseInfo_ == null)
				{
					BaseInfo_ = new ProAbyssChallengeRoundGlobalInfo();
				}
				p1.ReadMessage(BaseInfo_);
				break;
			case 16u:
				FirstHalfPass = p1.ReadBool();
				break;
			case 24u:
				FirstHalfRewardGet = p1.ReadBool();
				break;
			case 34u:
				FirstHalfCharSimpleInfos_.AddEntriesFrom(p1, _repeated_FirstHalfCharSimpleInfos_codec);
				break;
			case 40u:
			case 42u:
				FirstHalfAchievementIds_.AddEntriesFrom(p1, _repeated_FirstHalfAchievementIds_codec);
				break;
			case 48u:
				SecondTopDamage = p1.ReadInt32();
				break;
			case 56u:
			case 58u:
				SecondFormationCharIds_.AddEntriesFrom(p1, _repeated_SecondFormationCharIds_codec);
				break;
			case 66u:
				if (SecondCompetedInfo_ == null)
				{
					SecondCompetedInfo_ = new ProAbysslChallengeNewHardCompletedInfo();
				}
				p1.ReadMessage(SecondCompetedInfo_);
				break;
			case 72u:
				WeekSweepTimes = p1.ReadInt32();
				break;
			case 80u:
				TotalSweepTimes = p1.ReadInt32();
				break;
			case 88u:
				SweepRewardNum = p1.ReadInt32();
				break;
			case 96u:
				NextWeeklyRefreshTime = p1.ReadInt64();
				break;
			}
		}
	}
}
