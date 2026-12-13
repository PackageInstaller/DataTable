using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProExchangeStoreInfo : IMessage<ProExchangeStoreInfo>, IMessage, IEquatable<ProExchangeStoreInfo>, IDeepCloneable<ProExchangeStoreInfo>
{
	private static readonly MessageParser<ProExchangeStoreInfo> _parser = new MessageParser<ProExchangeStoreInfo>(() => new ProExchangeStoreInfo());

	private UnknownFieldSet _unknownFields;

	public const int StoreIdFieldNumber = 1;

	private int StoreId_;

	public const int ExchangeStoreItemsFieldNumber = 2;

	private static readonly FieldCodec<ProExchangeStoreItemInfo> _repeated_ExchangeStoreItems_codec = FieldCodec.ForMessage(18u, ProExchangeStoreItemInfo.Parser);

	private readonly RepeatedField<ProExchangeStoreItemInfo> ExchangeStoreItems_ = new RepeatedField<ProExchangeStoreItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProExchangeStoreInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(197);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int StoreId
	{
		get
		{
			return StoreId_;
		}
		set
		{
			StoreId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProExchangeStoreItemInfo> ExchangeStoreItems => ExchangeStoreItems_;

	[DebuggerNonUserCode]
	public ProExchangeStoreInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProExchangeStoreInfo(ProExchangeStoreInfo _1)
		: this()
	{
		StoreId_ = _1.StoreId_;
		ExchangeStoreItems_ = _1.ExchangeStoreItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProExchangeStoreInfo Clone()
	{
		return new ProExchangeStoreInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProExchangeStoreInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProExchangeStoreInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (StoreId != _1.StoreId)
		{
			return false;
		}
		if (!ExchangeStoreItems_.Equals(_1.ExchangeStoreItems_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (StoreId != 0)
		{
			num ^= StoreId.GetHashCode();
		}
		num ^= ExchangeStoreItems_.GetHashCode();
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
		if (StoreId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(StoreId);
		}
		ExchangeStoreItems_.WriteTo(_1, _repeated_ExchangeStoreItems_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (StoreId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StoreId);
		}
		num += ExchangeStoreItems_.CalculateSize(_repeated_ExchangeStoreItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProExchangeStoreInfo _1)
	{
		if (_1 != null)
		{
			if (_1.StoreId != 0)
			{
				StoreId = _1.StoreId;
			}
			ExchangeStoreItems_.Add(_1.ExchangeStoreItems_);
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
				StoreId = _1.ReadInt32();
				break;
			case 18u:
				ExchangeStoreItems_.AddEntriesFrom(_1, _repeated_ExchangeStoreItems_codec);
				break;
			}
		}
	}
}
