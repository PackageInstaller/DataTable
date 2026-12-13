using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PeakArenaBattleReportBasicDataGetAck : IMessage<PeakArenaBattleReportBasicDataGetAck>, IMessage, IEquatable<PeakArenaBattleReportBasicDataGetAck>, IDeepCloneable<PeakArenaBattleReportBasicDataGetAck>
{
	private static readonly MessageParser<PeakArenaBattleReportBasicDataGetAck> _parser = new MessageParser<PeakArenaBattleReportBasicDataGetAck>(() => new PeakArenaBattleReportBasicDataGetAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int ReportsFieldNumber = 2;

	private static readonly FieldCodec<ProPeakArenaBattleReportInfo> _repeated_Reports_codec = FieldCodec.ForMessage(18u, ProPeakArenaBattleReportInfo.Parser);

	private readonly RepeatedField<ProPeakArenaBattleReportInfo> Reports_ = new RepeatedField<ProPeakArenaBattleReportInfo>();

	public const int NextBattleReportIndexFieldNumber = 3;

	private int NextBattleReportIndex_;

	[DebuggerNonUserCode]
	public static MessageParser<PeakArenaBattleReportBasicDataGetAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(29);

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
	public RepeatedField<ProPeakArenaBattleReportInfo> Reports => Reports_;

	[DebuggerNonUserCode]
	public int NextBattleReportIndex
	{
		get
		{
			return NextBattleReportIndex_;
		}
		set
		{
			NextBattleReportIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PeakArenaBattleReportBasicDataGetAck()
	{
	}

	[DebuggerNonUserCode]
	public PeakArenaBattleReportBasicDataGetAck(PeakArenaBattleReportBasicDataGetAck _1)
		: this()
	{
		Result_ = _1.Result_;
		Reports_ = _1.Reports_.Clone();
		NextBattleReportIndex_ = _1.NextBattleReportIndex_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaBattleReportBasicDataGetAck Clone()
	{
		return new PeakArenaBattleReportBasicDataGetAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PeakArenaBattleReportBasicDataGetAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaBattleReportBasicDataGetAck _1)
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
		if (!Reports_.Equals(_1.Reports_))
		{
			return false;
		}
		if (NextBattleReportIndex != _1.NextBattleReportIndex)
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
		num ^= Reports_.GetHashCode();
		if (NextBattleReportIndex != 0)
		{
			num ^= NextBattleReportIndex.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		Reports_.WriteTo(_1, _repeated_Reports_codec);
		if (NextBattleReportIndex != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(NextBattleReportIndex);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		num += Reports_.CalculateSize(_repeated_Reports_codec);
		if (NextBattleReportIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NextBattleReportIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PeakArenaBattleReportBasicDataGetAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			Reports_.Add(_1.Reports_);
			if (_1.NextBattleReportIndex != 0)
			{
				NextBattleReportIndex = _1.NextBattleReportIndex;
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
				Result = _1.ReadInt32();
				break;
			case 18u:
				Reports_.AddEntriesFrom(_1, _repeated_Reports_codec);
				break;
			case 24u:
				NextBattleReportIndex = _1.ReadInt32();
				break;
			}
		}
	}
}
