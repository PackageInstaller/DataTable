using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProRawBattleCommandCardEndTurn : IMessage<ProRawBattleCommandCardEndTurn>, IMessage, IEquatable<ProRawBattleCommandCardEndTurn>, IDeepCloneable<ProRawBattleCommandCardEndTurn>
{
	private static readonly MessageParser<ProRawBattleCommandCardEndTurn> _parser = new MessageParser<ProRawBattleCommandCardEndTurn>(() => new ProRawBattleCommandCardEndTurn());

	private UnknownFieldSet _unknownFields;

	public const int ControllerIdFieldNumber = 1;

	private int ControllerId_;

	public const int TeamIdFieldNumber = 2;

	private int TeamId_;

	public const int FightStepFieldNumber = 3;

	private int FightStep_;

	public const int ExecuteTimeFieldNumber = 4;

	private long ExecuteTime_;

	public const int NextTurnInputTimeoutFieldNumber = 5;

	private int NextTurnInputTimeout_;

	[DebuggerNonUserCode]
	public static MessageParser<ProRawBattleCommandCardEndTurn> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameSessionReflection.Descriptor.MessageTypes.get_Item(33);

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
	public int TeamId
	{
		get
		{
			return TeamId_;
		}
		set
		{
			TeamId_ = value;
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
	public int NextTurnInputTimeout
	{
		get
		{
			return NextTurnInputTimeout_;
		}
		set
		{
			NextTurnInputTimeout_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandCardEndTurn()
	{
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandCardEndTurn(ProRawBattleCommandCardEndTurn _1)
		: this()
	{
		ControllerId_ = _1.ControllerId_;
		TeamId_ = _1.TeamId_;
		FightStep_ = _1.FightStep_;
		ExecuteTime_ = _1.ExecuteTime_;
		NextTurnInputTimeout_ = _1.NextTurnInputTimeout_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandCardEndTurn Clone()
	{
		return new ProRawBattleCommandCardEndTurn(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProRawBattleCommandCardEndTurn);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRawBattleCommandCardEndTurn _1)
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
		if (TeamId != _1.TeamId)
		{
			return false;
		}
		if (FightStep != _1.FightStep)
		{
			return false;
		}
		if (ExecuteTime != _1.ExecuteTime)
		{
			return false;
		}
		if (NextTurnInputTimeout != _1.NextTurnInputTimeout)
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
		if (TeamId != 0)
		{
			num ^= TeamId.GetHashCode();
		}
		if (FightStep != 0)
		{
			num ^= FightStep.GetHashCode();
		}
		if (ExecuteTime != 0L)
		{
			num ^= ExecuteTime.GetHashCode();
		}
		if (NextTurnInputTimeout != 0)
		{
			num ^= NextTurnInputTimeout.GetHashCode();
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
		if (TeamId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(TeamId);
		}
		if (FightStep != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(FightStep);
		}
		if (ExecuteTime != 0L)
		{
			_1.WriteRawTag(32);
			_1.WriteInt64(ExecuteTime);
		}
		if (NextTurnInputTimeout != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(NextTurnInputTimeout);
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
		if (TeamId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TeamId);
		}
		if (FightStep != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FightStep);
		}
		if (ExecuteTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ExecuteTime);
		}
		if (NextTurnInputTimeout != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NextTurnInputTimeout);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProRawBattleCommandCardEndTurn _1)
	{
		if (_1 != null)
		{
			if (_1.ControllerId != 0)
			{
				ControllerId = _1.ControllerId;
			}
			if (_1.TeamId != 0)
			{
				TeamId = _1.TeamId;
			}
			if (_1.FightStep != 0)
			{
				FightStep = _1.FightStep;
			}
			if (_1.ExecuteTime != 0L)
			{
				ExecuteTime = _1.ExecuteTime;
			}
			if (_1.NextTurnInputTimeout != 0)
			{
				NextTurnInputTimeout = _1.NextTurnInputTimeout;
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
				TeamId = _1.ReadInt32();
				break;
			case 24u:
				FightStep = _1.ReadInt32();
				break;
			case 32u:
				ExecuteTime = _1.ReadInt64();
				break;
			case 40u:
				NextTurnInputTimeout = _1.ReadInt32();
				break;
			}
		}
	}
}
