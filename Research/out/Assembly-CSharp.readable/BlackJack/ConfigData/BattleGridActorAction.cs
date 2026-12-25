using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class BattleGridActorAction : IMessage<BattleGridActorAction>, IMessage, IEquatable<BattleGridActorAction>, IDeepCloneable<BattleGridActorAction>
{
	private static readonly MessageParser<BattleGridActorAction> _parser = new MessageParser<BattleGridActorAction>(() => new BattleGridActorAction());

	private UnknownFieldSet _unknownFields;

	public const int ActionTypeFieldNumber = 1;

	private BattleGridActorActionType ActionType_;

	public const int Param1FieldNumber = 2;

	private int Param1_;

	public const int Param2FieldNumber = 3;

	private int Param2_;

	[DebuggerNonUserCode]
	public static MessageParser<BattleGridActorAction> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(21);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public BattleGridActorActionType ActionType
	{
		get
		{
			return ActionType_;
		}
		set
		{
			ActionType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Param1
	{
		get
		{
			return Param1_;
		}
		set
		{
			Param1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Param2
	{
		get
		{
			return Param2_;
		}
		set
		{
			Param2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BattleGridActorAction()
	{
	}

	[DebuggerNonUserCode]
	public BattleGridActorAction(BattleGridActorAction p1)
		: this()
	{
		ActionType_ = p1.ActionType_;
		Param1_ = p1.Param1_;
		Param2_ = p1.Param2_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BattleGridActorAction Clone()
	{
		return new BattleGridActorAction(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BattleGridActorAction);
	}

	[DebuggerNonUserCode]
	public bool Equals(BattleGridActorAction p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ActionType != p1.ActionType)
		{
			return false;
		}
		if (Param1 != p1.Param1)
		{
			return false;
		}
		if (Param2 != p1.Param2)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ActionType != BattleGridActorActionType.BattleGridActorActionType_MakeSelfDead)
		{
			num ^= ActionType.GetHashCode();
		}
		if (Param1 != 0)
		{
			num ^= Param1.GetHashCode();
		}
		if (Param2 != 0)
		{
			num ^= Param2.GetHashCode();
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
		if (ActionType != BattleGridActorActionType.BattleGridActorActionType_MakeSelfDead)
		{
			p1.WriteRawTag(8);
			p1.WriteEnum((int)ActionType);
		}
		if (Param1 != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Param1);
		}
		if (Param2 != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Param2);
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
		if (ActionType != BattleGridActorActionType.BattleGridActorActionType_MakeSelfDead)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ActionType);
		}
		if (Param1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Param1);
		}
		if (Param2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Param2);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BattleGridActorAction p1)
	{
		if (p1 != null)
		{
			if (p1.ActionType != BattleGridActorActionType.BattleGridActorActionType_MakeSelfDead)
			{
				ActionType = p1.ActionType;
			}
			if (p1.Param1 != 0)
			{
				Param1 = p1.Param1;
			}
			if (p1.Param2 != 0)
			{
				Param2 = p1.Param2;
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
				ActionType_ = (BattleGridActorActionType)p1.ReadEnum();
				break;
			case 16u:
				Param1 = p1.ReadInt32();
				break;
			case 24u:
				Param2 = p1.ReadInt32();
				break;
			}
		}
	}
}
