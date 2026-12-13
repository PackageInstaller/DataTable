using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGDTribulationEntryInfo : IMessage<ProGDTribulationEntryInfo>, IMessage, IEquatable<ProGDTribulationEntryInfo>, IDeepCloneable<ProGDTribulationEntryInfo>
{
	private static readonly MessageParser<ProGDTribulationEntryInfo> _parser = new MessageParser<ProGDTribulationEntryInfo>(() => new ProGDTribulationEntryInfo());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int Id_;

	public const int LevelInfosFieldNumber = 2;

	private static readonly FieldCodec<ProGDTribulationLevelInfo> _repeated_LevelInfos_codec = FieldCodec.ForMessage(18u, ProGDTribulationLevelInfo.Parser);

	private readonly RepeatedField<ProGDTribulationLevelInfo> LevelInfos_ = new RepeatedField<ProGDTribulationLevelInfo>();

	public const int BossBattleTotleScoreMaxFieldNumber = 3;

	private int BossBattleTotleScoreMax_;

	public const int BossBattleGetCreditStageFieldNumber = 4;

	private int BossBattleGetCreditStage_;

	public const int SPCharInfosFieldNumber = 5;

	private static readonly FieldCodec<ProGDTribulationSPCharInfo> _repeated_SPCharInfos_codec = FieldCodec.ForMessage(42u, ProGDTribulationSPCharInfo.Parser);

	private readonly RepeatedField<ProGDTribulationSPCharInfo> SPCharInfos_ = new RepeatedField<ProGDTribulationSPCharInfo>();

	public const int UnlockFaBaoSlotIdsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_UnlockFaBaoSlotIds_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> UnlockFaBaoSlotIds_ = new RepeatedField<int>();

	public const int FaBaoPointTotalFieldNumber = 7;

	private int FaBaoPointTotal_;

	public const int FaBaoPointUsedFieldNumber = 8;

	private int FaBaoPointUsed_;

	public const int FaBaoPointGiveTimesFieldNumber = 9;

	private int FaBaoPointGiveTimes_;

	public const int StartTimeFieldNumber = 10;

	private long StartTime_;

	public const int FaBaoPointLastFreshTimeFieldNumber = 11;

	private long FaBaoPointLastFreshTime_;

	public const int FaBaoLevelFieldNumber = 12;

	private int FaBaoLevel_;

	public const int StrengthLevelInfosFieldNumber = 13;

	private static readonly FieldCodec<ProDictionary> _repeated_StrengthLevelInfos_codec = FieldCodec.ForMessage(106u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> StrengthLevelInfos_ = new RepeatedField<ProDictionary>();

	public const int ResidentConvertedFieldNumber = 14;

	private bool ResidentConverted_;

	public const int LeaderCharIdFieldNumber = 15;

	private int LeaderCharId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProGDTribulationEntryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GDTribulationReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProGDTribulationLevelInfo> LevelInfos => LevelInfos_;

	[DebuggerNonUserCode]
	public int BossBattleTotleScoreMax
	{
		get
		{
			return BossBattleTotleScoreMax_;
		}
		set
		{
			BossBattleTotleScoreMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BossBattleGetCreditStage
	{
		get
		{
			return BossBattleGetCreditStage_;
		}
		set
		{
			BossBattleGetCreditStage_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProGDTribulationSPCharInfo> SPCharInfos => SPCharInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<int> UnlockFaBaoSlotIds => UnlockFaBaoSlotIds_;

	[DebuggerNonUserCode]
	public int FaBaoPointTotal
	{
		get
		{
			return FaBaoPointTotal_;
		}
		set
		{
			FaBaoPointTotal_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FaBaoPointUsed
	{
		get
		{
			return FaBaoPointUsed_;
		}
		set
		{
			FaBaoPointUsed_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FaBaoPointGiveTimes
	{
		get
		{
			return FaBaoPointGiveTimes_;
		}
		set
		{
			FaBaoPointGiveTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long StartTime
	{
		get
		{
			return StartTime_;
		}
		set
		{
			StartTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long FaBaoPointLastFreshTime
	{
		get
		{
			return FaBaoPointLastFreshTime_;
		}
		set
		{
			FaBaoPointLastFreshTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FaBaoLevel
	{
		get
		{
			return FaBaoLevel_;
		}
		set
		{
			FaBaoLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProDictionary> StrengthLevelInfos => StrengthLevelInfos_;

	[DebuggerNonUserCode]
	public bool ResidentConverted
	{
		get
		{
			return ResidentConverted_;
		}
		set
		{
			ResidentConverted_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LeaderCharId
	{
		get
		{
			return LeaderCharId_;
		}
		set
		{
			LeaderCharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGDTribulationEntryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGDTribulationEntryInfo(ProGDTribulationEntryInfo _1)
		: this()
	{
		Id_ = _1.Id_;
		LevelInfos_ = _1.LevelInfos_.Clone();
		BossBattleTotleScoreMax_ = _1.BossBattleTotleScoreMax_;
		BossBattleGetCreditStage_ = _1.BossBattleGetCreditStage_;
		SPCharInfos_ = _1.SPCharInfos_.Clone();
		UnlockFaBaoSlotIds_ = _1.UnlockFaBaoSlotIds_.Clone();
		FaBaoPointTotal_ = _1.FaBaoPointTotal_;
		FaBaoPointUsed_ = _1.FaBaoPointUsed_;
		FaBaoPointGiveTimes_ = _1.FaBaoPointGiveTimes_;
		StartTime_ = _1.StartTime_;
		FaBaoPointLastFreshTime_ = _1.FaBaoPointLastFreshTime_;
		FaBaoLevel_ = _1.FaBaoLevel_;
		StrengthLevelInfos_ = _1.StrengthLevelInfos_.Clone();
		ResidentConverted_ = _1.ResidentConverted_;
		LeaderCharId_ = _1.LeaderCharId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGDTribulationEntryInfo Clone()
	{
		return new ProGDTribulationEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGDTribulationEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGDTribulationEntryInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Id != _1.Id)
		{
			return false;
		}
		if (!LevelInfos_.Equals(_1.LevelInfos_))
		{
			return false;
		}
		if (BossBattleTotleScoreMax != _1.BossBattleTotleScoreMax)
		{
			return false;
		}
		if (BossBattleGetCreditStage != _1.BossBattleGetCreditStage)
		{
			return false;
		}
		if (!SPCharInfos_.Equals(_1.SPCharInfos_))
		{
			return false;
		}
		if (!UnlockFaBaoSlotIds_.Equals(_1.UnlockFaBaoSlotIds_))
		{
			return false;
		}
		if (FaBaoPointTotal != _1.FaBaoPointTotal)
		{
			return false;
		}
		if (FaBaoPointUsed != _1.FaBaoPointUsed)
		{
			return false;
		}
		if (FaBaoPointGiveTimes != _1.FaBaoPointGiveTimes)
		{
			return false;
		}
		if (StartTime != _1.StartTime)
		{
			return false;
		}
		if (FaBaoPointLastFreshTime != _1.FaBaoPointLastFreshTime)
		{
			return false;
		}
		if (FaBaoLevel != _1.FaBaoLevel)
		{
			return false;
		}
		if (!StrengthLevelInfos_.Equals(_1.StrengthLevelInfos_))
		{
			return false;
		}
		if (ResidentConverted != _1.ResidentConverted)
		{
			return false;
		}
		if (LeaderCharId != _1.LeaderCharId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		num ^= LevelInfos_.GetHashCode();
		if (BossBattleTotleScoreMax != 0)
		{
			num ^= BossBattleTotleScoreMax.GetHashCode();
		}
		if (BossBattleGetCreditStage != 0)
		{
			num ^= BossBattleGetCreditStage.GetHashCode();
		}
		num ^= SPCharInfos_.GetHashCode();
		num ^= UnlockFaBaoSlotIds_.GetHashCode();
		if (FaBaoPointTotal != 0)
		{
			num ^= FaBaoPointTotal.GetHashCode();
		}
		if (FaBaoPointUsed != 0)
		{
			num ^= FaBaoPointUsed.GetHashCode();
		}
		if (FaBaoPointGiveTimes != 0)
		{
			num ^= FaBaoPointGiveTimes.GetHashCode();
		}
		if (StartTime != 0L)
		{
			num ^= StartTime.GetHashCode();
		}
		if (FaBaoPointLastFreshTime != 0L)
		{
			num ^= FaBaoPointLastFreshTime.GetHashCode();
		}
		if (FaBaoLevel != 0)
		{
			num ^= FaBaoLevel.GetHashCode();
		}
		num ^= StrengthLevelInfos_.GetHashCode();
		if (ResidentConverted)
		{
			num ^= ResidentConverted.GetHashCode();
		}
		if (LeaderCharId != 0)
		{
			num ^= LeaderCharId.GetHashCode();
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
		if (Id != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Id);
		}
		LevelInfos_.WriteTo(_1, _repeated_LevelInfos_codec);
		if (BossBattleTotleScoreMax != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(BossBattleTotleScoreMax);
		}
		if (BossBattleGetCreditStage != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(BossBattleGetCreditStage);
		}
		SPCharInfos_.WriteTo(_1, _repeated_SPCharInfos_codec);
		UnlockFaBaoSlotIds_.WriteTo(_1, _repeated_UnlockFaBaoSlotIds_codec);
		if (FaBaoPointTotal != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(FaBaoPointTotal);
		}
		if (FaBaoPointUsed != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(FaBaoPointUsed);
		}
		if (FaBaoPointGiveTimes != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(FaBaoPointGiveTimes);
		}
		if (StartTime != 0L)
		{
			_1.WriteRawTag(80);
			_1.WriteInt64(StartTime);
		}
		if (FaBaoPointLastFreshTime != 0L)
		{
			_1.WriteRawTag(88);
			_1.WriteInt64(FaBaoPointLastFreshTime);
		}
		if (FaBaoLevel != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(FaBaoLevel);
		}
		StrengthLevelInfos_.WriteTo(_1, _repeated_StrengthLevelInfos_codec);
		if (ResidentConverted)
		{
			_1.WriteRawTag(112);
			_1.WriteBool(ResidentConverted);
		}
		if (LeaderCharId != 0)
		{
			_1.WriteRawTag(120);
			_1.WriteInt32(LeaderCharId);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		num += LevelInfos_.CalculateSize(_repeated_LevelInfos_codec);
		if (BossBattleTotleScoreMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BossBattleTotleScoreMax);
		}
		if (BossBattleGetCreditStage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BossBattleGetCreditStage);
		}
		num += SPCharInfos_.CalculateSize(_repeated_SPCharInfos_codec);
		num += UnlockFaBaoSlotIds_.CalculateSize(_repeated_UnlockFaBaoSlotIds_codec);
		if (FaBaoPointTotal != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FaBaoPointTotal);
		}
		if (FaBaoPointUsed != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FaBaoPointUsed);
		}
		if (FaBaoPointGiveTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FaBaoPointGiveTimes);
		}
		if (StartTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(StartTime);
		}
		if (FaBaoPointLastFreshTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(FaBaoPointLastFreshTime);
		}
		if (FaBaoLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FaBaoLevel);
		}
		num += StrengthLevelInfos_.CalculateSize(_repeated_StrengthLevelInfos_codec);
		if (ResidentConverted)
		{
			num += 2;
		}
		if (LeaderCharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LeaderCharId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGDTribulationEntryInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Id != 0)
			{
				Id = _1.Id;
			}
			LevelInfos_.Add(_1.LevelInfos_);
			if (_1.BossBattleTotleScoreMax != 0)
			{
				BossBattleTotleScoreMax = _1.BossBattleTotleScoreMax;
			}
			if (_1.BossBattleGetCreditStage != 0)
			{
				BossBattleGetCreditStage = _1.BossBattleGetCreditStage;
			}
			SPCharInfos_.Add(_1.SPCharInfos_);
			UnlockFaBaoSlotIds_.Add(_1.UnlockFaBaoSlotIds_);
			if (_1.FaBaoPointTotal != 0)
			{
				FaBaoPointTotal = _1.FaBaoPointTotal;
			}
			if (_1.FaBaoPointUsed != 0)
			{
				FaBaoPointUsed = _1.FaBaoPointUsed;
			}
			if (_1.FaBaoPointGiveTimes != 0)
			{
				FaBaoPointGiveTimes = _1.FaBaoPointGiveTimes;
			}
			if (_1.StartTime != 0L)
			{
				StartTime = _1.StartTime;
			}
			if (_1.FaBaoPointLastFreshTime != 0L)
			{
				FaBaoPointLastFreshTime = _1.FaBaoPointLastFreshTime;
			}
			if (_1.FaBaoLevel != 0)
			{
				FaBaoLevel = _1.FaBaoLevel;
			}
			StrengthLevelInfos_.Add(_1.StrengthLevelInfos_);
			if (_1.ResidentConverted)
			{
				ResidentConverted = _1.ResidentConverted;
			}
			if (_1.LeaderCharId != 0)
			{
				LeaderCharId = _1.LeaderCharId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
				Id = _1.ReadInt32();
				break;
			case 18u:
				LevelInfos_.AddEntriesFrom(_1, _repeated_LevelInfos_codec);
				break;
			case 24u:
				BossBattleTotleScoreMax = _1.ReadInt32();
				break;
			case 32u:
				BossBattleGetCreditStage = _1.ReadInt32();
				break;
			case 42u:
				SPCharInfos_.AddEntriesFrom(_1, _repeated_SPCharInfos_codec);
				break;
			case 48u:
			case 50u:
				UnlockFaBaoSlotIds_.AddEntriesFrom(_1, _repeated_UnlockFaBaoSlotIds_codec);
				break;
			case 56u:
				FaBaoPointTotal = _1.ReadInt32();
				break;
			case 64u:
				FaBaoPointUsed = _1.ReadInt32();
				break;
			case 72u:
				FaBaoPointGiveTimes = _1.ReadInt32();
				break;
			case 80u:
				StartTime = _1.ReadInt64();
				break;
			case 88u:
				FaBaoPointLastFreshTime = _1.ReadInt64();
				break;
			case 96u:
				FaBaoLevel = _1.ReadInt32();
				break;
			case 106u:
				StrengthLevelInfos_.AddEntriesFrom(_1, _repeated_StrengthLevelInfos_codec);
				break;
			case 112u:
				ResidentConverted = _1.ReadBool();
				break;
			case 120u:
				LeaderCharId = _1.ReadInt32();
				break;
			}
		}
	}
}
