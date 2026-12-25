using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class MajorBattleFieldEnemyMemberItem : IMessage<MajorBattleFieldEnemyMemberItem>, IMessage, IEquatable<MajorBattleFieldEnemyMemberItem>, IDeepCloneable<MajorBattleFieldEnemyMemberItem>
{
	private static readonly MessageParser<MajorBattleFieldEnemyMemberItem> _parser = new MessageParser<MajorBattleFieldEnemyMemberItem>(() => new MajorBattleFieldEnemyMemberItem());

	private UnknownFieldSet _unknownFields;

	public const int DifficultyFieldNumber = 1;

	private int Difficulty_;

	public const int SlotFieldNumber = 2;

	private int Slot_;

	public const int CharacterIdFieldNumber = 3;

	private int CharacterId_;

	public const int LevelFieldNumber = 4;

	private int Level_;

	[DebuggerNonUserCode]
	public static MessageParser<MajorBattleFieldEnemyMemberItem> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(144);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Difficulty
	{
		get
		{
			return Difficulty_;
		}
		set
		{
			Difficulty_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Slot
	{
		get
		{
			return Slot_;
		}
		set
		{
			Slot_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharacterId
	{
		get
		{
			return CharacterId_;
		}
		set
		{
			CharacterId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MajorBattleFieldEnemyMemberItem()
	{
	}

	[DebuggerNonUserCode]
	public MajorBattleFieldEnemyMemberItem(MajorBattleFieldEnemyMemberItem p1)
		: this()
	{
		Difficulty_ = p1.Difficulty_;
		Slot_ = p1.Slot_;
		CharacterId_ = p1.CharacterId_;
		Level_ = p1.Level_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MajorBattleFieldEnemyMemberItem Clone()
	{
		return new MajorBattleFieldEnemyMemberItem(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as MajorBattleFieldEnemyMemberItem);
	}

	[DebuggerNonUserCode]
	public bool Equals(MajorBattleFieldEnemyMemberItem p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Difficulty != p1.Difficulty)
		{
			return false;
		}
		if (Slot != p1.Slot)
		{
			return false;
		}
		if (CharacterId != p1.CharacterId)
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Difficulty != 0)
		{
			num ^= Difficulty.GetHashCode();
		}
		if (Slot != 0)
		{
			num ^= Slot.GetHashCode();
		}
		if (CharacterId != 0)
		{
			num ^= CharacterId.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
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
		if (Difficulty != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Difficulty);
		}
		if (Slot != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Slot);
		}
		if (CharacterId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CharacterId);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Level);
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
		if (Difficulty != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Difficulty);
		}
		if (Slot != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Slot);
		}
		if (CharacterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterId);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MajorBattleFieldEnemyMemberItem p1)
	{
		if (p1 != null)
		{
			if (p1.Difficulty != 0)
			{
				Difficulty = p1.Difficulty;
			}
			if (p1.Slot != 0)
			{
				Slot = p1.Slot;
			}
			if (p1.CharacterId != 0)
			{
				CharacterId = p1.CharacterId;
			}
			if (p1.Level != 0)
			{
				Level = p1.Level;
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
				Difficulty = p1.ReadInt32();
				break;
			case 16u:
				Slot = p1.ReadInt32();
				break;
			case 24u:
				CharacterId = p1.ReadInt32();
				break;
			case 32u:
				Level = p1.ReadInt32();
				break;
			}
		}
	}
}
