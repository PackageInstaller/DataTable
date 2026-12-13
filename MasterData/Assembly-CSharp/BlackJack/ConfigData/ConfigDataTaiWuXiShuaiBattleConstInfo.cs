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
	public ConfigDataTaiWuXiShuaiBattleConstInfo(ConfigDataTaiWuXiShuaiBattleConstInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		MatchCount_ = _1.MatchCount_;
		WinCountToFinish_ = _1.WinCountToFinish_;
		DamageMultiplier_ = _1.DamageMultiplier_;
		MaxRound_ = _1.MaxRound_;
		MaxStepCount_ = _1.MaxStepCount_;
		BothTrashWinPercent_ = _1.BothTrashWinPercent_;
		GradeGapWithoutFightThreshold_ = _1.GradeGapWithoutFightThreshold_;
		GradeGapWithoutFightPercentPerGrade_ = _1.GradeGapWithoutFightPercentPerGrade_;
		HighVigorFirstPercent_ = _1.HighVigorFirstPercent_;
		EqualVigorFirstPercent_ = _1.EqualVigorFirstPercent_;
		CounterPercentDecayPerTimes_ = _1.CounterPercentDecayPerTimes_;
		InjuryPropertyPercent_ = _1.InjuryPropertyPercent_;
		InjuryPropertyValue_ = _1.InjuryPropertyValue_;
		InjuryHpSpValue_ = _1.InjuryHpSpValue_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiBattleConstInfo Clone()
	{
		return new ConfigDataTaiWuXiShuaiBattleConstInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTaiWuXiShuaiBattleConstInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTaiWuXiShuaiBattleConstInfo _1)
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
		if (MatchCount != _1.MatchCount)
		{
			return false;
		}
		if (WinCountToFinish != _1.WinCountToFinish)
		{
			return false;
		}
		if (DamageMultiplier != _1.DamageMultiplier)
		{
			return false;
		}
		if (MaxRound != _1.MaxRound)
		{
			return false;
		}
		if (MaxStepCount != _1.MaxStepCount)
		{
			return false;
		}
		if (BothTrashWinPercent != _1.BothTrashWinPercent)
		{
			return false;
		}
		if (GradeGapWithoutFightThreshold != _1.GradeGapWithoutFightThreshold)
		{
			return false;
		}
		if (GradeGapWithoutFightPercentPerGrade != _1.GradeGapWithoutFightPercentPerGrade)
		{
			return false;
		}
		if (HighVigorFirstPercent != _1.HighVigorFirstPercent)
		{
			return false;
		}
		if (EqualVigorFirstPercent != _1.EqualVigorFirstPercent)
		{
			return false;
		}
		if (CounterPercentDecayPerTimes != _1.CounterPercentDecayPerTimes)
		{
			return false;
		}
		if (InjuryPropertyPercent != _1.InjuryPropertyPercent)
		{
			return false;
		}
		if (InjuryPropertyValue != _1.InjuryPropertyValue)
		{
			return false;
		}
		if (InjuryHpSpValue != _1.InjuryHpSpValue)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (MatchCount != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(MatchCount);
		}
		if (WinCountToFinish != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(WinCountToFinish);
		}
		if (DamageMultiplier != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(DamageMultiplier);
		}
		if (MaxRound != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(MaxRound);
		}
		if (MaxStepCount != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(MaxStepCount);
		}
		if (BothTrashWinPercent != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(BothTrashWinPercent);
		}
		if (GradeGapWithoutFightThreshold != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(GradeGapWithoutFightThreshold);
		}
		if (GradeGapWithoutFightPercentPerGrade != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(GradeGapWithoutFightPercentPerGrade);
		}
		if (HighVigorFirstPercent != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(HighVigorFirstPercent);
		}
		if (EqualVigorFirstPercent != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(EqualVigorFirstPercent);
		}
		if (CounterPercentDecayPerTimes != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(CounterPercentDecayPerTimes);
		}
		if (InjuryPropertyPercent != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(InjuryPropertyPercent);
		}
		if (InjuryPropertyValue != 0)
		{
			_1.WriteRawTag(120);
			_1.WriteInt32(InjuryPropertyValue);
		}
		if (InjuryHpSpValue != 0)
		{
			_1.WriteRawTag(128, 1);
			_1.WriteInt32(InjuryHpSpValue);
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
	public void MergeFrom(ConfigDataTaiWuXiShuaiBattleConstInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.MatchCount != 0)
			{
				MatchCount = _1.MatchCount;
			}
			if (_1.WinCountToFinish != 0)
			{
				WinCountToFinish = _1.WinCountToFinish;
			}
			if (_1.DamageMultiplier != 0)
			{
				DamageMultiplier = _1.DamageMultiplier;
			}
			if (_1.MaxRound != 0)
			{
				MaxRound = _1.MaxRound;
			}
			if (_1.MaxStepCount != 0)
			{
				MaxStepCount = _1.MaxStepCount;
			}
			if (_1.BothTrashWinPercent != 0)
			{
				BothTrashWinPercent = _1.BothTrashWinPercent;
			}
			if (_1.GradeGapWithoutFightThreshold != 0)
			{
				GradeGapWithoutFightThreshold = _1.GradeGapWithoutFightThreshold;
			}
			if (_1.GradeGapWithoutFightPercentPerGrade != 0)
			{
				GradeGapWithoutFightPercentPerGrade = _1.GradeGapWithoutFightPercentPerGrade;
			}
			if (_1.HighVigorFirstPercent != 0)
			{
				HighVigorFirstPercent = _1.HighVigorFirstPercent;
			}
			if (_1.EqualVigorFirstPercent != 0)
			{
				EqualVigorFirstPercent = _1.EqualVigorFirstPercent;
			}
			if (_1.CounterPercentDecayPerTimes != 0)
			{
				CounterPercentDecayPerTimes = _1.CounterPercentDecayPerTimes;
			}
			if (_1.InjuryPropertyPercent != 0)
			{
				InjuryPropertyPercent = _1.InjuryPropertyPercent;
			}
			if (_1.InjuryPropertyValue != 0)
			{
				InjuryPropertyValue = _1.InjuryPropertyValue;
			}
			if (_1.InjuryHpSpValue != 0)
			{
				InjuryHpSpValue = _1.InjuryHpSpValue;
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
				ID = _1.ReadInt32();
				break;
			case 24u:
				MatchCount = _1.ReadInt32();
				break;
			case 32u:
				WinCountToFinish = _1.ReadInt32();
				break;
			case 40u:
				DamageMultiplier = _1.ReadInt32();
				break;
			case 48u:
				MaxRound = _1.ReadInt32();
				break;
			case 56u:
				MaxStepCount = _1.ReadInt32();
				break;
			case 64u:
				BothTrashWinPercent = _1.ReadInt32();
				break;
			case 72u:
				GradeGapWithoutFightThreshold = _1.ReadInt32();
				break;
			case 80u:
				GradeGapWithoutFightPercentPerGrade = _1.ReadInt32();
				break;
			case 88u:
				HighVigorFirstPercent = _1.ReadInt32();
				break;
			case 96u:
				EqualVigorFirstPercent = _1.ReadInt32();
				break;
			case 104u:
				CounterPercentDecayPerTimes = _1.ReadInt32();
				break;
			case 112u:
				InjuryPropertyPercent = _1.ReadInt32();
				break;
			case 120u:
				InjuryPropertyValue = _1.ReadInt32();
				break;
			case 128u:
				InjuryHpSpValue = _1.ReadInt32();
				break;
			}
		}
	}
}
