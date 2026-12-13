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
	public SouShenCharCardEquipSkillReq(SouShenCharCardEquipSkillReq _1)
		: this()
	{
		GroupId_ = _1.GroupId_;
		CharCardId_ = _1.CharCardId_;
		SkillId_ = _1.SkillId_;
		Active_ = _1.Active_;
		EquipSkill_ = _1.EquipSkill_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenCharCardEquipSkillReq Clone()
	{
		return new SouShenCharCardEquipSkillReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SouShenCharCardEquipSkillReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenCharCardEquipSkillReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (GroupId != _1.GroupId)
		{
			return false;
		}
		if (CharCardId != _1.CharCardId)
		{
			return false;
		}
		if (SkillId != _1.SkillId)
		{
			return false;
		}
		if (Active != _1.Active)
		{
			return false;
		}
		if (EquipSkill != _1.EquipSkill)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (GroupId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(GroupId);
		}
		if (CharCardId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(CharCardId);
		}
		if (SkillId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(SkillId);
		}
		if (Active)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(Active);
		}
		if (EquipSkill)
		{
			_1.WriteRawTag(40);
			_1.WriteBool(EquipSkill);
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
	public void MergeFrom(SouShenCharCardEquipSkillReq _1)
	{
		if (_1 != null)
		{
			if (_1.GroupId != 0)
			{
				GroupId = _1.GroupId;
			}
			if (_1.CharCardId != 0)
			{
				CharCardId = _1.CharCardId;
			}
			if (_1.SkillId != 0)
			{
				SkillId = _1.SkillId;
			}
			if (_1.Active)
			{
				Active = _1.Active;
			}
			if (_1.EquipSkill)
			{
				EquipSkill = _1.EquipSkill;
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
				GroupId = _1.ReadInt32();
				break;
			case 16u:
				CharCardId = _1.ReadInt32();
				break;
			case 24u:
				SkillId = _1.ReadInt32();
				break;
			case 32u:
				Active = _1.ReadBool();
				break;
			case 40u:
				EquipSkill = _1.ReadBool();
				break;
			}
		}
	}
}
