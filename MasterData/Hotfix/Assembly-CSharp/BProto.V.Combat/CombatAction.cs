using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BProto.V.Combat;

public sealed class CombatAction : IMessage<CombatAction>, IMessage, IEquatable<CombatAction>, IDeepCloneable<CombatAction>
{
	public enum ContentOneofCase
	{
		None = 0,
		Move = 4,
		Shift = 5,
		Turn = 6,
		Attack = 7,
		Switch = 8,
		Respawn = 9
	}

	private static readonly MessageParser<CombatAction> _parser = new MessageParser<CombatAction>(() => new CombatAction());

	private UnknownFieldSet _unknownFields;

	public const int RemoteSerialFieldNumber = 1;

	private uint remoteSerial_;

	public const int FrameNumberFieldNumber = 2;

	private uint frameNumber_;

	public const int CmdTypeFieldNumber = 3;

	private CombatCmdType cmdType_;

	public const int MoveFieldNumber = 4;

	public const int ShiftFieldNumber = 5;

	public const int TurnFieldNumber = 6;

	public const int AttackFieldNumber = 7;

	public const int SwitchFieldNumber = 8;

	public const int RespawnFieldNumber = 9;

	private object content_;

	private ContentOneofCase contentCase_;

	[DebuggerNonUserCode]
	public static MessageParser<CombatAction> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CombatReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint RemoteSerial
	{
		get
		{
			return remoteSerial_;
		}
		set
		{
			remoteSerial_ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FrameNumber
	{
		get
		{
			return frameNumber_;
		}
		set
		{
			frameNumber_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CombatCmdType CmdType
	{
		get
		{
			return cmdType_;
		}
		set
		{
			cmdType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CombatCmdMove Move
	{
		get
		{
			if (contentCase_ != ContentOneofCase.Move)
			{
				return null;
			}
			return (CombatCmdMove)content_;
		}
		set
		{
			content_ = value;
			contentCase_ = ((value != null) ? ContentOneofCase.Move : ContentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	public CombatCmdShift Shift
	{
		get
		{
			if (contentCase_ != ContentOneofCase.Shift)
			{
				return null;
			}
			return (CombatCmdShift)content_;
		}
		set
		{
			content_ = value;
			contentCase_ = ((value != null) ? ContentOneofCase.Shift : ContentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	public CombatCmdTurn Turn
	{
		get
		{
			if (contentCase_ != ContentOneofCase.Turn)
			{
				return null;
			}
			return (CombatCmdTurn)content_;
		}
		set
		{
			content_ = value;
			contentCase_ = ((value != null) ? ContentOneofCase.Turn : ContentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	public CombatCmdAttack Attack
	{
		get
		{
			if (contentCase_ != ContentOneofCase.Attack)
			{
				return null;
			}
			return (CombatCmdAttack)content_;
		}
		set
		{
			content_ = value;
			contentCase_ = ((value != null) ? ContentOneofCase.Attack : ContentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	public CombatCmdSwitch Switch
	{
		get
		{
			if (contentCase_ != ContentOneofCase.Switch)
			{
				return null;
			}
			return (CombatCmdSwitch)content_;
		}
		set
		{
			content_ = value;
			contentCase_ = ((value != null) ? ContentOneofCase.Switch : ContentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	public CombatCmdRespawn Respawn
	{
		get
		{
			if (contentCase_ != ContentOneofCase.Respawn)
			{
				return null;
			}
			return (CombatCmdRespawn)content_;
		}
		set
		{
			content_ = value;
			contentCase_ = ((value != null) ? ContentOneofCase.Respawn : ContentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	public ContentOneofCase ContentCase => contentCase_;

	[DebuggerNonUserCode]
	public CombatAction()
	{
	}

	[DebuggerNonUserCode]
	public CombatAction(CombatAction other)
		: this()
	{
		remoteSerial_ = other.remoteSerial_;
		frameNumber_ = other.frameNumber_;
		cmdType_ = other.cmdType_;
		switch (other.ContentCase)
		{
		case ContentOneofCase.Move:
			Move = other.Move.Clone();
			break;
		case ContentOneofCase.Shift:
			Shift = other.Shift.Clone();
			break;
		case ContentOneofCase.Turn:
			Turn = other.Turn.Clone();
			break;
		case ContentOneofCase.Attack:
			Attack = other.Attack.Clone();
			break;
		case ContentOneofCase.Switch:
			Switch = other.Switch.Clone();
			break;
		case ContentOneofCase.Respawn:
			Respawn = other.Respawn.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CombatAction Clone()
	{
		return new CombatAction(this);
	}

	[DebuggerNonUserCode]
	public void ClearContent()
	{
		contentCase_ = ContentOneofCase.None;
		content_ = null;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CombatAction);
	}

	[DebuggerNonUserCode]
	public bool Equals(CombatAction other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RemoteSerial != other.RemoteSerial)
		{
			return false;
		}
		if (FrameNumber != other.FrameNumber)
		{
			return false;
		}
		if (CmdType != other.CmdType)
		{
			return false;
		}
		if (!object.Equals(Move, other.Move))
		{
			return false;
		}
		if (!object.Equals(Shift, other.Shift))
		{
			return false;
		}
		if (!object.Equals(Turn, other.Turn))
		{
			return false;
		}
		if (!object.Equals(Attack, other.Attack))
		{
			return false;
		}
		if (!object.Equals(Switch, other.Switch))
		{
			return false;
		}
		if (!object.Equals(Respawn, other.Respawn))
		{
			return false;
		}
		if (ContentCase != other.ContentCase)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (RemoteSerial != 0)
		{
			num ^= RemoteSerial.GetHashCode();
		}
		if (FrameNumber != 0)
		{
			num ^= FrameNumber.GetHashCode();
		}
		if (CmdType != CombatCmdType.Void)
		{
			num ^= CmdType.GetHashCode();
		}
		if (contentCase_ == ContentOneofCase.Move)
		{
			num ^= Move.GetHashCode();
		}
		if (contentCase_ == ContentOneofCase.Shift)
		{
			num ^= Shift.GetHashCode();
		}
		if (contentCase_ == ContentOneofCase.Turn)
		{
			num ^= Turn.GetHashCode();
		}
		if (contentCase_ == ContentOneofCase.Attack)
		{
			num ^= Attack.GetHashCode();
		}
		if (contentCase_ == ContentOneofCase.Switch)
		{
			num ^= Switch.GetHashCode();
		}
		if (contentCase_ == ContentOneofCase.Respawn)
		{
			num ^= Respawn.GetHashCode();
		}
		num ^= (int)contentCase_;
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
		if (RemoteSerial != 0)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(RemoteSerial);
		}
		if (FrameNumber != 0)
		{
			output.WriteRawTag(16);
			output.WriteUInt32(FrameNumber);
		}
		if (CmdType != CombatCmdType.Void)
		{
			output.WriteRawTag(24);
			output.WriteEnum((int)CmdType);
		}
		if (contentCase_ == ContentOneofCase.Move)
		{
			output.WriteRawTag(34);
			output.WriteMessage(Move);
		}
		if (contentCase_ == ContentOneofCase.Shift)
		{
			output.WriteRawTag(42);
			output.WriteMessage(Shift);
		}
		if (contentCase_ == ContentOneofCase.Turn)
		{
			output.WriteRawTag(50);
			output.WriteMessage(Turn);
		}
		if (contentCase_ == ContentOneofCase.Attack)
		{
			output.WriteRawTag(58);
			output.WriteMessage(Attack);
		}
		if (contentCase_ == ContentOneofCase.Switch)
		{
			output.WriteRawTag(66);
			output.WriteMessage(Switch);
		}
		if (contentCase_ == ContentOneofCase.Respawn)
		{
			output.WriteRawTag(74);
			output.WriteMessage(Respawn);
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
		if (RemoteSerial != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(RemoteSerial);
		}
		if (FrameNumber != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FrameNumber);
		}
		if (CmdType != CombatCmdType.Void)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)CmdType);
		}
		if (contentCase_ == ContentOneofCase.Move)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Move);
		}
		if (contentCase_ == ContentOneofCase.Shift)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Shift);
		}
		if (contentCase_ == ContentOneofCase.Turn)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Turn);
		}
		if (contentCase_ == ContentOneofCase.Attack)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Attack);
		}
		if (contentCase_ == ContentOneofCase.Switch)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Switch);
		}
		if (contentCase_ == ContentOneofCase.Respawn)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Respawn);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CombatAction other)
	{
		if (other == null)
		{
			return;
		}
		if (other.RemoteSerial != 0)
		{
			RemoteSerial = other.RemoteSerial;
		}
		if (other.FrameNumber != 0)
		{
			FrameNumber = other.FrameNumber;
		}
		if (other.CmdType != CombatCmdType.Void)
		{
			CmdType = other.CmdType;
		}
		switch (other.ContentCase)
		{
		case ContentOneofCase.Move:
			if (Move == null)
			{
				Move = new CombatCmdMove();
			}
			Move.MergeFrom(other.Move);
			break;
		case ContentOneofCase.Shift:
			if (Shift == null)
			{
				Shift = new CombatCmdShift();
			}
			Shift.MergeFrom(other.Shift);
			break;
		case ContentOneofCase.Turn:
			if (Turn == null)
			{
				Turn = new CombatCmdTurn();
			}
			Turn.MergeFrom(other.Turn);
			break;
		case ContentOneofCase.Attack:
			if (Attack == null)
			{
				Attack = new CombatCmdAttack();
			}
			Attack.MergeFrom(other.Attack);
			break;
		case ContentOneofCase.Switch:
			if (Switch == null)
			{
				Switch = new CombatCmdSwitch();
			}
			Switch.MergeFrom(other.Switch);
			break;
		case ContentOneofCase.Respawn:
			if (Respawn == null)
			{
				Respawn = new CombatCmdRespawn();
			}
			Respawn.MergeFrom(other.Respawn);
			break;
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
				RemoteSerial = input.ReadUInt32();
				break;
			case 16u:
				FrameNumber = input.ReadUInt32();
				break;
			case 24u:
				CmdType = (CombatCmdType)input.ReadEnum();
				break;
			case 34u:
			{
				CombatCmdMove combatCmdMove = new CombatCmdMove();
				if (contentCase_ == ContentOneofCase.Move)
				{
					combatCmdMove.MergeFrom(Move);
				}
				input.ReadMessage(combatCmdMove);
				Move = combatCmdMove;
				break;
			}
			case 42u:
			{
				CombatCmdShift combatCmdShift = new CombatCmdShift();
				if (contentCase_ == ContentOneofCase.Shift)
				{
					combatCmdShift.MergeFrom(Shift);
				}
				input.ReadMessage(combatCmdShift);
				Shift = combatCmdShift;
				break;
			}
			case 50u:
			{
				CombatCmdTurn combatCmdTurn = new CombatCmdTurn();
				if (contentCase_ == ContentOneofCase.Turn)
				{
					combatCmdTurn.MergeFrom(Turn);
				}
				input.ReadMessage(combatCmdTurn);
				Turn = combatCmdTurn;
				break;
			}
			case 58u:
			{
				CombatCmdAttack combatCmdAttack = new CombatCmdAttack();
				if (contentCase_ == ContentOneofCase.Attack)
				{
					combatCmdAttack.MergeFrom(Attack);
				}
				input.ReadMessage(combatCmdAttack);
				Attack = combatCmdAttack;
				break;
			}
			case 66u:
			{
				CombatCmdSwitch combatCmdSwitch = new CombatCmdSwitch();
				if (contentCase_ == ContentOneofCase.Switch)
				{
					combatCmdSwitch.MergeFrom(Switch);
				}
				input.ReadMessage(combatCmdSwitch);
				Switch = combatCmdSwitch;
				break;
			}
			case 74u:
			{
				CombatCmdRespawn combatCmdRespawn = new CombatCmdRespawn();
				if (contentCase_ == ContentOneofCase.Respawn)
				{
					combatCmdRespawn.MergeFrom(Respawn);
				}
				input.ReadMessage(combatCmdRespawn);
				Respawn = combatCmdRespawn;
				break;
			}
			}
		}
	}
}
