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
	public SBSectHuanShouTakeResourcePointAck(SBSectHuanShouTakeResourcePointAck p1)
		: this()
	{
		Result_ = p1.Result_;
		Rewards_ = p1.Rewards_.Clone();
		NewProduceStartTs_ = p1.NewProduceStartTs_;
		NewProduceStartTsInfos_ = p1.NewProduceStartTsInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouTakeResourcePointAck Clone()
	{
		return new SBSectHuanShouTakeResourcePointAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SBSectHuanShouTakeResourcePointAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectHuanShouTakeResourcePointAck p1)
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
		if (!Rewards_.Equals(p1.Rewards_))
		{
			return false;
		}
		if (NewProduceStartTs != p1.NewProduceStartTs)
		{
			return false;
		}
		if (!NewProduceStartTsInfos_.Equals(p1.NewProduceStartTsInfos_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		Rewards_.WriteTo(p1, _repeated_Rewards_codec);
		if (NewProduceStartTs != 0L)
		{
			p1.WriteRawTag(32);
			p1.WriteInt64(NewProduceStartTs);
		}
		NewProduceStartTsInfos_.WriteTo(p1, _repeated_NewProduceStartTsInfos_codec);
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
	public void MergeFrom(SBSectHuanShouTakeResourcePointAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			Rewards_.Add(p1.Rewards_);
			if (p1.NewProduceStartTs != 0L)
			{
				NewProduceStartTs = p1.NewProduceStartTs;
			}
			NewProduceStartTsInfos_.Add(p1.NewProduceStartTsInfos_);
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
			case 26u:
				Rewards_.AddEntriesFrom(p1, _repeated_Rewards_codec);
				break;
			case 32u:
				NewProduceStartTs = p1.ReadInt64();
				break;
			case 42u:
				NewProduceStartTsInfos_.AddEntriesFrom(p1, _repeated_NewProduceStartTsInfos_codec);
				break;
			}
		}
	}
}
