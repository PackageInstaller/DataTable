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

	private static readonly FieldCodec<FaBaoLinbaoType> _repeated_LinbaoType_codec = FieldCodec.ForEnum(74u, (FaBaoLinbaoType result) => (int)result, (int result) => (FaBaoLinbaoType)result);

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

	public string SlotDesc => ConfigDataUtils._0024MGb(SlotDescStrKey);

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

	public string PreCondInfoTipStr => ConfigDataUtils._0024MGb(PreCondInfoStrKey);

	[DebuggerNonUserCode]
	public ConfigDataFaBaoSoulSlotExtInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoSoulSlotExtInfo(ConfigDataFaBaoSoulSlotExtInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		SlotType_ = _1.SlotType_;
		PreCondInfoList_ = _1.PreCondInfoList_.Clone();
		UnlockSkillPoint_ = _1.UnlockSkillPoint_;
		UnlockNeedItems_ = _1.UnlockNeedItems_.Clone();
		PointPropertiesList_ = _1.PointPropertiesList_.Clone();
		PointAssistId_ = _1.PointAssistId_;
		LinbaoType_ = _1.LinbaoType_.Clone();
		SlotDescStrKey_ = _1.SlotDescStrKey_;
		PreCondInfoStrKey_ = _1.PreCondInfoStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoSoulSlotExtInfo Clone()
	{
		return new ConfigDataFaBaoSoulSlotExtInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataFaBaoSoulSlotExtInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFaBaoSoulSlotExtInfo _1)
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
		if (SlotType != _1.SlotType)
		{
			return false;
		}
		if (!PreCondInfoList_.Equals(_1.PreCondInfoList_))
		{
			return false;
		}
		if (UnlockSkillPoint != _1.UnlockSkillPoint)
		{
			return false;
		}
		if (!UnlockNeedItems_.Equals(_1.UnlockNeedItems_))
		{
			return false;
		}
		if (!PointPropertiesList_.Equals(_1.PointPropertiesList_))
		{
			return false;
		}
		if (PointAssistId != _1.PointAssistId)
		{
			return false;
		}
		if (!LinbaoType_.Equals(_1.LinbaoType_))
		{
			return false;
		}
		if (SlotDescStrKey != _1.SlotDescStrKey)
		{
			return false;
		}
		if (PreCondInfoStrKey != _1.PreCondInfoStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (SlotType != FaBaoSoulType.FaBaoSoulType_Unknow)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)SlotType);
		}
		PreCondInfoList_.WriteTo(_1, _repeated_PreCondInfoList_codec);
		if (UnlockSkillPoint != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(UnlockSkillPoint);
		}
		UnlockNeedItems_.WriteTo(_1, _repeated_UnlockNeedItems_codec);
		PointPropertiesList_.WriteTo(_1, _repeated_PointPropertiesList_codec);
		if (PointAssistId != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(PointAssistId);
		}
		LinbaoType_.WriteTo(_1, _repeated_LinbaoType_codec);
		if (SlotDescStrKey.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(SlotDescStrKey);
		}
		if (PreCondInfoStrKey.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(PreCondInfoStrKey);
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
	public void MergeFrom(ConfigDataFaBaoSoulSlotExtInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.SlotType != FaBaoSoulType.FaBaoSoulType_Unknow)
		{
			SlotType = _1.SlotType;
		}
		if (PreCondInfoList_ == CommonFields.DefaultFaBaoCondInfos)
		{
			PreCondInfoList_ = CommonFields.TempFaBaoCondInfos;
			PreCondInfoList_.Add(_1.PreCondInfoList_);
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
			PreCondInfoList_.Add(_1.PreCondInfoList_);
		}
		if (_1.UnlockSkillPoint != 0)
		{
			UnlockSkillPoint = _1.UnlockSkillPoint;
		}
		if (UnlockNeedItems_ == CommonFields.DefaultItemInfos)
		{
			UnlockNeedItems_ = CommonFields.TempItemInfos;
			UnlockNeedItems_.Add(_1.UnlockNeedItems_);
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
			UnlockNeedItems_.Add(_1.UnlockNeedItems_);
		}
		if (PointPropertiesList_ == CommonFields.DefaultCommonPropertyInfos)
		{
			PointPropertiesList_ = CommonFields.TempCommonPropertyInfos;
			PointPropertiesList_.Add(_1.PointPropertiesList_);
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
			PointPropertiesList_.Add(_1.PointPropertiesList_);
		}
		if (_1.PointAssistId != 0)
		{
			PointAssistId = _1.PointAssistId;
		}
		if (LinbaoType_ == CommonFields.DefaultFaBaoLinbaoTypes)
		{
			LinbaoType_ = CommonFields.TempFaBaoLinbaoTypes;
			LinbaoType_.Add(_1.LinbaoType_);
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
			LinbaoType_.Add(_1.LinbaoType_);
		}
		if (_1.SlotDescStrKey.Length != 0)
		{
			SlotDescStrKey = _1.SlotDescStrKey;
		}
		if (_1.PreCondInfoStrKey.Length != 0)
		{
			PreCondInfoStrKey = _1.PreCondInfoStrKey;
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
				SlotType_ = (FaBaoSoulType)_1.ReadEnum();
				break;
			case 34u:
				if (PreCondInfoList_ == CommonFields.DefaultFaBaoCondInfos)
				{
					PreCondInfoList_ = CommonFields.TempFaBaoCondInfos;
					PreCondInfoList_.AddEntriesFrom(_1, _repeated_PreCondInfoList_codec);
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
					PreCondInfoList_.AddEntriesFrom(_1, _repeated_PreCondInfoList_codec);
				}
				break;
			case 40u:
				UnlockSkillPoint = _1.ReadInt32();
				break;
			case 50u:
				if (UnlockNeedItems_ == CommonFields.DefaultItemInfos)
				{
					UnlockNeedItems_ = CommonFields.TempItemInfos;
					UnlockNeedItems_.AddEntriesFrom(_1, _repeated_UnlockNeedItems_codec);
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
					UnlockNeedItems_.AddEntriesFrom(_1, _repeated_UnlockNeedItems_codec);
				}
				break;
			case 58u:
				if (PointPropertiesList_ == CommonFields.DefaultCommonPropertyInfos)
				{
					PointPropertiesList_ = CommonFields.TempCommonPropertyInfos;
					PointPropertiesList_.AddEntriesFrom(_1, _repeated_PointPropertiesList_codec);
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
					PointPropertiesList_.AddEntriesFrom(_1, _repeated_PointPropertiesList_codec);
				}
				break;
			case 64u:
				PointAssistId = _1.ReadInt32();
				break;
			case 72u:
			case 74u:
				if (LinbaoType_ == CommonFields.DefaultFaBaoLinbaoTypes)
				{
					LinbaoType_ = CommonFields.TempFaBaoLinbaoTypes;
					LinbaoType_.AddEntriesFrom(_1, _repeated_LinbaoType_codec);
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
					LinbaoType_.AddEntriesFrom(_1, _repeated_LinbaoType_codec);
				}
				break;
			case 82u:
				SlotDescStrKey = string.Intern(_1.ReadString());
				break;
			case 90u:
				PreCondInfoStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
