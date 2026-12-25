using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataPassiveSkillInfo : IMessage<ConfigDataPassiveSkillInfo>, IMessage, IEquatable<ConfigDataPassiveSkillInfo>, IDeepCloneable<ConfigDataPassiveSkillInfo>
{
	private static readonly MessageParser<ConfigDataPassiveSkillInfo> _parser = new MessageParser<ConfigDataPassiveSkillInfo>(() => new ConfigDataPassiveSkillInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int VersionTagFieldNumber = 3;

	private int VersionTag_;

	public const int AngerSlotFieldNumber = 4;

	private int AngerSlot_;

	public const int SkillSwapFieldNumber = 5;

	private int SkillSwap_;

	public const int PropertiesListFieldNumber = 6;

	private static readonly FieldCodec<CommonPropertyInfo> _repeated_PropertiesList_codec = FieldCodec.ForMessage(50u, CommonPropertyInfo.Parser);

	private RepeatedField<CommonPropertyInfo> PropertiesList_ = CommonFields.DefaultCommonPropertyInfos;

	public const int BufIdsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_BufIds_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> BufIds_ = CommonFields.DefaultInts;

	public const int SkillPointsCostFieldNumber = 8;

	private int SkillPointsCost_;

	public const int BattlePowerFieldNumber = 9;

	private int BattlePower_;

	public const int IsDisplayOnUIFieldNumber = 10;

	private bool IsDisplayOnUI_;

	public const int IconFieldNumber = 11;

	private string Icon_ = "";

	public const int NameStrKeyFieldNumber = 12;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 13;

	private string DescStrKey_ = "";

	public const int SkillTypeDescStrKeyFieldNumber = 14;

	private string SkillTypeDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataPassiveSkillInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataPassiveSkillInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int AngerSlot
	{
		get
		{
			return AngerSlot_;
		}
		set
		{
			AngerSlot_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SkillSwap
	{
		get
		{
			return SkillSwap_;
		}
		set
		{
			SkillSwap_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<CommonPropertyInfo> PropertiesList => PropertiesList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> BufIds => BufIds_;

	[DebuggerNonUserCode]
	public int SkillPointsCost
	{
		get
		{
			return SkillPointsCost_;
		}
		set
		{
			SkillPointsCost_ = value;
		}
	}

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
	public bool IsDisplayOnUI
	{
		get
		{
			return IsDisplayOnUI_;
		}
		set
		{
			IsDisplayOnUI_ = value;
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
	public string SkillTypeDescStrKey
	{
		get
		{
			return SkillTypeDescStrKey_;
		}
		set
		{
			SkillTypeDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string SkillTypeDesc => ConfigDataUtils._0024Shb(SkillTypeDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataPassiveSkillInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataPassiveSkillInfo(ConfigDataPassiveSkillInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		VersionTag_ = p1.VersionTag_;
		AngerSlot_ = p1.AngerSlot_;
		SkillSwap_ = p1.SkillSwap_;
		PropertiesList_ = p1.PropertiesList_.Clone();
		BufIds_ = p1.BufIds_.Clone();
		SkillPointsCost_ = p1.SkillPointsCost_;
		BattlePower_ = p1.BattlePower_;
		IsDisplayOnUI_ = p1.IsDisplayOnUI_;
		Icon_ = p1.Icon_;
		NameStrKey_ = p1.NameStrKey_;
		DescStrKey_ = p1.DescStrKey_;
		SkillTypeDescStrKey_ = p1.SkillTypeDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPassiveSkillInfo Clone()
	{
		return new ConfigDataPassiveSkillInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataPassiveSkillInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPassiveSkillInfo p1)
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
		if (VersionTag != p1.VersionTag)
		{
			return false;
		}
		if (AngerSlot != p1.AngerSlot)
		{
			return false;
		}
		if (SkillSwap != p1.SkillSwap)
		{
			return false;
		}
		if (!PropertiesList_.Equals(p1.PropertiesList_))
		{
			return false;
		}
		if (!BufIds_.Equals(p1.BufIds_))
		{
			return false;
		}
		if (SkillPointsCost != p1.SkillPointsCost)
		{
			return false;
		}
		if (BattlePower != p1.BattlePower)
		{
			return false;
		}
		if (IsDisplayOnUI != p1.IsDisplayOnUI)
		{
			return false;
		}
		if (Icon != p1.Icon)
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
		if (SkillTypeDescStrKey != p1.SkillTypeDescStrKey)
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
		if (VersionTag != 0)
		{
			num ^= VersionTag.GetHashCode();
		}
		if (AngerSlot != 0)
		{
			num ^= AngerSlot.GetHashCode();
		}
		if (SkillSwap != 0)
		{
			num ^= SkillSwap.GetHashCode();
		}
		num ^= PropertiesList_.GetHashCode();
		num ^= BufIds_.GetHashCode();
		if (SkillPointsCost != 0)
		{
			num ^= SkillPointsCost.GetHashCode();
		}
		if (BattlePower != 0)
		{
			num ^= BattlePower.GetHashCode();
		}
		if (IsDisplayOnUI)
		{
			num ^= IsDisplayOnUI.GetHashCode();
		}
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
		}
		if (SkillTypeDescStrKey.Length != 0)
		{
			num ^= SkillTypeDescStrKey.GetHashCode();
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
		if (VersionTag != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(VersionTag);
		}
		if (AngerSlot != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(AngerSlot);
		}
		if (SkillSwap != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(SkillSwap);
		}
		PropertiesList_.WriteTo(p1, _repeated_PropertiesList_codec);
		BufIds_.WriteTo(p1, _repeated_BufIds_codec);
		if (SkillPointsCost != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(SkillPointsCost);
		}
		if (BattlePower != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(BattlePower);
		}
		if (IsDisplayOnUI)
		{
			p1.WriteRawTag(80);
			p1.WriteBool(IsDisplayOnUI);
		}
		if (Icon.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(Icon);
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
		if (SkillTypeDescStrKey.Length != 0)
		{
			p1.WriteRawTag(114);
			p1.WriteString(SkillTypeDescStrKey);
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
		if (VersionTag != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(VersionTag);
		}
		if (AngerSlot != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AngerSlot);
		}
		if (SkillSwap != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillSwap);
		}
		num += PropertiesList_.CalculateSize(_repeated_PropertiesList_codec);
		num += BufIds_.CalculateSize(_repeated_BufIds_codec);
		if (SkillPointsCost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillPointsCost);
		}
		if (BattlePower != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattlePower);
		}
		if (IsDisplayOnUI)
		{
			num += 2;
		}
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (SkillTypeDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SkillTypeDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataPassiveSkillInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.VersionTag != 0)
		{
			VersionTag = p1.VersionTag;
		}
		if (p1.AngerSlot != 0)
		{
			AngerSlot = p1.AngerSlot;
		}
		if (p1.SkillSwap != 0)
		{
			SkillSwap = p1.SkillSwap;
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
		if (BufIds_ == CommonFields.DefaultInts)
		{
			BufIds_ = CommonFields.TempInts;
			BufIds_.Add(p1.BufIds_);
			if (BufIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BufIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BufIds_.Add(p1.BufIds_);
		}
		if (p1.SkillPointsCost != 0)
		{
			SkillPointsCost = p1.SkillPointsCost;
		}
		if (p1.BattlePower != 0)
		{
			BattlePower = p1.BattlePower;
		}
		if (p1.IsDisplayOnUI)
		{
			IsDisplayOnUI = p1.IsDisplayOnUI;
		}
		if (p1.Icon.Length != 0)
		{
			Icon = p1.Icon;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.DescStrKey.Length != 0)
		{
			DescStrKey = p1.DescStrKey;
		}
		if (p1.SkillTypeDescStrKey.Length != 0)
		{
			SkillTypeDescStrKey = p1.SkillTypeDescStrKey;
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
				VersionTag = p1.ReadInt32();
				break;
			case 32u:
				AngerSlot = p1.ReadInt32();
				break;
			case 40u:
				SkillSwap = p1.ReadInt32();
				break;
			case 50u:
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
			case 56u:
			case 58u:
				if (BufIds_ == CommonFields.DefaultInts)
				{
					BufIds_ = CommonFields.TempInts;
					BufIds_.AddEntriesFrom(p1, _repeated_BufIds_codec);
					if (BufIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BufIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BufIds_.AddEntriesFrom(p1, _repeated_BufIds_codec);
				}
				break;
			case 64u:
				SkillPointsCost = p1.ReadInt32();
				break;
			case 72u:
				BattlePower = p1.ReadInt32();
				break;
			case 80u:
				IsDisplayOnUI = p1.ReadBool();
				break;
			case 90u:
				Icon = string.Intern(p1.ReadString());
				break;
			case 98u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 106u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			case 114u:
				SkillTypeDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
