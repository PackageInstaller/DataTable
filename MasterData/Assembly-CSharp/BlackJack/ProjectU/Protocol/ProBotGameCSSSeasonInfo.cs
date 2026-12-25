using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBotGameCSSSeasonInfo : IMessage<ProBotGameCSSSeasonInfo>, IMessage, IEquatable<ProBotGameCSSSeasonInfo>, IDeepCloneable<ProBotGameCSSSeasonInfo>
{
	private static readonly MessageParser<ProBotGameCSSSeasonInfo> _parser = new MessageParser<ProBotGameCSSSeasonInfo>(() => new ProBotGameCSSSeasonInfo());

	private UnknownFieldSet _unknownFields;

	public const int GlobalMissionInfosFieldNumber = 1;

	private static readonly MapField<int, ProBotGameCSSMissionInfo>.Codec _map_GlobalMissionInfos_codec = new MapField<int, ProBotGameCSSMissionInfo>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, ProBotGameCSSMissionInfo.Parser), 10u);

	private readonly MapField<int, ProBotGameCSSMissionInfo> GlobalMissionInfos_ = new MapField<int, ProBotGameCSSMissionInfo>();

	public const int BattleMissionInfosFieldNumber = 2;

	private static readonly MapField<int, ProBotGameCSSBattleMissionInfo>.Codec _map_BattleMissionInfos_codec = new MapField<int, ProBotGameCSSBattleMissionInfo>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, ProBotGameCSSBattleMissionInfo.Parser), 18u);

	private readonly MapField<int, ProBotGameCSSBattleMissionInfo> BattleMissionInfos_ = new MapField<int, ProBotGameCSSBattleMissionInfo>();

	public const int EntryIdFieldNumber = 3;

	private int EntryId_;

	public const int CurStageFieldNumber = 4;

	private int CurStage_;

	public const int MatchStartTimeFieldNumber = 5;

	private long MatchStartTime_;

	public const int SeasonEndTimeFieldNumber = 6;

	private long SeasonEndTime_;

	public const int TotalBotPointsFieldNumber = 7;

	private int TotalBotPoints_;

	public const int SeasonRewardFieldNumber = 8;

	private bool SeasonReward_;

	[DebuggerNonUserCode]
	public static MessageParser<ProBotGameCSSSeasonInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BotGameReflection.Descriptor.MessageTypes.get_Item(47);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<int, ProBotGameCSSMissionInfo> GlobalMissionInfos => GlobalMissionInfos_;

	[DebuggerNonUserCode]
	public MapField<int, ProBotGameCSSBattleMissionInfo> BattleMissionInfos => BattleMissionInfos_;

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
	public int CurStage
	{
		get
		{
			return CurStage_;
		}
		set
		{
			CurStage_ = value;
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
	public int TotalBotPoints
	{
		get
		{
			return TotalBotPoints_;
		}
		set
		{
			TotalBotPoints_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool SeasonReward
	{
		get
		{
			return SeasonReward_;
		}
		set
		{
			SeasonReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBotGameCSSSeasonInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBotGameCSSSeasonInfo(ProBotGameCSSSeasonInfo p1)
		: this()
	{
		GlobalMissionInfos_ = p1.GlobalMissionInfos_.Clone();
		BattleMissionInfos_ = p1.BattleMissionInfos_.Clone();
		EntryId_ = p1.EntryId_;
		CurStage_ = p1.CurStage_;
		MatchStartTime_ = p1.MatchStartTime_;
		SeasonEndTime_ = p1.SeasonEndTime_;
		TotalBotPoints_ = p1.TotalBotPoints_;
		SeasonReward_ = p1.SeasonReward_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBotGameCSSSeasonInfo Clone()
	{
		return new ProBotGameCSSSeasonInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProBotGameCSSSeasonInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBotGameCSSSeasonInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!GlobalMissionInfos.Equals(p1.GlobalMissionInfos))
		{
			return false;
		}
		if (!BattleMissionInfos.Equals(p1.BattleMissionInfos))
		{
			return false;
		}
		if (EntryId != p1.EntryId)
		{
			return false;
		}
		if (CurStage != p1.CurStage)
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
		if (TotalBotPoints != p1.TotalBotPoints)
		{
			return false;
		}
		if (SeasonReward != p1.SeasonReward)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= GlobalMissionInfos.GetHashCode();
		num ^= BattleMissionInfos.GetHashCode();
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (CurStage != 0)
		{
			num ^= CurStage.GetHashCode();
		}
		if (MatchStartTime != 0L)
		{
			num ^= MatchStartTime.GetHashCode();
		}
		if (SeasonEndTime != 0L)
		{
			num ^= SeasonEndTime.GetHashCode();
		}
		if (TotalBotPoints != 0)
		{
			num ^= TotalBotPoints.GetHashCode();
		}
		if (SeasonReward)
		{
			num ^= SeasonReward.GetHashCode();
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
		GlobalMissionInfos_.WriteTo(p1, _map_GlobalMissionInfos_codec);
		BattleMissionInfos_.WriteTo(p1, _map_BattleMissionInfos_codec);
		if (EntryId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(EntryId);
		}
		if (CurStage != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(CurStage);
		}
		if (MatchStartTime != 0L)
		{
			p1.WriteRawTag(40);
			p1.WriteInt64(MatchStartTime);
		}
		if (SeasonEndTime != 0L)
		{
			p1.WriteRawTag(48);
			p1.WriteInt64(SeasonEndTime);
		}
		if (TotalBotPoints != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(TotalBotPoints);
		}
		if (SeasonReward)
		{
			p1.WriteRawTag(64);
			p1.WriteBool(SeasonReward);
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
		num += GlobalMissionInfos_.CalculateSize(_map_GlobalMissionInfos_codec);
		num += BattleMissionInfos_.CalculateSize(_map_BattleMissionInfos_codec);
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (CurStage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurStage);
		}
		if (MatchStartTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(MatchStartTime);
		}
		if (SeasonEndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SeasonEndTime);
		}
		if (TotalBotPoints != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalBotPoints);
		}
		if (SeasonReward)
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
	public void MergeFrom(ProBotGameCSSSeasonInfo p1)
	{
		if (p1 != null)
		{
			GlobalMissionInfos_.Add(p1.GlobalMissionInfos_);
			BattleMissionInfos_.Add(p1.BattleMissionInfos_);
			if (p1.EntryId != 0)
			{
				EntryId = p1.EntryId;
			}
			if (p1.CurStage != 0)
			{
				CurStage = p1.CurStage;
			}
			if (p1.MatchStartTime != 0L)
			{
				MatchStartTime = p1.MatchStartTime;
			}
			if (p1.SeasonEndTime != 0L)
			{
				SeasonEndTime = p1.SeasonEndTime;
			}
			if (p1.TotalBotPoints != 0)
			{
				TotalBotPoints = p1.TotalBotPoints;
			}
			if (p1.SeasonReward)
			{
				SeasonReward = p1.SeasonReward;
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
			case 10u:
				GlobalMissionInfos_.AddEntriesFrom(p1, _map_GlobalMissionInfos_codec);
				break;
			case 18u:
				BattleMissionInfos_.AddEntriesFrom(p1, _map_BattleMissionInfos_codec);
				break;
			case 24u:
				EntryId = p1.ReadInt32();
				break;
			case 32u:
				CurStage = p1.ReadInt32();
				break;
			case 40u:
				MatchStartTime = p1.ReadInt64();
				break;
			case 48u:
				SeasonEndTime = p1.ReadInt64();
				break;
			case 56u:
				TotalBotPoints = p1.ReadInt32();
				break;
			case 64u:
				SeasonReward = p1.ReadBool();
				break;
			}
		}
	}
}
