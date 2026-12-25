using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBattleResultStatInfo : IMessage<ProBattleResultStatInfo>, IMessage, IEquatable<ProBattleResultStatInfo>, IDeepCloneable<ProBattleResultStatInfo>
{
	private static readonly MessageParser<ProBattleResultStatInfo> _parser = new MessageParser<ProBattleResultStatInfo>(() => new ProBattleResultStatInfo());

	private UnknownFieldSet _unknownFields;

	public const int GradeFieldNumber = 1;

	private int Grade_;

	public const int CompletedAchievementIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_CompletedAchievementIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> CompletedAchievementIds_ = new RepeatedField<int>();

	public const int GainedTreasureBoxIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_GainedTreasureBoxIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> GainedTreasureBoxIds_ = new RepeatedField<int>();

	public const int UserId2FormationCharIdsFieldNumber = 4;

	private static readonly MapField<string, ProInt32List>.Codec _map_UserId2FormationCharIds_codec = new MapField<string, ProInt32List>.Codec(FieldCodec.ForString(10u), FieldCodec.ForMessage(18u, ProInt32List.Parser), 34u);

	private readonly MapField<string, ProInt32List> UserId2FormationCharIds_ = new MapField<string, ProInt32List>();

	public const int AttackerKillEnemyListFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_AttackerKillEnemyList_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> AttackerKillEnemyList_ = new RepeatedField<int>();

	public const int UserId2BattleStatisticsFieldNumber = 6;

	private static readonly MapField<string, ProPlayerBattleStatistics>.Codec _map_UserId2BattleStatistics_codec = new MapField<string, ProPlayerBattleStatistics>.Codec(FieldCodec.ForString(10u), FieldCodec.ForMessage(18u, ProPlayerBattleStatistics.Parser), 50u);

	private readonly MapField<string, ProPlayerBattleStatistics> UserId2BattleStatistics_ = new MapField<string, ProPlayerBattleStatistics>();

	public const int DeadAttackerCharIdsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_DeadAttackerCharIds_codec = FieldCodec.ForInt32(58u);

	private readonly RepeatedField<int> DeadAttackerCharIds_ = new RepeatedField<int>();

	public const int BattleTurnCountFieldNumber = 8;

	private int BattleTurnCount_;

	public const int BattleSceneIdFieldNumber = 9;

	private int BattleSceneId_;

	public const int ActionCountFieldNumber = 10;

	private int ActionCount_;

	public const int ActorHpRemainWhenBattleEndInfosFieldNumber = 11;

	private static readonly FieldCodec<ProActorHpRemainWhenBattleEnd> _repeated_ActorHpRemainWhenBattleEndInfos_codec = FieldCodec.ForMessage(90u, ProActorHpRemainWhenBattleEnd.Parser);

	private readonly RepeatedField<ProActorHpRemainWhenBattleEnd> ActorHpRemainWhenBattleEndInfos_ = new RepeatedField<ProActorHpRemainWhenBattleEnd>();

	public const int NpcCharId2BattleStatisticsFieldNumber = 12;

	private static readonly MapField<int, ProNpcBattleStatistics>.Codec _map_NpcCharId2BattleStatistics_codec = new MapField<int, ProNpcBattleStatistics>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, ProNpcBattleStatistics.Parser), 98u);

	private readonly MapField<int, ProNpcBattleStatistics> NpcCharId2BattleStatistics_ = new MapField<int, ProNpcBattleStatistics>();

	public const int StatWithCondInfoFieldNumber = 13;

	private ProBattleStatWithCondInfo StatWithCondInfo_;

	public const int PlayerSouShenCardStatFieldNumber = 14;

	private static readonly FieldCodec<ProPlayerSouShenCardStatistics> _repeated_PlayerSouShenCardStat_codec = FieldCodec.ForMessage(114u, ProPlayerSouShenCardStatistics.Parser);

	private readonly RepeatedField<ProPlayerSouShenCardStatistics> PlayerSouShenCardStat_ = new RepeatedField<ProPlayerSouShenCardStatistics>();

	public const int CTriditionalStyleStatisticsInfoFieldNumber = 15;

	private ProCTriditionalStyleStatisticsInfo CTriditionalStyleStatisticsInfo_;

	public const int SixXuanXuMaxBattleRateFieldNumber = 16;

	private int SixXuanXuMaxBattleRate_;

	public const int MajorBattleFieldRemainingSupplyFieldNumber = 17;

	private int MajorBattleFieldRemainingSupply_;

	[DebuggerNonUserCode]
	public static MessageParser<ProBattleResultStatInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(186);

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
	public RepeatedField<int> CompletedAchievementIds => CompletedAchievementIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> GainedTreasureBoxIds => GainedTreasureBoxIds_;

	[DebuggerNonUserCode]
	public MapField<string, ProInt32List> UserId2FormationCharIds => UserId2FormationCharIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> AttackerKillEnemyList => AttackerKillEnemyList_;

	[DebuggerNonUserCode]
	public MapField<string, ProPlayerBattleStatistics> UserId2BattleStatistics => UserId2BattleStatistics_;

	[DebuggerNonUserCode]
	public RepeatedField<int> DeadAttackerCharIds => DeadAttackerCharIds_;

	[DebuggerNonUserCode]
	public int BattleTurnCount
	{
		get
		{
			return BattleTurnCount_;
		}
		set
		{
			BattleTurnCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleSceneId
	{
		get
		{
			return BattleSceneId_;
		}
		set
		{
			BattleSceneId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ActionCount
	{
		get
		{
			return ActionCount_;
		}
		set
		{
			ActionCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProActorHpRemainWhenBattleEnd> ActorHpRemainWhenBattleEndInfos => ActorHpRemainWhenBattleEndInfos_;

	[DebuggerNonUserCode]
	public MapField<int, ProNpcBattleStatistics> NpcCharId2BattleStatistics => NpcCharId2BattleStatistics_;

	[DebuggerNonUserCode]
	public ProBattleStatWithCondInfo StatWithCondInfo
	{
		get
		{
			return StatWithCondInfo_;
		}
		set
		{
			StatWithCondInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProPlayerSouShenCardStatistics> PlayerSouShenCardStat => PlayerSouShenCardStat_;

	[DebuggerNonUserCode]
	public ProCTriditionalStyleStatisticsInfo CTriditionalStyleStatisticsInfo
	{
		get
		{
			return CTriditionalStyleStatisticsInfo_;
		}
		set
		{
			CTriditionalStyleStatisticsInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SixXuanXuMaxBattleRate
	{
		get
		{
			return SixXuanXuMaxBattleRate_;
		}
		set
		{
			SixXuanXuMaxBattleRate_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MajorBattleFieldRemainingSupply
	{
		get
		{
			return MajorBattleFieldRemainingSupply_;
		}
		set
		{
			MajorBattleFieldRemainingSupply_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBattleResultStatInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBattleResultStatInfo(ProBattleResultStatInfo p1)
		: this()
	{
		Grade_ = p1.Grade_;
		CompletedAchievementIds_ = p1.CompletedAchievementIds_.Clone();
		GainedTreasureBoxIds_ = p1.GainedTreasureBoxIds_.Clone();
		UserId2FormationCharIds_ = p1.UserId2FormationCharIds_.Clone();
		AttackerKillEnemyList_ = p1.AttackerKillEnemyList_.Clone();
		UserId2BattleStatistics_ = p1.UserId2BattleStatistics_.Clone();
		DeadAttackerCharIds_ = p1.DeadAttackerCharIds_.Clone();
		BattleTurnCount_ = p1.BattleTurnCount_;
		BattleSceneId_ = p1.BattleSceneId_;
		ActionCount_ = p1.ActionCount_;
		ActorHpRemainWhenBattleEndInfos_ = p1.ActorHpRemainWhenBattleEndInfos_.Clone();
		NpcCharId2BattleStatistics_ = p1.NpcCharId2BattleStatistics_.Clone();
		StatWithCondInfo_ = ((p1.StatWithCondInfo_ != null) ? p1.StatWithCondInfo_.Clone() : null);
		PlayerSouShenCardStat_ = p1.PlayerSouShenCardStat_.Clone();
		CTriditionalStyleStatisticsInfo_ = ((p1.CTriditionalStyleStatisticsInfo_ != null) ? p1.CTriditionalStyleStatisticsInfo_.Clone() : null);
		SixXuanXuMaxBattleRate_ = p1.SixXuanXuMaxBattleRate_;
		MajorBattleFieldRemainingSupply_ = p1.MajorBattleFieldRemainingSupply_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBattleResultStatInfo Clone()
	{
		return new ProBattleResultStatInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProBattleResultStatInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBattleResultStatInfo p1)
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
		if (!CompletedAchievementIds_.Equals(p1.CompletedAchievementIds_))
		{
			return false;
		}
		if (!GainedTreasureBoxIds_.Equals(p1.GainedTreasureBoxIds_))
		{
			return false;
		}
		if (!UserId2FormationCharIds.Equals(p1.UserId2FormationCharIds))
		{
			return false;
		}
		if (!AttackerKillEnemyList_.Equals(p1.AttackerKillEnemyList_))
		{
			return false;
		}
		if (!UserId2BattleStatistics.Equals(p1.UserId2BattleStatistics))
		{
			return false;
		}
		if (!DeadAttackerCharIds_.Equals(p1.DeadAttackerCharIds_))
		{
			return false;
		}
		if (BattleTurnCount != p1.BattleTurnCount)
		{
			return false;
		}
		if (BattleSceneId != p1.BattleSceneId)
		{
			return false;
		}
		if (ActionCount != p1.ActionCount)
		{
			return false;
		}
		if (!ActorHpRemainWhenBattleEndInfos_.Equals(p1.ActorHpRemainWhenBattleEndInfos_))
		{
			return false;
		}
		if (!NpcCharId2BattleStatistics.Equals(p1.NpcCharId2BattleStatistics))
		{
			return false;
		}
		if (!object.Equals(StatWithCondInfo, p1.StatWithCondInfo))
		{
			return false;
		}
		if (!PlayerSouShenCardStat_.Equals(p1.PlayerSouShenCardStat_))
		{
			return false;
		}
		if (!object.Equals(CTriditionalStyleStatisticsInfo, p1.CTriditionalStyleStatisticsInfo))
		{
			return false;
		}
		if (SixXuanXuMaxBattleRate != p1.SixXuanXuMaxBattleRate)
		{
			return false;
		}
		if (MajorBattleFieldRemainingSupply != p1.MajorBattleFieldRemainingSupply)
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
		num ^= CompletedAchievementIds_.GetHashCode();
		num ^= GainedTreasureBoxIds_.GetHashCode();
		num ^= UserId2FormationCharIds.GetHashCode();
		num ^= AttackerKillEnemyList_.GetHashCode();
		num ^= UserId2BattleStatistics.GetHashCode();
		num ^= DeadAttackerCharIds_.GetHashCode();
		if (BattleTurnCount != 0)
		{
			num ^= BattleTurnCount.GetHashCode();
		}
		if (BattleSceneId != 0)
		{
			num ^= BattleSceneId.GetHashCode();
		}
		if (ActionCount != 0)
		{
			num ^= ActionCount.GetHashCode();
		}
		num ^= ActorHpRemainWhenBattleEndInfos_.GetHashCode();
		num ^= NpcCharId2BattleStatistics.GetHashCode();
		if (StatWithCondInfo_ != null)
		{
			num ^= StatWithCondInfo.GetHashCode();
		}
		num ^= PlayerSouShenCardStat_.GetHashCode();
		if (CTriditionalStyleStatisticsInfo_ != null)
		{
			num ^= CTriditionalStyleStatisticsInfo.GetHashCode();
		}
		if (SixXuanXuMaxBattleRate != 0)
		{
			num ^= SixXuanXuMaxBattleRate.GetHashCode();
		}
		if (MajorBattleFieldRemainingSupply != 0)
		{
			num ^= MajorBattleFieldRemainingSupply.GetHashCode();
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
		if (Grade != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Grade);
		}
		CompletedAchievementIds_.WriteTo(p1, _repeated_CompletedAchievementIds_codec);
		GainedTreasureBoxIds_.WriteTo(p1, _repeated_GainedTreasureBoxIds_codec);
		UserId2FormationCharIds_.WriteTo(p1, _map_UserId2FormationCharIds_codec);
		AttackerKillEnemyList_.WriteTo(p1, _repeated_AttackerKillEnemyList_codec);
		UserId2BattleStatistics_.WriteTo(p1, _map_UserId2BattleStatistics_codec);
		DeadAttackerCharIds_.WriteTo(p1, _repeated_DeadAttackerCharIds_codec);
		if (BattleTurnCount != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(BattleTurnCount);
		}
		if (BattleSceneId != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(BattleSceneId);
		}
		if (ActionCount != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(ActionCount);
		}
		ActorHpRemainWhenBattleEndInfos_.WriteTo(p1, _repeated_ActorHpRemainWhenBattleEndInfos_codec);
		NpcCharId2BattleStatistics_.WriteTo(p1, _map_NpcCharId2BattleStatistics_codec);
		if (StatWithCondInfo_ != null)
		{
			p1.WriteRawTag(106);
			p1.WriteMessage(StatWithCondInfo);
		}
		PlayerSouShenCardStat_.WriteTo(p1, _repeated_PlayerSouShenCardStat_codec);
		if (CTriditionalStyleStatisticsInfo_ != null)
		{
			p1.WriteRawTag(122);
			p1.WriteMessage(CTriditionalStyleStatisticsInfo);
		}
		if (SixXuanXuMaxBattleRate != 0)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteInt32(SixXuanXuMaxBattleRate);
		}
		if (MajorBattleFieldRemainingSupply != 0)
		{
			p1.WriteRawTag(136, 1);
			p1.WriteInt32(MajorBattleFieldRemainingSupply);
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
		if (Grade != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Grade);
		}
		num += CompletedAchievementIds_.CalculateSize(_repeated_CompletedAchievementIds_codec);
		num += GainedTreasureBoxIds_.CalculateSize(_repeated_GainedTreasureBoxIds_codec);
		num += UserId2FormationCharIds_.CalculateSize(_map_UserId2FormationCharIds_codec);
		num += AttackerKillEnemyList_.CalculateSize(_repeated_AttackerKillEnemyList_codec);
		num += UserId2BattleStatistics_.CalculateSize(_map_UserId2BattleStatistics_codec);
		num += DeadAttackerCharIds_.CalculateSize(_repeated_DeadAttackerCharIds_codec);
		if (BattleTurnCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleTurnCount);
		}
		if (BattleSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneId);
		}
		if (ActionCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActionCount);
		}
		num += ActorHpRemainWhenBattleEndInfos_.CalculateSize(_repeated_ActorHpRemainWhenBattleEndInfos_codec);
		num += NpcCharId2BattleStatistics_.CalculateSize(_map_NpcCharId2BattleStatistics_codec);
		if (StatWithCondInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(StatWithCondInfo);
		}
		num += PlayerSouShenCardStat_.CalculateSize(_repeated_PlayerSouShenCardStat_codec);
		if (CTriditionalStyleStatisticsInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CTriditionalStyleStatisticsInfo);
		}
		if (SixXuanXuMaxBattleRate != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SixXuanXuMaxBattleRate);
		}
		if (MajorBattleFieldRemainingSupply != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(MajorBattleFieldRemainingSupply);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBattleResultStatInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Grade != 0)
		{
			Grade = p1.Grade;
		}
		CompletedAchievementIds_.Add(p1.CompletedAchievementIds_);
		GainedTreasureBoxIds_.Add(p1.GainedTreasureBoxIds_);
		UserId2FormationCharIds_.Add(p1.UserId2FormationCharIds_);
		AttackerKillEnemyList_.Add(p1.AttackerKillEnemyList_);
		UserId2BattleStatistics_.Add(p1.UserId2BattleStatistics_);
		DeadAttackerCharIds_.Add(p1.DeadAttackerCharIds_);
		if (p1.BattleTurnCount != 0)
		{
			BattleTurnCount = p1.BattleTurnCount;
		}
		if (p1.BattleSceneId != 0)
		{
			BattleSceneId = p1.BattleSceneId;
		}
		if (p1.ActionCount != 0)
		{
			ActionCount = p1.ActionCount;
		}
		ActorHpRemainWhenBattleEndInfos_.Add(p1.ActorHpRemainWhenBattleEndInfos_);
		NpcCharId2BattleStatistics_.Add(p1.NpcCharId2BattleStatistics_);
		if (p1.StatWithCondInfo_ != null)
		{
			if (StatWithCondInfo_ == null)
			{
				StatWithCondInfo_ = new ProBattleStatWithCondInfo();
			}
			StatWithCondInfo.MergeFrom(p1.StatWithCondInfo);
		}
		PlayerSouShenCardStat_.Add(p1.PlayerSouShenCardStat_);
		if (p1.CTriditionalStyleStatisticsInfo_ != null)
		{
			if (CTriditionalStyleStatisticsInfo_ == null)
			{
				CTriditionalStyleStatisticsInfo_ = new ProCTriditionalStyleStatisticsInfo();
			}
			CTriditionalStyleStatisticsInfo.MergeFrom(p1.CTriditionalStyleStatisticsInfo);
		}
		if (p1.SixXuanXuMaxBattleRate != 0)
		{
			SixXuanXuMaxBattleRate = p1.SixXuanXuMaxBattleRate;
		}
		if (p1.MajorBattleFieldRemainingSupply != 0)
		{
			MajorBattleFieldRemainingSupply = p1.MajorBattleFieldRemainingSupply;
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
			case 8u:
				Grade = p1.ReadInt32();
				break;
			case 16u:
			case 18u:
				CompletedAchievementIds_.AddEntriesFrom(p1, _repeated_CompletedAchievementIds_codec);
				break;
			case 24u:
			case 26u:
				GainedTreasureBoxIds_.AddEntriesFrom(p1, _repeated_GainedTreasureBoxIds_codec);
				break;
			case 34u:
				UserId2FormationCharIds_.AddEntriesFrom(p1, _map_UserId2FormationCharIds_codec);
				break;
			case 40u:
			case 42u:
				AttackerKillEnemyList_.AddEntriesFrom(p1, _repeated_AttackerKillEnemyList_codec);
				break;
			case 50u:
				UserId2BattleStatistics_.AddEntriesFrom(p1, _map_UserId2BattleStatistics_codec);
				break;
			case 56u:
			case 58u:
				DeadAttackerCharIds_.AddEntriesFrom(p1, _repeated_DeadAttackerCharIds_codec);
				break;
			case 64u:
				BattleTurnCount = p1.ReadInt32();
				break;
			case 72u:
				BattleSceneId = p1.ReadInt32();
				break;
			case 80u:
				ActionCount = p1.ReadInt32();
				break;
			case 90u:
				ActorHpRemainWhenBattleEndInfos_.AddEntriesFrom(p1, _repeated_ActorHpRemainWhenBattleEndInfos_codec);
				break;
			case 98u:
				NpcCharId2BattleStatistics_.AddEntriesFrom(p1, _map_NpcCharId2BattleStatistics_codec);
				break;
			case 106u:
				if (StatWithCondInfo_ == null)
				{
					StatWithCondInfo_ = new ProBattleStatWithCondInfo();
				}
				p1.ReadMessage(StatWithCondInfo_);
				break;
			case 114u:
				PlayerSouShenCardStat_.AddEntriesFrom(p1, _repeated_PlayerSouShenCardStat_codec);
				break;
			case 122u:
				if (CTriditionalStyleStatisticsInfo_ == null)
				{
					CTriditionalStyleStatisticsInfo_ = new ProCTriditionalStyleStatisticsInfo();
				}
				p1.ReadMessage(CTriditionalStyleStatisticsInfo_);
				break;
			case 128u:
				SixXuanXuMaxBattleRate = p1.ReadInt32();
				break;
			case 136u:
				MajorBattleFieldRemainingSupply = p1.ReadInt32();
				break;
			}
		}
	}
}
