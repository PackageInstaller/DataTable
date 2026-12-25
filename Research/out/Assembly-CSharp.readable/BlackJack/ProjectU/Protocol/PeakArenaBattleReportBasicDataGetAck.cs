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
	public PeakArenaBattleReportBasicDataGetAck(PeakArenaBattleReportBasicDataGetAck p1)
		: this()
	{
		Result_ = p1.Result_;
		Reports_ = p1.Reports_.Clone();
		NextBattleReportIndex_ = p1.NextBattleReportIndex_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaBattleReportBasicDataGetAck Clone()
	{
		return new PeakArenaBattleReportBasicDataGetAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PeakArenaBattleReportBasicDataGetAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaBattleReportBasicDataGetAck p1)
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
		if (!Reports_.Equals(p1.Reports_))
		{
			return false;
		}
		if (NextBattleReportIndex != p1.NextBattleReportIndex)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		Reports_.WriteTo(p1, _repeated_Reports_codec);
		if (NextBattleReportIndex != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(NextBattleReportIndex);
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
	public void MergeFrom(PeakArenaBattleReportBasicDataGetAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			Reports_.Add(p1.Reports_);
			if (p1.NextBattleReportIndex != 0)
			{
				NextBattleReportIndex = p1.NextBattleReportIndex;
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
				Result = p1.ReadInt32();
				break;
			case 18u:
				Reports_.AddEntriesFrom(p1, _repeated_Reports_codec);
				break;
			case 24u:
				NextBattleReportIndex = p1.ReadInt32();
				break;
			}
		}
	}
}
