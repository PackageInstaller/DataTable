using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSoulStoneInfo : IMessage<ConfigDataSoulStoneInfo>, IMessage, IEquatable<ConfigDataSoulStoneInfo>, IDeepCloneable<ConfigDataSoulStoneInfo>
{
	public Dictionary<int, List<ConfigDataSoulRandomPropertyInfo>> SubGroup2Info = new Dictionary<int, List<ConfigDataSoulRandomPropertyInfo>>();

	public Dictionary<PropertiesId, Dictionary<int, int>> PropertyId2RedefineSuccessPrecent = new Dictionary<PropertiesId, Dictionary<int, int>>(EqualityComparerConfigData.m_propertiesIdComparer);

	private static readonly MessageParser<ConfigDataSoulStoneInfo> _parser = new MessageParser<ConfigDataSoulStoneInfo>(() => new ConfigDataSoulStoneInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int RandomPropertyGroupIdFieldNumber = 3;

	private int RandomPropertyGroupId_;

	public const int BasePropertiesFieldNumber = 4;

	private static readonly FieldCodec<CommonPropertyInfo> _repeated_BaseProperties_codec = FieldCodec.ForMessage(34u, CommonPropertyInfo.Parser);

	private RepeatedField<CommonPropertyInfo> BaseProperties_ = CommonFields.DefaultCommonPropertyInfos;

	public const int BaseGrowGroupIdFieldNumber = 5;

	private int BaseGrowGroupId_;

	public const int SuitGroupIdFieldNumber = 6;

	private int SuitGroupId_;

	public const int SoulTypeFieldNumber = 7;

	private SoulStoneType SoulType_;

	public const int GroupFieldNumber = 8;

	private int Group_;

	public const int SoulNameIdFieldNumber = 9;

	private int SoulNameId_;

	public const int CommonMaterialIdsFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_CommonMaterialIds_codec = FieldCodec.ForInt32(82u);

	private RepeatedField<int> CommonMaterialIds_ = CommonFields.DefaultInts;

	public const int CareersFieldNumber = 11;

	private static readonly FieldCodec<CareerType> _repeated_Careers_codec = FieldCodec.ForEnum(90u, (CareerType p1) => (int)p1, (int p1) => (CareerType)p1);

	private RepeatedField<CareerType> Careers_ = CommonFields.DefaultCareerTypes;

	public const int IconFieldNumber = 12;

	private string Icon_ = "";

	public const int BaseTemplateIdFieldNumber = 13;

	private int BaseTemplateId_;

	public const int ItemDescStrKeyFieldNumber = 14;

	private string ItemDescStrKey_ = "";

	public static int MaxSoulNameId { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSoulStoneInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSoulStoneInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int RandomPropertyGroupId
	{
		get
		{
			return RandomPropertyGroupId_;
		}
		set
		{
			RandomPropertyGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<CommonPropertyInfo> BaseProperties => BaseProperties_;

	[DebuggerNonUserCode]
	public int BaseGrowGroupId
	{
		get
		{
			return BaseGrowGroupId_;
		}
		set
		{
			BaseGrowGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SuitGroupId
	{
		get
		{
			return SuitGroupId_;
		}
		set
		{
			SuitGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SoulStoneType SoulType
	{
		get
		{
			return SoulType_;
		}
		set
		{
			SoulType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Group
	{
		get
		{
			return Group_;
		}
		set
		{
			Group_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SoulNameId
	{
		get
		{
			return SoulNameId_;
		}
		set
		{
			SoulNameId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CommonMaterialIds => CommonMaterialIds_;

	[DebuggerNonUserCode]
	public RepeatedField<CareerType> Careers => Careers_;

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
	public int BaseTemplateId
	{
		get
		{
			return BaseTemplateId_;
		}
		set
		{
			BaseTemplateId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string ItemDescStrKey
	{
		get
		{
			return ItemDescStrKey_;
		}
		set
		{
			ItemDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string SoulStoneDesc => ConfigDataUtils._0024Shb(ItemDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSoulStoneInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulStoneInfo(ConfigDataSoulStoneInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		RandomPropertyGroupId_ = p1.RandomPropertyGroupId_;
		BaseProperties_ = p1.BaseProperties_.Clone();
		BaseGrowGroupId_ = p1.BaseGrowGroupId_;
		SuitGroupId_ = p1.SuitGroupId_;
		SoulType_ = p1.SoulType_;
		Group_ = p1.Group_;
		SoulNameId_ = p1.SoulNameId_;
		CommonMaterialIds_ = p1.CommonMaterialIds_.Clone();
		Careers_ = p1.Careers_.Clone();
		Icon_ = p1.Icon_;
		BaseTemplateId_ = p1.BaseTemplateId_;
		ItemDescStrKey_ = p1.ItemDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulStoneInfo Clone()
	{
		return new ConfigDataSoulStoneInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSoulStoneInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSoulStoneInfo p1)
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
		if (RandomPropertyGroupId != p1.RandomPropertyGroupId)
		{
			return false;
		}
		if (!BaseProperties_.Equals(p1.BaseProperties_))
		{
			return false;
		}
		if (BaseGrowGroupId != p1.BaseGrowGroupId)
		{
			return false;
		}
		if (SuitGroupId != p1.SuitGroupId)
		{
			return false;
		}
		if (SoulType != p1.SoulType)
		{
			return false;
		}
		if (Group != p1.Group)
		{
			return false;
		}
		if (SoulNameId != p1.SoulNameId)
		{
			return false;
		}
		if (!CommonMaterialIds_.Equals(p1.CommonMaterialIds_))
		{
			return false;
		}
		if (!Careers_.Equals(p1.Careers_))
		{
			return false;
		}
		if (Icon != p1.Icon)
		{
			return false;
		}
		if (BaseTemplateId != p1.BaseTemplateId)
		{
			return false;
		}
		if (ItemDescStrKey != p1.ItemDescStrKey)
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
		if (RandomPropertyGroupId != 0)
		{
			num ^= RandomPropertyGroupId.GetHashCode();
		}
		num ^= BaseProperties_.GetHashCode();
		if (BaseGrowGroupId != 0)
		{
			num ^= BaseGrowGroupId.GetHashCode();
		}
		if (SuitGroupId != 0)
		{
			num ^= SuitGroupId.GetHashCode();
		}
		if (SoulType != SoulStoneType.SoulStoneType_None)
		{
			num ^= SoulType.GetHashCode();
		}
		if (Group != 0)
		{
			num ^= Group.GetHashCode();
		}
		if (SoulNameId != 0)
		{
			num ^= SoulNameId.GetHashCode();
		}
		num ^= CommonMaterialIds_.GetHashCode();
		num ^= Careers_.GetHashCode();
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (BaseTemplateId != 0)
		{
			num ^= BaseTemplateId.GetHashCode();
		}
		if (ItemDescStrKey.Length != 0)
		{
			num ^= ItemDescStrKey.GetHashCode();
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
		if (RandomPropertyGroupId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(RandomPropertyGroupId);
		}
		BaseProperties_.WriteTo(p1, _repeated_BaseProperties_codec);
		if (BaseGrowGroupId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(BaseGrowGroupId);
		}
		if (SuitGroupId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(SuitGroupId);
		}
		if (SoulType != SoulStoneType.SoulStoneType_None)
		{
			p1.WriteRawTag(56);
			p1.WriteEnum((int)SoulType);
		}
		if (Group != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(Group);
		}
		if (SoulNameId != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(SoulNameId);
		}
		CommonMaterialIds_.WriteTo(p1, _repeated_CommonMaterialIds_codec);
		Careers_.WriteTo(p1, _repeated_Careers_codec);
		if (Icon.Length != 0)
		{
			p1.WriteRawTag(98);
			p1.WriteString(Icon);
		}
		if (BaseTemplateId != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(BaseTemplateId);
		}
		if (ItemDescStrKey.Length != 0)
		{
			p1.WriteRawTag(114);
			p1.WriteString(ItemDescStrKey);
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
		if (RandomPropertyGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RandomPropertyGroupId);
		}
		num += BaseProperties_.CalculateSize(_repeated_BaseProperties_codec);
		if (BaseGrowGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BaseGrowGroupId);
		}
		if (SuitGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SuitGroupId);
		}
		if (SoulType != SoulStoneType.SoulStoneType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)SoulType);
		}
		if (Group != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Group);
		}
		if (SoulNameId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SoulNameId);
		}
		num += CommonMaterialIds_.CalculateSize(_repeated_CommonMaterialIds_codec);
		num += Careers_.CalculateSize(_repeated_Careers_codec);
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (BaseTemplateId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BaseTemplateId);
		}
		if (ItemDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ItemDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSoulStoneInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.RandomPropertyGroupId != 0)
		{
			RandomPropertyGroupId = p1.RandomPropertyGroupId;
		}
		if (BaseProperties_ == CommonFields.DefaultCommonPropertyInfos)
		{
			BaseProperties_ = CommonFields.TempCommonPropertyInfos;
			BaseProperties_.Add(p1.BaseProperties_);
			if (BaseProperties_.Count != 0)
			{
				CommonFields.TempCommonPropertyInfos = new RepeatedField<CommonPropertyInfo>();
			}
			else
			{
				BaseProperties_ = CommonFields.DefaultCommonPropertyInfos;
			}
		}
		else
		{
			BaseProperties_.Add(p1.BaseProperties_);
		}
		if (p1.BaseGrowGroupId != 0)
		{
			BaseGrowGroupId = p1.BaseGrowGroupId;
		}
		if (p1.SuitGroupId != 0)
		{
			SuitGroupId = p1.SuitGroupId;
		}
		if (p1.SoulType != SoulStoneType.SoulStoneType_None)
		{
			SoulType = p1.SoulType;
		}
		if (p1.Group != 0)
		{
			Group = p1.Group;
		}
		if (p1.SoulNameId != 0)
		{
			SoulNameId = p1.SoulNameId;
		}
		if (CommonMaterialIds_ == CommonFields.DefaultInts)
		{
			CommonMaterialIds_ = CommonFields.TempInts;
			CommonMaterialIds_.Add(p1.CommonMaterialIds_);
			if (CommonMaterialIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				CommonMaterialIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			CommonMaterialIds_.Add(p1.CommonMaterialIds_);
		}
		if (Careers_ == CommonFields.DefaultCareerTypes)
		{
			Careers_ = CommonFields.TempCareerTypes;
			Careers_.Add(p1.Careers_);
			if (Careers_.Count != 0)
			{
				CommonFields.TempCareerTypes = new RepeatedField<CareerType>();
			}
			else
			{
				Careers_ = CommonFields.DefaultCareerTypes;
			}
		}
		else
		{
			Careers_.Add(p1.Careers_);
		}
		if (p1.Icon.Length != 0)
		{
			Icon = p1.Icon;
		}
		if (p1.BaseTemplateId != 0)
		{
			BaseTemplateId = p1.BaseTemplateId;
		}
		if (p1.ItemDescStrKey.Length != 0)
		{
			ItemDescStrKey = p1.ItemDescStrKey;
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
				RandomPropertyGroupId = p1.ReadInt32();
				break;
			case 34u:
				if (BaseProperties_ == CommonFields.DefaultCommonPropertyInfos)
				{
					BaseProperties_ = CommonFields.TempCommonPropertyInfos;
					BaseProperties_.AddEntriesFrom(p1, _repeated_BaseProperties_codec);
					if (BaseProperties_.Count != 0)
					{
						CommonFields.TempCommonPropertyInfos = new RepeatedField<CommonPropertyInfo>();
					}
					else
					{
						BaseProperties_ = CommonFields.DefaultCommonPropertyInfos;
					}
				}
				else
				{
					BaseProperties_.AddEntriesFrom(p1, _repeated_BaseProperties_codec);
				}
				break;
			case 40u:
				BaseGrowGroupId = p1.ReadInt32();
				break;
			case 48u:
				SuitGroupId = p1.ReadInt32();
				break;
			case 56u:
				SoulType_ = (SoulStoneType)p1.ReadEnum();
				break;
			case 64u:
				Group = p1.ReadInt32();
				break;
			case 72u:
				SoulNameId = p1.ReadInt32();
				break;
			case 80u:
			case 82u:
				if (CommonMaterialIds_ == CommonFields.DefaultInts)
				{
					CommonMaterialIds_ = CommonFields.TempInts;
					CommonMaterialIds_.AddEntriesFrom(p1, _repeated_CommonMaterialIds_codec);
					if (CommonMaterialIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						CommonMaterialIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					CommonMaterialIds_.AddEntriesFrom(p1, _repeated_CommonMaterialIds_codec);
				}
				break;
			case 88u:
			case 90u:
				if (Careers_ == CommonFields.DefaultCareerTypes)
				{
					Careers_ = CommonFields.TempCareerTypes;
					Careers_.AddEntriesFrom(p1, _repeated_Careers_codec);
					if (Careers_.Count != 0)
					{
						CommonFields.TempCareerTypes = new RepeatedField<CareerType>();
					}
					else
					{
						Careers_ = CommonFields.DefaultCareerTypes;
					}
				}
				else
				{
					Careers_.AddEntriesFrom(p1, _repeated_Careers_codec);
				}
				break;
			case 98u:
				Icon = string.Intern(p1.ReadString());
				break;
			case 104u:
				BaseTemplateId = p1.ReadInt32();
				break;
			case 114u:
				ItemDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
