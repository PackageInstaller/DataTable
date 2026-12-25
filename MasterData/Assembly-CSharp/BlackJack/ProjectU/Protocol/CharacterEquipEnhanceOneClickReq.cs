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
	public CharacterEquipEnhanceOneClickReq(CharacterEquipEnhanceOneClickReq p1)
		: this()
	{
		CharId_ = p1.CharId_;
		EquipType_ = p1.EquipType_;
		DestLevel_ = p1.DestLevel_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CharacterEquipEnhanceOneClickReq Clone()
	{
		return new CharacterEquipEnhanceOneClickReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CharacterEquipEnhanceOneClickReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CharacterEquipEnhanceOneClickReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CharId != p1.CharId)
		{
			return false;
		}
		if (EquipType != p1.EquipType)
		{
			return false;
		}
		if (DestLevel != p1.DestLevel)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (CharId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CharId);
		}
		if (EquipType != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(EquipType);
		}
		if (DestLevel != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(DestLevel);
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
	public void MergeFrom(CharacterEquipEnhanceOneClickReq p1)
	{
		if (p1 != null)
		{
			if (p1.CharId != 0)
			{
				CharId = p1.CharId;
			}
			if (p1.EquipType != 0)
			{
				EquipType = p1.EquipType;
			}
			if (p1.DestLevel != 0)
			{
				DestLevel = p1.DestLevel;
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
				CharId = p1.ReadInt32();
				break;
			case 16u:
				EquipType = p1.ReadInt32();
				break;
			case 24u:
				DestLevel = p1.ReadInt32();
				break;
			}
		}
	}
}
