using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildBattleEntityBalanceInfo : IMessage<ProGuildBattleEntityBalanceInfo>, IMessage, IEquatable<ProGuildBattleEntityBalanceInfo>, IDeepCloneable<ProGuildBattleEntityBalanceInfo>
{
	private static readonly MessageParser<ProGuildBattleEntityBalanceInfo> _parser = new MessageParser<ProGuildBattleEntityBalanceInfo>(() => new ProGuildBattleEntityBalanceInfo());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private int Version_;

	public const int LastSeasonRankFieldNumber = 2;

	private int LastSeasonRank_;

	public const int LastSeasonGradeScoreFieldNumber = 3;

	private int LastSeasonGradeScore_;

	public const int GetRewardStateFieldNumber = 4;

	private int GetRewardState_;

	public const int GradeProtectUseTimesFieldNumber = 5;

	private int GradeProtectUseTimes_;

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildBattleEntityBalanceInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(246);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Version
	{
		get
		{
			return Version_;
		}
		set
		{
			Version_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LastSeasonRank
	{
		get
		{
			return LastSeasonRank_;
		}
		set
		{
			LastSeasonRank_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LastSeasonGradeScore
	{
		get
		{
			return LastSeasonGradeScore_;
		}
		set
		{
			LastSeasonGradeScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GetRewardState
	{
		get
		{
			return GetRewardState_;
		}
		set
		{
			GetRewardState_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GradeProtectUseTimes
	{
		get
		{
			return GradeProtectUseTimes_;
		}
		set
		{
			GradeProtectUseTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildBattleEntityBalanceInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildBattleEntityBalanceInfo(ProGuildBattleEntityBalanceInfo _1)
		: this()
	{
		Version_ = _1.Version_;
		LastSeasonRank_ = _1.LastSeasonRank_;
		LastSeasonGradeScore_ = _1.LastSeasonGradeScore_;
		GetRewardState_ = _1.GetRewardState_;
		GradeProtectUseTimes_ = _1.GradeProtectUseTimes_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildBattleEntityBalanceInfo Clone()
	{
		return new ProGuildBattleEntityBalanceInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGuildBattleEntityBalanceInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildBattleEntityBalanceInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Version != _1.Version)
		{
			return false;
		}
		if (LastSeasonRank != _1.LastSeasonRank)
		{
			return false;
		}
		if (LastSeasonGradeScore != _1.LastSeasonGradeScore)
		{
			return false;
		}
		if (GetRewardState != _1.GetRewardState)
		{
			return false;
		}
		if (GradeProtectUseTimes != _1.GradeProtectUseTimes)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
		}
		if (LastSeasonRank != 0)
		{
			num ^= LastSeasonRank.GetHashCode();
		}
		if (LastSeasonGradeScore != 0)
		{
			num ^= LastSeasonGradeScore.GetHashCode();
		}
		if (GetRewardState != 0)
		{
			num ^= GetRewardState.GetHashCode();
		}
		if (GradeProtectUseTimes != 0)
		{
			num ^= GradeProtectUseTimes.GetHashCode();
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
		if (Version != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Version);
		}
		if (LastSeasonRank != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(LastSeasonRank);
		}
		if (LastSeasonGradeScore != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(LastSeasonGradeScore);
		}
		if (GetRewardState != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(GetRewardState);
		}
		if (GradeProtectUseTimes != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(GradeProtectUseTimes);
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
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Version);
		}
		if (LastSeasonRank != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LastSeasonRank);
		}
		if (LastSeasonGradeScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LastSeasonGradeScore);
		}
		if (GetRewardState != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GetRewardState);
		}
		if (GradeProtectUseTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GradeProtectUseTimes);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGuildBattleEntityBalanceInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			if (_1.LastSeasonRank != 0)
			{
				LastSeasonRank = _1.LastSeasonRank;
			}
			if (_1.LastSeasonGradeScore != 0)
			{
				LastSeasonGradeScore = _1.LastSeasonGradeScore;
			}
			if (_1.GetRewardState != 0)
			{
				GetRewardState = _1.GetRewardState;
			}
			if (_1.GradeProtectUseTimes != 0)
			{
				GradeProtectUseTimes = _1.GradeProtectUseTimes;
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
			case 8u:
				Version = _1.ReadInt32();
				break;
			case 16u:
				LastSeasonRank = _1.ReadInt32();
				break;
			case 24u:
				LastSeasonGradeScore = _1.ReadInt32();
				break;
			case 32u:
				GetRewardState = _1.ReadInt32();
				break;
			case 40u:
				GradeProtectUseTimes = _1.ReadInt32();
				break;
			}
		}
	}
}
