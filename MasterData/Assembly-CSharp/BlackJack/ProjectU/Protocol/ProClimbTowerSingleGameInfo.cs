using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProClimbTowerSingleGameInfo : IMessage<ProClimbTowerSingleGameInfo>, IMessage, IEquatable<ProClimbTowerSingleGameInfo>, IDeepCloneable<ProClimbTowerSingleGameInfo>
{
	private static readonly MessageParser<ProClimbTowerSingleGameInfo> _parser = new MessageParser<ProClimbTowerSingleGameInfo>(() => new ProClimbTowerSingleGameInfo());

	private UnknownFieldSet _unknownFields;

	public const int TowerIdFieldNumber = 1;

	private int TowerId_;

	public const int CurrWayPointIdFieldNumber = 2;

	private int CurrWayPointId_;

	public const int CurrEventInfoFieldNumber = 3;

	private ProClimbTowerEventInfo CurrEventInfo_;

	public const int NextFloorWayPointInitInfosFieldNumber = 4;

	private static readonly FieldCodec<ProClimbTowerWayPointInitInfo> _repeated_NextFloorWayPointInitInfos_codec = FieldCodec.ForMessage(34u, ProClimbTowerWayPointInitInfo.Parser);

	private readonly RepeatedField<ProClimbTowerWayPointInitInfo> NextFloorWayPointInitInfos_ = new RepeatedField<ProClimbTowerWayPointInitInfo>();

	public const int TreasureCardInfosFieldNumber = 5;

	private static readonly FieldCodec<ProClimbTowerTreasureCardInfo> _repeated_TreasureCardInfos_codec = FieldCodec.ForMessage(42u, ProClimbTowerTreasureCardInfo.Parser);

	private readonly RepeatedField<ProClimbTowerTreasureCardInfo> TreasureCardInfos_ = new RepeatedField<ProClimbTowerTreasureCardInfo>();

	public const int CompletedEventIdsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_CompletedEventIds_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> CompletedEventIds_ = new RepeatedField<int>();

	public const int WayPointRouteFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_WayPointRoute_codec = FieldCodec.ForInt32(66u);

	private readonly RepeatedField<int> WayPointRoute_ = new RepeatedField<int>();

	public const int CurrenciesFieldNumber = 7;

	private static readonly MapField<int, int>.Codec _map_Currencies_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 58u);

	private readonly MapField<int, int> Currencies_ = new MapField<int, int>();

	public const int FormationCharIdsFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_FormationCharIds_codec = FieldCodec.ForInt32(74u);

	private readonly RepeatedField<int> FormationCharIds_ = new RepeatedField<int>();

	public const int DeadCharIdsFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_DeadCharIds_codec = FieldCodec.ForInt32(82u);

	private readonly RepeatedField<int> DeadCharIds_ = new RepeatedField<int>();

	public const int DifficultyFieldNumber = 11;

	private int Difficulty_;

	public const int BattleCountFieldNumber = 12;

	private int BattleCount_;

	public const int UsedLimitatorsFieldNumber = 13;

	private static readonly FieldCodec<int> _repeated_UsedLimitators_codec = FieldCodec.ForInt32(106u);

	private readonly RepeatedField<int> UsedLimitators_ = new RepeatedField<int>();

	public const int TreasureCardDropRefreshCountFieldNumber = 14;

	private int TreasureCardDropRefreshCount_;

	public const int DisplayItemsFieldNumber = 15;

	private static readonly MapField<int, int>.Codec _map_DisplayItems_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 122u);

	private readonly MapField<int, int> DisplayItems_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProClimbTowerSingleGameInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(217);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int TowerId
	{
		get
		{
			return TowerId_;
		}
		set
		{
			TowerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CurrWayPointId
	{
		get
		{
			return CurrWayPointId_;
		}
		set
		{
			CurrWayPointId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProClimbTowerEventInfo CurrEventInfo
	{
		get
		{
			return CurrEventInfo_;
		}
		set
		{
			CurrEventInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProClimbTowerWayPointInitInfo> NextFloorWayPointInitInfos => NextFloorWayPointInitInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<ProClimbTowerTreasureCardInfo> TreasureCardInfos => TreasureCardInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<int> CompletedEventIds => CompletedEventIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> WayPointRoute => WayPointRoute_;

	[DebuggerNonUserCode]
	public MapField<int, int> Currencies => Currencies_;

	[DebuggerNonUserCode]
	public RepeatedField<int> FormationCharIds => FormationCharIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> DeadCharIds => DeadCharIds_;

	[DebuggerNonUserCode]
	public int Difficulty
	{
		get
		{
			return Difficulty_;
		}
		set
		{
			Difficulty_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleCount
	{
		get
		{
			return BattleCount_;
		}
		set
		{
			BattleCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> UsedLimitators => UsedLimitators_;

	[DebuggerNonUserCode]
	public int TreasureCardDropRefreshCount
	{
		get
		{
			return TreasureCardDropRefreshCount_;
		}
		set
		{
			TreasureCardDropRefreshCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, int> DisplayItems => DisplayItems_;

	[DebuggerNonUserCode]
	public ProClimbTowerSingleGameInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProClimbTowerSingleGameInfo(ProClimbTowerSingleGameInfo p1)
		: this()
	{
		TowerId_ = p1.TowerId_;
		CurrWayPointId_ = p1.CurrWayPointId_;
		CurrEventInfo_ = ((p1.CurrEventInfo_ != null) ? p1.CurrEventInfo_.Clone() : null);
		NextFloorWayPointInitInfos_ = p1.NextFloorWayPointInitInfos_.Clone();
		TreasureCardInfos_ = p1.TreasureCardInfos_.Clone();
		CompletedEventIds_ = p1.CompletedEventIds_.Clone();
		WayPointRoute_ = p1.WayPointRoute_.Clone();
		Currencies_ = p1.Currencies_.Clone();
		FormationCharIds_ = p1.FormationCharIds_.Clone();
		DeadCharIds_ = p1.DeadCharIds_.Clone();
		Difficulty_ = p1.Difficulty_;
		BattleCount_ = p1.BattleCount_;
		UsedLimitators_ = p1.UsedLimitators_.Clone();
		TreasureCardDropRefreshCount_ = p1.TreasureCardDropRefreshCount_;
		DisplayItems_ = p1.DisplayItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProClimbTowerSingleGameInfo Clone()
	{
		return new ProClimbTowerSingleGameInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProClimbTowerSingleGameInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProClimbTowerSingleGameInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (TowerId != p1.TowerId)
		{
			return false;
		}
		if (CurrWayPointId != p1.CurrWayPointId)
		{
			return false;
		}
		if (!object.Equals(CurrEventInfo, p1.CurrEventInfo))
		{
			return false;
		}
		if (!NextFloorWayPointInitInfos_.Equals(p1.NextFloorWayPointInitInfos_))
		{
			return false;
		}
		if (!TreasureCardInfos_.Equals(p1.TreasureCardInfos_))
		{
			return false;
		}
		if (!CompletedEventIds_.Equals(p1.CompletedEventIds_))
		{
			return false;
		}
		if (!WayPointRoute_.Equals(p1.WayPointRoute_))
		{
			return false;
		}
		if (!Currencies.Equals(p1.Currencies))
		{
			return false;
		}
		if (!FormationCharIds_.Equals(p1.FormationCharIds_))
		{
			return false;
		}
		if (!DeadCharIds_.Equals(p1.DeadCharIds_))
		{
			return false;
		}
		if (Difficulty != p1.Difficulty)
		{
			return false;
		}
		if (BattleCount != p1.BattleCount)
		{
			return false;
		}
		if (!UsedLimitators_.Equals(p1.UsedLimitators_))
		{
			return false;
		}
		if (TreasureCardDropRefreshCount != p1.TreasureCardDropRefreshCount)
		{
			return false;
		}
		if (!DisplayItems.Equals(p1.DisplayItems))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TowerId != 0)
		{
			num ^= TowerId.GetHashCode();
		}
		if (CurrWayPointId != 0)
		{
			num ^= CurrWayPointId.GetHashCode();
		}
		if (CurrEventInfo_ != null)
		{
			num ^= CurrEventInfo.GetHashCode();
		}
		num ^= NextFloorWayPointInitInfos_.GetHashCode();
		num ^= TreasureCardInfos_.GetHashCode();
		num ^= CompletedEventIds_.GetHashCode();
		num ^= WayPointRoute_.GetHashCode();
		num ^= Currencies.GetHashCode();
		num ^= FormationCharIds_.GetHashCode();
		num ^= DeadCharIds_.GetHashCode();
		if (Difficulty != 0)
		{
			num ^= Difficulty.GetHashCode();
		}
		if (BattleCount != 0)
		{
			num ^= BattleCount.GetHashCode();
		}
		num ^= UsedLimitators_.GetHashCode();
		if (TreasureCardDropRefreshCount != 0)
		{
			num ^= TreasureCardDropRefreshCount.GetHashCode();
		}
		num ^= DisplayItems.GetHashCode();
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
		if (TowerId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(TowerId);
		}
		if (CurrWayPointId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(CurrWayPointId);
		}
		if (CurrEventInfo_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(CurrEventInfo);
		}
		NextFloorWayPointInitInfos_.WriteTo(p1, _repeated_NextFloorWayPointInitInfos_codec);
		TreasureCardInfos_.WriteTo(p1, _repeated_TreasureCardInfos_codec);
		CompletedEventIds_.WriteTo(p1, _repeated_CompletedEventIds_codec);
		Currencies_.WriteTo(p1, _map_Currencies_codec);
		WayPointRoute_.WriteTo(p1, _repeated_WayPointRoute_codec);
		FormationCharIds_.WriteTo(p1, _repeated_FormationCharIds_codec);
		DeadCharIds_.WriteTo(p1, _repeated_DeadCharIds_codec);
		if (Difficulty != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(Difficulty);
		}
		if (BattleCount != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(BattleCount);
		}
		UsedLimitators_.WriteTo(p1, _repeated_UsedLimitators_codec);
		if (TreasureCardDropRefreshCount != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(TreasureCardDropRefreshCount);
		}
		DisplayItems_.WriteTo(p1, _map_DisplayItems_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (TowerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TowerId);
		}
		if (CurrWayPointId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurrWayPointId);
		}
		if (CurrEventInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CurrEventInfo);
		}
		num += NextFloorWayPointInitInfos_.CalculateSize(_repeated_NextFloorWayPointInitInfos_codec);
		num += TreasureCardInfos_.CalculateSize(_repeated_TreasureCardInfos_codec);
		num += CompletedEventIds_.CalculateSize(_repeated_CompletedEventIds_codec);
		num += WayPointRoute_.CalculateSize(_repeated_WayPointRoute_codec);
		num += Currencies_.CalculateSize(_map_Currencies_codec);
		num += FormationCharIds_.CalculateSize(_repeated_FormationCharIds_codec);
		num += DeadCharIds_.CalculateSize(_repeated_DeadCharIds_codec);
		if (Difficulty != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Difficulty);
		}
		if (BattleCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleCount);
		}
		num += UsedLimitators_.CalculateSize(_repeated_UsedLimitators_codec);
		if (TreasureCardDropRefreshCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TreasureCardDropRefreshCount);
		}
		num += DisplayItems_.CalculateSize(_map_DisplayItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProClimbTowerSingleGameInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.TowerId != 0)
		{
			TowerId = p1.TowerId;
		}
		if (p1.CurrWayPointId != 0)
		{
			CurrWayPointId = p1.CurrWayPointId;
		}
		if (p1.CurrEventInfo_ != null)
		{
			if (CurrEventInfo_ == null)
			{
				CurrEventInfo_ = new ProClimbTowerEventInfo();
			}
			CurrEventInfo.MergeFrom(p1.CurrEventInfo);
		}
		NextFloorWayPointInitInfos_.Add(p1.NextFloorWayPointInitInfos_);
		TreasureCardInfos_.Add(p1.TreasureCardInfos_);
		CompletedEventIds_.Add(p1.CompletedEventIds_);
		WayPointRoute_.Add(p1.WayPointRoute_);
		Currencies_.Add(p1.Currencies_);
		FormationCharIds_.Add(p1.FormationCharIds_);
		DeadCharIds_.Add(p1.DeadCharIds_);
		if (p1.Difficulty != 0)
		{
			Difficulty = p1.Difficulty;
		}
		if (p1.BattleCount != 0)
		{
			BattleCount = p1.BattleCount;
		}
		UsedLimitators_.Add(p1.UsedLimitators_);
		if (p1.TreasureCardDropRefreshCount != 0)
		{
			TreasureCardDropRefreshCount = p1.TreasureCardDropRefreshCount;
		}
		DisplayItems_.Add(p1.DisplayItems_);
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
				TowerId = p1.ReadInt32();
				break;
			case 16u:
				CurrWayPointId = p1.ReadInt32();
				break;
			case 26u:
				if (CurrEventInfo_ == null)
				{
					CurrEventInfo_ = new ProClimbTowerEventInfo();
				}
				p1.ReadMessage(CurrEventInfo_);
				break;
			case 34u:
				NextFloorWayPointInitInfos_.AddEntriesFrom(p1, _repeated_NextFloorWayPointInitInfos_codec);
				break;
			case 42u:
				TreasureCardInfos_.AddEntriesFrom(p1, _repeated_TreasureCardInfos_codec);
				break;
			case 48u:
			case 50u:
				CompletedEventIds_.AddEntriesFrom(p1, _repeated_CompletedEventIds_codec);
				break;
			case 58u:
				Currencies_.AddEntriesFrom(p1, _map_Currencies_codec);
				break;
			case 64u:
			case 66u:
				WayPointRoute_.AddEntriesFrom(p1, _repeated_WayPointRoute_codec);
				break;
			case 72u:
			case 74u:
				FormationCharIds_.AddEntriesFrom(p1, _repeated_FormationCharIds_codec);
				break;
			case 80u:
			case 82u:
				DeadCharIds_.AddEntriesFrom(p1, _repeated_DeadCharIds_codec);
				break;
			case 88u:
				Difficulty = p1.ReadInt32();
				break;
			case 96u:
				BattleCount = p1.ReadInt32();
				break;
			case 104u:
			case 106u:
				UsedLimitators_.AddEntriesFrom(p1, _repeated_UsedLimitators_codec);
				break;
			case 112u:
				TreasureCardDropRefreshCount = p1.ReadInt32();
				break;
			case 122u:
				DisplayItems_.AddEntriesFrom(p1, _map_DisplayItems_codec);
				break;
			}
		}
	}
}
