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
	public ProGDTribulationEntryInfo(ProGDTribulationEntryInfo p1)
		: this()
	{
		Id_ = p1.Id_;
		LevelInfos_ = p1.LevelInfos_.Clone();
		BossBattleTotleScoreMax_ = p1.BossBattleTotleScoreMax_;
		BossBattleGetCreditStage_ = p1.BossBattleGetCreditStage_;
		SPCharInfos_ = p1.SPCharInfos_.Clone();
		UnlockFaBaoSlotIds_ = p1.UnlockFaBaoSlotIds_.Clone();
		FaBaoPointTotal_ = p1.FaBaoPointTotal_;
		FaBaoPointUsed_ = p1.FaBaoPointUsed_;
		FaBaoPointGiveTimes_ = p1.FaBaoPointGiveTimes_;
		StartTime_ = p1.StartTime_;
		FaBaoPointLastFreshTime_ = p1.FaBaoPointLastFreshTime_;
		FaBaoLevel_ = p1.FaBaoLevel_;
		StrengthLevelInfos_ = p1.StrengthLevelInfos_.Clone();
		ResidentConverted_ = p1.ResidentConverted_;
		LeaderCharId_ = p1.LeaderCharId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGDTribulationEntryInfo Clone()
	{
		return new ProGDTribulationEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProGDTribulationEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGDTribulationEntryInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Id != p1.Id)
		{
			return false;
		}
		if (!LevelInfos_.Equals(p1.LevelInfos_))
		{
			return false;
		}
		if (BossBattleTotleScoreMax != p1.BossBattleTotleScoreMax)
		{
			return false;
		}
		if (BossBattleGetCreditStage != p1.BossBattleGetCreditStage)
		{
			return false;
		}
		if (!SPCharInfos_.Equals(p1.SPCharInfos_))
		{
			return false;
		}
		if (!UnlockFaBaoSlotIds_.Equals(p1.UnlockFaBaoSlotIds_))
		{
			return false;
		}
		if (FaBaoPointTotal != p1.FaBaoPointTotal)
		{
			return false;
		}
		if (FaBaoPointUsed != p1.FaBaoPointUsed)
		{
			return false;
		}
		if (FaBaoPointGiveTimes != p1.FaBaoPointGiveTimes)
		{
			return false;
		}
		if (StartTime != p1.StartTime)
		{
			return false;
		}
		if (FaBaoPointLastFreshTime != p1.FaBaoPointLastFreshTime)
		{
			return false;
		}
		if (FaBaoLevel != p1.FaBaoLevel)
		{
			return false;
		}
		if (!StrengthLevelInfos_.Equals(p1.StrengthLevelInfos_))
		{
			return false;
		}
		if (ResidentConverted != p1.ResidentConverted)
		{
			return false;
		}
		if (LeaderCharId != p1.LeaderCharId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Id != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Id);
		}
		LevelInfos_.WriteTo(p1, _repeated_LevelInfos_codec);
		if (BossBattleTotleScoreMax != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(BossBattleTotleScoreMax);
		}
		if (BossBattleGetCreditStage != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(BossBattleGetCreditStage);
		}
		SPCharInfos_.WriteTo(p1, _repeated_SPCharInfos_codec);
		UnlockFaBaoSlotIds_.WriteTo(p1, _repeated_UnlockFaBaoSlotIds_codec);
		if (FaBaoPointTotal != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(FaBaoPointTotal);
		}
		if (FaBaoPointUsed != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(FaBaoPointUsed);
		}
		if (FaBaoPointGiveTimes != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(FaBaoPointGiveTimes);
		}
		if (StartTime != 0L)
		{
			p1.WriteRawTag(80);
			p1.WriteInt64(StartTime);
		}
		if (FaBaoPointLastFreshTime != 0L)
		{
			p1.WriteRawTag(88);
			p1.WriteInt64(FaBaoPointLastFreshTime);
		}
		if (FaBaoLevel != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(FaBaoLevel);
		}
		StrengthLevelInfos_.WriteTo(p1, _repeated_StrengthLevelInfos_codec);
		if (ResidentConverted)
		{
			p1.WriteRawTag(112);
			p1.WriteBool(ResidentConverted);
		}
		if (LeaderCharId != 0)
		{
			p1.WriteRawTag(120);
			p1.WriteInt32(LeaderCharId);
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
	public void MergeFrom(ProGDTribulationEntryInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Id != 0)
			{
				Id = p1.Id;
			}
			LevelInfos_.Add(p1.LevelInfos_);
			if (p1.BossBattleTotleScoreMax != 0)
			{
				BossBattleTotleScoreMax = p1.BossBattleTotleScoreMax;
			}
			if (p1.BossBattleGetCreditStage != 0)
			{
				BossBattleGetCreditStage = p1.BossBattleGetCreditStage;
			}
			SPCharInfos_.Add(p1.SPCharInfos_);
			UnlockFaBaoSlotIds_.Add(p1.UnlockFaBaoSlotIds_);
			if (p1.FaBaoPointTotal != 0)
			{
				FaBaoPointTotal = p1.FaBaoPointTotal;
			}
			if (p1.FaBaoPointUsed != 0)
			{
				FaBaoPointUsed = p1.FaBaoPointUsed;
			}
			if (p1.FaBaoPointGiveTimes != 0)
			{
				FaBaoPointGiveTimes = p1.FaBaoPointGiveTimes;
			}
			if (p1.StartTime != 0L)
			{
				StartTime = p1.StartTime;
			}
			if (p1.FaBaoPointLastFreshTime != 0L)
			{
				FaBaoPointLastFreshTime = p1.FaBaoPointLastFreshTime;
			}
			if (p1.FaBaoLevel != 0)
			{
				FaBaoLevel = p1.FaBaoLevel;
			}
			StrengthLevelInfos_.Add(p1.StrengthLevelInfos_);
			if (p1.ResidentConverted)
			{
				ResidentConverted = p1.ResidentConverted;
			}
			if (p1.LeaderCharId != 0)
			{
				LeaderCharId = p1.LeaderCharId;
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
			case 8u:
				Id = p1.ReadInt32();
				break;
			case 18u:
				LevelInfos_.AddEntriesFrom(p1, _repeated_LevelInfos_codec);
				break;
			case 24u:
				BossBattleTotleScoreMax = p1.ReadInt32();
				break;
			case 32u:
				BossBattleGetCreditStage = p1.ReadInt32();
				break;
			case 42u:
				SPCharInfos_.AddEntriesFrom(p1, _repeated_SPCharInfos_codec);
				break;
			case 48u:
			case 50u:
				UnlockFaBaoSlotIds_.AddEntriesFrom(p1, _repeated_UnlockFaBaoSlotIds_codec);
				break;
			case 56u:
				FaBaoPointTotal = p1.ReadInt32();
				break;
			case 64u:
				FaBaoPointUsed = p1.ReadInt32();
				break;
			case 72u:
				FaBaoPointGiveTimes = p1.ReadInt32();
				break;
			case 80u:
				StartTime = p1.ReadInt64();
				break;
			case 88u:
				FaBaoPointLastFreshTime = p1.ReadInt64();
				break;
			case 96u:
				FaBaoLevel = p1.ReadInt32();
				break;
			case 106u:
				StrengthLevelInfos_.AddEntriesFrom(p1, _repeated_StrengthLevelInfos_codec);
				break;
			case 112u:
				ResidentConverted = p1.ReadBool();
				break;
			case 120u:
				LeaderCharId = p1.ReadInt32();
				break;
			}
		}
	}
}
