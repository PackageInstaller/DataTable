using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CustomizedCharUnEquipSkillReq : IMessage<CustomizedCharUnEquipSkillReq>, IMessage, IEquatable<CustomizedCharUnEquipSkillReq>, IDeepCloneable<CustomizedCharUnEquipSkillReq>
{
	private static readonly MessageParser<CustomizedCharUnEquipSkillReq> _parser = new MessageParser<CustomizedCharUnEquipSkillReq>(() => new CustomizedCharUnEquipSkillReq());

	private UnknownFieldSet _unknownFields;

	public const int CharIdFieldNumber = 1;

	private int CharId_;

	public const int SkillIdFieldNumber = 2;

	private int SkillId_;

	public const int ActiveFieldNumber = 3;

	private bool Active_;

	public const int FromBattleFieldNumber = 4;

	private bool FromBattle_;

	[DebuggerNonUserCode]
	public static MessageParser<CustomizedCharUnEquipSkillReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CustomizedCharacterReflection.Descriptor.MessageTypes.get_Item(8);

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
	public int SkillId
	{
		get
		{
			return SkillId_;
		}
		set
		{
			SkillId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool Active
	{
		get
		{
			return Active_;
		}
		set
		{
			Active_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool FromBattle
	{
		get
		{
			return FromBattle_;
		}
		set
		{
			FromBattle_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CustomizedCharUnEquipSkillReq()
	{
	}

	[DebuggerNonUserCode]
	public CustomizedCharUnEquipSkillReq(CustomizedCharUnEquipSkillReq p1)
		: this()
	{
		CharId_ = p1.CharId_;
		SkillId_ = p1.SkillId_;
		Active_ = p1.Active_;
		FromBattle_ = p1.FromBattle_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CustomizedCharUnEquipSkillReq Clone()
	{
		return new CustomizedCharUnEquipSkillReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CustomizedCharUnEquipSkillReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CustomizedCharUnEquipSkillReq p1)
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
		if (SkillId != p1.SkillId)
		{
			return false;
		}
		if (Active != p1.Active)
		{
			return false;
		}
		if (FromBattle != p1.FromBattle)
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
		if (SkillId != 0)
		{
			num ^= SkillId.GetHashCode();
		}
		if (Active)
		{
			num ^= Active.GetHashCode();
		}
		if (FromBattle)
		{
			num ^= FromBattle.GetHashCode();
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
		if (SkillId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(SkillId);
		}
		if (Active)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(Active);
		}
		if (FromBattle)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(FromBattle);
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
		if (SkillId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillId);
		}
		if (Active)
		{
			num += 2;
		}
		if (FromBattle)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CustomizedCharUnEquipSkillReq p1)
	{
		if (p1 != null)
		{
			if (p1.CharId != 0)
			{
				CharId = p1.CharId;
			}
			if (p1.SkillId != 0)
			{
				SkillId = p1.SkillId;
			}
			if (p1.Active)
			{
				Active = p1.Active;
			}
			if (p1.FromBattle)
			{
				FromBattle = p1.FromBattle;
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
				SkillId = p1.ReadInt32();
				break;
			case 24u:
				Active = p1.ReadBool();
				break;
			case 32u:
				FromBattle = p1.ReadBool();
				break;
			}
		}
	}
}
