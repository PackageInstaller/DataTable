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
	public SelectCardStatisticsNtf(SelectCardStatisticsNtf p1)
		: this()
	{
		StartIndex_ = p1.StartIndex_;
		Statistics_ = p1.Statistics_.Clone();
		Units_ = p1.Units_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SelectCardStatisticsNtf Clone()
	{
		return new SelectCardStatisticsNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SelectCardStatisticsNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(SelectCardStatisticsNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (StartIndex != p1.StartIndex)
		{
			return false;
		}
		if (!Statistics_.Equals(p1.Statistics_))
		{
			return false;
		}
		if (!Units_.Equals(p1.Units_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (StartIndex != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(StartIndex);
		}
		Statistics_.WriteTo(p1, _repeated_Statistics_codec);
		Units_.WriteTo(p1, _repeated_Units_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(SelectCardStatisticsNtf p1)
	{
		if (p1 != null)
		{
			if (p1.StartIndex != 0)
			{
				StartIndex = p1.StartIndex;
			}
			Statistics_.Add(p1.Statistics_);
			Units_.Add(p1.Units_);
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
				StartIndex = p1.ReadInt32();
				break;
			case 18u:
				Statistics_.AddEntriesFrom(p1, _repeated_Statistics_codec);
				break;
			case 26u:
				Units_.AddEntriesFrom(p1, _repeated_Units_codec);
				break;
			}
		}
	}
}
