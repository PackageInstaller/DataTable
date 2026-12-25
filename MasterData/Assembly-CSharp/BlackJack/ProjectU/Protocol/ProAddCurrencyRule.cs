using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProAddCurrencyRule : IMessage<ProAddCurrencyRule>, IMessage, IEquatable<ProAddCurrencyRule>, IDeepCloneable<ProAddCurrencyRule>
{
	private static readonly MessageParser<ProAddCurrencyRule> _parser = new MessageParser<ProAddCurrencyRule>(() => new ProAddCurrencyRule());

	private UnknownFieldSet _unknownFields;

	public const int CurrencyFieldNumber = 1;

	private int Currency_;

	public const int CanExceedDailyLimitFieldNumber = 2;

	private bool CanExceedDailyLimit_;

	[DebuggerNonUserCode]
	public static MessageParser<ProAddCurrencyRule> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(297);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Currency
	{
		get
		{
			return Currency_;
		}
		set
		{
			Currency_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool CanExceedDailyLimit
	{
		get
		{
			return CanExceedDailyLimit_;
		}
		set
		{
			CanExceedDailyLimit_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProAddCurrencyRule()
	{
	}

	[DebuggerNonUserCode]
	public ProAddCurrencyRule(ProAddCurrencyRule p1)
		: this()
	{
		Currency_ = p1.Currency_;
		CanExceedDailyLimit_ = p1.CanExceedDailyLimit_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProAddCurrencyRule Clone()
	{
		return new ProAddCurrencyRule(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProAddCurrencyRule);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProAddCurrencyRule p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Currency != p1.Currency)
		{
			return false;
		}
		if (CanExceedDailyLimit != p1.CanExceedDailyLimit)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Currency != 0)
		{
			num ^= Currency.GetHashCode();
		}
		if (CanExceedDailyLimit)
		{
			num ^= CanExceedDailyLimit.GetHashCode();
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
		if (Currency != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Currency);
		}
		if (CanExceedDailyLimit)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(CanExceedDailyLimit);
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
		if (Currency != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Currency);
		}
		if (CanExceedDailyLimit)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProAddCurrencyRule p1)
	{
		if (p1 != null)
		{
			if (p1.Currency != 0)
			{
				Currency = p1.Currency;
			}
			if (p1.CanExceedDailyLimit)
			{
				CanExceedDailyLimit = p1.CanExceedDailyLimit;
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
				Currency = p1.ReadInt32();
				break;
			case 16u:
				CanExceedDailyLimit = p1.ReadBool();
				break;
			}
		}
	}
}
