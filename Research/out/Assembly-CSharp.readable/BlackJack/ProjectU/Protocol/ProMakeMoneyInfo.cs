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
	public ProMakeMoneyInfo(ProMakeMoneyInfo p1)
		: this()
	{
		Exp_ = p1.Exp_;
		Level_ = p1.Level_;
		HighScore_ = p1.HighScore_;
		TodayPlayTimes_ = p1.TodayPlayTimes_;
		AccumulateCompletedCount_ = p1.AccumulateCompletedCount_;
		AccumulateKillMonsterCount_ = p1.AccumulateKillMonsterCount_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProMakeMoneyInfo Clone()
	{
		return new ProMakeMoneyInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProMakeMoneyInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProMakeMoneyInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Exp != p1.Exp)
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (HighScore != p1.HighScore)
		{
			return false;
		}
		if (TodayPlayTimes != p1.TodayPlayTimes)
		{
			return false;
		}
		if (AccumulateCompletedCount != p1.AccumulateCompletedCount)
		{
			return false;
		}
		if (!AccumulateKillMonsterCount.Equals(p1.AccumulateKillMonsterCount))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Exp != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Exp);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Level);
		}
		if (HighScore != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(HighScore);
		}
		if (TodayPlayTimes != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(TodayPlayTimes);
		}
		if (AccumulateCompletedCount != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(AccumulateCompletedCount);
		}
		AccumulateKillMonsterCount_.WriteTo(p1, _map_AccumulateKillMonsterCount_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProMakeMoneyInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Exp != 0)
			{
				Exp = p1.Exp;
			}
			if (p1.Level != 0)
			{
				Level = p1.Level;
			}
			if (p1.HighScore != 0)
			{
				HighScore = p1.HighScore;
			}
			if (p1.TodayPlayTimes != 0)
			{
				TodayPlayTimes = p1.TodayPlayTimes;
			}
			if (p1.AccumulateCompletedCount != 0)
			{
				AccumulateCompletedCount = p1.AccumulateCompletedCount;
			}
			AccumulateKillMonsterCount_.Add(p1.AccumulateKillMonsterCount_);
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
				Exp = p1.ReadInt32();
				break;
			case 16u:
				Level = p1.ReadInt32();
				break;
			case 24u:
				HighScore = p1.ReadInt32();
				break;
			case 32u:
				TodayPlayTimes = p1.ReadInt32();
				break;
			case 40u:
				AccumulateCompletedCount = p1.ReadInt32();
				break;
			case 50u:
				AccumulateKillMonsterCount_.AddEntriesFrom(p1, _map_AccumulateKillMonsterCount_codec);
				break;
			}
		}
	}
}
