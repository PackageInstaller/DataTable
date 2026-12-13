using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProYunShanRefineDemonInfo : IMessage<ProYunShanRefineDemonInfo>, IMessage, IEquatable<ProYunShanRefineDemonInfo>, IDeepCloneable<ProYunShanRefineDemonInfo>
{
	private static readonly MessageParser<ProYunShanRefineDemonInfo> _parser = new MessageParser<ProYunShanRefineDemonInfo>(() => new ProYunShanRefineDemonInfo());

	private UnknownFieldSet _unknownFields;

	public const int BestRecordScoreFieldNumber = 1;

	private int BestRecordScore_;

	public const int CompletedFixOrdersFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_CompletedFixOrders_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> CompletedFixOrders_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProYunShanRefineDemonInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => YunShanReflection.Descriptor.MessageTypes.get_Item(27);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int BestRecordScore
	{
		get
		{
			return BestRecordScore_;
		}
		set
		{
			BestRecordScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CompletedFixOrders => CompletedFixOrders_;

	[DebuggerNonUserCode]
	public ProYunShanRefineDemonInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProYunShanRefineDemonInfo(ProYunShanRefineDemonInfo _1)
		: this()
	{
		BestRecordScore_ = _1.BestRecordScore_;
		CompletedFixOrders_ = _1.CompletedFixOrders_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProYunShanRefineDemonInfo Clone()
	{
		return new ProYunShanRefineDemonInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProYunShanRefineDemonInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProYunShanRefineDemonInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (BestRecordScore != _1.BestRecordScore)
		{
			return false;
		}
		if (!CompletedFixOrders_.Equals(_1.CompletedFixOrders_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BestRecordScore != 0)
		{
			num ^= BestRecordScore.GetHashCode();
		}
		num ^= CompletedFixOrders_.GetHashCode();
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
		if (BestRecordScore != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(BestRecordScore);
		}
		CompletedFixOrders_.WriteTo(_1, _repeated_CompletedFixOrders_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BestRecordScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BestRecordScore);
		}
		num += CompletedFixOrders_.CalculateSize(_repeated_CompletedFixOrders_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProYunShanRefineDemonInfo _1)
	{
		if (_1 != null)
		{
			if (_1.BestRecordScore != 0)
			{
				BestRecordScore = _1.BestRecordScore;
			}
			CompletedFixOrders_.Add(_1.CompletedFixOrders_);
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
				BestRecordScore = _1.ReadInt32();
				break;
			case 16u:
			case 18u:
				CompletedFixOrders_.AddEntriesFrom(_1, _repeated_CompletedFixOrders_codec);
				break;
			}
		}
	}
}
