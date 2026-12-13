using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class FengShenTrainingProperty : IMessage<FengShenTrainingProperty>, IMessage, IEquatable<FengShenTrainingProperty>, IDeepCloneable<FengShenTrainingProperty>
{
	private static readonly MessageParser<FengShenTrainingProperty> _parser = new MessageParser<FengShenTrainingProperty>(() => new FengShenTrainingProperty());

	private UnknownFieldSet _unknownFields;

	public const int TypeFieldNumber = 1;

	private FengShenTrainingPropertyType Type_;

	public const int ValueFieldNumber = 2;

	private int Value_;

	[DebuggerNonUserCode]
	public static MessageParser<FengShenTrainingProperty> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(96);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public FengShenTrainingPropertyType Type
	{
		get
		{
			return Type_;
		}
		set
		{
			Type_ = value;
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
	public FengShenTrainingProperty()
	{
	}

	[DebuggerNonUserCode]
	public FengShenTrainingProperty(FengShenTrainingProperty _1)
		: this()
	{
		Type_ = _1.Type_;
		Value_ = _1.Value_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FengShenTrainingProperty Clone()
	{
		return new FengShenTrainingProperty(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as FengShenTrainingProperty);
	}

	[DebuggerNonUserCode]
	public bool Equals(FengShenTrainingProperty _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Type != _1.Type)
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
		if (Type != FengShenTrainingPropertyType.FengShenTrainingPropertyType_Unknow)
		{
			num ^= Type.GetHashCode();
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
		if (Type != FengShenTrainingPropertyType.FengShenTrainingPropertyType_Unknow)
		{
			_1.WriteRawTag(8);
			_1.WriteEnum((int)Type);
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
		if (Type != FengShenTrainingPropertyType.FengShenTrainingPropertyType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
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
	public void MergeFrom(FengShenTrainingProperty _1)
	{
		if (_1 != null)
		{
			if (_1.Type != FengShenTrainingPropertyType.FengShenTrainingPropertyType_Unknow)
			{
				Type = _1.Type;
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
				Type_ = (FengShenTrainingPropertyType)_1.ReadEnum();
				break;
			case 16u:
				Value = _1.ReadInt32();
				break;
			}
		}
	}
}
