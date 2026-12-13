using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SelectWishJewelryClaimGiftItemsAck : IMessage<SelectWishJewelryClaimGiftItemsAck>, IMessage, IEquatable<SelectWishJewelryClaimGiftItemsAck>, IDeepCloneable<SelectWishJewelryClaimGiftItemsAck>
{
	private static readonly MessageParser<SelectWishJewelryClaimGiftItemsAck> _parser = new MessageParser<SelectWishJewelryClaimGiftItemsAck>(() => new SelectWishJewelryClaimGiftItemsAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int InstanceIdFieldNumber = 2;

	private ulong InstanceId_;

	public const int ItemsFieldNumber = 3;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Items_codec = FieldCodec.ForMessage(26u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Items_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<SelectWishJewelryClaimGiftItemsAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelectWishJewelryReflection.Descriptor.MessageTypes.get_Item(8);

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
	public ulong InstanceId
	{
		get
		{
			return InstanceId_;
		}
		set
		{
			InstanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> Items => Items_;

	[DebuggerNonUserCode]
	public SelectWishJewelryClaimGiftItemsAck()
	{
	}

	[DebuggerNonUserCode]
	public SelectWishJewelryClaimGiftItemsAck(SelectWishJewelryClaimGiftItemsAck _1)
		: this()
	{
		Result_ = _1.Result_;
		InstanceId_ = _1.InstanceId_;
		Items_ = _1.Items_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SelectWishJewelryClaimGiftItemsAck Clone()
	{
		return new SelectWishJewelryClaimGiftItemsAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SelectWishJewelryClaimGiftItemsAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SelectWishJewelryClaimGiftItemsAck _1)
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
		if (InstanceId != _1.InstanceId)
		{
			return false;
		}
		if (!Items_.Equals(_1.Items_))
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
		if (InstanceId != 0L)
		{
			num ^= InstanceId.GetHashCode();
		}
		num ^= Items_.GetHashCode();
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
		if (InstanceId != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteUInt64(InstanceId);
		}
		Items_.WriteTo(_1, _repeated_Items_codec);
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
		if (InstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(InstanceId);
		}
		num += Items_.CalculateSize(_repeated_Items_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SelectWishJewelryClaimGiftItemsAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.InstanceId != 0L)
			{
				InstanceId = _1.InstanceId;
			}
			Items_.Add(_1.Items_);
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
				InstanceId = _1.ReadUInt64();
				break;
			case 26u:
				Items_.AddEntriesFrom(_1, _repeated_Items_codec);
				break;
			}
		}
	}
}
