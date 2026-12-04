using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class SeasonStatisticsInfo : IMessage<SeasonStatisticsInfo>, IMessage, IEquatable<SeasonStatisticsInfo>, IDeepCloneable<SeasonStatisticsInfo>
{
	private static readonly MessageParser<SeasonStatisticsInfo> _parser = new MessageParser<SeasonStatisticsInfo>(() => new SeasonStatisticsInfo());

	private UnknownFieldSet _unknownFields;

	public const int TotalCountFieldNumber = 1;

	private int totalCount_;

	public const int MvpCountFieldNumber = 2;

	private int mvpCount_;

	public const int WinCountFieldNumber = 3;

	private int winCount_;

	public const int MaxGoldFieldNumber = 4;

	private long maxGold_;

	public const int BattleStatisticsFieldNumber = 5;

	private static readonly MapField<int, long>.Codec _map_battleStatistics_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 42u);

	private readonly MapField<int, long> battleStatistics_ = new MapField<int, long>();

	public const int TotGradeScoreRateFieldNumber = 6;

	private long totGradeScoreRate_;

	public const int TotKillRoleNumRateFieldNumber = 7;

	private long totKillRoleNumRate_;

	public const int TotAssistNumRateFieldNumber = 8;

	private long totAssistNumRate_;

	public const int TotGoldPerMinFieldNumber = 9;

	private long totGoldPerMin_;

	public const int TotBearDamageRateFieldNumber = 10;

	private long totBearDamageRate_;

	public const int TotDamageRateFieldNumber = 11;

	private long totDamageRate_;

	[DebuggerNonUserCode]
	public static MessageParser<SeasonStatisticsInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleSeasonReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int TotalCount
	{
		get
		{
			return totalCount_;
		}
		set
		{
			totalCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MvpCount
	{
		get
		{
			return mvpCount_;
		}
		set
		{
			mvpCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WinCount
	{
		get
		{
			return winCount_;
		}
		set
		{
			winCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long MaxGold
	{
		get
		{
			return maxGold_;
		}
		set
		{
			maxGold_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, long> BattleStatistics => battleStatistics_;

	[DebuggerNonUserCode]
	public long TotGradeScoreRate
	{
		get
		{
			return totGradeScoreRate_;
		}
		set
		{
			totGradeScoreRate_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long TotKillRoleNumRate
	{
		get
		{
			return totKillRoleNumRate_;
		}
		set
		{
			totKillRoleNumRate_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long TotAssistNumRate
	{
		get
		{
			return totAssistNumRate_;
		}
		set
		{
			totAssistNumRate_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long TotGoldPerMin
	{
		get
		{
			return totGoldPerMin_;
		}
		set
		{
			totGoldPerMin_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long TotBearDamageRate
	{
		get
		{
			return totBearDamageRate_;
		}
		set
		{
			totBearDamageRate_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long TotDamageRate
	{
		get
		{
			return totDamageRate_;
		}
		set
		{
			totDamageRate_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SeasonStatisticsInfo()
	{
	}

	[DebuggerNonUserCode]
	public SeasonStatisticsInfo(SeasonStatisticsInfo other)
		: this()
	{
		totalCount_ = other.totalCount_;
		mvpCount_ = other.mvpCount_;
		winCount_ = other.winCount_;
		maxGold_ = other.maxGold_;
		battleStatistics_ = other.battleStatistics_.Clone();
		totGradeScoreRate_ = other.totGradeScoreRate_;
		totKillRoleNumRate_ = other.totKillRoleNumRate_;
		totAssistNumRate_ = other.totAssistNumRate_;
		totGoldPerMin_ = other.totGoldPerMin_;
		totBearDamageRate_ = other.totBearDamageRate_;
		totDamageRate_ = other.totDamageRate_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SeasonStatisticsInfo Clone()
	{
		return new SeasonStatisticsInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SeasonStatisticsInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(SeasonStatisticsInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TotalCount != other.TotalCount)
		{
			return false;
		}
		if (MvpCount != other.MvpCount)
		{
			return false;
		}
		if (WinCount != other.WinCount)
		{
			return false;
		}
		if (MaxGold != other.MaxGold)
		{
			return false;
		}
		if (!BattleStatistics.Equals(other.BattleStatistics))
		{
			return false;
		}
		if (TotGradeScoreRate != other.TotGradeScoreRate)
		{
			return false;
		}
		if (TotKillRoleNumRate != other.TotKillRoleNumRate)
		{
			return false;
		}
		if (TotAssistNumRate != other.TotAssistNumRate)
		{
			return false;
		}
		if (TotGoldPerMin != other.TotGoldPerMin)
		{
			return false;
		}
		if (TotBearDamageRate != other.TotBearDamageRate)
		{
			return false;
		}
		if (TotDamageRate != other.TotDamageRate)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TotalCount != 0)
		{
			num ^= TotalCount.GetHashCode();
		}
		if (MvpCount != 0)
		{
			num ^= MvpCount.GetHashCode();
		}
		if (WinCount != 0)
		{
			num ^= WinCount.GetHashCode();
		}
		if (MaxGold != 0L)
		{
			num ^= MaxGold.GetHashCode();
		}
		num ^= BattleStatistics.GetHashCode();
		if (TotGradeScoreRate != 0L)
		{
			num ^= TotGradeScoreRate.GetHashCode();
		}
		if (TotKillRoleNumRate != 0L)
		{
			num ^= TotKillRoleNumRate.GetHashCode();
		}
		if (TotAssistNumRate != 0L)
		{
			num ^= TotAssistNumRate.GetHashCode();
		}
		if (TotGoldPerMin != 0L)
		{
			num ^= TotGoldPerMin.GetHashCode();
		}
		if (TotBearDamageRate != 0L)
		{
			num ^= TotBearDamageRate.GetHashCode();
		}
		if (TotDamageRate != 0L)
		{
			num ^= TotDamageRate.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		if (TotalCount != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(TotalCount);
		}
		if (MvpCount != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(MvpCount);
		}
		if (WinCount != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(WinCount);
		}
		if (MaxGold != 0L)
		{
			output.WriteRawTag(32);
			output.WriteInt64(MaxGold);
		}
		battleStatistics_.WriteTo(output, _map_battleStatistics_codec);
		if (TotGradeScoreRate != 0L)
		{
			output.WriteRawTag(48);
			output.WriteInt64(TotGradeScoreRate);
		}
		if (TotKillRoleNumRate != 0L)
		{
			output.WriteRawTag(56);
			output.WriteInt64(TotKillRoleNumRate);
		}
		if (TotAssistNumRate != 0L)
		{
			output.WriteRawTag(64);
			output.WriteInt64(TotAssistNumRate);
		}
		if (TotGoldPerMin != 0L)
		{
			output.WriteRawTag(72);
			output.WriteInt64(TotGoldPerMin);
		}
		if (TotBearDamageRate != 0L)
		{
			output.WriteRawTag(80);
			output.WriteInt64(TotBearDamageRate);
		}
		if (TotDamageRate != 0L)
		{
			output.WriteRawTag(88);
			output.WriteInt64(TotDamageRate);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (TotalCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalCount);
		}
		if (MvpCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MvpCount);
		}
		if (WinCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WinCount);
		}
		if (MaxGold != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(MaxGold);
		}
		num += battleStatistics_.CalculateSize(_map_battleStatistics_codec);
		if (TotGradeScoreRate != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TotGradeScoreRate);
		}
		if (TotKillRoleNumRate != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TotKillRoleNumRate);
		}
		if (TotAssistNumRate != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TotAssistNumRate);
		}
		if (TotGoldPerMin != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TotGoldPerMin);
		}
		if (TotBearDamageRate != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TotBearDamageRate);
		}
		if (TotDamageRate != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TotDamageRate);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SeasonStatisticsInfo other)
	{
		if (other != null)
		{
			if (other.TotalCount != 0)
			{
				TotalCount = other.TotalCount;
			}
			if (other.MvpCount != 0)
			{
				MvpCount = other.MvpCount;
			}
			if (other.WinCount != 0)
			{
				WinCount = other.WinCount;
			}
			if (other.MaxGold != 0L)
			{
				MaxGold = other.MaxGold;
			}
			battleStatistics_.Add(other.battleStatistics_);
			if (other.TotGradeScoreRate != 0L)
			{
				TotGradeScoreRate = other.TotGradeScoreRate;
			}
			if (other.TotKillRoleNumRate != 0L)
			{
				TotKillRoleNumRate = other.TotKillRoleNumRate;
			}
			if (other.TotAssistNumRate != 0L)
			{
				TotAssistNumRate = other.TotAssistNumRate;
			}
			if (other.TotGoldPerMin != 0L)
			{
				TotGoldPerMin = other.TotGoldPerMin;
			}
			if (other.TotBearDamageRate != 0L)
			{
				TotBearDamageRate = other.TotBearDamageRate;
			}
			if (other.TotDamageRate != 0L)
			{
				TotDamageRate = other.TotDamageRate;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 8u:
				TotalCount = input.ReadInt32();
				break;
			case 16u:
				MvpCount = input.ReadInt32();
				break;
			case 24u:
				WinCount = input.ReadInt32();
				break;
			case 32u:
				MaxGold = input.ReadInt64();
				break;
			case 42u:
				battleStatistics_.AddEntriesFrom(input, _map_battleStatistics_codec);
				break;
			case 48u:
				TotGradeScoreRate = input.ReadInt64();
				break;
			case 56u:
				TotKillRoleNumRate = input.ReadInt64();
				break;
			case 64u:
				TotAssistNumRate = input.ReadInt64();
				break;
			case 72u:
				TotGoldPerMin = input.ReadInt64();
				break;
			case 80u:
				TotBearDamageRate = input.ReadInt64();
				break;
			case 88u:
				TotDamageRate = input.ReadInt64();
				break;
			}
		}
	}
}
