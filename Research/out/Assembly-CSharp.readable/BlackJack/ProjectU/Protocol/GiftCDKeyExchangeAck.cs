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
	public GiftCDKeyExchangeAck(GiftCDKeyExchangeAck p1)
		: this()
	{
		Result_ = p1.Result_;
		ResultDetail_ = p1.ResultDetail_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GiftCDKeyExchangeAck Clone()
	{
		return new GiftCDKeyExchangeAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GiftCDKeyExchangeAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GiftCDKeyExchangeAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (ResultDetail != p1.ResultDetail)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (ResultDetail != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ResultDetail);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(GiftCDKeyExchangeAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.ResultDetail != 0)
			{
				ResultDetail = p1.ResultDetail;
			}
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				ResultDetail = p1.ReadInt32();
				break;
			}
		}
	}
}
