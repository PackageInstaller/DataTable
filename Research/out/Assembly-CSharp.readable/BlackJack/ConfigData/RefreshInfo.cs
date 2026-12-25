using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class RefreshInfo : IMessage<RefreshInfo>, IMessage, IEquatable<RefreshInfo>, IDeepCloneable<RefreshInfo>
{
	private static readonly MessageParser<RefreshInfo> _parser = new MessageParser<RefreshInfo>(() => new RefreshInfo());

	private UnknownFieldSet _unknownFields;

	public const int CharacterTypeFieldNumber = 1;

	private JiuRuProCharacterGroupType CharacterType_;

	public const int CountFieldNumber = 2;

	private int Count_;

	[DebuggerNonUserCode]
	public static MessageParser<RefreshInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(174);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public JiuRuProCharacterGroupType CharacterType
	{
		get
		{
			return CharacterType_;
		}
		set
		{
			CharacterType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Count
	{
		get
		{
			return Count_;
		}
		set
		{
			Count_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RefreshInfo()
	{
	}

	[DebuggerNonUserCode]
	public RefreshInfo(RefreshInfo p1)
		: this()
	{
		CharacterType_ = p1.CharacterType_;
		Count_ = p1.Count_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public RefreshInfo Clone()
	{
		return new RefreshInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as RefreshInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(RefreshInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CharacterType != p1.CharacterType)
		{
			return false;
		}
		if (Count != p1.Count)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CharacterType != JiuRuProCharacterGroupType.JiuRuProCharacterGroupType_Normal)
		{
			num ^= CharacterType.GetHashCode();
		}
		if (Count != 0)
		{
			num ^= Count.GetHashCode();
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
		if (CharacterType != JiuRuProCharacterGroupType.JiuRuProCharacterGroupType_Normal)
		{
			p1.WriteRawTag(8);
			p1.WriteEnum((int)CharacterType);
		}
		if (Count != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Count);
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
		if (CharacterType != JiuRuProCharacterGroupType.JiuRuProCharacterGroupType_Normal)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)CharacterType);
		}
		if (Count != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Count);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(RefreshInfo p1)
	{
		if (p1 != null)
		{
			if (p1.CharacterType != JiuRuProCharacterGroupType.JiuRuProCharacterGroupType_Normal)
			{
				CharacterType = p1.CharacterType;
			}
			if (p1.Count != 0)
			{
				Count = p1.Count;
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
				CharacterType_ = (JiuRuProCharacterGroupType)p1.ReadEnum();
				break;
			case 16u:
				Count = p1.ReadInt32();
				break;
			}
		}
	}
}
