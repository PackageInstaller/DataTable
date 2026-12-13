using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PeakArenaPublicBoxUnequipSkillReq : IMessage<PeakArenaPublicBoxUnequipSkillReq>, IMessage, IEquatable<PeakArenaPublicBoxUnequipSkillReq>, IDeepCloneable<PeakArenaPublicBoxUnequipSkillReq>
{
	private static readonly MessageParser<PeakArenaPublicBoxUnequipSkillReq> _parser = new MessageParser<PeakArenaPublicBoxUnequipSkillReq>(() => new PeakArenaPublicBoxUnequipSkillReq());

	private UnknownFieldSet _unknownFields;

	public const int CharIdFieldNumber = 1;

	private int CharId_;

	public const int SkillIdFieldNumber = 2;

	private int SkillId_;

	public const int IsActiveSkillFieldNumber = 3;

	private bool IsActiveSkill_;

	[DebuggerNonUserCode]
	public static MessageParser<PeakArenaPublicBoxUnequipSkillReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(38);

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
	public PeakArenaPublicBoxUnequipSkillReq()
	{
	}

	[DebuggerNonUserCode]
	public PeakArenaPublicBoxUnequipSkillReq(PeakArenaPublicBoxUnequipSkillReq _1)
		: this()
	{
		CharId_ = _1.CharId_;
		SkillId_ = _1.SkillId_;
		IsActiveSkill_ = _1.IsActiveSkill_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaPublicBoxUnequipSkillReq Clone()
	{
		return new PeakArenaPublicBoxUnequipSkillReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PeakArenaPublicBoxUnequipSkillReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaPublicBoxUnequipSkillReq _1)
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
		if (CharId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CharId);
		}
		if (SkillId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(SkillId);
		}
		if (IsActiveSkill)
		{
			_1.WriteRawTag(24);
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
	public void MergeFrom(PeakArenaPublicBoxUnequipSkillReq _1)
	{
		if (_1 != null)
		{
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
				CharId = _1.ReadInt32();
				break;
			case 16u:
				SkillId = _1.ReadInt32();
				break;
			case 24u:
				IsActiveSkill = _1.ReadBool();
				break;
			}
		}
	}
}
