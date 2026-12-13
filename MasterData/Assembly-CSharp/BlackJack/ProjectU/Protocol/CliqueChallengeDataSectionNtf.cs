using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CliqueChallengeDataSectionNtf : IMessage<CliqueChallengeDataSectionNtf>, IMessage, IEquatable<CliqueChallengeDataSectionNtf>, IDeepCloneable<CliqueChallengeDataSectionNtf>
{
	private static readonly MessageParser<CliqueChallengeDataSectionNtf> _parser = new MessageParser<CliqueChallengeDataSectionNtf>(() => new CliqueChallengeDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int AlreadyPassNormalLevelInfosFieldNumber = 2;

	private static readonly MapField<int, int>.Codec _map_AlreadyPassNormalLevelInfos_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 18u);

	private readonly MapField<int, int> AlreadyPassNormalLevelInfos_ = new MapField<int, int>();

	public const int AlreadyPassChallengeLevelInfosFieldNumber = 3;

	private static readonly MapField<int, int>.Codec _map_AlreadyPassChallengeLevelInfos_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 26u);

	private readonly MapField<int, int> AlreadyPassChallengeLevelInfos_ = new MapField<int, int>();

	public const int LevelId2EventsFieldNumber = 4;

	private static readonly MapField<int, ProCliqueChallengeEventInfo>.Codec _map_LevelId2Events_codec = new MapField<int, ProCliqueChallengeEventInfo>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, ProCliqueChallengeEventInfo.Parser), 34u);

	private readonly MapField<int, ProCliqueChallengeEventInfo> LevelId2Events_ = new MapField<int, ProCliqueChallengeEventInfo>();

	public const int TodayUsedSweepTimesFieldNumber = 5;

	private int TodayUsedSweepTimes_;

	public const int TodayUsedCollectTimesFieldNumber = 6;

	private int TodayUsedCollectTimes_;

	public const int CliqueChallengeHighestScoreFieldNumber = 7;

	private static readonly MapField<int, int>.Codec _map_CliqueChallengeHighestScore_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 58u);

	private readonly MapField<int, int> CliqueChallengeHighestScore_ = new MapField<int, int>();

	public const int EntryInfosFieldNumber = 8;

	private static readonly MapField<int, ProCliqueChallengeEntryInfo>.Codec _map_EntryInfos_codec = new MapField<int, ProCliqueChallengeEntryInfo>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, ProCliqueChallengeEntryInfo.Parser), 66u);

	private readonly MapField<int, ProCliqueChallengeEntryInfo> EntryInfos_ = new MapField<int, ProCliqueChallengeEntryInfo>();

	public const int CurWeekEventEditTimesFieldNumber = 9;

	private int CurWeekEventEditTimes_;

	public const int AccumulateSweepTimesFieldNumber = 10;

	private int AccumulateSweepTimes_;

	public const int AccumulateCollectTimesFieldNumber = 11;

	private int AccumulateCollectTimes_;

	public const int LeftSweepTimesFieldNumber = 12;

	private int LeftSweepTimes_;

	public const int LeftCollectTimesFieldNumber = 13;

	private int LeftCollectTimes_;

	public const int SparringMatchInfosFieldNumber = 14;

	private static readonly MapField<int, ProCliqueChallengeSparringMatchInfo>.Codec _map_SparringMatchInfos_codec = new MapField<int, ProCliqueChallengeSparringMatchInfo>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, ProCliqueChallengeSparringMatchInfo.Parser), 114u);

	private readonly MapField<int, ProCliqueChallengeSparringMatchInfo> SparringMatchInfos_ = new MapField<int, ProCliqueChallengeSparringMatchInfo>();

	public const int SMatchChallengeInfosFieldNumber = 15;

	private static readonly MapField<int, ProCliqueChallengeSMatchChallengeInfo>.Codec _map_SMatchChallengeInfos_codec = new MapField<int, ProCliqueChallengeSMatchChallengeInfo>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, ProCliqueChallengeSMatchChallengeInfo.Parser), 122u);

	private readonly MapField<int, ProCliqueChallengeSMatchChallengeInfo> SMatchChallengeInfos_ = new MapField<int, ProCliqueChallengeSMatchChallengeInfo>();

	public const int CollectLimitOpensFieldNumber = 16;

	private static readonly MapField<int, ProCliqueChallengeCollectLimitOpenInfo>.Codec _map_CollectLimitOpens_codec = new MapField<int, ProCliqueChallengeCollectLimitOpenInfo>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, ProCliqueChallengeCollectLimitOpenInfo.Parser), 130u);

	private readonly MapField<int, ProCliqueChallengeCollectLimitOpenInfo> CollectLimitOpens_ = new MapField<int, ProCliqueChallengeCollectLimitOpenInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<CliqueChallengeDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(54);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint Version
	{
		get
		{
			return Version_;
		}
		set
		{
			Version_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, int> AlreadyPassNormalLevelInfos => AlreadyPassNormalLevelInfos_;

	[DebuggerNonUserCode]
	public MapField<int, int> AlreadyPassChallengeLevelInfos => AlreadyPassChallengeLevelInfos_;

	[DebuggerNonUserCode]
	public MapField<int, ProCliqueChallengeEventInfo> LevelId2Events => LevelId2Events_;

	[DebuggerNonUserCode]
	public int TodayUsedSweepTimes
	{
		get
		{
			return TodayUsedSweepTimes_;
		}
		set
		{
			TodayUsedSweepTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TodayUsedCollectTimes
	{
		get
		{
			return TodayUsedCollectTimes_;
		}
		set
		{
			TodayUsedCollectTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, int> CliqueChallengeHighestScore => CliqueChallengeHighestScore_;

	[DebuggerNonUserCode]
	public MapField<int, ProCliqueChallengeEntryInfo> EntryInfos => EntryInfos_;

	[DebuggerNonUserCode]
	public int CurWeekEventEditTimes
	{
		get
		{
			return CurWeekEventEditTimes_;
		}
		set
		{
			CurWeekEventEditTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AccumulateSweepTimes
	{
		get
		{
			return AccumulateSweepTimes_;
		}
		set
		{
			AccumulateSweepTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AccumulateCollectTimes
	{
		get
		{
			return AccumulateCollectTimes_;
		}
		set
		{
			AccumulateCollectTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LeftSweepTimes
	{
		get
		{
			return LeftSweepTimes_;
		}
		set
		{
			LeftSweepTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LeftCollectTimes
	{
		get
		{
			return LeftCollectTimes_;
		}
		set
		{
			LeftCollectTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, ProCliqueChallengeSparringMatchInfo> SparringMatchInfos => SparringMatchInfos_;

	[DebuggerNonUserCode]
	public MapField<int, ProCliqueChallengeSMatchChallengeInfo> SMatchChallengeInfos => SMatchChallengeInfos_;

	[DebuggerNonUserCode]
	public MapField<int, ProCliqueChallengeCollectLimitOpenInfo> CollectLimitOpens => CollectLimitOpens_;

	[DebuggerNonUserCode]
	public CliqueChallengeDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public CliqueChallengeDataSectionNtf(CliqueChallengeDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		AlreadyPassNormalLevelInfos_ = _1.AlreadyPassNormalLevelInfos_.Clone();
		AlreadyPassChallengeLevelInfos_ = _1.AlreadyPassChallengeLevelInfos_.Clone();
		LevelId2Events_ = _1.LevelId2Events_.Clone();
		TodayUsedSweepTimes_ = _1.TodayUsedSweepTimes_;
		TodayUsedCollectTimes_ = _1.TodayUsedCollectTimes_;
		CliqueChallengeHighestScore_ = _1.CliqueChallengeHighestScore_.Clone();
		EntryInfos_ = _1.EntryInfos_.Clone();
		CurWeekEventEditTimes_ = _1.CurWeekEventEditTimes_;
		AccumulateSweepTimes_ = _1.AccumulateSweepTimes_;
		AccumulateCollectTimes_ = _1.AccumulateCollectTimes_;
		LeftSweepTimes_ = _1.LeftSweepTimes_;
		LeftCollectTimes_ = _1.LeftCollectTimes_;
		SparringMatchInfos_ = _1.SparringMatchInfos_.Clone();
		SMatchChallengeInfos_ = _1.SMatchChallengeInfos_.Clone();
		CollectLimitOpens_ = _1.CollectLimitOpens_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CliqueChallengeDataSectionNtf Clone()
	{
		return new CliqueChallengeDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CliqueChallengeDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(CliqueChallengeDataSectionNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Version != _1.Version)
		{
			return false;
		}
		if (!AlreadyPassNormalLevelInfos.Equals(_1.AlreadyPassNormalLevelInfos))
		{
			return false;
		}
		if (!AlreadyPassChallengeLevelInfos.Equals(_1.AlreadyPassChallengeLevelInfos))
		{
			return false;
		}
		if (!LevelId2Events.Equals(_1.LevelId2Events))
		{
			return false;
		}
		if (TodayUsedSweepTimes != _1.TodayUsedSweepTimes)
		{
			return false;
		}
		if (TodayUsedCollectTimes != _1.TodayUsedCollectTimes)
		{
			return false;
		}
		if (!CliqueChallengeHighestScore.Equals(_1.CliqueChallengeHighestScore))
		{
			return false;
		}
		if (!EntryInfos.Equals(_1.EntryInfos))
		{
			return false;
		}
		if (CurWeekEventEditTimes != _1.CurWeekEventEditTimes)
		{
			return false;
		}
		if (AccumulateSweepTimes != _1.AccumulateSweepTimes)
		{
			return false;
		}
		if (AccumulateCollectTimes != _1.AccumulateCollectTimes)
		{
			return false;
		}
		if (LeftSweepTimes != _1.LeftSweepTimes)
		{
			return false;
		}
		if (LeftCollectTimes != _1.LeftCollectTimes)
		{
			return false;
		}
		if (!SparringMatchInfos.Equals(_1.SparringMatchInfos))
		{
			return false;
		}
		if (!SMatchChallengeInfos.Equals(_1.SMatchChallengeInfos))
		{
			return false;
		}
		if (!CollectLimitOpens.Equals(_1.CollectLimitOpens))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
		}
		num ^= AlreadyPassNormalLevelInfos.GetHashCode();
		num ^= AlreadyPassChallengeLevelInfos.GetHashCode();
		num ^= LevelId2Events.GetHashCode();
		if (TodayUsedSweepTimes != 0)
		{
			num ^= TodayUsedSweepTimes.GetHashCode();
		}
		if (TodayUsedCollectTimes != 0)
		{
			num ^= TodayUsedCollectTimes.GetHashCode();
		}
		num ^= CliqueChallengeHighestScore.GetHashCode();
		num ^= EntryInfos.GetHashCode();
		if (CurWeekEventEditTimes != 0)
		{
			num ^= CurWeekEventEditTimes.GetHashCode();
		}
		if (AccumulateSweepTimes != 0)
		{
			num ^= AccumulateSweepTimes.GetHashCode();
		}
		if (AccumulateCollectTimes != 0)
		{
			num ^= AccumulateCollectTimes.GetHashCode();
		}
		if (LeftSweepTimes != 0)
		{
			num ^= LeftSweepTimes.GetHashCode();
		}
		if (LeftCollectTimes != 0)
		{
			num ^= LeftCollectTimes.GetHashCode();
		}
		num ^= SparringMatchInfos.GetHashCode();
		num ^= SMatchChallengeInfos.GetHashCode();
		num ^= CollectLimitOpens.GetHashCode();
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
		if (Version != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt32(Version);
		}
		AlreadyPassNormalLevelInfos_.WriteTo(_1, _map_AlreadyPassNormalLevelInfos_codec);
		AlreadyPassChallengeLevelInfos_.WriteTo(_1, _map_AlreadyPassChallengeLevelInfos_codec);
		LevelId2Events_.WriteTo(_1, _map_LevelId2Events_codec);
		if (TodayUsedSweepTimes != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(TodayUsedSweepTimes);
		}
		if (TodayUsedCollectTimes != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(TodayUsedCollectTimes);
		}
		CliqueChallengeHighestScore_.WriteTo(_1, _map_CliqueChallengeHighestScore_codec);
		EntryInfos_.WriteTo(_1, _map_EntryInfos_codec);
		if (CurWeekEventEditTimes != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(CurWeekEventEditTimes);
		}
		if (AccumulateSweepTimes != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(AccumulateSweepTimes);
		}
		if (AccumulateCollectTimes != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(AccumulateCollectTimes);
		}
		if (LeftSweepTimes != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(LeftSweepTimes);
		}
		if (LeftCollectTimes != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(LeftCollectTimes);
		}
		SparringMatchInfos_.WriteTo(_1, _map_SparringMatchInfos_codec);
		SMatchChallengeInfos_.WriteTo(_1, _map_SMatchChallengeInfos_codec);
		CollectLimitOpens_.WriteTo(_1, _map_CollectLimitOpens_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Version);
		}
		num += AlreadyPassNormalLevelInfos_.CalculateSize(_map_AlreadyPassNormalLevelInfos_codec);
		num += AlreadyPassChallengeLevelInfos_.CalculateSize(_map_AlreadyPassChallengeLevelInfos_codec);
		num += LevelId2Events_.CalculateSize(_map_LevelId2Events_codec);
		if (TodayUsedSweepTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TodayUsedSweepTimes);
		}
		if (TodayUsedCollectTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TodayUsedCollectTimes);
		}
		num += CliqueChallengeHighestScore_.CalculateSize(_map_CliqueChallengeHighestScore_codec);
		num += EntryInfos_.CalculateSize(_map_EntryInfos_codec);
		if (CurWeekEventEditTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurWeekEventEditTimes);
		}
		if (AccumulateSweepTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AccumulateSweepTimes);
		}
		if (AccumulateCollectTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AccumulateCollectTimes);
		}
		if (LeftSweepTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LeftSweepTimes);
		}
		if (LeftCollectTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LeftCollectTimes);
		}
		num += SparringMatchInfos_.CalculateSize(_map_SparringMatchInfos_codec);
		num += SMatchChallengeInfos_.CalculateSize(_map_SMatchChallengeInfos_codec);
		num += CollectLimitOpens_.CalculateSize(_map_CollectLimitOpens_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CliqueChallengeDataSectionNtf _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			AlreadyPassNormalLevelInfos_.Add(_1.AlreadyPassNormalLevelInfos_);
			AlreadyPassChallengeLevelInfos_.Add(_1.AlreadyPassChallengeLevelInfos_);
			LevelId2Events_.Add(_1.LevelId2Events_);
			if (_1.TodayUsedSweepTimes != 0)
			{
				TodayUsedSweepTimes = _1.TodayUsedSweepTimes;
			}
			if (_1.TodayUsedCollectTimes != 0)
			{
				TodayUsedCollectTimes = _1.TodayUsedCollectTimes;
			}
			CliqueChallengeHighestScore_.Add(_1.CliqueChallengeHighestScore_);
			EntryInfos_.Add(_1.EntryInfos_);
			if (_1.CurWeekEventEditTimes != 0)
			{
				CurWeekEventEditTimes = _1.CurWeekEventEditTimes;
			}
			if (_1.AccumulateSweepTimes != 0)
			{
				AccumulateSweepTimes = _1.AccumulateSweepTimes;
			}
			if (_1.AccumulateCollectTimes != 0)
			{
				AccumulateCollectTimes = _1.AccumulateCollectTimes;
			}
			if (_1.LeftSweepTimes != 0)
			{
				LeftSweepTimes = _1.LeftSweepTimes;
			}
			if (_1.LeftCollectTimes != 0)
			{
				LeftCollectTimes = _1.LeftCollectTimes;
			}
			SparringMatchInfos_.Add(_1.SparringMatchInfos_);
			SMatchChallengeInfos_.Add(_1.SMatchChallengeInfos_);
			CollectLimitOpens_.Add(_1.CollectLimitOpens_);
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
				Version = _1.ReadUInt32();
				break;
			case 18u:
				AlreadyPassNormalLevelInfos_.AddEntriesFrom(_1, _map_AlreadyPassNormalLevelInfos_codec);
				break;
			case 26u:
				AlreadyPassChallengeLevelInfos_.AddEntriesFrom(_1, _map_AlreadyPassChallengeLevelInfos_codec);
				break;
			case 34u:
				LevelId2Events_.AddEntriesFrom(_1, _map_LevelId2Events_codec);
				break;
			case 40u:
				TodayUsedSweepTimes = _1.ReadInt32();
				break;
			case 48u:
				TodayUsedCollectTimes = _1.ReadInt32();
				break;
			case 58u:
				CliqueChallengeHighestScore_.AddEntriesFrom(_1, _map_CliqueChallengeHighestScore_codec);
				break;
			case 66u:
				EntryInfos_.AddEntriesFrom(_1, _map_EntryInfos_codec);
				break;
			case 72u:
				CurWeekEventEditTimes = _1.ReadInt32();
				break;
			case 80u:
				AccumulateSweepTimes = _1.ReadInt32();
				break;
			case 88u:
				AccumulateCollectTimes = _1.ReadInt32();
				break;
			case 96u:
				LeftSweepTimes = _1.ReadInt32();
				break;
			case 104u:
				LeftCollectTimes = _1.ReadInt32();
				break;
			case 114u:
				SparringMatchInfos_.AddEntriesFrom(_1, _map_SparringMatchInfos_codec);
				break;
			case 122u:
				SMatchChallengeInfos_.AddEntriesFrom(_1, _map_SMatchChallengeInfos_codec);
				break;
			case 130u:
				CollectLimitOpens_.AddEntriesFrom(_1, _map_CollectLimitOpens_codec);
				break;
			}
		}
	}
}
