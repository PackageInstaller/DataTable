using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SelectCardTimesExchangeRewardReq : IMessage<SelectCardTimesExchangeRewardReq>, IMessage, IEquatable<SelectCardTimesExchangeRewardReq>, IDeepCloneable<SelectCardTimesExchangeRewardReq>
{
	private static readonly MessageParser<SelectCardTimesExchangeRewardReq> _parser = new MessageParser<SelectCardTimesExchangeRewardReq>(() => new SelectCardTimesExchangeRewardReq());

	private UnknownFieldSet _unknownFields;

	public const int ExchangeIdFieldNumber = 1;

	private int ExchangeId_;

	[DebuggerNonUserCode]
	public static MessageParser<SelectCardTimesExchangeRewardReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelectCardReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ExchangeId
	{
		get
		{
			return ExchangeId_;
		}
		set
		{
			ExchangeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SelectCardTimesExchangeRewardReq()
	{
	}

	[DebuggerNonUserCode]
	public SelectCardTimesExchangeRewardReq(SelectCardTimesExchangeRewardReq p1)
		: this()
	{
		ExchangeId_ = p1.ExchangeId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SelectCardTimesExchangeRewardReq Clone()
	{
		return new SelectCardTimesExchangeRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SelectCardTimesExchangeRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SelectCardTimesExchangeRewardReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ExchangeId != p1.ExchangeId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ExchangeId != 0)
		{
			num ^= ExchangeId.GetHashCode();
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
		if (ExchangeId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ExchangeId);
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
		if (ExchangeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExchangeId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SelectCardTimesExchangeRewardReq p1)
	{
		if (p1 != null)
		{
			if (p1.ExchangeId != 0)
			{
				ExchangeId = p1.ExchangeId;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				ExchangeId = p1.ReadInt32();
			}
		}
	}
}
