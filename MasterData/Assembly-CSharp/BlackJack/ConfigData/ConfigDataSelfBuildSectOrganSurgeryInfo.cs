using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSelfBuildSectOrganSurgeryInfo : IMessage<ConfigDataSelfBuildSectOrganSurgeryInfo>, IMessage, IEquatable<ConfigDataSelfBuildSectOrganSurgeryInfo>, IDeepCloneable<ConfigDataSelfBuildSectOrganSurgeryInfo>
{
	private static readonly MessageParser<ConfigDataSelfBuildSectOrganSurgeryInfo> _parser = new MessageParser<ConfigDataSelfBuildSectOrganSurgeryInfo>(() => new ConfigDataSelfBuildSectOrganSurgeryInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int StateFieldNumber = 3;

	private SBSectOrganSurgeryState State_;

	public const int UnlockConditionsFieldNumber = 4;

	private static readonly FieldCodec<ConditionInfo> _repeated_UnlockConditions_codec = FieldCodec.ForMessage(34u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> UnlockConditions_ = CommonFields.DefaultConditionInfos;

	public const int StudyCostFieldNumber = 5;

	private static readonly FieldCodec<ItemInfo> _repeated_StudyCost_codec = FieldCodec.ForMessage(42u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> StudyCost_ = CommonFields.DefaultItemInfos;

	public const int EffectTypeFieldNumber = 6;

	private SBSectOrganSurgeryEffectType EffectType_;

	public const int ParamsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_Params_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> Params_ = CommonFields.DefaultInts;

	public const int CategoryIDFieldNumber = 8;

	private int CategoryID_;

	public const int IconPathFieldNumber = 9;

	private string IconPath_ = "";

	public const int RarityFieldNumber = 10;

	private Rarity Rarity_;

	public const int EffectDescStrKeyFieldNumber = 11;

	private string EffectDescStrKey_ = "";

	public const int NameStrKeyFieldNumber = 12;

	private string NameStrKey_ = "";

	public const int SecretNameStrKeyFieldNumber = 13;

	private string SecretNameStrKey_ = "";

	public const int GetPathDescStrKeyFieldNumber = 14;

	private string GetPathDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSelfBuildSectOrganSurgeryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSelfBuildSectOrganSurgeryInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public SBSectOrganSurgeryState State
	{
		get
		{
			return State_;
		}
		set
		{
			State_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> UnlockConditions => UnlockConditions_;

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> StudyCost => StudyCost_;

	[DebuggerNonUserCode]
	public SBSectOrganSurgeryEffectType EffectType
	{
		get
		{
			return EffectType_;
		}
		set
		{
			EffectType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Params => Params_;

	[DebuggerNonUserCode]
	public int CategoryID
	{
		get
		{
			return CategoryID_;
		}
		set
		{
			CategoryID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string IconPath
	{
		get
		{
			return IconPath_;
		}
		set
		{
			IconPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public Rarity Rarity
	{
		get
		{
			return Rarity_;
		}
		set
		{
			Rarity_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string EffectDescStrKey
	{
		get
		{
			return EffectDescStrKey_;
		}
		set
		{
			EffectDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string EffectDesc => ConfigDataUtils._0024Shb(EffectDescStrKey);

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
	public string SecretNameStrKey
	{
		get
		{
			return SecretNameStrKey_;
		}
		set
		{
			SecretNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string SecretName => ConfigDataUtils._0024Shb(SecretNameStrKey);

	[DebuggerNonUserCode]
	public string GetPathDescStrKey
	{
		get
		{
			return GetPathDescStrKey_;
		}
		set
		{
			GetPathDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string GetPathDesc => ConfigDataUtils._0024Shb(GetPathDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectOrganSurgeryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectOrganSurgeryInfo(ConfigDataSelfBuildSectOrganSurgeryInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		State_ = p1.State_;
		UnlockConditions_ = p1.UnlockConditions_.Clone();
		StudyCost_ = p1.StudyCost_.Clone();
		EffectType_ = p1.EffectType_;
		Params_ = p1.Params_.Clone();
		CategoryID_ = p1.CategoryID_;
		IconPath_ = p1.IconPath_;
		Rarity_ = p1.Rarity_;
		EffectDescStrKey_ = p1.EffectDescStrKey_;
		NameStrKey_ = p1.NameStrKey_;
		SecretNameStrKey_ = p1.SecretNameStrKey_;
		GetPathDescStrKey_ = p1.GetPathDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectOrganSurgeryInfo Clone()
	{
		return new ConfigDataSelfBuildSectOrganSurgeryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSelfBuildSectOrganSurgeryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSelfBuildSectOrganSurgeryInfo p1)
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
		if (State != p1.State)
		{
			return false;
		}
		if (!UnlockConditions_.Equals(p1.UnlockConditions_))
		{
			return false;
		}
		if (!StudyCost_.Equals(p1.StudyCost_))
		{
			return false;
		}
		if (EffectType != p1.EffectType)
		{
			return false;
		}
		if (!Params_.Equals(p1.Params_))
		{
			return false;
		}
		if (CategoryID != p1.CategoryID)
		{
			return false;
		}
		if (IconPath != p1.IconPath)
		{
			return false;
		}
		if (Rarity != p1.Rarity)
		{
			return false;
		}
		if (EffectDescStrKey != p1.EffectDescStrKey)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (SecretNameStrKey != p1.SecretNameStrKey)
		{
			return false;
		}
		if (GetPathDescStrKey != p1.GetPathDescStrKey)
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
		if (State != SBSectOrganSurgeryState.SBSectOrganSurgeryState_None)
		{
			num ^= State.GetHashCode();
		}
		num ^= UnlockConditions_.GetHashCode();
		num ^= StudyCost_.GetHashCode();
		if (EffectType != SBSectOrganSurgeryEffectType.SBSectOrganSurgeryEffectType_None)
		{
			num ^= EffectType.GetHashCode();
		}
		num ^= Params_.GetHashCode();
		if (CategoryID != 0)
		{
			num ^= CategoryID.GetHashCode();
		}
		if (IconPath.Length != 0)
		{
			num ^= IconPath.GetHashCode();
		}
		if (Rarity != Rarity.Rarity_None)
		{
			num ^= Rarity.GetHashCode();
		}
		if (EffectDescStrKey.Length != 0)
		{
			num ^= EffectDescStrKey.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (SecretNameStrKey.Length != 0)
		{
			num ^= SecretNameStrKey.GetHashCode();
		}
		if (GetPathDescStrKey.Length != 0)
		{
			num ^= GetPathDescStrKey.GetHashCode();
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
		if (State != SBSectOrganSurgeryState.SBSectOrganSurgeryState_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)State);
		}
		UnlockConditions_.WriteTo(p1, _repeated_UnlockConditions_codec);
		StudyCost_.WriteTo(p1, _repeated_StudyCost_codec);
		if (EffectType != SBSectOrganSurgeryEffectType.SBSectOrganSurgeryEffectType_None)
		{
			p1.WriteRawTag(48);
			p1.WriteEnum((int)EffectType);
		}
		Params_.WriteTo(p1, _repeated_Params_codec);
		if (CategoryID != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(CategoryID);
		}
		if (IconPath.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(IconPath);
		}
		if (Rarity != Rarity.Rarity_None)
		{
			p1.WriteRawTag(80);
			p1.WriteEnum((int)Rarity);
		}
		if (EffectDescStrKey.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(EffectDescStrKey);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(98);
			p1.WriteString(NameStrKey);
		}
		if (SecretNameStrKey.Length != 0)
		{
			p1.WriteRawTag(106);
			p1.WriteString(SecretNameStrKey);
		}
		if (GetPathDescStrKey.Length != 0)
		{
			p1.WriteRawTag(114);
			p1.WriteString(GetPathDescStrKey);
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
		if (State != SBSectOrganSurgeryState.SBSectOrganSurgeryState_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)State);
		}
		num += UnlockConditions_.CalculateSize(_repeated_UnlockConditions_codec);
		num += StudyCost_.CalculateSize(_repeated_StudyCost_codec);
		if (EffectType != SBSectOrganSurgeryEffectType.SBSectOrganSurgeryEffectType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)EffectType);
		}
		num += Params_.CalculateSize(_repeated_Params_codec);
		if (CategoryID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CategoryID);
		}
		if (IconPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IconPath);
		}
		if (Rarity != Rarity.Rarity_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Rarity);
		}
		if (EffectDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EffectDescStrKey);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (SecretNameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SecretNameStrKey);
		}
		if (GetPathDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GetPathDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSelfBuildSectOrganSurgeryInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.State != SBSectOrganSurgeryState.SBSectOrganSurgeryState_None)
		{
			State = p1.State;
		}
		if (UnlockConditions_ == CommonFields.DefaultConditionInfos)
		{
			UnlockConditions_ = CommonFields.TempConditionInfos;
			UnlockConditions_.Add(p1.UnlockConditions_);
			if (UnlockConditions_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				UnlockConditions_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			UnlockConditions_.Add(p1.UnlockConditions_);
		}
		if (StudyCost_ == CommonFields.DefaultItemInfos)
		{
			StudyCost_ = CommonFields.TempItemInfos;
			StudyCost_.Add(p1.StudyCost_);
			if (StudyCost_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				StudyCost_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			StudyCost_.Add(p1.StudyCost_);
		}
		if (p1.EffectType != SBSectOrganSurgeryEffectType.SBSectOrganSurgeryEffectType_None)
		{
			EffectType = p1.EffectType;
		}
		if (Params_ == CommonFields.DefaultInts)
		{
			Params_ = CommonFields.TempInts;
			Params_.Add(p1.Params_);
			if (Params_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Params_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Params_.Add(p1.Params_);
		}
		if (p1.CategoryID != 0)
		{
			CategoryID = p1.CategoryID;
		}
		if (p1.IconPath.Length != 0)
		{
			IconPath = p1.IconPath;
		}
		if (p1.Rarity != Rarity.Rarity_None)
		{
			Rarity = p1.Rarity;
		}
		if (p1.EffectDescStrKey.Length != 0)
		{
			EffectDescStrKey = p1.EffectDescStrKey;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.SecretNameStrKey.Length != 0)
		{
			SecretNameStrKey = p1.SecretNameStrKey;
		}
		if (p1.GetPathDescStrKey.Length != 0)
		{
			GetPathDescStrKey = p1.GetPathDescStrKey;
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
				State_ = (SBSectOrganSurgeryState)p1.ReadEnum();
				break;
			case 34u:
				if (UnlockConditions_ == CommonFields.DefaultConditionInfos)
				{
					UnlockConditions_ = CommonFields.TempConditionInfos;
					UnlockConditions_.AddEntriesFrom(p1, _repeated_UnlockConditions_codec);
					if (UnlockConditions_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						UnlockConditions_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					UnlockConditions_.AddEntriesFrom(p1, _repeated_UnlockConditions_codec);
				}
				break;
			case 42u:
				if (StudyCost_ == CommonFields.DefaultItemInfos)
				{
					StudyCost_ = CommonFields.TempItemInfos;
					StudyCost_.AddEntriesFrom(p1, _repeated_StudyCost_codec);
					if (StudyCost_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						StudyCost_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					StudyCost_.AddEntriesFrom(p1, _repeated_StudyCost_codec);
				}
				break;
			case 48u:
				EffectType_ = (SBSectOrganSurgeryEffectType)p1.ReadEnum();
				break;
			case 56u:
			case 58u:
				if (Params_ == CommonFields.DefaultInts)
				{
					Params_ = CommonFields.TempInts;
					Params_.AddEntriesFrom(p1, _repeated_Params_codec);
					if (Params_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Params_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Params_.AddEntriesFrom(p1, _repeated_Params_codec);
				}
				break;
			case 64u:
				CategoryID = p1.ReadInt32();
				break;
			case 74u:
				IconPath = string.Intern(p1.ReadString());
				break;
			case 80u:
				Rarity_ = (Rarity)p1.ReadEnum();
				break;
			case 90u:
				EffectDescStrKey = string.Intern(p1.ReadString());
				break;
			case 98u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 106u:
				SecretNameStrKey = string.Intern(p1.ReadString());
				break;
			case 114u:
				GetPathDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
