using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataArenaSeasonLevelInfo : IMessage<ConfigDataArenaSeasonLevelInfo>, IMessage, IEquatable<ConfigDataArenaSeasonLevelInfo>, IDeepCloneable<ConfigDataArenaSeasonLevelInfo>
{
	private static readonly MessageParser<ConfigDataArenaSeasonLevelInfo> _parser = new MessageParser<ConfigDataArenaSeasonLevelInfo>(() => new ConfigDataArenaSeasonLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LevelFieldNumber = 3;

	private int Level_;

	public const int ExpFieldNumber = 4;

	private int Exp_;

	public const int RewardDropFieldNumber = 5;

	private int RewardDrop_;

	public const int HasMapRewardFieldNumber = 6;

	private bool HasMapReward_;

	public const int SeasonFieldNumber = 7;

	private int Season_;

	public const int IconFieldNumber = 8;

	private string Icon_ = "";

	public const int TitleStrKeyFieldNumber = 9;

	private string TitleStrKey_ = "";

	public const int LevelTextStrKeyFieldNumber = 10;

	private string LevelTextStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataArenaSeasonLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataArenaSeasonLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Exp
	{
		get
		{
			return Exp_;
		}
		set
		{
			Exp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RewardDrop
	{
		get
		{
			return RewardDrop_;
		}
		set
		{
			RewardDrop_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool HasMapReward
	{
		get
		{
			return HasMapReward_;
		}
		set
		{
			HasMapReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Season
	{
		get
		{
			return Season_;
		}
		set
		{
			Season_ = value;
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
	public string TitleStrKey
	{
		get
		{
			return TitleStrKey_;
		}
		set
		{
			TitleStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Title => ConfigDataUtils._0024Shb(TitleStrKey);

	[DebuggerNonUserCode]
	public string LevelTextStrKey
	{
		get
		{
			return LevelTextStrKey_;
		}
		set
		{
			LevelTextStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string LevelText => ConfigDataUtils._0024Shb(LevelTextStrKey);

	[DebuggerNonUserCode]
	public ConfigDataArenaSeasonLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataArenaSeasonLevelInfo(ConfigDataArenaSeasonLevelInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Level_ = p1.Level_;
		Exp_ = p1.Exp_;
		RewardDrop_ = p1.RewardDrop_;
		HasMapReward_ = p1.HasMapReward_;
		Season_ = p1.Season_;
		Icon_ = p1.Icon_;
		TitleStrKey_ = p1.TitleStrKey_;
		LevelTextStrKey_ = p1.LevelTextStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataArenaSeasonLevelInfo Clone()
	{
		return new ConfigDataArenaSeasonLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataArenaSeasonLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataArenaSeasonLevelInfo p1)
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
		if (Level != p1.Level)
		{
			return false;
		}
		if (Exp != p1.Exp)
		{
			return false;
		}
		if (RewardDrop != p1.RewardDrop)
		{
			return false;
		}
		if (HasMapReward != p1.HasMapReward)
		{
			return false;
		}
		if (Season != p1.Season)
		{
			return false;
		}
		if (Icon != p1.Icon)
		{
			return false;
		}
		if (TitleStrKey != p1.TitleStrKey)
		{
			return false;
		}
		if (LevelTextStrKey != p1.LevelTextStrKey)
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
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (Exp != 0)
		{
			num ^= Exp.GetHashCode();
		}
		if (RewardDrop != 0)
		{
			num ^= RewardDrop.GetHashCode();
		}
		if (HasMapReward)
		{
			num ^= HasMapReward.GetHashCode();
		}
		if (Season != 0)
		{
			num ^= Season.GetHashCode();
		}
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (TitleStrKey.Length != 0)
		{
			num ^= TitleStrKey.GetHashCode();
		}
		if (LevelTextStrKey.Length != 0)
		{
			num ^= LevelTextStrKey.GetHashCode();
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
		if (Level != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Level);
		}
		if (Exp != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Exp);
		}
		if (RewardDrop != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(RewardDrop);
		}
		if (HasMapReward)
		{
			p1.WriteRawTag(48);
			p1.WriteBool(HasMapReward);
		}
		if (Season != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(Season);
		}
		if (Icon.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(Icon);
		}
		if (TitleStrKey.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(TitleStrKey);
		}
		if (LevelTextStrKey.Length != 0)
		{
			p1.WriteRawTag(82);
			p1.WriteString(LevelTextStrKey);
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
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (Exp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Exp);
		}
		if (RewardDrop != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardDrop);
		}
		if (HasMapReward)
		{
			num += 2;
		}
		if (Season != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Season);
		}
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (TitleStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TitleStrKey);
		}
		if (LevelTextStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LevelTextStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataArenaSeasonLevelInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Level != 0)
			{
				Level = p1.Level;
			}
			if (p1.Exp != 0)
			{
				Exp = p1.Exp;
			}
			if (p1.RewardDrop != 0)
			{
				RewardDrop = p1.RewardDrop;
			}
			if (p1.HasMapReward)
			{
				HasMapReward = p1.HasMapReward;
			}
			if (p1.Season != 0)
			{
				Season = p1.Season;
			}
			if (p1.Icon.Length != 0)
			{
				Icon = p1.Icon;
			}
			if (p1.TitleStrKey.Length != 0)
			{
				TitleStrKey = p1.TitleStrKey;
			}
			if (p1.LevelTextStrKey.Length != 0)
			{
				LevelTextStrKey = p1.LevelTextStrKey;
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
				Level = p1.ReadInt32();
				break;
			case 32u:
				Exp = p1.ReadInt32();
				break;
			case 40u:
				RewardDrop = p1.ReadInt32();
				break;
			case 48u:
				HasMapReward = p1.ReadBool();
				break;
			case 56u:
				Season = p1.ReadInt32();
				break;
			case 66u:
				Icon = string.Intern(p1.ReadString());
				break;
			case 74u:
				TitleStrKey = string.Intern(p1.ReadString());
				break;
			case 82u:
				LevelTextStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
