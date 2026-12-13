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
	public ProRawBattleCommandWait(ProRawBattleCommandWait _1)
		: this()
	{
		ControllerId_ = _1.ControllerId_;
		ActorId_ = _1.ActorId_;
		MoveLocation_ = ((_1.MoveLocation_ != null) ? _1.MoveLocation_.Clone() : null);
		FightStep_ = _1.FightStep_;
		UsedPublicInputTimeOut_ = _1.UsedPublicInputTimeOut_;
		ExecuteTime_ = _1.ExecuteTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandWait Clone()
	{
		return new ProRawBattleCommandWait(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProRawBattleCommandWait);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRawBattleCommandWait _1)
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
		if (!object.Equals(MoveLocation, _1.MoveLocation))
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
		if (MoveLocation_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(MoveLocation);
		}
		if (FightStep != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(FightStep);
		}
		if (UsedPublicInputTimeOut != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteUInt32(UsedPublicInputTimeOut);
		}
		if (ExecuteTime != 0L)
		{
			_1.WriteRawTag(48);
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
	public void MergeFrom(ProRawBattleCommandWait _1)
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
		if (_1.MoveLocation_ != null)
		{
			if (MoveLocation_ == null)
			{
				MoveLocation_ = new ProGrid2D();
			}
			MoveLocation.MergeFrom(_1.MoveLocation);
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
			case 26u:
				if (MoveLocation_ == null)
				{
					MoveLocation_ = new ProGrid2D();
				}
				_1.ReadMessage(MoveLocation_);
				break;
			case 32u:
				FightStep = _1.ReadInt32();
				break;
			case 40u:
				UsedPublicInputTimeOut = _1.ReadUInt32();
				break;
			case 48u:
				ExecuteTime = _1.ReadInt64();
				break;
			}
		}
	}
}
