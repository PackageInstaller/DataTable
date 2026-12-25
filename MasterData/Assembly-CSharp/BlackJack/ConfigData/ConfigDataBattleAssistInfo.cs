using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBattleAssistInfo : IMessage<ConfigDataBattleAssistInfo>, IMessage, IEquatable<ConfigDataBattleAssistInfo>, IDeepCloneable<ConfigDataBattleAssistInfo>
{
	private static readonly MessageParser<ConfigDataBattleAssistInfo> _parser = new MessageParser<ConfigDataBattleAssistInfo>(() => new ConfigDataBattleAssistInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int VersionTagFieldNumber = 3;

	private int VersionTag_;

	public const int IconFieldNumber = 4;

	private string Icon_ = "";

	public const int AssistTypeFieldNumber = 5;

	private BattleAssistType AssistType_;

	public const int EyeCharacterFieldNumber = 6;

	private int EyeCharacter_;

	public const int AssistActiveCondGroupFieldNumber = 7;

	private int AssistActiveCondGroup_;

	public const int AssistEffectFieldNumber = 8;

	private static readonly FieldCodec<BattleAssistEffectInfo> _repeated_AssistEffect_codec = FieldCodec.ForMessage(66u, BattleAssistEffectInfo.Parser);

	private RepeatedField<BattleAssistEffectInfo> AssistEffect_ = CommonFields.DefaultBattleAssistEffectInfos;

	public const int ShowCharacterFieldNumber = 9;

	private bool ShowCharacter_;

	public const int EffectCareerFieldNumber = 10;

	private CareerType EffectCareer_;

	public const int SceneNameStrKeyFieldNumber = 11;

	private string SceneNameStrKey_ = "";

	public const int AssistDescStrKeyFieldNumber = 12;

	private string AssistDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBattleAssistInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBattleAssistInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int VersionTag
	{
		get
		{
			return VersionTag_;
		}
		set
		{
			VersionTag_ = value;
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
	public BattleAssistType AssistType
	{
		get
		{
			return AssistType_;
		}
		set
		{
			AssistType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EyeCharacter
	{
		get
		{
			return EyeCharacter_;
		}
		set
		{
			EyeCharacter_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AssistActiveCondGroup
	{
		get
		{
			return AssistActiveCondGroup_;
		}
		set
		{
			AssistActiveCondGroup_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<BattleAssistEffectInfo> AssistEffect => AssistEffect_;

	[DebuggerNonUserCode]
	public bool ShowCharacter
	{
		get
		{
			return ShowCharacter_;
		}
		set
		{
			ShowCharacter_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CareerType EffectCareer
	{
		get
		{
			return EffectCareer_;
		}
		set
		{
			EffectCareer_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string SceneNameStrKey
	{
		get
		{
			return SceneNameStrKey_;
		}
		set
		{
			SceneNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string AssistName => ConfigDataUtils._0024Shb(SceneNameStrKey);

	[DebuggerNonUserCode]
	public string AssistDescStrKey
	{
		get
		{
			return AssistDescStrKey_;
		}
		set
		{
			AssistDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string AssistDesc => ConfigDataUtils._0024Shb(AssistDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataBattleAssistInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleAssistInfo(ConfigDataBattleAssistInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		VersionTag_ = p1.VersionTag_;
		Icon_ = p1.Icon_;
		AssistType_ = p1.AssistType_;
		EyeCharacter_ = p1.EyeCharacter_;
		AssistActiveCondGroup_ = p1.AssistActiveCondGroup_;
		AssistEffect_ = p1.AssistEffect_.Clone();
		ShowCharacter_ = p1.ShowCharacter_;
		EffectCareer_ = p1.EffectCareer_;
		SceneNameStrKey_ = p1.SceneNameStrKey_;
		AssistDescStrKey_ = p1.AssistDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleAssistInfo Clone()
	{
		return new ConfigDataBattleAssistInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBattleAssistInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleAssistInfo p1)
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
		if (VersionTag != p1.VersionTag)
		{
			return false;
		}
		if (Icon != p1.Icon)
		{
			return false;
		}
		if (AssistType != p1.AssistType)
		{
			return false;
		}
		if (EyeCharacter != p1.EyeCharacter)
		{
			return false;
		}
		if (AssistActiveCondGroup != p1.AssistActiveCondGroup)
		{
			return false;
		}
		if (!AssistEffect_.Equals(p1.AssistEffect_))
		{
			return false;
		}
		if (ShowCharacter != p1.ShowCharacter)
		{
			return false;
		}
		if (EffectCareer != p1.EffectCareer)
		{
			return false;
		}
		if (SceneNameStrKey != p1.SceneNameStrKey)
		{
			return false;
		}
		if (AssistDescStrKey != p1.AssistDescStrKey)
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
		if (VersionTag != 0)
		{
			num ^= VersionTag.GetHashCode();
		}
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (AssistType != BattleAssistType.BattleAssistType_Unknow)
		{
			num ^= AssistType.GetHashCode();
		}
		if (EyeCharacter != 0)
		{
			num ^= EyeCharacter.GetHashCode();
		}
		if (AssistActiveCondGroup != 0)
		{
			num ^= AssistActiveCondGroup.GetHashCode();
		}
		num ^= AssistEffect_.GetHashCode();
		if (ShowCharacter)
		{
			num ^= ShowCharacter.GetHashCode();
		}
		if (EffectCareer != CareerType.CareerType_Swordsman)
		{
			num ^= EffectCareer.GetHashCode();
		}
		if (SceneNameStrKey.Length != 0)
		{
			num ^= SceneNameStrKey.GetHashCode();
		}
		if (AssistDescStrKey.Length != 0)
		{
			num ^= AssistDescStrKey.GetHashCode();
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
		if (VersionTag != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(VersionTag);
		}
		if (Icon.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(Icon);
		}
		if (AssistType != BattleAssistType.BattleAssistType_Unknow)
		{
			p1.WriteRawTag(40);
			p1.WriteEnum((int)AssistType);
		}
		if (EyeCharacter != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(EyeCharacter);
		}
		if (AssistActiveCondGroup != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(AssistActiveCondGroup);
		}
		AssistEffect_.WriteTo(p1, _repeated_AssistEffect_codec);
		if (ShowCharacter)
		{
			p1.WriteRawTag(72);
			p1.WriteBool(ShowCharacter);
		}
		if (EffectCareer != CareerType.CareerType_Swordsman)
		{
			p1.WriteRawTag(80);
			p1.WriteEnum((int)EffectCareer);
		}
		if (SceneNameStrKey.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(SceneNameStrKey);
		}
		if (AssistDescStrKey.Length != 0)
		{
			p1.WriteRawTag(98);
			p1.WriteString(AssistDescStrKey);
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
		if (VersionTag != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(VersionTag);
		}
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (AssistType != BattleAssistType.BattleAssistType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)AssistType);
		}
		if (EyeCharacter != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EyeCharacter);
		}
		if (AssistActiveCondGroup != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AssistActiveCondGroup);
		}
		num += AssistEffect_.CalculateSize(_repeated_AssistEffect_codec);
		if (ShowCharacter)
		{
			num += 2;
		}
		if (EffectCareer != CareerType.CareerType_Swordsman)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)EffectCareer);
		}
		if (SceneNameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SceneNameStrKey);
		}
		if (AssistDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AssistDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBattleAssistInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.VersionTag != 0)
		{
			VersionTag = p1.VersionTag;
		}
		if (p1.Icon.Length != 0)
		{
			Icon = p1.Icon;
		}
		if (p1.AssistType != BattleAssistType.BattleAssistType_Unknow)
		{
			AssistType = p1.AssistType;
		}
		if (p1.EyeCharacter != 0)
		{
			EyeCharacter = p1.EyeCharacter;
		}
		if (p1.AssistActiveCondGroup != 0)
		{
			AssistActiveCondGroup = p1.AssistActiveCondGroup;
		}
		if (AssistEffect_ == CommonFields.DefaultBattleAssistEffectInfos)
		{
			AssistEffect_ = CommonFields.TempBattleAssistEffectInfos;
			AssistEffect_.Add(p1.AssistEffect_);
			if (AssistEffect_.Count != 0)
			{
				CommonFields.TempBattleAssistEffectInfos = new RepeatedField<BattleAssistEffectInfo>();
			}
			else
			{
				AssistEffect_ = CommonFields.DefaultBattleAssistEffectInfos;
			}
		}
		else
		{
			AssistEffect_.Add(p1.AssistEffect_);
		}
		if (p1.ShowCharacter)
		{
			ShowCharacter = p1.ShowCharacter;
		}
		if (p1.EffectCareer != CareerType.CareerType_Swordsman)
		{
			EffectCareer = p1.EffectCareer;
		}
		if (p1.SceneNameStrKey.Length != 0)
		{
			SceneNameStrKey = p1.SceneNameStrKey;
		}
		if (p1.AssistDescStrKey.Length != 0)
		{
			AssistDescStrKey = p1.AssistDescStrKey;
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
				VersionTag = p1.ReadInt32();
				break;
			case 34u:
				Icon = string.Intern(p1.ReadString());
				break;
			case 40u:
				AssistType_ = (BattleAssistType)p1.ReadEnum();
				break;
			case 48u:
				EyeCharacter = p1.ReadInt32();
				break;
			case 56u:
				AssistActiveCondGroup = p1.ReadInt32();
				break;
			case 66u:
				if (AssistEffect_ == CommonFields.DefaultBattleAssistEffectInfos)
				{
					AssistEffect_ = CommonFields.TempBattleAssistEffectInfos;
					AssistEffect_.AddEntriesFrom(p1, _repeated_AssistEffect_codec);
					if (AssistEffect_.Count != 0)
					{
						CommonFields.TempBattleAssistEffectInfos = new RepeatedField<BattleAssistEffectInfo>();
					}
					else
					{
						AssistEffect_ = CommonFields.DefaultBattleAssistEffectInfos;
					}
				}
				else
				{
					AssistEffect_.AddEntriesFrom(p1, _repeated_AssistEffect_codec);
				}
				break;
			case 72u:
				ShowCharacter = p1.ReadBool();
				break;
			case 80u:
				EffectCareer_ = (CareerType)p1.ReadEnum();
				break;
			case 90u:
				SceneNameStrKey = string.Intern(p1.ReadString());
				break;
			case 98u:
				AssistDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
