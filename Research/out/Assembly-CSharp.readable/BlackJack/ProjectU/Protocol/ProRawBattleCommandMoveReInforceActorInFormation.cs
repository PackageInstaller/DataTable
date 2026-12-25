using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProRawBattleCommandMoveReInforceActorInFormation : IMessage<ProRawBattleCommandMoveReInforceActorInFormation>, IMessage, IEquatable<ProRawBattleCommandMoveReInforceActorInFormation>, IDeepCloneable<ProRawBattleCommandMoveReInforceActorInFormation>
{
	private static readonly MessageParser<ProRawBattleCommandMoveReInforceActorInFormation> _parser = new MessageParser<ProRawBattleCommandMoveReInforceActorInFormation>(() => new ProRawBattleCommandMoveReInforceActorInFormation());

	private UnknownFieldSet _unknownFields;

	public const int ControllerIdFieldNumber = 1;

	private int ControllerId_;

	public const int SkillId1FieldNumber = 2;

	private int SkillId1_;

	public const int SkillId2FieldNumber = 3;

	private int SkillId2_;

	[DebuggerNonUserCode]
	public static MessageParser<ProRawBattleCommandMoveReInforceActorInFormation> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameSessionReflection.Descriptor.MessageTypes.get_Item(38);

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
	public int SkillId1
	{
		get
		{
			return SkillId1_;
		}
		set
		{
			SkillId1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SkillId2
	{
		get
		{
			return SkillId2_;
		}
		set
		{
			SkillId2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandMoveReInforceActorInFormation()
	{
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandMoveReInforceActorInFormation(ProRawBattleCommandMoveReInforceActorInFormation p1)
		: this()
	{
		ControllerId_ = p1.ControllerId_;
		SkillId1_ = p1.SkillId1_;
		SkillId2_ = p1.SkillId2_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandMoveReInforceActorInFormation Clone()
	{
		return new ProRawBattleCommandMoveReInforceActorInFormation(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProRawBattleCommandMoveReInforceActorInFormation);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRawBattleCommandMoveReInforceActorInFormation p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ControllerId != p1.ControllerId)
		{
			return false;
		}
		if (SkillId1 != p1.SkillId1)
		{
			return false;
		}
		if (SkillId2 != p1.SkillId2)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ControllerId != 0)
		{
			num ^= ControllerId.GetHashCode();
		}
		if (SkillId1 != 0)
		{
			num ^= SkillId1.GetHashCode();
		}
		if (SkillId2 != 0)
		{
			num ^= SkillId2.GetHashCode();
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
		if (ControllerId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ControllerId);
		}
		if (SkillId1 != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(SkillId1);
		}
		if (SkillId2 != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(SkillId2);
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
		if (ControllerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ControllerId);
		}
		if (SkillId1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillId1);
		}
		if (SkillId2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillId2);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProRawBattleCommandMoveReInforceActorInFormation p1)
	{
		if (p1 != null)
		{
			if (p1.ControllerId != 0)
			{
				ControllerId = p1.ControllerId;
			}
			if (p1.SkillId1 != 0)
			{
				SkillId1 = p1.SkillId1;
			}
			if (p1.SkillId2 != 0)
			{
				SkillId2 = p1.SkillId2;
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
				ControllerId = p1.ReadInt32();
				break;
			case 16u:
				SkillId1 = p1.ReadInt32();
				break;
			case 24u:
				SkillId2 = p1.ReadInt32();
				break;
			}
		}
	}
}
