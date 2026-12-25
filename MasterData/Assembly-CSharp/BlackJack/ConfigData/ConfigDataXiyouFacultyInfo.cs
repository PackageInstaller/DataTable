using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataXiyouFacultyInfo : IMessage<ConfigDataXiyouFacultyInfo>, IMessage, IEquatable<ConfigDataXiyouFacultyInfo>, IDeepCloneable<ConfigDataXiyouFacultyInfo>
{
	private static readonly MessageParser<ConfigDataXiyouFacultyInfo> _parser = new MessageParser<ConfigDataXiyouFacultyInfo>(() => new ConfigDataXiyouFacultyInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int UnlockFacultyTotalLevelFieldNumber = 3;

	private int UnlockFacultyTotalLevel_;

	public const int UnlockCondsFieldNumber = 4;

	private static readonly FieldCodec<ConditionInfo> _repeated_UnlockConds_codec = FieldCodec.ForMessage(34u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> UnlockConds_ = CommonFields.DefaultConditionInfos;

	public const int NeedItemsFieldNumber = 5;

	private static readonly FieldCodec<ItemInfo> _repeated_NeedItems_codec = FieldCodec.ForMessage(42u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> NeedItems_ = CommonFields.DefaultItemInfos;

	public const int FuncTypeFieldNumber = 6;

	private XiyouFacultyType FuncType_;

	public const int P1FieldNumber = 7;

	private int P1_;

	public const int IconFieldNumber = 8;

	private string Icon_ = "";

	public const int IconGrayFieldNumber = 9;

	private string IconGray_ = "";

	public const int GroupIdFieldNumber = 10;

	private int GroupId_;

	public const int UnlockTipStrKeyFieldNumber = 11;

	private string UnlockTipStrKey_ = "";

	public const int NameStrKeyFieldNumber = 12;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 13;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataXiyouFacultyInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataXiyouFacultyInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int UnlockFacultyTotalLevel
	{
		get
		{
			return UnlockFacultyTotalLevel_;
		}
		set
		{
			UnlockFacultyTotalLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> UnlockConds => UnlockConds_;

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> NeedItems => NeedItems_;

	[DebuggerNonUserCode]
	public XiyouFacultyType FuncType
	{
		get
		{
			return FuncType_;
		}
		set
		{
			FuncType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int P1
	{
		get
		{
			return P1_;
		}
		set
		{
			P1_ = value;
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
	public string IconGray
	{
		get
		{
			return IconGray_;
		}
		set
		{
			IconGray_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int GroupId
	{
		get
		{
			return GroupId_;
		}
		set
		{
			GroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string UnlockTipStrKey
	{
		get
		{
			return UnlockTipStrKey_;
		}
		set
		{
			UnlockTipStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string UnlockTip => ConfigDataUtils._0024Shb(UnlockTipStrKey);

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

	public string Desc => ConfigDataUtils._0024Shb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataXiyouFacultyInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouFacultyInfo(ConfigDataXiyouFacultyInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		UnlockFacultyTotalLevel_ = p1.UnlockFacultyTotalLevel_;
		UnlockConds_ = p1.UnlockConds_.Clone();
		NeedItems_ = p1.NeedItems_.Clone();
		FuncType_ = p1.FuncType_;
		P1_ = p1.P1_;
		Icon_ = p1.Icon_;
		IconGray_ = p1.IconGray_;
		GroupId_ = p1.GroupId_;
		UnlockTipStrKey_ = p1.UnlockTipStrKey_;
		NameStrKey_ = p1.NameStrKey_;
		DescStrKey_ = p1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouFacultyInfo Clone()
	{
		return new ConfigDataXiyouFacultyInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataXiyouFacultyInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataXiyouFacultyInfo p1)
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
		if (UnlockFacultyTotalLevel != p1.UnlockFacultyTotalLevel)
		{
			return false;
		}
		if (!UnlockConds_.Equals(p1.UnlockConds_))
		{
			return false;
		}
		if (!NeedItems_.Equals(p1.NeedItems_))
		{
			return false;
		}
		if (FuncType != p1.FuncType)
		{
			return false;
		}
		if (P1 != p1.P1)
		{
			return false;
		}
		if (Icon != p1.Icon)
		{
			return false;
		}
		if (IconGray != p1.IconGray)
		{
			return false;
		}
		if (GroupId != p1.GroupId)
		{
			return false;
		}
		if (UnlockTipStrKey != p1.UnlockTipStrKey)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (DescStrKey != p1.DescStrKey)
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
		if (UnlockFacultyTotalLevel != 0)
		{
			num ^= UnlockFacultyTotalLevel.GetHashCode();
		}
		num ^= UnlockConds_.GetHashCode();
		num ^= NeedItems_.GetHashCode();
		if (FuncType != XiyouFacultyType.XiyouFacultyType_None)
		{
			num ^= FuncType.GetHashCode();
		}
		if (P1 != 0)
		{
			num ^= P1.GetHashCode();
		}
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (IconGray.Length != 0)
		{
			num ^= IconGray.GetHashCode();
		}
		if (GroupId != 0)
		{
			num ^= GroupId.GetHashCode();
		}
		if (UnlockTipStrKey.Length != 0)
		{
			num ^= UnlockTipStrKey.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (UnlockFacultyTotalLevel != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(UnlockFacultyTotalLevel);
		}
		UnlockConds_.WriteTo(p1, _repeated_UnlockConds_codec);
		NeedItems_.WriteTo(p1, _repeated_NeedItems_codec);
		if (FuncType != XiyouFacultyType.XiyouFacultyType_None)
		{
			p1.WriteRawTag(48);
			p1.WriteEnum((int)FuncType);
		}
		if (P1 != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(P1);
		}
		if (Icon.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(Icon);
		}
		if (IconGray.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(IconGray);
		}
		if (GroupId != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(GroupId);
		}
		if (UnlockTipStrKey.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(UnlockTipStrKey);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(98);
			p1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(106);
			p1.WriteString(DescStrKey);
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
		if (UnlockFacultyTotalLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockFacultyTotalLevel);
		}
		num += UnlockConds_.CalculateSize(_repeated_UnlockConds_codec);
		num += NeedItems_.CalculateSize(_repeated_NeedItems_codec);
		if (FuncType != XiyouFacultyType.XiyouFacultyType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)FuncType);
		}
		if (P1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P1);
		}
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (IconGray.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IconGray);
		}
		if (GroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupId);
		}
		if (UnlockTipStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UnlockTipStrKey);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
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
	public void MergeFrom(ConfigDataXiyouFacultyInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.UnlockFacultyTotalLevel != 0)
		{
			UnlockFacultyTotalLevel = p1.UnlockFacultyTotalLevel;
		}
		if (UnlockConds_ == CommonFields.DefaultConditionInfos)
		{
			UnlockConds_ = CommonFields.TempConditionInfos;
			UnlockConds_.Add(p1.UnlockConds_);
			if (UnlockConds_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				UnlockConds_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			UnlockConds_.Add(p1.UnlockConds_);
		}
		if (NeedItems_ == CommonFields.DefaultItemInfos)
		{
			NeedItems_ = CommonFields.TempItemInfos;
			NeedItems_.Add(p1.NeedItems_);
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
			NeedItems_.Add(p1.NeedItems_);
		}
		if (p1.FuncType != XiyouFacultyType.XiyouFacultyType_None)
		{
			FuncType = p1.FuncType;
		}
		if (p1.P1 != 0)
		{
			P1 = p1.P1;
		}
		if (p1.Icon.Length != 0)
		{
			Icon = p1.Icon;
		}
		if (p1.IconGray.Length != 0)
		{
			IconGray = p1.IconGray;
		}
		if (p1.GroupId != 0)
		{
			GroupId = p1.GroupId;
		}
		if (p1.UnlockTipStrKey.Length != 0)
		{
			UnlockTipStrKey = p1.UnlockTipStrKey;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.DescStrKey.Length != 0)
		{
			DescStrKey = p1.DescStrKey;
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
				UnlockFacultyTotalLevel = p1.ReadInt32();
				break;
			case 34u:
				if (UnlockConds_ == CommonFields.DefaultConditionInfos)
				{
					UnlockConds_ = CommonFields.TempConditionInfos;
					UnlockConds_.AddEntriesFrom(p1, _repeated_UnlockConds_codec);
					if (UnlockConds_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						UnlockConds_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					UnlockConds_.AddEntriesFrom(p1, _repeated_UnlockConds_codec);
				}
				break;
			case 42u:
				if (NeedItems_ == CommonFields.DefaultItemInfos)
				{
					NeedItems_ = CommonFields.TempItemInfos;
					NeedItems_.AddEntriesFrom(p1, _repeated_NeedItems_codec);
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
					NeedItems_.AddEntriesFrom(p1, _repeated_NeedItems_codec);
				}
				break;
			case 48u:
				FuncType_ = (XiyouFacultyType)p1.ReadEnum();
				break;
			case 56u:
				P1 = p1.ReadInt32();
				break;
			case 66u:
				Icon = string.Intern(p1.ReadString());
				break;
			case 74u:
				IconGray = string.Intern(p1.ReadString());
				break;
			case 80u:
				GroupId = p1.ReadInt32();
				break;
			case 90u:
				UnlockTipStrKey = string.Intern(p1.ReadString());
				break;
			case 98u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 106u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
