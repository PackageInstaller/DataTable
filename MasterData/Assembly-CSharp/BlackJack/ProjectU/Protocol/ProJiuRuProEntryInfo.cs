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
	public ProJiuRuProEntryInfo(ProJiuRuProEntryInfo _1)
		: this()
	{
		SelectAffixIds_ = _1.SelectAffixIds_.Clone();
		EntryId_ = _1.EntryId_;
		TopLevel_ = _1.TopLevel_;
		BattleHeighLevel_ = _1.BattleHeighLevel_;
		BattleHeighLevelRound_ = _1.BattleHeighLevelRound_;
		TotalBattleNum_ = _1.TotalBattleNum_;
		GetRankReward_ = _1.GetRankReward_;
		StartTime_ = _1.StartTime_;
		EndTime_ = _1.EndTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProJiuRuProEntryInfo Clone()
	{
		return new ProJiuRuProEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProJiuRuProEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProJiuRuProEntryInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!SelectAffixIds_.Equals(_1.SelectAffixIds_))
		{
			return false;
		}
		if (EntryId != _1.EntryId)
		{
			return false;
		}
		if (TopLevel != _1.TopLevel)
		{
			return false;
		}
		if (BattleHeighLevel != _1.BattleHeighLevel)
		{
			return false;
		}
		if (BattleHeighLevelRound != _1.BattleHeighLevelRound)
		{
			return false;
		}
		if (TotalBattleNum != _1.TotalBattleNum)
		{
			return false;
		}
		if (GetRankReward != _1.GetRankReward)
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
	public void WriteTo(CodedOutputStream _1)
	{
		SelectAffixIds_.WriteTo(_1, _repeated_SelectAffixIds_codec);
		if (EntryId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(EntryId);
		}
		if (TopLevel != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(TopLevel);
		}
		if (BattleHeighLevel != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(BattleHeighLevel);
		}
		if (BattleHeighLevelRound != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(BattleHeighLevelRound);
		}
		if (TotalBattleNum != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(TotalBattleNum);
		}
		if (GetRankReward)
		{
			_1.WriteRawTag(64);
			_1.WriteBool(GetRankReward);
		}
		if (StartTime != 0L)
		{
			_1.WriteRawTag(72);
			_1.WriteInt64(StartTime);
		}
		if (EndTime != 0L)
		{
			_1.WriteRawTag(80);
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
	public void MergeFrom(ProJiuRuProEntryInfo _1)
	{
		if (_1 != null)
		{
			SelectAffixIds_.Add(_1.SelectAffixIds_);
			if (_1.EntryId != 0)
			{
				EntryId = _1.EntryId;
			}
			if (_1.TopLevel != 0)
			{
				TopLevel = _1.TopLevel;
			}
			if (_1.BattleHeighLevel != 0)
			{
				BattleHeighLevel = _1.BattleHeighLevel;
			}
			if (_1.BattleHeighLevelRound != 0)
			{
				BattleHeighLevelRound = _1.BattleHeighLevelRound;
			}
			if (_1.TotalBattleNum != 0)
			{
				TotalBattleNum = _1.TotalBattleNum;
			}
			if (_1.GetRankReward)
			{
				GetRankReward = _1.GetRankReward;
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
			case 16u:
			case 18u:
				SelectAffixIds_.AddEntriesFrom(_1, _repeated_SelectAffixIds_codec);
				break;
			case 24u:
				EntryId = _1.ReadInt32();
				break;
			case 32u:
				TopLevel = _1.ReadInt32();
				break;
			case 40u:
				BattleHeighLevel = _1.ReadInt32();
				break;
			case 48u:
				BattleHeighLevelRound = _1.ReadInt32();
				break;
			case 56u:
				TotalBattleNum = _1.ReadInt32();
				break;
			case 64u:
				GetRankReward = _1.ReadBool();
				break;
			case 72u:
				StartTime = _1.ReadInt64();
				break;
			case 80u:
				EndTime = _1.ReadInt64();
				break;
			}
		}
	}
}
