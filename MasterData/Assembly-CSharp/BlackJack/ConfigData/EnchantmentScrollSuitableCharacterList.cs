using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class EnchantmentScrollSuitableCharacterList : IMessage<EnchantmentScrollSuitableCharacterList>, IMessage, IEquatable<EnchantmentScrollSuitableCharacterList>, IDeepCloneable<EnchantmentScrollSuitableCharacterList>
{
	private static readonly MessageParser<EnchantmentScrollSuitableCharacterList> _parser = new MessageParser<EnchantmentScrollSuitableCharacterList>(() => new EnchantmentScrollSuitableCharacterList());

	private UnknownFieldSet _unknownFields;

	public const int CharacterIDFieldNumber = 1;

	private int CharacterID_;

	public const int PercentFieldNumber = 2;

	private int Percent_;

	[DebuggerNonUserCode]
	public static MessageParser<EnchantmentScrollSuitableCharacterList> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(85);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CharacterID
	{
		get
		{
			return CharacterID_;
		}
		set
		{
			CharacterID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Percent
	{
		get
		{
			return Percent_;
		}
		set
		{
			Percent_ = value;
		}
	}

	[DebuggerNonUserCode]
	public EnchantmentScrollSuitableCharacterList()
	{
	}

	[DebuggerNonUserCode]
	public EnchantmentScrollSuitableCharacterList(EnchantmentScrollSuitableCharacterList _1)
		: this()
	{
		CharacterID_ = _1.CharacterID_;
		Percent_ = _1.Percent_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public EnchantmentScrollSuitableCharacterList Clone()
	{
		return new EnchantmentScrollSuitableCharacterList(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as EnchantmentScrollSuitableCharacterList);
	}

	[DebuggerNonUserCode]
	public bool Equals(EnchantmentScrollSuitableCharacterList _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CharacterID != _1.CharacterID)
		{
			return false;
		}
		if (Percent != _1.Percent)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CharacterID != 0)
		{
			num ^= CharacterID.GetHashCode();
		}
		if (Percent != 0)
		{
			num ^= Percent.GetHashCode();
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
		if (CharacterID != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CharacterID);
		}
		if (Percent != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Percent);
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
		if (CharacterID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterID);
		}
		if (Percent != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Percent);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EnchantmentScrollSuitableCharacterList _1)
	{
		if (_1 != null)
		{
			if (_1.CharacterID != 0)
			{
				CharacterID = _1.CharacterID;
			}
			if (_1.Percent != 0)
			{
				Percent = _1.Percent;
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
				CharacterID = _1.ReadInt32();
				break;
			case 16u:
				Percent = _1.ReadInt32();
				break;
			}
		}
	}
}
