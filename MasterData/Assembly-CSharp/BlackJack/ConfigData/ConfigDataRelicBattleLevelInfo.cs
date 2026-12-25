using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataRelicBattleLevelInfo : IMessage<ConfigDataRelicBattleLevelInfo>, IMessage, IEquatable<ConfigDataRelicBattleLevelInfo>, IDeepCloneable<ConfigDataRelicBattleLevelInfo>
{
	public List<int> BattleAchievement = new List<int>();

	private static readonly MessageParser<ConfigDataRelicBattleLevelInfo> _parser = new MessageParser<ConfigDataRelicBattleLevelInfo>(() => new ConfigDataRelicBattleLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LevelTypeFieldNumber = 3;

	private RelicBattleLevelType LevelType_;

	public const int PreLevelIdFieldNumber = 4;

	private int PreLevelId_;

	public const int DifficultyFieldNumber = 5;

	private int Difficulty_;

	public const int FirstPassEnergyFieldNumber = 6;

	private int FirstPassEnergy_;

	public const int PlayerExpFieldNumber = 7;

	private int PlayerExp_;

	public const int CharacterExpFieldNumber = 8;

	private int CharacterExp_;

	public const int BattleSceneIdFieldNumber = 9;

	private int BattleSceneId_;

	public const int RelicPosFieldNumber = 10;

	private int RelicPos_;

	public const int FirstPassDropIdFieldNumber = 11;

	private int FirstPassDropId_;

	public const int ShowCharIdFieldNumber = 12;

	private int ShowCharId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataRelicBattleLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataRelicBattleLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RelicBattleLevelType LevelType
	{
		get
		{
			return LevelType_;
		}
		set
		{
			LevelType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PreLevelId
	{
		get
		{
			return PreLevelId_;
		}
		set
		{
			PreLevelId_ = value;
		}
	}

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
	public int FirstPassEnergy
	{
		get
		{
			return FirstPassEnergy_;
		}
		set
		{
			FirstPassEnergy_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PlayerExp
	{
		get
		{
			return PlayerExp_;
		}
		set
		{
			PlayerExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharacterExp
	{
		get
		{
			return CharacterExp_;
		}
		set
		{
			CharacterExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleSceneId
	{
		get
		{
			return BattleSceneId_;
		}
		set
		{
			BattleSceneId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RelicPos
	{
		get
		{
			return RelicPos_;
		}
		set
		{
			RelicPos_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FirstPassDropId
	{
		get
		{
			return FirstPassDropId_;
		}
		set
		{
			FirstPassDropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ShowCharId
	{
		get
		{
			return ShowCharId_;
		}
		set
		{
			ShowCharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataRelicBattleLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataRelicBattleLevelInfo(ConfigDataRelicBattleLevelInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		LevelType_ = p1.LevelType_;
		PreLevelId_ = p1.PreLevelId_;
		Difficulty_ = p1.Difficulty_;
		FirstPassEnergy_ = p1.FirstPassEnergy_;
		PlayerExp_ = p1.PlayerExp_;
		CharacterExp_ = p1.CharacterExp_;
		BattleSceneId_ = p1.BattleSceneId_;
		RelicPos_ = p1.RelicPos_;
		FirstPassDropId_ = p1.FirstPassDropId_;
		ShowCharId_ = p1.ShowCharId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRelicBattleLevelInfo Clone()
	{
		return new ConfigDataRelicBattleLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataRelicBattleLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRelicBattleLevelInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (LevelType != p1.LevelType)
		{
			return false;
		}
		if (PreLevelId != p1.PreLevelId)
		{
			return false;
		}
		if (Difficulty != p1.Difficulty)
		{
			return false;
		}
		if (FirstPassEnergy != p1.FirstPassEnergy)
		{
			return false;
		}
		if (PlayerExp != p1.PlayerExp)
		{
			return false;
		}
		if (CharacterExp != p1.CharacterExp)
		{
			return false;
		}
		if (BattleSceneId != p1.BattleSceneId)
		{
			return false;
		}
		if (RelicPos != p1.RelicPos)
		{
			return false;
		}
		if (FirstPassDropId != p1.FirstPassDropId)
		{
			return false;
		}
		if (ShowCharId != p1.ShowCharId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (LevelType != RelicBattleLevelType.RelicBattleLevelType_Unknow)
		{
			num ^= LevelType.GetHashCode();
		}
		if (PreLevelId != 0)
		{
			num ^= PreLevelId.GetHashCode();
		}
		if (Difficulty != 0)
		{
			num ^= Difficulty.GetHashCode();
		}
		if (FirstPassEnergy != 0)
		{
			num ^= FirstPassEnergy.GetHashCode();
		}
		if (PlayerExp != 0)
		{
			num ^= PlayerExp.GetHashCode();
		}
		if (CharacterExp != 0)
		{
			num ^= CharacterExp.GetHashCode();
		}
		if (BattleSceneId != 0)
		{
			num ^= BattleSceneId.GetHashCode();
		}
		if (RelicPos != 0)
		{
			num ^= RelicPos.GetHashCode();
		}
		if (FirstPassDropId != 0)
		{
			num ^= FirstPassDropId.GetHashCode();
		}
		if (ShowCharId != 0)
		{
			num ^= ShowCharId.GetHashCode();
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
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (LevelType != RelicBattleLevelType.RelicBattleLevelType_Unknow)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)LevelType);
		}
		if (PreLevelId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(PreLevelId);
		}
		if (Difficulty != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Difficulty);
		}
		if (FirstPassEnergy != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(FirstPassEnergy);
		}
		if (PlayerExp != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(PlayerExp);
		}
		if (CharacterExp != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(CharacterExp);
		}
		if (BattleSceneId != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(BattleSceneId);
		}
		if (RelicPos != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(RelicPos);
		}
		if (FirstPassDropId != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(FirstPassDropId);
		}
		if (ShowCharId != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(ShowCharId);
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
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (LevelType != RelicBattleLevelType.RelicBattleLevelType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)LevelType);
		}
		if (PreLevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PreLevelId);
		}
		if (Difficulty != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Difficulty);
		}
		if (FirstPassEnergy != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstPassEnergy);
		}
		if (PlayerExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerExp);
		}
		if (CharacterExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterExp);
		}
		if (BattleSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneId);
		}
		if (RelicPos != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RelicPos);
		}
		if (FirstPassDropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstPassDropId);
		}
		if (ShowCharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ShowCharId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataRelicBattleLevelInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.LevelType != RelicBattleLevelType.RelicBattleLevelType_Unknow)
			{
				LevelType = p1.LevelType;
			}
			if (p1.PreLevelId != 0)
			{
				PreLevelId = p1.PreLevelId;
			}
			if (p1.Difficulty != 0)
			{
				Difficulty = p1.Difficulty;
			}
			if (p1.FirstPassEnergy != 0)
			{
				FirstPassEnergy = p1.FirstPassEnergy;
			}
			if (p1.PlayerExp != 0)
			{
				PlayerExp = p1.PlayerExp;
			}
			if (p1.CharacterExp != 0)
			{
				CharacterExp = p1.CharacterExp;
			}
			if (p1.BattleSceneId != 0)
			{
				BattleSceneId = p1.BattleSceneId;
			}
			if (p1.RelicPos != 0)
			{
				RelicPos = p1.RelicPos;
			}
			if (p1.FirstPassDropId != 0)
			{
				FirstPassDropId = p1.FirstPassDropId;
			}
			if (p1.ShowCharId != 0)
			{
				ShowCharId = p1.ShowCharId;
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 24u:
				LevelType_ = (RelicBattleLevelType)p1.ReadEnum();
				break;
			case 32u:
				PreLevelId = p1.ReadInt32();
				break;
			case 40u:
				Difficulty = p1.ReadInt32();
				break;
			case 48u:
				FirstPassEnergy = p1.ReadInt32();
				break;
			case 56u:
				PlayerExp = p1.ReadInt32();
				break;
			case 64u:
				CharacterExp = p1.ReadInt32();
				break;
			case 72u:
				BattleSceneId = p1.ReadInt32();
				break;
			case 80u:
				RelicPos = p1.ReadInt32();
				break;
			case 88u:
				FirstPassDropId = p1.ReadInt32();
				break;
			case 96u:
				ShowCharId = p1.ReadInt32();
				break;
			}
		}
	}
}
