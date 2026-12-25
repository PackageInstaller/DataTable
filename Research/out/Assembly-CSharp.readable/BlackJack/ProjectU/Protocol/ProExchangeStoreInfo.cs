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
	public ProExchangeStoreInfo(ProExchangeStoreInfo p1)
		: this()
	{
		StoreId_ = p1.StoreId_;
		ExchangeStoreItems_ = p1.ExchangeStoreItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProExchangeStoreInfo Clone()
	{
		return new ProExchangeStoreInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProExchangeStoreInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProExchangeStoreInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (StoreId != p1.StoreId)
		{
			return false;
		}
		if (!ExchangeStoreItems_.Equals(p1.ExchangeStoreItems_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (StoreId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(StoreId);
		}
		ExchangeStoreItems_.WriteTo(p1, _repeated_ExchangeStoreItems_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProExchangeStoreInfo p1)
	{
		if (p1 != null)
		{
			if (p1.StoreId != 0)
			{
				StoreId = p1.StoreId;
			}
			ExchangeStoreItems_.Add(p1.ExchangeStoreItems_);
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
				StoreId = p1.ReadInt32();
				break;
			case 18u:
				ExchangeStoreItems_.AddEntriesFrom(p1, _repeated_ExchangeStoreItems_codec);
				break;
			}
		}
	}
}
