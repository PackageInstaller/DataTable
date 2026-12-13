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

	public string Title => ConfigDataUtils._0024MGb(TitleStrKey);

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

	public string LevelText => ConfigDataUtils._0024MGb(LevelTextStrKey);

	[DebuggerNonUserCode]
	public ConfigDataArenaSeasonLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataArenaSeasonLevelInfo(ConfigDataArenaSeasonLevelInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Level_ = _1.Level_;
		Exp_ = _1.Exp_;
		RewardDrop_ = _1.RewardDrop_;
		HasMapReward_ = _1.HasMapReward_;
		Season_ = _1.Season_;
		Icon_ = _1.Icon_;
		TitleStrKey_ = _1.TitleStrKey_;
		LevelTextStrKey_ = _1.LevelTextStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataArenaSeasonLevelInfo Clone()
	{
		return new ConfigDataArenaSeasonLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataArenaSeasonLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataArenaSeasonLevelInfo _1)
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
		if (Level != _1.Level)
		{
			return false;
		}
		if (Exp != _1.Exp)
		{
			return false;
		}
		if (RewardDrop != _1.RewardDrop)
		{
			return false;
		}
		if (HasMapReward != _1.HasMapReward)
		{
			return false;
		}
		if (Season != _1.Season)
		{
			return false;
		}
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (TitleStrKey != _1.TitleStrKey)
		{
			return false;
		}
		if (LevelTextStrKey != _1.LevelTextStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Level);
		}
		if (Exp != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Exp);
		}
		if (RewardDrop != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(RewardDrop);
		}
		if (HasMapReward)
		{
			_1.WriteRawTag(48);
			_1.WriteBool(HasMapReward);
		}
		if (Season != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(Season);
		}
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(Icon);
		}
		if (TitleStrKey.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(TitleStrKey);
		}
		if (LevelTextStrKey.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(LevelTextStrKey);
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
	public void MergeFrom(ConfigDataArenaSeasonLevelInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Level != 0)
			{
				Level = _1.Level;
			}
			if (_1.Exp != 0)
			{
				Exp = _1.Exp;
			}
			if (_1.RewardDrop != 0)
			{
				RewardDrop = _1.RewardDrop;
			}
			if (_1.HasMapReward)
			{
				HasMapReward = _1.HasMapReward;
			}
			if (_1.Season != 0)
			{
				Season = _1.Season;
			}
			if (_1.Icon.Length != 0)
			{
				Icon = _1.Icon;
			}
			if (_1.TitleStrKey.Length != 0)
			{
				TitleStrKey = _1.TitleStrKey;
			}
			if (_1.LevelTextStrKey.Length != 0)
			{
				LevelTextStrKey = _1.LevelTextStrKey;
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
				Level = _1.ReadInt32();
				break;
			case 32u:
				Exp = _1.ReadInt32();
				break;
			case 40u:
				RewardDrop = _1.ReadInt32();
				break;
			case 48u:
				HasMapReward = _1.ReadBool();
				break;
			case 56u:
				Season = _1.ReadInt32();
				break;
			case 66u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 74u:
				TitleStrKey = string.Intern(_1.ReadString());
				break;
			case 82u:
				LevelTextStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
