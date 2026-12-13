using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBotGameGSEntryInfo : IMessage<ProBotGameGSEntryInfo>, IMessage, IEquatable<ProBotGameGSEntryInfo>, IDeepCloneable<ProBotGameGSEntryInfo>
{
	private static readonly MessageParser<ProBotGameGSEntryInfo> _parser = new MessageParser<ProBotGameGSEntryInfo>(() => new ProBotGameGSEntryInfo());

	private UnknownFieldSet _unknownFields;

	public const int MissionRewardGetFieldNumber = 1;

	private static readonly MapField<int, bool>.Codec _map_MissionRewardGet_codec = new MapField<int, bool>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForBool(16u), 10u);

	private readonly MapField<int, bool> MissionRewardGet_ = new MapField<int, bool>();

	public const int BattleMissionRewardGetFieldNumber = 2;

	private static readonly MapField<int, bool>.Codec _map_BattleMissionRewardGet_codec = new MapField<int, bool>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForBool(16u), 18u);

	private readonly MapField<int, bool> BattleMissionRewardGet_ = new MapField<int, bool>();

	public const int DisplayInfoFieldNumber = 3;

	private ProBotGameDisplayInfo DisplayInfo_;

	public const int EntryIdFieldNumber = 4;

	private int EntryId_;

	public const int IsJoinFieldNumber = 5;

	private bool IsJoin_;

	public const int BattleRewardScoreFieldNumber = 7;

	private int BattleRewardScore_;

	public const int HisBattleScoreFieldNumber = 8;

	private int HisBattleScore_;

	public const int MatchStartTimeFieldNumber = 9;

	private long MatchStartTime_;

	public const int SeasonEndTimeFieldNumber = 10;

	private long SeasonEndTime_;

	public const int HisReportIdFieldNumber = 11;

	private ulong HisReportId_;

	public const int IsSyncInstanceFieldNumber = 12;

	private bool IsSyncInstance_;

	[DebuggerNonUserCode]
	public static MessageParser<ProBotGameGSEntryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BotGameReflection.Descriptor.MessageTypes.get_Item(41);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<int, bool> MissionRewardGet => MissionRewardGet_;

	[DebuggerNonUserCode]
	public MapField<int, bool> BattleMissionRewardGet => BattleMissionRewardGet_;

	[DebuggerNonUserCode]
	public ProBotGameDisplayInfo DisplayInfo
	{
		get
		{
			return DisplayInfo_;
		}
		set
		{
			DisplayInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EntryId
	{
		get
		{
			return EntryId_;
		}
		set
		{
			EntryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsJoin
	{
		get
		{
			return IsJoin_;
		}
		set
		{
			IsJoin_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleRewardScore
	{
		get
		{
			return BattleRewardScore_;
		}
		set
		{
			BattleRewardScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HisBattleScore
	{
		get
		{
			return HisBattleScore_;
		}
		set
		{
			HisBattleScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long MatchStartTime
	{
		get
		{
			return MatchStartTime_;
		}
		set
		{
			MatchStartTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long SeasonEndTime
	{
		get
		{
			return SeasonEndTime_;
		}
		set
		{
			SeasonEndTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ulong HisReportId
	{
		get
		{
			return HisReportId_;
		}
		set
		{
			HisReportId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsSyncInstance
	{
		get
		{
			return IsSyncInstance_;
		}
		set
		{
			IsSyncInstance_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBotGameGSEntryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBotGameGSEntryInfo(ProBotGameGSEntryInfo _1)
		: this()
	{
		MissionRewardGet_ = _1.MissionRewardGet_.Clone();
		BattleMissionRewardGet_ = _1.BattleMissionRewardGet_.Clone();
		DisplayInfo_ = ((_1.DisplayInfo_ != null) ? _1.DisplayInfo_.Clone() : null);
		EntryId_ = _1.EntryId_;
		IsJoin_ = _1.IsJoin_;
		BattleRewardScore_ = _1.BattleRewardScore_;
		HisBattleScore_ = _1.HisBattleScore_;
		MatchStartTime_ = _1.MatchStartTime_;
		SeasonEndTime_ = _1.SeasonEndTime_;
		HisReportId_ = _1.HisReportId_;
		IsSyncInstance_ = _1.IsSyncInstance_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBotGameGSEntryInfo Clone()
	{
		return new ProBotGameGSEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProBotGameGSEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBotGameGSEntryInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!MissionRewardGet.Equals(_1.MissionRewardGet))
		{
			return false;
		}
		if (!BattleMissionRewardGet.Equals(_1.BattleMissionRewardGet))
		{
			return false;
		}
		if (!object.Equals(DisplayInfo, _1.DisplayInfo))
		{
			return false;
		}
		if (EntryId != _1.EntryId)
		{
			return false;
		}
		if (IsJoin != _1.IsJoin)
		{
			return false;
		}
		if (BattleRewardScore != _1.BattleRewardScore)
		{
			return false;
		}
		if (HisBattleScore != _1.HisBattleScore)
		{
			return false;
		}
		if (MatchStartTime != _1.MatchStartTime)
		{
			return false;
		}
		if (SeasonEndTime != _1.SeasonEndTime)
		{
			return false;
		}
		if (HisReportId != _1.HisReportId)
		{
			return false;
		}
		if (IsSyncInstance != _1.IsSyncInstance)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= MissionRewardGet.GetHashCode();
		num ^= BattleMissionRewardGet.GetHashCode();
		if (DisplayInfo_ != null)
		{
			num ^= DisplayInfo.GetHashCode();
		}
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (IsJoin)
		{
			num ^= IsJoin.GetHashCode();
		}
		if (BattleRewardScore != 0)
		{
			num ^= BattleRewardScore.GetHashCode();
		}
		if (HisBattleScore != 0)
		{
			num ^= HisBattleScore.GetHashCode();
		}
		if (MatchStartTime != 0L)
		{
			num ^= MatchStartTime.GetHashCode();
		}
		if (SeasonEndTime != 0L)
		{
			num ^= SeasonEndTime.GetHashCode();
		}
		if (HisReportId != 0L)
		{
			num ^= HisReportId.GetHashCode();
		}
		if (IsSyncInstance)
		{
			num ^= IsSyncInstance.GetHashCode();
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
		MissionRewardGet_.WriteTo(_1, _map_MissionRewardGet_codec);
		BattleMissionRewardGet_.WriteTo(_1, _map_BattleMissionRewardGet_codec);
		if (DisplayInfo_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(DisplayInfo);
		}
		if (EntryId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(EntryId);
		}
		if (IsJoin)
		{
			_1.WriteRawTag(40);
			_1.WriteBool(IsJoin);
		}
		if (BattleRewardScore != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(BattleRewardScore);
		}
		if (HisBattleScore != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(HisBattleScore);
		}
		if (MatchStartTime != 0L)
		{
			_1.WriteRawTag(72);
			_1.WriteInt64(MatchStartTime);
		}
		if (SeasonEndTime != 0L)
		{
			_1.WriteRawTag(80);
			_1.WriteInt64(SeasonEndTime);
		}
		if (HisReportId != 0L)
		{
			_1.WriteRawTag(88);
			_1.WriteUInt64(HisReportId);
		}
		if (IsSyncInstance)
		{
			_1.WriteRawTag(96);
			_1.WriteBool(IsSyncInstance);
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
		num += MissionRewardGet_.CalculateSize(_map_MissionRewardGet_codec);
		num += BattleMissionRewardGet_.CalculateSize(_map_BattleMissionRewardGet_codec);
		if (DisplayInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DisplayInfo);
		}
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (IsJoin)
		{
			num += 2;
		}
		if (BattleRewardScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleRewardScore);
		}
		if (HisBattleScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HisBattleScore);
		}
		if (MatchStartTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(MatchStartTime);
		}
		if (SeasonEndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SeasonEndTime);
		}
		if (HisReportId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(HisReportId);
		}
		if (IsSyncInstance)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBotGameGSEntryInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		MissionRewardGet_.Add(_1.MissionRewardGet_);
		BattleMissionRewardGet_.Add(_1.BattleMissionRewardGet_);
		if (_1.DisplayInfo_ != null)
		{
			if (DisplayInfo_ == null)
			{
				DisplayInfo_ = new ProBotGameDisplayInfo();
			}
			DisplayInfo.MergeFrom(_1.DisplayInfo);
		}
		if (_1.EntryId != 0)
		{
			EntryId = _1.EntryId;
		}
		if (_1.IsJoin)
		{
			IsJoin = _1.IsJoin;
		}
		if (_1.BattleRewardScore != 0)
		{
			BattleRewardScore = _1.BattleRewardScore;
		}
		if (_1.HisBattleScore != 0)
		{
			HisBattleScore = _1.HisBattleScore;
		}
		if (_1.MatchStartTime != 0L)
		{
			MatchStartTime = _1.MatchStartTime;
		}
		if (_1.SeasonEndTime != 0L)
		{
			SeasonEndTime = _1.SeasonEndTime;
		}
		if (_1.HisReportId != 0L)
		{
			HisReportId = _1.HisReportId;
		}
		if (_1.IsSyncInstance)
		{
			IsSyncInstance = _1.IsSyncInstance;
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
			case 10u:
				MissionRewardGet_.AddEntriesFrom(_1, _map_MissionRewardGet_codec);
				break;
			case 18u:
				BattleMissionRewardGet_.AddEntriesFrom(_1, _map_BattleMissionRewardGet_codec);
				break;
			case 26u:
				if (DisplayInfo_ == null)
				{
					DisplayInfo_ = new ProBotGameDisplayInfo();
				}
				_1.ReadMessage(DisplayInfo_);
				break;
			case 32u:
				EntryId = _1.ReadInt32();
				break;
			case 40u:
				IsJoin = _1.ReadBool();
				break;
			case 56u:
				BattleRewardScore = _1.ReadInt32();
				break;
			case 64u:
				HisBattleScore = _1.ReadInt32();
				break;
			case 72u:
				MatchStartTime = _1.ReadInt64();
				break;
			case 80u:
				SeasonEndTime = _1.ReadInt64();
				break;
			case 88u:
				HisReportId = _1.ReadUInt64();
				break;
			case 96u:
				IsSyncInstance = _1.ReadBool();
				break;
			}
		}
	}
}
