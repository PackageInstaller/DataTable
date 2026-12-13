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
	public RelicBattleHisEntryGetRankAck(RelicBattleHisEntryGetRankAck _1)
		: this()
	{
		Result_ = _1.Result_;
		RankInfos_ = _1.RankInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public RelicBattleHisEntryGetRankAck Clone()
	{
		return new RelicBattleHisEntryGetRankAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as RelicBattleHisEntryGetRankAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(RelicBattleHisEntryGetRankAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (!RankInfos_.Equals(_1.RankInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		RankInfos_.WriteTo(_1, _repeated_RankInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(RelicBattleHisEntryGetRankAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			RankInfos_.Add(_1.RankInfos_);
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
				Result = _1.ReadInt32();
				break;
			case 18u:
				RankInfos_.AddEntriesFrom(_1, _repeated_RankInfos_codec);
				break;
			}
		}
	}
}
