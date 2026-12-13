using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class CommonPropertyInfo : IMessage<CommonPropertyInfo>, IMessage, IEquatable<CommonPropertyInfo>, IDeepCloneable<CommonPropertyInfo>
{
	private static readonly MessageParser<CommonPropertyInfo> _parser = new MessageParser<CommonPropertyInfo>(() => new CommonPropertyInfo());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private PropertiesId Id_;

	public const int ValueFieldNumber = 2;

	private int Value_;

	[DebuggerNonUserCode]
	public static MessageParser<CommonPropertyInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(54);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public PropertiesId Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = value;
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

	public CommonPropertyInfo(PropertiesId _1, int _1)
	{
		Id = _1;
		Value = _1;
	}

	[DebuggerNonUserCode]
	public CommonPropertyInfo()
	{
	}

	[DebuggerNonUserCode]
	public CommonPropertyInfo(CommonPropertyInfo _1)
		: this()
	{
		Id_ = _1.Id_;
		Value_ = _1.Value_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CommonPropertyInfo Clone()
	{
		return new CommonPropertyInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CommonPropertyInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(CommonPropertyInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Id != _1.Id)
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
		if (Id != PropertiesId.PropertiesId_Level)
		{
			num ^= Id.GetHashCode();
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
		if (Id != PropertiesId.PropertiesId_Level)
		{
			_1.WriteRawTag(8);
			_1.WriteEnum((int)Id);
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
		if (Id != PropertiesId.PropertiesId_Level)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Id);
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
	public void MergeFrom(CommonPropertyInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Id != PropertiesId.PropertiesId_Level)
			{
				Id = _1.Id;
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
				Id_ = (PropertiesId)_1.ReadEnum();
				break;
			case 16u:
				Value = _1.ReadInt32();
				break;
			}
		}
	}
}
