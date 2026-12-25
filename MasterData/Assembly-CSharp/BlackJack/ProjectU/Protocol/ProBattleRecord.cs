using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBattleRecord : IMessage<ProBattleRecord>, IMessage, IEquatable<ProBattleRecord>, IDeepCloneable<ProBattleRecord>
{
	private static readonly MessageParser<ProBattleRecord> _parser = new MessageParser<ProBattleRecord>(() => new ProBattleRecord());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private int Version_;

	public const int RandomSeedFieldNumber = 2;

	private int RandomSeed_;

	public const int BattleSceneIdFieldNumber = 3;

	private int BattleSceneId_;

	public const int PlayerTeamBattleFormationsFieldNumber = 4;

	private static readonly FieldCodec<ProPlayerTeamBattleFormationInfo> _repeated_PlayerTeamBattleFormations_codec = FieldCodec.ForMessage(34u, ProPlayerTeamBattleFormationInfo.Parser);

	private readonly RepeatedField<ProPlayerTeamBattleFormationInfo> PlayerTeamBattleFormations_ = new RepeatedField<ProPlayerTeamBattleFormationInfo>();

	public const int FightCmdListFieldNumber = 5;

	private static readonly FieldCodec<ProFightCmd> _repeated_FightCmdList_codec = FieldCodec.ForMessage(42u, ProFightCmd.Parser);

	private readonly RepeatedField<ProFightCmd> FightCmdList_ = new RepeatedField<ProFightCmd>();

	public const int WinTeamTypeFieldNumber = 6;

	private int WinTeamType_;

	public const int StarFieldNumber = 7;

	private int Star_;

	public const int AchievementIdsFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_AchievementIds_codec = FieldCodec.ForInt32(66u);

	private readonly RepeatedField<int> AchievementIds_ = new RepeatedField<int>();

	public const int TreasureBoxIdsFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_TreasureBoxIds_codec = FieldCodec.ForInt32(74u);

	private readonly RepeatedField<int> TreasureBoxIds_ = new RepeatedField<int>();

	public const int KillEnemysFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_KillEnemys_codec = FieldCodec.ForInt32(82u);

	private readonly RepeatedField<int> KillEnemys_ = new RepeatedField<int>();

	public const int IsGiveUpFieldNumber = 11;

	private bool IsGiveUp_;

	public const int BattleStateFieldNumber = 12;

	private int BattleState_;

	public const int SignFieldNumber = 13;

	private int Sign_;

	public const int ControlTypesFieldNumber = 14;

	private static readonly FieldCodec<int> _repeated_ControlTypes_codec = FieldCodec.ForInt32(114u);

	private readonly RepeatedField<int> ControlTypes_ = new RepeatedField<int>();

	public const int AttackBattleAssistFieldNumber = 15;

	private static readonly FieldCodec<int> _repeated_AttackBattleAssist_codec = FieldCodec.ForInt32(122u);

	private readonly RepeatedField<int> AttackBattleAssist_ = new RepeatedField<int>();

	public const int DefendBattleAssistFieldNumber = 16;

	private static readonly FieldCodec<int> _repeated_DefendBattleAssist_codec = FieldCodec.ForInt32(130u);

	private readonly RepeatedField<int> DefendBattleAssist_ = new RepeatedField<int>();

	public const int BattleCampOfGiveUpFieldNumber = 17;

	private int BattleCampOfGiveUp_;

	public const int AttckCampParticularBufInfosFieldNumber = 18;

	private static readonly FieldCodec<ProParticularBufInfo> _repeated_AttckCampParticularBufInfos_codec = FieldCodec.ForMessage(146u, ProParticularBufInfo.Parser);

	private readonly RepeatedField<ProParticularBufInfo> AttckCampParticularBufInfos_ = new RepeatedField<ProParticularBufInfo>();

	public const int DefendCampParticularBufInfosFieldNumber = 19;

	private static readonly FieldCodec<ProParticularBufInfo> _repeated_DefendCampParticularBufInfos_codec = FieldCodec.ForMessage(154u, ProParticularBufInfo.Parser);

	private readonly RepeatedField<ProParticularBufInfo> DefendCampParticularBufInfos_ = new RepeatedField<ProParticularBufInfo>();

	public const int ReportInfoFieldNumber = 20;

	private ProArenaBattleReportInfo ReportInfo_;

	public const int PlayerEnvInfosFieldNumber = 21;

	private static readonly FieldCodec<ProPlayerEnvironmentInfo> _repeated_PlayerEnvInfos_codec = FieldCodec.ForMessage(170u, ProPlayerEnvironmentInfo.Parser);

	private readonly RepeatedField<ProPlayerEnvironmentInfo> PlayerEnvInfos_ = new RepeatedField<ProPlayerEnvironmentInfo>();

	public const int EventTriggerIdsFieldNumber = 22;

	private static readonly FieldCodec<int> _repeated_EventTriggerIds_codec = FieldCodec.ForInt32(178u);

	private readonly RepeatedField<int> EventTriggerIds_ = new RepeatedField<int>();

	public const int CtxPrarmsFieldNumber = 23;

	private static readonly FieldCodec<int> _repeated_CtxPrarms_codec = FieldCodec.ForInt32(186u);

	private readonly RepeatedField<int> CtxPrarms_ = new RepeatedField<int>();

	public const int IsAllAliveFieldNumber = 24;

	private bool IsAllAlive_;

	public const int ExtraInfoTypeFieldNumber = 25;

	private int ExtraInfoType_;

	public const int ExtraInfoFieldNumber = 26;

	private ByteString ExtraInfo_ = ByteString.Empty;

	public const int ActorId2HpRemainPercentFieldNumber = 27;

	private static readonly FieldCodec<ProDictionary> _repeated_ActorId2HpRemainPercent_codec = FieldCodec.ForMessage(218u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> ActorId2HpRemainPercent_ = new RepeatedField<ProDictionary>();

	public const int CharId2HpRemainPercentFieldNumber = 28;

	private static readonly FieldCodec<ProDictionary> _repeated_CharId2HpRemainPercent_codec = FieldCodec.ForMessage(226u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> CharId2HpRemainPercent_ = new RepeatedField<ProDictionary>();

	public const int PlayerControlNPCByGMFieldNumber = 29;

	private bool PlayerControlNPCByGM_;

	public const int ActorId2HpRemainValueFieldNumber = 30;

	private static readonly FieldCodec<ProDictionary> _repeated_ActorId2HpRemainValue_codec = FieldCodec.ForMessage(242u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> ActorId2HpRemainValue_ = new RepeatedField<ProDictionary>();

	public const int CharId2HpRemainValueFieldNumber = 31;

	private static readonly FieldCodec<ProDictionary> _repeated_CharId2HpRemainValue_codec = FieldCodec.ForMessage(250u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> CharId2HpRemainValue_ = new RepeatedField<ProDictionary>();

	public const int BattleTypeFieldNumber = 32;

	private int BattleType_;

	public const int BattleTurnCountFieldNumber = 33;

	private int BattleTurnCount_;

	[DebuggerNonUserCode]
	public static MessageParser<ProBattleRecord> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(46);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Version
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
	public int RandomSeed
	{
		get
		{
			return RandomSeed_;
		}
		set
		{
			RandomSeed_ = value;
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
	public RepeatedField<ProPlayerTeamBattleFormationInfo> PlayerTeamBattleFormations => PlayerTeamBattleFormations_;

	[DebuggerNonUserCode]
	public RepeatedField<ProFightCmd> FightCmdList => FightCmdList_;

	[DebuggerNonUserCode]
	public int WinTeamType
	{
		get
		{
			return WinTeamType_;
		}
		set
		{
			WinTeamType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Star
	{
		get
		{
			return Star_;
		}
		set
		{
			Star_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> AchievementIds => AchievementIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> TreasureBoxIds => TreasureBoxIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> KillEnemys => KillEnemys_;

	[DebuggerNonUserCode]
	public bool IsGiveUp
	{
		get
		{
			return IsGiveUp_;
		}
		set
		{
			IsGiveUp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleState
	{
		get
		{
			return BattleState_;
		}
		set
		{
			BattleState_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Sign
	{
		get
		{
			return Sign_;
		}
		set
		{
			Sign_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ControlTypes => ControlTypes_;

	[DebuggerNonUserCode]
	public RepeatedField<int> AttackBattleAssist => AttackBattleAssist_;

	[DebuggerNonUserCode]
	public RepeatedField<int> DefendBattleAssist => DefendBattleAssist_;

	[DebuggerNonUserCode]
	public int BattleCampOfGiveUp
	{
		get
		{
			return BattleCampOfGiveUp_;
		}
		set
		{
			BattleCampOfGiveUp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProParticularBufInfo> AttckCampParticularBufInfos => AttckCampParticularBufInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<ProParticularBufInfo> DefendCampParticularBufInfos => DefendCampParticularBufInfos_;

	[DebuggerNonUserCode]
	public ProArenaBattleReportInfo ReportInfo
	{
		get
		{
			return ReportInfo_;
		}
		set
		{
			ReportInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProPlayerEnvironmentInfo> PlayerEnvInfos => PlayerEnvInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<int> EventTriggerIds => EventTriggerIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> CtxPrarms => CtxPrarms_;

	[DebuggerNonUserCode]
	public bool IsAllAlive
	{
		get
		{
			return IsAllAlive_;
		}
		set
		{
			IsAllAlive_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ExtraInfoType
	{
		get
		{
			return ExtraInfoType_;
		}
		set
		{
			ExtraInfoType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ByteString ExtraInfo
	{
		get
		{
			return ExtraInfo_;
		}
		set
		{
			ExtraInfo_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProDictionary> ActorId2HpRemainPercent => ActorId2HpRemainPercent_;

	[DebuggerNonUserCode]
	public RepeatedField<ProDictionary> CharId2HpRemainPercent => CharId2HpRemainPercent_;

	[DebuggerNonUserCode]
	public bool PlayerControlNPCByGM
	{
		get
		{
			return PlayerControlNPCByGM_;
		}
		set
		{
			PlayerControlNPCByGM_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProDictionary> ActorId2HpRemainValue => ActorId2HpRemainValue_;

	[DebuggerNonUserCode]
	public RepeatedField<ProDictionary> CharId2HpRemainValue => CharId2HpRemainValue_;

	[DebuggerNonUserCode]
	public int BattleType
	{
		get
		{
			return BattleType_;
		}
		set
		{
			BattleType_ = value;
		}
	}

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
	public ProBattleRecord()
	{
	}

	[DebuggerNonUserCode]
	public ProBattleRecord(ProBattleRecord p1)
		: this()
	{
		Version_ = p1.Version_;
		RandomSeed_ = p1.RandomSeed_;
		BattleSceneId_ = p1.BattleSceneId_;
		PlayerTeamBattleFormations_ = p1.PlayerTeamBattleFormations_.Clone();
		FightCmdList_ = p1.FightCmdList_.Clone();
		WinTeamType_ = p1.WinTeamType_;
		Star_ = p1.Star_;
		AchievementIds_ = p1.AchievementIds_.Clone();
		TreasureBoxIds_ = p1.TreasureBoxIds_.Clone();
		KillEnemys_ = p1.KillEnemys_.Clone();
		IsGiveUp_ = p1.IsGiveUp_;
		BattleState_ = p1.BattleState_;
		Sign_ = p1.Sign_;
		ControlTypes_ = p1.ControlTypes_.Clone();
		AttackBattleAssist_ = p1.AttackBattleAssist_.Clone();
		DefendBattleAssist_ = p1.DefendBattleAssist_.Clone();
		BattleCampOfGiveUp_ = p1.BattleCampOfGiveUp_;
		AttckCampParticularBufInfos_ = p1.AttckCampParticularBufInfos_.Clone();
		DefendCampParticularBufInfos_ = p1.DefendCampParticularBufInfos_.Clone();
		ReportInfo_ = ((p1.ReportInfo_ != null) ? p1.ReportInfo_.Clone() : null);
		PlayerEnvInfos_ = p1.PlayerEnvInfos_.Clone();
		EventTriggerIds_ = p1.EventTriggerIds_.Clone();
		CtxPrarms_ = p1.CtxPrarms_.Clone();
		IsAllAlive_ = p1.IsAllAlive_;
		ExtraInfoType_ = p1.ExtraInfoType_;
		ExtraInfo_ = p1.ExtraInfo_;
		ActorId2HpRemainPercent_ = p1.ActorId2HpRemainPercent_.Clone();
		CharId2HpRemainPercent_ = p1.CharId2HpRemainPercent_.Clone();
		PlayerControlNPCByGM_ = p1.PlayerControlNPCByGM_;
		ActorId2HpRemainValue_ = p1.ActorId2HpRemainValue_.Clone();
		CharId2HpRemainValue_ = p1.CharId2HpRemainValue_.Clone();
		BattleType_ = p1.BattleType_;
		BattleTurnCount_ = p1.BattleTurnCount_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBattleRecord Clone()
	{
		return new ProBattleRecord(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProBattleRecord);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBattleRecord p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Version != p1.Version)
		{
			return false;
		}
		if (RandomSeed != p1.RandomSeed)
		{
			return false;
		}
		if (BattleSceneId != p1.BattleSceneId)
		{
			return false;
		}
		if (!PlayerTeamBattleFormations_.Equals(p1.PlayerTeamBattleFormations_))
		{
			return false;
		}
		if (!FightCmdList_.Equals(p1.FightCmdList_))
		{
			return false;
		}
		if (WinTeamType != p1.WinTeamType)
		{
			return false;
		}
		if (Star != p1.Star)
		{
			return false;
		}
		if (!AchievementIds_.Equals(p1.AchievementIds_))
		{
			return false;
		}
		if (!TreasureBoxIds_.Equals(p1.TreasureBoxIds_))
		{
			return false;
		}
		if (!KillEnemys_.Equals(p1.KillEnemys_))
		{
			return false;
		}
		if (IsGiveUp != p1.IsGiveUp)
		{
			return false;
		}
		if (BattleState != p1.BattleState)
		{
			return false;
		}
		if (Sign != p1.Sign)
		{
			return false;
		}
		if (!ControlTypes_.Equals(p1.ControlTypes_))
		{
			return false;
		}
		if (!AttackBattleAssist_.Equals(p1.AttackBattleAssist_))
		{
			return false;
		}
		if (!DefendBattleAssist_.Equals(p1.DefendBattleAssist_))
		{
			return false;
		}
		if (BattleCampOfGiveUp != p1.BattleCampOfGiveUp)
		{
			return false;
		}
		if (!AttckCampParticularBufInfos_.Equals(p1.AttckCampParticularBufInfos_))
		{
			return false;
		}
		if (!DefendCampParticularBufInfos_.Equals(p1.DefendCampParticularBufInfos_))
		{
			return false;
		}
		if (!object.Equals(ReportInfo, p1.ReportInfo))
		{
			return false;
		}
		if (!PlayerEnvInfos_.Equals(p1.PlayerEnvInfos_))
		{
			return false;
		}
		if (!EventTriggerIds_.Equals(p1.EventTriggerIds_))
		{
			return false;
		}
		if (!CtxPrarms_.Equals(p1.CtxPrarms_))
		{
			return false;
		}
		if (IsAllAlive != p1.IsAllAlive)
		{
			return false;
		}
		if (ExtraInfoType != p1.ExtraInfoType)
		{
			return false;
		}
		if (ExtraInfo != p1.ExtraInfo)
		{
			return false;
		}
		if (!ActorId2HpRemainPercent_.Equals(p1.ActorId2HpRemainPercent_))
		{
			return false;
		}
		if (!CharId2HpRemainPercent_.Equals(p1.CharId2HpRemainPercent_))
		{
			return false;
		}
		if (PlayerControlNPCByGM != p1.PlayerControlNPCByGM)
		{
			return false;
		}
		if (!ActorId2HpRemainValue_.Equals(p1.ActorId2HpRemainValue_))
		{
			return false;
		}
		if (!CharId2HpRemainValue_.Equals(p1.CharId2HpRemainValue_))
		{
			return false;
		}
		if (BattleType != p1.BattleType)
		{
			return false;
		}
		if (BattleTurnCount != p1.BattleTurnCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
		}
		if (RandomSeed != 0)
		{
			num ^= RandomSeed.GetHashCode();
		}
		if (BattleSceneId != 0)
		{
			num ^= BattleSceneId.GetHashCode();
		}
		num ^= PlayerTeamBattleFormations_.GetHashCode();
		num ^= FightCmdList_.GetHashCode();
		if (WinTeamType != 0)
		{
			num ^= WinTeamType.GetHashCode();
		}
		if (Star != 0)
		{
			num ^= Star.GetHashCode();
		}
		num ^= AchievementIds_.GetHashCode();
		num ^= TreasureBoxIds_.GetHashCode();
		num ^= KillEnemys_.GetHashCode();
		if (IsGiveUp)
		{
			num ^= IsGiveUp.GetHashCode();
		}
		if (BattleState != 0)
		{
			num ^= BattleState.GetHashCode();
		}
		if (Sign != 0)
		{
			num ^= Sign.GetHashCode();
		}
		num ^= ControlTypes_.GetHashCode();
		num ^= AttackBattleAssist_.GetHashCode();
		num ^= DefendBattleAssist_.GetHashCode();
		if (BattleCampOfGiveUp != 0)
		{
			num ^= BattleCampOfGiveUp.GetHashCode();
		}
		num ^= AttckCampParticularBufInfos_.GetHashCode();
		num ^= DefendCampParticularBufInfos_.GetHashCode();
		if (ReportInfo_ != null)
		{
			num ^= ReportInfo.GetHashCode();
		}
		num ^= PlayerEnvInfos_.GetHashCode();
		num ^= EventTriggerIds_.GetHashCode();
		num ^= CtxPrarms_.GetHashCode();
		if (IsAllAlive)
		{
			num ^= IsAllAlive.GetHashCode();
		}
		if (ExtraInfoType != 0)
		{
			num ^= ExtraInfoType.GetHashCode();
		}
		if (ExtraInfo.Length != 0)
		{
			num ^= ExtraInfo.GetHashCode();
		}
		num ^= ActorId2HpRemainPercent_.GetHashCode();
		num ^= CharId2HpRemainPercent_.GetHashCode();
		if (PlayerControlNPCByGM)
		{
			num ^= PlayerControlNPCByGM.GetHashCode();
		}
		num ^= ActorId2HpRemainValue_.GetHashCode();
		num ^= CharId2HpRemainValue_.GetHashCode();
		if (BattleType != 0)
		{
			num ^= BattleType.GetHashCode();
		}
		if (BattleTurnCount != 0)
		{
			num ^= BattleTurnCount.GetHashCode();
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
		if (Version != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Version);
		}
		if (RandomSeed != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(RandomSeed);
		}
		if (BattleSceneId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(BattleSceneId);
		}
		PlayerTeamBattleFormations_.WriteTo(p1, _repeated_PlayerTeamBattleFormations_codec);
		FightCmdList_.WriteTo(p1, _repeated_FightCmdList_codec);
		if (WinTeamType != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(WinTeamType);
		}
		if (Star != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(Star);
		}
		AchievementIds_.WriteTo(p1, _repeated_AchievementIds_codec);
		TreasureBoxIds_.WriteTo(p1, _repeated_TreasureBoxIds_codec);
		KillEnemys_.WriteTo(p1, _repeated_KillEnemys_codec);
		if (IsGiveUp)
		{
			p1.WriteRawTag(88);
			p1.WriteBool(IsGiveUp);
		}
		if (BattleState != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(BattleState);
		}
		if (Sign != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(Sign);
		}
		ControlTypes_.WriteTo(p1, _repeated_ControlTypes_codec);
		AttackBattleAssist_.WriteTo(p1, _repeated_AttackBattleAssist_codec);
		DefendBattleAssist_.WriteTo(p1, _repeated_DefendBattleAssist_codec);
		if (BattleCampOfGiveUp != 0)
		{
			p1.WriteRawTag(136, 1);
			p1.WriteInt32(BattleCampOfGiveUp);
		}
		AttckCampParticularBufInfos_.WriteTo(p1, _repeated_AttckCampParticularBufInfos_codec);
		DefendCampParticularBufInfos_.WriteTo(p1, _repeated_DefendCampParticularBufInfos_codec);
		if (ReportInfo_ != null)
		{
			p1.WriteRawTag(162, 1);
			p1.WriteMessage(ReportInfo);
		}
		PlayerEnvInfos_.WriteTo(p1, _repeated_PlayerEnvInfos_codec);
		EventTriggerIds_.WriteTo(p1, _repeated_EventTriggerIds_codec);
		CtxPrarms_.WriteTo(p1, _repeated_CtxPrarms_codec);
		if (IsAllAlive)
		{
			p1.WriteRawTag(192, 1);
			p1.WriteBool(IsAllAlive);
		}
		if (ExtraInfoType != 0)
		{
			p1.WriteRawTag(200, 1);
			p1.WriteInt32(ExtraInfoType);
		}
		if (ExtraInfo.Length != 0)
		{
			p1.WriteRawTag(210, 1);
			p1.WriteBytes(ExtraInfo);
		}
		ActorId2HpRemainPercent_.WriteTo(p1, _repeated_ActorId2HpRemainPercent_codec);
		CharId2HpRemainPercent_.WriteTo(p1, _repeated_CharId2HpRemainPercent_codec);
		if (PlayerControlNPCByGM)
		{
			p1.WriteRawTag(232, 1);
			p1.WriteBool(PlayerControlNPCByGM);
		}
		ActorId2HpRemainValue_.WriteTo(p1, _repeated_ActorId2HpRemainValue_codec);
		CharId2HpRemainValue_.WriteTo(p1, _repeated_CharId2HpRemainValue_codec);
		if (BattleType != 0)
		{
			p1.WriteRawTag(128, 2);
			p1.WriteInt32(BattleType);
		}
		if (BattleTurnCount != 0)
		{
			p1.WriteRawTag(136, 2);
			p1.WriteInt32(BattleTurnCount);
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
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Version);
		}
		if (RandomSeed != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RandomSeed);
		}
		if (BattleSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneId);
		}
		num += PlayerTeamBattleFormations_.CalculateSize(_repeated_PlayerTeamBattleFormations_codec);
		num += FightCmdList_.CalculateSize(_repeated_FightCmdList_codec);
		if (WinTeamType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WinTeamType);
		}
		if (Star != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Star);
		}
		num += AchievementIds_.CalculateSize(_repeated_AchievementIds_codec);
		num += TreasureBoxIds_.CalculateSize(_repeated_TreasureBoxIds_codec);
		num += KillEnemys_.CalculateSize(_repeated_KillEnemys_codec);
		if (IsGiveUp)
		{
			num += 2;
		}
		if (BattleState != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleState);
		}
		if (Sign != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Sign);
		}
		num += ControlTypes_.CalculateSize(_repeated_ControlTypes_codec);
		num += AttackBattleAssist_.CalculateSize(_repeated_AttackBattleAssist_codec);
		num += DefendBattleAssist_.CalculateSize(_repeated_DefendBattleAssist_codec);
		if (BattleCampOfGiveUp != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BattleCampOfGiveUp);
		}
		num += AttckCampParticularBufInfos_.CalculateSize(_repeated_AttckCampParticularBufInfos_codec);
		num += DefendCampParticularBufInfos_.CalculateSize(_repeated_DefendCampParticularBufInfos_codec);
		if (ReportInfo_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(ReportInfo);
		}
		num += PlayerEnvInfos_.CalculateSize(_repeated_PlayerEnvInfos_codec);
		num += EventTriggerIds_.CalculateSize(_repeated_EventTriggerIds_codec);
		num += CtxPrarms_.CalculateSize(_repeated_CtxPrarms_codec);
		if (IsAllAlive)
		{
			num += 3;
		}
		if (ExtraInfoType != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ExtraInfoType);
		}
		if (ExtraInfo.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeBytesSize(ExtraInfo);
		}
		num += ActorId2HpRemainPercent_.CalculateSize(_repeated_ActorId2HpRemainPercent_codec);
		num += CharId2HpRemainPercent_.CalculateSize(_repeated_CharId2HpRemainPercent_codec);
		if (PlayerControlNPCByGM)
		{
			num += 3;
		}
		num += ActorId2HpRemainValue_.CalculateSize(_repeated_ActorId2HpRemainValue_codec);
		num += CharId2HpRemainValue_.CalculateSize(_repeated_CharId2HpRemainValue_codec);
		if (BattleType != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BattleType);
		}
		if (BattleTurnCount != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BattleTurnCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBattleRecord p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Version != 0)
		{
			Version = p1.Version;
		}
		if (p1.RandomSeed != 0)
		{
			RandomSeed = p1.RandomSeed;
		}
		if (p1.BattleSceneId != 0)
		{
			BattleSceneId = p1.BattleSceneId;
		}
		PlayerTeamBattleFormations_.Add(p1.PlayerTeamBattleFormations_);
		FightCmdList_.Add(p1.FightCmdList_);
		if (p1.WinTeamType != 0)
		{
			WinTeamType = p1.WinTeamType;
		}
		if (p1.Star != 0)
		{
			Star = p1.Star;
		}
		AchievementIds_.Add(p1.AchievementIds_);
		TreasureBoxIds_.Add(p1.TreasureBoxIds_);
		KillEnemys_.Add(p1.KillEnemys_);
		if (p1.IsGiveUp)
		{
			IsGiveUp = p1.IsGiveUp;
		}
		if (p1.BattleState != 0)
		{
			BattleState = p1.BattleState;
		}
		if (p1.Sign != 0)
		{
			Sign = p1.Sign;
		}
		ControlTypes_.Add(p1.ControlTypes_);
		AttackBattleAssist_.Add(p1.AttackBattleAssist_);
		DefendBattleAssist_.Add(p1.DefendBattleAssist_);
		if (p1.BattleCampOfGiveUp != 0)
		{
			BattleCampOfGiveUp = p1.BattleCampOfGiveUp;
		}
		AttckCampParticularBufInfos_.Add(p1.AttckCampParticularBufInfos_);
		DefendCampParticularBufInfos_.Add(p1.DefendCampParticularBufInfos_);
		if (p1.ReportInfo_ != null)
		{
			if (ReportInfo_ == null)
			{
				ReportInfo_ = new ProArenaBattleReportInfo();
			}
			ReportInfo.MergeFrom(p1.ReportInfo);
		}
		PlayerEnvInfos_.Add(p1.PlayerEnvInfos_);
		EventTriggerIds_.Add(p1.EventTriggerIds_);
		CtxPrarms_.Add(p1.CtxPrarms_);
		if (p1.IsAllAlive)
		{
			IsAllAlive = p1.IsAllAlive;
		}
		if (p1.ExtraInfoType != 0)
		{
			ExtraInfoType = p1.ExtraInfoType;
		}
		if (p1.ExtraInfo.Length != 0)
		{
			ExtraInfo = p1.ExtraInfo;
		}
		ActorId2HpRemainPercent_.Add(p1.ActorId2HpRemainPercent_);
		CharId2HpRemainPercent_.Add(p1.CharId2HpRemainPercent_);
		if (p1.PlayerControlNPCByGM)
		{
			PlayerControlNPCByGM = p1.PlayerControlNPCByGM;
		}
		ActorId2HpRemainValue_.Add(p1.ActorId2HpRemainValue_);
		CharId2HpRemainValue_.Add(p1.CharId2HpRemainValue_);
		if (p1.BattleType != 0)
		{
			BattleType = p1.BattleType;
		}
		if (p1.BattleTurnCount != 0)
		{
			BattleTurnCount = p1.BattleTurnCount;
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
				Version = p1.ReadInt32();
				break;
			case 16u:
				RandomSeed = p1.ReadInt32();
				break;
			case 24u:
				BattleSceneId = p1.ReadInt32();
				break;
			case 34u:
				PlayerTeamBattleFormations_.AddEntriesFrom(p1, _repeated_PlayerTeamBattleFormations_codec);
				break;
			case 42u:
				FightCmdList_.AddEntriesFrom(p1, _repeated_FightCmdList_codec);
				break;
			case 48u:
				WinTeamType = p1.ReadInt32();
				break;
			case 56u:
				Star = p1.ReadInt32();
				break;
			case 64u:
			case 66u:
				AchievementIds_.AddEntriesFrom(p1, _repeated_AchievementIds_codec);
				break;
			case 72u:
			case 74u:
				TreasureBoxIds_.AddEntriesFrom(p1, _repeated_TreasureBoxIds_codec);
				break;
			case 80u:
			case 82u:
				KillEnemys_.AddEntriesFrom(p1, _repeated_KillEnemys_codec);
				break;
			case 88u:
				IsGiveUp = p1.ReadBool();
				break;
			case 96u:
				BattleState = p1.ReadInt32();
				break;
			case 104u:
				Sign = p1.ReadInt32();
				break;
			case 112u:
			case 114u:
				ControlTypes_.AddEntriesFrom(p1, _repeated_ControlTypes_codec);
				break;
			case 120u:
			case 122u:
				AttackBattleAssist_.AddEntriesFrom(p1, _repeated_AttackBattleAssist_codec);
				break;
			case 128u:
			case 130u:
				DefendBattleAssist_.AddEntriesFrom(p1, _repeated_DefendBattleAssist_codec);
				break;
			case 136u:
				BattleCampOfGiveUp = p1.ReadInt32();
				break;
			case 146u:
				AttckCampParticularBufInfos_.AddEntriesFrom(p1, _repeated_AttckCampParticularBufInfos_codec);
				break;
			case 154u:
				DefendCampParticularBufInfos_.AddEntriesFrom(p1, _repeated_DefendCampParticularBufInfos_codec);
				break;
			case 162u:
				if (ReportInfo_ == null)
				{
					ReportInfo_ = new ProArenaBattleReportInfo();
				}
				p1.ReadMessage(ReportInfo_);
				break;
			case 170u:
				PlayerEnvInfos_.AddEntriesFrom(p1, _repeated_PlayerEnvInfos_codec);
				break;
			case 176u:
			case 178u:
				EventTriggerIds_.AddEntriesFrom(p1, _repeated_EventTriggerIds_codec);
				break;
			case 184u:
			case 186u:
				CtxPrarms_.AddEntriesFrom(p1, _repeated_CtxPrarms_codec);
				break;
			case 192u:
				IsAllAlive = p1.ReadBool();
				break;
			case 200u:
				ExtraInfoType = p1.ReadInt32();
				break;
			case 210u:
				ExtraInfo = p1.ReadBytes();
				break;
			case 218u:
				ActorId2HpRemainPercent_.AddEntriesFrom(p1, _repeated_ActorId2HpRemainPercent_codec);
				break;
			case 226u:
				CharId2HpRemainPercent_.AddEntriesFrom(p1, _repeated_CharId2HpRemainPercent_codec);
				break;
			case 232u:
				PlayerControlNPCByGM = p1.ReadBool();
				break;
			case 242u:
				ActorId2HpRemainValue_.AddEntriesFrom(p1, _repeated_ActorId2HpRemainValue_codec);
				break;
			case 250u:
				CharId2HpRemainValue_.AddEntriesFrom(p1, _repeated_CharId2HpRemainValue_codec);
				break;
			case 256u:
				BattleType = p1.ReadInt32();
				break;
			case 264u:
				BattleTurnCount = p1.ReadInt32();
				break;
			}
		}
	}
}
