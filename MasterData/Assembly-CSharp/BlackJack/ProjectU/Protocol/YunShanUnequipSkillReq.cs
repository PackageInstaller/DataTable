using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class YunShanUnequipSkillReq : IMessage<YunShanUnequipSkillReq>, IMessage, IEquatable<YunShanUnequipSkillReq>, IDeepCloneable<YunShanUnequipSkillReq>
{
	private static readonly MessageParser<YunShanUnequipSkillReq> _parser = new MessageParser<YunShanUnequipSkillReq>(() => new YunShanUnequipSkillReq());

	private UnknownFieldSet _unknownFields;

	public const int EntryIdFieldNumber = 1;

	private int EntryId_;

	public const int CharIdFieldNumber = 2;

	private int CharId_;

	public const int SkillIdFieldNumber = 3;

	private int SkillId_;

	public const int IsActiveSkillFieldNumber = 4;

	private bool IsActiveSkill_;

	[DebuggerNonUserCode]
	public static MessageParser<YunShanUnequipSkillReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => YunShanReflection.Descriptor.MessageTypes.get_Item(22);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public YunShanUnequipSkillReq()
	{
	}

	[DebuggerNonUserCode]
	public YunShanUnequipSkillReq(YunShanUnequipSkillReq _1)
		: this()
	{
		EntryId_ = _1.EntryId_;
		CharId_ = _1.CharId_;
		SkillId_ = _1.SkillId_;
		IsActiveSkill_ = _1.IsActiveSkill_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public YunShanUnequipSkillReq Clone()
	{
		return new YunShanUnequipSkillReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as YunShanUnequipSkillReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(YunShanUnequipSkillReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (EntryId != _1.EntryId)
		{
			return false;
		}
		if (CharId != _1.CharId)
		{
			return false;
		}
		if (SkillId != _1.SkillId)
		{
			return false;
		}
		if (IsActiveSkill != _1.IsActiveSkill)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (EntryId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(EntryId);
		}
		if (CharId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(CharId);
		}
		if (SkillId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(SkillId);
		}
		if (IsActiveSkill)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(IsActiveSkill);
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
	public void MergeFrom(YunShanUnequipSkillReq _1)
	{
		if (_1 != null)
		{
			if (_1.EntryId != 0)
			{
				EntryId = _1.EntryId;
			}
			if (_1.CharId != 0)
			{
				CharId = _1.CharId;
			}
			if (_1.SkillId != 0)
			{
				SkillId = _1.SkillId;
			}
			if (_1.IsActiveSkill)
			{
				IsActiveSkill = _1.IsActiveSkill;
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
				EntryId = _1.ReadInt32();
				break;
			case 16u:
				CharId = _1.ReadInt32();
				break;
			case 24u:
				SkillId = _1.ReadInt32();
				break;
			case 32u:
				IsActiveSkill = _1.ReadBool();
				break;
			}
		}
	}
}
