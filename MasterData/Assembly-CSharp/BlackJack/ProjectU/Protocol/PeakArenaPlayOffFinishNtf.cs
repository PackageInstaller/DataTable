using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PeakArenaPlayOffFinishNtf : IMessage<PeakArenaPlayOffFinishNtf>, IMessage, IEquatable<PeakArenaPlayOffFinishNtf>, IDeepCloneable<PeakArenaPlayOffFinishNtf>
{
	private static readonly MessageParser<PeakArenaPlayOffFinishNtf> _parser = new MessageParser<PeakArenaPlayOffFinishNtf>(() => new PeakArenaPlayOffFinishNtf());

	private UnknownFieldSet _unknownFields;

	public const int MatchupIdFieldNumber = 1;

	private int MatchupId_;

	public const int BattleIndexFieldNumber = 2;

	private int BattleIndex_;

	public const int UserWinInfosFieldNumber = 3;

	private static readonly FieldCodec<ProUserWinInfo> _repeated_UserWinInfos_codec = FieldCodec.ForMessage(26u, ProUserWinInfo.Parser);

	private readonly RepeatedField<ProUserWinInfo> UserWinInfos_ = new RepeatedField<ProUserWinInfo>();

	public const int TotalBattleCountFieldNumber = 4;

	private int TotalBattleCount_;

	public const int BattleEndTimeFieldNumber = 5;

	private long BattleEndTime_;

	[DebuggerNonUserCode]
	public static MessageParser<PeakArenaPlayOffFinishNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(50);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int MatchupId
	{
		get
		{
			return MatchupId_;
		}
		set
		{
			MatchupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleIndex
	{
		get
		{
			return BattleIndex_;
		}
		set
		{
			BattleIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProUserWinInfo> UserWinInfos => UserWinInfos_;

	[DebuggerNonUserCode]
	public int TotalBattleCount
	{
		get
		{
			return TotalBattleCount_;
		}
		set
		{
			TotalBattleCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long BattleEndTime
	{
		get
		{
			return BattleEndTime_;
		}
		set
		{
			BattleEndTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PeakArenaPlayOffFinishNtf()
	{
	}

	[DebuggerNonUserCode]
	public PeakArenaPlayOffFinishNtf(PeakArenaPlayOffFinishNtf _1)
		: this()
	{
		MatchupId_ = _1.MatchupId_;
		BattleIndex_ = _1.BattleIndex_;
		UserWinInfos_ = _1.UserWinInfos_.Clone();
		TotalBattleCount_ = _1.TotalBattleCount_;
		BattleEndTime_ = _1.BattleEndTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaPlayOffFinishNtf Clone()
	{
		return new PeakArenaPlayOffFinishNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PeakArenaPlayOffFinishNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaPlayOffFinishNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (MatchupId != _1.MatchupId)
		{
			return false;
		}
		if (BattleIndex != _1.BattleIndex)
		{
			return false;
		}
		if (!UserWinInfos_.Equals(_1.UserWinInfos_))
		{
			return false;
		}
		if (TotalBattleCount != _1.TotalBattleCount)
		{
			return false;
		}
		if (BattleEndTime != _1.BattleEndTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MatchupId != 0)
		{
			num ^= MatchupId.GetHashCode();
		}
		if (BattleIndex != 0)
		{
			num ^= BattleIndex.GetHashCode();
		}
		num ^= UserWinInfos_.GetHashCode();
		if (TotalBattleCount != 0)
		{
			num ^= TotalBattleCount.GetHashCode();
		}
		if (BattleEndTime != 0L)
		{
			num ^= BattleEndTime.GetHashCode();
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
		if (MatchupId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(MatchupId);
		}
		if (BattleIndex != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(BattleIndex);
		}
		UserWinInfos_.WriteTo(_1, _repeated_UserWinInfos_codec);
		if (TotalBattleCount != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(TotalBattleCount);
		}
		if (BattleEndTime != 0L)
		{
			_1.WriteRawTag(40);
			_1.WriteInt64(BattleEndTime);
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
		if (MatchupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MatchupId);
		}
		if (BattleIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleIndex);
		}
		num += UserWinInfos_.CalculateSize(_repeated_UserWinInfos_codec);
		if (TotalBattleCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalBattleCount);
		}
		if (BattleEndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BattleEndTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PeakArenaPlayOffFinishNtf _1)
	{
		if (_1 != null)
		{
			if (_1.MatchupId != 0)
			{
				MatchupId = _1.MatchupId;
			}
			if (_1.BattleIndex != 0)
			{
				BattleIndex = _1.BattleIndex;
			}
			UserWinInfos_.Add(_1.UserWinInfos_);
			if (_1.TotalBattleCount != 0)
			{
				TotalBattleCount = _1.TotalBattleCount;
			}
			if (_1.BattleEndTime != 0L)
			{
				BattleEndTime = _1.BattleEndTime;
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
				MatchupId = _1.ReadInt32();
				break;
			case 16u:
				BattleIndex = _1.ReadInt32();
				break;
			case 26u:
				UserWinInfos_.AddEntriesFrom(_1, _repeated_UserWinInfos_codec);
				break;
			case 32u:
				TotalBattleCount = _1.ReadInt32();
				break;
			case 40u:
				BattleEndTime = _1.ReadInt64();
				break;
			}
		}
	}
}
