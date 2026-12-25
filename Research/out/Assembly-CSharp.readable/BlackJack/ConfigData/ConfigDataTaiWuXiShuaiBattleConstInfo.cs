using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTaiWuXiShuaiBattleConstInfo : IMessage<ConfigDataTaiWuXiShuaiBattleConstInfo>, IMessage, IEquatable<ConfigDataTaiWuXiShuaiBattleConstInfo>, IDeepCloneable<ConfigDataTaiWuXiShuaiBattleConstInfo>
{
	private static readonly MessageParser<ConfigDataTaiWuXiShuaiBattleConstInfo> _parser = new MessageParser<ConfigDataTaiWuXiShuaiBattleConstInfo>(() => new ConfigDataTaiWuXiShuaiBattleConstInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int MatchCountFieldNumber = 3;

	private int MatchCount_;

	public const int WinCountToFinishFieldNumber = 4;

	private int WinCountToFinish_;

	public const int DamageMultiplierFieldNumber = 5;

	private int DamageMultiplier_;

	public const int MaxRoundFieldNumber = 6;

	private int MaxRound_;

	public const int MaxStepCountFieldNumber = 7;

	private int MaxStepCount_;

	public const int BothTrashWinPercentFieldNumber = 8;

	private int BothTrashWinPercent_;

	public const int GradeGapWithoutFightThresholdFieldNumber = 9;

	private int GradeGapWithoutFightThreshold_;

	public const int GradeGapWithoutFightPercentPerGradeFieldNumber = 10;

	private int GradeGapWithoutFightPercentPerGrade_;

	public const int HighVigorFirstPercentFieldNumber = 11;

	private int HighVigorFirstPercent_;

	public const int EqualVigorFirstPercentFieldNumber = 12;

	private int EqualVigorFirstPercent_;

	public const int CounterPercentDecayPerTimesFieldNumber = 13;

	private int CounterPercentDecayPerTimes_;

	public const int InjuryPropertyPercentFieldNumber = 14;

	private int InjuryPropertyPercent_;

	public const int InjuryPropertyValueFieldNumber = 15;

	private int InjuryPropertyValue_;

	public const int InjuryHpSpValueFieldNumber = 16;

	private int InjuryHpSpValue_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTaiWuXiShuaiBattleConstInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTaiWuXiShuaiBattleConstInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int MatchCount
	{
		get
		{
			return MatchCount_;
		}
		set
		{
			MatchCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WinCountToFinish
	{
		get
		{
			return WinCountToFinish_;
		}
		set
		{
			WinCountToFinish_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DamageMultiplier
	{
		get
		{
			return DamageMultiplier_;
		}
		set
		{
			DamageMultiplier_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaxRound
	{
		get
		{
			return MaxRound_;
		}
		set
		{
			MaxRound_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaxStepCount
	{
		get
		{
			return MaxStepCount_;
		}
		set
		{
			MaxStepCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BothTrashWinPercent
	{
		get
		{
			return BothTrashWinPercent_;
		}
		set
		{
			BothTrashWinPercent_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GradeGapWithoutFightThreshold
	{
		get
		{
			return GradeGapWithoutFightThreshold_;
		}
		set
		{
			GradeGapWithoutFightThreshold_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GradeGapWithoutFightPercentPerGrade
	{
		get
		{
			return GradeGapWithoutFightPercentPerGrade_;
		}
		set
		{
			GradeGapWithoutFightPercentPerGrade_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HighVigorFirstPercent
	{
		get
		{
			return HighVigorFirstPercent_;
		}
		set
		{
			HighVigorFirstPercent_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EqualVigorFirstPercent
	{
		get
		{
			return EqualVigorFirstPercent_;
		}
		set
		{
			EqualVigorFirstPercent_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CounterPercentDecayPerTimes
	{
		get
		{
			return CounterPercentDecayPerTimes_;
		}
		set
		{
			CounterPercentDecayPerTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int InjuryPropertyPercent
	{
		get
		{
			return InjuryPropertyPercent_;
		}
		set
		{
			InjuryPropertyPercent_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int InjuryPropertyValue
	{
		get
		{
			return InjuryPropertyValue_;
		}
		set
		{
			InjuryPropertyValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int InjuryHpSpValue
	{
		get
		{
			return InjuryHpSpValue_;
		}
		set
		{
			InjuryHpSpValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiBattleConstInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiBattleConstInfo(ConfigDataTaiWuXiShuaiBattleConstInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		MatchCount_ = p1.MatchCount_;
		WinCountToFinish_ = p1.WinCountToFinish_;
		DamageMultiplier_ = p1.DamageMultiplier_;
		MaxRound_ = p1.MaxRound_;
		MaxStepCount_ = p1.MaxStepCount_;
		BothTrashWinPercent_ = p1.BothTrashWinPercent_;
		GradeGapWithoutFightThreshold_ = p1.GradeGapWithoutFightThreshold_;
		GradeGapWithoutFightPercentPerGrade_ = p1.GradeGapWithoutFightPercentPerGrade_;
		HighVigorFirstPercent_ = p1.HighVigorFirstPercent_;
		EqualVigorFirstPercent_ = p1.EqualVigorFirstPercent_;
		CounterPercentDecayPerTimes_ = p1.CounterPercentDecayPerTimes_;
		InjuryPropertyPercent_ = p1.InjuryPropertyPercent_;
		InjuryPropertyValue_ = p1.InjuryPropertyValue_;
		InjuryHpSpValue_ = p1.InjuryHpSpValue_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiBattleConstInfo Clone()
	{
		return new ConfigDataTaiWuXiShuaiBattleConstInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataTaiWuXiShuaiBattleConstInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTaiWuXiShuaiBattleConstInfo p1)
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
		if (MatchCount != p1.MatchCount)
		{
			return false;
		}
		if (WinCountToFinish != p1.WinCountToFinish)
		{
			return false;
		}
		if (DamageMultiplier != p1.DamageMultiplier)
		{
			return false;
		}
		if (MaxRound != p1.MaxRound)
		{
			return false;
		}
		if (MaxStepCount != p1.MaxStepCount)
		{
			return false;
		}
		if (BothTrashWinPercent != p1.BothTrashWinPercent)
		{
			return false;
		}
		if (GradeGapWithoutFightThreshold != p1.GradeGapWithoutFightThreshold)
		{
			return false;
		}
		if (GradeGapWithoutFightPercentPerGrade != p1.GradeGapWithoutFightPercentPerGrade)
		{
			return false;
		}
		if (HighVigorFirstPercent != p1.HighVigorFirstPercent)
		{
			return false;
		}
		if (EqualVigorFirstPercent != p1.EqualVigorFirstPercent)
		{
			return false;
		}
		if (CounterPercentDecayPerTimes != p1.CounterPercentDecayPerTimes)
		{
			return false;
		}
		if (InjuryPropertyPercent != p1.InjuryPropertyPercent)
		{
			return false;
		}
		if (InjuryPropertyValue != p1.InjuryPropertyValue)
		{
			return false;
		}
		if (InjuryHpSpValue != p1.InjuryHpSpValue)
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
		if (MatchCount != 0)
		{
			num ^= MatchCount.GetHashCode();
		}
		if (WinCountToFinish != 0)
		{
			num ^= WinCountToFinish.GetHashCode();
		}
		if (DamageMultiplier != 0)
		{
			num ^= DamageMultiplier.GetHashCode();
		}
		if (MaxRound != 0)
		{
			num ^= MaxRound.GetHashCode();
		}
		if (MaxStepCount != 0)
		{
			num ^= MaxStepCount.GetHashCode();
		}
		if (BothTrashWinPercent != 0)
		{
			num ^= BothTrashWinPercent.GetHashCode();
		}
		if (GradeGapWithoutFightThreshold != 0)
		{
			num ^= GradeGapWithoutFightThreshold.GetHashCode();
		}
		if (GradeGapWithoutFightPercentPerGrade != 0)
		{
			num ^= GradeGapWithoutFightPercentPerGrade.GetHashCode();
		}
		if (HighVigorFirstPercent != 0)
		{
			num ^= HighVigorFirstPercent.GetHashCode();
		}
		if (EqualVigorFirstPercent != 0)
		{
			num ^= EqualVigorFirstPercent.GetHashCode();
		}
		if (CounterPercentDecayPerTimes != 0)
		{
			num ^= CounterPercentDecayPerTimes.GetHashCode();
		}
		if (InjuryPropertyPercent != 0)
		{
			num ^= InjuryPropertyPercent.GetHashCode();
		}
		if (InjuryPropertyValue != 0)
		{
			num ^= InjuryPropertyValue.GetHashCode();
		}
		if (InjuryHpSpValue != 0)
		{
			num ^= InjuryHpSpValue.GetHashCode();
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
		if (MatchCount != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(MatchCount);
		}
		if (WinCountToFinish != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(WinCountToFinish);
		}
		if (DamageMultiplier != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(DamageMultiplier);
		}
		if (MaxRound != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(MaxRound);
		}
		if (MaxStepCount != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(MaxStepCount);
		}
		if (BothTrashWinPercent != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(BothTrashWinPercent);
		}
		if (GradeGapWithoutFightThreshold != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(GradeGapWithoutFightThreshold);
		}
		if (GradeGapWithoutFightPercentPerGrade != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(GradeGapWithoutFightPercentPerGrade);
		}
		if (HighVigorFirstPercent != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(HighVigorFirstPercent);
		}
		if (EqualVigorFirstPercent != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(EqualVigorFirstPercent);
		}
		if (CounterPercentDecayPerTimes != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(CounterPercentDecayPerTimes);
		}
		if (InjuryPropertyPercent != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(InjuryPropertyPercent);
		}
		if (InjuryPropertyValue != 0)
		{
			p1.WriteRawTag(120);
			p1.WriteInt32(InjuryPropertyValue);
		}
		if (InjuryHpSpValue != 0)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteInt32(InjuryHpSpValue);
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
		if (MatchCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MatchCount);
		}
		if (WinCountToFinish != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WinCountToFinish);
		}
		if (DamageMultiplier != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DamageMultiplier);
		}
		if (MaxRound != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxRound);
		}
		if (MaxStepCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxStepCount);
		}
		if (BothTrashWinPercent != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BothTrashWinPercent);
		}
		if (GradeGapWithoutFightThreshold != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GradeGapWithoutFightThreshold);
		}
		if (GradeGapWithoutFightPercentPerGrade != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GradeGapWithoutFightPercentPerGrade);
		}
		if (HighVigorFirstPercent != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HighVigorFirstPercent);
		}
		if (EqualVigorFirstPercent != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EqualVigorFirstPercent);
		}
		if (CounterPercentDecayPerTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CounterPercentDecayPerTimes);
		}
		if (InjuryPropertyPercent != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InjuryPropertyPercent);
		}
		if (InjuryPropertyValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InjuryPropertyValue);
		}
		if (InjuryHpSpValue != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(InjuryHpSpValue);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTaiWuXiShuaiBattleConstInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.MatchCount != 0)
			{
				MatchCount = p1.MatchCount;
			}
			if (p1.WinCountToFinish != 0)
			{
				WinCountToFinish = p1.WinCountToFinish;
			}
			if (p1.DamageMultiplier != 0)
			{
				DamageMultiplier = p1.DamageMultiplier;
			}
			if (p1.MaxRound != 0)
			{
				MaxRound = p1.MaxRound;
			}
			if (p1.MaxStepCount != 0)
			{
				MaxStepCount = p1.MaxStepCount;
			}
			if (p1.BothTrashWinPercent != 0)
			{
				BothTrashWinPercent = p1.BothTrashWinPercent;
			}
			if (p1.GradeGapWithoutFightThreshold != 0)
			{
				GradeGapWithoutFightThreshold = p1.GradeGapWithoutFightThreshold;
			}
			if (p1.GradeGapWithoutFightPercentPerGrade != 0)
			{
				GradeGapWithoutFightPercentPerGrade = p1.GradeGapWithoutFightPercentPerGrade;
			}
			if (p1.HighVigorFirstPercent != 0)
			{
				HighVigorFirstPercent = p1.HighVigorFirstPercent;
			}
			if (p1.EqualVigorFirstPercent != 0)
			{
				EqualVigorFirstPercent = p1.EqualVigorFirstPercent;
			}
			if (p1.CounterPercentDecayPerTimes != 0)
			{
				CounterPercentDecayPerTimes = p1.CounterPercentDecayPerTimes;
			}
			if (p1.InjuryPropertyPercent != 0)
			{
				InjuryPropertyPercent = p1.InjuryPropertyPercent;
			}
			if (p1.InjuryPropertyValue != 0)
			{
				InjuryPropertyValue = p1.InjuryPropertyValue;
			}
			if (p1.InjuryHpSpValue != 0)
			{
				InjuryHpSpValue = p1.InjuryHpSpValue;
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
				ID = p1.ReadInt32();
				break;
			case 24u:
				MatchCount = p1.ReadInt32();
				break;
			case 32u:
				WinCountToFinish = p1.ReadInt32();
				break;
			case 40u:
				DamageMultiplier = p1.ReadInt32();
				break;
			case 48u:
				MaxRound = p1.ReadInt32();
				break;
			case 56u:
				MaxStepCount = p1.ReadInt32();
				break;
			case 64u:
				BothTrashWinPercent = p1.ReadInt32();
				break;
			case 72u:
				GradeGapWithoutFightThreshold = p1.ReadInt32();
				break;
			case 80u:
				GradeGapWithoutFightPercentPerGrade = p1.ReadInt32();
				break;
			case 88u:
				HighVigorFirstPercent = p1.ReadInt32();
				break;
			case 96u:
				EqualVigorFirstPercent = p1.ReadInt32();
				break;
			case 104u:
				CounterPercentDecayPerTimes = p1.ReadInt32();
				break;
			case 112u:
				InjuryPropertyPercent = p1.ReadInt32();
				break;
			case 120u:
				InjuryPropertyValue = p1.ReadInt32();
				break;
			case 128u:
				InjuryHpSpValue = p1.ReadInt32();
				break;
			}
		}
	}
}
