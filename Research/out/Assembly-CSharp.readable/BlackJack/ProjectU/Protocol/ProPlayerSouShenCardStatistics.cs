using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPlayerSouShenCardStatistics : IMessage<ProPlayerSouShenCardStatistics>, IMessage, IEquatable<ProPlayerSouShenCardStatistics>, IDeepCloneable<ProPlayerSouShenCardStatistics>
{
	private static readonly MessageParser<ProPlayerSouShenCardStatistics> _parser = new MessageParser<ProPlayerSouShenCardStatistics>(() => new ProPlayerSouShenCardStatistics());

	private UnknownFieldSet _unknownFields;

	public const int UserIdFieldNumber = 1;

	private string UserId_ = "";

	public const int RemainLibCardCountFieldNumber = 2;

	private int RemainLibCardCount_;

	public const int CardStatsFieldNumber = 3;

	private static readonly FieldCodec<ProSouShenCardStat> _repeated_CardStats_codec = FieldCodec.ForMessage(26u, ProSouShenCardStat.Parser);

	private readonly RepeatedField<ProSouShenCardStat> CardStats_ = new RepeatedField<ProSouShenCardStat>();

	public const int MonsterRefinerCharIdFieldNumber = 4;

	private int MonsterRefinerCharId_;

	public const int MonsterRefinerHpPercentFieldNumber = 5;

	private int MonsterRefinerHpPercent_;

	public const int SkillId2DamageFieldNumber = 6;

	private static readonly MapField<int, int>.Codec _map_SkillId2Damage_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 50u);

	private readonly MapField<int, int> SkillId2Damage_ = new MapField<int, int>();

	public const int MaxSummonedExistCountFieldNumber = 7;

	private int MaxSummonedExistCount_;

	public const int TeamAccBuffLayerFieldNumber = 8;

	private static readonly MapField<int, int>.Codec _map_TeamAccBuffLayer_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 66u);

	private readonly MapField<int, int> TeamAccBuffLayer_ = new MapField<int, int>();

	public const int PlaceFacilityCountFieldNumber = 9;

	private int PlaceFacilityCount_;

	public const int MonsterRefinerKillSourceInfoFieldNumber = 10;

	private ProDamageSourceInfo MonsterRefinerKillSourceInfo_;

	public const int TotalAbsoluteDamageFieldNumber = 11;

	private ulong TotalAbsoluteDamage_;

	public const int TotalHealFieldNumber = 12;

	private ulong TotalHeal_;

	public const int GuardAttackTriggerTimesOneTurnFieldNumber = 13;

	private int GuardAttackTriggerTimesOneTurn_;

	public const int CoDefendTriggerTimesFieldNumber = 14;

	private int CoDefendTriggerTimes_;

	public const int MonsterRefinerSpellUseCountFieldNumber = 15;

	private int MonsterRefinerSpellUseCount_;

	public const int MonsterRefinerIdFieldNumber = 16;

	private int MonsterRefinerId_;

	public const int MillingCardCountFieldNumber = 17;

	private int MillingCardCount_;

	[DebuggerNonUserCode]
	public static MessageParser<ProPlayerSouShenCardStatistics> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(196);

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
	public int RemainLibCardCount
	{
		get
		{
			return RemainLibCardCount_;
		}
		set
		{
			RemainLibCardCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProSouShenCardStat> CardStats => CardStats_;

	[DebuggerNonUserCode]
	public int MonsterRefinerCharId
	{
		get
		{
			return MonsterRefinerCharId_;
		}
		set
		{
			MonsterRefinerCharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MonsterRefinerHpPercent
	{
		get
		{
			return MonsterRefinerHpPercent_;
		}
		set
		{
			MonsterRefinerHpPercent_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, int> SkillId2Damage => SkillId2Damage_;

	[DebuggerNonUserCode]
	public int MaxSummonedExistCount
	{
		get
		{
			return MaxSummonedExistCount_;
		}
		set
		{
			MaxSummonedExistCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, int> TeamAccBuffLayer => TeamAccBuffLayer_;

	[DebuggerNonUserCode]
	public int PlaceFacilityCount
	{
		get
		{
			return PlaceFacilityCount_;
		}
		set
		{
			PlaceFacilityCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProDamageSourceInfo MonsterRefinerKillSourceInfo
	{
		get
		{
			return MonsterRefinerKillSourceInfo_;
		}
		set
		{
			MonsterRefinerKillSourceInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ulong TotalAbsoluteDamage
	{
		get
		{
			return TotalAbsoluteDamage_;
		}
		set
		{
			TotalAbsoluteDamage_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ulong TotalHeal
	{
		get
		{
			return TotalHeal_;
		}
		set
		{
			TotalHeal_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GuardAttackTriggerTimesOneTurn
	{
		get
		{
			return GuardAttackTriggerTimesOneTurn_;
		}
		set
		{
			GuardAttackTriggerTimesOneTurn_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CoDefendTriggerTimes
	{
		get
		{
			return CoDefendTriggerTimes_;
		}
		set
		{
			CoDefendTriggerTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MonsterRefinerSpellUseCount
	{
		get
		{
			return MonsterRefinerSpellUseCount_;
		}
		set
		{
			MonsterRefinerSpellUseCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MonsterRefinerId
	{
		get
		{
			return MonsterRefinerId_;
		}
		set
		{
			MonsterRefinerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MillingCardCount
	{
		get
		{
			return MillingCardCount_;
		}
		set
		{
			MillingCardCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPlayerSouShenCardStatistics()
	{
	}

	[DebuggerNonUserCode]
	public ProPlayerSouShenCardStatistics(ProPlayerSouShenCardStatistics p1)
		: this()
	{
		UserId_ = p1.UserId_;
		RemainLibCardCount_ = p1.RemainLibCardCount_;
		CardStats_ = p1.CardStats_.Clone();
		MonsterRefinerCharId_ = p1.MonsterRefinerCharId_;
		MonsterRefinerHpPercent_ = p1.MonsterRefinerHpPercent_;
		SkillId2Damage_ = p1.SkillId2Damage_.Clone();
		MaxSummonedExistCount_ = p1.MaxSummonedExistCount_;
		TeamAccBuffLayer_ = p1.TeamAccBuffLayer_.Clone();
		PlaceFacilityCount_ = p1.PlaceFacilityCount_;
		MonsterRefinerKillSourceInfo_ = ((p1.MonsterRefinerKillSourceInfo_ != null) ? p1.MonsterRefinerKillSourceInfo_.Clone() : null);
		TotalAbsoluteDamage_ = p1.TotalAbsoluteDamage_;
		TotalHeal_ = p1.TotalHeal_;
		GuardAttackTriggerTimesOneTurn_ = p1.GuardAttackTriggerTimesOneTurn_;
		CoDefendTriggerTimes_ = p1.CoDefendTriggerTimes_;
		MonsterRefinerSpellUseCount_ = p1.MonsterRefinerSpellUseCount_;
		MonsterRefinerId_ = p1.MonsterRefinerId_;
		MillingCardCount_ = p1.MillingCardCount_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPlayerSouShenCardStatistics Clone()
	{
		return new ProPlayerSouShenCardStatistics(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProPlayerSouShenCardStatistics);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPlayerSouShenCardStatistics p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (UserId != p1.UserId)
		{
			return false;
		}
		if (RemainLibCardCount != p1.RemainLibCardCount)
		{
			return false;
		}
		if (!CardStats_.Equals(p1.CardStats_))
		{
			return false;
		}
		if (MonsterRefinerCharId != p1.MonsterRefinerCharId)
		{
			return false;
		}
		if (MonsterRefinerHpPercent != p1.MonsterRefinerHpPercent)
		{
			return false;
		}
		if (!SkillId2Damage.Equals(p1.SkillId2Damage))
		{
			return false;
		}
		if (MaxSummonedExistCount != p1.MaxSummonedExistCount)
		{
			return false;
		}
		if (!TeamAccBuffLayer.Equals(p1.TeamAccBuffLayer))
		{
			return false;
		}
		if (PlaceFacilityCount != p1.PlaceFacilityCount)
		{
			return false;
		}
		if (!object.Equals(MonsterRefinerKillSourceInfo, p1.MonsterRefinerKillSourceInfo))
		{
			return false;
		}
		if (TotalAbsoluteDamage != p1.TotalAbsoluteDamage)
		{
			return false;
		}
		if (TotalHeal != p1.TotalHeal)
		{
			return false;
		}
		if (GuardAttackTriggerTimesOneTurn != p1.GuardAttackTriggerTimesOneTurn)
		{
			return false;
		}
		if (CoDefendTriggerTimes != p1.CoDefendTriggerTimes)
		{
			return false;
		}
		if (MonsterRefinerSpellUseCount != p1.MonsterRefinerSpellUseCount)
		{
			return false;
		}
		if (MonsterRefinerId != p1.MonsterRefinerId)
		{
			return false;
		}
		if (MillingCardCount != p1.MillingCardCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (UserId.Length != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (RemainLibCardCount != 0)
		{
			num ^= RemainLibCardCount.GetHashCode();
		}
		num ^= CardStats_.GetHashCode();
		if (MonsterRefinerCharId != 0)
		{
			num ^= MonsterRefinerCharId.GetHashCode();
		}
		if (MonsterRefinerHpPercent != 0)
		{
			num ^= MonsterRefinerHpPercent.GetHashCode();
		}
		num ^= SkillId2Damage.GetHashCode();
		if (MaxSummonedExistCount != 0)
		{
			num ^= MaxSummonedExistCount.GetHashCode();
		}
		num ^= TeamAccBuffLayer.GetHashCode();
		if (PlaceFacilityCount != 0)
		{
			num ^= PlaceFacilityCount.GetHashCode();
		}
		if (MonsterRefinerKillSourceInfo_ != null)
		{
			num ^= MonsterRefinerKillSourceInfo.GetHashCode();
		}
		if (TotalAbsoluteDamage != 0L)
		{
			num ^= TotalAbsoluteDamage.GetHashCode();
		}
		if (TotalHeal != 0L)
		{
			num ^= TotalHeal.GetHashCode();
		}
		if (GuardAttackTriggerTimesOneTurn != 0)
		{
			num ^= GuardAttackTriggerTimesOneTurn.GetHashCode();
		}
		if (CoDefendTriggerTimes != 0)
		{
			num ^= CoDefendTriggerTimes.GetHashCode();
		}
		if (MonsterRefinerSpellUseCount != 0)
		{
			num ^= MonsterRefinerSpellUseCount.GetHashCode();
		}
		if (MonsterRefinerId != 0)
		{
			num ^= MonsterRefinerId.GetHashCode();
		}
		if (MillingCardCount != 0)
		{
			num ^= MillingCardCount.GetHashCode();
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
		if (UserId.Length != 0)
		{
			p1.WriteRawTag(10);
			p1.WriteString(UserId);
		}
		if (RemainLibCardCount != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(RemainLibCardCount);
		}
		CardStats_.WriteTo(p1, _repeated_CardStats_codec);
		if (MonsterRefinerCharId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(MonsterRefinerCharId);
		}
		if (MonsterRefinerHpPercent != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(MonsterRefinerHpPercent);
		}
		SkillId2Damage_.WriteTo(p1, _map_SkillId2Damage_codec);
		if (MaxSummonedExistCount != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(MaxSummonedExistCount);
		}
		TeamAccBuffLayer_.WriteTo(p1, _map_TeamAccBuffLayer_codec);
		if (PlaceFacilityCount != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(PlaceFacilityCount);
		}
		if (MonsterRefinerKillSourceInfo_ != null)
		{
			p1.WriteRawTag(82);
			p1.WriteMessage(MonsterRefinerKillSourceInfo);
		}
		if (TotalAbsoluteDamage != 0L)
		{
			p1.WriteRawTag(88);
			p1.WriteUInt64(TotalAbsoluteDamage);
		}
		if (TotalHeal != 0L)
		{
			p1.WriteRawTag(96);
			p1.WriteUInt64(TotalHeal);
		}
		if (GuardAttackTriggerTimesOneTurn != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(GuardAttackTriggerTimesOneTurn);
		}
		if (CoDefendTriggerTimes != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(CoDefendTriggerTimes);
		}
		if (MonsterRefinerSpellUseCount != 0)
		{
			p1.WriteRawTag(120);
			p1.WriteInt32(MonsterRefinerSpellUseCount);
		}
		if (MonsterRefinerId != 0)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteInt32(MonsterRefinerId);
		}
		if (MillingCardCount != 0)
		{
			p1.WriteRawTag(136, 1);
			p1.WriteInt32(MillingCardCount);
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
		if (UserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserId);
		}
		if (RemainLibCardCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RemainLibCardCount);
		}
		num += CardStats_.CalculateSize(_repeated_CardStats_codec);
		if (MonsterRefinerCharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MonsterRefinerCharId);
		}
		if (MonsterRefinerHpPercent != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MonsterRefinerHpPercent);
		}
		num += SkillId2Damage_.CalculateSize(_map_SkillId2Damage_codec);
		if (MaxSummonedExistCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxSummonedExistCount);
		}
		num += TeamAccBuffLayer_.CalculateSize(_map_TeamAccBuffLayer_codec);
		if (PlaceFacilityCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlaceFacilityCount);
		}
		if (MonsterRefinerKillSourceInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MonsterRefinerKillSourceInfo);
		}
		if (TotalAbsoluteDamage != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(TotalAbsoluteDamage);
		}
		if (TotalHeal != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(TotalHeal);
		}
		if (GuardAttackTriggerTimesOneTurn != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GuardAttackTriggerTimesOneTurn);
		}
		if (CoDefendTriggerTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CoDefendTriggerTimes);
		}
		if (MonsterRefinerSpellUseCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MonsterRefinerSpellUseCount);
		}
		if (MonsterRefinerId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(MonsterRefinerId);
		}
		if (MillingCardCount != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(MillingCardCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProPlayerSouShenCardStatistics p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.UserId.Length != 0)
		{
			UserId = p1.UserId;
		}
		if (p1.RemainLibCardCount != 0)
		{
			RemainLibCardCount = p1.RemainLibCardCount;
		}
		CardStats_.Add(p1.CardStats_);
		if (p1.MonsterRefinerCharId != 0)
		{
			MonsterRefinerCharId = p1.MonsterRefinerCharId;
		}
		if (p1.MonsterRefinerHpPercent != 0)
		{
			MonsterRefinerHpPercent = p1.MonsterRefinerHpPercent;
		}
		SkillId2Damage_.Add(p1.SkillId2Damage_);
		if (p1.MaxSummonedExistCount != 0)
		{
			MaxSummonedExistCount = p1.MaxSummonedExistCount;
		}
		TeamAccBuffLayer_.Add(p1.TeamAccBuffLayer_);
		if (p1.PlaceFacilityCount != 0)
		{
			PlaceFacilityCount = p1.PlaceFacilityCount;
		}
		if (p1.MonsterRefinerKillSourceInfo_ != null)
		{
			if (MonsterRefinerKillSourceInfo_ == null)
			{
				MonsterRefinerKillSourceInfo_ = new ProDamageSourceInfo();
			}
			MonsterRefinerKillSourceInfo.MergeFrom(p1.MonsterRefinerKillSourceInfo);
		}
		if (p1.TotalAbsoluteDamage != 0L)
		{
			TotalAbsoluteDamage = p1.TotalAbsoluteDamage;
		}
		if (p1.TotalHeal != 0L)
		{
			TotalHeal = p1.TotalHeal;
		}
		if (p1.GuardAttackTriggerTimesOneTurn != 0)
		{
			GuardAttackTriggerTimesOneTurn = p1.GuardAttackTriggerTimesOneTurn;
		}
		if (p1.CoDefendTriggerTimes != 0)
		{
			CoDefendTriggerTimes = p1.CoDefendTriggerTimes;
		}
		if (p1.MonsterRefinerSpellUseCount != 0)
		{
			MonsterRefinerSpellUseCount = p1.MonsterRefinerSpellUseCount;
		}
		if (p1.MonsterRefinerId != 0)
		{
			MonsterRefinerId = p1.MonsterRefinerId;
		}
		if (p1.MillingCardCount != 0)
		{
			MillingCardCount = p1.MillingCardCount;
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
			case 10u:
				UserId = p1.ReadString();
				break;
			case 16u:
				RemainLibCardCount = p1.ReadInt32();
				break;
			case 26u:
				CardStats_.AddEntriesFrom(p1, _repeated_CardStats_codec);
				break;
			case 32u:
				MonsterRefinerCharId = p1.ReadInt32();
				break;
			case 40u:
				MonsterRefinerHpPercent = p1.ReadInt32();
				break;
			case 50u:
				SkillId2Damage_.AddEntriesFrom(p1, _map_SkillId2Damage_codec);
				break;
			case 56u:
				MaxSummonedExistCount = p1.ReadInt32();
				break;
			case 66u:
				TeamAccBuffLayer_.AddEntriesFrom(p1, _map_TeamAccBuffLayer_codec);
				break;
			case 72u:
				PlaceFacilityCount = p1.ReadInt32();
				break;
			case 82u:
				if (MonsterRefinerKillSourceInfo_ == null)
				{
					MonsterRefinerKillSourceInfo_ = new ProDamageSourceInfo();
				}
				p1.ReadMessage(MonsterRefinerKillSourceInfo_);
				break;
			case 88u:
				TotalAbsoluteDamage = p1.ReadUInt64();
				break;
			case 96u:
				TotalHeal = p1.ReadUInt64();
				break;
			case 104u:
				GuardAttackTriggerTimesOneTurn = p1.ReadInt32();
				break;
			case 112u:
				CoDefendTriggerTimes = p1.ReadInt32();
				break;
			case 120u:
				MonsterRefinerSpellUseCount = p1.ReadInt32();
				break;
			case 128u:
				MonsterRefinerId = p1.ReadInt32();
				break;
			case 136u:
				MillingCardCount = p1.ReadInt32();
				break;
			}
		}
	}
}
