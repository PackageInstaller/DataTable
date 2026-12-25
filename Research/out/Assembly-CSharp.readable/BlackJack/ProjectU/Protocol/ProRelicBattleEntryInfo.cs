using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProRelicBattleEntryInfo : IMessage<ProRelicBattleEntryInfo>, IMessage, IEquatable<ProRelicBattleEntryInfo>, IDeepCloneable<ProRelicBattleEntryInfo>
{
	private static readonly MessageParser<ProRelicBattleEntryInfo> _parser = new MessageParser<ProRelicBattleEntryInfo>(() => new ProRelicBattleEntryInfo());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int Id_;

	public const int LevelInfosFieldNumber = 2;

	private static readonly FieldCodec<ProRelicBattleLevelInfo> _repeated_LevelInfos_codec = FieldCodec.ForMessage(18u, ProRelicBattleLevelInfo.Parser);

	private readonly RepeatedField<ProRelicBattleLevelInfo> LevelInfos_ = new RepeatedField<ProRelicBattleLevelInfo>();

	public const int HisTotalDamageFieldNumber = 3;

	private static readonly FieldCodec<ProDictionary> _repeated_HisTotalDamage_codec = FieldCodec.ForMessage(26u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> HisTotalDamage_ = new RepeatedField<ProDictionary>();

	public const int HisTotalDamageRankFieldNumber = 4;

	private int HisTotalDamageRank_;

	public const int HisDamageFieldNumber = 5;

	private static readonly FieldCodec<ProDictionary> _repeated_HisDamage_codec = FieldCodec.ForMessage(42u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> HisDamage_ = new RepeatedField<ProDictionary>();

	public const int HisDamageRankFieldNumber = 6;

	private int HisDamageRank_;

	public const int HisDamageRankCharIdFieldNumber = 7;

	private int HisDamageRankCharId_;

	public const int HisSkillDamageFieldNumber = 8;

	private static readonly FieldCodec<ProDictionary> _repeated_HisSkillDamage_codec = FieldCodec.ForMessage(66u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> HisSkillDamage_ = new RepeatedField<ProDictionary>();

	public const int HisSkillRankFieldNumber = 9;

	private int HisSkillRank_;

	public const int HisSkillRankCharIdFieldNumber = 10;

	private int HisSkillRankCharId_;

	public const int StartTimeFieldNumber = 11;

	private long StartTime_;

	public const int EndTimeFieldNumber = 12;

	private long EndTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ProRelicBattleEntryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => RelicBattleReflection.Descriptor.MessageTypes.get_Item(2);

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
	public RepeatedField<ProRelicBattleLevelInfo> LevelInfos => LevelInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<ProDictionary> HisTotalDamage => HisTotalDamage_;

	[DebuggerNonUserCode]
	public int HisTotalDamageRank
	{
		get
		{
			return HisTotalDamageRank_;
		}
		set
		{
			HisTotalDamageRank_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProDictionary> HisDamage => HisDamage_;

	[DebuggerNonUserCode]
	public int HisDamageRank
	{
		get
		{
			return HisDamageRank_;
		}
		set
		{
			HisDamageRank_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HisDamageRankCharId
	{
		get
		{
			return HisDamageRankCharId_;
		}
		set
		{
			HisDamageRankCharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProDictionary> HisSkillDamage => HisSkillDamage_;

	[DebuggerNonUserCode]
	public int HisSkillRank
	{
		get
		{
			return HisSkillRank_;
		}
		set
		{
			HisSkillRank_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HisSkillRankCharId
	{
		get
		{
			return HisSkillRankCharId_;
		}
		set
		{
			HisSkillRankCharId_ = value;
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
	public long EndTime
	{
		get
		{
			return EndTime_;
		}
		set
		{
			EndTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProRelicBattleEntryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProRelicBattleEntryInfo(ProRelicBattleEntryInfo p1)
		: this()
	{
		Id_ = p1.Id_;
		LevelInfos_ = p1.LevelInfos_.Clone();
		HisTotalDamage_ = p1.HisTotalDamage_.Clone();
		HisTotalDamageRank_ = p1.HisTotalDamageRank_;
		HisDamage_ = p1.HisDamage_.Clone();
		HisDamageRank_ = p1.HisDamageRank_;
		HisDamageRankCharId_ = p1.HisDamageRankCharId_;
		HisSkillDamage_ = p1.HisSkillDamage_.Clone();
		HisSkillRank_ = p1.HisSkillRank_;
		HisSkillRankCharId_ = p1.HisSkillRankCharId_;
		StartTime_ = p1.StartTime_;
		EndTime_ = p1.EndTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRelicBattleEntryInfo Clone()
	{
		return new ProRelicBattleEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProRelicBattleEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRelicBattleEntryInfo p1)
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
		if (!HisTotalDamage_.Equals(p1.HisTotalDamage_))
		{
			return false;
		}
		if (HisTotalDamageRank != p1.HisTotalDamageRank)
		{
			return false;
		}
		if (!HisDamage_.Equals(p1.HisDamage_))
		{
			return false;
		}
		if (HisDamageRank != p1.HisDamageRank)
		{
			return false;
		}
		if (HisDamageRankCharId != p1.HisDamageRankCharId)
		{
			return false;
		}
		if (!HisSkillDamage_.Equals(p1.HisSkillDamage_))
		{
			return false;
		}
		if (HisSkillRank != p1.HisSkillRank)
		{
			return false;
		}
		if (HisSkillRankCharId != p1.HisSkillRankCharId)
		{
			return false;
		}
		if (StartTime != p1.StartTime)
		{
			return false;
		}
		if (EndTime != p1.EndTime)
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
		num ^= HisTotalDamage_.GetHashCode();
		if (HisTotalDamageRank != 0)
		{
			num ^= HisTotalDamageRank.GetHashCode();
		}
		num ^= HisDamage_.GetHashCode();
		if (HisDamageRank != 0)
		{
			num ^= HisDamageRank.GetHashCode();
		}
		if (HisDamageRankCharId != 0)
		{
			num ^= HisDamageRankCharId.GetHashCode();
		}
		num ^= HisSkillDamage_.GetHashCode();
		if (HisSkillRank != 0)
		{
			num ^= HisSkillRank.GetHashCode();
		}
		if (HisSkillRankCharId != 0)
		{
			num ^= HisSkillRankCharId.GetHashCode();
		}
		if (StartTime != 0L)
		{
			num ^= StartTime.GetHashCode();
		}
		if (EndTime != 0L)
		{
			num ^= EndTime.GetHashCode();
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
		HisTotalDamage_.WriteTo(p1, _repeated_HisTotalDamage_codec);
		if (HisTotalDamageRank != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(HisTotalDamageRank);
		}
		HisDamage_.WriteTo(p1, _repeated_HisDamage_codec);
		if (HisDamageRank != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(HisDamageRank);
		}
		if (HisDamageRankCharId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(HisDamageRankCharId);
		}
		HisSkillDamage_.WriteTo(p1, _repeated_HisSkillDamage_codec);
		if (HisSkillRank != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(HisSkillRank);
		}
		if (HisSkillRankCharId != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(HisSkillRankCharId);
		}
		if (StartTime != 0L)
		{
			p1.WriteRawTag(88);
			p1.WriteInt64(StartTime);
		}
		if (EndTime != 0L)
		{
			p1.WriteRawTag(96);
			p1.WriteInt64(EndTime);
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
		num += HisTotalDamage_.CalculateSize(_repeated_HisTotalDamage_codec);
		if (HisTotalDamageRank != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HisTotalDamageRank);
		}
		num += HisDamage_.CalculateSize(_repeated_HisDamage_codec);
		if (HisDamageRank != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HisDamageRank);
		}
		if (HisDamageRankCharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HisDamageRankCharId);
		}
		num += HisSkillDamage_.CalculateSize(_repeated_HisSkillDamage_codec);
		if (HisSkillRank != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HisSkillRank);
		}
		if (HisSkillRankCharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HisSkillRankCharId);
		}
		if (StartTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(StartTime);
		}
		if (EndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProRelicBattleEntryInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Id != 0)
			{
				Id = p1.Id;
			}
			LevelInfos_.Add(p1.LevelInfos_);
			HisTotalDamage_.Add(p1.HisTotalDamage_);
			if (p1.HisTotalDamageRank != 0)
			{
				HisTotalDamageRank = p1.HisTotalDamageRank;
			}
			HisDamage_.Add(p1.HisDamage_);
			if (p1.HisDamageRank != 0)
			{
				HisDamageRank = p1.HisDamageRank;
			}
			if (p1.HisDamageRankCharId != 0)
			{
				HisDamageRankCharId = p1.HisDamageRankCharId;
			}
			HisSkillDamage_.Add(p1.HisSkillDamage_);
			if (p1.HisSkillRank != 0)
			{
				HisSkillRank = p1.HisSkillRank;
			}
			if (p1.HisSkillRankCharId != 0)
			{
				HisSkillRankCharId = p1.HisSkillRankCharId;
			}
			if (p1.StartTime != 0L)
			{
				StartTime = p1.StartTime;
			}
			if (p1.EndTime != 0L)
			{
				EndTime = p1.EndTime;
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
			case 26u:
				HisTotalDamage_.AddEntriesFrom(p1, _repeated_HisTotalDamage_codec);
				break;
			case 32u:
				HisTotalDamageRank = p1.ReadInt32();
				break;
			case 42u:
				HisDamage_.AddEntriesFrom(p1, _repeated_HisDamage_codec);
				break;
			case 48u:
				HisDamageRank = p1.ReadInt32();
				break;
			case 56u:
				HisDamageRankCharId = p1.ReadInt32();
				break;
			case 66u:
				HisSkillDamage_.AddEntriesFrom(p1, _repeated_HisSkillDamage_codec);
				break;
			case 72u:
				HisSkillRank = p1.ReadInt32();
				break;
			case 80u:
				HisSkillRankCharId = p1.ReadInt32();
				break;
			case 88u:
				StartTime = p1.ReadInt64();
				break;
			case 96u:
				EndTime = p1.ReadInt64();
				break;
			}
		}
	}
}
