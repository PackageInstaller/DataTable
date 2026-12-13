using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GiftStoreItemBuyReq : IMessage<GiftStoreItemBuyReq>, IMessage, IEquatable<GiftStoreItemBuyReq>, IDeepCloneable<GiftStoreItemBuyReq>
{
	private static readonly MessageParser<GiftStoreItemBuyReq> _parser = new MessageParser<GiftStoreItemBuyReq>(() => new GiftStoreItemBuyReq());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int Id_;

	public const int CustomParamsFieldNumber = 2;

	private string CustomParams_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<GiftStoreItemBuyReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GiftStoreReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public string CustomParams
	{
		get
		{
			return CustomParams_;
		}
		set
		{
			CustomParams_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public GiftStoreItemBuyReq()
	{
	}

	[DebuggerNonUserCode]
	public GiftStoreItemBuyReq(GiftStoreItemBuyReq _1)
		: this()
	{
		Id_ = _1.Id_;
		CustomParams_ = _1.CustomParams_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GiftStoreItemBuyReq Clone()
	{
		return new GiftStoreItemBuyReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GiftStoreItemBuyReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GiftStoreItemBuyReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Id != _1.Id)
		{
			return false;
		}
		if (CustomParams != _1.CustomParams)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (CustomParams.Length != 0)
		{
			num ^= CustomParams.GetHashCode();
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
		if (Id != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Id);
		}
		if (CustomParams.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(CustomParams);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (CustomParams.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CustomParams);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GiftStoreItemBuyReq _1)
	{
		if (_1 != null)
		{
			if (_1.Id != 0)
			{
				Id = _1.Id;
			}
			if (_1.CustomParams.Length != 0)
			{
				CustomParams = _1.CustomParams;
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				Id = _1.ReadInt32();
				break;
			case 18u:
				CustomParams = _1.ReadString();
				break;
			}
		}
	}
}
