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
	public ProAddCurrencyRule(ProAddCurrencyRule _1)
		: this()
	{
		Currency_ = _1.Currency_;
		CanExceedDailyLimit_ = _1.CanExceedDailyLimit_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProAddCurrencyRule Clone()
	{
		return new ProAddCurrencyRule(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProAddCurrencyRule);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProAddCurrencyRule _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Currency != _1.Currency)
		{
			return false;
		}
		if (CanExceedDailyLimit != _1.CanExceedDailyLimit)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Currency != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Currency);
		}
		if (CanExceedDailyLimit)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(CanExceedDailyLimit);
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
	public void MergeFrom(ProAddCurrencyRule _1)
	{
		if (_1 != null)
		{
			if (_1.Currency != 0)
			{
				Currency = _1.Currency;
			}
			if (_1.CanExceedDailyLimit)
			{
				CanExceedDailyLimit = _1.CanExceedDailyLimit;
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
				Currency = _1.ReadInt32();
				break;
			case 16u:
				CanExceedDailyLimit = _1.ReadBool();
				break;
			}
		}
	}
}
