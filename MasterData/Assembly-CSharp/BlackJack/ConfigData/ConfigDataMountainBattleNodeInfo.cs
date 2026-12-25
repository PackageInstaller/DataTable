using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataMountainBattleNodeInfo : IMessage<ConfigDataMountainBattleNodeInfo>, IMessage, IEquatable<ConfigDataMountainBattleNodeInfo>, IDeepCloneable<ConfigDataMountainBattleNodeInfo>
{
	private static readonly MessageParser<ConfigDataMountainBattleNodeInfo> _parser = new MessageParser<ConfigDataMountainBattleNodeInfo>(() => new ConfigDataMountainBattleNodeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TypeFieldNumber = 3;

	private MountainBattleNodeType Type_;

	public const int LevelFieldNumber = 4;

	private int Level_;

	public const int RewardFieldNumber = 5;

	private int Reward_;

	public const int FreeRewardFieldNumber = 6;

	private int FreeReward_;

	public const int ExtortRewardFieldNumber = 7;

	private int ExtortReward_;

	public const int ResPathFieldNumber = 8;

	private string ResPath_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataMountainBattleNodeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataMountainBattleNodeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public MountainBattleNodeType Type
	{
		get
		{
			return Type_;
		}
		set
		{
			Type_ = value;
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
	public int Reward
	{
		get
		{
			return Reward_;
		}
		set
		{
			Reward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FreeReward
	{
		get
		{
			return FreeReward_;
		}
		set
		{
			FreeReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ExtortReward
	{
		get
		{
			return ExtortReward_;
		}
		set
		{
			ExtortReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string ResPath
	{
		get
		{
			return ResPath_;
		}
		set
		{
			ResPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataMountainBattleNodeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMountainBattleNodeInfo(ConfigDataMountainBattleNodeInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Type_ = p1.Type_;
		Level_ = p1.Level_;
		Reward_ = p1.Reward_;
		FreeReward_ = p1.FreeReward_;
		ExtortReward_ = p1.ExtortReward_;
		ResPath_ = p1.ResPath_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMountainBattleNodeInfo Clone()
	{
		return new ConfigDataMountainBattleNodeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataMountainBattleNodeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMountainBattleNodeInfo p1)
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
		if (Type != p1.Type)
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (Reward != p1.Reward)
		{
			return false;
		}
		if (FreeReward != p1.FreeReward)
		{
			return false;
		}
		if (ExtortReward != p1.ExtortReward)
		{
			return false;
		}
		if (ResPath != p1.ResPath)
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
		if (Type != MountainBattleNodeType.MountainBattleNodeType_Unknow)
		{
			num ^= Type.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (Reward != 0)
		{
			num ^= Reward.GetHashCode();
		}
		if (FreeReward != 0)
		{
			num ^= FreeReward.GetHashCode();
		}
		if (ExtortReward != 0)
		{
			num ^= ExtortReward.GetHashCode();
		}
		if (ResPath.Length != 0)
		{
			num ^= ResPath.GetHashCode();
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
		if (Type != MountainBattleNodeType.MountainBattleNodeType_Unknow)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)Type);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Level);
		}
		if (Reward != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Reward);
		}
		if (FreeReward != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(FreeReward);
		}
		if (ExtortReward != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(ExtortReward);
		}
		if (ResPath.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(ResPath);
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
		if (Type != MountainBattleNodeType.MountainBattleNodeType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (Reward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Reward);
		}
		if (FreeReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FreeReward);
		}
		if (ExtortReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExtortReward);
		}
		if (ResPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ResPath);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataMountainBattleNodeInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Type != MountainBattleNodeType.MountainBattleNodeType_Unknow)
			{
				Type = p1.Type;
			}
			if (p1.Level != 0)
			{
				Level = p1.Level;
			}
			if (p1.Reward != 0)
			{
				Reward = p1.Reward;
			}
			if (p1.FreeReward != 0)
			{
				FreeReward = p1.FreeReward;
			}
			if (p1.ExtortReward != 0)
			{
				ExtortReward = p1.ExtortReward;
			}
			if (p1.ResPath.Length != 0)
			{
				ResPath = p1.ResPath;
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
				Type_ = (MountainBattleNodeType)p1.ReadEnum();
				break;
			case 32u:
				Level = p1.ReadInt32();
				break;
			case 40u:
				Reward = p1.ReadInt32();
				break;
			case 48u:
				FreeReward = p1.ReadInt32();
				break;
			case 56u:
				ExtortReward = p1.ReadInt32();
				break;
			case 66u:
				ResPath = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
