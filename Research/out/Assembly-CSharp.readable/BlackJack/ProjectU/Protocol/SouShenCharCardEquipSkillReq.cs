using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SouShenCharCardEquipSkillReq : IMessage<SouShenCharCardEquipSkillReq>, IMessage, IEquatable<SouShenCharCardEquipSkillReq>, IDeepCloneable<SouShenCharCardEquipSkillReq>
{
	private static readonly MessageParser<SouShenCharCardEquipSkillReq> _parser = new MessageParser<SouShenCharCardEquipSkillReq>(() => new SouShenCharCardEquipSkillReq());

	private UnknownFieldSet _unknownFields;

	public const int GroupIdFieldNumber = 1;

	private int GroupId_;

	public const int CharCardIdFieldNumber = 2;

	private int CharCardId_;

	public const int SkillIdFieldNumber = 3;

	private int SkillId_;

	public const int ActiveFieldNumber = 4;

	private bool Active_;

	public const int EquipSkillFieldNumber = 5;

	private bool EquipSkill_;

	[DebuggerNonUserCode]
	public static MessageParser<SouShenCharCardEquipSkillReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SouShenReflection.Descriptor.MessageTypes.get_Item(18);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int GroupId
	{
		get
		{
			return GroupId_;
		}
		set
		{
			GroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharCardId
	{
		get
		{
			return CharCardId_;
		}
		set
		{
			CharCardId_ = value;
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
	public bool EquipSkill
	{
		get
		{
			return EquipSkill_;
		}
		set
		{
			EquipSkill_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SouShenCharCardEquipSkillReq()
	{
	}

	[DebuggerNonUserCode]
	public SouShenCharCardEquipSkillReq(SouShenCharCardEquipSkillReq p1)
		: this()
	{
		GroupId_ = p1.GroupId_;
		CharCardId_ = p1.CharCardId_;
		SkillId_ = p1.SkillId_;
		Active_ = p1.Active_;
		EquipSkill_ = p1.EquipSkill_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenCharCardEquipSkillReq Clone()
	{
		return new SouShenCharCardEquipSkillReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SouShenCharCardEquipSkillReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenCharCardEquipSkillReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (GroupId != p1.GroupId)
		{
			return false;
		}
		if (CharCardId != p1.CharCardId)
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
		if (EquipSkill != p1.EquipSkill)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GroupId != 0)
		{
			num ^= GroupId.GetHashCode();
		}
		if (CharCardId != 0)
		{
			num ^= CharCardId.GetHashCode();
		}
		if (SkillId != 0)
		{
			num ^= SkillId.GetHashCode();
		}
		if (Active)
		{
			num ^= Active.GetHashCode();
		}
		if (EquipSkill)
		{
			num ^= EquipSkill.GetHashCode();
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
		if (GroupId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(GroupId);
		}
		if (CharCardId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(CharCardId);
		}
		if (SkillId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(SkillId);
		}
		if (Active)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(Active);
		}
		if (EquipSkill)
		{
			p1.WriteRawTag(40);
			p1.WriteBool(EquipSkill);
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
		if (GroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupId);
		}
		if (CharCardId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharCardId);
		}
		if (SkillId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillId);
		}
		if (Active)
		{
			num += 2;
		}
		if (EquipSkill)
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
	public void MergeFrom(SouShenCharCardEquipSkillReq p1)
	{
		if (p1 != null)
		{
			if (p1.GroupId != 0)
			{
				GroupId = p1.GroupId;
			}
			if (p1.CharCardId != 0)
			{
				CharCardId = p1.CharCardId;
			}
			if (p1.SkillId != 0)
			{
				SkillId = p1.SkillId;
			}
			if (p1.Active)
			{
				Active = p1.Active;
			}
			if (p1.EquipSkill)
			{
				EquipSkill = p1.EquipSkill;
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
				GroupId = p1.ReadInt32();
				break;
			case 16u:
				CharCardId = p1.ReadInt32();
				break;
			case 24u:
				SkillId = p1.ReadInt32();
				break;
			case 32u:
				Active = p1.ReadBool();
				break;
			case 40u:
				EquipSkill = p1.ReadBool();
				break;
			}
		}
	}
}
