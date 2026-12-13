using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FaBaoChallengeBattleFinishReq : IMessage<FaBaoChallengeBattleFinishReq>, IMessage, IEquatable<FaBaoChallengeBattleFinishReq>, IDeepCloneable<FaBaoChallengeBattleFinishReq>
{
	private static readonly MessageParser<FaBaoChallengeBattleFinishReq> _parser = new MessageParser<FaBaoChallengeBattleFinishReq>(() => new FaBaoChallengeBattleFinishReq());

	private UnknownFieldSet _unknownFields;

	public const int LevelDifficultyFieldNumber = 1;

	private int LevelDifficulty_;

	public const int LevelNumberFieldNumber = 2;

	private int LevelNumber_;

	public const int BattleReportFieldNumber = 3;

	private ProBattleRecord BattleReport_;

	public const int StatisticsInfoFieldNumber = 4;

	private ProBattleStatisticsInfo StatisticsInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<FaBaoChallengeBattleFinishReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FaBaoChallengeReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int LevelDifficulty
	{
		get
		{
			return LevelDifficulty_;
		}
		set
		{
			LevelDifficulty_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LevelNumber
	{
		get
		{
			return LevelNumber_;
		}
		set
		{
			LevelNumber_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBattleRecord BattleReport
	{
		get
		{
			return BattleReport_;
		}
		set
		{
			BattleReport_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBattleStatisticsInfo StatisticsInfo
	{
		get
		{
			return StatisticsInfo_;
		}
		set
		{
			StatisticsInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public FaBaoChallengeBattleFinishReq()
	{
	}

	[DebuggerNonUserCode]
	public FaBaoChallengeBattleFinishReq(FaBaoChallengeBattleFinishReq _1)
		: this()
	{
		LevelDifficulty_ = _1.LevelDifficulty_;
		LevelNumber_ = _1.LevelNumber_;
		BattleReport_ = ((_1.BattleReport_ != null) ? _1.BattleReport_.Clone() : null);
		StatisticsInfo_ = ((_1.StatisticsInfo_ != null) ? _1.StatisticsInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FaBaoChallengeBattleFinishReq Clone()
	{
		return new FaBaoChallengeBattleFinishReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as FaBaoChallengeBattleFinishReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(FaBaoChallengeBattleFinishReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (LevelDifficulty != _1.LevelDifficulty)
		{
			return false;
		}
		if (LevelNumber != _1.LevelNumber)
		{
			return false;
		}
		if (!object.Equals(BattleReport, _1.BattleReport))
		{
			return false;
		}
		if (!object.Equals(StatisticsInfo, _1.StatisticsInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LevelDifficulty != 0)
		{
			num ^= LevelDifficulty.GetHashCode();
		}
		if (LevelNumber != 0)
		{
			num ^= LevelNumber.GetHashCode();
		}
		if (BattleReport_ != null)
		{
			num ^= BattleReport.GetHashCode();
		}
		if (StatisticsInfo_ != null)
		{
			num ^= StatisticsInfo.GetHashCode();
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
		if (LevelDifficulty != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(LevelDifficulty);
		}
		if (LevelNumber != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(LevelNumber);
		}
		if (BattleReport_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(BattleReport);
		}
		if (StatisticsInfo_ != null)
		{
			_1.WriteRawTag(34);
			_1.WriteMessage(StatisticsInfo);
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
		if (LevelDifficulty != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelDifficulty);
		}
		if (LevelNumber != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelNumber);
		}
		if (BattleReport_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BattleReport);
		}
		if (StatisticsInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(StatisticsInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FaBaoChallengeBattleFinishReq _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.LevelDifficulty != 0)
		{
			LevelDifficulty = _1.LevelDifficulty;
		}
		if (_1.LevelNumber != 0)
		{
			LevelNumber = _1.LevelNumber;
		}
		if (_1.BattleReport_ != null)
		{
			if (BattleReport_ == null)
			{
				BattleReport_ = new ProBattleRecord();
			}
			BattleReport.MergeFrom(_1.BattleReport);
		}
		if (_1.StatisticsInfo_ != null)
		{
			if (StatisticsInfo_ == null)
			{
				StatisticsInfo_ = new ProBattleStatisticsInfo();
			}
			StatisticsInfo.MergeFrom(_1.StatisticsInfo);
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
			case 8u:
				LevelDifficulty = _1.ReadInt32();
				break;
			case 16u:
				LevelNumber = _1.ReadInt32();
				break;
			case 26u:
				if (BattleReport_ == null)
				{
					BattleReport_ = new ProBattleRecord();
				}
				_1.ReadMessage(BattleReport_);
				break;
			case 34u:
				if (StatisticsInfo_ == null)
				{
					StatisticsInfo_ = new ProBattleStatisticsInfo();
				}
				_1.ReadMessage(StatisticsInfo_);
				break;
			}
		}
	}
}
