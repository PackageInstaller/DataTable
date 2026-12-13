using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GiftCDKeyExchangeAck : IMessage<GiftCDKeyExchangeAck>, IMessage, IEquatable<GiftCDKeyExchangeAck>, IDeepCloneable<GiftCDKeyExchangeAck>
{
	private static readonly MessageParser<GiftCDKeyExchangeAck> _parser = new MessageParser<GiftCDKeyExchangeAck>(() => new GiftCDKeyExchangeAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int ResultDetailFieldNumber = 2;

	private int ResultDetail_;

	[DebuggerNonUserCode]
	public static MessageParser<GiftCDKeyExchangeAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GiftCDKeyExchangeReflection.Descriptor.MessageTypes.get_Item(1);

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
	public int ResultDetail
	{
		get
		{
			return ResultDetail_;
		}
		set
		{
			ResultDetail_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GiftCDKeyExchangeAck()
	{
	}

	[DebuggerNonUserCode]
	public GiftCDKeyExchangeAck(GiftCDKeyExchangeAck _1)
		: this()
	{
		Result_ = _1.Result_;
		ResultDetail_ = _1.ResultDetail_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GiftCDKeyExchangeAck Clone()
	{
		return new GiftCDKeyExchangeAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GiftCDKeyExchangeAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GiftCDKeyExchangeAck _1)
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
		if (ResultDetail != _1.ResultDetail)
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
		if (ResultDetail != 0)
		{
			num ^= ResultDetail.GetHashCode();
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
		if (ResultDetail != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ResultDetail);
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
		if (ResultDetail != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ResultDetail);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GiftCDKeyExchangeAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.ResultDetail != 0)
			{
				ResultDetail = _1.ResultDetail;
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
			case 16u:
				ResultDetail = _1.ReadInt32();
				break;
			}
		}
	}
}
