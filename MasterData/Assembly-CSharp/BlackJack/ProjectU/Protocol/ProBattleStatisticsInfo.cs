using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBattleStatisticsInfo : IMessage<ProBattleStatisticsInfo>, IMessage, IEquatable<ProBattleStatisticsInfo>, IDeepCloneable<ProBattleStatisticsInfo>
{
	private static readonly MessageParser<ProBattleStatisticsInfo> _parser = new MessageParser<ProBattleStatisticsInfo>(() => new ProBattleStatisticsInfo());

	private UnknownFieldSet _unknownFields;

	public const int PlayerStatisticsInfosFieldNumber = 1;

	private static readonly MapField<string, ProPlayerBattleStatistics>.Codec _map_PlayerStatisticsInfos_codec = new MapField<string, ProPlayerBattleStatistics>.Codec(FieldCodec.ForString(10u), FieldCodec.ForMessage(18u, ProPlayerBattleStatistics.Parser), 10u);

	private readonly MapField<string, ProPlayerBattleStatistics> PlayerStatisticsInfos_ = new MapField<string, ProPlayerBattleStatistics>();

	public const int BattleTurnCountFieldNumber = 2;

	private int BattleTurnCount_;

	public const int NpcStatisticsInfosFieldNumber = 3;

	private static readonly MapField<int, ProNpcBattleStatistics>.Codec _map_NpcStatisticsInfos_codec = new MapField<int, ProNpcBattleStatistics>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, ProNpcBattleStatistics.Parser), 26u);

	private readonly MapField<int, ProNpcBattleStatistics> NpcStatisticsInfos_ = new MapField<int, ProNpcBattleStatistics>();

	public const int SouShenCardStatsFieldNumber = 4;

	private static readonly MapField<string, ProPlayerSouShenCardStatistics>.Codec _map_SouShenCardStats_codec = new MapField<string, ProPlayerSouShenCardStatistics>.Codec(FieldCodec.ForString(10u), FieldCodec.ForMessage(18u, ProPlayerSouShenCardStatistics.Parser), 34u);

	private readonly MapField<string, ProPlayerSouShenCardStatistics> SouShenCardStats_ = new MapField<string, ProPlayerSouShenCardStatistics>();

	public const int ActorSnapshotInfosFieldNumber = 5;

	private static readonly MapField<int, ProBattleActorSnapshotStatistics>.Codec _map_ActorSnapshotInfos_codec = new MapField<int, ProBattleActorSnapshotStatistics>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, ProBattleActorSnapshotStatistics.Parser), 42u);

	private readonly MapField<int, ProBattleActorSnapshotStatistics> ActorSnapshotInfos_ = new MapField<int, ProBattleActorSnapshotStatistics>();

	public const int CTriditionalStyleStatisticsInfoFieldNumber = 6;

	private ProCTriditionalStyleStatisticsInfo CTriditionalStyleStatisticsInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ProBattleStatisticsInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(191);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<string, ProPlayerBattleStatistics> PlayerStatisticsInfos => PlayerStatisticsInfos_;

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
	public MapField<int, ProNpcBattleStatistics> NpcStatisticsInfos => NpcStatisticsInfos_;

	[DebuggerNonUserCode]
	public MapField<string, ProPlayerSouShenCardStatistics> SouShenCardStats => SouShenCardStats_;

	[DebuggerNonUserCode]
	public MapField<int, ProBattleActorSnapshotStatistics> ActorSnapshotInfos => ActorSnapshotInfos_;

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
	public ProBattleStatisticsInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBattleStatisticsInfo(ProBattleStatisticsInfo _1)
		: this()
	{
		PlayerStatisticsInfos_ = _1.PlayerStatisticsInfos_.Clone();
		BattleTurnCount_ = _1.BattleTurnCount_;
		NpcStatisticsInfos_ = _1.NpcStatisticsInfos_.Clone();
		SouShenCardStats_ = _1.SouShenCardStats_.Clone();
		ActorSnapshotInfos_ = _1.ActorSnapshotInfos_.Clone();
		CTriditionalStyleStatisticsInfo_ = ((_1.CTriditionalStyleStatisticsInfo_ != null) ? _1.CTriditionalStyleStatisticsInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBattleStatisticsInfo Clone()
	{
		return new ProBattleStatisticsInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProBattleStatisticsInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBattleStatisticsInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!PlayerStatisticsInfos.Equals(_1.PlayerStatisticsInfos))
		{
			return false;
		}
		if (BattleTurnCount != _1.BattleTurnCount)
		{
			return false;
		}
		if (!NpcStatisticsInfos.Equals(_1.NpcStatisticsInfos))
		{
			return false;
		}
		if (!SouShenCardStats.Equals(_1.SouShenCardStats))
		{
			return false;
		}
		if (!ActorSnapshotInfos.Equals(_1.ActorSnapshotInfos))
		{
			return false;
		}
		if (!object.Equals(CTriditionalStyleStatisticsInfo, _1.CTriditionalStyleStatisticsInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= PlayerStatisticsInfos.GetHashCode();
		if (BattleTurnCount != 0)
		{
			num ^= BattleTurnCount.GetHashCode();
		}
		num ^= NpcStatisticsInfos.GetHashCode();
		num ^= SouShenCardStats.GetHashCode();
		num ^= ActorSnapshotInfos.GetHashCode();
		if (CTriditionalStyleStatisticsInfo_ != null)
		{
			num ^= CTriditionalStyleStatisticsInfo.GetHashCode();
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
		PlayerStatisticsInfos_.WriteTo(_1, _map_PlayerStatisticsInfos_codec);
		if (BattleTurnCount != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(BattleTurnCount);
		}
		NpcStatisticsInfos_.WriteTo(_1, _map_NpcStatisticsInfos_codec);
		SouShenCardStats_.WriteTo(_1, _map_SouShenCardStats_codec);
		ActorSnapshotInfos_.WriteTo(_1, _map_ActorSnapshotInfos_codec);
		if (CTriditionalStyleStatisticsInfo_ != null)
		{
			_1.WriteRawTag(50);
			_1.WriteMessage(CTriditionalStyleStatisticsInfo);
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
		num += PlayerStatisticsInfos_.CalculateSize(_map_PlayerStatisticsInfos_codec);
		if (BattleTurnCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleTurnCount);
		}
		num += NpcStatisticsInfos_.CalculateSize(_map_NpcStatisticsInfos_codec);
		num += SouShenCardStats_.CalculateSize(_map_SouShenCardStats_codec);
		num += ActorSnapshotInfos_.CalculateSize(_map_ActorSnapshotInfos_codec);
		if (CTriditionalStyleStatisticsInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CTriditionalStyleStatisticsInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBattleStatisticsInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		PlayerStatisticsInfos_.Add(_1.PlayerStatisticsInfos_);
		if (_1.BattleTurnCount != 0)
		{
			BattleTurnCount = _1.BattleTurnCount;
		}
		NpcStatisticsInfos_.Add(_1.NpcStatisticsInfos_);
		SouShenCardStats_.Add(_1.SouShenCardStats_);
		ActorSnapshotInfos_.Add(_1.ActorSnapshotInfos_);
		if (_1.CTriditionalStyleStatisticsInfo_ != null)
		{
			if (CTriditionalStyleStatisticsInfo_ == null)
			{
				CTriditionalStyleStatisticsInfo_ = new ProCTriditionalStyleStatisticsInfo();
			}
			CTriditionalStyleStatisticsInfo.MergeFrom(_1.CTriditionalStyleStatisticsInfo);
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
				PlayerStatisticsInfos_.AddEntriesFrom(_1, _map_PlayerStatisticsInfos_codec);
				break;
			case 16u:
				BattleTurnCount = _1.ReadInt32();
				break;
			case 26u:
				NpcStatisticsInfos_.AddEntriesFrom(_1, _map_NpcStatisticsInfos_codec);
				break;
			case 34u:
				SouShenCardStats_.AddEntriesFrom(_1, _map_SouShenCardStats_codec);
				break;
			case 42u:
				ActorSnapshotInfos_.AddEntriesFrom(_1, _map_ActorSnapshotInfos_codec);
				break;
			case 50u:
				if (CTriditionalStyleStatisticsInfo_ == null)
				{
					CTriditionalStyleStatisticsInfo_ = new ProCTriditionalStyleStatisticsInfo();
				}
				_1.ReadMessage(CTriditionalStyleStatisticsInfo_);
				break;
			}
		}
	}
}
