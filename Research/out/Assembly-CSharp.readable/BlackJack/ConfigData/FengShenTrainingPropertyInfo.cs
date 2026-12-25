using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class FengShenTrainingPropertyInfo : IMessage<FengShenTrainingPropertyInfo>, IMessage, IEquatable<FengShenTrainingPropertyInfo>, IDeepCloneable<FengShenTrainingPropertyInfo>
{
	private static readonly MessageParser<FengShenTrainingPropertyInfo> _parser = new MessageParser<FengShenTrainingPropertyInfo>(() => new FengShenTrainingPropertyInfo());

	private UnknownFieldSet _unknownFields;

	public const int KeyFieldNumber = 1;

	private FengShenTrainingPropertyType Key_;

	public const int ValueFieldNumber = 2;

	private int Value_;

	[DebuggerNonUserCode]
	public static MessageParser<FengShenTrainingPropertyInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(97);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public FengShenTrainingPropertyType Key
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
	public FengShenTrainingPropertyInfo()
	{
	}

	[DebuggerNonUserCode]
	public FengShenTrainingPropertyInfo(FengShenTrainingPropertyInfo p1)
		: this()
	{
		Key_ = p1.Key_;
		Value_ = p1.Value_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FengShenTrainingPropertyInfo Clone()
	{
		return new FengShenTrainingPropertyInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as FengShenTrainingPropertyInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(FengShenTrainingPropertyInfo p1)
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
		if (Key != FengShenTrainingPropertyType.FengShenTrainingPropertyType_Unknow)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Key != FengShenTrainingPropertyType.FengShenTrainingPropertyType_Unknow)
		{
			p1.WriteRawTag(8);
			p1.WriteEnum((int)Key);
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
		if (Key != FengShenTrainingPropertyType.FengShenTrainingPropertyType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Key);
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
	public void MergeFrom(FengShenTrainingPropertyInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Key != FengShenTrainingPropertyType.FengShenTrainingPropertyType_Unknow)
			{
				Key = p1.Key;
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
				Key_ = (FengShenTrainingPropertyType)p1.ReadEnum();
				break;
			case 16u:
				Value = p1.ReadInt32();
				break;
			}
		}
	}
}
