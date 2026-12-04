using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class CampStatistic : IMessage<CampStatistic>, IMessage, IEquatable<CampStatistic>, IDeepCloneable<CampStatistic>
{
	private static readonly MessageParser<CampStatistic> _parser = new MessageParser<CampStatistic>(() => new CampStatistic());

	private UnknownFieldSet _unknownFields;

	public const int StatisticFieldNumber = 1;

	private static readonly MapField<int, long>.Codec _map_statistic_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 10u);

	private readonly MapField<int, long> statistic_ = new MapField<int, long>();

	[DebuggerNonUserCode]
	public static MessageParser<CampStatistic> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(14);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<int, long> Statistic => statistic_;

	[DebuggerNonUserCode]
	public CampStatistic()
	{
	}

	[DebuggerNonUserCode]
	public CampStatistic(CampStatistic other)
		: this()
	{
		statistic_ = other.statistic_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CampStatistic Clone()
	{
		return new CampStatistic(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CampStatistic);
	}

	[DebuggerNonUserCode]
	public bool Equals(CampStatistic other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!Statistic.Equals(other.Statistic))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= Statistic.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		statistic_.WriteTo(output, _map_statistic_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += statistic_.CalculateSize(_map_statistic_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CampStatistic other)
	{
		if (other != null)
		{
			statistic_.Add(other.statistic_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				statistic_.AddEntriesFrom(input, _map_statistic_codec);
			}
		}
	}
}
