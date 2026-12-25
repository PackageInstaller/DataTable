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
	public ConfigDataAbysslChallengeInfo(ConfigDataAbysslChallengeInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		StartTime_ = p1.StartTime_;
		EndTime_ = p1.EndTime_;
		HardClosed_ = p1.HardClosed_;
		RankLS_ = p1.RankLS_.Clone();
		NormalOpenInfo_ = p1.NormalOpenInfo_.Clone();
		HardStartTime_ = p1.HardStartTime_;
		HardOpenList_ = p1.HardOpenList_.Clone();
		HardOpenPeriond_ = p1.HardOpenPeriond_;
		HardRandomAffixList1_ = p1.HardRandomAffixList1_.Clone();
		HardRandomAffixList2_ = p1.HardRandomAffixList2_.Clone();
		SweepLimitNum_ = p1.SweepLimitNum_;
		SweepInitialNum_ = p1.SweepInitialNum_;
		SweepAddNum_ = p1.SweepAddNum_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataAbysslChallengeInfo Clone()
	{
		return new ConfigDataAbysslChallengeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataAbysslChallengeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataAbysslChallengeInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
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
		if (HardClosed != p1.HardClosed)
		{
			return false;
		}
		if (!RankLS_.Equals(p1.RankLS_))
		{
			return false;
		}
		if (!NormalOpenInfo_.Equals(p1.NormalOpenInfo_))
		{
			return false;
		}
		if (HardStartTime != p1.HardStartTime)
		{
			return false;
		}
		if (!HardOpenList_.Equals(p1.HardOpenList_))
		{
			return false;
		}
		if (HardOpenPeriond != p1.HardOpenPeriond)
		{
			return false;
		}
		if (!HardRandomAffixList1_.Equals(p1.HardRandomAffixList1_))
		{
			return false;
		}
		if (!HardRandomAffixList2_.Equals(p1.HardRandomAffixList2_))
		{
			return false;
		}
		if (SweepLimitNum != p1.SweepLimitNum)
		{
			return false;
		}
		if (SweepInitialNum != p1.SweepInitialNum)
		{
			return false;
		}
		if (SweepAddNum != p1.SweepAddNum)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (StartTime.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(StartTime);
		}
		if (EndTime.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(EndTime);
		}
		if (HardClosed)
		{
			p1.WriteRawTag(40);
			p1.WriteBool(HardClosed);
		}
		RankLS_.WriteTo(p1, _repeated_RankLS_codec);
		NormalOpenInfo_.WriteTo(p1, _repeated_NormalOpenInfo_codec);
		if (HardStartTime.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(HardStartTime);
		}
		HardOpenList_.WriteTo(p1, _repeated_HardOpenList_codec);
		if (HardOpenPeriond != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(HardOpenPeriond);
		}
		HardRandomAffixList1_.WriteTo(p1, _repeated_HardRandomAffixList1_codec);
		HardRandomAffixList2_.WriteTo(p1, _repeated_HardRandomAffixList2_codec);
		if (SweepLimitNum != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(SweepLimitNum);
		}
		if (SweepInitialNum != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(SweepInitialNum);
		}
		if (SweepAddNum != 0)
		{
			p1.WriteRawTag(120);
			p1.WriteInt32(SweepAddNum);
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
	public void MergeFrom(ConfigDataAbysslChallengeInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.StartTime.Length != 0)
		{
			StartTime = p1.StartTime;
		}
		if (p1.EndTime.Length != 0)
		{
			EndTime = p1.EndTime;
		}
		if (p1.HardClosed)
		{
			HardClosed = p1.HardClosed;
		}
		if (RankLS_ == CommonFields.DefaultInts)
		{
			RankLS_ = CommonFields.TempInts;
			RankLS_.Add(p1.RankLS_);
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
			RankLS_.Add(p1.RankLS_);
		}
		if (NormalOpenInfo_ == CommonFields.DefaultAbysslLevelOpenInfos)
		{
			NormalOpenInfo_ = CommonFields.TempAbysslLevelOpenInfos;
			NormalOpenInfo_.Add(p1.NormalOpenInfo_);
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
			NormalOpenInfo_.Add(p1.NormalOpenInfo_);
		}
		if (p1.HardStartTime.Length != 0)
		{
			HardStartTime = p1.HardStartTime;
		}
		if (HardOpenList_ == CommonFields.DefaultInts)
		{
			HardOpenList_ = CommonFields.TempInts;
			HardOpenList_.Add(p1.HardOpenList_);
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
			HardOpenList_.Add(p1.HardOpenList_);
		}
		if (p1.HardOpenPeriond != 0)
		{
			HardOpenPeriond = p1.HardOpenPeriond;
		}
		if (HardRandomAffixList1_ == CommonFields.DefaultInts)
		{
			HardRandomAffixList1_ = CommonFields.TempInts;
			HardRandomAffixList1_.Add(p1.HardRandomAffixList1_);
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
			HardRandomAffixList1_.Add(p1.HardRandomAffixList1_);
		}
		if (HardRandomAffixList2_ == CommonFields.DefaultInts)
		{
			HardRandomAffixList2_ = CommonFields.TempInts;
			HardRandomAffixList2_.Add(p1.HardRandomAffixList2_);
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
			HardRandomAffixList2_.Add(p1.HardRandomAffixList2_);
		}
		if (p1.SweepLimitNum != 0)
		{
			SweepLimitNum = p1.SweepLimitNum;
		}
		if (p1.SweepInitialNum != 0)
		{
			SweepInitialNum = p1.SweepInitialNum;
		}
		if (p1.SweepAddNum != 0)
		{
			SweepAddNum = p1.SweepAddNum;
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 26u:
				StartTime = string.Intern(p1.ReadString());
				break;
			case 34u:
				EndTime = string.Intern(p1.ReadString());
				break;
			case 40u:
				HardClosed = p1.ReadBool();
				break;
			case 48u:
			case 50u:
				if (RankLS_ == CommonFields.DefaultInts)
				{
					RankLS_ = CommonFields.TempInts;
					RankLS_.AddEntriesFrom(p1, _repeated_RankLS_codec);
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
					RankLS_.AddEntriesFrom(p1, _repeated_RankLS_codec);
				}
				break;
			case 58u:
				if (NormalOpenInfo_ == CommonFields.DefaultAbysslLevelOpenInfos)
				{
					NormalOpenInfo_ = CommonFields.TempAbysslLevelOpenInfos;
					NormalOpenInfo_.AddEntriesFrom(p1, _repeated_NormalOpenInfo_codec);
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
					NormalOpenInfo_.AddEntriesFrom(p1, _repeated_NormalOpenInfo_codec);
				}
				break;
			case 66u:
				HardStartTime = string.Intern(p1.ReadString());
				break;
			case 72u:
			case 74u:
				if (HardOpenList_ == CommonFields.DefaultInts)
				{
					HardOpenList_ = CommonFields.TempInts;
					HardOpenList_.AddEntriesFrom(p1, _repeated_HardOpenList_codec);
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
					HardOpenList_.AddEntriesFrom(p1, _repeated_HardOpenList_codec);
				}
				break;
			case 80u:
				HardOpenPeriond = p1.ReadInt32();
				break;
			case 88u:
			case 90u:
				if (HardRandomAffixList1_ == CommonFields.DefaultInts)
				{
					HardRandomAffixList1_ = CommonFields.TempInts;
					HardRandomAffixList1_.AddEntriesFrom(p1, _repeated_HardRandomAffixList1_codec);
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
					HardRandomAffixList1_.AddEntriesFrom(p1, _repeated_HardRandomAffixList1_codec);
				}
				break;
			case 96u:
			case 98u:
				if (HardRandomAffixList2_ == CommonFields.DefaultInts)
				{
					HardRandomAffixList2_ = CommonFields.TempInts;
					HardRandomAffixList2_.AddEntriesFrom(p1, _repeated_HardRandomAffixList2_codec);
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
					HardRandomAffixList2_.AddEntriesFrom(p1, _repeated_HardRandomAffixList2_codec);
				}
				break;
			case 104u:
				SweepLimitNum = p1.ReadInt32();
				break;
			case 112u:
				SweepInitialNum = p1.ReadInt32();
				break;
			case 120u:
				SweepAddNum = p1.ReadInt32();
				break;
			}
		}
	}
}
