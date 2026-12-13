using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPeakArenaSeasonInfo : IMessage<ProPeakArenaSeasonInfo>, IMessage, IEquatable<ProPeakArenaSeasonInfo>, IDeepCloneable<ProPeakArenaSeasonInfo>
{
	private static readonly MessageParser<ProPeakArenaSeasonInfo> _parser = new MessageParser<ProPeakArenaSeasonInfo>(() => new ProPeakArenaSeasonInfo());

	private UnknownFieldSet _unknownFields;

	public const int WeekFirstWinDateFieldNumber = 4;

	private long WeekFirstWinDate_;

	public const int WeekFirstWinRewardStatusFieldNumber = 5;

	private int WeekFirstWinRewardStatus_;

	public const int LeisureMatchFieldNumber = 6;

	private ProPeakArenaMatchStats LeisureMatch_;

	public const int RankingMatchFieldNumber = 7;

	private ProPeakArenaMatchStats RankingMatch_;

	public const int WeekGradeRewardAcquiredFieldNumber = 8;

	private static readonly FieldCodec<string> _repeated_WeekGradeRewardAcquired_codec = FieldCodec.ForString(66u);

	private readonly RepeatedField<string> WeekGradeRewardAcquired_ = new RepeatedField<string>();

	public const int ReachGradeRewardAcquiredFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_ReachGradeRewardAcquired_codec = FieldCodec.ForInt32(74u);

	private readonly RepeatedField<int> ReachGradeRewardAcquired_ = new RepeatedField<int>();

	public const int HistoricalScoreInfosFieldNumber = 10;

	private static readonly FieldCodec<ProDictionary> _repeated_HistoricalScoreInfos_codec = FieldCodec.ForMessage(82u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> HistoricalScoreInfos_ = new RepeatedField<ProDictionary>();

	public const int BetInfoFieldNumber = 11;

	private ProPeakArenaBetInfo BetInfo_;

	public const int ProtectItemUseCountFieldNumber = 12;

	private int ProtectItemUseCount_;

	[DebuggerNonUserCode]
	public static MessageParser<ProPeakArenaSeasonInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public long WeekFirstWinDate
	{
		get
		{
			return WeekFirstWinDate_;
		}
		set
		{
			WeekFirstWinDate_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WeekFirstWinRewardStatus
	{
		get
		{
			return WeekFirstWinRewardStatus_;
		}
		set
		{
			WeekFirstWinRewardStatus_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPeakArenaMatchStats LeisureMatch
	{
		get
		{
			return LeisureMatch_;
		}
		set
		{
			LeisureMatch_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPeakArenaMatchStats RankingMatch
	{
		get
		{
			return RankingMatch_;
		}
		set
		{
			RankingMatch_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> WeekGradeRewardAcquired => WeekGradeRewardAcquired_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ReachGradeRewardAcquired => ReachGradeRewardAcquired_;

	[DebuggerNonUserCode]
	public RepeatedField<ProDictionary> HistoricalScoreInfos => HistoricalScoreInfos_;

	[DebuggerNonUserCode]
	public ProPeakArenaBetInfo BetInfo
	{
		get
		{
			return BetInfo_;
		}
		set
		{
			BetInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ProtectItemUseCount
	{
		get
		{
			return ProtectItemUseCount_;
		}
		set
		{
			ProtectItemUseCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPeakArenaSeasonInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProPeakArenaSeasonInfo(ProPeakArenaSeasonInfo _1)
		: this()
	{
		WeekFirstWinDate_ = _1.WeekFirstWinDate_;
		WeekFirstWinRewardStatus_ = _1.WeekFirstWinRewardStatus_;
		LeisureMatch_ = ((_1.LeisureMatch_ != null) ? _1.LeisureMatch_.Clone() : null);
		RankingMatch_ = ((_1.RankingMatch_ != null) ? _1.RankingMatch_.Clone() : null);
		WeekGradeRewardAcquired_ = _1.WeekGradeRewardAcquired_.Clone();
		ReachGradeRewardAcquired_ = _1.ReachGradeRewardAcquired_.Clone();
		HistoricalScoreInfos_ = _1.HistoricalScoreInfos_.Clone();
		BetInfo_ = ((_1.BetInfo_ != null) ? _1.BetInfo_.Clone() : null);
		ProtectItemUseCount_ = _1.ProtectItemUseCount_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPeakArenaSeasonInfo Clone()
	{
		return new ProPeakArenaSeasonInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProPeakArenaSeasonInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPeakArenaSeasonInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (WeekFirstWinDate != _1.WeekFirstWinDate)
		{
			return false;
		}
		if (WeekFirstWinRewardStatus != _1.WeekFirstWinRewardStatus)
		{
			return false;
		}
		if (!object.Equals(LeisureMatch, _1.LeisureMatch))
		{
			return false;
		}
		if (!object.Equals(RankingMatch, _1.RankingMatch))
		{
			return false;
		}
		if (!WeekGradeRewardAcquired_.Equals(_1.WeekGradeRewardAcquired_))
		{
			return false;
		}
		if (!ReachGradeRewardAcquired_.Equals(_1.ReachGradeRewardAcquired_))
		{
			return false;
		}
		if (!HistoricalScoreInfos_.Equals(_1.HistoricalScoreInfos_))
		{
			return false;
		}
		if (!object.Equals(BetInfo, _1.BetInfo))
		{
			return false;
		}
		if (ProtectItemUseCount != _1.ProtectItemUseCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (WeekFirstWinDate != 0L)
		{
			num ^= WeekFirstWinDate.GetHashCode();
		}
		if (WeekFirstWinRewardStatus != 0)
		{
			num ^= WeekFirstWinRewardStatus.GetHashCode();
		}
		if (LeisureMatch_ != null)
		{
			num ^= LeisureMatch.GetHashCode();
		}
		if (RankingMatch_ != null)
		{
			num ^= RankingMatch.GetHashCode();
		}
		num ^= WeekGradeRewardAcquired_.GetHashCode();
		num ^= ReachGradeRewardAcquired_.GetHashCode();
		num ^= HistoricalScoreInfos_.GetHashCode();
		if (BetInfo_ != null)
		{
			num ^= BetInfo.GetHashCode();
		}
		if (ProtectItemUseCount != 0)
		{
			num ^= ProtectItemUseCount.GetHashCode();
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
		if (WeekFirstWinDate != 0L)
		{
			_1.WriteRawTag(32);
			_1.WriteInt64(WeekFirstWinDate);
		}
		if (WeekFirstWinRewardStatus != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(WeekFirstWinRewardStatus);
		}
		if (LeisureMatch_ != null)
		{
			_1.WriteRawTag(50);
			_1.WriteMessage(LeisureMatch);
		}
		if (RankingMatch_ != null)
		{
			_1.WriteRawTag(58);
			_1.WriteMessage(RankingMatch);
		}
		WeekGradeRewardAcquired_.WriteTo(_1, _repeated_WeekGradeRewardAcquired_codec);
		ReachGradeRewardAcquired_.WriteTo(_1, _repeated_ReachGradeRewardAcquired_codec);
		HistoricalScoreInfos_.WriteTo(_1, _repeated_HistoricalScoreInfos_codec);
		if (BetInfo_ != null)
		{
			_1.WriteRawTag(90);
			_1.WriteMessage(BetInfo);
		}
		if (ProtectItemUseCount != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(ProtectItemUseCount);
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
		if (WeekFirstWinDate != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(WeekFirstWinDate);
		}
		if (WeekFirstWinRewardStatus != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeekFirstWinRewardStatus);
		}
		if (LeisureMatch_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LeisureMatch);
		}
		if (RankingMatch_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(RankingMatch);
		}
		num += WeekGradeRewardAcquired_.CalculateSize(_repeated_WeekGradeRewardAcquired_codec);
		num += ReachGradeRewardAcquired_.CalculateSize(_repeated_ReachGradeRewardAcquired_codec);
		num += HistoricalScoreInfos_.CalculateSize(_repeated_HistoricalScoreInfos_codec);
		if (BetInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BetInfo);
		}
		if (ProtectItemUseCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ProtectItemUseCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProPeakArenaSeasonInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.WeekFirstWinDate != 0L)
		{
			WeekFirstWinDate = _1.WeekFirstWinDate;
		}
		if (_1.WeekFirstWinRewardStatus != 0)
		{
			WeekFirstWinRewardStatus = _1.WeekFirstWinRewardStatus;
		}
		if (_1.LeisureMatch_ != null)
		{
			if (LeisureMatch_ == null)
			{
				LeisureMatch_ = new ProPeakArenaMatchStats();
			}
			LeisureMatch.MergeFrom(_1.LeisureMatch);
		}
		if (_1.RankingMatch_ != null)
		{
			if (RankingMatch_ == null)
			{
				RankingMatch_ = new ProPeakArenaMatchStats();
			}
			RankingMatch.MergeFrom(_1.RankingMatch);
		}
		WeekGradeRewardAcquired_.Add(_1.WeekGradeRewardAcquired_);
		ReachGradeRewardAcquired_.Add(_1.ReachGradeRewardAcquired_);
		HistoricalScoreInfos_.Add(_1.HistoricalScoreInfos_);
		if (_1.BetInfo_ != null)
		{
			if (BetInfo_ == null)
			{
				BetInfo_ = new ProPeakArenaBetInfo();
			}
			BetInfo.MergeFrom(_1.BetInfo);
		}
		if (_1.ProtectItemUseCount != 0)
		{
			ProtectItemUseCount = _1.ProtectItemUseCount;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
			case 32u:
				WeekFirstWinDate = _1.ReadInt64();
				break;
			case 40u:
				WeekFirstWinRewardStatus = _1.ReadInt32();
				break;
			case 50u:
				if (LeisureMatch_ == null)
				{
					LeisureMatch_ = new ProPeakArenaMatchStats();
				}
				_1.ReadMessage(LeisureMatch_);
				break;
			case 58u:
				if (RankingMatch_ == null)
				{
					RankingMatch_ = new ProPeakArenaMatchStats();
				}
				_1.ReadMessage(RankingMatch_);
				break;
			case 66u:
				WeekGradeRewardAcquired_.AddEntriesFrom(_1, _repeated_WeekGradeRewardAcquired_codec);
				break;
			case 72u:
			case 74u:
				ReachGradeRewardAcquired_.AddEntriesFrom(_1, _repeated_ReachGradeRewardAcquired_codec);
				break;
			case 82u:
				HistoricalScoreInfos_.AddEntriesFrom(_1, _repeated_HistoricalScoreInfos_codec);
				break;
			case 90u:
				if (BetInfo_ == null)
				{
					BetInfo_ = new ProPeakArenaBetInfo();
				}
				_1.ReadMessage(BetInfo_);
				break;
			case 96u:
				ProtectItemUseCount = _1.ReadInt32();
				break;
			}
		}
	}
}
