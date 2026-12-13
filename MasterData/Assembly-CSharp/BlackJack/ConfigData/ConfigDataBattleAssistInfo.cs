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

	public string AssistName => ConfigDataUtils._0024MGb(SceneNameStrKey);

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

	public string AssistDesc => ConfigDataUtils._0024MGb(AssistDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataBattleAssistInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleAssistInfo(ConfigDataBattleAssistInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		VersionTag_ = _1.VersionTag_;
		Icon_ = _1.Icon_;
		AssistType_ = _1.AssistType_;
		EyeCharacter_ = _1.EyeCharacter_;
		AssistActiveCondGroup_ = _1.AssistActiveCondGroup_;
		AssistEffect_ = _1.AssistEffect_.Clone();
		ShowCharacter_ = _1.ShowCharacter_;
		EffectCareer_ = _1.EffectCareer_;
		SceneNameStrKey_ = _1.SceneNameStrKey_;
		AssistDescStrKey_ = _1.AssistDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleAssistInfo Clone()
	{
		return new ConfigDataBattleAssistInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBattleAssistInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleAssistInfo _1)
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
		if (VersionTag != _1.VersionTag)
		{
			return false;
		}
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (AssistType != _1.AssistType)
		{
			return false;
		}
		if (EyeCharacter != _1.EyeCharacter)
		{
			return false;
		}
		if (AssistActiveCondGroup != _1.AssistActiveCondGroup)
		{
			return false;
		}
		if (!AssistEffect_.Equals(_1.AssistEffect_))
		{
			return false;
		}
		if (ShowCharacter != _1.ShowCharacter)
		{
			return false;
		}
		if (EffectCareer != _1.EffectCareer)
		{
			return false;
		}
		if (SceneNameStrKey != _1.SceneNameStrKey)
		{
			return false;
		}
		if (AssistDescStrKey != _1.AssistDescStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (VersionTag != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(VersionTag);
		}
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(Icon);
		}
		if (AssistType != BattleAssistType.BattleAssistType_Unknow)
		{
			_1.WriteRawTag(40);
			_1.WriteEnum((int)AssistType);
		}
		if (EyeCharacter != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(EyeCharacter);
		}
		if (AssistActiveCondGroup != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(AssistActiveCondGroup);
		}
		AssistEffect_.WriteTo(_1, _repeated_AssistEffect_codec);
		if (ShowCharacter)
		{
			_1.WriteRawTag(72);
			_1.WriteBool(ShowCharacter);
		}
		if (EffectCareer != CareerType.CareerType_Swordsman)
		{
			_1.WriteRawTag(80);
			_1.WriteEnum((int)EffectCareer);
		}
		if (SceneNameStrKey.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(SceneNameStrKey);
		}
		if (AssistDescStrKey.Length != 0)
		{
			_1.WriteRawTag(98);
			_1.WriteString(AssistDescStrKey);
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
	public void MergeFrom(ConfigDataBattleAssistInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.VersionTag != 0)
		{
			VersionTag = _1.VersionTag;
		}
		if (_1.Icon.Length != 0)
		{
			Icon = _1.Icon;
		}
		if (_1.AssistType != BattleAssistType.BattleAssistType_Unknow)
		{
			AssistType = _1.AssistType;
		}
		if (_1.EyeCharacter != 0)
		{
			EyeCharacter = _1.EyeCharacter;
		}
		if (_1.AssistActiveCondGroup != 0)
		{
			AssistActiveCondGroup = _1.AssistActiveCondGroup;
		}
		if (AssistEffect_ == CommonFields.DefaultBattleAssistEffectInfos)
		{
			AssistEffect_ = CommonFields.TempBattleAssistEffectInfos;
			AssistEffect_.Add(_1.AssistEffect_);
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
			AssistEffect_.Add(_1.AssistEffect_);
		}
		if (_1.ShowCharacter)
		{
			ShowCharacter = _1.ShowCharacter;
		}
		if (_1.EffectCareer != CareerType.CareerType_Swordsman)
		{
			EffectCareer = _1.EffectCareer;
		}
		if (_1.SceneNameStrKey.Length != 0)
		{
			SceneNameStrKey = _1.SceneNameStrKey;
		}
		if (_1.AssistDescStrKey.Length != 0)
		{
			AssistDescStrKey = _1.AssistDescStrKey;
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
				VersionTag = _1.ReadInt32();
				break;
			case 34u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 40u:
				AssistType_ = (BattleAssistType)_1.ReadEnum();
				break;
			case 48u:
				EyeCharacter = _1.ReadInt32();
				break;
			case 56u:
				AssistActiveCondGroup = _1.ReadInt32();
				break;
			case 66u:
				if (AssistEffect_ == CommonFields.DefaultBattleAssistEffectInfos)
				{
					AssistEffect_ = CommonFields.TempBattleAssistEffectInfos;
					AssistEffect_.AddEntriesFrom(_1, _repeated_AssistEffect_codec);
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
					AssistEffect_.AddEntriesFrom(_1, _repeated_AssistEffect_codec);
				}
				break;
			case 72u:
				ShowCharacter = _1.ReadBool();
				break;
			case 80u:
				EffectCareer_ = (CareerType)_1.ReadEnum();
				break;
			case 90u:
				SceneNameStrKey = string.Intern(_1.ReadString());
				break;
			case 98u:
				AssistDescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
