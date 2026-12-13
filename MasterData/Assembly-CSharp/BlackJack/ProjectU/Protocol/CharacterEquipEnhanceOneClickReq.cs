using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CharacterEquipEnhanceOneClickReq : IMessage<CharacterEquipEnhanceOneClickReq>, IMessage, IEquatable<CharacterEquipEnhanceOneClickReq>, IDeepCloneable<CharacterEquipEnhanceOneClickReq>
{
	private static readonly MessageParser<CharacterEquipEnhanceOneClickReq> _parser = new MessageParser<CharacterEquipEnhanceOneClickReq>(() => new CharacterEquipEnhanceOneClickReq());

	private UnknownFieldSet _unknownFields;

	public const int CharIdFieldNumber = 1;

	private int CharId_;

	public const int EquipTypeFieldNumber = 2;

	private int EquipType_;

	public const int DestLevelFieldNumber = 3;

	private int DestLevel_;

	[DebuggerNonUserCode]
	public static MessageParser<CharacterEquipEnhanceOneClickReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CharacterReflection.Descriptor.MessageTypes.get_Item(72);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EquipType
	{
		get
		{
			return EquipType_;
		}
		set
		{
			EquipType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DestLevel
	{
		get
		{
			return DestLevel_;
		}
		set
		{
			DestLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CharacterEquipEnhanceOneClickReq()
	{
	}

	[DebuggerNonUserCode]
	public CharacterEquipEnhanceOneClickReq(CharacterEquipEnhanceOneClickReq _1)
		: this()
	{
		CharId_ = _1.CharId_;
		EquipType_ = _1.EquipType_;
		DestLevel_ = _1.DestLevel_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CharacterEquipEnhanceOneClickReq Clone()
	{
		return new CharacterEquipEnhanceOneClickReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CharacterEquipEnhanceOneClickReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CharacterEquipEnhanceOneClickReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CharId != _1.CharId)
		{
			return false;
		}
		if (EquipType != _1.EquipType)
		{
			return false;
		}
		if (DestLevel != _1.DestLevel)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (EquipType != 0)
		{
			num ^= EquipType.GetHashCode();
		}
		if (DestLevel != 0)
		{
			num ^= DestLevel.GetHashCode();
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
		if (CharId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CharId);
		}
		if (EquipType != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(EquipType);
		}
		if (DestLevel != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(DestLevel);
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
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (EquipType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EquipType);
		}
		if (DestLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DestLevel);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CharacterEquipEnhanceOneClickReq _1)
	{
		if (_1 != null)
		{
			if (_1.CharId != 0)
			{
				CharId = _1.CharId;
			}
			if (_1.EquipType != 0)
			{
				EquipType = _1.EquipType;
			}
			if (_1.DestLevel != 0)
			{
				DestLevel = _1.DestLevel;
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
				CharId = _1.ReadInt32();
				break;
			case 16u:
				EquipType = _1.ReadInt32();
				break;
			case 24u:
				DestLevel = _1.ReadInt32();
				break;
			}
		}
	}
}
