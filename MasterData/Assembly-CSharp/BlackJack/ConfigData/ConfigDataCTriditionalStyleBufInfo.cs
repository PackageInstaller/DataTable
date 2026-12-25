using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCTriditionalStyleBufInfo : IMessage<ConfigDataCTriditionalStyleBufInfo>, IMessage, IEquatable<ConfigDataCTriditionalStyleBufInfo>, IDeepCloneable<ConfigDataCTriditionalStyleBufInfo>
{
	public int BufGroupId;

	private static readonly MessageParser<ConfigDataCTriditionalStyleBufInfo> _parser = new MessageParser<ConfigDataCTriditionalStyleBufInfo>(() => new ConfigDataCTriditionalStyleBufInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int AssistIdFieldNumber = 3;

	private int AssistId_;

	public const int TriggerIdFieldNumber = 4;

	private int TriggerId_;

	public const int LevelFieldNumber = 5;

	private int Level_;

	public const int TypeFieldNumber = 6;

	private CTriditionalStyleBufType Type_;

	public const int PreBufListFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_PreBufList_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> PreBufList_ = CommonFields.DefaultInts;

	public const int TagTypeFieldNumber = 8;

	private CTriditionalStyleBufTagType TagType_;

	public const int ItemIdFieldNumber = 9;

	private int ItemId_;

	public const int ShowPropertiesListFieldNumber = 10;

	private static readonly FieldCodec<CommonPropertyInfo> _repeated_ShowPropertiesList_codec = FieldCodec.ForMessage(82u, CommonPropertyInfo.Parser);

	private RepeatedField<CommonPropertyInfo> ShowPropertiesList_ = CommonFields.DefaultCommonPropertyInfos;

	public const int SpecialCharBufListFieldNumber = 11;

	private static readonly FieldCodec<SpecialCharBufInfo> _repeated_SpecialCharBufList_codec = FieldCodec.ForMessage(90u, SpecialCharBufInfo.Parser);

	private RepeatedField<SpecialCharBufInfo> SpecialCharBufList_ = CommonFields.DefaultSpecialCharBufInfos;

	public const int PropName1StrKeyFieldNumber = 12;

	private string PropName1StrKey_ = "";

	public const int PropAddDesc1StrKeyFieldNumber = 13;

	private string PropAddDesc1StrKey_ = "";

	public const int PropName2StrKeyFieldNumber = 14;

	private string PropName2StrKey_ = "";

	public const int PropAddDesc2StrKeyFieldNumber = 15;

	private string PropAddDesc2StrKey_ = "";

	public const int BuffDescStrKeyFieldNumber = 16;

	private string BuffDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCTriditionalStyleBufInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCTriditionalStyleBufInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int AssistId
	{
		get
		{
			return AssistId_;
		}
		set
		{
			AssistId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TriggerId
	{
		get
		{
			return TriggerId_;
		}
		set
		{
			TriggerId_ = value;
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
	public CTriditionalStyleBufType Type
	{
		get
		{
			return Type_;
		}
		set
		{
			Type_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> PreBufList => PreBufList_;

	[DebuggerNonUserCode]
	public CTriditionalStyleBufTagType TagType
	{
		get
		{
			return TagType_;
		}
		set
		{
			TagType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ItemId
	{
		get
		{
			return ItemId_;
		}
		set
		{
			ItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<CommonPropertyInfo> ShowPropertiesList => ShowPropertiesList_;

	[DebuggerNonUserCode]
	public RepeatedField<SpecialCharBufInfo> SpecialCharBufList => SpecialCharBufList_;

	[DebuggerNonUserCode]
	public string PropName1StrKey
	{
		get
		{
			return PropName1StrKey_;
		}
		set
		{
			PropName1StrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string PropName1 => ConfigDataUtils._0024Shb(PropName1StrKey);

	[DebuggerNonUserCode]
	public string PropAddDesc1StrKey
	{
		get
		{
			return PropAddDesc1StrKey_;
		}
		set
		{
			PropAddDesc1StrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string PropAddDesc1 => ConfigDataUtils._0024Shb(PropAddDesc1StrKey);

	[DebuggerNonUserCode]
	public string PropName2StrKey
	{
		get
		{
			return PropName2StrKey_;
		}
		set
		{
			PropName2StrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string PropName2 => ConfigDataUtils._0024Shb(PropName2StrKey);

	[DebuggerNonUserCode]
	public string PropAddDesc2StrKey
	{
		get
		{
			return PropAddDesc2StrKey_;
		}
		set
		{
			PropAddDesc2StrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string PropAddDesc2 => ConfigDataUtils._0024Shb(PropAddDesc2StrKey);

	[DebuggerNonUserCode]
	public string BuffDescStrKey
	{
		get
		{
			return BuffDescStrKey_;
		}
		set
		{
			BuffDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string BuffDesc => ConfigDataUtils._0024Shb(BuffDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataCTriditionalStyleBufInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCTriditionalStyleBufInfo(ConfigDataCTriditionalStyleBufInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		AssistId_ = p1.AssistId_;
		TriggerId_ = p1.TriggerId_;
		Level_ = p1.Level_;
		Type_ = p1.Type_;
		PreBufList_ = p1.PreBufList_.Clone();
		TagType_ = p1.TagType_;
		ItemId_ = p1.ItemId_;
		ShowPropertiesList_ = p1.ShowPropertiesList_.Clone();
		SpecialCharBufList_ = p1.SpecialCharBufList_.Clone();
		PropName1StrKey_ = p1.PropName1StrKey_;
		PropAddDesc1StrKey_ = p1.PropAddDesc1StrKey_;
		PropName2StrKey_ = p1.PropName2StrKey_;
		PropAddDesc2StrKey_ = p1.PropAddDesc2StrKey_;
		BuffDescStrKey_ = p1.BuffDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCTriditionalStyleBufInfo Clone()
	{
		return new ConfigDataCTriditionalStyleBufInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCTriditionalStyleBufInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCTriditionalStyleBufInfo p1)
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
		if (AssistId != p1.AssistId)
		{
			return false;
		}
		if (TriggerId != p1.TriggerId)
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (Type != p1.Type)
		{
			return false;
		}
		if (!PreBufList_.Equals(p1.PreBufList_))
		{
			return false;
		}
		if (TagType != p1.TagType)
		{
			return false;
		}
		if (ItemId != p1.ItemId)
		{
			return false;
		}
		if (!ShowPropertiesList_.Equals(p1.ShowPropertiesList_))
		{
			return false;
		}
		if (!SpecialCharBufList_.Equals(p1.SpecialCharBufList_))
		{
			return false;
		}
		if (PropName1StrKey != p1.PropName1StrKey)
		{
			return false;
		}
		if (PropAddDesc1StrKey != p1.PropAddDesc1StrKey)
		{
			return false;
		}
		if (PropName2StrKey != p1.PropName2StrKey)
		{
			return false;
		}
		if (PropAddDesc2StrKey != p1.PropAddDesc2StrKey)
		{
			return false;
		}
		if (BuffDescStrKey != p1.BuffDescStrKey)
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
		if (AssistId != 0)
		{
			num ^= AssistId.GetHashCode();
		}
		if (TriggerId != 0)
		{
			num ^= TriggerId.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (Type != CTriditionalStyleBufType.CTriditionalStyleBufType_Weapon)
		{
			num ^= Type.GetHashCode();
		}
		num ^= PreBufList_.GetHashCode();
		if (TagType != CTriditionalStyleBufTagType.CTriditionalStyleBufTagType_Weapon)
		{
			num ^= TagType.GetHashCode();
		}
		if (ItemId != 0)
		{
			num ^= ItemId.GetHashCode();
		}
		num ^= ShowPropertiesList_.GetHashCode();
		num ^= SpecialCharBufList_.GetHashCode();
		if (PropName1StrKey.Length != 0)
		{
			num ^= PropName1StrKey.GetHashCode();
		}
		if (PropAddDesc1StrKey.Length != 0)
		{
			num ^= PropAddDesc1StrKey.GetHashCode();
		}
		if (PropName2StrKey.Length != 0)
		{
			num ^= PropName2StrKey.GetHashCode();
		}
		if (PropAddDesc2StrKey.Length != 0)
		{
			num ^= PropAddDesc2StrKey.GetHashCode();
		}
		if (BuffDescStrKey.Length != 0)
		{
			num ^= BuffDescStrKey.GetHashCode();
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
		if (AssistId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(AssistId);
		}
		if (TriggerId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(TriggerId);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Level);
		}
		if (Type != CTriditionalStyleBufType.CTriditionalStyleBufType_Weapon)
		{
			p1.WriteRawTag(48);
			p1.WriteEnum((int)Type);
		}
		PreBufList_.WriteTo(p1, _repeated_PreBufList_codec);
		if (TagType != CTriditionalStyleBufTagType.CTriditionalStyleBufTagType_Weapon)
		{
			p1.WriteRawTag(64);
			p1.WriteEnum((int)TagType);
		}
		if (ItemId != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(ItemId);
		}
		ShowPropertiesList_.WriteTo(p1, _repeated_ShowPropertiesList_codec);
		SpecialCharBufList_.WriteTo(p1, _repeated_SpecialCharBufList_codec);
		if (PropName1StrKey.Length != 0)
		{
			p1.WriteRawTag(98);
			p1.WriteString(PropName1StrKey);
		}
		if (PropAddDesc1StrKey.Length != 0)
		{
			p1.WriteRawTag(106);
			p1.WriteString(PropAddDesc1StrKey);
		}
		if (PropName2StrKey.Length != 0)
		{
			p1.WriteRawTag(114);
			p1.WriteString(PropName2StrKey);
		}
		if (PropAddDesc2StrKey.Length != 0)
		{
			p1.WriteRawTag(122);
			p1.WriteString(PropAddDesc2StrKey);
		}
		if (BuffDescStrKey.Length != 0)
		{
			p1.WriteRawTag(130, 1);
			p1.WriteString(BuffDescStrKey);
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
		if (AssistId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AssistId);
		}
		if (TriggerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TriggerId);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (Type != CTriditionalStyleBufType.CTriditionalStyleBufType_Weapon)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		num += PreBufList_.CalculateSize(_repeated_PreBufList_codec);
		if (TagType != CTriditionalStyleBufTagType.CTriditionalStyleBufTagType_Weapon)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)TagType);
		}
		if (ItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemId);
		}
		num += ShowPropertiesList_.CalculateSize(_repeated_ShowPropertiesList_codec);
		num += SpecialCharBufList_.CalculateSize(_repeated_SpecialCharBufList_codec);
		if (PropName1StrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PropName1StrKey);
		}
		if (PropAddDesc1StrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PropAddDesc1StrKey);
		}
		if (PropName2StrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PropName2StrKey);
		}
		if (PropAddDesc2StrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PropAddDesc2StrKey);
		}
		if (BuffDescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(BuffDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCTriditionalStyleBufInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.AssistId != 0)
		{
			AssistId = p1.AssistId;
		}
		if (p1.TriggerId != 0)
		{
			TriggerId = p1.TriggerId;
		}
		if (p1.Level != 0)
		{
			Level = p1.Level;
		}
		if (p1.Type != CTriditionalStyleBufType.CTriditionalStyleBufType_Weapon)
		{
			Type = p1.Type;
		}
		if (PreBufList_ == CommonFields.DefaultInts)
		{
			PreBufList_ = CommonFields.TempInts;
			PreBufList_.Add(p1.PreBufList_);
			if (PreBufList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				PreBufList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			PreBufList_.Add(p1.PreBufList_);
		}
		if (p1.TagType != CTriditionalStyleBufTagType.CTriditionalStyleBufTagType_Weapon)
		{
			TagType = p1.TagType;
		}
		if (p1.ItemId != 0)
		{
			ItemId = p1.ItemId;
		}
		if (ShowPropertiesList_ == CommonFields.DefaultCommonPropertyInfos)
		{
			ShowPropertiesList_ = CommonFields.TempCommonPropertyInfos;
			ShowPropertiesList_.Add(p1.ShowPropertiesList_);
			if (ShowPropertiesList_.Count != 0)
			{
				CommonFields.TempCommonPropertyInfos = new RepeatedField<CommonPropertyInfo>();
			}
			else
			{
				ShowPropertiesList_ = CommonFields.DefaultCommonPropertyInfos;
			}
		}
		else
		{
			ShowPropertiesList_.Add(p1.ShowPropertiesList_);
		}
		if (SpecialCharBufList_ == CommonFields.DefaultSpecialCharBufInfos)
		{
			SpecialCharBufList_ = CommonFields.TempSpecialCharBufInfos;
			SpecialCharBufList_.Add(p1.SpecialCharBufList_);
			if (SpecialCharBufList_.Count != 0)
			{
				CommonFields.TempSpecialCharBufInfos = new RepeatedField<SpecialCharBufInfo>();
			}
			else
			{
				SpecialCharBufList_ = CommonFields.DefaultSpecialCharBufInfos;
			}
		}
		else
		{
			SpecialCharBufList_.Add(p1.SpecialCharBufList_);
		}
		if (p1.PropName1StrKey.Length != 0)
		{
			PropName1StrKey = p1.PropName1StrKey;
		}
		if (p1.PropAddDesc1StrKey.Length != 0)
		{
			PropAddDesc1StrKey = p1.PropAddDesc1StrKey;
		}
		if (p1.PropName2StrKey.Length != 0)
		{
			PropName2StrKey = p1.PropName2StrKey;
		}
		if (p1.PropAddDesc2StrKey.Length != 0)
		{
			PropAddDesc2StrKey = p1.PropAddDesc2StrKey;
		}
		if (p1.BuffDescStrKey.Length != 0)
		{
			BuffDescStrKey = p1.BuffDescStrKey;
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
				AssistId = p1.ReadInt32();
				break;
			case 32u:
				TriggerId = p1.ReadInt32();
				break;
			case 40u:
				Level = p1.ReadInt32();
				break;
			case 48u:
				Type_ = (CTriditionalStyleBufType)p1.ReadEnum();
				break;
			case 56u:
			case 58u:
				if (PreBufList_ == CommonFields.DefaultInts)
				{
					PreBufList_ = CommonFields.TempInts;
					PreBufList_.AddEntriesFrom(p1, _repeated_PreBufList_codec);
					if (PreBufList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						PreBufList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					PreBufList_.AddEntriesFrom(p1, _repeated_PreBufList_codec);
				}
				break;
			case 64u:
				TagType_ = (CTriditionalStyleBufTagType)p1.ReadEnum();
				break;
			case 72u:
				ItemId = p1.ReadInt32();
				break;
			case 82u:
				if (ShowPropertiesList_ == CommonFields.DefaultCommonPropertyInfos)
				{
					ShowPropertiesList_ = CommonFields.TempCommonPropertyInfos;
					ShowPropertiesList_.AddEntriesFrom(p1, _repeated_ShowPropertiesList_codec);
					if (ShowPropertiesList_.Count != 0)
					{
						CommonFields.TempCommonPropertyInfos = new RepeatedField<CommonPropertyInfo>();
					}
					else
					{
						ShowPropertiesList_ = CommonFields.DefaultCommonPropertyInfos;
					}
				}
				else
				{
					ShowPropertiesList_.AddEntriesFrom(p1, _repeated_ShowPropertiesList_codec);
				}
				break;
			case 90u:
				if (SpecialCharBufList_ == CommonFields.DefaultSpecialCharBufInfos)
				{
					SpecialCharBufList_ = CommonFields.TempSpecialCharBufInfos;
					SpecialCharBufList_.AddEntriesFrom(p1, _repeated_SpecialCharBufList_codec);
					if (SpecialCharBufList_.Count != 0)
					{
						CommonFields.TempSpecialCharBufInfos = new RepeatedField<SpecialCharBufInfo>();
					}
					else
					{
						SpecialCharBufList_ = CommonFields.DefaultSpecialCharBufInfos;
					}
				}
				else
				{
					SpecialCharBufList_.AddEntriesFrom(p1, _repeated_SpecialCharBufList_codec);
				}
				break;
			case 98u:
				PropName1StrKey = string.Intern(p1.ReadString());
				break;
			case 106u:
				PropAddDesc1StrKey = string.Intern(p1.ReadString());
				break;
			case 114u:
				PropName2StrKey = string.Intern(p1.ReadString());
				break;
			case 122u:
				PropAddDesc2StrKey = string.Intern(p1.ReadString());
				break;
			case 130u:
				BuffDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
