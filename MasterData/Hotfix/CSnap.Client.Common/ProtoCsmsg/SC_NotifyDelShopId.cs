using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_NotifyDelShopId : IMessage<SC_NotifyDelShopId>, IMessage, IEquatable<SC_NotifyDelShopId>, IDeepCloneable<SC_NotifyDelShopId>
{
	private static readonly MessageParser<SC_NotifyDelShopId> _parser = new MessageParser<SC_NotifyDelShopId>(() => new SC_NotifyDelShopId());

	private UnknownFieldSet _unknownFields;

	public const int ShopIdFieldNumber = 1;

	private uint shopId_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_NotifyDelShopId> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ShopReflection.Descriptor.MessageTypes.get_Item(13);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint ShopId
	{
		get
		{
			return shopId_;
		}
		set
		{
			shopId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_NotifyDelShopId()
	{
	}

	[DebuggerNonUserCode]
	public SC_NotifyDelShopId(SC_NotifyDelShopId other)
		: this()
	{
		shopId_ = other.shopId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_NotifyDelShopId Clone()
	{
		return new SC_NotifyDelShopId(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_NotifyDelShopId);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_NotifyDelShopId other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ShopId != other.ShopId)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ShopId != 0)
		{
			num ^= ShopId.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		if (ShopId != 0)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(ShopId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ShopId != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ShopId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_NotifyDelShopId other)
	{
		if (other != null)
		{
			if (other.ShopId != 0)
			{
				ShopId = other.ShopId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				ShopId = input.ReadUInt32();
			}
		}
	}
}
