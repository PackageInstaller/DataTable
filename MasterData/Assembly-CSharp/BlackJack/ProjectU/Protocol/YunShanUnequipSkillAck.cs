using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class YunShanUnequipSkillAck : IMessage<YunShanUnequipSkillAck>, IMessage, IEquatable<YunShanUnequipSkillAck>, IDeepCloneable<YunShanUnequipSkillAck>
{
	private static readonly MessageParser<YunShanUnequipSkillAck> _parser = new MessageParser<YunShanUnequipSkillAck>(() => new YunShanUnequipSkillAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int EntryIdFieldNumber = 2;

	private int EntryId_;

	public const int CharIdFieldNumber = 3;

	private int CharId_;

	public const int SkillIdFieldNumber = 4;

	private int SkillId_;

	public const int IsActiveSkillFieldNumber = 5;

	private bool IsActiveSkill_;

	[DebuggerNonUserCode]
	public static MessageParser<YunShanUnequipSkillAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => YunShanReflection.Descriptor.MessageTypes.get_Item(23);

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
	public int EntryId
	{
		get
		{
			return EntryId_;
		}
		set
		{
			EntryId_ = value;
		}
	}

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
	public bool IsActiveSkill
	{
		get
		{
			return IsActiveSkill_;
		}
		set
		{
			IsActiveSkill_ = value;
		}
	}

	[DebuggerNonUserCode]
	public YunShanUnequipSkillAck()
	{
	}

	[DebuggerNonUserCode]
	public YunShanUnequipSkillAck(YunShanUnequipSkillAck p1)
		: this()
	{
		Result_ = p1.Result_;
		EntryId_ = p1.EntryId_;
		CharId_ = p1.CharId_;
		SkillId_ = p1.SkillId_;
		IsActiveSkill_ = p1.IsActiveSkill_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public YunShanUnequipSkillAck Clone()
	{
		return new YunShanUnequipSkillAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as YunShanUnequipSkillAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(YunShanUnequipSkillAck p1)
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
		if (EntryId != p1.EntryId)
		{
			return false;
		}
		if (CharId != p1.CharId)
		{
			return false;
		}
		if (SkillId != p1.SkillId)
		{
			return false;
		}
		if (IsActiveSkill != p1.IsActiveSkill)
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
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (SkillId != 0)
		{
			num ^= SkillId.GetHashCode();
		}
		if (IsActiveSkill)
		{
			num ^= IsActiveSkill.GetHashCode();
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
		if (EntryId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(EntryId);
		}
		if (CharId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CharId);
		}
		if (SkillId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(SkillId);
		}
		if (IsActiveSkill)
		{
			p1.WriteRawTag(40);
			p1.WriteBool(IsActiveSkill);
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
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (SkillId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillId);
		}
		if (IsActiveSkill)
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
	public void MergeFrom(YunShanUnequipSkillAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.EntryId != 0)
			{
				EntryId = p1.EntryId;
			}
			if (p1.CharId != 0)
			{
				CharId = p1.CharId;
			}
			if (p1.SkillId != 0)
			{
				SkillId = p1.SkillId;
			}
			if (p1.IsActiveSkill)
			{
				IsActiveSkill = p1.IsActiveSkill;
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
				EntryId = p1.ReadInt32();
				break;
			case 24u:
				CharId = p1.ReadInt32();
				break;
			case 32u:
				SkillId = p1.ReadInt32();
				break;
			case 40u:
				IsActiveSkill = p1.ReadBool();
				break;
			}
		}
	}
}
