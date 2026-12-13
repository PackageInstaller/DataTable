using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CharacterGodDemonCharJoinReq : IMessage<CharacterGodDemonCharJoinReq>, IMessage, IEquatable<CharacterGodDemonCharJoinReq>, IDeepCloneable<CharacterGodDemonCharJoinReq>
{
	private static readonly MessageParser<CharacterGodDemonCharJoinReq> _parser = new MessageParser<CharacterGodDemonCharJoinReq>(() => new CharacterGodDemonCharJoinReq());

	private UnknownFieldSet _unknownFields;

	public const int GodDemonCharIdFieldNumber = 1;

	private int GodDemonCharId_;

	public const int AttackOrDefendFieldNumber = 2;

	private bool AttackOrDefend_;

	public const int SlotIdFieldNumber = 3;

	private int SlotId_;

	public const int JoinCharIdFieldNumber = 4;

	private int JoinCharId_;

	[DebuggerNonUserCode]
	public static MessageParser<CharacterGodDemonCharJoinReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CharacterReflection.Descriptor.MessageTypes.get_Item(90);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public CharacterGodDemonCharJoinReq()
	{
	}

	[DebuggerNonUserCode]
	public CharacterGodDemonCharJoinReq(CharacterGodDemonCharJoinReq _1)
		: this()
	{
		GodDemonCharId_ = _1.GodDemonCharId_;
		AttackOrDefend_ = _1.AttackOrDefend_;
		SlotId_ = _1.SlotId_;
		JoinCharId_ = _1.JoinCharId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CharacterGodDemonCharJoinReq Clone()
	{
		return new CharacterGodDemonCharJoinReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CharacterGodDemonCharJoinReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CharacterGodDemonCharJoinReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (GodDemonCharId != _1.GodDemonCharId)
		{
			return false;
		}
		if (AttackOrDefend != _1.AttackOrDefend)
		{
			return false;
		}
		if (SlotId != _1.SlotId)
		{
			return false;
		}
		if (JoinCharId != _1.JoinCharId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (GodDemonCharId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(GodDemonCharId);
		}
		if (AttackOrDefend)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(AttackOrDefend);
		}
		if (SlotId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(SlotId);
		}
		if (JoinCharId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(JoinCharId);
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
	public void MergeFrom(CharacterGodDemonCharJoinReq _1)
	{
		if (_1 != null)
		{
			if (_1.GodDemonCharId != 0)
			{
				GodDemonCharId = _1.GodDemonCharId;
			}
			if (_1.AttackOrDefend)
			{
				AttackOrDefend = _1.AttackOrDefend;
			}
			if (_1.SlotId != 0)
			{
				SlotId = _1.SlotId;
			}
			if (_1.JoinCharId != 0)
			{
				JoinCharId = _1.JoinCharId;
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
				GodDemonCharId = _1.ReadInt32();
				break;
			case 16u:
				AttackOrDefend = _1.ReadBool();
				break;
			case 24u:
				SlotId = _1.ReadInt32();
				break;
			case 32u:
				JoinCharId = _1.ReadInt32();
				break;
			}
		}
	}
}
