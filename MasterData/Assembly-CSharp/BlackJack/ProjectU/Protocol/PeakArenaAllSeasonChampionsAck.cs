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
	public PeakArenaAllSeasonChampionsAck(PeakArenaAllSeasonChampionsAck _1)
		: this()
	{
		Result_ = _1.Result_;
		Champions_ = _1.Champions_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaAllSeasonChampionsAck Clone()
	{
		return new PeakArenaAllSeasonChampionsAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PeakArenaAllSeasonChampionsAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaAllSeasonChampionsAck _1)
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
		if (!Champions_.Equals(_1.Champions_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		Champions_.WriteTo(_1, _repeated_Champions_codec);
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
		num += Champions_.CalculateSize(_repeated_Champions_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PeakArenaAllSeasonChampionsAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			Champions_.Add(_1.Champions_);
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
				Champions_.AddEntriesFrom(_1, _repeated_Champions_codec);
				break;
			}
		}
	}
}
