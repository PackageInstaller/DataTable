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
	public ProClimbTowerSingleGameInfo(ProClimbTowerSingleGameInfo _1)
		: this()
	{
		TowerId_ = _1.TowerId_;
		CurrWayPointId_ = _1.CurrWayPointId_;
		CurrEventInfo_ = ((_1.CurrEventInfo_ != null) ? _1.CurrEventInfo_.Clone() : null);
		NextFloorWayPointInitInfos_ = _1.NextFloorWayPointInitInfos_.Clone();
		TreasureCardInfos_ = _1.TreasureCardInfos_.Clone();
		CompletedEventIds_ = _1.CompletedEventIds_.Clone();
		WayPointRoute_ = _1.WayPointRoute_.Clone();
		Currencies_ = _1.Currencies_.Clone();
		FormationCharIds_ = _1.FormationCharIds_.Clone();
		DeadCharIds_ = _1.DeadCharIds_.Clone();
		Difficulty_ = _1.Difficulty_;
		BattleCount_ = _1.BattleCount_;
		UsedLimitators_ = _1.UsedLimitators_.Clone();
		TreasureCardDropRefreshCount_ = _1.TreasureCardDropRefreshCount_;
		DisplayItems_ = _1.DisplayItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProClimbTowerSingleGameInfo Clone()
	{
		return new ProClimbTowerSingleGameInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProClimbTowerSingleGameInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProClimbTowerSingleGameInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (TowerId != _1.TowerId)
		{
			return false;
		}
		if (CurrWayPointId != _1.CurrWayPointId)
		{
			return false;
		}
		if (!object.Equals(CurrEventInfo, _1.CurrEventInfo))
		{
			return false;
		}
		if (!NextFloorWayPointInitInfos_.Equals(_1.NextFloorWayPointInitInfos_))
		{
			return false;
		}
		if (!TreasureCardInfos_.Equals(_1.TreasureCardInfos_))
		{
			return false;
		}
		if (!CompletedEventIds_.Equals(_1.CompletedEventIds_))
		{
			return false;
		}
		if (!WayPointRoute_.Equals(_1.WayPointRoute_))
		{
			return false;
		}
		if (!Currencies.Equals(_1.Currencies))
		{
			return false;
		}
		if (!FormationCharIds_.Equals(_1.FormationCharIds_))
		{
			return false;
		}
		if (!DeadCharIds_.Equals(_1.DeadCharIds_))
		{
			return false;
		}
		if (Difficulty != _1.Difficulty)
		{
			return false;
		}
		if (BattleCount != _1.BattleCount)
		{
			return false;
		}
		if (!UsedLimitators_.Equals(_1.UsedLimitators_))
		{
			return false;
		}
		if (TreasureCardDropRefreshCount != _1.TreasureCardDropRefreshCount)
		{
			return false;
		}
		if (!DisplayItems.Equals(_1.DisplayItems))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (TowerId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(TowerId);
		}
		if (CurrWayPointId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(CurrWayPointId);
		}
		if (CurrEventInfo_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(CurrEventInfo);
		}
		NextFloorWayPointInitInfos_.WriteTo(_1, _repeated_NextFloorWayPointInitInfos_codec);
		TreasureCardInfos_.WriteTo(_1, _repeated_TreasureCardInfos_codec);
		CompletedEventIds_.WriteTo(_1, _repeated_CompletedEventIds_codec);
		Currencies_.WriteTo(_1, _map_Currencies_codec);
		WayPointRoute_.WriteTo(_1, _repeated_WayPointRoute_codec);
		FormationCharIds_.WriteTo(_1, _repeated_FormationCharIds_codec);
		DeadCharIds_.WriteTo(_1, _repeated_DeadCharIds_codec);
		if (Difficulty != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(Difficulty);
		}
		if (BattleCount != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(BattleCount);
		}
		UsedLimitators_.WriteTo(_1, _repeated_UsedLimitators_codec);
		if (TreasureCardDropRefreshCount != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(TreasureCardDropRefreshCount);
		}
		DisplayItems_.WriteTo(_1, _map_DisplayItems_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ProClimbTowerSingleGameInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.TowerId != 0)
		{
			TowerId = _1.TowerId;
		}
		if (_1.CurrWayPointId != 0)
		{
			CurrWayPointId = _1.CurrWayPointId;
		}
		if (_1.CurrEventInfo_ != null)
		{
			if (CurrEventInfo_ == null)
			{
				CurrEventInfo_ = new ProClimbTowerEventInfo();
			}
			CurrEventInfo.MergeFrom(_1.CurrEventInfo);
		}
		NextFloorWayPointInitInfos_.Add(_1.NextFloorWayPointInitInfos_);
		TreasureCardInfos_.Add(_1.TreasureCardInfos_);
		CompletedEventIds_.Add(_1.CompletedEventIds_);
		WayPointRoute_.Add(_1.WayPointRoute_);
		Currencies_.Add(_1.Currencies_);
		FormationCharIds_.Add(_1.FormationCharIds_);
		DeadCharIds_.Add(_1.DeadCharIds_);
		if (_1.Difficulty != 0)
		{
			Difficulty = _1.Difficulty;
		}
		if (_1.BattleCount != 0)
		{
			BattleCount = _1.BattleCount;
		}
		UsedLimitators_.Add(_1.UsedLimitators_);
		if (_1.TreasureCardDropRefreshCount != 0)
		{
			TreasureCardDropRefreshCount = _1.TreasureCardDropRefreshCount;
		}
		DisplayItems_.Add(_1.DisplayItems_);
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
				TowerId = _1.ReadInt32();
				break;
			case 16u:
				CurrWayPointId = _1.ReadInt32();
				break;
			case 26u:
				if (CurrEventInfo_ == null)
				{
					CurrEventInfo_ = new ProClimbTowerEventInfo();
				}
				_1.ReadMessage(CurrEventInfo_);
				break;
			case 34u:
				NextFloorWayPointInitInfos_.AddEntriesFrom(_1, _repeated_NextFloorWayPointInitInfos_codec);
				break;
			case 42u:
				TreasureCardInfos_.AddEntriesFrom(_1, _repeated_TreasureCardInfos_codec);
				break;
			case 48u:
			case 50u:
				CompletedEventIds_.AddEntriesFrom(_1, _repeated_CompletedEventIds_codec);
				break;
			case 58u:
				Currencies_.AddEntriesFrom(_1, _map_Currencies_codec);
				break;
			case 64u:
			case 66u:
				WayPointRoute_.AddEntriesFrom(_1, _repeated_WayPointRoute_codec);
				break;
			case 72u:
			case 74u:
				FormationCharIds_.AddEntriesFrom(_1, _repeated_FormationCharIds_codec);
				break;
			case 80u:
			case 82u:
				DeadCharIds_.AddEntriesFrom(_1, _repeated_DeadCharIds_codec);
				break;
			case 88u:
				Difficulty = _1.ReadInt32();
				break;
			case 96u:
				BattleCount = _1.ReadInt32();
				break;
			case 104u:
			case 106u:
				UsedLimitators_.AddEntriesFrom(_1, _repeated_UsedLimitators_codec);
				break;
			case 112u:
				TreasureCardDropRefreshCount = _1.ReadInt32();
				break;
			case 122u:
				DisplayItems_.AddEntriesFrom(_1, _map_DisplayItems_codec);
				break;
			}
		}
	}
}
