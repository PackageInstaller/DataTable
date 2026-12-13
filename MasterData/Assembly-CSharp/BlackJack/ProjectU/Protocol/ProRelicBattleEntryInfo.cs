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
	public ProRelicBattleEntryInfo(ProRelicBattleEntryInfo _1)
		: this()
	{
		Id_ = _1.Id_;
		LevelInfos_ = _1.LevelInfos_.Clone();
		HisTotalDamage_ = _1.HisTotalDamage_.Clone();
		HisTotalDamageRank_ = _1.HisTotalDamageRank_;
		HisDamage_ = _1.HisDamage_.Clone();
		HisDamageRank_ = _1.HisDamageRank_;
		HisDamageRankCharId_ = _1.HisDamageRankCharId_;
		HisSkillDamage_ = _1.HisSkillDamage_.Clone();
		HisSkillRank_ = _1.HisSkillRank_;
		HisSkillRankCharId_ = _1.HisSkillRankCharId_;
		StartTime_ = _1.StartTime_;
		EndTime_ = _1.EndTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRelicBattleEntryInfo Clone()
	{
		return new ProRelicBattleEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProRelicBattleEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRelicBattleEntryInfo _1)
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
		if (!HisTotalDamage_.Equals(_1.HisTotalDamage_))
		{
			return false;
		}
		if (HisTotalDamageRank != _1.HisTotalDamageRank)
		{
			return false;
		}
		if (!HisDamage_.Equals(_1.HisDamage_))
		{
			return false;
		}
		if (HisDamageRank != _1.HisDamageRank)
		{
			return false;
		}
		if (HisDamageRankCharId != _1.HisDamageRankCharId)
		{
			return false;
		}
		if (!HisSkillDamage_.Equals(_1.HisSkillDamage_))
		{
			return false;
		}
		if (HisSkillRank != _1.HisSkillRank)
		{
			return false;
		}
		if (HisSkillRankCharId != _1.HisSkillRankCharId)
		{
			return false;
		}
		if (StartTime != _1.StartTime)
		{
			return false;
		}
		if (EndTime != _1.EndTime)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Id != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Id);
		}
		LevelInfos_.WriteTo(_1, _repeated_LevelInfos_codec);
		HisTotalDamage_.WriteTo(_1, _repeated_HisTotalDamage_codec);
		if (HisTotalDamageRank != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(HisTotalDamageRank);
		}
		HisDamage_.WriteTo(_1, _repeated_HisDamage_codec);
		if (HisDamageRank != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(HisDamageRank);
		}
		if (HisDamageRankCharId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(HisDamageRankCharId);
		}
		HisSkillDamage_.WriteTo(_1, _repeated_HisSkillDamage_codec);
		if (HisSkillRank != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(HisSkillRank);
		}
		if (HisSkillRankCharId != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(HisSkillRankCharId);
		}
		if (StartTime != 0L)
		{
			_1.WriteRawTag(88);
			_1.WriteInt64(StartTime);
		}
		if (EndTime != 0L)
		{
			_1.WriteRawTag(96);
			_1.WriteInt64(EndTime);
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
	public void MergeFrom(ProRelicBattleEntryInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Id != 0)
			{
				Id = _1.Id;
			}
			LevelInfos_.Add(_1.LevelInfos_);
			HisTotalDamage_.Add(_1.HisTotalDamage_);
			if (_1.HisTotalDamageRank != 0)
			{
				HisTotalDamageRank = _1.HisTotalDamageRank;
			}
			HisDamage_.Add(_1.HisDamage_);
			if (_1.HisDamageRank != 0)
			{
				HisDamageRank = _1.HisDamageRank;
			}
			if (_1.HisDamageRankCharId != 0)
			{
				HisDamageRankCharId = _1.HisDamageRankCharId;
			}
			HisSkillDamage_.Add(_1.HisSkillDamage_);
			if (_1.HisSkillRank != 0)
			{
				HisSkillRank = _1.HisSkillRank;
			}
			if (_1.HisSkillRankCharId != 0)
			{
				HisSkillRankCharId = _1.HisSkillRankCharId;
			}
			if (_1.StartTime != 0L)
			{
				StartTime = _1.StartTime;
			}
			if (_1.EndTime != 0L)
			{
				EndTime = _1.EndTime;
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
			case 26u:
				HisTotalDamage_.AddEntriesFrom(_1, _repeated_HisTotalDamage_codec);
				break;
			case 32u:
				HisTotalDamageRank = _1.ReadInt32();
				break;
			case 42u:
				HisDamage_.AddEntriesFrom(_1, _repeated_HisDamage_codec);
				break;
			case 48u:
				HisDamageRank = _1.ReadInt32();
				break;
			case 56u:
				HisDamageRankCharId = _1.ReadInt32();
				break;
			case 66u:
				HisSkillDamage_.AddEntriesFrom(_1, _repeated_HisSkillDamage_codec);
				break;
			case 72u:
				HisSkillRank = _1.ReadInt32();
				break;
			case 80u:
				HisSkillRankCharId = _1.ReadInt32();
				break;
			case 88u:
				StartTime = _1.ReadInt64();
				break;
			case 96u:
				EndTime = _1.ReadInt64();
				break;
			}
		}
	}
}
