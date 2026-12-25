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
	public ProBotGameGSEntryInfo(ProBotGameGSEntryInfo p1)
		: this()
	{
		MissionRewardGet_ = p1.MissionRewardGet_.Clone();
		BattleMissionRewardGet_ = p1.BattleMissionRewardGet_.Clone();
		DisplayInfo_ = ((p1.DisplayInfo_ != null) ? p1.DisplayInfo_.Clone() : null);
		EntryId_ = p1.EntryId_;
		IsJoin_ = p1.IsJoin_;
		BattleRewardScore_ = p1.BattleRewardScore_;
		HisBattleScore_ = p1.HisBattleScore_;
		MatchStartTime_ = p1.MatchStartTime_;
		SeasonEndTime_ = p1.SeasonEndTime_;
		HisReportId_ = p1.HisReportId_;
		IsSyncInstance_ = p1.IsSyncInstance_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBotGameGSEntryInfo Clone()
	{
		return new ProBotGameGSEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProBotGameGSEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBotGameGSEntryInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!MissionRewardGet.Equals(p1.MissionRewardGet))
		{
			return false;
		}
		if (!BattleMissionRewardGet.Equals(p1.BattleMissionRewardGet))
		{
			return false;
		}
		if (!object.Equals(DisplayInfo, p1.DisplayInfo))
		{
			return false;
		}
		if (EntryId != p1.EntryId)
		{
			return false;
		}
		if (IsJoin != p1.IsJoin)
		{
			return false;
		}
		if (BattleRewardScore != p1.BattleRewardScore)
		{
			return false;
		}
		if (HisBattleScore != p1.HisBattleScore)
		{
			return false;
		}
		if (MatchStartTime != p1.MatchStartTime)
		{
			return false;
		}
		if (SeasonEndTime != p1.SeasonEndTime)
		{
			return false;
		}
		if (HisReportId != p1.HisReportId)
		{
			return false;
		}
		if (IsSyncInstance != p1.IsSyncInstance)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		MissionRewardGet_.WriteTo(p1, _map_MissionRewardGet_codec);
		BattleMissionRewardGet_.WriteTo(p1, _map_BattleMissionRewardGet_codec);
		if (DisplayInfo_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(DisplayInfo);
		}
		if (EntryId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(EntryId);
		}
		if (IsJoin)
		{
			p1.WriteRawTag(40);
			p1.WriteBool(IsJoin);
		}
		if (BattleRewardScore != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(BattleRewardScore);
		}
		if (HisBattleScore != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(HisBattleScore);
		}
		if (MatchStartTime != 0L)
		{
			p1.WriteRawTag(72);
			p1.WriteInt64(MatchStartTime);
		}
		if (SeasonEndTime != 0L)
		{
			p1.WriteRawTag(80);
			p1.WriteInt64(SeasonEndTime);
		}
		if (HisReportId != 0L)
		{
			p1.WriteRawTag(88);
			p1.WriteUInt64(HisReportId);
		}
		if (IsSyncInstance)
		{
			p1.WriteRawTag(96);
			p1.WriteBool(IsSyncInstance);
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
	public void MergeFrom(ProBotGameGSEntryInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		MissionRewardGet_.Add(p1.MissionRewardGet_);
		BattleMissionRewardGet_.Add(p1.BattleMissionRewardGet_);
		if (p1.DisplayInfo_ != null)
		{
			if (DisplayInfo_ == null)
			{
				DisplayInfo_ = new ProBotGameDisplayInfo();
			}
			DisplayInfo.MergeFrom(p1.DisplayInfo);
		}
		if (p1.EntryId != 0)
		{
			EntryId = p1.EntryId;
		}
		if (p1.IsJoin)
		{
			IsJoin = p1.IsJoin;
		}
		if (p1.BattleRewardScore != 0)
		{
			BattleRewardScore = p1.BattleRewardScore;
		}
		if (p1.HisBattleScore != 0)
		{
			HisBattleScore = p1.HisBattleScore;
		}
		if (p1.MatchStartTime != 0L)
		{
			MatchStartTime = p1.MatchStartTime;
		}
		if (p1.SeasonEndTime != 0L)
		{
			SeasonEndTime = p1.SeasonEndTime;
		}
		if (p1.HisReportId != 0L)
		{
			HisReportId = p1.HisReportId;
		}
		if (p1.IsSyncInstance)
		{
			IsSyncInstance = p1.IsSyncInstance;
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
				MissionRewardGet_.AddEntriesFrom(p1, _map_MissionRewardGet_codec);
				break;
			case 18u:
				BattleMissionRewardGet_.AddEntriesFrom(p1, _map_BattleMissionRewardGet_codec);
				break;
			case 26u:
				if (DisplayInfo_ == null)
				{
					DisplayInfo_ = new ProBotGameDisplayInfo();
				}
				p1.ReadMessage(DisplayInfo_);
				break;
			case 32u:
				EntryId = p1.ReadInt32();
				break;
			case 40u:
				IsJoin = p1.ReadBool();
				break;
			case 56u:
				BattleRewardScore = p1.ReadInt32();
				break;
			case 64u:
				HisBattleScore = p1.ReadInt32();
				break;
			case 72u:
				MatchStartTime = p1.ReadInt64();
				break;
			case 80u:
				SeasonEndTime = p1.ReadInt64();
				break;
			case 88u:
				HisReportId = p1.ReadUInt64();
				break;
			case 96u:
				IsSyncInstance = p1.ReadBool();
				break;
			}
		}
	}
}
