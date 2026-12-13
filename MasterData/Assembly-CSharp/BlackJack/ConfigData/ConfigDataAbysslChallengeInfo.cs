using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataAbysslChallengeInfo : IMessage<ConfigDataAbysslChallengeInfo>, IMessage, IEquatable<ConfigDataAbysslChallengeInfo>, IDeepCloneable<ConfigDataAbysslChallengeInfo>
{
	private static readonly MessageParser<ConfigDataAbysslChallengeInfo> _parser = new MessageParser<ConfigDataAbysslChallengeInfo>(() => new ConfigDataAbysslChallengeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int StartTimeFieldNumber = 3;

	private string StartTime_ = "";

	public const int EndTimeFieldNumber = 4;

	private string EndTime_ = "";

	public const int HardClosedFieldNumber = 5;

	private bool HardClosed_;

	public const int RankLSFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_RankLS_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> RankLS_ = CommonFields.DefaultInts;

	public const int NormalOpenInfoFieldNumber = 7;

	private static readonly FieldCodec<AbysslLevelOpenInfo> _repeated_NormalOpenInfo_codec = FieldCodec.ForMessage(58u, AbysslLevelOpenInfo.Parser);

	private RepeatedField<AbysslLevelOpenInfo> NormalOpenInfo_ = CommonFields.DefaultAbysslLevelOpenInfos;

	public const int HardStartTimeFieldNumber = 8;

	private string HardStartTime_ = "";

	public const int HardOpenListFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_HardOpenList_codec = FieldCodec.ForInt32(74u);

	private RepeatedField<int> HardOpenList_ = CommonFields.DefaultInts;

	public const int HardOpenPeriondFieldNumber = 10;

	private int HardOpenPeriond_;

	public const int HardRandomAffixList1FieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_HardRandomAffixList1_codec = FieldCodec.ForInt32(90u);

	private RepeatedField<int> HardRandomAffixList1_ = CommonFields.DefaultInts;

	public const int HardRandomAffixList2FieldNumber = 12;

	private static readonly FieldCodec<int> _repeated_HardRandomAffixList2_codec = FieldCodec.ForInt32(98u);

	private RepeatedField<int> HardRandomAffixList2_ = CommonFields.DefaultInts;

	public const int SweepLimitNumFieldNumber = 13;

	private int SweepLimitNum_;

	public const int SweepInitialNumFieldNumber = 14;

	private int SweepInitialNum_;

	public const int SweepAddNumFieldNumber = 15;

	private int SweepAddNum_;

	public DateTime DT_StartTime { get; set; }

	public DateTime DT_Endime { get; set; }

	public DateTime DT_HardStartTime { get; set; }

	public ConfigDataAbysslChallengeRankInfo RankConfig { get; set; }

	public int CurRankIndex { get; set; }

	public static ConfigDataAbysslChallengeInfo Default { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataAbysslChallengeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataAbysslChallengeInfoReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string StartTime
	{
		get
		{
			return StartTime_;
		}
		set
		{
			StartTime_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string EndTime
	{
		get
		{
			return EndTime_;
		}
		set
		{
			EndTime_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool HardClosed
	{
		get
		{
			return HardClosed_;
		}
		set
		{
			HardClosed_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> RankLS => RankLS_;

	[DebuggerNonUserCode]
	public RepeatedField<AbysslLevelOpenInfo> NormalOpenInfo => NormalOpenInfo_;

	[DebuggerNonUserCode]
	public string HardStartTime
	{
		get
		{
			return HardStartTime_;
		}
		set
		{
			HardStartTime_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> HardOpenList => HardOpenList_;

	[DebuggerNonUserCode]
	public int HardOpenPeriond
	{
		get
		{
			return HardOpenPeriond_;
		}
		set
		{
			HardOpenPeriond_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> HardRandomAffixList1 => HardRandomAffixList1_;

	[DebuggerNonUserCode]
	public RepeatedField<int> HardRandomAffixList2 => HardRandomAffixList2_;

	[DebuggerNonUserCode]
	public int SweepLimitNum
	{
		get
		{
			return SweepLimitNum_;
		}
		set
		{
			SweepLimitNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SweepInitialNum
	{
		get
		{
			return SweepInitialNum_;
		}
		set
		{
			SweepInitialNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SweepAddNum
	{
		get
		{
			return SweepAddNum_;
		}
		set
		{
			SweepAddNum_ = value;
		}
	}

	public bool IsNewHard()
	{
		return HardClosed;
	}

	[DebuggerNonUserCode]
	public ConfigDataAbysslChallengeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataAbysslChallengeInfo(ConfigDataAbysslChallengeInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		StartTime_ = _1.StartTime_;
		EndTime_ = _1.EndTime_;
		HardClosed_ = _1.HardClosed_;
		RankLS_ = _1.RankLS_.Clone();
		NormalOpenInfo_ = _1.NormalOpenInfo_.Clone();
		HardStartTime_ = _1.HardStartTime_;
		HardOpenList_ = _1.HardOpenList_.Clone();
		HardOpenPeriond_ = _1.HardOpenPeriond_;
		HardRandomAffixList1_ = _1.HardRandomAffixList1_.Clone();
		HardRandomAffixList2_ = _1.HardRandomAffixList2_.Clone();
		SweepLimitNum_ = _1.SweepLimitNum_;
		SweepInitialNum_ = _1.SweepInitialNum_;
		SweepAddNum_ = _1.SweepAddNum_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataAbysslChallengeInfo Clone()
	{
		return new ConfigDataAbysslChallengeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataAbysslChallengeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataAbysslChallengeInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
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
		if (HardClosed != _1.HardClosed)
		{
			return false;
		}
		if (!RankLS_.Equals(_1.RankLS_))
		{
			return false;
		}
		if (!NormalOpenInfo_.Equals(_1.NormalOpenInfo_))
		{
			return false;
		}
		if (HardStartTime != _1.HardStartTime)
		{
			return false;
		}
		if (!HardOpenList_.Equals(_1.HardOpenList_))
		{
			return false;
		}
		if (HardOpenPeriond != _1.HardOpenPeriond)
		{
			return false;
		}
		if (!HardRandomAffixList1_.Equals(_1.HardRandomAffixList1_))
		{
			return false;
		}
		if (!HardRandomAffixList2_.Equals(_1.HardRandomAffixList2_))
		{
			return false;
		}
		if (SweepLimitNum != _1.SweepLimitNum)
		{
			return false;
		}
		if (SweepInitialNum != _1.SweepInitialNum)
		{
			return false;
		}
		if (SweepAddNum != _1.SweepAddNum)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (StartTime.Length != 0)
		{
			num ^= StartTime.GetHashCode();
		}
		if (EndTime.Length != 0)
		{
			num ^= EndTime.GetHashCode();
		}
		if (HardClosed)
		{
			num ^= HardClosed.GetHashCode();
		}
		num ^= RankLS_.GetHashCode();
		num ^= NormalOpenInfo_.GetHashCode();
		if (HardStartTime.Length != 0)
		{
			num ^= HardStartTime.GetHashCode();
		}
		num ^= HardOpenList_.GetHashCode();
		if (HardOpenPeriond != 0)
		{
			num ^= HardOpenPeriond.GetHashCode();
		}
		num ^= HardRandomAffixList1_.GetHashCode();
		num ^= HardRandomAffixList2_.GetHashCode();
		if (SweepLimitNum != 0)
		{
			num ^= SweepLimitNum.GetHashCode();
		}
		if (SweepInitialNum != 0)
		{
			num ^= SweepInitialNum.GetHashCode();
		}
		if (SweepAddNum != 0)
		{
			num ^= SweepAddNum.GetHashCode();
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
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (StartTime.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(StartTime);
		}
		if (EndTime.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(EndTime);
		}
		if (HardClosed)
		{
			_1.WriteRawTag(40);
			_1.WriteBool(HardClosed);
		}
		RankLS_.WriteTo(_1, _repeated_RankLS_codec);
		NormalOpenInfo_.WriteTo(_1, _repeated_NormalOpenInfo_codec);
		if (HardStartTime.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(HardStartTime);
		}
		HardOpenList_.WriteTo(_1, _repeated_HardOpenList_codec);
		if (HardOpenPeriond != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(HardOpenPeriond);
		}
		HardRandomAffixList1_.WriteTo(_1, _repeated_HardRandomAffixList1_codec);
		HardRandomAffixList2_.WriteTo(_1, _repeated_HardRandomAffixList2_codec);
		if (SweepLimitNum != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(SweepLimitNum);
		}
		if (SweepInitialNum != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(SweepInitialNum);
		}
		if (SweepAddNum != 0)
		{
			_1.WriteRawTag(120);
			_1.WriteInt32(SweepAddNum);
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
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (StartTime.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(StartTime);
		}
		if (EndTime.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EndTime);
		}
		if (HardClosed)
		{
			num += 2;
		}
		num += RankLS_.CalculateSize(_repeated_RankLS_codec);
		num += NormalOpenInfo_.CalculateSize(_repeated_NormalOpenInfo_codec);
		if (HardStartTime.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HardStartTime);
		}
		num += HardOpenList_.CalculateSize(_repeated_HardOpenList_codec);
		if (HardOpenPeriond != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HardOpenPeriond);
		}
		num += HardRandomAffixList1_.CalculateSize(_repeated_HardRandomAffixList1_codec);
		num += HardRandomAffixList2_.CalculateSize(_repeated_HardRandomAffixList2_codec);
		if (SweepLimitNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SweepLimitNum);
		}
		if (SweepInitialNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SweepInitialNum);
		}
		if (SweepAddNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SweepAddNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataAbysslChallengeInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.StartTime.Length != 0)
		{
			StartTime = _1.StartTime;
		}
		if (_1.EndTime.Length != 0)
		{
			EndTime = _1.EndTime;
		}
		if (_1.HardClosed)
		{
			HardClosed = _1.HardClosed;
		}
		if (RankLS_ == CommonFields.DefaultInts)
		{
			RankLS_ = CommonFields.TempInts;
			RankLS_.Add(_1.RankLS_);
			if (RankLS_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				RankLS_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			RankLS_.Add(_1.RankLS_);
		}
		if (NormalOpenInfo_ == CommonFields.DefaultAbysslLevelOpenInfos)
		{
			NormalOpenInfo_ = CommonFields.TempAbysslLevelOpenInfos;
			NormalOpenInfo_.Add(_1.NormalOpenInfo_);
			if (NormalOpenInfo_.Count != 0)
			{
				CommonFields.TempAbysslLevelOpenInfos = new RepeatedField<AbysslLevelOpenInfo>();
			}
			else
			{
				NormalOpenInfo_ = CommonFields.DefaultAbysslLevelOpenInfos;
			}
		}
		else
		{
			NormalOpenInfo_.Add(_1.NormalOpenInfo_);
		}
		if (_1.HardStartTime.Length != 0)
		{
			HardStartTime = _1.HardStartTime;
		}
		if (HardOpenList_ == CommonFields.DefaultInts)
		{
			HardOpenList_ = CommonFields.TempInts;
			HardOpenList_.Add(_1.HardOpenList_);
			if (HardOpenList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				HardOpenList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			HardOpenList_.Add(_1.HardOpenList_);
		}
		if (_1.HardOpenPeriond != 0)
		{
			HardOpenPeriond = _1.HardOpenPeriond;
		}
		if (HardRandomAffixList1_ == CommonFields.DefaultInts)
		{
			HardRandomAffixList1_ = CommonFields.TempInts;
			HardRandomAffixList1_.Add(_1.HardRandomAffixList1_);
			if (HardRandomAffixList1_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				HardRandomAffixList1_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			HardRandomAffixList1_.Add(_1.HardRandomAffixList1_);
		}
		if (HardRandomAffixList2_ == CommonFields.DefaultInts)
		{
			HardRandomAffixList2_ = CommonFields.TempInts;
			HardRandomAffixList2_.Add(_1.HardRandomAffixList2_);
			if (HardRandomAffixList2_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				HardRandomAffixList2_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			HardRandomAffixList2_.Add(_1.HardRandomAffixList2_);
		}
		if (_1.SweepLimitNum != 0)
		{
			SweepLimitNum = _1.SweepLimitNum;
		}
		if (_1.SweepInitialNum != 0)
		{
			SweepInitialNum = _1.SweepInitialNum;
		}
		if (_1.SweepAddNum != 0)
		{
			SweepAddNum = _1.SweepAddNum;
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 26u:
				StartTime = string.Intern(_1.ReadString());
				break;
			case 34u:
				EndTime = string.Intern(_1.ReadString());
				break;
			case 40u:
				HardClosed = _1.ReadBool();
				break;
			case 48u:
			case 50u:
				if (RankLS_ == CommonFields.DefaultInts)
				{
					RankLS_ = CommonFields.TempInts;
					RankLS_.AddEntriesFrom(_1, _repeated_RankLS_codec);
					if (RankLS_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						RankLS_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					RankLS_.AddEntriesFrom(_1, _repeated_RankLS_codec);
				}
				break;
			case 58u:
				if (NormalOpenInfo_ == CommonFields.DefaultAbysslLevelOpenInfos)
				{
					NormalOpenInfo_ = CommonFields.TempAbysslLevelOpenInfos;
					NormalOpenInfo_.AddEntriesFrom(_1, _repeated_NormalOpenInfo_codec);
					if (NormalOpenInfo_.Count != 0)
					{
						CommonFields.TempAbysslLevelOpenInfos = new RepeatedField<AbysslLevelOpenInfo>();
					}
					else
					{
						NormalOpenInfo_ = CommonFields.DefaultAbysslLevelOpenInfos;
					}
				}
				else
				{
					NormalOpenInfo_.AddEntriesFrom(_1, _repeated_NormalOpenInfo_codec);
				}
				break;
			case 66u:
				HardStartTime = string.Intern(_1.ReadString());
				break;
			case 72u:
			case 74u:
				if (HardOpenList_ == CommonFields.DefaultInts)
				{
					HardOpenList_ = CommonFields.TempInts;
					HardOpenList_.AddEntriesFrom(_1, _repeated_HardOpenList_codec);
					if (HardOpenList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						HardOpenList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					HardOpenList_.AddEntriesFrom(_1, _repeated_HardOpenList_codec);
				}
				break;
			case 80u:
				HardOpenPeriond = _1.ReadInt32();
				break;
			case 88u:
			case 90u:
				if (HardRandomAffixList1_ == CommonFields.DefaultInts)
				{
					HardRandomAffixList1_ = CommonFields.TempInts;
					HardRandomAffixList1_.AddEntriesFrom(_1, _repeated_HardRandomAffixList1_codec);
					if (HardRandomAffixList1_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						HardRandomAffixList1_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					HardRandomAffixList1_.AddEntriesFrom(_1, _repeated_HardRandomAffixList1_codec);
				}
				break;
			case 96u:
			case 98u:
				if (HardRandomAffixList2_ == CommonFields.DefaultInts)
				{
					HardRandomAffixList2_ = CommonFields.TempInts;
					HardRandomAffixList2_.AddEntriesFrom(_1, _repeated_HardRandomAffixList2_codec);
					if (HardRandomAffixList2_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						HardRandomAffixList2_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					HardRandomAffixList2_.AddEntriesFrom(_1, _repeated_HardRandomAffixList2_codec);
				}
				break;
			case 104u:
				SweepLimitNum = _1.ReadInt32();
				break;
			case 112u:
				SweepInitialNum = _1.ReadInt32();
				break;
			case 120u:
				SweepAddNum = _1.ReadInt32();
				break;
			}
		}
	}
}
