using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFaBaoLinbaoFragmentExchangeInfo : IMessage<ConfigDataFaBaoLinbaoFragmentExchangeInfo>, IMessage, IEquatable<ConfigDataFaBaoLinbaoFragmentExchangeInfo>, IDeepCloneable<ConfigDataFaBaoLinbaoFragmentExchangeInfo>
{
	private static readonly MessageParser<ConfigDataFaBaoLinbaoFragmentExchangeInfo> _parser = new MessageParser<ConfigDataFaBaoLinbaoFragmentExchangeInfo>(() => new ConfigDataFaBaoLinbaoFragmentExchangeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ExchangeNumFieldNumber = 3;

	private int ExchangeNum_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFaBaoLinbaoFragmentExchangeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFaBaoLinbaoFragmentExchangeInfoReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ExchangeNum
	{
		get
		{
			return ExchangeNum_;
		}
		set
		{
			ExchangeNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoLinbaoFragmentExchangeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoLinbaoFragmentExchangeInfo(ConfigDataFaBaoLinbaoFragmentExchangeInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ExchangeNum_ = p1.ExchangeNum_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoLinbaoFragmentExchangeInfo Clone()
	{
		return new ConfigDataFaBaoLinbaoFragmentExchangeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFaBaoLinbaoFragmentExchangeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFaBaoLinbaoFragmentExchangeInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (ExchangeNum != p1.ExchangeNum)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (ExchangeNum != 0)
		{
			num ^= ExchangeNum.GetHashCode();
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
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (ExchangeNum != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ExchangeNum);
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
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (ExchangeNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExchangeNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFaBaoLinbaoFragmentExchangeInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.ExchangeNum != 0)
			{
				ExchangeNum = p1.ExchangeNum;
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 24u:
				ExchangeNum = p1.ReadInt32();
				break;
			}
		}
	}
}
