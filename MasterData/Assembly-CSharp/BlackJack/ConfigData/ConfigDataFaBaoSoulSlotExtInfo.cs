using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFaBaoSoulSlotExtInfo : IMessage<ConfigDataFaBaoSoulSlotExtInfo>, IMessage, IEquatable<ConfigDataFaBaoSoulSlotExtInfo>, IDeepCloneable<ConfigDataFaBaoSoulSlotExtInfo>
{
	public int Level;

	private static readonly MessageParser<ConfigDataFaBaoSoulSlotExtInfo> _parser = new MessageParser<ConfigDataFaBaoSoulSlotExtInfo>(() => new ConfigDataFaBaoSoulSlotExtInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SlotTypeFieldNumber = 3;

	private FaBaoSoulType SlotType_;

	public const int PreCondInfoListFieldNumber = 4;

	private static readonly FieldCodec<FaBaoCondInfo> _repeated_PreCondInfoList_codec = FieldCodec.ForMessage(34u, FaBaoCondInfo.Parser);

	private RepeatedField<FaBaoCondInfo> PreCondInfoList_ = CommonFields.DefaultFaBaoCondInfos;

	public const int UnlockSkillPointFieldNumber = 5;

	private int UnlockSkillPoint_;

	public const int UnlockNeedItemsFieldNumber = 6;

	private static readonly FieldCodec<ItemInfo> _repeated_UnlockNeedItems_codec = FieldCodec.ForMessage(50u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> UnlockNeedItems_ = CommonFields.DefaultItemInfos;

	public const int PointPropertiesListFieldNumber = 7;

	private static readonly FieldCodec<CommonPropertyInfo> _repeated_PointPropertiesList_codec = FieldCodec.ForMessage(58u, CommonPropertyInfo.Parser);

	private RepeatedField<CommonPropertyInfo> PointPropertiesList_ = CommonFields.DefaultCommonPropertyInfos;

	public const int PointAssistIdFieldNumber = 8;

	private int PointAssistId_;

	public const int LinbaoTypeFieldNumber = 9;

	private static readonly FieldCodec<FaBaoLinbaoType> _repeated_LinbaoType_codec = FieldCodec.ForEnum(74u, (FaBaoLinbaoType p1) => (int)p1, (int p1) => (FaBaoLinbaoType)p1);

	private RepeatedField<FaBaoLinbaoType> LinbaoType_ = CommonFields.DefaultFaBaoLinbaoTypes;

	public const int SlotDescStrKeyFieldNumber = 10;

	private string SlotDescStrKey_ = "";

	public const int PreCondInfoStrKeyFieldNumber = 11;

	private string PreCondInfoStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFaBaoSoulSlotExtInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFaBaoSoulSlotExtInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public FaBaoSoulType SlotType
	{
		get
		{
			return SlotType_;
		}
		set
		{
			SlotType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<FaBaoCondInfo> PreCondInfoList => PreCondInfoList_;

	[DebuggerNonUserCode]
	public int UnlockSkillPoint
	{
		get
		{
			return UnlockSkillPoint_;
		}
		set
		{
			UnlockSkillPoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> UnlockNeedItems => UnlockNeedItems_;

	[DebuggerNonUserCode]
	public RepeatedField<CommonPropertyInfo> PointPropertiesList => PointPropertiesList_;

	[DebuggerNonUserCode]
	public int PointAssistId
	{
		get
		{
			return PointAssistId_;
		}
		set
		{
			PointAssistId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<FaBaoLinbaoType> LinbaoType => LinbaoType_;

	[DebuggerNonUserCode]
	public string SlotDescStrKey
	{
		get
		{
			return SlotDescStrKey_;
		}
		set
		{
			SlotDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string SlotDesc => ConfigDataUtils._0024Shb(SlotDescStrKey);

	[DebuggerNonUserCode]
	public string PreCondInfoStrKey
	{
		get
		{
			return PreCondInfoStrKey_;
		}
		set
		{
			PreCondInfoStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string PreCondInfoTipStr => ConfigDataUtils._0024Shb(PreCondInfoStrKey);

	[DebuggerNonUserCode]
	public ConfigDataFaBaoSoulSlotExtInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoSoulSlotExtInfo(ConfigDataFaBaoSoulSlotExtInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		SlotType_ = p1.SlotType_;
		PreCondInfoList_ = p1.PreCondInfoList_.Clone();
		UnlockSkillPoint_ = p1.UnlockSkillPoint_;
		UnlockNeedItems_ = p1.UnlockNeedItems_.Clone();
		PointPropertiesList_ = p1.PointPropertiesList_.Clone();
		PointAssistId_ = p1.PointAssistId_;
		LinbaoType_ = p1.LinbaoType_.Clone();
		SlotDescStrKey_ = p1.SlotDescStrKey_;
		PreCondInfoStrKey_ = p1.PreCondInfoStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoSoulSlotExtInfo Clone()
	{
		return new ConfigDataFaBaoSoulSlotExtInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFaBaoSoulSlotExtInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFaBaoSoulSlotExtInfo p1)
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
		if (SlotType != p1.SlotType)
		{
			return false;
		}
		if (!PreCondInfoList_.Equals(p1.PreCondInfoList_))
		{
			return false;
		}
		if (UnlockSkillPoint != p1.UnlockSkillPoint)
		{
			return false;
		}
		if (!UnlockNeedItems_.Equals(p1.UnlockNeedItems_))
		{
			return false;
		}
		if (!PointPropertiesList_.Equals(p1.PointPropertiesList_))
		{
			return false;
		}
		if (PointAssistId != p1.PointAssistId)
		{
			return false;
		}
		if (!LinbaoType_.Equals(p1.LinbaoType_))
		{
			return false;
		}
		if (SlotDescStrKey != p1.SlotDescStrKey)
		{
			return false;
		}
		if (PreCondInfoStrKey != p1.PreCondInfoStrKey)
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
		if (SlotType != FaBaoSoulType.FaBaoSoulType_Unknow)
		{
			num ^= SlotType.GetHashCode();
		}
		num ^= PreCondInfoList_.GetHashCode();
		if (UnlockSkillPoint != 0)
		{
			num ^= UnlockSkillPoint.GetHashCode();
		}
		num ^= UnlockNeedItems_.GetHashCode();
		num ^= PointPropertiesList_.GetHashCode();
		if (PointAssistId != 0)
		{
			num ^= PointAssistId.GetHashCode();
		}
		num ^= LinbaoType_.GetHashCode();
		if (SlotDescStrKey.Length != 0)
		{
			num ^= SlotDescStrKey.GetHashCode();
		}
		if (PreCondInfoStrKey.Length != 0)
		{
			num ^= PreCondInfoStrKey.GetHashCode();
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
		if (SlotType != FaBaoSoulType.FaBaoSoulType_Unknow)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)SlotType);
		}
		PreCondInfoList_.WriteTo(p1, _repeated_PreCondInfoList_codec);
		if (UnlockSkillPoint != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(UnlockSkillPoint);
		}
		UnlockNeedItems_.WriteTo(p1, _repeated_UnlockNeedItems_codec);
		PointPropertiesList_.WriteTo(p1, _repeated_PointPropertiesList_codec);
		if (PointAssistId != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(PointAssistId);
		}
		LinbaoType_.WriteTo(p1, _repeated_LinbaoType_codec);
		if (SlotDescStrKey.Length != 0)
		{
			p1.WriteRawTag(82);
			p1.WriteString(SlotDescStrKey);
		}
		if (PreCondInfoStrKey.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(PreCondInfoStrKey);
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
		if (SlotType != FaBaoSoulType.FaBaoSoulType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)SlotType);
		}
		num += PreCondInfoList_.CalculateSize(_repeated_PreCondInfoList_codec);
		if (UnlockSkillPoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockSkillPoint);
		}
		num += UnlockNeedItems_.CalculateSize(_repeated_UnlockNeedItems_codec);
		num += PointPropertiesList_.CalculateSize(_repeated_PointPropertiesList_codec);
		if (PointAssistId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PointAssistId);
		}
		num += LinbaoType_.CalculateSize(_repeated_LinbaoType_codec);
		if (SlotDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SlotDescStrKey);
		}
		if (PreCondInfoStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PreCondInfoStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFaBaoSoulSlotExtInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.SlotType != FaBaoSoulType.FaBaoSoulType_Unknow)
		{
			SlotType = p1.SlotType;
		}
		if (PreCondInfoList_ == CommonFields.DefaultFaBaoCondInfos)
		{
			PreCondInfoList_ = CommonFields.TempFaBaoCondInfos;
			PreCondInfoList_.Add(p1.PreCondInfoList_);
			if (PreCondInfoList_.Count != 0)
			{
				CommonFields.TempFaBaoCondInfos = new RepeatedField<FaBaoCondInfo>();
			}
			else
			{
				PreCondInfoList_ = CommonFields.DefaultFaBaoCondInfos;
			}
		}
		else
		{
			PreCondInfoList_.Add(p1.PreCondInfoList_);
		}
		if (p1.UnlockSkillPoint != 0)
		{
			UnlockSkillPoint = p1.UnlockSkillPoint;
		}
		if (UnlockNeedItems_ == CommonFields.DefaultItemInfos)
		{
			UnlockNeedItems_ = CommonFields.TempItemInfos;
			UnlockNeedItems_.Add(p1.UnlockNeedItems_);
			if (UnlockNeedItems_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				UnlockNeedItems_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			UnlockNeedItems_.Add(p1.UnlockNeedItems_);
		}
		if (PointPropertiesList_ == CommonFields.DefaultCommonPropertyInfos)
		{
			PointPropertiesList_ = CommonFields.TempCommonPropertyInfos;
			PointPropertiesList_.Add(p1.PointPropertiesList_);
			if (PointPropertiesList_.Count != 0)
			{
				CommonFields.TempCommonPropertyInfos = new RepeatedField<CommonPropertyInfo>();
			}
			else
			{
				PointPropertiesList_ = CommonFields.DefaultCommonPropertyInfos;
			}
		}
		else
		{
			PointPropertiesList_.Add(p1.PointPropertiesList_);
		}
		if (p1.PointAssistId != 0)
		{
			PointAssistId = p1.PointAssistId;
		}
		if (LinbaoType_ == CommonFields.DefaultFaBaoLinbaoTypes)
		{
			LinbaoType_ = CommonFields.TempFaBaoLinbaoTypes;
			LinbaoType_.Add(p1.LinbaoType_);
			if (LinbaoType_.Count != 0)
			{
				CommonFields.TempFaBaoLinbaoTypes = new RepeatedField<FaBaoLinbaoType>();
			}
			else
			{
				LinbaoType_ = CommonFields.DefaultFaBaoLinbaoTypes;
			}
		}
		else
		{
			LinbaoType_.Add(p1.LinbaoType_);
		}
		if (p1.SlotDescStrKey.Length != 0)
		{
			SlotDescStrKey = p1.SlotDescStrKey;
		}
		if (p1.PreCondInfoStrKey.Length != 0)
		{
			PreCondInfoStrKey = p1.PreCondInfoStrKey;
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
				SlotType_ = (FaBaoSoulType)p1.ReadEnum();
				break;
			case 34u:
				if (PreCondInfoList_ == CommonFields.DefaultFaBaoCondInfos)
				{
					PreCondInfoList_ = CommonFields.TempFaBaoCondInfos;
					PreCondInfoList_.AddEntriesFrom(p1, _repeated_PreCondInfoList_codec);
					if (PreCondInfoList_.Count != 0)
					{
						CommonFields.TempFaBaoCondInfos = new RepeatedField<FaBaoCondInfo>();
					}
					else
					{
						PreCondInfoList_ = CommonFields.DefaultFaBaoCondInfos;
					}
				}
				else
				{
					PreCondInfoList_.AddEntriesFrom(p1, _repeated_PreCondInfoList_codec);
				}
				break;
			case 40u:
				UnlockSkillPoint = p1.ReadInt32();
				break;
			case 50u:
				if (UnlockNeedItems_ == CommonFields.DefaultItemInfos)
				{
					UnlockNeedItems_ = CommonFields.TempItemInfos;
					UnlockNeedItems_.AddEntriesFrom(p1, _repeated_UnlockNeedItems_codec);
					if (UnlockNeedItems_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						UnlockNeedItems_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					UnlockNeedItems_.AddEntriesFrom(p1, _repeated_UnlockNeedItems_codec);
				}
				break;
			case 58u:
				if (PointPropertiesList_ == CommonFields.DefaultCommonPropertyInfos)
				{
					PointPropertiesList_ = CommonFields.TempCommonPropertyInfos;
					PointPropertiesList_.AddEntriesFrom(p1, _repeated_PointPropertiesList_codec);
					if (PointPropertiesList_.Count != 0)
					{
						CommonFields.TempCommonPropertyInfos = new RepeatedField<CommonPropertyInfo>();
					}
					else
					{
						PointPropertiesList_ = CommonFields.DefaultCommonPropertyInfos;
					}
				}
				else
				{
					PointPropertiesList_.AddEntriesFrom(p1, _repeated_PointPropertiesList_codec);
				}
				break;
			case 64u:
				PointAssistId = p1.ReadInt32();
				break;
			case 72u:
			case 74u:
				if (LinbaoType_ == CommonFields.DefaultFaBaoLinbaoTypes)
				{
					LinbaoType_ = CommonFields.TempFaBaoLinbaoTypes;
					LinbaoType_.AddEntriesFrom(p1, _repeated_LinbaoType_codec);
					if (LinbaoType_.Count != 0)
					{
						CommonFields.TempFaBaoLinbaoTypes = new RepeatedField<FaBaoLinbaoType>();
					}
					else
					{
						LinbaoType_ = CommonFields.DefaultFaBaoLinbaoTypes;
					}
				}
				else
				{
					LinbaoType_.AddEntriesFrom(p1, _repeated_LinbaoType_codec);
				}
				break;
			case 82u:
				SlotDescStrKey = string.Intern(p1.ReadString());
				break;
			case 90u:
				PreCondInfoStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
