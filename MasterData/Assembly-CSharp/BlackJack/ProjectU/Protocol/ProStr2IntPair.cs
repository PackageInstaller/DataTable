using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProStr2IntPair : IMessage<ProStr2IntPair>, IMessage, IEquatable<ProStr2IntPair>, IDeepCloneable<ProStr2IntPair>
{
	private static readonly MessageParser<ProStr2IntPair> _parser = new MessageParser<ProStr2IntPair>(() => new ProStr2IntPair());

	private UnknownFieldSet _unknownFields;

	public const int KeyFieldNumber = 1;

	private string Key_ = "";

	public const int ValueFieldNumber = 2;

	private int Value_;

	[DebuggerNonUserCode]
	public static MessageParser<ProStr2IntPair> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string Key
	{
		get
		{
			return Key_;
		}
		set
		{
			Key_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int Value
	{
		get
		{
			return Value_;
		}
		set
		{
			Value_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProStr2IntPair()
	{
	}

	[DebuggerNonUserCode]
	public ProStr2IntPair(ProStr2IntPair _1)
		: this()
	{
		Key_ = _1.Key_;
		Value_ = _1.Value_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProStr2IntPair Clone()
	{
		return new ProStr2IntPair(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProStr2IntPair);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProStr2IntPair _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Key != _1.Key)
		{
			return false;
		}
		if (Value != _1.Value)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Key.Length != 0)
		{
			num ^= Key.GetHashCode();
		}
		if (Value != 0)
		{
			num ^= Value.GetHashCode();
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
		if (Key.Length != 0)
		{
			_1.WriteRawTag(10);
			_1.WriteString(Key);
		}
		if (Value != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Value);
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
		if (Key.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Key);
		}
		if (Value != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Value);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProStr2IntPair _1)
	{
		if (_1 != null)
		{
			if (_1.Key.Length != 0)
			{
				Key = _1.Key;
			}
			if (_1.Value != 0)
			{
				Value = _1.Value;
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
			case 10u:
				Key = _1.ReadString();
				break;
			case 16u:
				Value = _1.ReadInt32();
				break;
			}
		}
	}
}
