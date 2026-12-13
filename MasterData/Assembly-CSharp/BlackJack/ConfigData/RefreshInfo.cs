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
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(171);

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
	public RefreshInfo(RefreshInfo _1)
		: this()
	{
		CharacterType_ = _1.CharacterType_;
		Count_ = _1.Count_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public RefreshInfo Clone()
	{
		return new RefreshInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as RefreshInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(RefreshInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CharacterType != _1.CharacterType)
		{
			return false;
		}
		if (Count != _1.Count)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (CharacterType != JiuRuProCharacterGroupType.JiuRuProCharacterGroupType_Normal)
		{
			_1.WriteRawTag(8);
			_1.WriteEnum((int)CharacterType);
		}
		if (Count != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Count);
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
	public void MergeFrom(RefreshInfo _1)
	{
		if (_1 != null)
		{
			if (_1.CharacterType != JiuRuProCharacterGroupType.JiuRuProCharacterGroupType_Normal)
			{
				CharacterType = _1.CharacterType;
			}
			if (_1.Count != 0)
			{
				Count = _1.Count;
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
				CharacterType_ = (JiuRuProCharacterGroupType)_1.ReadEnum();
				break;
			case 16u:
				Count = _1.ReadInt32();
				break;
			}
		}
	}
}
