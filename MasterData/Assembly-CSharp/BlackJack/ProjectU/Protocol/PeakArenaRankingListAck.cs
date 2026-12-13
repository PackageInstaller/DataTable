using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PeakArenaRankingListAck : IMessage<PeakArenaRankingListAck>, IMessage, IEquatable<PeakArenaRankingListAck>, IDeepCloneable<PeakArenaRankingListAck>
{
	private static readonly MessageParser<PeakArenaRankingListAck> _parser = new MessageParser<PeakArenaRankingListAck>(() => new PeakArenaRankingListAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CurrRankFieldNumber = 2;

	private int CurrRank_;

	public const int ListFieldNumber = 3;

	private static readonly FieldCodec<ProPeakArenaRankListUserSummary> _repeated_List_codec = FieldCodec.ForMessage(26u, ProPeakArenaRankListUserSummary.Parser);

	private readonly RepeatedField<ProPeakArenaRankListUserSummary> List_ = new RepeatedField<ProPeakArenaRankListUserSummary>();

	[DebuggerNonUserCode]
	public static MessageParser<PeakArenaRankingListAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(20);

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
	public int CurrRank
	{
		get
		{
			return CurrRank_;
		}
		set
		{
			CurrRank_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProPeakArenaRankListUserSummary> List => List_;

	[DebuggerNonUserCode]
	public PeakArenaRankingListAck()
	{
	}

	[DebuggerNonUserCode]
	public PeakArenaRankingListAck(PeakArenaRankingListAck _1)
		: this()
	{
		Result_ = _1.Result_;
		CurrRank_ = _1.CurrRank_;
		List_ = _1.List_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaRankingListAck Clone()
	{
		return new PeakArenaRankingListAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PeakArenaRankingListAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaRankingListAck _1)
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
		if (CurrRank != _1.CurrRank)
		{
			return false;
		}
		if (!List_.Equals(_1.List_))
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
		if (CurrRank != 0)
		{
			num ^= CurrRank.GetHashCode();
		}
		num ^= List_.GetHashCode();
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
		if (CurrRank != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(CurrRank);
		}
		List_.WriteTo(_1, _repeated_List_codec);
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
		if (CurrRank != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurrRank);
		}
		num += List_.CalculateSize(_repeated_List_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PeakArenaRankingListAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.CurrRank != 0)
			{
				CurrRank = _1.CurrRank;
			}
			List_.Add(_1.List_);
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
			case 16u:
				CurrRank = _1.ReadInt32();
				break;
			case 26u:
				List_.AddEntriesFrom(_1, _repeated_List_codec);
				break;
			}
		}
	}
}
