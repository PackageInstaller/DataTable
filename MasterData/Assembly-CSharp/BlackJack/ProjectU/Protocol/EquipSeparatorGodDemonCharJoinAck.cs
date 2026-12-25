using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class EquipSeparatorGodDemonCharJoinAck : IMessage<EquipSeparatorGodDemonCharJoinAck>, IMessage, IEquatable<EquipSeparatorGodDemonCharJoinAck>, IDeepCloneable<EquipSeparatorGodDemonCharJoinAck>
{
	private static readonly MessageParser<EquipSeparatorGodDemonCharJoinAck> _parser = new MessageParser<EquipSeparatorGodDemonCharJoinAck>(() => new EquipSeparatorGodDemonCharJoinAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int ESTypeFieldNumber = 2;

	private int ESType_;

	public const int GodDemonCharIdFieldNumber = 3;

	private int GodDemonCharId_;

	public const int AttackOrDefendFieldNumber = 4;

	private bool AttackOrDefend_;

	public const int SlotIdFieldNumber = 5;

	private int SlotId_;

	public const int JoinCharIdFieldNumber = 6;

	private int JoinCharId_;

	[DebuggerNonUserCode]
	public static MessageParser<EquipSeparatorGodDemonCharJoinAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => EquipSeparatorReflection.Descriptor.MessageTypes.get_Item(24);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ESType
	{
		get
		{
			return ESType_;
		}
		set
		{
			ESType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GodDemonCharId
	{
		get
		{
			return GodDemonCharId_;
		}
		set
		{
			GodDemonCharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool AttackOrDefend
	{
		get
		{
			return AttackOrDefend_;
		}
		set
		{
			AttackOrDefend_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SlotId
	{
		get
		{
			return SlotId_;
		}
		set
		{
			SlotId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int JoinCharId
	{
		get
		{
			return JoinCharId_;
		}
		set
		{
			JoinCharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public EquipSeparatorGodDemonCharJoinAck()
	{
	}

	[DebuggerNonUserCode]
	public EquipSeparatorGodDemonCharJoinAck(EquipSeparatorGodDemonCharJoinAck p1)
		: this()
	{
		Result_ = p1.Result_;
		ESType_ = p1.ESType_;
		GodDemonCharId_ = p1.GodDemonCharId_;
		AttackOrDefend_ = p1.AttackOrDefend_;
		SlotId_ = p1.SlotId_;
		JoinCharId_ = p1.JoinCharId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public EquipSeparatorGodDemonCharJoinAck Clone()
	{
		return new EquipSeparatorGodDemonCharJoinAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as EquipSeparatorGodDemonCharJoinAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(EquipSeparatorGodDemonCharJoinAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (ESType != p1.ESType)
		{
			return false;
		}
		if (GodDemonCharId != p1.GodDemonCharId)
		{
			return false;
		}
		if (AttackOrDefend != p1.AttackOrDefend)
		{
			return false;
		}
		if (SlotId != p1.SlotId)
		{
			return false;
		}
		if (JoinCharId != p1.JoinCharId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (ESType != 0)
		{
			num ^= ESType.GetHashCode();
		}
		if (GodDemonCharId != 0)
		{
			num ^= GodDemonCharId.GetHashCode();
		}
		if (AttackOrDefend)
		{
			num ^= AttackOrDefend.GetHashCode();
		}
		if (SlotId != 0)
		{
			num ^= SlotId.GetHashCode();
		}
		if (JoinCharId != 0)
		{
			num ^= JoinCharId.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (ESType != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ESType);
		}
		if (GodDemonCharId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(GodDemonCharId);
		}
		if (AttackOrDefend)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(AttackOrDefend);
		}
		if (SlotId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(SlotId);
		}
		if (JoinCharId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(JoinCharId);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (ESType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ESType);
		}
		if (GodDemonCharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GodDemonCharId);
		}
		if (AttackOrDefend)
		{
			num += 2;
		}
		if (SlotId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlotId);
		}
		if (JoinCharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JoinCharId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EquipSeparatorGodDemonCharJoinAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.ESType != 0)
			{
				ESType = p1.ESType;
			}
			if (p1.GodDemonCharId != 0)
			{
				GodDemonCharId = p1.GodDemonCharId;
			}
			if (p1.AttackOrDefend)
			{
				AttackOrDefend = p1.AttackOrDefend;
			}
			if (p1.SlotId != 0)
			{
				SlotId = p1.SlotId;
			}
			if (p1.JoinCharId != 0)
			{
				JoinCharId = p1.JoinCharId;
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				ESType = p1.ReadInt32();
				break;
			case 24u:
				GodDemonCharId = p1.ReadInt32();
				break;
			case 32u:
				AttackOrDefend = p1.ReadBool();
				break;
			case 40u:
				SlotId = p1.ReadInt32();
				break;
			case 48u:
				JoinCharId = p1.ReadInt32();
				break;
			}
		}
	}
}
