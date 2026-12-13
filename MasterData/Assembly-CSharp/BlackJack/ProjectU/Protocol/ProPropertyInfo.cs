using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPropertyInfo : IMessage<ProPropertyInfo>, IMessage, IEquatable<ProPropertyInfo>, IDeepCloneable<ProPropertyInfo>
{
	private static readonly MessageParser<ProPropertyInfo> _parser = new MessageParser<ProPropertyInfo>(() => new ProPropertyInfo());

	private UnknownFieldSet _unknownFields;

	public const int PropertyIdFieldNumber = 1;

	private int PropertyId_;

	public const int ValueFieldNumber = 2;

	private int Value_;

	[DebuggerNonUserCode]
	public static MessageParser<ProPropertyInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(78);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int PropertyId
	{
		get
		{
			return PropertyId_;
		}
		set
		{
			PropertyId_ = value;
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
	public ProPropertyInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProPropertyInfo(ProPropertyInfo _1)
		: this()
	{
		PropertyId_ = _1.PropertyId_;
		Value_ = _1.Value_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPropertyInfo Clone()
	{
		return new ProPropertyInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProPropertyInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPropertyInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (PropertyId != _1.PropertyId)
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
		if (PropertyId != 0)
		{
			num ^= PropertyId.GetHashCode();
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
		if (PropertyId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(PropertyId);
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
		if (PropertyId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PropertyId);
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
	public void MergeFrom(ProPropertyInfo _1)
	{
		if (_1 != null)
		{
			if (_1.PropertyId != 0)
			{
				PropertyId = _1.PropertyId;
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
			case 8u:
				PropertyId = _1.ReadInt32();
				break;
			case 16u:
				Value = _1.ReadInt32();
				break;
			}
		}
	}
}
