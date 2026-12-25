using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PeakArenaAllSeasonChampionsAck : IMessage<PeakArenaAllSeasonChampionsAck>, IMessage, IEquatable<PeakArenaAllSeasonChampionsAck>, IDeepCloneable<PeakArenaAllSeasonChampionsAck>
{
	private static readonly MessageParser<PeakArenaAllSeasonChampionsAck> _parser = new MessageParser<PeakArenaAllSeasonChampionsAck>(() => new PeakArenaAllSeasonChampionsAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int ChampionsFieldNumber = 2;

	private static readonly FieldCodec<ProPeakArenaSeasonChampionInfo> _repeated_Champions_codec = FieldCodec.ForMessage(18u, ProPeakArenaSeasonChampionInfo.Parser);

	private readonly RepeatedField<ProPeakArenaSeasonChampionInfo> Champions_ = new RepeatedField<ProPeakArenaSeasonChampionInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<PeakArenaAllSeasonChampionsAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(86);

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
	public RepeatedField<ProPeakArenaSeasonChampionInfo> Champions => Champions_;

	[DebuggerNonUserCode]
	public PeakArenaAllSeasonChampionsAck()
	{
	}

	[DebuggerNonUserCode]
	public PeakArenaAllSeasonChampionsAck(PeakArenaAllSeasonChampionsAck p1)
		: this()
	{
		Result_ = p1.Result_;
		Champions_ = p1.Champions_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaAllSeasonChampionsAck Clone()
	{
		return new PeakArenaAllSeasonChampionsAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PeakArenaAllSeasonChampionsAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaAllSeasonChampionsAck p1)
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
		if (!Champions_.Equals(p1.Champions_))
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
		num ^= Champions_.GetHashCode();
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
		Champions_.WriteTo(p1, _repeated_Champions_codec);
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
		num += Champions_.CalculateSize(_repeated_Champions_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PeakArenaAllSeasonChampionsAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			Champions_.Add(p1.Champions_);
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
				Champions_.AddEntriesFrom(p1, _repeated_Champions_codec);
				break;
			}
		}
	}
}
