using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class VoucherRechargeAck : IMessage<VoucherRechargeAck>, IMessage, IEquatable<VoucherRechargeAck>, IDeepCloneable<VoucherRechargeAck>
{
	private static readonly MessageParser<VoucherRechargeAck> _parser = new MessageParser<VoucherRechargeAck>(() => new VoucherRechargeAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int ZiLongResultFieldNumber = 2;

	private string ZiLongResult_ = "";

	public const int ZiLongVoucherIdFieldNumber = 3;

	private string ZiLongVoucherId_ = "";

	public const int CustomParamsFieldNumber = 4;

	private string CustomParams_ = "";

	public const int ZilongVoucherNumFieldNumber = 5;

	private int ZilongVoucherNum_;

	[DebuggerNonUserCode]
	public static MessageParser<VoucherRechargeAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => RechargeStoreReflection.Descriptor.MessageTypes.get_Item(3);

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
	public string ZiLongResult
	{
		get
		{
			return ZiLongResult_;
		}
		set
		{
			ZiLongResult_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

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
	public int ZilongVoucherNum
	{
		get
		{
			return ZilongVoucherNum_;
		}
		set
		{
			ZilongVoucherNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public VoucherRechargeAck()
	{
	}

	[DebuggerNonUserCode]
	public VoucherRechargeAck(VoucherRechargeAck _1)
		: this()
	{
		Result_ = _1.Result_;
		ZiLongResult_ = _1.ZiLongResult_;
		ZiLongVoucherId_ = _1.ZiLongVoucherId_;
		CustomParams_ = _1.CustomParams_;
		ZilongVoucherNum_ = _1.ZilongVoucherNum_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public VoucherRechargeAck Clone()
	{
		return new VoucherRechargeAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as VoucherRechargeAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(VoucherRechargeAck _1)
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
		if (ZiLongResult != _1.ZiLongResult)
		{
			return false;
		}
		if (ZiLongVoucherId != _1.ZiLongVoucherId)
		{
			return false;
		}
		if (CustomParams != _1.CustomParams)
		{
			return false;
		}
		if (ZilongVoucherNum != _1.ZilongVoucherNum)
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
		if (ZiLongResult.Length != 0)
		{
			num ^= ZiLongResult.GetHashCode();
		}
		if (ZiLongVoucherId.Length != 0)
		{
			num ^= ZiLongVoucherId.GetHashCode();
		}
		if (CustomParams.Length != 0)
		{
			num ^= CustomParams.GetHashCode();
		}
		if (ZilongVoucherNum != 0)
		{
			num ^= ZilongVoucherNum.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (ZiLongResult.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(ZiLongResult);
		}
		if (ZiLongVoucherId.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(ZiLongVoucherId);
		}
		if (CustomParams.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(CustomParams);
		}
		if (ZilongVoucherNum != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(ZilongVoucherNum);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (ZiLongResult.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ZiLongResult);
		}
		if (ZiLongVoucherId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ZiLongVoucherId);
		}
		if (CustomParams.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CustomParams);
		}
		if (ZilongVoucherNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ZilongVoucherNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(VoucherRechargeAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.ZiLongResult.Length != 0)
			{
				ZiLongResult = _1.ZiLongResult;
			}
			if (_1.ZiLongVoucherId.Length != 0)
			{
				ZiLongVoucherId = _1.ZiLongVoucherId;
			}
			if (_1.CustomParams.Length != 0)
			{
				CustomParams = _1.CustomParams;
			}
			if (_1.ZilongVoucherNum != 0)
			{
				ZilongVoucherNum = _1.ZilongVoucherNum;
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
				Result = _1.ReadInt32();
				break;
			case 18u:
				ZiLongResult = _1.ReadString();
				break;
			case 26u:
				ZiLongVoucherId = _1.ReadString();
				break;
			case 34u:
				CustomParams = _1.ReadString();
				break;
			case 40u:
				ZilongVoucherNum = _1.ReadInt32();
				break;
			}
		}
	}
}
