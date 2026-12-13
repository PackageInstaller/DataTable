using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataAbyssReappearLevelInfo : IMessage<ConfigDataAbyssReappearLevelInfo>, IMessage, IEquatable<ConfigDataAbyssReappearLevelInfo>, IDeepCloneable<ConfigDataAbyssReappearLevelInfo>
{
	private static readonly MessageParser<ConfigDataAbyssReappearLevelInfo> _parser = new MessageParser<ConfigDataAbyssReappearLevelInfo>(() => new ConfigDataAbyssReappearLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LevelTypeFieldNumber = 3;

	private AbyssReappearLevelType LevelType_;

	public const int BossLevelFieldNumber = 4;

	private int BossLevel_;

	public const int ConditionsFieldNumber = 5;

	private static readonly FieldCodec<AbyssReappearCondInfo> _repeated_Conditions_codec = FieldCodec.ForMessage(42u, AbyssReappearCondInfo.Parser);

	private RepeatedField<AbyssReappearCondInfo> Conditions_ = CommonFields.DefaultAbyssReappearCondInfos;

	public const int BattleSceneIdFieldNumber = 6;

	private int BattleSceneId_;

	public const int BossIdFieldNumber = 7;

	private int BossId_;

	public const int YiHuaSkillsFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_YiHuaSkills_codec = FieldCodec.ForInt32(66u);

	private RepeatedField<int> YiHuaSkills_ = CommonFields.DefaultInts;

	public const int DamageRewardsFieldNumber = 9;

	private static readonly FieldCodec<AbyssReappearDamageReward> _repeated_DamageRewards_codec = FieldCodec.ForMessage(74u, AbyssReappearDamageReward.Parser);

	private RepeatedField<AbyssReappearDamageReward> DamageRewards_ = CommonFields.DefaultAbyssReappearDamageRewards;

	public const int TitleImageFieldNumber = 10;

	private string TitleImage_ = "";

	public const int Boss3DPathFieldNumber = 11;

	private string Boss3DPath_ = "";

	public const int BossSpineOffsetXFieldNumber = 12;

	private int BossSpineOffsetX_;

	public const int BossSpineOffsetYFieldNumber = 13;

	private int BossSpineOffsetY_;

	public const int NameStrKeyFieldNumber = 14;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataAbyssReappearLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataAbyssReappearLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public AbyssReappearLevelType LevelType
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
	public int BossLevel
	{
		get
		{
			return BossLevel_;
		}
		set
		{
			BossLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<AbyssReappearCondInfo> Conditions => Conditions_;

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
	public int BossId
	{
		get
		{
			return BossId_;
		}
		set
		{
			BossId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> YiHuaSkills => YiHuaSkills_;

	[DebuggerNonUserCode]
	public RepeatedField<AbyssReappearDamageReward> DamageRewards => DamageRewards_;

	[DebuggerNonUserCode]
	public string TitleImage
	{
		get
		{
			return TitleImage_;
		}
		set
		{
			TitleImage_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Boss3DPath
	{
		get
		{
			return Boss3DPath_;
		}
		set
		{
			Boss3DPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int BossSpineOffsetX
	{
		get
		{
			return BossSpineOffsetX_;
		}
		set
		{
			BossSpineOffsetX_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BossSpineOffsetY
	{
		get
		{
			return BossSpineOffsetY_;
		}
		set
		{
			BossSpineOffsetY_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string NameStrKey
	{
		get
		{
			return NameStrKey_;
		}
		set
		{
			NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataAbyssReappearLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataAbyssReappearLevelInfo(ConfigDataAbyssReappearLevelInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		LevelType_ = _1.LevelType_;
		BossLevel_ = _1.BossLevel_;
		Conditions_ = _1.Conditions_.Clone();
		BattleSceneId_ = _1.BattleSceneId_;
		BossId_ = _1.BossId_;
		YiHuaSkills_ = _1.YiHuaSkills_.Clone();
		DamageRewards_ = _1.DamageRewards_.Clone();
		TitleImage_ = _1.TitleImage_;
		Boss3DPath_ = _1.Boss3DPath_;
		BossSpineOffsetX_ = _1.BossSpineOffsetX_;
		BossSpineOffsetY_ = _1.BossSpineOffsetY_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataAbyssReappearLevelInfo Clone()
	{
		return new ConfigDataAbyssReappearLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataAbyssReappearLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataAbyssReappearLevelInfo _1)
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
		if (LevelType != _1.LevelType)
		{
			return false;
		}
		if (BossLevel != _1.BossLevel)
		{
			return false;
		}
		if (!Conditions_.Equals(_1.Conditions_))
		{
			return false;
		}
		if (BattleSceneId != _1.BattleSceneId)
		{
			return false;
		}
		if (BossId != _1.BossId)
		{
			return false;
		}
		if (!YiHuaSkills_.Equals(_1.YiHuaSkills_))
		{
			return false;
		}
		if (!DamageRewards_.Equals(_1.DamageRewards_))
		{
			return false;
		}
		if (TitleImage != _1.TitleImage)
		{
			return false;
		}
		if (Boss3DPath != _1.Boss3DPath)
		{
			return false;
		}
		if (BossSpineOffsetX != _1.BossSpineOffsetX)
		{
			return false;
		}
		if (BossSpineOffsetY != _1.BossSpineOffsetY)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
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
		if (LevelType != AbyssReappearLevelType.AbyssReappearLevelType_Unknow)
		{
			num ^= LevelType.GetHashCode();
		}
		if (BossLevel != 0)
		{
			num ^= BossLevel.GetHashCode();
		}
		num ^= Conditions_.GetHashCode();
		if (BattleSceneId != 0)
		{
			num ^= BattleSceneId.GetHashCode();
		}
		if (BossId != 0)
		{
			num ^= BossId.GetHashCode();
		}
		num ^= YiHuaSkills_.GetHashCode();
		num ^= DamageRewards_.GetHashCode();
		if (TitleImage.Length != 0)
		{
			num ^= TitleImage.GetHashCode();
		}
		if (Boss3DPath.Length != 0)
		{
			num ^= Boss3DPath.GetHashCode();
		}
		if (BossSpineOffsetX != 0)
		{
			num ^= BossSpineOffsetX.GetHashCode();
		}
		if (BossSpineOffsetY != 0)
		{
			num ^= BossSpineOffsetY.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
		if (LevelType != AbyssReappearLevelType.AbyssReappearLevelType_Unknow)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)LevelType);
		}
		if (BossLevel != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(BossLevel);
		}
		Conditions_.WriteTo(_1, _repeated_Conditions_codec);
		if (BattleSceneId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(BattleSceneId);
		}
		if (BossId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(BossId);
		}
		YiHuaSkills_.WriteTo(_1, _repeated_YiHuaSkills_codec);
		DamageRewards_.WriteTo(_1, _repeated_DamageRewards_codec);
		if (TitleImage.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(TitleImage);
		}
		if (Boss3DPath.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(Boss3DPath);
		}
		if (BossSpineOffsetX != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(BossSpineOffsetX);
		}
		if (BossSpineOffsetY != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(BossSpineOffsetY);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(114);
			_1.WriteString(NameStrKey);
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
		if (LevelType != AbyssReappearLevelType.AbyssReappearLevelType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)LevelType);
		}
		if (BossLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BossLevel);
		}
		num += Conditions_.CalculateSize(_repeated_Conditions_codec);
		if (BattleSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneId);
		}
		if (BossId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BossId);
		}
		num += YiHuaSkills_.CalculateSize(_repeated_YiHuaSkills_codec);
		num += DamageRewards_.CalculateSize(_repeated_DamageRewards_codec);
		if (TitleImage.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TitleImage);
		}
		if (Boss3DPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Boss3DPath);
		}
		if (BossSpineOffsetX != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BossSpineOffsetX);
		}
		if (BossSpineOffsetY != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BossSpineOffsetY);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataAbyssReappearLevelInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.LevelType != AbyssReappearLevelType.AbyssReappearLevelType_Unknow)
		{
			LevelType = _1.LevelType;
		}
		if (_1.BossLevel != 0)
		{
			BossLevel = _1.BossLevel;
		}
		if (Conditions_ == CommonFields.DefaultAbyssReappearCondInfos)
		{
			Conditions_ = CommonFields.TempAbyssReappearCondInfos;
			Conditions_.Add(_1.Conditions_);
			if (Conditions_.Count != 0)
			{
				CommonFields.TempAbyssReappearCondInfos = new RepeatedField<AbyssReappearCondInfo>();
			}
			else
			{
				Conditions_ = CommonFields.DefaultAbyssReappearCondInfos;
			}
		}
		else
		{
			Conditions_.Add(_1.Conditions_);
		}
		if (_1.BattleSceneId != 0)
		{
			BattleSceneId = _1.BattleSceneId;
		}
		if (_1.BossId != 0)
		{
			BossId = _1.BossId;
		}
		if (YiHuaSkills_ == CommonFields.DefaultInts)
		{
			YiHuaSkills_ = CommonFields.TempInts;
			YiHuaSkills_.Add(_1.YiHuaSkills_);
			if (YiHuaSkills_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				YiHuaSkills_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			YiHuaSkills_.Add(_1.YiHuaSkills_);
		}
		if (DamageRewards_ == CommonFields.DefaultAbyssReappearDamageRewards)
		{
			DamageRewards_ = CommonFields.TempAbyssReappearDamageRewards;
			DamageRewards_.Add(_1.DamageRewards_);
			if (DamageRewards_.Count != 0)
			{
				CommonFields.TempAbyssReappearDamageRewards = new RepeatedField<AbyssReappearDamageReward>();
			}
			else
			{
				DamageRewards_ = CommonFields.DefaultAbyssReappearDamageRewards;
			}
		}
		else
		{
			DamageRewards_.Add(_1.DamageRewards_);
		}
		if (_1.TitleImage.Length != 0)
		{
			TitleImage = _1.TitleImage;
		}
		if (_1.Boss3DPath.Length != 0)
		{
			Boss3DPath = _1.Boss3DPath;
		}
		if (_1.BossSpineOffsetX != 0)
		{
			BossSpineOffsetX = _1.BossSpineOffsetX;
		}
		if (_1.BossSpineOffsetY != 0)
		{
			BossSpineOffsetY = _1.BossSpineOffsetY;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				LevelType_ = (AbyssReappearLevelType)_1.ReadEnum();
				break;
			case 32u:
				BossLevel = _1.ReadInt32();
				break;
			case 42u:
				if (Conditions_ == CommonFields.DefaultAbyssReappearCondInfos)
				{
					Conditions_ = CommonFields.TempAbyssReappearCondInfos;
					Conditions_.AddEntriesFrom(_1, _repeated_Conditions_codec);
					if (Conditions_.Count != 0)
					{
						CommonFields.TempAbyssReappearCondInfos = new RepeatedField<AbyssReappearCondInfo>();
					}
					else
					{
						Conditions_ = CommonFields.DefaultAbyssReappearCondInfos;
					}
				}
				else
				{
					Conditions_.AddEntriesFrom(_1, _repeated_Conditions_codec);
				}
				break;
			case 48u:
				BattleSceneId = _1.ReadInt32();
				break;
			case 56u:
				BossId = _1.ReadInt32();
				break;
			case 64u:
			case 66u:
				if (YiHuaSkills_ == CommonFields.DefaultInts)
				{
					YiHuaSkills_ = CommonFields.TempInts;
					YiHuaSkills_.AddEntriesFrom(_1, _repeated_YiHuaSkills_codec);
					if (YiHuaSkills_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						YiHuaSkills_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					YiHuaSkills_.AddEntriesFrom(_1, _repeated_YiHuaSkills_codec);
				}
				break;
			case 74u:
				if (DamageRewards_ == CommonFields.DefaultAbyssReappearDamageRewards)
				{
					DamageRewards_ = CommonFields.TempAbyssReappearDamageRewards;
					DamageRewards_.AddEntriesFrom(_1, _repeated_DamageRewards_codec);
					if (DamageRewards_.Count != 0)
					{
						CommonFields.TempAbyssReappearDamageRewards = new RepeatedField<AbyssReappearDamageReward>();
					}
					else
					{
						DamageRewards_ = CommonFields.DefaultAbyssReappearDamageRewards;
					}
				}
				else
				{
					DamageRewards_.AddEntriesFrom(_1, _repeated_DamageRewards_codec);
				}
				break;
			case 82u:
				TitleImage = string.Intern(_1.ReadString());
				break;
			case 90u:
				Boss3DPath = string.Intern(_1.ReadString());
				break;
			case 96u:
				BossSpineOffsetX = _1.ReadInt32();
				break;
			case 104u:
				BossSpineOffsetY = _1.ReadInt32();
				break;
			case 114u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
