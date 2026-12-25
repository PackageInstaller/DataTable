using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SouShenCharCardEquipSkillAck : IMessage<SouShenCharCardEquipSkillAck>, IMessage, IEquatable<SouShenCharCardEquipSkillAck>, IDeepCloneable<SouShenCharCardEquipSkillAck>
{
	private static readonly MessageParser<SouShenCharCardEquipSkillAck> _parser = new MessageParser<SouShenCharCardEquipSkillAck>(() => new SouShenCharCardEquipSkillAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int GroupIdFieldNumber = 2;

	private int GroupId_;

	public const int CharCardIdFieldNumber = 3;

	private int CharCardId_;

	public const int SkillIdFieldNumber = 4;

	private int SkillId_;

	public const int ActiveFieldNumber = 5;

	private bool Active_;

	public const int EquipSkillFieldNumber = 6;

	private bool EquipSkill_;

	[DebuggerNonUserCode]
	public static MessageParser<SouShenCharCardEquipSkillAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SouShenReflection.Descriptor.MessageTypes.get_Item(19);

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
	public SouShenCharCardEquipSkillAck()
	{
	}

	[DebuggerNonUserCode]
	public SouShenCharCardEquipSkillAck(SouShenCharCardEquipSkillAck p1)
		: this()
	{
		Result_ = p1.Result_;
		GroupId_ = p1.GroupId_;
		CharCardId_ = p1.CharCardId_;
		SkillId_ = p1.SkillId_;
		Active_ = p1.Active_;
		EquipSkill_ = p1.EquipSkill_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenCharCardEquipSkillAck Clone()
	{
		return new SouShenCharCardEquipSkillAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SouShenCharCardEquipSkillAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenCharCardEquipSkillAck p1)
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
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (GroupId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(GroupId);
		}
		if (CharCardId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CharCardId);
		}
		if (SkillId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(SkillId);
		}
		if (Active)
		{
			p1.WriteRawTag(40);
			p1.WriteBool(Active);
		}
		if (EquipSkill)
		{
			p1.WriteRawTag(48);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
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
	public void MergeFrom(SouShenCharCardEquipSkillAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				GroupId = p1.ReadInt32();
				break;
			case 24u:
				CharCardId = p1.ReadInt32();
				break;
			case 32u:
				SkillId = p1.ReadInt32();
				break;
			case 40u:
				Active = p1.ReadBool();
				break;
			case 48u:
				EquipSkill = p1.ReadBool();
				break;
			}
		}
	}
}
