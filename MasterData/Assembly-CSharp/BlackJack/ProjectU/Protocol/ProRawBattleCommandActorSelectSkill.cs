using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProRawBattleCommandActorSelectSkill : IMessage<ProRawBattleCommandActorSelectSkill>, IMessage, IEquatable<ProRawBattleCommandActorSelectSkill>, IDeepCloneable<ProRawBattleCommandActorSelectSkill>
{
	private static readonly MessageParser<ProRawBattleCommandActorSelectSkill> _parser = new MessageParser<ProRawBattleCommandActorSelectSkill>(() => new ProRawBattleCommandActorSelectSkill());

	private UnknownFieldSet _unknownFields;

	public const int ControllerIdFieldNumber = 1;

	private int ControllerId_;

	public const int ActorIdFieldNumber = 2;

	private int ActorId_;

	public const int SkillTypeFieldNumber = 3;

	private int SkillType_;

	public const int SkillIdFieldNumber = 4;

	private int SkillId_;

	public const int IsSelectFieldNumber = 5;

	private bool IsSelect_;

	[DebuggerNonUserCode]
	public static MessageParser<ProRawBattleCommandActorSelectSkill> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameSessionReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ControllerId
	{
		get
		{
			return ControllerId_;
		}
		set
		{
			ControllerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ActorId
	{
		get
		{
			return ActorId_;
		}
		set
		{
			ActorId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SkillType
	{
		get
		{
			return SkillType_;
		}
		set
		{
			SkillType_ = value;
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
	public bool IsSelect
	{
		get
		{
			return IsSelect_;
		}
		set
		{
			IsSelect_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandActorSelectSkill()
	{
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandActorSelectSkill(ProRawBattleCommandActorSelectSkill _1)
		: this()
	{
		ControllerId_ = _1.ControllerId_;
		ActorId_ = _1.ActorId_;
		SkillType_ = _1.SkillType_;
		SkillId_ = _1.SkillId_;
		IsSelect_ = _1.IsSelect_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandActorSelectSkill Clone()
	{
		return new ProRawBattleCommandActorSelectSkill(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProRawBattleCommandActorSelectSkill);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRawBattleCommandActorSelectSkill _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ControllerId != _1.ControllerId)
		{
			return false;
		}
		if (ActorId != _1.ActorId)
		{
			return false;
		}
		if (SkillType != _1.SkillType)
		{
			return false;
		}
		if (SkillId != _1.SkillId)
		{
			return false;
		}
		if (IsSelect != _1.IsSelect)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ControllerId != 0)
		{
			num ^= ControllerId.GetHashCode();
		}
		if (ActorId != 0)
		{
			num ^= ActorId.GetHashCode();
		}
		if (SkillType != 0)
		{
			num ^= SkillType.GetHashCode();
		}
		if (SkillId != 0)
		{
			num ^= SkillId.GetHashCode();
		}
		if (IsSelect)
		{
			num ^= IsSelect.GetHashCode();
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
		if (ControllerId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(ControllerId);
		}
		if (ActorId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ActorId);
		}
		if (SkillType != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(SkillType);
		}
		if (SkillId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(SkillId);
		}
		if (IsSelect)
		{
			_1.WriteRawTag(40);
			_1.WriteBool(IsSelect);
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
		if (ControllerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ControllerId);
		}
		if (ActorId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActorId);
		}
		if (SkillType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillType);
		}
		if (SkillId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillId);
		}
		if (IsSelect)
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
	public void MergeFrom(ProRawBattleCommandActorSelectSkill _1)
	{
		if (_1 != null)
		{
			if (_1.ControllerId != 0)
			{
				ControllerId = _1.ControllerId;
			}
			if (_1.ActorId != 0)
			{
				ActorId = _1.ActorId;
			}
			if (_1.SkillType != 0)
			{
				SkillType = _1.SkillType;
			}
			if (_1.SkillId != 0)
			{
				SkillId = _1.SkillId;
			}
			if (_1.IsSelect)
			{
				IsSelect = _1.IsSelect;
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
				ControllerId = _1.ReadInt32();
				break;
			case 16u:
				ActorId = _1.ReadInt32();
				break;
			case 24u:
				SkillType = _1.ReadInt32();
				break;
			case 32u:
				SkillId = _1.ReadInt32();
				break;
			case 40u:
				IsSelect = _1.ReadBool();
				break;
			}
		}
	}
}
