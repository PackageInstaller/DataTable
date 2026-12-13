using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPeakArenaBetInfo : IMessage<ProPeakArenaBetInfo>, IMessage, IEquatable<ProPeakArenaBetInfo>, IDeepCloneable<ProPeakArenaBetInfo>
{
	private static readonly MessageParser<ProPeakArenaBetInfo> _parser = new MessageParser<ProPeakArenaBetInfo>(() => new ProPeakArenaBetInfo());

	private UnknownFieldSet _unknownFields;

	public const int SeasonIdFieldNumber = 1;

	private int SeasonId_;

	public const int BetsFieldNumber = 2;

	private static readonly FieldCodec<ProPeakArenaMatchupBet> _repeated_Bets_codec = FieldCodec.ForMessage(18u, ProPeakArenaMatchupBet.Parser);

	private readonly RepeatedField<ProPeakArenaMatchupBet> Bets_ = new RepeatedField<ProPeakArenaMatchupBet>();

	public const int TodayBetJettonNumsFieldNumber = 3;

	private int TodayBetJettonNums_;

	public const int TodayBuyJettonNumsFieldNumber = 4;

	private int TodayBuyJettonNums_;

	[DebuggerNonUserCode]
	public static MessageParser<ProPeakArenaBetInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SeasonId
	{
		get
		{
			return SeasonId_;
		}
		set
		{
			SeasonId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProPeakArenaMatchupBet> Bets => Bets_;

	[DebuggerNonUserCode]
	public int TodayBetJettonNums
	{
		get
		{
			return TodayBetJettonNums_;
		}
		set
		{
			TodayBetJettonNums_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TodayBuyJettonNums
	{
		get
		{
			return TodayBuyJettonNums_;
		}
		set
		{
			TodayBuyJettonNums_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPeakArenaBetInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProPeakArenaBetInfo(ProPeakArenaBetInfo _1)
		: this()
	{
		SeasonId_ = _1.SeasonId_;
		Bets_ = _1.Bets_.Clone();
		TodayBetJettonNums_ = _1.TodayBetJettonNums_;
		TodayBuyJettonNums_ = _1.TodayBuyJettonNums_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPeakArenaBetInfo Clone()
	{
		return new ProPeakArenaBetInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProPeakArenaBetInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPeakArenaBetInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (SeasonId != _1.SeasonId)
		{
			return false;
		}
		if (!Bets_.Equals(_1.Bets_))
		{
			return false;
		}
		if (TodayBetJettonNums != _1.TodayBetJettonNums)
		{
			return false;
		}
		if (TodayBuyJettonNums != _1.TodayBuyJettonNums)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SeasonId != 0)
		{
			num ^= SeasonId.GetHashCode();
		}
		num ^= Bets_.GetHashCode();
		if (TodayBetJettonNums != 0)
		{
			num ^= TodayBetJettonNums.GetHashCode();
		}
		if (TodayBuyJettonNums != 0)
		{
			num ^= TodayBuyJettonNums.GetHashCode();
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
		if (SeasonId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(SeasonId);
		}
		Bets_.WriteTo(_1, _repeated_Bets_codec);
		if (TodayBetJettonNums != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(TodayBetJettonNums);
		}
		if (TodayBuyJettonNums != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(TodayBuyJettonNums);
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
		if (SeasonId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SeasonId);
		}
		num += Bets_.CalculateSize(_repeated_Bets_codec);
		if (TodayBetJettonNums != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TodayBetJettonNums);
		}
		if (TodayBuyJettonNums != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TodayBuyJettonNums);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProPeakArenaBetInfo _1)
	{
		if (_1 != null)
		{
			if (_1.SeasonId != 0)
			{
				SeasonId = _1.SeasonId;
			}
			Bets_.Add(_1.Bets_);
			if (_1.TodayBetJettonNums != 0)
			{
				TodayBetJettonNums = _1.TodayBetJettonNums;
			}
			if (_1.TodayBuyJettonNums != 0)
			{
				TodayBuyJettonNums = _1.TodayBuyJettonNums;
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
				SeasonId = _1.ReadInt32();
				break;
			case 18u:
				Bets_.AddEntriesFrom(_1, _repeated_Bets_codec);
				break;
			case 24u:
				TodayBetJettonNums = _1.ReadInt32();
				break;
			case 32u:
				TodayBuyJettonNums = _1.ReadInt32();
				break;
			}
		}
	}
}
