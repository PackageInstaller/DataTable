using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class DivineWeaponEnhanceReq : IMessage<DivineWeaponEnhanceReq>, IMessage, IEquatable<DivineWeaponEnhanceReq>, IDeepCloneable<DivineWeaponEnhanceReq>
{
	private static readonly MessageParser<DivineWeaponEnhanceReq> _parser = new MessageParser<DivineWeaponEnhanceReq>(() => new DivineWeaponEnhanceReq());

	private UnknownFieldSet _unknownFields;

	public const int CharacterIdFieldNumber = 1;

	private int CharacterId_;

	public const int GroupTypeFieldNumber = 2;

	private int GroupType_;

	public const int IndexFieldNumber = 3;

	private int Index_;

	[DebuggerNonUserCode]
	public static MessageParser<DivineWeaponEnhanceReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CharacterReflection.Descriptor.MessageTypes.get_Item(56);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public DivineWeaponEnhanceReq()
	{
	}

	[DebuggerNonUserCode]
	public DivineWeaponEnhanceReq(DivineWeaponEnhanceReq p1)
		: this()
	{
		CharacterId_ = p1.CharacterId_;
		GroupType_ = p1.GroupType_;
		Index_ = p1.Index_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public DivineWeaponEnhanceReq Clone()
	{
		return new DivineWeaponEnhanceReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as DivineWeaponEnhanceReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(DivineWeaponEnhanceReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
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
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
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
		if (CharacterId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CharacterId);
		}
		if (GroupType != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(GroupType);
		}
		if (Index != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Index);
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DivineWeaponEnhanceReq p1)
	{
		if (p1 != null)
		{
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
				CharacterId = p1.ReadInt32();
				break;
			case 16u:
				GroupType = p1.ReadInt32();
				break;
			case 24u:
				Index = p1.ReadInt32();
				break;
			}
		}
	}
}
