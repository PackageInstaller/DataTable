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

	private static readonly FieldCodec<CareerType> _repeated_Careers_codec = FieldCodec.ForEnum(90u, (CareerType result) => (int)result, (int result) => (CareerType)result);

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

	public string SoulStoneDesc => ConfigDataUtils._0024kGb(ItemDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSoulStoneInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulStoneInfo(ConfigDataSoulStoneInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		RandomPropertyGroupId_ = _1.RandomPropertyGroupId_;
		BaseProperties_ = _1.BaseProperties_.Clone();
		BaseGrowGroupId_ = _1.BaseGrowGroupId_;
		SuitGroupId_ = _1.SuitGroupId_;
		SoulType_ = _1.SoulType_;
		Group_ = _1.Group_;
		SoulNameId_ = _1.SoulNameId_;
		CommonMaterialIds_ = _1.CommonMaterialIds_.Clone();
		Careers_ = _1.Careers_.Clone();
		Icon_ = _1.Icon_;
		BaseTemplateId_ = _1.BaseTemplateId_;
		ItemDescStrKey_ = _1.ItemDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulStoneInfo Clone()
	{
		return new ConfigDataSoulStoneInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSoulStoneInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSoulStoneInfo _1)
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
		if (RandomPropertyGroupId != _1.RandomPropertyGroupId)
		{
			return false;
		}
		if (!BaseProperties_.Equals(_1.BaseProperties_))
		{
			return false;
		}
		if (BaseGrowGroupId != _1.BaseGrowGroupId)
		{
			return false;
		}
		if (SuitGroupId != _1.SuitGroupId)
		{
			return false;
		}
		if (SoulType != _1.SoulType)
		{
			return false;
		}
		if (Group != _1.Group)
		{
			return false;
		}
		if (SoulNameId != _1.SoulNameId)
		{
			return false;
		}
		if (!CommonMaterialIds_.Equals(_1.CommonMaterialIds_))
		{
			return false;
		}
		if (!Careers_.Equals(_1.Careers_))
		{
			return false;
		}
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (BaseTemplateId != _1.BaseTemplateId)
		{
			return false;
		}
		if (ItemDescStrKey != _1.ItemDescStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (RandomPropertyGroupId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(RandomPropertyGroupId);
		}
		BaseProperties_.WriteTo(_1, _repeated_BaseProperties_codec);
		if (BaseGrowGroupId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(BaseGrowGroupId);
		}
		if (SuitGroupId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(SuitGroupId);
		}
		if (SoulType != SoulStoneType.SoulStoneType_None)
		{
			_1.WriteRawTag(56);
			_1.WriteEnum((int)SoulType);
		}
		if (Group != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(Group);
		}
		if (SoulNameId != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(SoulNameId);
		}
		CommonMaterialIds_.WriteTo(_1, _repeated_CommonMaterialIds_codec);
		Careers_.WriteTo(_1, _repeated_Careers_codec);
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(98);
			_1.WriteString(Icon);
		}
		if (BaseTemplateId != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(BaseTemplateId);
		}
		if (ItemDescStrKey.Length != 0)
		{
			_1.WriteRawTag(114);
			_1.WriteString(ItemDescStrKey);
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
	public void MergeFrom(ConfigDataSoulStoneInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.RandomPropertyGroupId != 0)
		{
			RandomPropertyGroupId = _1.RandomPropertyGroupId;
		}
		if (BaseProperties_ == CommonFields.DefaultCommonPropertyInfos)
		{
			BaseProperties_ = CommonFields.TempCommonPropertyInfos;
			BaseProperties_.Add(_1.BaseProperties_);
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
			BaseProperties_.Add(_1.BaseProperties_);
		}
		if (_1.BaseGrowGroupId != 0)
		{
			BaseGrowGroupId = _1.BaseGrowGroupId;
		}
		if (_1.SuitGroupId != 0)
		{
			SuitGroupId = _1.SuitGroupId;
		}
		if (_1.SoulType != SoulStoneType.SoulStoneType_None)
		{
			SoulType = _1.SoulType;
		}
		if (_1.Group != 0)
		{
			Group = _1.Group;
		}
		if (_1.SoulNameId != 0)
		{
			SoulNameId = _1.SoulNameId;
		}
		if (CommonMaterialIds_ == CommonFields.DefaultInts)
		{
			CommonMaterialIds_ = CommonFields.TempInts;
			CommonMaterialIds_.Add(_1.CommonMaterialIds_);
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
			CommonMaterialIds_.Add(_1.CommonMaterialIds_);
		}
		if (Careers_ == CommonFields.DefaultCareerTypes)
		{
			Careers_ = CommonFields.TempCareerTypes;
			Careers_.Add(_1.Careers_);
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
			Careers_.Add(_1.Careers_);
		}
		if (_1.Icon.Length != 0)
		{
			Icon = _1.Icon;
		}
		if (_1.BaseTemplateId != 0)
		{
			BaseTemplateId = _1.BaseTemplateId;
		}
		if (_1.ItemDescStrKey.Length != 0)
		{
			ItemDescStrKey = _1.ItemDescStrKey;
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
				RandomPropertyGroupId = _1.ReadInt32();
				break;
			case 34u:
				if (BaseProperties_ == CommonFields.DefaultCommonPropertyInfos)
				{
					BaseProperties_ = CommonFields.TempCommonPropertyInfos;
					BaseProperties_.AddEntriesFrom(_1, _repeated_BaseProperties_codec);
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
					BaseProperties_.AddEntriesFrom(_1, _repeated_BaseProperties_codec);
				}
				break;
			case 40u:
				BaseGrowGroupId = _1.ReadInt32();
				break;
			case 48u:
				SuitGroupId = _1.ReadInt32();
				break;
			case 56u:
				SoulType_ = (SoulStoneType)_1.ReadEnum();
				break;
			case 64u:
				Group = _1.ReadInt32();
				break;
			case 72u:
				SoulNameId = _1.ReadInt32();
				break;
			case 80u:
			case 82u:
				if (CommonMaterialIds_ == CommonFields.DefaultInts)
				{
					CommonMaterialIds_ = CommonFields.TempInts;
					CommonMaterialIds_.AddEntriesFrom(_1, _repeated_CommonMaterialIds_codec);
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
					CommonMaterialIds_.AddEntriesFrom(_1, _repeated_CommonMaterialIds_codec);
				}
				break;
			case 88u:
			case 90u:
				if (Careers_ == CommonFields.DefaultCareerTypes)
				{
					Careers_ = CommonFields.TempCareerTypes;
					Careers_.AddEntriesFrom(_1, _repeated_Careers_codec);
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
					Careers_.AddEntriesFrom(_1, _repeated_Careers_codec);
				}
				break;
			case 98u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 104u:
				BaseTemplateId = _1.ReadInt32();
				break;
			case 114u:
				ItemDescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
