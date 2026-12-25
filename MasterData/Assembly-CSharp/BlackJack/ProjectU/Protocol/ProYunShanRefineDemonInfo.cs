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
	public ProYunShanRefineDemonInfo(ProYunShanRefineDemonInfo p1)
		: this()
	{
		BestRecordScore_ = p1.BestRecordScore_;
		CompletedFixOrders_ = p1.CompletedFixOrders_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProYunShanRefineDemonInfo Clone()
	{
		return new ProYunShanRefineDemonInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProYunShanRefineDemonInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProYunShanRefineDemonInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (BestRecordScore != p1.BestRecordScore)
		{
			return false;
		}
		if (!CompletedFixOrders_.Equals(p1.CompletedFixOrders_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (BestRecordScore != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(BestRecordScore);
		}
		CompletedFixOrders_.WriteTo(p1, _repeated_CompletedFixOrders_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProYunShanRefineDemonInfo p1)
	{
		if (p1 != null)
		{
			if (p1.BestRecordScore != 0)
			{
				BestRecordScore = p1.BestRecordScore;
			}
			CompletedFixOrders_.Add(p1.CompletedFixOrders_);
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
				BestRecordScore = p1.ReadInt32();
				break;
			case 16u:
			case 18u:
				CompletedFixOrders_.AddEntriesFrom(p1, _repeated_CompletedFixOrders_codec);
				break;
			}
		}
	}
}
