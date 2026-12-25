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
	public ProSelectCardExchangeInfo(ProSelectCardExchangeInfo p1)
		: this()
	{
		ExchangeId_ = p1.ExchangeId_;
		FromId_ = p1.FromId_;
		ToId_ = p1.ToId_;
		Times_ = p1.Times_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSelectCardExchangeInfo Clone()
	{
		return new ProSelectCardExchangeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProSelectCardExchangeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSelectCardExchangeInfo p1)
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
		if (FromId != p1.FromId)
		{
			return false;
		}
		if (ToId != p1.ToId)
		{
			return false;
		}
		if (Times != p1.Times)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ExchangeId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ExchangeId);
		}
		if (FromId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(FromId);
		}
		if (ToId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ToId);
		}
		if (Times != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Times);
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
	public void MergeFrom(ProSelectCardExchangeInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ExchangeId != 0)
			{
				ExchangeId = p1.ExchangeId;
			}
			if (p1.FromId != 0)
			{
				FromId = p1.FromId;
			}
			if (p1.ToId != 0)
			{
				ToId = p1.ToId;
			}
			if (p1.Times != 0)
			{
				Times = p1.Times;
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
				ExchangeId = p1.ReadInt32();
				break;
			case 16u:
				FromId = p1.ReadInt32();
				break;
			case 24u:
				ToId = p1.ReadInt32();
				break;
			case 32u:
				Times = p1.ReadInt32();
				break;
			}
		}
	}
}
