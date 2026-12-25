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
	public PeakArenaPlayOffFinishNtf(PeakArenaPlayOffFinishNtf p1)
		: this()
	{
		MatchupId_ = p1.MatchupId_;
		BattleIndex_ = p1.BattleIndex_;
		UserWinInfos_ = p1.UserWinInfos_.Clone();
		TotalBattleCount_ = p1.TotalBattleCount_;
		BattleEndTime_ = p1.BattleEndTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaPlayOffFinishNtf Clone()
	{
		return new PeakArenaPlayOffFinishNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PeakArenaPlayOffFinishNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaPlayOffFinishNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (MatchupId != p1.MatchupId)
		{
			return false;
		}
		if (BattleIndex != p1.BattleIndex)
		{
			return false;
		}
		if (!UserWinInfos_.Equals(p1.UserWinInfos_))
		{
			return false;
		}
		if (TotalBattleCount != p1.TotalBattleCount)
		{
			return false;
		}
		if (BattleEndTime != p1.BattleEndTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (MatchupId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(MatchupId);
		}
		if (BattleIndex != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(BattleIndex);
		}
		UserWinInfos_.WriteTo(p1, _repeated_UserWinInfos_codec);
		if (TotalBattleCount != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(TotalBattleCount);
		}
		if (BattleEndTime != 0L)
		{
			p1.WriteRawTag(40);
			p1.WriteInt64(BattleEndTime);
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
	public void MergeFrom(PeakArenaPlayOffFinishNtf p1)
	{
		if (p1 != null)
		{
			if (p1.MatchupId != 0)
			{
				MatchupId = p1.MatchupId;
			}
			if (p1.BattleIndex != 0)
			{
				BattleIndex = p1.BattleIndex;
			}
			UserWinInfos_.Add(p1.UserWinInfos_);
			if (p1.TotalBattleCount != 0)
			{
				TotalBattleCount = p1.TotalBattleCount;
			}
			if (p1.BattleEndTime != 0L)
			{
				BattleEndTime = p1.BattleEndTime;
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
			case 8u:
				MatchupId = p1.ReadInt32();
				break;
			case 16u:
				BattleIndex = p1.ReadInt32();
				break;
			case 26u:
				UserWinInfos_.AddEntriesFrom(p1, _repeated_UserWinInfos_codec);
				break;
			case 32u:
				TotalBattleCount = p1.ReadInt32();
				break;
			case 40u:
				BattleEndTime = p1.ReadInt64();
				break;
			}
		}
	}
}
