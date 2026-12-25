using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFaBaoLevelInfo : IMessage<ConfigDataFaBaoLevelInfo>, IMessage, IEquatable<ConfigDataFaBaoLevelInfo>, IDeepCloneable<ConfigDataFaBaoLevelInfo>
{
	public List<ConfigDataFaBaoForgeSlotInfo> ForgeSlotInfos = new List<ConfigDataFaBaoForgeSlotInfo>();

	public List<int> ActiveSkillIds = new List<int>();

	private static readonly MessageParser<ConfigDataFaBaoLevelInfo> _parser = new MessageParser<ConfigDataFaBaoLevelInfo>(() => new ConfigDataFaBaoLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int FaBaoIdFieldNumber = 3;

	private int FaBaoId_;

	public const int LevelFieldNumber = 4;

	private int Level_;

	public const int PropertiesListFieldNumber = 5;

	private static readonly FieldCodec<CommonPropertyInfo> _repeated_PropertiesList_codec = FieldCodec.ForMessage(42u, CommonPropertyInfo.Parser);

	private RepeatedField<CommonPropertyInfo> PropertiesList_ = CommonFields.DefaultCommonPropertyInfos;

	public const int SlotInfosFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_SlotInfos_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> SlotInfos_ = CommonFields.DefaultInts;

	public const int SkillPointByForgeFieldNumber = 7;

	private int SkillPointByForge_;

	public const int SkillIdFieldNumber = 8;

	private int SkillId_;

	public const int SkillGroupFieldNumber = 9;

	private int SkillGroup_;

	public const int EnchantBufIdsFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_EnchantBufIds_codec = FieldCodec.ForInt32(82u);

	private RepeatedField<int> EnchantBufIds_ = CommonFields.DefaultInts;

	public const int EnchantGroupFieldNumber = 11;

	private int EnchantGroup_;

	public const int EffectIdFieldNumber = 12;

	private int EffectId_;

	public const int ForgeUnlockCondInfoListFieldNumber = 13;

	private static readonly FieldCodec<FaBaoCondInfo> _repeated_ForgeUnlockCondInfoList_codec = FieldCodec.ForMessage(106u, FaBaoCondInfo.Parser);

	private RepeatedField<FaBaoCondInfo> ForgeUnlockCondInfoList_ = CommonFields.DefaultFaBaoCondInfos;

	public const int EnergyRecoverRuleIdsFieldNumber = 14;

	private static readonly FieldCodec<int> _repeated_EnergyRecoverRuleIds_codec = FieldCodec.ForInt32(114u);

	private RepeatedField<int> EnergyRecoverRuleIds_ = CommonFields.DefaultInts;

	public const int CarrySlotRatioFieldNumber = 15;

	private int CarrySlotRatio_;

	public const int EnchantBufDescsStrKeyFieldNumber = 16;

	private string EnchantBufDescsStrKey_ = "";

	public ConfigDataFaBaoSkillInfo FaBaoSkillExt { get; set; }

	public ConfigDataSkillInfo SkillInfo { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFaBaoLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFaBaoLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int FaBaoId
	{
		get
		{
			return FaBaoId_;
		}
		set
		{
			FaBaoId_ = value;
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
	public RepeatedField<CommonPropertyInfo> PropertiesList => PropertiesList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> SlotInfos => SlotInfos_;

	[DebuggerNonUserCode]
	public int SkillPointByForge
	{
		get
		{
			return SkillPointByForge_;
		}
		set
		{
			SkillPointByForge_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SkillId
	{
		get
		{
			return SkillId_;
		}
		set
		{
			SkillId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SkillGroup
	{
		get
		{
			return SkillGroup_;
		}
		set
		{
			SkillGroup_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> EnchantBufIds => EnchantBufIds_;

	[DebuggerNonUserCode]
	public int EnchantGroup
	{
		get
		{
			return EnchantGroup_;
		}
		set
		{
			EnchantGroup_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EffectId
	{
		get
		{
			return EffectId_;
		}
		set
		{
			EffectId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<FaBaoCondInfo> ForgeUnlockCondInfoList => ForgeUnlockCondInfoList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> EnergyRecoverRuleIds => EnergyRecoverRuleIds_;

	[DebuggerNonUserCode]
	public int CarrySlotRatio
	{
		get
		{
			return CarrySlotRatio_;
		}
		set
		{
			CarrySlotRatio_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string EnchantBufDescsStrKey
	{
		get
		{
			return EnchantBufDescsStrKey_;
		}
		set
		{
			EnchantBufDescsStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string EnchantBufDescs => ConfigDataUtils._0024Shb(EnchantBufDescsStrKey);

	public int GetForgeSlotNum()
	{
		return ForgeSlotInfos.Count;
	}

	public ConfigDataFaBaoForgeSlotInfo GetForgeSlotInfo(int p1)
	{
		if (p1 < 0 || p1 >= ForgeSlotInfos.Count)
		{
			return null;
		}
		return ForgeSlotInfos.get_Item(p1);
	}

	public ConfigDataFaBaoForgeSlotInfo GetForgeSlotInfoById(int p1)
	{
		foreach (ConfigDataFaBaoForgeSlotInfo forgeSlotInfo in ForgeSlotInfos)
		{
			if (forgeSlotInfo.ID == p1)
			{
				return forgeSlotInfo;
			}
		}
		return null;
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoLevelInfo(ConfigDataFaBaoLevelInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		FaBaoId_ = p1.FaBaoId_;
		Level_ = p1.Level_;
		PropertiesList_ = p1.PropertiesList_.Clone();
		SlotInfos_ = p1.SlotInfos_.Clone();
		SkillPointByForge_ = p1.SkillPointByForge_;
		SkillId_ = p1.SkillId_;
		SkillGroup_ = p1.SkillGroup_;
		EnchantBufIds_ = p1.EnchantBufIds_.Clone();
		EnchantGroup_ = p1.EnchantGroup_;
		EffectId_ = p1.EffectId_;
		ForgeUnlockCondInfoList_ = p1.ForgeUnlockCondInfoList_.Clone();
		EnergyRecoverRuleIds_ = p1.EnergyRecoverRuleIds_.Clone();
		CarrySlotRatio_ = p1.CarrySlotRatio_;
		EnchantBufDescsStrKey_ = p1.EnchantBufDescsStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoLevelInfo Clone()
	{
		return new ConfigDataFaBaoLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFaBaoLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFaBaoLevelInfo p1)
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
		if (FaBaoId != p1.FaBaoId)
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (!PropertiesList_.Equals(p1.PropertiesList_))
		{
			return false;
		}
		if (!SlotInfos_.Equals(p1.SlotInfos_))
		{
			return false;
		}
		if (SkillPointByForge != p1.SkillPointByForge)
		{
			return false;
		}
		if (SkillId != p1.SkillId)
		{
			return false;
		}
		if (SkillGroup != p1.SkillGroup)
		{
			return false;
		}
		if (!EnchantBufIds_.Equals(p1.EnchantBufIds_))
		{
			return false;
		}
		if (EnchantGroup != p1.EnchantGroup)
		{
			return false;
		}
		if (EffectId != p1.EffectId)
		{
			return false;
		}
		if (!ForgeUnlockCondInfoList_.Equals(p1.ForgeUnlockCondInfoList_))
		{
			return false;
		}
		if (!EnergyRecoverRuleIds_.Equals(p1.EnergyRecoverRuleIds_))
		{
			return false;
		}
		if (CarrySlotRatio != p1.CarrySlotRatio)
		{
			return false;
		}
		if (EnchantBufDescsStrKey != p1.EnchantBufDescsStrKey)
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
		if (FaBaoId != 0)
		{
			num ^= FaBaoId.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		num ^= PropertiesList_.GetHashCode();
		num ^= SlotInfos_.GetHashCode();
		if (SkillPointByForge != 0)
		{
			num ^= SkillPointByForge.GetHashCode();
		}
		if (SkillId != 0)
		{
			num ^= SkillId.GetHashCode();
		}
		if (SkillGroup != 0)
		{
			num ^= SkillGroup.GetHashCode();
		}
		num ^= EnchantBufIds_.GetHashCode();
		if (EnchantGroup != 0)
		{
			num ^= EnchantGroup.GetHashCode();
		}
		if (EffectId != 0)
		{
			num ^= EffectId.GetHashCode();
		}
		num ^= ForgeUnlockCondInfoList_.GetHashCode();
		num ^= EnergyRecoverRuleIds_.GetHashCode();
		if (CarrySlotRatio != 0)
		{
			num ^= CarrySlotRatio.GetHashCode();
		}
		if (EnchantBufDescsStrKey.Length != 0)
		{
			num ^= EnchantBufDescsStrKey.GetHashCode();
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
		if (FaBaoId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(FaBaoId);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Level);
		}
		PropertiesList_.WriteTo(p1, _repeated_PropertiesList_codec);
		SlotInfos_.WriteTo(p1, _repeated_SlotInfos_codec);
		if (SkillPointByForge != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(SkillPointByForge);
		}
		if (SkillId != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(SkillId);
		}
		if (SkillGroup != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(SkillGroup);
		}
		EnchantBufIds_.WriteTo(p1, _repeated_EnchantBufIds_codec);
		if (EnchantGroup != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(EnchantGroup);
		}
		if (EffectId != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(EffectId);
		}
		ForgeUnlockCondInfoList_.WriteTo(p1, _repeated_ForgeUnlockCondInfoList_codec);
		EnergyRecoverRuleIds_.WriteTo(p1, _repeated_EnergyRecoverRuleIds_codec);
		if (CarrySlotRatio != 0)
		{
			p1.WriteRawTag(120);
			p1.WriteInt32(CarrySlotRatio);
		}
		if (EnchantBufDescsStrKey.Length != 0)
		{
			p1.WriteRawTag(130, 1);
			p1.WriteString(EnchantBufDescsStrKey);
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
		if (FaBaoId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FaBaoId);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		num += PropertiesList_.CalculateSize(_repeated_PropertiesList_codec);
		num += SlotInfos_.CalculateSize(_repeated_SlotInfos_codec);
		if (SkillPointByForge != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillPointByForge);
		}
		if (SkillId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillId);
		}
		if (SkillGroup != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillGroup);
		}
		num += EnchantBufIds_.CalculateSize(_repeated_EnchantBufIds_codec);
		if (EnchantGroup != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EnchantGroup);
		}
		if (EffectId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EffectId);
		}
		num += ForgeUnlockCondInfoList_.CalculateSize(_repeated_ForgeUnlockCondInfoList_codec);
		num += EnergyRecoverRuleIds_.CalculateSize(_repeated_EnergyRecoverRuleIds_codec);
		if (CarrySlotRatio != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CarrySlotRatio);
		}
		if (EnchantBufDescsStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(EnchantBufDescsStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFaBaoLevelInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.FaBaoId != 0)
		{
			FaBaoId = p1.FaBaoId;
		}
		if (p1.Level != 0)
		{
			Level = p1.Level;
		}
		if (PropertiesList_ == CommonFields.DefaultCommonPropertyInfos)
		{
			PropertiesList_ = CommonFields.TempCommonPropertyInfos;
			PropertiesList_.Add(p1.PropertiesList_);
			if (PropertiesList_.Count != 0)
			{
				CommonFields.TempCommonPropertyInfos = new RepeatedField<CommonPropertyInfo>();
			}
			else
			{
				PropertiesList_ = CommonFields.DefaultCommonPropertyInfos;
			}
		}
		else
		{
			PropertiesList_.Add(p1.PropertiesList_);
		}
		if (SlotInfos_ == CommonFields.DefaultInts)
		{
			SlotInfos_ = CommonFields.TempInts;
			SlotInfos_.Add(p1.SlotInfos_);
			if (SlotInfos_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				SlotInfos_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			SlotInfos_.Add(p1.SlotInfos_);
		}
		if (p1.SkillPointByForge != 0)
		{
			SkillPointByForge = p1.SkillPointByForge;
		}
		if (p1.SkillId != 0)
		{
			SkillId = p1.SkillId;
		}
		if (p1.SkillGroup != 0)
		{
			SkillGroup = p1.SkillGroup;
		}
		if (EnchantBufIds_ == CommonFields.DefaultInts)
		{
			EnchantBufIds_ = CommonFields.TempInts;
			EnchantBufIds_.Add(p1.EnchantBufIds_);
			if (EnchantBufIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				EnchantBufIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			EnchantBufIds_.Add(p1.EnchantBufIds_);
		}
		if (p1.EnchantGroup != 0)
		{
			EnchantGroup = p1.EnchantGroup;
		}
		if (p1.EffectId != 0)
		{
			EffectId = p1.EffectId;
		}
		if (ForgeUnlockCondInfoList_ == CommonFields.DefaultFaBaoCondInfos)
		{
			ForgeUnlockCondInfoList_ = CommonFields.TempFaBaoCondInfos;
			ForgeUnlockCondInfoList_.Add(p1.ForgeUnlockCondInfoList_);
			if (ForgeUnlockCondInfoList_.Count != 0)
			{
				CommonFields.TempFaBaoCondInfos = new RepeatedField<FaBaoCondInfo>();
			}
			else
			{
				ForgeUnlockCondInfoList_ = CommonFields.DefaultFaBaoCondInfos;
			}
		}
		else
		{
			ForgeUnlockCondInfoList_.Add(p1.ForgeUnlockCondInfoList_);
		}
		if (EnergyRecoverRuleIds_ == CommonFields.DefaultInts)
		{
			EnergyRecoverRuleIds_ = CommonFields.TempInts;
			EnergyRecoverRuleIds_.Add(p1.EnergyRecoverRuleIds_);
			if (EnergyRecoverRuleIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				EnergyRecoverRuleIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			EnergyRecoverRuleIds_.Add(p1.EnergyRecoverRuleIds_);
		}
		if (p1.CarrySlotRatio != 0)
		{
			CarrySlotRatio = p1.CarrySlotRatio;
		}
		if (p1.EnchantBufDescsStrKey.Length != 0)
		{
			EnchantBufDescsStrKey = p1.EnchantBufDescsStrKey;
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
				FaBaoId = p1.ReadInt32();
				break;
			case 32u:
				Level = p1.ReadInt32();
				break;
			case 42u:
				if (PropertiesList_ == CommonFields.DefaultCommonPropertyInfos)
				{
					PropertiesList_ = CommonFields.TempCommonPropertyInfos;
					PropertiesList_.AddEntriesFrom(p1, _repeated_PropertiesList_codec);
					if (PropertiesList_.Count != 0)
					{
						CommonFields.TempCommonPropertyInfos = new RepeatedField<CommonPropertyInfo>();
					}
					else
					{
						PropertiesList_ = CommonFields.DefaultCommonPropertyInfos;
					}
				}
				else
				{
					PropertiesList_.AddEntriesFrom(p1, _repeated_PropertiesList_codec);
				}
				break;
			case 48u:
			case 50u:
				if (SlotInfos_ == CommonFields.DefaultInts)
				{
					SlotInfos_ = CommonFields.TempInts;
					SlotInfos_.AddEntriesFrom(p1, _repeated_SlotInfos_codec);
					if (SlotInfos_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						SlotInfos_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					SlotInfos_.AddEntriesFrom(p1, _repeated_SlotInfos_codec);
				}
				break;
			case 56u:
				SkillPointByForge = p1.ReadInt32();
				break;
			case 64u:
				SkillId = p1.ReadInt32();
				break;
			case 72u:
				SkillGroup = p1.ReadInt32();
				break;
			case 80u:
			case 82u:
				if (EnchantBufIds_ == CommonFields.DefaultInts)
				{
					EnchantBufIds_ = CommonFields.TempInts;
					EnchantBufIds_.AddEntriesFrom(p1, _repeated_EnchantBufIds_codec);
					if (EnchantBufIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						EnchantBufIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					EnchantBufIds_.AddEntriesFrom(p1, _repeated_EnchantBufIds_codec);
				}
				break;
			case 88u:
				EnchantGroup = p1.ReadInt32();
				break;
			case 96u:
				EffectId = p1.ReadInt32();
				break;
			case 106u:
				if (ForgeUnlockCondInfoList_ == CommonFields.DefaultFaBaoCondInfos)
				{
					ForgeUnlockCondInfoList_ = CommonFields.TempFaBaoCondInfos;
					ForgeUnlockCondInfoList_.AddEntriesFrom(p1, _repeated_ForgeUnlockCondInfoList_codec);
					if (ForgeUnlockCondInfoList_.Count != 0)
					{
						CommonFields.TempFaBaoCondInfos = new RepeatedField<FaBaoCondInfo>();
					}
					else
					{
						ForgeUnlockCondInfoList_ = CommonFields.DefaultFaBaoCondInfos;
					}
				}
				else
				{
					ForgeUnlockCondInfoList_.AddEntriesFrom(p1, _repeated_ForgeUnlockCondInfoList_codec);
				}
				break;
			case 112u:
			case 114u:
				if (EnergyRecoverRuleIds_ == CommonFields.DefaultInts)
				{
					EnergyRecoverRuleIds_ = CommonFields.TempInts;
					EnergyRecoverRuleIds_.AddEntriesFrom(p1, _repeated_EnergyRecoverRuleIds_codec);
					if (EnergyRecoverRuleIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						EnergyRecoverRuleIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					EnergyRecoverRuleIds_.AddEntriesFrom(p1, _repeated_EnergyRecoverRuleIds_codec);
				}
				break;
			case 120u:
				CarrySlotRatio = p1.ReadInt32();
				break;
			case 130u:
				EnchantBufDescsStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
