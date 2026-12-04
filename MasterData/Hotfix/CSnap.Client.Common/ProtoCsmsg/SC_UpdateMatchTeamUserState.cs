using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_UpdateMatchTeamUserState : IMessage<SC_UpdateMatchTeamUserState>, IMessage, IEquatable<SC_UpdateMatchTeamUserState>, IDeepCloneable<SC_UpdateMatchTeamUserState>
{
	private static readonly MessageParser<SC_UpdateMatchTeamUserState> _parser = new MessageParser<SC_UpdateMatchTeamUserState>(() => new SC_UpdateMatchTeamUserState());

	private UnknownFieldSet _unknownFields;

	public const int UserIdFieldNumber = 1;

	private uint userId_;

	public const int StateFieldNumber = 2;

	private int state_;

	public const int TroopBaseFieldNumber = 4;

	private UserTroopShowBase troopBase_;

	public const int OwnerFieldNumber = 5;

	private bool owner_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_UpdateMatchTeamUserState> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleMatchReflection.Descriptor.MessageTypes.get_Item(18);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint UserId
	{
		get
		{
			return userId_;
		}
		set
		{
			userId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int State
	{
		get
		{
			return state_;
		}
		set
		{
			state_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserTroopShowBase TroopBase
	{
		get
		{
			return troopBase_;
		}
		set
		{
			troopBase_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool Owner
	{
		get
		{
			return owner_;
		}
		set
		{
			owner_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_UpdateMatchTeamUserState()
	{
	}

	[DebuggerNonUserCode]
	public SC_UpdateMatchTeamUserState(SC_UpdateMatchTeamUserState other)
		: this()
	{
		userId_ = other.userId_;
		state_ = other.state_;
		troopBase_ = ((other.troopBase_ != null) ? other.troopBase_.Clone() : null);
		owner_ = other.owner_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_UpdateMatchTeamUserState Clone()
	{
		return new SC_UpdateMatchTeamUserState(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_UpdateMatchTeamUserState);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_UpdateMatchTeamUserState other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (UserId != other.UserId)
		{
			return false;
		}
		if (State != other.State)
		{
			return false;
		}
		if (!object.Equals(TroopBase, other.TroopBase))
		{
			return false;
		}
		if (Owner != other.Owner)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (UserId != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (State != 0)
		{
			num ^= State.GetHashCode();
		}
		if (troopBase_ != null)
		{
			num ^= TroopBase.GetHashCode();
		}
		if (Owner)
		{
			num ^= Owner.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		if (UserId != 0)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(UserId);
		}
		if (State != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(State);
		}
		if (troopBase_ != null)
		{
			output.WriteRawTag(34);
			output.WriteMessage(TroopBase);
		}
		if (Owner)
		{
			output.WriteRawTag(40);
			output.WriteBool(Owner);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (UserId != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(UserId);
		}
		if (State != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(State);
		}
		if (troopBase_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(TroopBase);
		}
		if (Owner)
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
	public void MergeFrom(SC_UpdateMatchTeamUserState other)
	{
		if (other == null)
		{
			return;
		}
		if (other.UserId != 0)
		{
			UserId = other.UserId;
		}
		if (other.State != 0)
		{
			State = other.State;
		}
		if (other.troopBase_ != null)
		{
			if (troopBase_ == null)
			{
				TroopBase = new UserTroopShowBase();
			}
			TroopBase.MergeFrom(other.TroopBase);
		}
		if (other.Owner)
		{
			Owner = other.Owner;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 8u:
				UserId = input.ReadUInt32();
				break;
			case 16u:
				State = input.ReadInt32();
				break;
			case 34u:
				if (troopBase_ == null)
				{
					TroopBase = new UserTroopShowBase();
				}
				input.ReadMessage(TroopBase);
				break;
			case 40u:
				Owner = input.ReadBool();
				break;
			}
		}
	}
}
