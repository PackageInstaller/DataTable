using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class CharacterPropertyInfo : IMessage<CharacterPropertyInfo>, IMessage, IEquatable<CharacterPropertyInfo>, IDeepCloneable<CharacterPropertyInfo>
{
	private static readonly MessageParser<CharacterPropertyInfo> _parser = new MessageParser<CharacterPropertyInfo>(() => new CharacterPropertyInfo());

	private UnknownFieldSet _unknownFields;

	public const int PropertyIdFieldNumber = 1;

	private int PropertyId_;

	public const int CharPropertyQualityFieldNumber = 2;

	private CharPropertyQuality CharPropertyQuality_;

	[DebuggerNonUserCode]
	public static MessageParser<CharacterPropertyInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(41);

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
	public CharPropertyQuality CharPropertyQuality
	{
		get
		{
			return CharPropertyQuality_;
		}
		set
		{
			CharPropertyQuality_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CharacterPropertyInfo()
	{
	}

	[DebuggerNonUserCode]
	public CharacterPropertyInfo(CharacterPropertyInfo p1)
		: this()
	{
		PropertyId_ = p1.PropertyId_;
		CharPropertyQuality_ = p1.CharPropertyQuality_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CharacterPropertyInfo Clone()
	{
		return new CharacterPropertyInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CharacterPropertyInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(CharacterPropertyInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (PropertyId != p1.PropertyId)
		{
			return false;
		}
		if (CharPropertyQuality != p1.CharPropertyQuality)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PropertyId != 0)
		{
			num ^= PropertyId.GetHashCode();
		}
		if (CharPropertyQuality != CharPropertyQuality.CharPropertyQuality_Unknow)
		{
			num ^= CharPropertyQuality.GetHashCode();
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
		if (PropertyId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(PropertyId);
		}
		if (CharPropertyQuality != CharPropertyQuality.CharPropertyQuality_Unknow)
		{
			p1.WriteRawTag(16);
			p1.WriteEnum((int)CharPropertyQuality);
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
		if (PropertyId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PropertyId);
		}
		if (CharPropertyQuality != CharPropertyQuality.CharPropertyQuality_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)CharPropertyQuality);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CharacterPropertyInfo p1)
	{
		if (p1 != null)
		{
			if (p1.PropertyId != 0)
			{
				PropertyId = p1.PropertyId;
			}
			if (p1.CharPropertyQuality != CharPropertyQuality.CharPropertyQuality_Unknow)
			{
				CharPropertyQuality = p1.CharPropertyQuality;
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
				PropertyId = p1.ReadInt32();
				break;
			case 16u:
				CharPropertyQuality_ = (CharPropertyQuality)p1.ReadEnum();
				break;
			}
		}
	}
}
