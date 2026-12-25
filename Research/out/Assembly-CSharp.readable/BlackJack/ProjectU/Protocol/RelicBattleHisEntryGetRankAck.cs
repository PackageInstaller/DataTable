using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class RelicBattleHisEntryGetRankAck : IMessage<RelicBattleHisEntryGetRankAck>, IMessage, IEquatable<RelicBattleHisEntryGetRankAck>, IDeepCloneable<RelicBattleHisEntryGetRankAck>
{
	private static readonly MessageParser<RelicBattleHisEntryGetRankAck> _parser = new MessageParser<RelicBattleHisEntryGetRankAck>(() => new RelicBattleHisEntryGetRankAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int RankInfosFieldNumber = 2;

	private static readonly FieldCodec<ProRelicBattleEntryRankInfo> _repeated_RankInfos_codec = FieldCodec.ForMessage(18u, ProRelicBattleEntryRankInfo.Parser);

	private readonly RepeatedField<ProRelicBattleEntryRankInfo> RankInfos_ = new RepeatedField<ProRelicBattleEntryRankInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<RelicBattleHisEntryGetRankAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => RelicBattleReflection.Descriptor.MessageTypes.get_Item(14);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProRelicBattleEntryRankInfo> RankInfos => RankInfos_;

	[DebuggerNonUserCode]
	public RelicBattleHisEntryGetRankAck()
	{
	}

	[DebuggerNonUserCode]
	public RelicBattleHisEntryGetRankAck(RelicBattleHisEntryGetRankAck p1)
		: this()
	{
		Result_ = p1.Result_;
		RankInfos_ = p1.RankInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public RelicBattleHisEntryGetRankAck Clone()
	{
		return new RelicBattleHisEntryGetRankAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as RelicBattleHisEntryGetRankAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(RelicBattleHisEntryGetRankAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (!RankInfos_.Equals(p1.RankInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		num ^= RankInfos_.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		RankInfos_.WriteTo(p1, _repeated_RankInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		num += RankInfos_.CalculateSize(_repeated_RankInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(RelicBattleHisEntryGetRankAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			RankInfos_.Add(p1.RankInfos_);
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
				Result = p1.ReadInt32();
				break;
			case 18u:
				RankInfos_.AddEntriesFrom(p1, _repeated_RankInfos_codec);
				break;
			}
		}
	}
}
