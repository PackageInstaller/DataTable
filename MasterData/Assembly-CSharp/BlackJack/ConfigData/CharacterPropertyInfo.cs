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
	public CharacterPropertyInfo(CharacterPropertyInfo _1)
		: this()
	{
		PropertyId_ = _1.PropertyId_;
		CharPropertyQuality_ = _1.CharPropertyQuality_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CharacterPropertyInfo Clone()
	{
		return new CharacterPropertyInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CharacterPropertyInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(CharacterPropertyInfo _1)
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
		if (CharPropertyQuality != _1.CharPropertyQuality)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (PropertyId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(PropertyId);
		}
		if (CharPropertyQuality != CharPropertyQuality.CharPropertyQuality_Unknow)
		{
			_1.WriteRawTag(16);
			_1.WriteEnum((int)CharPropertyQuality);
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
	public void MergeFrom(CharacterPropertyInfo _1)
	{
		if (_1 != null)
		{
			if (_1.PropertyId != 0)
			{
				PropertyId = _1.PropertyId;
			}
			if (_1.CharPropertyQuality != CharPropertyQuality.CharPropertyQuality_Unknow)
			{
				CharPropertyQuality = _1.CharPropertyQuality;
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
				CharPropertyQuality_ = (CharPropertyQuality)_1.ReadEnum();
				break;
			}
		}
	}
}
