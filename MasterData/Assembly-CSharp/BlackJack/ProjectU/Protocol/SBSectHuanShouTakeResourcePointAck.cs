using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectHuanShouTakeResourcePointAck : IMessage<SBSectHuanShouTakeResourcePointAck>, IMessage, IEquatable<SBSectHuanShouTakeResourcePointAck>, IDeepCloneable<SBSectHuanShouTakeResourcePointAck>
{
	private static readonly MessageParser<SBSectHuanShouTakeResourcePointAck> _parser = new MessageParser<SBSectHuanShouTakeResourcePointAck>(() => new SBSectHuanShouTakeResourcePointAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int RewardsFieldNumber = 3;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Rewards_codec = FieldCodec.ForMessage(26u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Rewards_ = new RepeatedField<ProBagItemInfo>();

	public const int NewProduceStartTsFieldNumber = 4;

	private long NewProduceStartTs_;

	public const int NewProduceStartTsInfosFieldNumber = 5;

	private static readonly FieldCodec<ProInt2LongPair> _repeated_NewProduceStartTsInfos_codec = FieldCodec.ForMessage(42u, ProInt2LongPair.Parser);

	private readonly RepeatedField<ProInt2LongPair> NewProduceStartTsInfos_ = new RepeatedField<ProInt2LongPair>();

	[DebuggerNonUserCode]
	public static MessageParser<SBSectHuanShouTakeResourcePointAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SBSectHuanShouReflection.Descriptor.MessageTypes.get_Item(33);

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
	public RepeatedField<ProBagItemInfo> Rewards => Rewards_;

	[DebuggerNonUserCode]
	public long NewProduceStartTs
	{
		get
		{
			return NewProduceStartTs_;
		}
		set
		{
			NewProduceStartTs_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProInt2LongPair> NewProduceStartTsInfos => NewProduceStartTsInfos_;

	[DebuggerNonUserCode]
	public SBSectHuanShouTakeResourcePointAck()
	{
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouTakeResourcePointAck(SBSectHuanShouTakeResourcePointAck _1)
		: this()
	{
		Result_ = _1.Result_;
		Rewards_ = _1.Rewards_.Clone();
		NewProduceStartTs_ = _1.NewProduceStartTs_;
		NewProduceStartTsInfos_ = _1.NewProduceStartTsInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouTakeResourcePointAck Clone()
	{
		return new SBSectHuanShouTakeResourcePointAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SBSectHuanShouTakeResourcePointAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectHuanShouTakeResourcePointAck _1)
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
		if (!Rewards_.Equals(_1.Rewards_))
		{
			return false;
		}
		if (NewProduceStartTs != _1.NewProduceStartTs)
		{
			return false;
		}
		if (!NewProduceStartTsInfos_.Equals(_1.NewProduceStartTsInfos_))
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
		num ^= Rewards_.GetHashCode();
		if (NewProduceStartTs != 0L)
		{
			num ^= NewProduceStartTs.GetHashCode();
		}
		num ^= NewProduceStartTsInfos_.GetHashCode();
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
		Rewards_.WriteTo(_1, _repeated_Rewards_codec);
		if (NewProduceStartTs != 0L)
		{
			_1.WriteRawTag(32);
			_1.WriteInt64(NewProduceStartTs);
		}
		NewProduceStartTsInfos_.WriteTo(_1, _repeated_NewProduceStartTsInfos_codec);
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
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
		if (NewProduceStartTs != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NewProduceStartTs);
		}
		num += NewProduceStartTsInfos_.CalculateSize(_repeated_NewProduceStartTsInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSectHuanShouTakeResourcePointAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			Rewards_.Add(_1.Rewards_);
			if (_1.NewProduceStartTs != 0L)
			{
				NewProduceStartTs = _1.NewProduceStartTs;
			}
			NewProduceStartTsInfos_.Add(_1.NewProduceStartTsInfos_);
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
			case 26u:
				Rewards_.AddEntriesFrom(_1, _repeated_Rewards_codec);
				break;
			case 32u:
				NewProduceStartTs = _1.ReadInt64();
				break;
			case 42u:
				NewProduceStartTsInfos_.AddEntriesFrom(_1, _repeated_NewProduceStartTsInfos_codec);
				break;
			}
		}
	}
}
