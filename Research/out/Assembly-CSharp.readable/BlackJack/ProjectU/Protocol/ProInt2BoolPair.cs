using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProInt2BoolPair : IMessage<ProInt2BoolPair>, IMessage, IEquatable<ProInt2BoolPair>, IDeepCloneable<ProInt2BoolPair>
{
	private static readonly MessageParser<ProInt2BoolPair> _parser = new MessageParser<ProInt2BoolPair>(() => new ProInt2BoolPair());

	private UnknownFieldSet _unknownFields;

	public const int KeyFieldNumber = 1;

	private int Key_;

	public const int ValueFieldNumber = 2;

	private bool Value_;

	[DebuggerNonUserCode]
	public static MessageParser<ProInt2BoolPair> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Key
	{
		get
		{
			return Key_;
		}
		set
		{
			Key_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool Value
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
	public ProInt2BoolPair()
	{
	}

	[DebuggerNonUserCode]
	public ProInt2BoolPair(ProInt2BoolPair p1)
		: this()
	{
		Key_ = p1.Key_;
		Value_ = p1.Value_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProInt2BoolPair Clone()
	{
		return new ProInt2BoolPair(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProInt2BoolPair);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProInt2BoolPair p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Key != p1.Key)
		{
			return false;
		}
		if (Value != p1.Value)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Key != 0)
		{
			num ^= Key.GetHashCode();
		}
		if (Value)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Key != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Key);
		}
		if (Value)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(Value);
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
		if (Key != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Key);
		}
		if (Value)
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
	public void MergeFrom(ProInt2BoolPair p1)
	{
		if (p1 != null)
		{
			if (p1.Key != 0)
			{
				Key = p1.Key;
			}
			if (p1.Value)
			{
				Value = p1.Value;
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
				Key = p1.ReadInt32();
				break;
			case 16u:
				Value = p1.ReadBool();
				break;
			}
		}
	}
}
