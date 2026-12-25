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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataAbyssReappearLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataAbyssReappearLevelInfo(ConfigDataAbyssReappearLevelInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		LevelType_ = p1.LevelType_;
		BossLevel_ = p1.BossLevel_;
		Conditions_ = p1.Conditions_.Clone();
		BattleSceneId_ = p1.BattleSceneId_;
		BossId_ = p1.BossId_;
		YiHuaSkills_ = p1.YiHuaSkills_.Clone();
		DamageRewards_ = p1.DamageRewards_.Clone();
		TitleImage_ = p1.TitleImage_;
		Boss3DPath_ = p1.Boss3DPath_;
		BossSpineOffsetX_ = p1.BossSpineOffsetX_;
		BossSpineOffsetY_ = p1.BossSpineOffsetY_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataAbyssReappearLevelInfo Clone()
	{
		return new ConfigDataAbyssReappearLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataAbyssReappearLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataAbyssReappearLevelInfo p1)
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
		if (BossLevel != p1.BossLevel)
		{
			return false;
		}
		if (!Conditions_.Equals(p1.Conditions_))
		{
			return false;
		}
		if (BattleSceneId != p1.BattleSceneId)
		{
			return false;
		}
		if (BossId != p1.BossId)
		{
			return false;
		}
		if (!YiHuaSkills_.Equals(p1.YiHuaSkills_))
		{
			return false;
		}
		if (!DamageRewards_.Equals(p1.DamageRewards_))
		{
			return false;
		}
		if (TitleImage != p1.TitleImage)
		{
			return false;
		}
		if (Boss3DPath != p1.Boss3DPath)
		{
			return false;
		}
		if (BossSpineOffsetX != p1.BossSpineOffsetX)
		{
			return false;
		}
		if (BossSpineOffsetY != p1.BossSpineOffsetY)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (LevelType != AbyssReappearLevelType.AbyssReappearLevelType_Unknow)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)LevelType);
		}
		if (BossLevel != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(BossLevel);
		}
		Conditions_.WriteTo(p1, _repeated_Conditions_codec);
		if (BattleSceneId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(BattleSceneId);
		}
		if (BossId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(BossId);
		}
		YiHuaSkills_.WriteTo(p1, _repeated_YiHuaSkills_codec);
		DamageRewards_.WriteTo(p1, _repeated_DamageRewards_codec);
		if (TitleImage.Length != 0)
		{
			p1.WriteRawTag(82);
			p1.WriteString(TitleImage);
		}
		if (Boss3DPath.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(Boss3DPath);
		}
		if (BossSpineOffsetX != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(BossSpineOffsetX);
		}
		if (BossSpineOffsetY != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(BossSpineOffsetY);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(114);
			p1.WriteString(NameStrKey);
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
	public void MergeFrom(ConfigDataAbyssReappearLevelInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.LevelType != AbyssReappearLevelType.AbyssReappearLevelType_Unknow)
		{
			LevelType = p1.LevelType;
		}
		if (p1.BossLevel != 0)
		{
			BossLevel = p1.BossLevel;
		}
		if (Conditions_ == CommonFields.DefaultAbyssReappearCondInfos)
		{
			Conditions_ = CommonFields.TempAbyssReappearCondInfos;
			Conditions_.Add(p1.Conditions_);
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
			Conditions_.Add(p1.Conditions_);
		}
		if (p1.BattleSceneId != 0)
		{
			BattleSceneId = p1.BattleSceneId;
		}
		if (p1.BossId != 0)
		{
			BossId = p1.BossId;
		}
		if (YiHuaSkills_ == CommonFields.DefaultInts)
		{
			YiHuaSkills_ = CommonFields.TempInts;
			YiHuaSkills_.Add(p1.YiHuaSkills_);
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
			YiHuaSkills_.Add(p1.YiHuaSkills_);
		}
		if (DamageRewards_ == CommonFields.DefaultAbyssReappearDamageRewards)
		{
			DamageRewards_ = CommonFields.TempAbyssReappearDamageRewards;
			DamageRewards_.Add(p1.DamageRewards_);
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
			DamageRewards_.Add(p1.DamageRewards_);
		}
		if (p1.TitleImage.Length != 0)
		{
			TitleImage = p1.TitleImage;
		}
		if (p1.Boss3DPath.Length != 0)
		{
			Boss3DPath = p1.Boss3DPath;
		}
		if (p1.BossSpineOffsetX != 0)
		{
			BossSpineOffsetX = p1.BossSpineOffsetX;
		}
		if (p1.BossSpineOffsetY != 0)
		{
			BossSpineOffsetY = p1.BossSpineOffsetY;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				LevelType_ = (AbyssReappearLevelType)p1.ReadEnum();
				break;
			case 32u:
				BossLevel = p1.ReadInt32();
				break;
			case 42u:
				if (Conditions_ == CommonFields.DefaultAbyssReappearCondInfos)
				{
					Conditions_ = CommonFields.TempAbyssReappearCondInfos;
					Conditions_.AddEntriesFrom(p1, _repeated_Conditions_codec);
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
					Conditions_.AddEntriesFrom(p1, _repeated_Conditions_codec);
				}
				break;
			case 48u:
				BattleSceneId = p1.ReadInt32();
				break;
			case 56u:
				BossId = p1.ReadInt32();
				break;
			case 64u:
			case 66u:
				if (YiHuaSkills_ == CommonFields.DefaultInts)
				{
					YiHuaSkills_ = CommonFields.TempInts;
					YiHuaSkills_.AddEntriesFrom(p1, _repeated_YiHuaSkills_codec);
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
					YiHuaSkills_.AddEntriesFrom(p1, _repeated_YiHuaSkills_codec);
				}
				break;
			case 74u:
				if (DamageRewards_ == CommonFields.DefaultAbyssReappearDamageRewards)
				{
					DamageRewards_ = CommonFields.TempAbyssReappearDamageRewards;
					DamageRewards_.AddEntriesFrom(p1, _repeated_DamageRewards_codec);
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
					DamageRewards_.AddEntriesFrom(p1, _repeated_DamageRewards_codec);
				}
				break;
			case 82u:
				TitleImage = string.Intern(p1.ReadString());
				break;
			case 90u:
				Boss3DPath = string.Intern(p1.ReadString());
				break;
			case 96u:
				BossSpineOffsetX = p1.ReadInt32();
				break;
			case 104u:
				BossSpineOffsetY = p1.ReadInt32();
				break;
			case 114u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
