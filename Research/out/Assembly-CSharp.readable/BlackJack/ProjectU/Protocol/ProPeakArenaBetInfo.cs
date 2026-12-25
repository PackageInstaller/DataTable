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
	public ProPeakArenaBetInfo(ProPeakArenaBetInfo p1)
		: this()
	{
		SeasonId_ = p1.SeasonId_;
		Bets_ = p1.Bets_.Clone();
		TodayBetJettonNums_ = p1.TodayBetJettonNums_;
		TodayBuyJettonNums_ = p1.TodayBuyJettonNums_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPeakArenaBetInfo Clone()
	{
		return new ProPeakArenaBetInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProPeakArenaBetInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPeakArenaBetInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (SeasonId != p1.SeasonId)
		{
			return false;
		}
		if (!Bets_.Equals(p1.Bets_))
		{
			return false;
		}
		if (TodayBetJettonNums != p1.TodayBetJettonNums)
		{
			return false;
		}
		if (TodayBuyJettonNums != p1.TodayBuyJettonNums)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (SeasonId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(SeasonId);
		}
		Bets_.WriteTo(p1, _repeated_Bets_codec);
		if (TodayBetJettonNums != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(TodayBetJettonNums);
		}
		if (TodayBuyJettonNums != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(TodayBuyJettonNums);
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
	public void MergeFrom(ProPeakArenaBetInfo p1)
	{
		if (p1 != null)
		{
			if (p1.SeasonId != 0)
			{
				SeasonId = p1.SeasonId;
			}
			Bets_.Add(p1.Bets_);
			if (p1.TodayBetJettonNums != 0)
			{
				TodayBetJettonNums = p1.TodayBetJettonNums;
			}
			if (p1.TodayBuyJettonNums != 0)
			{
				TodayBuyJettonNums = p1.TodayBuyJettonNums;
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
				SeasonId = p1.ReadInt32();
				break;
			case 18u:
				Bets_.AddEntriesFrom(p1, _repeated_Bets_codec);
				break;
			case 24u:
				TodayBetJettonNums = p1.ReadInt32();
				break;
			case 32u:
				TodayBuyJettonNums = p1.ReadInt32();
				break;
			}
		}
	}
}
