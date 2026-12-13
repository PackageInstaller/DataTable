using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TearlessGateLevelStoreExchangeItemAck : IMessage<TearlessGateLevelStoreExchangeItemAck>, IMessage, IEquatable<TearlessGateLevelStoreExchangeItemAck>, IDeepCloneable<TearlessGateLevelStoreExchangeItemAck>
{
	private static readonly MessageParser<TearlessGateLevelStoreExchangeItemAck> _parser = new MessageParser<TearlessGateLevelStoreExchangeItemAck>(() => new TearlessGateLevelStoreExchangeItemAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int IdFieldNumber = 2;

	private int Id_;

	public const int CountFieldNumber = 3;

	private int Count_;

	public const int ExchangedItemsFieldNumber = 4;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_ExchangedItems_codec = FieldCodec.ForMessage(34u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> ExchangedItems_ = new RepeatedField<ProBagItemInfo>();

	public const int ResultInfosFieldNumber = 5;

	private static readonly FieldCodec<ProTearlessGateCommonResultInfo> _repeated_ResultInfos_codec = FieldCodec.ForMessage(42u, ProTearlessGateCommonResultInfo.Parser);

	private readonly RepeatedField<ProTearlessGateCommonResultInfo> ResultInfos_ = new RepeatedField<ProTearlessGateCommonResultInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<TearlessGateLevelStoreExchangeItemAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TearlessGateReflection.Descriptor.MessageTypes.get_Item(61);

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
	public int Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Count
	{
		get
		{
			return Count_;
		}
		set
		{
			Count_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> ExchangedItems => ExchangedItems_;

	[DebuggerNonUserCode]
	public RepeatedField<ProTearlessGateCommonResultInfo> ResultInfos => ResultInfos_;

	[DebuggerNonUserCode]
	public TearlessGateLevelStoreExchangeItemAck()
	{
	}

	[DebuggerNonUserCode]
	public TearlessGateLevelStoreExchangeItemAck(TearlessGateLevelStoreExchangeItemAck _1)
		: this()
	{
		Result_ = _1.Result_;
		Id_ = _1.Id_;
		Count_ = _1.Count_;
		ExchangedItems_ = _1.ExchangedItems_.Clone();
		ResultInfos_ = _1.ResultInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TearlessGateLevelStoreExchangeItemAck Clone()
	{
		return new TearlessGateLevelStoreExchangeItemAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as TearlessGateLevelStoreExchangeItemAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(TearlessGateLevelStoreExchangeItemAck _1)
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
		if (Id != _1.Id)
		{
			return false;
		}
		if (Count != _1.Count)
		{
			return false;
		}
		if (!ExchangedItems_.Equals(_1.ExchangedItems_))
		{
			return false;
		}
		if (!ResultInfos_.Equals(_1.ResultInfos_))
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
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (Count != 0)
		{
			num ^= Count.GetHashCode();
		}
		num ^= ExchangedItems_.GetHashCode();
		num ^= ResultInfos_.GetHashCode();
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
		if (Id != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Id);
		}
		if (Count != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Count);
		}
		ExchangedItems_.WriteTo(_1, _repeated_ExchangedItems_codec);
		ResultInfos_.WriteTo(_1, _repeated_ResultInfos_codec);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (Count != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Count);
		}
		num += ExchangedItems_.CalculateSize(_repeated_ExchangedItems_codec);
		num += ResultInfos_.CalculateSize(_repeated_ResultInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TearlessGateLevelStoreExchangeItemAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.Id != 0)
			{
				Id = _1.Id;
			}
			if (_1.Count != 0)
			{
				Count = _1.Count;
			}
			ExchangedItems_.Add(_1.ExchangedItems_);
			ResultInfos_.Add(_1.ResultInfos_);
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
			case 16u:
				Id = _1.ReadInt32();
				break;
			case 24u:
				Count = _1.ReadInt32();
				break;
			case 34u:
				ExchangedItems_.AddEntriesFrom(_1, _repeated_ExchangedItems_codec);
				break;
			case 42u:
				ResultInfos_.AddEntriesFrom(_1, _repeated_ResultInfos_codec);
				break;
			}
		}
	}
}
