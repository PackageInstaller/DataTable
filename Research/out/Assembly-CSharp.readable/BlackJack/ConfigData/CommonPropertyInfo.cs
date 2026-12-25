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

	public CommonPropertyInfo(PropertiesId p1, int p2)
	{
		Id = p1;
		Value = p2;
	}

	[DebuggerNonUserCode]
	public CommonPropertyInfo()
	{
	}

	[DebuggerNonUserCode]
	public CommonPropertyInfo(CommonPropertyInfo p1)
		: this()
	{
		Id_ = p1.Id_;
		Value_ = p1.Value_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CommonPropertyInfo Clone()
	{
		return new CommonPropertyInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CommonPropertyInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(CommonPropertyInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Id != p1.Id)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Id != PropertiesId.PropertiesId_Level)
		{
			p1.WriteRawTag(8);
			p1.WriteEnum((int)Id);
		}
		if (Value != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Value);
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
	public void MergeFrom(CommonPropertyInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Id != PropertiesId.PropertiesId_Level)
			{
				Id = p1.Id;
			}
			if (p1.Value != 0)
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
				Id_ = (PropertiesId)p1.ReadEnum();
				break;
			case 16u:
				Value = p1.ReadInt32();
				break;
			}
		}
	}
}
