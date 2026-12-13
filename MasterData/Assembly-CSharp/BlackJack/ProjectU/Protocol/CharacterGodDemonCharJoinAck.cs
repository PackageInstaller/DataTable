using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CharacterGodDemonCharJoinAck : IMessage<CharacterGodDemonCharJoinAck>, IMessage, IEquatable<CharacterGodDemonCharJoinAck>, IDeepCloneable<CharacterGodDemonCharJoinAck>
{
	private static readonly MessageParser<CharacterGodDemonCharJoinAck> _parser = new MessageParser<CharacterGodDemonCharJoinAck>(() => new CharacterGodDemonCharJoinAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int GodDemonCharIdFieldNumber = 2;

	private int GodDemonCharId_;

	public const int AttackOrDefendFieldNumber = 3;

	private bool AttackOrDefend_;

	public const int SlotIdFieldNumber = 4;

	private int SlotId_;

	public const int JoinCharIdFieldNumber = 5;

	private int JoinCharId_;

	[DebuggerNonUserCode]
	public static MessageParser<CharacterGodDemonCharJoinAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CharacterReflection.Descriptor.MessageTypes.get_Item(91);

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
	public CharacterGodDemonCharJoinAck()
	{
	}

	[DebuggerNonUserCode]
	public CharacterGodDemonCharJoinAck(CharacterGodDemonCharJoinAck _1)
		: this()
	{
		Result_ = _1.Result_;
		GodDemonCharId_ = _1.GodDemonCharId_;
		AttackOrDefend_ = _1.AttackOrDefend_;
		SlotId_ = _1.SlotId_;
		JoinCharId_ = _1.JoinCharId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CharacterGodDemonCharJoinAck Clone()
	{
		return new CharacterGodDemonCharJoinAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CharacterGodDemonCharJoinAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(CharacterGodDemonCharJoinAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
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
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (GodDemonCharId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(GodDemonCharId);
		}
		if (AttackOrDefend)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(AttackOrDefend);
		}
		if (SlotId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(SlotId);
		}
		if (JoinCharId != 0)
		{
			_1.WriteRawTag(40);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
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
	public void MergeFrom(CharacterGodDemonCharJoinAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				GodDemonCharId = _1.ReadInt32();
				break;
			case 24u:
				AttackOrDefend = _1.ReadBool();
				break;
			case 32u:
				SlotId = _1.ReadInt32();
				break;
			case 40u:
				JoinCharId = _1.ReadInt32();
				break;
			}
		}
	}
}
