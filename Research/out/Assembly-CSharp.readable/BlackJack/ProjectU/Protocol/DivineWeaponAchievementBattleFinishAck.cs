using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class DivineWeaponAchievementBattleFinishAck : IMessage<DivineWeaponAchievementBattleFinishAck>, IMessage, IEquatable<DivineWeaponAchievementBattleFinishAck>, IDeepCloneable<DivineWeaponAchievementBattleFinishAck>
{
	private static readonly MessageParser<DivineWeaponAchievementBattleFinishAck> _parser = new MessageParser<DivineWeaponAchievementBattleFinishAck>(() => new DivineWeaponAchievementBattleFinishAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CharacterIdFieldNumber = 2;

	private int CharacterId_;

	public const int AchievementIdFieldNumber = 3;

	private int AchievementId_;

	public const int IsWinFieldNumber = 4;

	private bool IsWin_;

	[DebuggerNonUserCode]
	public static MessageParser<DivineWeaponAchievementBattleFinishAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CharacterReflection.Descriptor.MessageTypes.get_Item(63);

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
	public int AchievementId
	{
		get
		{
			return AchievementId_;
		}
		set
		{
			AchievementId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsWin
	{
		get
		{
			return IsWin_;
		}
		set
		{
			IsWin_ = value;
		}
	}

	[DebuggerNonUserCode]
	public DivineWeaponAchievementBattleFinishAck()
	{
	}

	[DebuggerNonUserCode]
	public DivineWeaponAchievementBattleFinishAck(DivineWeaponAchievementBattleFinishAck p1)
		: this()
	{
		Result_ = p1.Result_;
		CharacterId_ = p1.CharacterId_;
		AchievementId_ = p1.AchievementId_;
		IsWin_ = p1.IsWin_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public DivineWeaponAchievementBattleFinishAck Clone()
	{
		return new DivineWeaponAchievementBattleFinishAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as DivineWeaponAchievementBattleFinishAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(DivineWeaponAchievementBattleFinishAck p1)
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
		if (CharacterId != p1.CharacterId)
		{
			return false;
		}
		if (AchievementId != p1.AchievementId)
		{
			return false;
		}
		if (IsWin != p1.IsWin)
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
		if (CharacterId != 0)
		{
			num ^= CharacterId.GetHashCode();
		}
		if (AchievementId != 0)
		{
			num ^= AchievementId.GetHashCode();
		}
		if (IsWin)
		{
			num ^= IsWin.GetHashCode();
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
		if (CharacterId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(CharacterId);
		}
		if (AchievementId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(AchievementId);
		}
		if (IsWin)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(IsWin);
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
		if (CharacterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterId);
		}
		if (AchievementId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AchievementId);
		}
		if (IsWin)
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
	public void MergeFrom(DivineWeaponAchievementBattleFinishAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.CharacterId != 0)
			{
				CharacterId = p1.CharacterId;
			}
			if (p1.AchievementId != 0)
			{
				AchievementId = p1.AchievementId;
			}
			if (p1.IsWin)
			{
				IsWin = p1.IsWin;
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
				CharacterId = p1.ReadInt32();
				break;
			case 24u:
				AchievementId = p1.ReadInt32();
				break;
			case 32u:
				IsWin = p1.ReadBool();
				break;
			}
		}
	}
}
