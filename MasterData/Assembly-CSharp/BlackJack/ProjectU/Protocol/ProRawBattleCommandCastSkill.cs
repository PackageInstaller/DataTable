using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProRawBattleCommandCastSkill : IMessage<ProRawBattleCommandCastSkill>, IMessage, IEquatable<ProRawBattleCommandCastSkill>, IDeepCloneable<ProRawBattleCommandCastSkill>
{
	private static readonly MessageParser<ProRawBattleCommandCastSkill> _parser = new MessageParser<ProRawBattleCommandCastSkill>(() => new ProRawBattleCommandCastSkill());

	private UnknownFieldSet _unknownFields;

	public const int ControllerIdFieldNumber = 1;

	private int ControllerId_;

	public const int ActorIdFieldNumber = 2;

	private int ActorId_;

	public const int SkillIdFieldNumber = 3;

	private int SkillId_;

	public const int MoveLocationFieldNumber = 4;

	private ProGrid2D MoveLocation_;

	public const int CastLocation1FieldNumber = 5;

	private ProGrid2D CastLocation1_;

	public const int CastLocation2FieldNumber = 6;

	private ProGrid2D CastLocation2_;

	public const int FightStepFieldNumber = 7;

	private int FightStep_;

	public const int UsedPublicInputTimeOutFieldNumber = 8;

	private uint UsedPublicInputTimeOut_;

	public const int ExecuteTimeFieldNumber = 9;

	private long ExecuteTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ProRawBattleCommandCastSkill> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameSessionReflection.Descriptor.MessageTypes.get_Item(16);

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
	public ProGrid2D MoveLocation
	{
		get
		{
			return MoveLocation_;
		}
		set
		{
			MoveLocation_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGrid2D CastLocation1
	{
		get
		{
			return CastLocation1_;
		}
		set
		{
			CastLocation1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGrid2D CastLocation2
	{
		get
		{
			return CastLocation2_;
		}
		set
		{
			CastLocation2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FightStep
	{
		get
		{
			return FightStep_;
		}
		set
		{
			FightStep_ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint UsedPublicInputTimeOut
	{
		get
		{
			return UsedPublicInputTimeOut_;
		}
		set
		{
			UsedPublicInputTimeOut_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long ExecuteTime
	{
		get
		{
			return ExecuteTime_;
		}
		set
		{
			ExecuteTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandCastSkill()
	{
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandCastSkill(ProRawBattleCommandCastSkill p1)
		: this()
	{
		ControllerId_ = p1.ControllerId_;
		ActorId_ = p1.ActorId_;
		SkillId_ = p1.SkillId_;
		MoveLocation_ = ((p1.MoveLocation_ != null) ? p1.MoveLocation_.Clone() : null);
		CastLocation1_ = ((p1.CastLocation1_ != null) ? p1.CastLocation1_.Clone() : null);
		CastLocation2_ = ((p1.CastLocation2_ != null) ? p1.CastLocation2_.Clone() : null);
		FightStep_ = p1.FightStep_;
		UsedPublicInputTimeOut_ = p1.UsedPublicInputTimeOut_;
		ExecuteTime_ = p1.ExecuteTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandCastSkill Clone()
	{
		return new ProRawBattleCommandCastSkill(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProRawBattleCommandCastSkill);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRawBattleCommandCastSkill p1)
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
		if (ActorId != p1.ActorId)
		{
			return false;
		}
		if (SkillId != p1.SkillId)
		{
			return false;
		}
		if (!object.Equals(MoveLocation, p1.MoveLocation))
		{
			return false;
		}
		if (!object.Equals(CastLocation1, p1.CastLocation1))
		{
			return false;
		}
		if (!object.Equals(CastLocation2, p1.CastLocation2))
		{
			return false;
		}
		if (FightStep != p1.FightStep)
		{
			return false;
		}
		if (UsedPublicInputTimeOut != p1.UsedPublicInputTimeOut)
		{
			return false;
		}
		if (ExecuteTime != p1.ExecuteTime)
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
		if (ActorId != 0)
		{
			num ^= ActorId.GetHashCode();
		}
		if (SkillId != 0)
		{
			num ^= SkillId.GetHashCode();
		}
		if (MoveLocation_ != null)
		{
			num ^= MoveLocation.GetHashCode();
		}
		if (CastLocation1_ != null)
		{
			num ^= CastLocation1.GetHashCode();
		}
		if (CastLocation2_ != null)
		{
			num ^= CastLocation2.GetHashCode();
		}
		if (FightStep != 0)
		{
			num ^= FightStep.GetHashCode();
		}
		if (UsedPublicInputTimeOut != 0)
		{
			num ^= UsedPublicInputTimeOut.GetHashCode();
		}
		if (ExecuteTime != 0L)
		{
			num ^= ExecuteTime.GetHashCode();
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
		if (ActorId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ActorId);
		}
		if (SkillId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(SkillId);
		}
		if (MoveLocation_ != null)
		{
			p1.WriteRawTag(34);
			p1.WriteMessage(MoveLocation);
		}
		if (CastLocation1_ != null)
		{
			p1.WriteRawTag(42);
			p1.WriteMessage(CastLocation1);
		}
		if (CastLocation2_ != null)
		{
			p1.WriteRawTag(50);
			p1.WriteMessage(CastLocation2);
		}
		if (FightStep != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(FightStep);
		}
		if (UsedPublicInputTimeOut != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteUInt32(UsedPublicInputTimeOut);
		}
		if (ExecuteTime != 0L)
		{
			p1.WriteRawTag(72);
			p1.WriteInt64(ExecuteTime);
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
		if (ActorId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActorId);
		}
		if (SkillId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillId);
		}
		if (MoveLocation_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MoveLocation);
		}
		if (CastLocation1_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CastLocation1);
		}
		if (CastLocation2_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CastLocation2);
		}
		if (FightStep != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FightStep);
		}
		if (UsedPublicInputTimeOut != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(UsedPublicInputTimeOut);
		}
		if (ExecuteTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ExecuteTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProRawBattleCommandCastSkill p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ControllerId != 0)
		{
			ControllerId = p1.ControllerId;
		}
		if (p1.ActorId != 0)
		{
			ActorId = p1.ActorId;
		}
		if (p1.SkillId != 0)
		{
			SkillId = p1.SkillId;
		}
		if (p1.MoveLocation_ != null)
		{
			if (MoveLocation_ == null)
			{
				MoveLocation_ = new ProGrid2D();
			}
			MoveLocation.MergeFrom(p1.MoveLocation);
		}
		if (p1.CastLocation1_ != null)
		{
			if (CastLocation1_ == null)
			{
				CastLocation1_ = new ProGrid2D();
			}
			CastLocation1.MergeFrom(p1.CastLocation1);
		}
		if (p1.CastLocation2_ != null)
		{
			if (CastLocation2_ == null)
			{
				CastLocation2_ = new ProGrid2D();
			}
			CastLocation2.MergeFrom(p1.CastLocation2);
		}
		if (p1.FightStep != 0)
		{
			FightStep = p1.FightStep;
		}
		if (p1.UsedPublicInputTimeOut != 0)
		{
			UsedPublicInputTimeOut = p1.UsedPublicInputTimeOut;
		}
		if (p1.ExecuteTime != 0L)
		{
			ExecuteTime = p1.ExecuteTime;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				ActorId = p1.ReadInt32();
				break;
			case 24u:
				SkillId = p1.ReadInt32();
				break;
			case 34u:
				if (MoveLocation_ == null)
				{
					MoveLocation_ = new ProGrid2D();
				}
				p1.ReadMessage(MoveLocation_);
				break;
			case 42u:
				if (CastLocation1_ == null)
				{
					CastLocation1_ = new ProGrid2D();
				}
				p1.ReadMessage(CastLocation1_);
				break;
			case 50u:
				if (CastLocation2_ == null)
				{
					CastLocation2_ = new ProGrid2D();
				}
				p1.ReadMessage(CastLocation2_);
				break;
			case 56u:
				FightStep = p1.ReadInt32();
				break;
			case 64u:
				UsedPublicInputTimeOut = p1.ReadUInt32();
				break;
			case 72u:
				ExecuteTime = p1.ReadInt64();
				break;
			}
		}
	}
}
