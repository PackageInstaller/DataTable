using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataHalloweenLevel : IMessage<ConfigDataHalloweenLevel>, IMessage, IEquatable<ConfigDataHalloweenLevel>, IDeepCloneable<ConfigDataHalloweenLevel>
{
	private static readonly MessageParser<ConfigDataHalloweenLevel> _parser = new MessageParser<ConfigDataHalloweenLevel>(() => new ConfigDataHalloweenLevel());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BattleSceneIdFieldNumber = 3;

	private int BattleSceneId_;

	public const int GroupIdFieldNumber = 4;

	private int GroupId_;

	public const int RewardFieldNumber = 5;

	private int Reward_;

	public const int NeedItemIdFieldNumber = 6;

	private int NeedItemId_;

	public const int IconFieldNumber = 7;

	private string Icon_ = "";

	public const int RewardDesFieldNumber = 8;

	private string RewardDes_ = "";

	public const int LevelTagStrKeyFieldNumber = 9;

	private string LevelTagStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataHalloweenLevel> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataHalloweenLevelReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int GroupId
	{
		get
		{
			return GroupId_;
		}
		set
		{
			GroupId_ = value;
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
	public int NeedItemId
	{
		get
		{
			return NeedItemId_;
		}
		set
		{
			NeedItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Icon
	{
		get
		{
			return Icon_;
		}
		set
		{
			Icon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string RewardDes
	{
		get
		{
			return RewardDes_;
		}
		set
		{
			RewardDes_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string LevelTagStrKey
	{
		get
		{
			return LevelTagStrKey_;
		}
		set
		{
			LevelTagStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string LevelTag => ConfigDataUtils._0024MGb(LevelTagStrKey);

	[DebuggerNonUserCode]
	public ConfigDataHalloweenLevel()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataHalloweenLevel(ConfigDataHalloweenLevel _1)
		: this()
	{
		ID_ = _1.ID_;
		BattleSceneId_ = _1.BattleSceneId_;
		GroupId_ = _1.GroupId_;
		Reward_ = _1.Reward_;
		NeedItemId_ = _1.NeedItemId_;
		Icon_ = _1.Icon_;
		RewardDes_ = _1.RewardDes_;
		LevelTagStrKey_ = _1.LevelTagStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHalloweenLevel Clone()
	{
		return new ConfigDataHalloweenLevel(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataHalloweenLevel);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHalloweenLevel _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (BattleSceneId != _1.BattleSceneId)
		{
			return false;
		}
		if (GroupId != _1.GroupId)
		{
			return false;
		}
		if (Reward != _1.Reward)
		{
			return false;
		}
		if (NeedItemId != _1.NeedItemId)
		{
			return false;
		}
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (RewardDes != _1.RewardDes)
		{
			return false;
		}
		if (LevelTagStrKey != _1.LevelTagStrKey)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (BattleSceneId != 0)
		{
			num ^= BattleSceneId.GetHashCode();
		}
		if (GroupId != 0)
		{
			num ^= GroupId.GetHashCode();
		}
		if (Reward != 0)
		{
			num ^= Reward.GetHashCode();
		}
		if (NeedItemId != 0)
		{
			num ^= NeedItemId.GetHashCode();
		}
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (RewardDes.Length != 0)
		{
			num ^= RewardDes.GetHashCode();
		}
		if (LevelTagStrKey.Length != 0)
		{
			num ^= LevelTagStrKey.GetHashCode();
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
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (BattleSceneId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(BattleSceneId);
		}
		if (GroupId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(GroupId);
		}
		if (Reward != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Reward);
		}
		if (NeedItemId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(NeedItemId);
		}
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(Icon);
		}
		if (RewardDes.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(RewardDes);
		}
		if (LevelTagStrKey.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(LevelTagStrKey);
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
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (BattleSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneId);
		}
		if (GroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupId);
		}
		if (Reward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Reward);
		}
		if (NeedItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NeedItemId);
		}
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (RewardDes.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(RewardDes);
		}
		if (LevelTagStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LevelTagStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataHalloweenLevel _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.BattleSceneId != 0)
			{
				BattleSceneId = _1.BattleSceneId;
			}
			if (_1.GroupId != 0)
			{
				GroupId = _1.GroupId;
			}
			if (_1.Reward != 0)
			{
				Reward = _1.Reward;
			}
			if (_1.NeedItemId != 0)
			{
				NeedItemId = _1.NeedItemId;
			}
			if (_1.Icon.Length != 0)
			{
				Icon = _1.Icon;
			}
			if (_1.RewardDes.Length != 0)
			{
				RewardDes = _1.RewardDes;
			}
			if (_1.LevelTagStrKey.Length != 0)
			{
				LevelTagStrKey = _1.LevelTagStrKey;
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 24u:
				BattleSceneId = _1.ReadInt32();
				break;
			case 32u:
				GroupId = _1.ReadInt32();
				break;
			case 40u:
				Reward = _1.ReadInt32();
				break;
			case 48u:
				NeedItemId = _1.ReadInt32();
				break;
			case 58u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 66u:
				RewardDes = string.Intern(_1.ReadString());
				break;
			case 74u:
				LevelTagStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
