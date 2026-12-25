using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProRawBattleCommandRemoveReInforceActorInFormation : IMessage<ProRawBattleCommandRemoveReInforceActorInFormation>, IMessage, IEquatable<ProRawBattleCommandRemoveReInforceActorInFormation>, IDeepCloneable<ProRawBattleCommandRemoveReInforceActorInFormation>
{
	private static readonly MessageParser<ProRawBattleCommandRemoveReInforceActorInFormation> _parser = new MessageParser<ProRawBattleCommandRemoveReInforceActorInFormation>(() => new ProRawBattleCommandRemoveReInforceActorInFormation());

	private UnknownFieldSet _unknownFields;

	public const int ControllerIdFieldNumber = 1;

	private int ControllerId_;

	public const int CharIdFieldNumber = 2;

	private int CharId_;

	public const int SkillIdFieldNumber = 3;

	private int SkillId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProRawBattleCommandRemoveReInforceActorInFormation> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameSessionReflection.Descriptor.MessageTypes.get_Item(37);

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
	public ProRawBattleCommandRemoveReInforceActorInFormation()
	{
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandRemoveReInforceActorInFormation(ProRawBattleCommandRemoveReInforceActorInFormation p1)
		: this()
	{
		ControllerId_ = p1.ControllerId_;
		CharId_ = p1.CharId_;
		SkillId_ = p1.SkillId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandRemoveReInforceActorInFormation Clone()
	{
		return new ProRawBattleCommandRemoveReInforceActorInFormation(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProRawBattleCommandRemoveReInforceActorInFormation);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRawBattleCommandRemoveReInforceActorInFormation p1)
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
		if (CharId != p1.CharId)
		{
			return false;
		}
		if (SkillId != p1.SkillId)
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
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (SkillId != 0)
		{
			num ^= SkillId.GetHashCode();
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
		if (CharId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(CharId);
		}
		if (SkillId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(SkillId);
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
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (SkillId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProRawBattleCommandRemoveReInforceActorInFormation p1)
	{
		if (p1 != null)
		{
			if (p1.ControllerId != 0)
			{
				ControllerId = p1.ControllerId;
			}
			if (p1.CharId != 0)
			{
				CharId = p1.CharId;
			}
			if (p1.SkillId != 0)
			{
				SkillId = p1.SkillId;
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
				CharId = p1.ReadInt32();
				break;
			case 24u:
				SkillId = p1.ReadInt32();
				break;
			}
		}
	}
}
