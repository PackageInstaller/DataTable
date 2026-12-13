using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class VoucherNumQueryAck : IMessage<VoucherNumQueryAck>, IMessage, IEquatable<VoucherNumQueryAck>, IDeepCloneable<VoucherNumQueryAck>
{
	private static readonly MessageParser<VoucherNumQueryAck> _parser = new MessageParser<VoucherNumQueryAck>(() => new VoucherNumQueryAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int ZiLongResultFieldNumber = 2;

	private string ZiLongResult_ = "";

	public const int ZiLongVoucherIdFieldNumber = 3;

	private string ZiLongVoucherId_ = "";

	public const int ZilongVoucherNumFieldNumber = 4;

	private int ZilongVoucherNum_;

	[DebuggerNonUserCode]
	public static MessageParser<VoucherNumQueryAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => RechargeStoreReflection.Descriptor.MessageTypes.get_Item(5);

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
	public VoucherNumQueryAck()
	{
	}

	[DebuggerNonUserCode]
	public VoucherNumQueryAck(VoucherNumQueryAck _1)
		: this()
	{
		Result_ = _1.Result_;
		ZiLongResult_ = _1.ZiLongResult_;
		ZiLongVoucherId_ = _1.ZiLongVoucherId_;
		ZilongVoucherNum_ = _1.ZilongVoucherNum_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public VoucherNumQueryAck Clone()
	{
		return new VoucherNumQueryAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as VoucherNumQueryAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(VoucherNumQueryAck _1)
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
		if (ZilongVoucherNum != 0)
		{
			_1.WriteRawTag(32);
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
	public void MergeFrom(VoucherNumQueryAck _1)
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
			case 32u:
				ZilongVoucherNum = _1.ReadInt32();
				break;
			}
		}
	}
}
