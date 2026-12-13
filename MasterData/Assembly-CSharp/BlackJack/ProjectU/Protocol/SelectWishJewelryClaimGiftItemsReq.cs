using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SelectWishJewelryClaimGiftItemsReq : IMessage<SelectWishJewelryClaimGiftItemsReq>, IMessage, IEquatable<SelectWishJewelryClaimGiftItemsReq>, IDeepCloneable<SelectWishJewelryClaimGiftItemsReq>
{
	private static readonly MessageParser<SelectWishJewelryClaimGiftItemsReq> _parser = new MessageParser<SelectWishJewelryClaimGiftItemsReq>(() => new SelectWishJewelryClaimGiftItemsReq());

	private UnknownFieldSet _unknownFields;

	public const int InstanceIdFieldNumber = 2;

	private ulong InstanceId_;

	[DebuggerNonUserCode]
	public static MessageParser<SelectWishJewelryClaimGiftItemsReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelectWishJewelryReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public SelectWishJewelryClaimGiftItemsReq()
	{
	}

	[DebuggerNonUserCode]
	public SelectWishJewelryClaimGiftItemsReq(SelectWishJewelryClaimGiftItemsReq _1)
		: this()
	{
		InstanceId_ = _1.InstanceId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SelectWishJewelryClaimGiftItemsReq Clone()
	{
		return new SelectWishJewelryClaimGiftItemsReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SelectWishJewelryClaimGiftItemsReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SelectWishJewelryClaimGiftItemsReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (InstanceId != _1.InstanceId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (InstanceId != 0L)
		{
			num ^= InstanceId.GetHashCode();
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
		if (InstanceId != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteUInt64(InstanceId);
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
		if (InstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(InstanceId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SelectWishJewelryClaimGiftItemsReq _1)
	{
		if (_1 != null)
		{
			if (_1.InstanceId != 0L)
			{
				InstanceId = _1.InstanceId;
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
			if (num != 16)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				InstanceId = _1.ReadUInt64();
			}
		}
	}
}
