using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSelectCardExchangeInfo : IMessage<ProSelectCardExchangeInfo>, IMessage, IEquatable<ProSelectCardExchangeInfo>, IDeepCloneable<ProSelectCardExchangeInfo>
{
	private static readonly MessageParser<ProSelectCardExchangeInfo> _parser = new MessageParser<ProSelectCardExchangeInfo>(() => new ProSelectCardExchangeInfo());

	private UnknownFieldSet _unknownFields;

	public const int ExchangeIdFieldNumber = 1;

	private int ExchangeId_;

	public const int FromIdFieldNumber = 2;

	private int FromId_;

	public const int ToIdFieldNumber = 3;

	private int ToId_;

	public const int TimesFieldNumber = 4;

	private int Times_;

	[DebuggerNonUserCode]
	public static MessageParser<ProSelectCardExchangeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelectCardReflection.Descriptor.MessageTypes.get_Item(18);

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
	public int FromId
	{
		get
		{
			return FromId_;
		}
		set
		{
			FromId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ToId
	{
		get
		{
			return ToId_;
		}
		set
		{
			ToId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Times
	{
		get
		{
			return Times_;
		}
		set
		{
			Times_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSelectCardExchangeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSelectCardExchangeInfo(ProSelectCardExchangeInfo _1)
		: this()
	{
		ExchangeId_ = _1.ExchangeId_;
		FromId_ = _1.FromId_;
		ToId_ = _1.ToId_;
		Times_ = _1.Times_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSelectCardExchangeInfo Clone()
	{
		return new ProSelectCardExchangeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSelectCardExchangeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSelectCardExchangeInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ExchangeId != _1.ExchangeId)
		{
			return false;
		}
		if (FromId != _1.FromId)
		{
			return false;
		}
		if (ToId != _1.ToId)
		{
			return false;
		}
		if (Times != _1.Times)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ExchangeId != 0)
		{
			num ^= ExchangeId.GetHashCode();
		}
		if (FromId != 0)
		{
			num ^= FromId.GetHashCode();
		}
		if (ToId != 0)
		{
			num ^= ToId.GetHashCode();
		}
		if (Times != 0)
		{
			num ^= Times.GetHashCode();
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
		if (ExchangeId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(ExchangeId);
		}
		if (FromId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(FromId);
		}
		if (ToId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ToId);
		}
		if (Times != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Times);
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
		if (ExchangeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExchangeId);
		}
		if (FromId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FromId);
		}
		if (ToId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ToId);
		}
		if (Times != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Times);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSelectCardExchangeInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ExchangeId != 0)
			{
				ExchangeId = _1.ExchangeId;
			}
			if (_1.FromId != 0)
			{
				FromId = _1.FromId;
			}
			if (_1.ToId != 0)
			{
				ToId = _1.ToId;
			}
			if (_1.Times != 0)
			{
				Times = _1.Times;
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
				ExchangeId = _1.ReadInt32();
				break;
			case 16u:
				FromId = _1.ReadInt32();
				break;
			case 24u:
				ToId = _1.ReadInt32();
				break;
			case 32u:
				Times = _1.ReadInt32();
				break;
			}
		}
	}
}
