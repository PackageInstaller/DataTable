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
	public ProBattleResultStatInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBattleResultStatInfo(ProBattleResultStatInfo _1)
		: this()
	{
		Grade_ = _1.Grade_;
		CompletedAchievementIds_ = _1.CompletedAchievementIds_.Clone();
		GainedTreasureBoxIds_ = _1.GainedTreasureBoxIds_.Clone();
		UserId2FormationCharIds_ = _1.UserId2FormationCharIds_.Clone();
		AttackerKillEnemyList_ = _1.AttackerKillEnemyList_.Clone();
		UserId2BattleStatistics_ = _1.UserId2BattleStatistics_.Clone();
		DeadAttackerCharIds_ = _1.DeadAttackerCharIds_.Clone();
		BattleTurnCount_ = _1.BattleTurnCount_;
		BattleSceneId_ = _1.BattleSceneId_;
		ActionCount_ = _1.ActionCount_;
		ActorHpRemainWhenBattleEndInfos_ = _1.ActorHpRemainWhenBattleEndInfos_.Clone();
		NpcCharId2BattleStatistics_ = _1.NpcCharId2BattleStatistics_.Clone();
		StatWithCondInfo_ = ((_1.StatWithCondInfo_ != null) ? _1.StatWithCondInfo_.Clone() : null);
		PlayerSouShenCardStat_ = _1.PlayerSouShenCardStat_.Clone();
		CTriditionalStyleStatisticsInfo_ = ((_1.CTriditionalStyleStatisticsInfo_ != null) ? _1.CTriditionalStyleStatisticsInfo_.Clone() : null);
		SixXuanXuMaxBattleRate_ = _1.SixXuanXuMaxBattleRate_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBattleResultStatInfo Clone()
	{
		return new ProBattleResultStatInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProBattleResultStatInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBattleResultStatInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Grade != _1.Grade)
		{
			return false;
		}
		if (!CompletedAchievementIds_.Equals(_1.CompletedAchievementIds_))
		{
			return false;
		}
		if (!GainedTreasureBoxIds_.Equals(_1.GainedTreasureBoxIds_))
		{
			return false;
		}
		if (!UserId2FormationCharIds.Equals(_1.UserId2FormationCharIds))
		{
			return false;
		}
		if (!AttackerKillEnemyList_.Equals(_1.AttackerKillEnemyList_))
		{
			return false;
		}
		if (!UserId2BattleStatistics.Equals(_1.UserId2BattleStatistics))
		{
			return false;
		}
		if (!DeadAttackerCharIds_.Equals(_1.DeadAttackerCharIds_))
		{
			return false;
		}
		if (BattleTurnCount != _1.BattleTurnCount)
		{
			return false;
		}
		if (BattleSceneId != _1.BattleSceneId)
		{
			return false;
		}
		if (ActionCount != _1.ActionCount)
		{
			return false;
		}
		if (!ActorHpRemainWhenBattleEndInfos_.Equals(_1.ActorHpRemainWhenBattleEndInfos_))
		{
			return false;
		}
		if (!NpcCharId2BattleStatistics.Equals(_1.NpcCharId2BattleStatistics))
		{
			return false;
		}
		if (!object.Equals(StatWithCondInfo, _1.StatWithCondInfo))
		{
			return false;
		}
		if (!PlayerSouShenCardStat_.Equals(_1.PlayerSouShenCardStat_))
		{
			return false;
		}
		if (!object.Equals(CTriditionalStyleStatisticsInfo, _1.CTriditionalStyleStatisticsInfo))
		{
			return false;
		}
		if (SixXuanXuMaxBattleRate != _1.SixXuanXuMaxBattleRate)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
		if (Grade != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Grade);
		}
		CompletedAchievementIds_.WriteTo(_1, _repeated_CompletedAchievementIds_codec);
		GainedTreasureBoxIds_.WriteTo(_1, _repeated_GainedTreasureBoxIds_codec);
		UserId2FormationCharIds_.WriteTo(_1, _map_UserId2FormationCharIds_codec);
		AttackerKillEnemyList_.WriteTo(_1, _repeated_AttackerKillEnemyList_codec);
		UserId2BattleStatistics_.WriteTo(_1, _map_UserId2BattleStatistics_codec);
		DeadAttackerCharIds_.WriteTo(_1, _repeated_DeadAttackerCharIds_codec);
		if (BattleTurnCount != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(BattleTurnCount);
		}
		if (BattleSceneId != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(BattleSceneId);
		}
		if (ActionCount != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(ActionCount);
		}
		ActorHpRemainWhenBattleEndInfos_.WriteTo(_1, _repeated_ActorHpRemainWhenBattleEndInfos_codec);
		NpcCharId2BattleStatistics_.WriteTo(_1, _map_NpcCharId2BattleStatistics_codec);
		if (StatWithCondInfo_ != null)
		{
			_1.WriteRawTag(106);
			_1.WriteMessage(StatWithCondInfo);
		}
		PlayerSouShenCardStat_.WriteTo(_1, _repeated_PlayerSouShenCardStat_codec);
		if (CTriditionalStyleStatisticsInfo_ != null)
		{
			_1.WriteRawTag(122);
			_1.WriteMessage(CTriditionalStyleStatisticsInfo);
		}
		if (SixXuanXuMaxBattleRate != 0)
		{
			_1.WriteRawTag(128, 1);
			_1.WriteInt32(SixXuanXuMaxBattleRate);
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBattleResultStatInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Grade != 0)
		{
			Grade = _1.Grade;
		}
		CompletedAchievementIds_.Add(_1.CompletedAchievementIds_);
		GainedTreasureBoxIds_.Add(_1.GainedTreasureBoxIds_);
		UserId2FormationCharIds_.Add(_1.UserId2FormationCharIds_);
		AttackerKillEnemyList_.Add(_1.AttackerKillEnemyList_);
		UserId2BattleStatistics_.Add(_1.UserId2BattleStatistics_);
		DeadAttackerCharIds_.Add(_1.DeadAttackerCharIds_);
		if (_1.BattleTurnCount != 0)
		{
			BattleTurnCount = _1.BattleTurnCount;
		}
		if (_1.BattleSceneId != 0)
		{
			BattleSceneId = _1.BattleSceneId;
		}
		if (_1.ActionCount != 0)
		{
			ActionCount = _1.ActionCount;
		}
		ActorHpRemainWhenBattleEndInfos_.Add(_1.ActorHpRemainWhenBattleEndInfos_);
		NpcCharId2BattleStatistics_.Add(_1.NpcCharId2BattleStatistics_);
		if (_1.StatWithCondInfo_ != null)
		{
			if (StatWithCondInfo_ == null)
			{
				StatWithCondInfo_ = new ProBattleStatWithCondInfo();
			}
			StatWithCondInfo.MergeFrom(_1.StatWithCondInfo);
		}
		PlayerSouShenCardStat_.Add(_1.PlayerSouShenCardStat_);
		if (_1.CTriditionalStyleStatisticsInfo_ != null)
		{
			if (CTriditionalStyleStatisticsInfo_ == null)
			{
				CTriditionalStyleStatisticsInfo_ = new ProCTriditionalStyleStatisticsInfo();
			}
			CTriditionalStyleStatisticsInfo.MergeFrom(_1.CTriditionalStyleStatisticsInfo);
		}
		if (_1.SixXuanXuMaxBattleRate != 0)
		{
			SixXuanXuMaxBattleRate = _1.SixXuanXuMaxBattleRate;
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
			case 8u:
				Grade = _1.ReadInt32();
				break;
			case 16u:
			case 18u:
				CompletedAchievementIds_.AddEntriesFrom(_1, _repeated_CompletedAchievementIds_codec);
				break;
			case 24u:
			case 26u:
				GainedTreasureBoxIds_.AddEntriesFrom(_1, _repeated_GainedTreasureBoxIds_codec);
				break;
			case 34u:
				UserId2FormationCharIds_.AddEntriesFrom(_1, _map_UserId2FormationCharIds_codec);
				break;
			case 40u:
			case 42u:
				AttackerKillEnemyList_.AddEntriesFrom(_1, _repeated_AttackerKillEnemyList_codec);
				break;
			case 50u:
				UserId2BattleStatistics_.AddEntriesFrom(_1, _map_UserId2BattleStatistics_codec);
				break;
			case 56u:
			case 58u:
				DeadAttackerCharIds_.AddEntriesFrom(_1, _repeated_DeadAttackerCharIds_codec);
				break;
			case 64u:
				BattleTurnCount = _1.ReadInt32();
				break;
			case 72u:
				BattleSceneId = _1.ReadInt32();
				break;
			case 80u:
				ActionCount = _1.ReadInt32();
				break;
			case 90u:
				ActorHpRemainWhenBattleEndInfos_.AddEntriesFrom(_1, _repeated_ActorHpRemainWhenBattleEndInfos_codec);
				break;
			case 98u:
				NpcCharId2BattleStatistics_.AddEntriesFrom(_1, _map_NpcCharId2BattleStatistics_codec);
				break;
			case 106u:
				if (StatWithCondInfo_ == null)
				{
					StatWithCondInfo_ = new ProBattleStatWithCondInfo();
				}
				_1.ReadMessage(StatWithCondInfo_);
				break;
			case 114u:
				PlayerSouShenCardStat_.AddEntriesFrom(_1, _repeated_PlayerSouShenCardStat_codec);
				break;
			case 122u:
				if (CTriditionalStyleStatisticsInfo_ == null)
				{
					CTriditionalStyleStatisticsInfo_ = new ProCTriditionalStyleStatisticsInfo();
				}
				_1.ReadMessage(CTriditionalStyleStatisticsInfo_);
				break;
			case 128u:
				SixXuanXuMaxBattleRate = _1.ReadInt32();
				break;
			}
		}
	}
}
