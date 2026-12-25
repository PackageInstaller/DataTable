using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class DivineWeaponEnhanceOneClickUpgradeAck : IMessage<DivineWeaponEnhanceOneClickUpgradeAck>, IMessage, IEquatable<DivineWeaponEnhanceOneClickUpgradeAck>, IDeepCloneable<DivineWeaponEnhanceOneClickUpgradeAck>
{
	private static readonly MessageParser<DivineWeaponEnhanceOneClickUpgradeAck> _parser = new MessageParser<DivineWeaponEnhanceOneClickUpgradeAck>(() => new DivineWeaponEnhanceOneClickUpgradeAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CharacterIdFieldNumber = 2;

	private int CharacterId_;

	public const int GroupTypeFieldNumber = 3;

	private int GroupType_;

	public const int IndexFieldNumber = 4;

	private int Index_;

	public const int LevelFieldNumber = 5;

	private int Level_;

	[DebuggerNonUserCode]
	public static MessageParser<DivineWeaponEnhanceOneClickUpgradeAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CharacterReflection.Descriptor.MessageTypes.get_Item(59);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharacterId
	{
		get
		{
			return CharacterId_;
		}
		set
		{
			CharacterId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GroupType
	{
		get
		{
			return GroupType_;
		}
		set
		{
			GroupType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Index
	{
		get
		{
			return Index_;
		}
		set
		{
			Index_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public DivineWeaponEnhanceOneClickUpgradeAck()
	{
	}

	[DebuggerNonUserCode]
	public DivineWeaponEnhanceOneClickUpgradeAck(DivineWeaponEnhanceOneClickUpgradeAck p1)
		: this()
	{
		Result_ = p1.Result_;
		CharacterId_ = p1.CharacterId_;
		GroupType_ = p1.GroupType_;
		Index_ = p1.Index_;
		Level_ = p1.Level_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public DivineWeaponEnhanceOneClickUpgradeAck Clone()
	{
		return new DivineWeaponEnhanceOneClickUpgradeAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as DivineWeaponEnhanceOneClickUpgradeAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(DivineWeaponEnhanceOneClickUpgradeAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (CharacterId != p1.CharacterId)
		{
			return false;
		}
		if (GroupType != p1.GroupType)
		{
			return false;
		}
		if (Index != p1.Index)
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (CharacterId != 0)
		{
			num ^= CharacterId.GetHashCode();
		}
		if (GroupType != 0)
		{
			num ^= GroupType.GetHashCode();
		}
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (CharacterId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(CharacterId);
		}
		if (GroupType != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(GroupType);
		}
		if (Index != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Index);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Level);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (CharacterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterId);
		}
		if (GroupType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupType);
		}
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DivineWeaponEnhanceOneClickUpgradeAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.CharacterId != 0)
			{
				CharacterId = p1.CharacterId;
			}
			if (p1.GroupType != 0)
			{
				GroupType = p1.GroupType;
			}
			if (p1.Index != 0)
			{
				Index = p1.Index;
			}
			if (p1.Level != 0)
			{
				Level = p1.Level;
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				CharacterId = p1.ReadInt32();
				break;
			case 24u:
				GroupType = p1.ReadInt32();
				break;
			case 32u:
				Index = p1.ReadInt32();
				break;
			case 40u:
				Level = p1.ReadInt32();
				break;
			}
		}
	}
}
