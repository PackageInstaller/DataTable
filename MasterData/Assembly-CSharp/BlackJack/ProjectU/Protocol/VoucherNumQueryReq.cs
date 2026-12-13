using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class VoucherNumQueryReq : IMessage<VoucherNumQueryReq>, IMessage, IEquatable<VoucherNumQueryReq>, IDeepCloneable<VoucherNumQueryReq>
{
	private static readonly MessageParser<VoucherNumQueryReq> _parser = new MessageParser<VoucherNumQueryReq>(() => new VoucherNumQueryReq());

	private UnknownFieldSet _unknownFields;

	public const int ZiLongVoucherIdFieldNumber = 1;

	private string ZiLongVoucherId_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<VoucherNumQueryReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => RechargeStoreReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string ZiLongVoucherId
	{
		get
		{
			return ZiLongVoucherId_;
		}
		set
		{
			ZiLongVoucherId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public VoucherNumQueryReq()
	{
	}

	[DebuggerNonUserCode]
	public VoucherNumQueryReq(VoucherNumQueryReq _1)
		: this()
	{
		ZiLongVoucherId_ = _1.ZiLongVoucherId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public VoucherNumQueryReq Clone()
	{
		return new VoucherNumQueryReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as VoucherNumQueryReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(VoucherNumQueryReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ZiLongVoucherId != _1.ZiLongVoucherId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ZiLongVoucherId.Length != 0)
		{
			num ^= ZiLongVoucherId.GetHashCode();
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
		if (ZiLongVoucherId.Length != 0)
		{
			_1.WriteRawTag(10);
			_1.WriteString(ZiLongVoucherId);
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
		if (ZiLongVoucherId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ZiLongVoucherId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(VoucherNumQueryReq _1)
	{
		if (_1 != null)
		{
			if (_1.ZiLongVoucherId.Length != 0)
			{
				ZiLongVoucherId = _1.ZiLongVoucherId;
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				ZiLongVoucherId = _1.ReadString();
			}
		}
	}
}
