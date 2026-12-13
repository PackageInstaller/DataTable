using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SelectCardStatisticsNtf : IMessage<SelectCardStatisticsNtf>, IMessage, IEquatable<SelectCardStatisticsNtf>, IDeepCloneable<SelectCardStatisticsNtf>
{
	private static readonly MessageParser<SelectCardStatisticsNtf> _parser = new MessageParser<SelectCardStatisticsNtf>(() => new SelectCardStatisticsNtf());

	private UnknownFieldSet _unknownFields;

	public const int StartIndexFieldNumber = 1;

	private int StartIndex_;

	public const int StatisticsFieldNumber = 2;

	private static readonly FieldCodec<ProSelectedPoolStatistics> _repeated_Statistics_codec = FieldCodec.ForMessage(18u, ProSelectedPoolStatistics.Parser);

	private readonly RepeatedField<ProSelectedPoolStatistics> Statistics_ = new RepeatedField<ProSelectedPoolStatistics>();

	public const int UnitsFieldNumber = 3;

	private static readonly FieldCodec<ProSelectedCardUnit> _repeated_Units_codec = FieldCodec.ForMessage(26u, ProSelectedCardUnit.Parser);

	private readonly RepeatedField<ProSelectedCardUnit> Units_ = new RepeatedField<ProSelectedCardUnit>();

	[DebuggerNonUserCode]
	public static MessageParser<SelectCardStatisticsNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelectCardReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int StartIndex
	{
		get
		{
			return StartIndex_;
		}
		set
		{
			StartIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProSelectedPoolStatistics> Statistics => Statistics_;

	[DebuggerNonUserCode]
	public RepeatedField<ProSelectedCardUnit> Units => Units_;

	[DebuggerNonUserCode]
	public SelectCardStatisticsNtf()
	{
	}

	[DebuggerNonUserCode]
	public SelectCardStatisticsNtf(SelectCardStatisticsNtf _1)
		: this()
	{
		StartIndex_ = _1.StartIndex_;
		Statistics_ = _1.Statistics_.Clone();
		Units_ = _1.Units_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SelectCardStatisticsNtf Clone()
	{
		return new SelectCardStatisticsNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SelectCardStatisticsNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(SelectCardStatisticsNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (StartIndex != _1.StartIndex)
		{
			return false;
		}
		if (!Statistics_.Equals(_1.Statistics_))
		{
			return false;
		}
		if (!Units_.Equals(_1.Units_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (StartIndex != 0)
		{
			num ^= StartIndex.GetHashCode();
		}
		num ^= Statistics_.GetHashCode();
		num ^= Units_.GetHashCode();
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
		if (StartIndex != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(StartIndex);
		}
		Statistics_.WriteTo(_1, _repeated_Statistics_codec);
		Units_.WriteTo(_1, _repeated_Units_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (StartIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartIndex);
		}
		num += Statistics_.CalculateSize(_repeated_Statistics_codec);
		num += Units_.CalculateSize(_repeated_Units_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SelectCardStatisticsNtf _1)
	{
		if (_1 != null)
		{
			if (_1.StartIndex != 0)
			{
				StartIndex = _1.StartIndex;
			}
			Statistics_.Add(_1.Statistics_);
			Units_.Add(_1.Units_);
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
				StartIndex = _1.ReadInt32();
				break;
			case 18u:
				Statistics_.AddEntriesFrom(_1, _repeated_Statistics_codec);
				break;
			case 26u:
				Units_.AddEntriesFrom(_1, _repeated_Units_codec);
				break;
			}
		}
	}
}
