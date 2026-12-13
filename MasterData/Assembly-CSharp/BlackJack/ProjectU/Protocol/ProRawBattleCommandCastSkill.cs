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
	public ProRawBattleCommandCastSkill(ProRawBattleCommandCastSkill _1)
		: this()
	{
		ControllerId_ = _1.ControllerId_;
		ActorId_ = _1.ActorId_;
		SkillId_ = _1.SkillId_;
		MoveLocation_ = ((_1.MoveLocation_ != null) ? _1.MoveLocation_.Clone() : null);
		CastLocation1_ = ((_1.CastLocation1_ != null) ? _1.CastLocation1_.Clone() : null);
		CastLocation2_ = ((_1.CastLocation2_ != null) ? _1.CastLocation2_.Clone() : null);
		FightStep_ = _1.FightStep_;
		UsedPublicInputTimeOut_ = _1.UsedPublicInputTimeOut_;
		ExecuteTime_ = _1.ExecuteTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandCastSkill Clone()
	{
		return new ProRawBattleCommandCastSkill(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProRawBattleCommandCastSkill);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRawBattleCommandCastSkill _1)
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
		if (SkillId != _1.SkillId)
		{
			return false;
		}
		if (!object.Equals(MoveLocation, _1.MoveLocation))
		{
			return false;
		}
		if (!object.Equals(CastLocation1, _1.CastLocation1))
		{
			return false;
		}
		if (!object.Equals(CastLocation2, _1.CastLocation2))
		{
			return false;
		}
		if (FightStep != _1.FightStep)
		{
			return false;
		}
		if (UsedPublicInputTimeOut != _1.UsedPublicInputTimeOut)
		{
			return false;
		}
		if (ExecuteTime != _1.ExecuteTime)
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
		if (SkillId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(SkillId);
		}
		if (MoveLocation_ != null)
		{
			_1.WriteRawTag(34);
			_1.WriteMessage(MoveLocation);
		}
		if (CastLocation1_ != null)
		{
			_1.WriteRawTag(42);
			_1.WriteMessage(CastLocation1);
		}
		if (CastLocation2_ != null)
		{
			_1.WriteRawTag(50);
			_1.WriteMessage(CastLocation2);
		}
		if (FightStep != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(FightStep);
		}
		if (UsedPublicInputTimeOut != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteUInt32(UsedPublicInputTimeOut);
		}
		if (ExecuteTime != 0L)
		{
			_1.WriteRawTag(72);
			_1.WriteInt64(ExecuteTime);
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
	public void MergeFrom(ProRawBattleCommandCastSkill _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ControllerId != 0)
		{
			ControllerId = _1.ControllerId;
		}
		if (_1.ActorId != 0)
		{
			ActorId = _1.ActorId;
		}
		if (_1.SkillId != 0)
		{
			SkillId = _1.SkillId;
		}
		if (_1.MoveLocation_ != null)
		{
			if (MoveLocation_ == null)
			{
				MoveLocation_ = new ProGrid2D();
			}
			MoveLocation.MergeFrom(_1.MoveLocation);
		}
		if (_1.CastLocation1_ != null)
		{
			if (CastLocation1_ == null)
			{
				CastLocation1_ = new ProGrid2D();
			}
			CastLocation1.MergeFrom(_1.CastLocation1);
		}
		if (_1.CastLocation2_ != null)
		{
			if (CastLocation2_ == null)
			{
				CastLocation2_ = new ProGrid2D();
			}
			CastLocation2.MergeFrom(_1.CastLocation2);
		}
		if (_1.FightStep != 0)
		{
			FightStep = _1.FightStep;
		}
		if (_1.UsedPublicInputTimeOut != 0)
		{
			UsedPublicInputTimeOut = _1.UsedPublicInputTimeOut;
		}
		if (_1.ExecuteTime != 0L)
		{
			ExecuteTime = _1.ExecuteTime;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				SkillId = _1.ReadInt32();
				break;
			case 34u:
				if (MoveLocation_ == null)
				{
					MoveLocation_ = new ProGrid2D();
				}
				_1.ReadMessage(MoveLocation_);
				break;
			case 42u:
				if (CastLocation1_ == null)
				{
					CastLocation1_ = new ProGrid2D();
				}
				_1.ReadMessage(CastLocation1_);
				break;
			case 50u:
				if (CastLocation2_ == null)
				{
					CastLocation2_ = new ProGrid2D();
				}
				_1.ReadMessage(CastLocation2_);
				break;
			case 56u:
				FightStep = _1.ReadInt32();
				break;
			case 64u:
				UsedPublicInputTimeOut = _1.ReadUInt32();
				break;
			case 72u:
				ExecuteTime = _1.ReadInt64();
				break;
			}
		}
	}
}
