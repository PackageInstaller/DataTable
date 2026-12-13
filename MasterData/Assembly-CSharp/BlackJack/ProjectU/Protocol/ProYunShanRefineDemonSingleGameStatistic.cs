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
	public ProYunShanRefineDemonSingleGameStatistic(ProYunShanRefineDemonSingleGameStatistic _1)
		: this()
	{
		Score_ = _1.Score_;
		CompleteFixOrders_ = _1.CompleteFixOrders_.Clone();
		RandomOrderCount_ = _1.RandomOrderCount_;
		BonusOrderCount_ = _1.BonusOrderCount_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProYunShanRefineDemonSingleGameStatistic Clone()
	{
		return new ProYunShanRefineDemonSingleGameStatistic(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProYunShanRefineDemonSingleGameStatistic);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProYunShanRefineDemonSingleGameStatistic _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Score != _1.Score)
		{
			return false;
		}
		if (!CompleteFixOrders_.Equals(_1.CompleteFixOrders_))
		{
			return false;
		}
		if (RandomOrderCount != _1.RandomOrderCount)
		{
			return false;
		}
		if (BonusOrderCount != _1.BonusOrderCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Score != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Score);
		}
		CompleteFixOrders_.WriteTo(_1, _repeated_CompleteFixOrders_codec);
		if (RandomOrderCount != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(RandomOrderCount);
		}
		if (BonusOrderCount != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(BonusOrderCount);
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
	public void MergeFrom(ProYunShanRefineDemonSingleGameStatistic _1)
	{
		if (_1 != null)
		{
			if (_1.Score != 0)
			{
				Score = _1.Score;
			}
			CompleteFixOrders_.Add(_1.CompleteFixOrders_);
			if (_1.RandomOrderCount != 0)
			{
				RandomOrderCount = _1.RandomOrderCount;
			}
			if (_1.BonusOrderCount != 0)
			{
				BonusOrderCount = _1.BonusOrderCount;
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
				Score = _1.ReadInt32();
				break;
			case 16u:
			case 18u:
				CompleteFixOrders_.AddEntriesFrom(_1, _repeated_CompleteFixOrders_codec);
				break;
			case 24u:
				RandomOrderCount = _1.ReadInt32();
				break;
			case 32u:
				BonusOrderCount = _1.ReadInt32();
				break;
			}
		}
	}
}
