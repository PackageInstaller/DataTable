using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProMakeMoneyInfo : IMessage<ProMakeMoneyInfo>, IMessage, IEquatable<ProMakeMoneyInfo>, IDeepCloneable<ProMakeMoneyInfo>
{
	private static readonly MessageParser<ProMakeMoneyInfo> _parser = new MessageParser<ProMakeMoneyInfo>(() => new ProMakeMoneyInfo());

	private UnknownFieldSet _unknownFields;

	public const int ExpFieldNumber = 1;

	private int Exp_;

	public const int LevelFieldNumber = 2;

	private int Level_;

	public const int HighScoreFieldNumber = 3;

	private int HighScore_;

	public const int TodayPlayTimesFieldNumber = 4;

	private int TodayPlayTimes_;

	public const int AccumulateCompletedCountFieldNumber = 5;

	private int AccumulateCompletedCount_;

	public const int AccumulateKillMonsterCountFieldNumber = 6;

	private static readonly MapField<int, int>.Codec _map_AccumulateKillMonsterCount_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 50u);

	private readonly MapField<int, int> AccumulateKillMonsterCount_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProMakeMoneyInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(156);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Exp
	{
		get
		{
			return Exp_;
		}
		set
		{
			Exp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HighScore
	{
		get
		{
			return HighScore_;
		}
		set
		{
			HighScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TodayPlayTimes
	{
		get
		{
			return TodayPlayTimes_;
		}
		set
		{
			TodayPlayTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AccumulateCompletedCount
	{
		get
		{
			return AccumulateCompletedCount_;
		}
		set
		{
			AccumulateCompletedCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, int> AccumulateKillMonsterCount => AccumulateKillMonsterCount_;

	[DebuggerNonUserCode]
	public ProMakeMoneyInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProMakeMoneyInfo(ProMakeMoneyInfo _1)
		: this()
	{
		Exp_ = _1.Exp_;
		Level_ = _1.Level_;
		HighScore_ = _1.HighScore_;
		TodayPlayTimes_ = _1.TodayPlayTimes_;
		AccumulateCompletedCount_ = _1.AccumulateCompletedCount_;
		AccumulateKillMonsterCount_ = _1.AccumulateKillMonsterCount_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProMakeMoneyInfo Clone()
	{
		return new ProMakeMoneyInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProMakeMoneyInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProMakeMoneyInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Exp != _1.Exp)
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (HighScore != _1.HighScore)
		{
			return false;
		}
		if (TodayPlayTimes != _1.TodayPlayTimes)
		{
			return false;
		}
		if (AccumulateCompletedCount != _1.AccumulateCompletedCount)
		{
			return false;
		}
		if (!AccumulateKillMonsterCount.Equals(_1.AccumulateKillMonsterCount))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Exp != 0)
		{
			num ^= Exp.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (HighScore != 0)
		{
			num ^= HighScore.GetHashCode();
		}
		if (TodayPlayTimes != 0)
		{
			num ^= TodayPlayTimes.GetHashCode();
		}
		if (AccumulateCompletedCount != 0)
		{
			num ^= AccumulateCompletedCount.GetHashCode();
		}
		num ^= AccumulateKillMonsterCount.GetHashCode();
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
		if (Exp != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Exp);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Level);
		}
		if (HighScore != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(HighScore);
		}
		if (TodayPlayTimes != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(TodayPlayTimes);
		}
		if (AccumulateCompletedCount != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(AccumulateCompletedCount);
		}
		AccumulateKillMonsterCount_.WriteTo(_1, _map_AccumulateKillMonsterCount_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Exp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Exp);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (HighScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HighScore);
		}
		if (TodayPlayTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TodayPlayTimes);
		}
		if (AccumulateCompletedCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AccumulateCompletedCount);
		}
		num += AccumulateKillMonsterCount_.CalculateSize(_map_AccumulateKillMonsterCount_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProMakeMoneyInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Exp != 0)
			{
				Exp = _1.Exp;
			}
			if (_1.Level != 0)
			{
				Level = _1.Level;
			}
			if (_1.HighScore != 0)
			{
				HighScore = _1.HighScore;
			}
			if (_1.TodayPlayTimes != 0)
			{
				TodayPlayTimes = _1.TodayPlayTimes;
			}
			if (_1.AccumulateCompletedCount != 0)
			{
				AccumulateCompletedCount = _1.AccumulateCompletedCount;
			}
			AccumulateKillMonsterCount_.Add(_1.AccumulateKillMonsterCount_);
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
				Exp = _1.ReadInt32();
				break;
			case 16u:
				Level = _1.ReadInt32();
				break;
			case 24u:
				HighScore = _1.ReadInt32();
				break;
			case 32u:
				TodayPlayTimes = _1.ReadInt32();
				break;
			case 40u:
				AccumulateCompletedCount = _1.ReadInt32();
				break;
			case 50u:
				AccumulateKillMonsterCount_.AddEntriesFrom(_1, _map_AccumulateKillMonsterCount_codec);
				break;
			}
		}
	}
}
