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
	public ConfigDataFaBaoLinbaoFragmentExchangeInfo(ConfigDataFaBaoLinbaoFragmentExchangeInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ExchangeNum_ = _1.ExchangeNum_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoLinbaoFragmentExchangeInfo Clone()
	{
		return new ConfigDataFaBaoLinbaoFragmentExchangeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataFaBaoLinbaoFragmentExchangeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFaBaoLinbaoFragmentExchangeInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (ExchangeNum != _1.ExchangeNum)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (ExchangeNum != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ExchangeNum);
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
	public void MergeFrom(ConfigDataFaBaoLinbaoFragmentExchangeInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.ExchangeNum != 0)
			{
				ExchangeNum = _1.ExchangeNum;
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 24u:
				ExchangeNum = _1.ReadInt32();
				break;
			}
		}
	}
}
