using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProRawBattleCommandWait : IMessage<ProRawBattleCommandWait>, IMessage, IEquatable<ProRawBattleCommandWait>, IDeepCloneable<ProRawBattleCommandWait>
{
	private static readonly MessageParser<ProRawBattleCommandWait> _parser = new MessageParser<ProRawBattleCommandWait>(() => new ProRawBattleCommandWait());

	private UnknownFieldSet _unknownFields;

	public const int ControllerIdFieldNumber = 1;

	private int ControllerId_;

	public const int ActorIdFieldNumber = 2;

	private int ActorId_;

	public const int MoveLocationFieldNumber = 3;

	private ProGrid2D MoveLocation_;

	public const int FightStepFieldNumber = 4;

	private int FightStep_;

	public const int UsedPublicInputTimeOutFieldNumber = 5;

	private uint UsedPublicInputTimeOut_;

	public const int ExecuteTimeFieldNumber = 6;

	private long ExecuteTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ProRawBattleCommandWait> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameSessionReflection.Descriptor.MessageTypes.get_Item(15);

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
	public ProRawBattleCommandWait()
	{
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandWait(ProRawBattleCommandWait p1)
		: this()
	{
		ControllerId_ = p1.ControllerId_;
		ActorId_ = p1.ActorId_;
		MoveLocation_ = ((p1.MoveLocation_ != null) ? p1.MoveLocation_.Clone() : null);
		FightStep_ = p1.FightStep_;
		UsedPublicInputTimeOut_ = p1.UsedPublicInputTimeOut_;
		ExecuteTime_ = p1.ExecuteTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandWait Clone()
	{
		return new ProRawBattleCommandWait(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProRawBattleCommandWait);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRawBattleCommandWait p1)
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
		if (!object.Equals(MoveLocation, p1.MoveLocation))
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
		if (MoveLocation_ != null)
		{
			num ^= MoveLocation.GetHashCode();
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
		if (MoveLocation_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(MoveLocation);
		}
		if (FightStep != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(FightStep);
		}
		if (UsedPublicInputTimeOut != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteUInt32(UsedPublicInputTimeOut);
		}
		if (ExecuteTime != 0L)
		{
			p1.WriteRawTag(48);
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
		if (MoveLocation_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MoveLocation);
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
	public void MergeFrom(ProRawBattleCommandWait p1)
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
		if (p1.MoveLocation_ != null)
		{
			if (MoveLocation_ == null)
			{
				MoveLocation_ = new ProGrid2D();
			}
			MoveLocation.MergeFrom(p1.MoveLocation);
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
			case 26u:
				if (MoveLocation_ == null)
				{
					MoveLocation_ = new ProGrid2D();
				}
				p1.ReadMessage(MoveLocation_);
				break;
			case 32u:
				FightStep = p1.ReadInt32();
				break;
			case 40u:
				UsedPublicInputTimeOut = p1.ReadUInt32();
				break;
			case 48u:
				ExecuteTime = p1.ReadInt64();
				break;
			}
		}
	}
}
