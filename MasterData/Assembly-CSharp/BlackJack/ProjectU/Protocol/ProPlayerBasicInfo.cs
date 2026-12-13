using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPlayerBasicInfo : IMessage<ProPlayerBasicInfo>, IMessage, IEquatable<ProPlayerBasicInfo>, IDeepCloneable<ProPlayerBasicInfo>
{
	private static readonly MessageParser<ProPlayerBasicInfo> _parser = new MessageParser<ProPlayerBasicInfo>(() => new ProPlayerBasicInfo());

	private UnknownFieldSet _unknownFields;

	public const int UserIdFieldNumber = 1;

	private string UserId_ = "";

	public const int PlayerNameFieldNumber = 2;

	private string PlayerName_ = "";

	public const int GenderFieldNumber = 3;

	private int Gender_;

	public const int PlayerLevelFieldNumber = 4;

	private int PlayerLevel_;

	public const int ExpFieldNumber = 5;

	private int Exp_;

	public const int HeadIconFieldNumber = 6;

	private long HeadIcon_;

	public const int PlayerActionNextFlushTimeFieldNumber = 7;

	private long PlayerActionNextFlushTime_;

	public const int GuideCompleteFlagsFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_GuideCompleteFlags_codec = FieldCodec.ForInt32(66u);

	private readonly RepeatedField<int> GuideCompleteFlags_ = new RepeatedField<int>();

	public const int EnergyFieldNumber = 9;

	private int Energy_;

	public const int CurrenciesFieldNumber = 10;

	private static readonly FieldCodec<long> _repeated_Currencies_codec = FieldCodec.ForInt64(82u);

	private readonly RepeatedField<long> Currencies_ = new RepeatedField<long>();

	public const int ArenaTicketFieldNumber = 11;

	private int ArenaTicket_;

	public const int UnlockedHeadFrameIdsFieldNumber = 12;

	private static readonly FieldCodec<int> _repeated_UnlockedHeadFrameIds_codec = FieldCodec.ForInt32(98u);

	private readonly RepeatedField<int> UnlockedHeadFrameIds_ = new RepeatedField<int>();

	public const int BuyEnergyTimesDailyFieldNumber = 13;

	private int BuyEnergyTimesDaily_;

	public const int EnergyFlushTimeFieldNumber = 14;

	private long EnergyFlushTime_;

	public const int CreateTimeFieldNumber = 15;

	private long CreateTime_;

	public const int HasGuideChangeNameFieldNumber = 16;

	private bool HasGuideChangeName_;

	public const int FuncOpenFlagsFieldNumber = 17;

	private static readonly FieldCodec<int> _repeated_FuncOpenFlags_codec = FieldCodec.ForInt32(138u);

	private readonly RepeatedField<int> FuncOpenFlags_ = new RepeatedField<int>();

	public const int UnlockedPetIdsFieldNumber = 18;

	private static readonly FieldCodec<int> _repeated_UnlockedPetIds_codec = FieldCodec.ForInt32(146u);

	private readonly RepeatedField<int> UnlockedPetIds_ = new RepeatedField<int>();

	public const int PetIdFieldNumber = 19;

	private int PetId_;

	public const int RechargeRMBCountFieldNumber = 20;

	private long RechargeRMBCount_;

	public const int DailyGotLimitCurrenciesFieldNumber = 21;

	private static readonly FieldCodec<long> _repeated_DailyGotLimitCurrencies_codec = FieldCodec.ForInt64(170u);

	private readonly RepeatedField<long> DailyGotLimitCurrencies_ = new RepeatedField<long>();

	public const int ArenaBattleInvitationFlagFieldNumber = 22;

	private bool ArenaBattleInvitationFlag_;

	public const int ServerCreateTimeFieldNumber = 23;

	private long ServerCreateTime_;

	public const int NoviceSpeedInfoFieldNumber = 24;

	private ProNoviceSpeedInfo NoviceSpeedInfo_;

	public const int PeakArenaFlagFieldNumber = 25;

	private static readonly FieldCodec<int> _repeated_PeakArenaFlag_codec = FieldCodec.ForInt32(202u);

	private readonly RepeatedField<int> PeakArenaFlag_ = new RepeatedField<int>();

	public const int UnlockedTitleIdsFieldNumber = 26;

	private static readonly FieldCodec<int> _repeated_UnlockedTitleIds_codec = FieldCodec.ForInt32(210u);

	private readonly RepeatedField<int> UnlockedTitleIds_ = new RepeatedField<int>();

	public const int UnlockedBadgeAndDateTimeFieldNumber = 27;

	private static readonly MapField<int, long>.Codec _map_UnlockedBadgeAndDateTime_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 218u);

	private readonly MapField<int, long> UnlockedBadgeAndDateTime_ = new MapField<int, long>();

	public const int UnlockTrophyRarityAndCountFieldNumber = 28;

	private static readonly MapField<int, int>.Codec _map_UnlockTrophyRarityAndCount_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 226u);

	private readonly MapField<int, int> UnlockTrophyRarityAndCount_ = new MapField<int, int>();

	public const int EquipBadgeIdsFieldNumber = 29;

	private static readonly FieldCodec<int> _repeated_EquipBadgeIds_codec = FieldCodec.ForInt32(234u);

	private readonly RepeatedField<int> EquipBadgeIds_ = new RepeatedField<int>();

	public const int EquipBadgeGainDateTimesFieldNumber = 30;

	private static readonly FieldCodec<long> _repeated_EquipBadgeGainDateTimes_codec = FieldCodec.ForInt64(242u);

	private readonly RepeatedField<long> EquipBadgeGainDateTimes_ = new RepeatedField<long>();

	public const int EquipTitleIdFieldNumber = 31;

	private int EquipTitleId_;

	public const int RetrievalInfoFieldNumber = 32;

	private ProPlayerLostRewardRetrievalInfo RetrievalInfo_;

	public const int TimeoutTitleIdsFieldNumber = 33;

	private static readonly FieldCodec<int> _repeated_TimeoutTitleIds_codec = FieldCodec.ForInt32(266u);

	private readonly RepeatedField<int> TimeoutTitleIds_ = new RepeatedField<int>();

	public const int CharacterShowSwitchStatesFieldNumber = 34;

	private static readonly FieldCodec<ProInt2BoolPair> _repeated_CharacterShowSwitchStates_codec = FieldCodec.ForMessage(274u, ProInt2BoolPair.Parser);

	private readonly RepeatedField<ProInt2BoolPair> CharacterShowSwitchStates_ = new RepeatedField<ProInt2BoolPair>();

	public const int WeeklyGotLimitCurrenciesFieldNumber = 35;

	private static readonly FieldCodec<long> _repeated_WeeklyGotLimitCurrencies_codec = FieldCodec.ForInt64(282u);

	private readonly RepeatedField<long> WeeklyGotLimitCurrencies_ = new RepeatedField<long>();

	public const int BanNameChangeEndTimeFieldNumber = 36;

	private long BanNameChangeEndTime_;

	public const int UnlockedHeadIconIdsFieldNumber = 37;

	private static readonly FieldCodec<int> _repeated_UnlockedHeadIconIds_codec = FieldCodec.ForInt32(298u);

	private readonly RepeatedField<int> UnlockedHeadIconIds_ = new RepeatedField<int>();

	public const int HeadBattleShowFieldNumber = 38;

	private long HeadBattleShow_;

	public const int VoucherNumFieldNumber = 39;

	private int VoucherNum_;

	public const int BoxEnergyFieldNumber = 40;

	private int BoxEnergy_;

	public const int BoxEnergyFlushFieldNumber = 41;

	private bool BoxEnergyFlush_;

	public const int BoxEnergyInitFieldNumber = 42;

	private bool BoxEnergyInit_;

	public const int LogoutTimeFieldNumber = 43;

	private long LogoutTime_;

	public const int BackFlowTimeFieldNumber = 44;

	private long BackFlowTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ProPlayerBasicInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string UserId
	{
		get
		{
			return UserId_;
		}
		set
		{
			UserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string PlayerName
	{
		get
		{
			return PlayerName_;
		}
		set
		{
			PlayerName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int Gender
	{
		get
		{
			return Gender_;
		}
		set
		{
			Gender_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PlayerLevel
	{
		get
		{
			return PlayerLevel_;
		}
		set
		{
			PlayerLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Exp
	{
		get
		{
			return Exp_;
		}
		set
		{
			Exp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long HeadIcon
	{
		get
		{
			return HeadIcon_;
		}
		set
		{
			HeadIcon_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long PlayerActionNextFlushTime
	{
		get
		{
			return PlayerActionNextFlushTime_;
		}
		set
		{
			PlayerActionNextFlushTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> GuideCompleteFlags => GuideCompleteFlags_;

	[DebuggerNonUserCode]
	public int Energy
	{
		get
		{
			return Energy_;
		}
		set
		{
			Energy_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<long> Currencies => Currencies_;

	[DebuggerNonUserCode]
	public int ArenaTicket
	{
		get
		{
			return ArenaTicket_;
		}
		set
		{
			ArenaTicket_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> UnlockedHeadFrameIds => UnlockedHeadFrameIds_;

	[DebuggerNonUserCode]
	public int BuyEnergyTimesDaily
	{
		get
		{
			return BuyEnergyTimesDaily_;
		}
		set
		{
			BuyEnergyTimesDaily_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long EnergyFlushTime
	{
		get
		{
			return EnergyFlushTime_;
		}
		set
		{
			EnergyFlushTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long CreateTime
	{
		get
		{
			return CreateTime_;
		}
		set
		{
			CreateTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool HasGuideChangeName
	{
		get
		{
			return HasGuideChangeName_;
		}
		set
		{
			HasGuideChangeName_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> FuncOpenFlags => FuncOpenFlags_;

	[DebuggerNonUserCode]
	public RepeatedField<int> UnlockedPetIds => UnlockedPetIds_;

	[DebuggerNonUserCode]
	public int PetId
	{
		get
		{
			return PetId_;
		}
		set
		{
			PetId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long RechargeRMBCount
	{
		get
		{
			return RechargeRMBCount_;
		}
		set
		{
			RechargeRMBCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<long> DailyGotLimitCurrencies => DailyGotLimitCurrencies_;

	[DebuggerNonUserCode]
	public bool ArenaBattleInvitationFlag
	{
		get
		{
			return ArenaBattleInvitationFlag_;
		}
		set
		{
			ArenaBattleInvitationFlag_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long ServerCreateTime
	{
		get
		{
			return ServerCreateTime_;
		}
		set
		{
			ServerCreateTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProNoviceSpeedInfo NoviceSpeedInfo
	{
		get
		{
			return NoviceSpeedInfo_;
		}
		set
		{
			NoviceSpeedInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> PeakArenaFlag => PeakArenaFlag_;

	[DebuggerNonUserCode]
	public RepeatedField<int> UnlockedTitleIds => UnlockedTitleIds_;

	[DebuggerNonUserCode]
	public MapField<int, long> UnlockedBadgeAndDateTime => UnlockedBadgeAndDateTime_;

	[DebuggerNonUserCode]
	public MapField<int, int> UnlockTrophyRarityAndCount => UnlockTrophyRarityAndCount_;

	[DebuggerNonUserCode]
	public RepeatedField<int> EquipBadgeIds => EquipBadgeIds_;

	[DebuggerNonUserCode]
	public RepeatedField<long> EquipBadgeGainDateTimes => EquipBadgeGainDateTimes_;

	[DebuggerNonUserCode]
	public int EquipTitleId
	{
		get
		{
			return EquipTitleId_;
		}
		set
		{
			EquipTitleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPlayerLostRewardRetrievalInfo RetrievalInfo
	{
		get
		{
			return RetrievalInfo_;
		}
		set
		{
			RetrievalInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> TimeoutTitleIds => TimeoutTitleIds_;

	[DebuggerNonUserCode]
	public RepeatedField<ProInt2BoolPair> CharacterShowSwitchStates => CharacterShowSwitchStates_;

	[DebuggerNonUserCode]
	public RepeatedField<long> WeeklyGotLimitCurrencies => WeeklyGotLimitCurrencies_;

	[DebuggerNonUserCode]
	public long BanNameChangeEndTime
	{
		get
		{
			return BanNameChangeEndTime_;
		}
		set
		{
			BanNameChangeEndTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> UnlockedHeadIconIds => UnlockedHeadIconIds_;

	[DebuggerNonUserCode]
	public long HeadBattleShow
	{
		get
		{
			return HeadBattleShow_;
		}
		set
		{
			HeadBattleShow_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int VoucherNum
	{
		get
		{
			return VoucherNum_;
		}
		set
		{
			VoucherNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BoxEnergy
	{
		get
		{
			return BoxEnergy_;
		}
		set
		{
			BoxEnergy_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool BoxEnergyFlush
	{
		get
		{
			return BoxEnergyFlush_;
		}
		set
		{
			BoxEnergyFlush_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool BoxEnergyInit
	{
		get
		{
			return BoxEnergyInit_;
		}
		set
		{
			BoxEnergyInit_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long LogoutTime
	{
		get
		{
			return LogoutTime_;
		}
		set
		{
			LogoutTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long BackFlowTime
	{
		get
		{
			return BackFlowTime_;
		}
		set
		{
			BackFlowTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPlayerBasicInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProPlayerBasicInfo(ProPlayerBasicInfo _1)
		: this()
	{
		UserId_ = _1.UserId_;
		PlayerName_ = _1.PlayerName_;
		Gender_ = _1.Gender_;
		PlayerLevel_ = _1.PlayerLevel_;
		Exp_ = _1.Exp_;
		HeadIcon_ = _1.HeadIcon_;
		PlayerActionNextFlushTime_ = _1.PlayerActionNextFlushTime_;
		GuideCompleteFlags_ = _1.GuideCompleteFlags_.Clone();
		Energy_ = _1.Energy_;
		Currencies_ = _1.Currencies_.Clone();
		ArenaTicket_ = _1.ArenaTicket_;
		UnlockedHeadFrameIds_ = _1.UnlockedHeadFrameIds_.Clone();
		BuyEnergyTimesDaily_ = _1.BuyEnergyTimesDaily_;
		EnergyFlushTime_ = _1.EnergyFlushTime_;
		CreateTime_ = _1.CreateTime_;
		HasGuideChangeName_ = _1.HasGuideChangeName_;
		FuncOpenFlags_ = _1.FuncOpenFlags_.Clone();
		UnlockedPetIds_ = _1.UnlockedPetIds_.Clone();
		PetId_ = _1.PetId_;
		RechargeRMBCount_ = _1.RechargeRMBCount_;
		DailyGotLimitCurrencies_ = _1.DailyGotLimitCurrencies_.Clone();
		ArenaBattleInvitationFlag_ = _1.ArenaBattleInvitationFlag_;
		ServerCreateTime_ = _1.ServerCreateTime_;
		NoviceSpeedInfo_ = ((_1.NoviceSpeedInfo_ != null) ? _1.NoviceSpeedInfo_.Clone() : null);
		PeakArenaFlag_ = _1.PeakArenaFlag_.Clone();
		UnlockedTitleIds_ = _1.UnlockedTitleIds_.Clone();
		UnlockedBadgeAndDateTime_ = _1.UnlockedBadgeAndDateTime_.Clone();
		UnlockTrophyRarityAndCount_ = _1.UnlockTrophyRarityAndCount_.Clone();
		EquipBadgeIds_ = _1.EquipBadgeIds_.Clone();
		EquipBadgeGainDateTimes_ = _1.EquipBadgeGainDateTimes_.Clone();
		EquipTitleId_ = _1.EquipTitleId_;
		RetrievalInfo_ = ((_1.RetrievalInfo_ != null) ? _1.RetrievalInfo_.Clone() : null);
		TimeoutTitleIds_ = _1.TimeoutTitleIds_.Clone();
		CharacterShowSwitchStates_ = _1.CharacterShowSwitchStates_.Clone();
		WeeklyGotLimitCurrencies_ = _1.WeeklyGotLimitCurrencies_.Clone();
		BanNameChangeEndTime_ = _1.BanNameChangeEndTime_;
		UnlockedHeadIconIds_ = _1.UnlockedHeadIconIds_.Clone();
		HeadBattleShow_ = _1.HeadBattleShow_;
		VoucherNum_ = _1.VoucherNum_;
		BoxEnergy_ = _1.BoxEnergy_;
		BoxEnergyFlush_ = _1.BoxEnergyFlush_;
		BoxEnergyInit_ = _1.BoxEnergyInit_;
		LogoutTime_ = _1.LogoutTime_;
		BackFlowTime_ = _1.BackFlowTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPlayerBasicInfo Clone()
	{
		return new ProPlayerBasicInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProPlayerBasicInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPlayerBasicInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (UserId != _1.UserId)
		{
			return false;
		}
		if (PlayerName != _1.PlayerName)
		{
			return false;
		}
		if (Gender != _1.Gender)
		{
			return false;
		}
		if (PlayerLevel != _1.PlayerLevel)
		{
			return false;
		}
		if (Exp != _1.Exp)
		{
			return false;
		}
		if (HeadIcon != _1.HeadIcon)
		{
			return false;
		}
		if (PlayerActionNextFlushTime != _1.PlayerActionNextFlushTime)
		{
			return false;
		}
		if (!GuideCompleteFlags_.Equals(_1.GuideCompleteFlags_))
		{
			return false;
		}
		if (Energy != _1.Energy)
		{
			return false;
		}
		if (!Currencies_.Equals(_1.Currencies_))
		{
			return false;
		}
		if (ArenaTicket != _1.ArenaTicket)
		{
			return false;
		}
		if (!UnlockedHeadFrameIds_.Equals(_1.UnlockedHeadFrameIds_))
		{
			return false;
		}
		if (BuyEnergyTimesDaily != _1.BuyEnergyTimesDaily)
		{
			return false;
		}
		if (EnergyFlushTime != _1.EnergyFlushTime)
		{
			return false;
		}
		if (CreateTime != _1.CreateTime)
		{
			return false;
		}
		if (HasGuideChangeName != _1.HasGuideChangeName)
		{
			return false;
		}
		if (!FuncOpenFlags_.Equals(_1.FuncOpenFlags_))
		{
			return false;
		}
		if (!UnlockedPetIds_.Equals(_1.UnlockedPetIds_))
		{
			return false;
		}
		if (PetId != _1.PetId)
		{
			return false;
		}
		if (RechargeRMBCount != _1.RechargeRMBCount)
		{
			return false;
		}
		if (!DailyGotLimitCurrencies_.Equals(_1.DailyGotLimitCurrencies_))
		{
			return false;
		}
		if (ArenaBattleInvitationFlag != _1.ArenaBattleInvitationFlag)
		{
			return false;
		}
		if (ServerCreateTime != _1.ServerCreateTime)
		{
			return false;
		}
		if (!object.Equals(NoviceSpeedInfo, _1.NoviceSpeedInfo))
		{
			return false;
		}
		if (!PeakArenaFlag_.Equals(_1.PeakArenaFlag_))
		{
			return false;
		}
		if (!UnlockedTitleIds_.Equals(_1.UnlockedTitleIds_))
		{
			return false;
		}
		if (!UnlockedBadgeAndDateTime.Equals(_1.UnlockedBadgeAndDateTime))
		{
			return false;
		}
		if (!UnlockTrophyRarityAndCount.Equals(_1.UnlockTrophyRarityAndCount))
		{
			return false;
		}
		if (!EquipBadgeIds_.Equals(_1.EquipBadgeIds_))
		{
			return false;
		}
		if (!EquipBadgeGainDateTimes_.Equals(_1.EquipBadgeGainDateTimes_))
		{
			return false;
		}
		if (EquipTitleId != _1.EquipTitleId)
		{
			return false;
		}
		if (!object.Equals(RetrievalInfo, _1.RetrievalInfo))
		{
			return false;
		}
		if (!TimeoutTitleIds_.Equals(_1.TimeoutTitleIds_))
		{
			return false;
		}
		if (!CharacterShowSwitchStates_.Equals(_1.CharacterShowSwitchStates_))
		{
			return false;
		}
		if (!WeeklyGotLimitCurrencies_.Equals(_1.WeeklyGotLimitCurrencies_))
		{
			return false;
		}
		if (BanNameChangeEndTime != _1.BanNameChangeEndTime)
		{
			return false;
		}
		if (!UnlockedHeadIconIds_.Equals(_1.UnlockedHeadIconIds_))
		{
			return false;
		}
		if (HeadBattleShow != _1.HeadBattleShow)
		{
			return false;
		}
		if (VoucherNum != _1.VoucherNum)
		{
			return false;
		}
		if (BoxEnergy != _1.BoxEnergy)
		{
			return false;
		}
		if (BoxEnergyFlush != _1.BoxEnergyFlush)
		{
			return false;
		}
		if (BoxEnergyInit != _1.BoxEnergyInit)
		{
			return false;
		}
		if (LogoutTime != _1.LogoutTime)
		{
			return false;
		}
		if (BackFlowTime != _1.BackFlowTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (UserId.Length != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (PlayerName.Length != 0)
		{
			num ^= PlayerName.GetHashCode();
		}
		if (Gender != 0)
		{
			num ^= Gender.GetHashCode();
		}
		if (PlayerLevel != 0)
		{
			num ^= PlayerLevel.GetHashCode();
		}
		if (Exp != 0)
		{
			num ^= Exp.GetHashCode();
		}
		if (HeadIcon != 0L)
		{
			num ^= HeadIcon.GetHashCode();
		}
		if (PlayerActionNextFlushTime != 0L)
		{
			num ^= PlayerActionNextFlushTime.GetHashCode();
		}
		num ^= GuideCompleteFlags_.GetHashCode();
		if (Energy != 0)
		{
			num ^= Energy.GetHashCode();
		}
		num ^= Currencies_.GetHashCode();
		if (ArenaTicket != 0)
		{
			num ^= ArenaTicket.GetHashCode();
		}
		num ^= UnlockedHeadFrameIds_.GetHashCode();
		if (BuyEnergyTimesDaily != 0)
		{
			num ^= BuyEnergyTimesDaily.GetHashCode();
		}
		if (EnergyFlushTime != 0L)
		{
			num ^= EnergyFlushTime.GetHashCode();
		}
		if (CreateTime != 0L)
		{
			num ^= CreateTime.GetHashCode();
		}
		if (HasGuideChangeName)
		{
			num ^= HasGuideChangeName.GetHashCode();
		}
		num ^= FuncOpenFlags_.GetHashCode();
		num ^= UnlockedPetIds_.GetHashCode();
		if (PetId != 0)
		{
			num ^= PetId.GetHashCode();
		}
		if (RechargeRMBCount != 0L)
		{
			num ^= RechargeRMBCount.GetHashCode();
		}
		num ^= DailyGotLimitCurrencies_.GetHashCode();
		if (ArenaBattleInvitationFlag)
		{
			num ^= ArenaBattleInvitationFlag.GetHashCode();
		}
		if (ServerCreateTime != 0L)
		{
			num ^= ServerCreateTime.GetHashCode();
		}
		if (NoviceSpeedInfo_ != null)
		{
			num ^= NoviceSpeedInfo.GetHashCode();
		}
		num ^= PeakArenaFlag_.GetHashCode();
		num ^= UnlockedTitleIds_.GetHashCode();
		num ^= UnlockedBadgeAndDateTime.GetHashCode();
		num ^= UnlockTrophyRarityAndCount.GetHashCode();
		num ^= EquipBadgeIds_.GetHashCode();
		num ^= EquipBadgeGainDateTimes_.GetHashCode();
		if (EquipTitleId != 0)
		{
			num ^= EquipTitleId.GetHashCode();
		}
		if (RetrievalInfo_ != null)
		{
			num ^= RetrievalInfo.GetHashCode();
		}
		num ^= TimeoutTitleIds_.GetHashCode();
		num ^= CharacterShowSwitchStates_.GetHashCode();
		num ^= WeeklyGotLimitCurrencies_.GetHashCode();
		if (BanNameChangeEndTime != 0L)
		{
			num ^= BanNameChangeEndTime.GetHashCode();
		}
		num ^= UnlockedHeadIconIds_.GetHashCode();
		if (HeadBattleShow != 0L)
		{
			num ^= HeadBattleShow.GetHashCode();
		}
		if (VoucherNum != 0)
		{
			num ^= VoucherNum.GetHashCode();
		}
		if (BoxEnergy != 0)
		{
			num ^= BoxEnergy.GetHashCode();
		}
		if (BoxEnergyFlush)
		{
			num ^= BoxEnergyFlush.GetHashCode();
		}
		if (BoxEnergyInit)
		{
			num ^= BoxEnergyInit.GetHashCode();
		}
		if (LogoutTime != 0L)
		{
			num ^= LogoutTime.GetHashCode();
		}
		if (BackFlowTime != 0L)
		{
			num ^= BackFlowTime.GetHashCode();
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
		if (UserId.Length != 0)
		{
			_1.WriteRawTag(10);
			_1.WriteString(UserId);
		}
		if (PlayerName.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(PlayerName);
		}
		if (Gender != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Gender);
		}
		if (PlayerLevel != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(PlayerLevel);
		}
		if (Exp != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Exp);
		}
		if (HeadIcon != 0L)
		{
			_1.WriteRawTag(48);
			_1.WriteInt64(HeadIcon);
		}
		if (PlayerActionNextFlushTime != 0L)
		{
			_1.WriteRawTag(56);
			_1.WriteInt64(PlayerActionNextFlushTime);
		}
		GuideCompleteFlags_.WriteTo(_1, _repeated_GuideCompleteFlags_codec);
		if (Energy != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(Energy);
		}
		Currencies_.WriteTo(_1, _repeated_Currencies_codec);
		if (ArenaTicket != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(ArenaTicket);
		}
		UnlockedHeadFrameIds_.WriteTo(_1, _repeated_UnlockedHeadFrameIds_codec);
		if (BuyEnergyTimesDaily != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(BuyEnergyTimesDaily);
		}
		if (EnergyFlushTime != 0L)
		{
			_1.WriteRawTag(112);
			_1.WriteInt64(EnergyFlushTime);
		}
		if (CreateTime != 0L)
		{
			_1.WriteRawTag(120);
			_1.WriteInt64(CreateTime);
		}
		if (HasGuideChangeName)
		{
			_1.WriteRawTag(128, 1);
			_1.WriteBool(HasGuideChangeName);
		}
		FuncOpenFlags_.WriteTo(_1, _repeated_FuncOpenFlags_codec);
		UnlockedPetIds_.WriteTo(_1, _repeated_UnlockedPetIds_codec);
		if (PetId != 0)
		{
			_1.WriteRawTag(152, 1);
			_1.WriteInt32(PetId);
		}
		if (RechargeRMBCount != 0L)
		{
			_1.WriteRawTag(160, 1);
			_1.WriteInt64(RechargeRMBCount);
		}
		DailyGotLimitCurrencies_.WriteTo(_1, _repeated_DailyGotLimitCurrencies_codec);
		if (ArenaBattleInvitationFlag)
		{
			_1.WriteRawTag(176, 1);
			_1.WriteBool(ArenaBattleInvitationFlag);
		}
		if (ServerCreateTime != 0L)
		{
			_1.WriteRawTag(184, 1);
			_1.WriteInt64(ServerCreateTime);
		}
		if (NoviceSpeedInfo_ != null)
		{
			_1.WriteRawTag(194, 1);
			_1.WriteMessage(NoviceSpeedInfo);
		}
		PeakArenaFlag_.WriteTo(_1, _repeated_PeakArenaFlag_codec);
		UnlockedTitleIds_.WriteTo(_1, _repeated_UnlockedTitleIds_codec);
		UnlockedBadgeAndDateTime_.WriteTo(_1, _map_UnlockedBadgeAndDateTime_codec);
		UnlockTrophyRarityAndCount_.WriteTo(_1, _map_UnlockTrophyRarityAndCount_codec);
		EquipBadgeIds_.WriteTo(_1, _repeated_EquipBadgeIds_codec);
		EquipBadgeGainDateTimes_.WriteTo(_1, _repeated_EquipBadgeGainDateTimes_codec);
		if (EquipTitleId != 0)
		{
			_1.WriteRawTag(248, 1);
			_1.WriteInt32(EquipTitleId);
		}
		if (RetrievalInfo_ != null)
		{
			_1.WriteRawTag(130, 2);
			_1.WriteMessage(RetrievalInfo);
		}
		TimeoutTitleIds_.WriteTo(_1, _repeated_TimeoutTitleIds_codec);
		CharacterShowSwitchStates_.WriteTo(_1, _repeated_CharacterShowSwitchStates_codec);
		WeeklyGotLimitCurrencies_.WriteTo(_1, _repeated_WeeklyGotLimitCurrencies_codec);
		if (BanNameChangeEndTime != 0L)
		{
			_1.WriteRawTag(160, 2);
			_1.WriteInt64(BanNameChangeEndTime);
		}
		UnlockedHeadIconIds_.WriteTo(_1, _repeated_UnlockedHeadIconIds_codec);
		if (HeadBattleShow != 0L)
		{
			_1.WriteRawTag(176, 2);
			_1.WriteInt64(HeadBattleShow);
		}
		if (VoucherNum != 0)
		{
			_1.WriteRawTag(184, 2);
			_1.WriteInt32(VoucherNum);
		}
		if (BoxEnergy != 0)
		{
			_1.WriteRawTag(192, 2);
			_1.WriteInt32(BoxEnergy);
		}
		if (BoxEnergyFlush)
		{
			_1.WriteRawTag(200, 2);
			_1.WriteBool(BoxEnergyFlush);
		}
		if (BoxEnergyInit)
		{
			_1.WriteRawTag(208, 2);
			_1.WriteBool(BoxEnergyInit);
		}
		if (LogoutTime != 0L)
		{
			_1.WriteRawTag(216, 2);
			_1.WriteInt64(LogoutTime);
		}
		if (BackFlowTime != 0L)
		{
			_1.WriteRawTag(224, 2);
			_1.WriteInt64(BackFlowTime);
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
		if (UserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserId);
		}
		if (PlayerName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PlayerName);
		}
		if (Gender != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Gender);
		}
		if (PlayerLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerLevel);
		}
		if (Exp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Exp);
		}
		if (HeadIcon != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(HeadIcon);
		}
		if (PlayerActionNextFlushTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(PlayerActionNextFlushTime);
		}
		num += GuideCompleteFlags_.CalculateSize(_repeated_GuideCompleteFlags_codec);
		if (Energy != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Energy);
		}
		num += Currencies_.CalculateSize(_repeated_Currencies_codec);
		if (ArenaTicket != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ArenaTicket);
		}
		num += UnlockedHeadFrameIds_.CalculateSize(_repeated_UnlockedHeadFrameIds_codec);
		if (BuyEnergyTimesDaily != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BuyEnergyTimesDaily);
		}
		if (EnergyFlushTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EnergyFlushTime);
		}
		if (CreateTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CreateTime);
		}
		if (HasGuideChangeName)
		{
			num += 3;
		}
		num += FuncOpenFlags_.CalculateSize(_repeated_FuncOpenFlags_codec);
		num += UnlockedPetIds_.CalculateSize(_repeated_UnlockedPetIds_codec);
		if (PetId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PetId);
		}
		if (RechargeRMBCount != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(RechargeRMBCount);
		}
		num += DailyGotLimitCurrencies_.CalculateSize(_repeated_DailyGotLimitCurrencies_codec);
		if (ArenaBattleInvitationFlag)
		{
			num += 3;
		}
		if (ServerCreateTime != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(ServerCreateTime);
		}
		if (NoviceSpeedInfo_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(NoviceSpeedInfo);
		}
		num += PeakArenaFlag_.CalculateSize(_repeated_PeakArenaFlag_codec);
		num += UnlockedTitleIds_.CalculateSize(_repeated_UnlockedTitleIds_codec);
		num += UnlockedBadgeAndDateTime_.CalculateSize(_map_UnlockedBadgeAndDateTime_codec);
		num += UnlockTrophyRarityAndCount_.CalculateSize(_map_UnlockTrophyRarityAndCount_codec);
		num += EquipBadgeIds_.CalculateSize(_repeated_EquipBadgeIds_codec);
		num += EquipBadgeGainDateTimes_.CalculateSize(_repeated_EquipBadgeGainDateTimes_codec);
		if (EquipTitleId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(EquipTitleId);
		}
		if (RetrievalInfo_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(RetrievalInfo);
		}
		num += TimeoutTitleIds_.CalculateSize(_repeated_TimeoutTitleIds_codec);
		num += CharacterShowSwitchStates_.CalculateSize(_repeated_CharacterShowSwitchStates_codec);
		num += WeeklyGotLimitCurrencies_.CalculateSize(_repeated_WeeklyGotLimitCurrencies_codec);
		if (BanNameChangeEndTime != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(BanNameChangeEndTime);
		}
		num += UnlockedHeadIconIds_.CalculateSize(_repeated_UnlockedHeadIconIds_codec);
		if (HeadBattleShow != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(HeadBattleShow);
		}
		if (VoucherNum != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(VoucherNum);
		}
		if (BoxEnergy != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BoxEnergy);
		}
		if (BoxEnergyFlush)
		{
			num += 3;
		}
		if (BoxEnergyInit)
		{
			num += 3;
		}
		if (LogoutTime != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(LogoutTime);
		}
		if (BackFlowTime != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(BackFlowTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProPlayerBasicInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.UserId.Length != 0)
		{
			UserId = _1.UserId;
		}
		if (_1.PlayerName.Length != 0)
		{
			PlayerName = _1.PlayerName;
		}
		if (_1.Gender != 0)
		{
			Gender = _1.Gender;
		}
		if (_1.PlayerLevel != 0)
		{
			PlayerLevel = _1.PlayerLevel;
		}
		if (_1.Exp != 0)
		{
			Exp = _1.Exp;
		}
		if (_1.HeadIcon != 0L)
		{
			HeadIcon = _1.HeadIcon;
		}
		if (_1.PlayerActionNextFlushTime != 0L)
		{
			PlayerActionNextFlushTime = _1.PlayerActionNextFlushTime;
		}
		GuideCompleteFlags_.Add(_1.GuideCompleteFlags_);
		if (_1.Energy != 0)
		{
			Energy = _1.Energy;
		}
		Currencies_.Add(_1.Currencies_);
		if (_1.ArenaTicket != 0)
		{
			ArenaTicket = _1.ArenaTicket;
		}
		UnlockedHeadFrameIds_.Add(_1.UnlockedHeadFrameIds_);
		if (_1.BuyEnergyTimesDaily != 0)
		{
			BuyEnergyTimesDaily = _1.BuyEnergyTimesDaily;
		}
		if (_1.EnergyFlushTime != 0L)
		{
			EnergyFlushTime = _1.EnergyFlushTime;
		}
		if (_1.CreateTime != 0L)
		{
			CreateTime = _1.CreateTime;
		}
		if (_1.HasGuideChangeName)
		{
			HasGuideChangeName = _1.HasGuideChangeName;
		}
		FuncOpenFlags_.Add(_1.FuncOpenFlags_);
		UnlockedPetIds_.Add(_1.UnlockedPetIds_);
		if (_1.PetId != 0)
		{
			PetId = _1.PetId;
		}
		if (_1.RechargeRMBCount != 0L)
		{
			RechargeRMBCount = _1.RechargeRMBCount;
		}
		DailyGotLimitCurrencies_.Add(_1.DailyGotLimitCurrencies_);
		if (_1.ArenaBattleInvitationFlag)
		{
			ArenaBattleInvitationFlag = _1.ArenaBattleInvitationFlag;
		}
		if (_1.ServerCreateTime != 0L)
		{
			ServerCreateTime = _1.ServerCreateTime;
		}
		if (_1.NoviceSpeedInfo_ != null)
		{
			if (NoviceSpeedInfo_ == null)
			{
				NoviceSpeedInfo_ = new ProNoviceSpeedInfo();
			}
			NoviceSpeedInfo.MergeFrom(_1.NoviceSpeedInfo);
		}
		PeakArenaFlag_.Add(_1.PeakArenaFlag_);
		UnlockedTitleIds_.Add(_1.UnlockedTitleIds_);
		UnlockedBadgeAndDateTime_.Add(_1.UnlockedBadgeAndDateTime_);
		UnlockTrophyRarityAndCount_.Add(_1.UnlockTrophyRarityAndCount_);
		EquipBadgeIds_.Add(_1.EquipBadgeIds_);
		EquipBadgeGainDateTimes_.Add(_1.EquipBadgeGainDateTimes_);
		if (_1.EquipTitleId != 0)
		{
			EquipTitleId = _1.EquipTitleId;
		}
		if (_1.RetrievalInfo_ != null)
		{
			if (RetrievalInfo_ == null)
			{
				RetrievalInfo_ = new ProPlayerLostRewardRetrievalInfo();
			}
			RetrievalInfo.MergeFrom(_1.RetrievalInfo);
		}
		TimeoutTitleIds_.Add(_1.TimeoutTitleIds_);
		CharacterShowSwitchStates_.Add(_1.CharacterShowSwitchStates_);
		WeeklyGotLimitCurrencies_.Add(_1.WeeklyGotLimitCurrencies_);
		if (_1.BanNameChangeEndTime != 0L)
		{
			BanNameChangeEndTime = _1.BanNameChangeEndTime;
		}
		UnlockedHeadIconIds_.Add(_1.UnlockedHeadIconIds_);
		if (_1.HeadBattleShow != 0L)
		{
			HeadBattleShow = _1.HeadBattleShow;
		}
		if (_1.VoucherNum != 0)
		{
			VoucherNum = _1.VoucherNum;
		}
		if (_1.BoxEnergy != 0)
		{
			BoxEnergy = _1.BoxEnergy;
		}
		if (_1.BoxEnergyFlush)
		{
			BoxEnergyFlush = _1.BoxEnergyFlush;
		}
		if (_1.BoxEnergyInit)
		{
			BoxEnergyInit = _1.BoxEnergyInit;
		}
		if (_1.LogoutTime != 0L)
		{
			LogoutTime = _1.LogoutTime;
		}
		if (_1.BackFlowTime != 0L)
		{
			BackFlowTime = _1.BackFlowTime;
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
				UserId = _1.ReadString();
				break;
			case 18u:
				PlayerName = _1.ReadString();
				break;
			case 24u:
				Gender = _1.ReadInt32();
				break;
			case 32u:
				PlayerLevel = _1.ReadInt32();
				break;
			case 40u:
				Exp = _1.ReadInt32();
				break;
			case 48u:
				HeadIcon = _1.ReadInt64();
				break;
			case 56u:
				PlayerActionNextFlushTime = _1.ReadInt64();
				break;
			case 64u:
			case 66u:
				GuideCompleteFlags_.AddEntriesFrom(_1, _repeated_GuideCompleteFlags_codec);
				break;
			case 72u:
				Energy = _1.ReadInt32();
				break;
			case 80u:
			case 82u:
				Currencies_.AddEntriesFrom(_1, _repeated_Currencies_codec);
				break;
			case 88u:
				ArenaTicket = _1.ReadInt32();
				break;
			case 96u:
			case 98u:
				UnlockedHeadFrameIds_.AddEntriesFrom(_1, _repeated_UnlockedHeadFrameIds_codec);
				break;
			case 104u:
				BuyEnergyTimesDaily = _1.ReadInt32();
				break;
			case 112u:
				EnergyFlushTime = _1.ReadInt64();
				break;
			case 120u:
				CreateTime = _1.ReadInt64();
				break;
			case 128u:
				HasGuideChangeName = _1.ReadBool();
				break;
			case 136u:
			case 138u:
				FuncOpenFlags_.AddEntriesFrom(_1, _repeated_FuncOpenFlags_codec);
				break;
			case 144u:
			case 146u:
				UnlockedPetIds_.AddEntriesFrom(_1, _repeated_UnlockedPetIds_codec);
				break;
			case 152u:
				PetId = _1.ReadInt32();
				break;
			case 160u:
				RechargeRMBCount = _1.ReadInt64();
				break;
			case 168u:
			case 170u:
				DailyGotLimitCurrencies_.AddEntriesFrom(_1, _repeated_DailyGotLimitCurrencies_codec);
				break;
			case 176u:
				ArenaBattleInvitationFlag = _1.ReadBool();
				break;
			case 184u:
				ServerCreateTime = _1.ReadInt64();
				break;
			case 194u:
				if (NoviceSpeedInfo_ == null)
				{
					NoviceSpeedInfo_ = new ProNoviceSpeedInfo();
				}
				_1.ReadMessage(NoviceSpeedInfo_);
				break;
			case 200u:
			case 202u:
				PeakArenaFlag_.AddEntriesFrom(_1, _repeated_PeakArenaFlag_codec);
				break;
			case 208u:
			case 210u:
				UnlockedTitleIds_.AddEntriesFrom(_1, _repeated_UnlockedTitleIds_codec);
				break;
			case 218u:
				UnlockedBadgeAndDateTime_.AddEntriesFrom(_1, _map_UnlockedBadgeAndDateTime_codec);
				break;
			case 226u:
				UnlockTrophyRarityAndCount_.AddEntriesFrom(_1, _map_UnlockTrophyRarityAndCount_codec);
				break;
			case 232u:
			case 234u:
				EquipBadgeIds_.AddEntriesFrom(_1, _repeated_EquipBadgeIds_codec);
				break;
			case 240u:
			case 242u:
				EquipBadgeGainDateTimes_.AddEntriesFrom(_1, _repeated_EquipBadgeGainDateTimes_codec);
				break;
			case 248u:
				EquipTitleId = _1.ReadInt32();
				break;
			case 258u:
				if (RetrievalInfo_ == null)
				{
					RetrievalInfo_ = new ProPlayerLostRewardRetrievalInfo();
				}
				_1.ReadMessage(RetrievalInfo_);
				break;
			case 264u:
			case 266u:
				TimeoutTitleIds_.AddEntriesFrom(_1, _repeated_TimeoutTitleIds_codec);
				break;
			case 274u:
				CharacterShowSwitchStates_.AddEntriesFrom(_1, _repeated_CharacterShowSwitchStates_codec);
				break;
			case 280u:
			case 282u:
				WeeklyGotLimitCurrencies_.AddEntriesFrom(_1, _repeated_WeeklyGotLimitCurrencies_codec);
				break;
			case 288u:
				BanNameChangeEndTime = _1.ReadInt64();
				break;
			case 296u:
			case 298u:
				UnlockedHeadIconIds_.AddEntriesFrom(_1, _repeated_UnlockedHeadIconIds_codec);
				break;
			case 304u:
				HeadBattleShow = _1.ReadInt64();
				break;
			case 312u:
				VoucherNum = _1.ReadInt32();
				break;
			case 320u:
				BoxEnergy = _1.ReadInt32();
				break;
			case 328u:
				BoxEnergyFlush = _1.ReadBool();
				break;
			case 336u:
				BoxEnergyInit = _1.ReadBool();
				break;
			case 344u:
				LogoutTime = _1.ReadInt64();
				break;
			case 352u:
				BackFlowTime = _1.ReadInt64();
				break;
			}
		}
	}
}
