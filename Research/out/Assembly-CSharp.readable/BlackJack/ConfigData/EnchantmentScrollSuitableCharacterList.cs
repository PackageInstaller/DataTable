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
	public EnchantmentScrollSuitableCharacterList(EnchantmentScrollSuitableCharacterList p1)
		: this()
	{
		CharacterID_ = p1.CharacterID_;
		Percent_ = p1.Percent_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public EnchantmentScrollSuitableCharacterList Clone()
	{
		return new EnchantmentScrollSuitableCharacterList(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as EnchantmentScrollSuitableCharacterList);
	}

	[DebuggerNonUserCode]
	public bool Equals(EnchantmentScrollSuitableCharacterList p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CharacterID != p1.CharacterID)
		{
			return false;
		}
		if (Percent != p1.Percent)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (CharacterID != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CharacterID);
		}
		if (Percent != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Percent);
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
	public void MergeFrom(EnchantmentScrollSuitableCharacterList p1)
	{
		if (p1 != null)
		{
			if (p1.CharacterID != 0)
			{
				CharacterID = p1.CharacterID;
			}
			if (p1.Percent != 0)
			{
				Percent = p1.Percent;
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
				CharacterID = p1.ReadInt32();
				break;
			case 16u:
				Percent = p1.ReadInt32();
				break;
			}
		}
	}
}
