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

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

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

	public string Desc => ConfigDataUtils._0024kGb(DescStrKey);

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

	public string SkillTypeDesc => ConfigDataUtils._0024kGb(SkillTypeDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataPassiveSkillInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataPassiveSkillInfo(ConfigDataPassiveSkillInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		VersionTag_ = _1.VersionTag_;
		AngerSlot_ = _1.AngerSlot_;
		SkillSwap_ = _1.SkillSwap_;
		PropertiesList_ = _1.PropertiesList_.Clone();
		BufIds_ = _1.BufIds_.Clone();
		SkillPointsCost_ = _1.SkillPointsCost_;
		BattlePower_ = _1.BattlePower_;
		IsDisplayOnUI_ = _1.IsDisplayOnUI_;
		Icon_ = _1.Icon_;
		NameStrKey_ = _1.NameStrKey_;
		DescStrKey_ = _1.DescStrKey_;
		SkillTypeDescStrKey_ = _1.SkillTypeDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPassiveSkillInfo Clone()
	{
		return new ConfigDataPassiveSkillInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataPassiveSkillInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPassiveSkillInfo _1)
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
		if (AngerSlot != _1.AngerSlot)
		{
			return false;
		}
		if (SkillSwap != _1.SkillSwap)
		{
			return false;
		}
		if (!PropertiesList_.Equals(_1.PropertiesList_))
		{
			return false;
		}
		if (!BufIds_.Equals(_1.BufIds_))
		{
			return false;
		}
		if (SkillPointsCost != _1.SkillPointsCost)
		{
			return false;
		}
		if (BattlePower != _1.BattlePower)
		{
			return false;
		}
		if (IsDisplayOnUI != _1.IsDisplayOnUI)
		{
			return false;
		}
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
		{
			return false;
		}
		if (SkillTypeDescStrKey != _1.SkillTypeDescStrKey)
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
		if (AngerSlot != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(AngerSlot);
		}
		if (SkillSwap != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(SkillSwap);
		}
		PropertiesList_.WriteTo(_1, _repeated_PropertiesList_codec);
		BufIds_.WriteTo(_1, _repeated_BufIds_codec);
		if (SkillPointsCost != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(SkillPointsCost);
		}
		if (BattlePower != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(BattlePower);
		}
		if (IsDisplayOnUI)
		{
			_1.WriteRawTag(80);
			_1.WriteBool(IsDisplayOnUI);
		}
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(Icon);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(98);
			_1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(106);
			_1.WriteString(DescStrKey);
		}
		if (SkillTypeDescStrKey.Length != 0)
		{
			_1.WriteRawTag(114);
			_1.WriteString(SkillTypeDescStrKey);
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
	public void MergeFrom(ConfigDataPassiveSkillInfo _1)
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
		if (_1.AngerSlot != 0)
		{
			AngerSlot = _1.AngerSlot;
		}
		if (_1.SkillSwap != 0)
		{
			SkillSwap = _1.SkillSwap;
		}
		if (PropertiesList_ == CommonFields.DefaultCommonPropertyInfos)
		{
			PropertiesList_ = CommonFields.TempCommonPropertyInfos;
			PropertiesList_.Add(_1.PropertiesList_);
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
			PropertiesList_.Add(_1.PropertiesList_);
		}
		if (BufIds_ == CommonFields.DefaultInts)
		{
			BufIds_ = CommonFields.TempInts;
			BufIds_.Add(_1.BufIds_);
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
			BufIds_.Add(_1.BufIds_);
		}
		if (_1.SkillPointsCost != 0)
		{
			SkillPointsCost = _1.SkillPointsCost;
		}
		if (_1.BattlePower != 0)
		{
			BattlePower = _1.BattlePower;
		}
		if (_1.IsDisplayOnUI)
		{
			IsDisplayOnUI = _1.IsDisplayOnUI;
		}
		if (_1.Icon.Length != 0)
		{
			Icon = _1.Icon;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.DescStrKey.Length != 0)
		{
			DescStrKey = _1.DescStrKey;
		}
		if (_1.SkillTypeDescStrKey.Length != 0)
		{
			SkillTypeDescStrKey = _1.SkillTypeDescStrKey;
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
				AngerSlot = _1.ReadInt32();
				break;
			case 40u:
				SkillSwap = _1.ReadInt32();
				break;
			case 50u:
				if (PropertiesList_ == CommonFields.DefaultCommonPropertyInfos)
				{
					PropertiesList_ = CommonFields.TempCommonPropertyInfos;
					PropertiesList_.AddEntriesFrom(_1, _repeated_PropertiesList_codec);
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
					PropertiesList_.AddEntriesFrom(_1, _repeated_PropertiesList_codec);
				}
				break;
			case 56u:
			case 58u:
				if (BufIds_ == CommonFields.DefaultInts)
				{
					BufIds_ = CommonFields.TempInts;
					BufIds_.AddEntriesFrom(_1, _repeated_BufIds_codec);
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
					BufIds_.AddEntriesFrom(_1, _repeated_BufIds_codec);
				}
				break;
			case 64u:
				SkillPointsCost = _1.ReadInt32();
				break;
			case 72u:
				BattlePower = _1.ReadInt32();
				break;
			case 80u:
				IsDisplayOnUI = _1.ReadBool();
				break;
			case 90u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 98u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 106u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			case 114u:
				SkillTypeDescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
