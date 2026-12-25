using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProYunShanRefineDemonSingleGameStatistic : IMessage<ProYunShanRefineDemonSingleGameStatistic>, IMessage, IEquatable<ProYunShanRefineDemonSingleGameStatistic>, IDeepCloneable<ProYunShanRefineDemonSingleGameStatistic>
{
	private static readonly MessageParser<ProYunShanRefineDemonSingleGameStatistic> _parser = new MessageParser<ProYunShanRefineDemonSingleGameStatistic>(() => new ProYunShanRefineDemonSingleGameStatistic());

	private UnknownFieldSet _unknownFields;

	public const int ScoreFieldNumber = 1;

	private int Score_;

	public const int CompleteFixOrdersFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_CompleteFixOrders_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> CompleteFixOrders_ = new RepeatedField<int>();

	public const int RandomOrderCountFieldNumber = 3;

	private int RandomOrderCount_;

	public const int BonusOrderCountFieldNumber = 4;

	private int BonusOrderCount_;

	[DebuggerNonUserCode]
	public static MessageParser<ProYunShanRefineDemonSingleGameStatistic> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => YunShanReflection.Descriptor.MessageTypes.get_Item(28);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Score
	{
		get
		{
			return Score_;
		}
		set
		{
			Score_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CompleteFixOrders => CompleteFixOrders_;

	[DebuggerNonUserCode]
	public int RandomOrderCount
	{
		get
		{
			return RandomOrderCount_;
		}
		set
		{
			RandomOrderCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BonusOrderCount
	{
		get
		{
			return BonusOrderCount_;
		}
		set
		{
			BonusOrderCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProYunShanRefineDemonSingleGameStatistic()
	{
	}

	[DebuggerNonUserCode]
	public ProYunShanRefineDemonSingleGameStatistic(ProYunShanRefineDemonSingleGameStatistic p1)
		: this()
	{
		Score_ = p1.Score_;
		CompleteFixOrders_ = p1.CompleteFixOrders_.Clone();
		RandomOrderCount_ = p1.RandomOrderCount_;
		BonusOrderCount_ = p1.BonusOrderCount_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProYunShanRefineDemonSingleGameStatistic Clone()
	{
		return new ProYunShanRefineDemonSingleGameStatistic(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProYunShanRefineDemonSingleGameStatistic);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProYunShanRefineDemonSingleGameStatistic p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Score != p1.Score)
		{
			return false;
		}
		if (!CompleteFixOrders_.Equals(p1.CompleteFixOrders_))
		{
			return false;
		}
		if (RandomOrderCount != p1.RandomOrderCount)
		{
			return false;
		}
		if (BonusOrderCount != p1.BonusOrderCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		num ^= CompleteFixOrders_.GetHashCode();
		if (RandomOrderCount != 0)
		{
			num ^= RandomOrderCount.GetHashCode();
		}
		if (BonusOrderCount != 0)
		{
			num ^= BonusOrderCount.GetHashCode();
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
		if (Score != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Score);
		}
		CompleteFixOrders_.WriteTo(p1, _repeated_CompleteFixOrders_codec);
		if (RandomOrderCount != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(RandomOrderCount);
		}
		if (BonusOrderCount != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(BonusOrderCount);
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
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		num += CompleteFixOrders_.CalculateSize(_repeated_CompleteFixOrders_codec);
		if (RandomOrderCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RandomOrderCount);
		}
		if (BonusOrderCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BonusOrderCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProYunShanRefineDemonSingleGameStatistic p1)
	{
		if (p1 != null)
		{
			if (p1.Score != 0)
			{
				Score = p1.Score;
			}
			CompleteFixOrders_.Add(p1.CompleteFixOrders_);
			if (p1.RandomOrderCount != 0)
			{
				RandomOrderCount = p1.RandomOrderCount;
			}
			if (p1.BonusOrderCount != 0)
			{
				BonusOrderCount = p1.BonusOrderCount;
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
				Score = p1.ReadInt32();
				break;
			case 16u:
			case 18u:
				CompleteFixOrders_.AddEntriesFrom(p1, _repeated_CompleteFixOrders_codec);
				break;
			case 24u:
				RandomOrderCount = p1.ReadInt32();
				break;
			case 32u:
				BonusOrderCount = p1.ReadInt32();
				break;
			}
		}
	}
}
