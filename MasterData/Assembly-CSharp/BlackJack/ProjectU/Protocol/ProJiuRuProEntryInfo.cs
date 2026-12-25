using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProJiuRuProEntryInfo : IMessage<ProJiuRuProEntryInfo>, IMessage, IEquatable<ProJiuRuProEntryInfo>, IDeepCloneable<ProJiuRuProEntryInfo>
{
	private static readonly MessageParser<ProJiuRuProEntryInfo> _parser = new MessageParser<ProJiuRuProEntryInfo>(() => new ProJiuRuProEntryInfo());

	private UnknownFieldSet _unknownFields;

	public const int SelectAffixIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_SelectAffixIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> SelectAffixIds_ = new RepeatedField<int>();

	public const int EntryIdFieldNumber = 3;

	private int EntryId_;

	public const int TopLevelFieldNumber = 4;

	private int TopLevel_;

	public const int BattleHeighLevelFieldNumber = 5;

	private int BattleHeighLevel_;

	public const int BattleHeighLevelRoundFieldNumber = 6;

	private int BattleHeighLevelRound_;

	public const int TotalBattleNumFieldNumber = 7;

	private int TotalBattleNum_;

	public const int GetRankRewardFieldNumber = 8;

	private bool GetRankReward_;

	public const int StartTimeFieldNumber = 9;

	private long StartTime_;

	public const int EndTimeFieldNumber = 10;

	private long EndTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ProJiuRuProEntryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => JiuRuProReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> SelectAffixIds => SelectAffixIds_;

	[DebuggerNonUserCode]
	public int EntryId
	{
		get
		{
			return EntryId_;
		}
		set
		{
			EntryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TopLevel
	{
		get
		{
			return TopLevel_;
		}
		set
		{
			TopLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleHeighLevel
	{
		get
		{
			return BattleHeighLevel_;
		}
		set
		{
			BattleHeighLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleHeighLevelRound
	{
		get
		{
			return BattleHeighLevelRound_;
		}
		set
		{
			BattleHeighLevelRound_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TotalBattleNum
	{
		get
		{
			return TotalBattleNum_;
		}
		set
		{
			TotalBattleNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool GetRankReward
	{
		get
		{
			return GetRankReward_;
		}
		set
		{
			GetRankReward_ = value;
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
	public ProJiuRuProEntryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProJiuRuProEntryInfo(ProJiuRuProEntryInfo p1)
		: this()
	{
		SelectAffixIds_ = p1.SelectAffixIds_.Clone();
		EntryId_ = p1.EntryId_;
		TopLevel_ = p1.TopLevel_;
		BattleHeighLevel_ = p1.BattleHeighLevel_;
		BattleHeighLevelRound_ = p1.BattleHeighLevelRound_;
		TotalBattleNum_ = p1.TotalBattleNum_;
		GetRankReward_ = p1.GetRankReward_;
		StartTime_ = p1.StartTime_;
		EndTime_ = p1.EndTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProJiuRuProEntryInfo Clone()
	{
		return new ProJiuRuProEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProJiuRuProEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProJiuRuProEntryInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!SelectAffixIds_.Equals(p1.SelectAffixIds_))
		{
			return false;
		}
		if (EntryId != p1.EntryId)
		{
			return false;
		}
		if (TopLevel != p1.TopLevel)
		{
			return false;
		}
		if (BattleHeighLevel != p1.BattleHeighLevel)
		{
			return false;
		}
		if (BattleHeighLevelRound != p1.BattleHeighLevelRound)
		{
			return false;
		}
		if (TotalBattleNum != p1.TotalBattleNum)
		{
			return false;
		}
		if (GetRankReward != p1.GetRankReward)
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
		num ^= SelectAffixIds_.GetHashCode();
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (TopLevel != 0)
		{
			num ^= TopLevel.GetHashCode();
		}
		if (BattleHeighLevel != 0)
		{
			num ^= BattleHeighLevel.GetHashCode();
		}
		if (BattleHeighLevelRound != 0)
		{
			num ^= BattleHeighLevelRound.GetHashCode();
		}
		if (TotalBattleNum != 0)
		{
			num ^= TotalBattleNum.GetHashCode();
		}
		if (GetRankReward)
		{
			num ^= GetRankReward.GetHashCode();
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
		SelectAffixIds_.WriteTo(p1, _repeated_SelectAffixIds_codec);
		if (EntryId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(EntryId);
		}
		if (TopLevel != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(TopLevel);
		}
		if (BattleHeighLevel != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(BattleHeighLevel);
		}
		if (BattleHeighLevelRound != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(BattleHeighLevelRound);
		}
		if (TotalBattleNum != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(TotalBattleNum);
		}
		if (GetRankReward)
		{
			p1.WriteRawTag(64);
			p1.WriteBool(GetRankReward);
		}
		if (StartTime != 0L)
		{
			p1.WriteRawTag(72);
			p1.WriteInt64(StartTime);
		}
		if (EndTime != 0L)
		{
			p1.WriteRawTag(80);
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
		num += SelectAffixIds_.CalculateSize(_repeated_SelectAffixIds_codec);
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (TopLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TopLevel);
		}
		if (BattleHeighLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleHeighLevel);
		}
		if (BattleHeighLevelRound != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleHeighLevelRound);
		}
		if (TotalBattleNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalBattleNum);
		}
		if (GetRankReward)
		{
			num += 2;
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
	public void MergeFrom(ProJiuRuProEntryInfo p1)
	{
		if (p1 != null)
		{
			SelectAffixIds_.Add(p1.SelectAffixIds_);
			if (p1.EntryId != 0)
			{
				EntryId = p1.EntryId;
			}
			if (p1.TopLevel != 0)
			{
				TopLevel = p1.TopLevel;
			}
			if (p1.BattleHeighLevel != 0)
			{
				BattleHeighLevel = p1.BattleHeighLevel;
			}
			if (p1.BattleHeighLevelRound != 0)
			{
				BattleHeighLevelRound = p1.BattleHeighLevelRound;
			}
			if (p1.TotalBattleNum != 0)
			{
				TotalBattleNum = p1.TotalBattleNum;
			}
			if (p1.GetRankReward)
			{
				GetRankReward = p1.GetRankReward;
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
			case 16u:
			case 18u:
				SelectAffixIds_.AddEntriesFrom(p1, _repeated_SelectAffixIds_codec);
				break;
			case 24u:
				EntryId = p1.ReadInt32();
				break;
			case 32u:
				TopLevel = p1.ReadInt32();
				break;
			case 40u:
				BattleHeighLevel = p1.ReadInt32();
				break;
			case 48u:
				BattleHeighLevelRound = p1.ReadInt32();
				break;
			case 56u:
				TotalBattleNum = p1.ReadInt32();
				break;
			case 64u:
				GetRankReward = p1.ReadBool();
				break;
			case 72u:
				StartTime = p1.ReadInt64();
				break;
			case 80u:
				EndTime = p1.ReadInt64();
				break;
			}
		}
	}
}
