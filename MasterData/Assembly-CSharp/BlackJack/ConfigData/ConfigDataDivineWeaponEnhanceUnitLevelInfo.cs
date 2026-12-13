using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataDivineWeaponEnhanceUnitLevelInfo : IMessage<ConfigDataDivineWeaponEnhanceUnitLevelInfo>, IMessage, IEquatable<ConfigDataDivineWeaponEnhanceUnitLevelInfo>, IDeepCloneable<ConfigDataDivineWeaponEnhanceUnitLevelInfo>
{
	private static readonly MessageParser<ConfigDataDivineWeaponEnhanceUnitLevelInfo> _parser = new MessageParser<ConfigDataDivineWeaponEnhanceUnitLevelInfo>(() => new ConfigDataDivineWeaponEnhanceUnitLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int VersionTagFieldNumber = 3;

	private int VersionTag_;

	public const int UnitIdFieldNumber = 4;

	private int UnitId_;

	public const int LevelFieldNumber = 5;

	private int Level_;

	public const int IconFieldNumber = 6;

	private string Icon_ = "";

	public const int OutIconFieldNumber = 7;

	private string OutIcon_ = "";

	public const int PropertiesFieldNumber = 8;

	private static readonly FieldCodec<CommonPropertyInfo> _repeated_Properties_codec = FieldCodec.ForMessage(66u, CommonPropertyInfo.Parser);

	private RepeatedField<CommonPropertyInfo> Properties_ = CommonFields.DefaultCommonPropertyInfos;

	public const int SkillBufIdsFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_SkillBufIds_codec = FieldCodec.ForInt32(74u);

	private RepeatedField<int> SkillBufIds_ = CommonFields.DefaultInts;

	public const int NeedItemsFieldNumber = 10;

	private static readonly FieldCodec<ItemInfo> _repeated_NeedItems_codec = FieldCodec.ForMessage(82u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> NeedItems_ = CommonFields.DefaultItemInfos;

	public const int BattlePowerFieldNumber = 11;

	private int BattlePower_;

	public const int NameStrKeyFieldNumber = 12;

	private string NameStrKey_ = "";

	public const int UnlockDescStrKeyFieldNumber = 13;

	private string UnlockDescStrKey_ = "";

	public const int DescStrKeyFieldNumber = 14;

	private string DescStrKey_ = "";

	public ConfigDataDivineWeaponEnhanceUnitInfo UnitInfoConf { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataDivineWeaponEnhanceUnitLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataDivineWeaponEnhanceUnitLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int UnitId
	{
		get
		{
			return UnitId_;
		}
		set
		{
			UnitId_ = value;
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
	public string OutIcon
	{
		get
		{
			return OutIcon_;
		}
		set
		{
			OutIcon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<CommonPropertyInfo> Properties => Properties_;

	[DebuggerNonUserCode]
	public RepeatedField<int> SkillBufIds => SkillBufIds_;

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> NeedItems => NeedItems_;

	[DebuggerNonUserCode]
	public int BattlePower
	{
		get
		{
			return BattlePower_;
		}
		set
		{
			BattlePower_ = value;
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

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

	[DebuggerNonUserCode]
	public string UnlockDescStrKey
	{
		get
		{
			return UnlockDescStrKey_;
		}
		set
		{
			UnlockDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string UnlockDesc => ConfigDataUtils._0024MGb(UnlockDescStrKey);

	[DebuggerNonUserCode]
	public string DescStrKey
	{
		get
		{
			return DescStrKey_;
		}
		set
		{
			DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc => ConfigDataUtils._0024MGb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataDivineWeaponEnhanceUnitLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataDivineWeaponEnhanceUnitLevelInfo(ConfigDataDivineWeaponEnhanceUnitLevelInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		VersionTag_ = _1.VersionTag_;
		UnitId_ = _1.UnitId_;
		Level_ = _1.Level_;
		Icon_ = _1.Icon_;
		OutIcon_ = _1.OutIcon_;
		Properties_ = _1.Properties_.Clone();
		SkillBufIds_ = _1.SkillBufIds_.Clone();
		NeedItems_ = _1.NeedItems_.Clone();
		BattlePower_ = _1.BattlePower_;
		NameStrKey_ = _1.NameStrKey_;
		UnlockDescStrKey_ = _1.UnlockDescStrKey_;
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataDivineWeaponEnhanceUnitLevelInfo Clone()
	{
		return new ConfigDataDivineWeaponEnhanceUnitLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataDivineWeaponEnhanceUnitLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataDivineWeaponEnhanceUnitLevelInfo _1)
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
		if (UnitId != _1.UnitId)
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (OutIcon != _1.OutIcon)
		{
			return false;
		}
		if (!Properties_.Equals(_1.Properties_))
		{
			return false;
		}
		if (!SkillBufIds_.Equals(_1.SkillBufIds_))
		{
			return false;
		}
		if (!NeedItems_.Equals(_1.NeedItems_))
		{
			return false;
		}
		if (BattlePower != _1.BattlePower)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (UnlockDescStrKey != _1.UnlockDescStrKey)
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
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
		if (UnitId != 0)
		{
			num ^= UnitId.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (OutIcon.Length != 0)
		{
			num ^= OutIcon.GetHashCode();
		}
		num ^= Properties_.GetHashCode();
		num ^= SkillBufIds_.GetHashCode();
		num ^= NeedItems_.GetHashCode();
		if (BattlePower != 0)
		{
			num ^= BattlePower.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (UnlockDescStrKey.Length != 0)
		{
			num ^= UnlockDescStrKey.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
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
		if (UnitId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(UnitId);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Level);
		}
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(Icon);
		}
		if (OutIcon.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(OutIcon);
		}
		Properties_.WriteTo(_1, _repeated_Properties_codec);
		SkillBufIds_.WriteTo(_1, _repeated_SkillBufIds_codec);
		NeedItems_.WriteTo(_1, _repeated_NeedItems_codec);
		if (BattlePower != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(BattlePower);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(98);
			_1.WriteString(NameStrKey);
		}
		if (UnlockDescStrKey.Length != 0)
		{
			_1.WriteRawTag(106);
			_1.WriteString(UnlockDescStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(114);
			_1.WriteString(DescStrKey);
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
		if (UnitId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnitId);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (OutIcon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OutIcon);
		}
		num += Properties_.CalculateSize(_repeated_Properties_codec);
		num += SkillBufIds_.CalculateSize(_repeated_SkillBufIds_codec);
		num += NeedItems_.CalculateSize(_repeated_NeedItems_codec);
		if (BattlePower != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattlePower);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (UnlockDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UnlockDescStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataDivineWeaponEnhanceUnitLevelInfo _1)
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
		if (_1.UnitId != 0)
		{
			UnitId = _1.UnitId;
		}
		if (_1.Level != 0)
		{
			Level = _1.Level;
		}
		if (_1.Icon.Length != 0)
		{
			Icon = _1.Icon;
		}
		if (_1.OutIcon.Length != 0)
		{
			OutIcon = _1.OutIcon;
		}
		if (Properties_ == CommonFields.DefaultCommonPropertyInfos)
		{
			Properties_ = CommonFields.TempCommonPropertyInfos;
			Properties_.Add(_1.Properties_);
			if (Properties_.Count != 0)
			{
				CommonFields.TempCommonPropertyInfos = new RepeatedField<CommonPropertyInfo>();
			}
			else
			{
				Properties_ = CommonFields.DefaultCommonPropertyInfos;
			}
		}
		else
		{
			Properties_.Add(_1.Properties_);
		}
		if (SkillBufIds_ == CommonFields.DefaultInts)
		{
			SkillBufIds_ = CommonFields.TempInts;
			SkillBufIds_.Add(_1.SkillBufIds_);
			if (SkillBufIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				SkillBufIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			SkillBufIds_.Add(_1.SkillBufIds_);
		}
		if (NeedItems_ == CommonFields.DefaultItemInfos)
		{
			NeedItems_ = CommonFields.TempItemInfos;
			NeedItems_.Add(_1.NeedItems_);
			if (NeedItems_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				NeedItems_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			NeedItems_.Add(_1.NeedItems_);
		}
		if (_1.BattlePower != 0)
		{
			BattlePower = _1.BattlePower;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.UnlockDescStrKey.Length != 0)
		{
			UnlockDescStrKey = _1.UnlockDescStrKey;
		}
		if (_1.DescStrKey.Length != 0)
		{
			DescStrKey = _1.DescStrKey;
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
			case 32u:
				UnitId = _1.ReadInt32();
				break;
			case 40u:
				Level = _1.ReadInt32();
				break;
			case 50u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 58u:
				OutIcon = string.Intern(_1.ReadString());
				break;
			case 66u:
				if (Properties_ == CommonFields.DefaultCommonPropertyInfos)
				{
					Properties_ = CommonFields.TempCommonPropertyInfos;
					Properties_.AddEntriesFrom(_1, _repeated_Properties_codec);
					if (Properties_.Count != 0)
					{
						CommonFields.TempCommonPropertyInfos = new RepeatedField<CommonPropertyInfo>();
					}
					else
					{
						Properties_ = CommonFields.DefaultCommonPropertyInfos;
					}
				}
				else
				{
					Properties_.AddEntriesFrom(_1, _repeated_Properties_codec);
				}
				break;
			case 72u:
			case 74u:
				if (SkillBufIds_ == CommonFields.DefaultInts)
				{
					SkillBufIds_ = CommonFields.TempInts;
					SkillBufIds_.AddEntriesFrom(_1, _repeated_SkillBufIds_codec);
					if (SkillBufIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						SkillBufIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					SkillBufIds_.AddEntriesFrom(_1, _repeated_SkillBufIds_codec);
				}
				break;
			case 82u:
				if (NeedItems_ == CommonFields.DefaultItemInfos)
				{
					NeedItems_ = CommonFields.TempItemInfos;
					NeedItems_.AddEntriesFrom(_1, _repeated_NeedItems_codec);
					if (NeedItems_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						NeedItems_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					NeedItems_.AddEntriesFrom(_1, _repeated_NeedItems_codec);
				}
				break;
			case 88u:
				BattlePower = _1.ReadInt32();
				break;
			case 98u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 106u:
				UnlockDescStrKey = string.Intern(_1.ReadString());
				break;
			case 114u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
