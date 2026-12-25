using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataInnerPowerUnitInfo : IMessage<ConfigDataInnerPowerUnitInfo>, IMessage, IEquatable<ConfigDataInnerPowerUnitInfo>, IDeepCloneable<ConfigDataInnerPowerUnitInfo>
{
	private static readonly MessageParser<ConfigDataInnerPowerUnitInfo> _parser = new MessageParser<ConfigDataInnerPowerUnitInfo>(() => new ConfigDataInnerPowerUnitInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NeedCharLevelFieldNumber = 3;

	private int NeedCharLevel_;

	public const int DependencyUnitIdFieldNumber = 4;

	private int DependencyUnitId_;

	public const int CostPointCountFieldNumber = 5;

	private int CostPointCount_;

	public const int UnitTypeFieldNumber = 6;

	private InnerPowerUnitType UnitType_;

	public const int WeaponLevelFieldNumber = 7;

	private int WeaponLevel_;

	public const int BuffIdFieldNumber = 8;

	private int BuffId_;

	public const int BattleAssistIdFieldNumber = 9;

	private int BattleAssistId_;

	public const int ExtensionPropertiesFieldNumber = 10;

	private static readonly FieldCodec<CommonPropertyInfo> _repeated_ExtensionProperties_codec = FieldCodec.ForMessage(82u, CommonPropertyInfo.Parser);

	private RepeatedField<CommonPropertyInfo> ExtensionProperties_ = CommonFields.DefaultCommonPropertyInfos;

	public const int PropertiesFieldNumber = 11;

	private static readonly FieldCodec<CommonPropertyInfo> _repeated_Properties_codec = FieldCodec.ForMessage(90u, CommonPropertyInfo.Parser);

	private RepeatedField<CommonPropertyInfo> Properties_ = CommonFields.DefaultCommonPropertyInfos;

	public const int EffectFieldNumber = 12;

	private string Effect_ = "";

	public const int IconFieldNumber = 13;

	private string Icon_ = "";

	public const int NameStrKeyFieldNumber = 14;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 15;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataInnerPowerUnitInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataInnerPowerUnitInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int NeedCharLevel
	{
		get
		{
			return NeedCharLevel_;
		}
		set
		{
			NeedCharLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DependencyUnitId
	{
		get
		{
			return DependencyUnitId_;
		}
		set
		{
			DependencyUnitId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CostPointCount
	{
		get
		{
			return CostPointCount_;
		}
		set
		{
			CostPointCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public InnerPowerUnitType UnitType
	{
		get
		{
			return UnitType_;
		}
		set
		{
			UnitType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WeaponLevel
	{
		get
		{
			return WeaponLevel_;
		}
		set
		{
			WeaponLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BuffId
	{
		get
		{
			return BuffId_;
		}
		set
		{
			BuffId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleAssistId
	{
		get
		{
			return BattleAssistId_;
		}
		set
		{
			BattleAssistId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<CommonPropertyInfo> ExtensionProperties => ExtensionProperties_;

	[DebuggerNonUserCode]
	public RepeatedField<CommonPropertyInfo> Properties => Properties_;

	[DebuggerNonUserCode]
	public string Effect
	{
		get
		{
			return Effect_;
		}
		set
		{
			Effect_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public ConfigDataInnerPowerUnitInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataInnerPowerUnitInfo(ConfigDataInnerPowerUnitInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		NeedCharLevel_ = p1.NeedCharLevel_;
		DependencyUnitId_ = p1.DependencyUnitId_;
		CostPointCount_ = p1.CostPointCount_;
		UnitType_ = p1.UnitType_;
		WeaponLevel_ = p1.WeaponLevel_;
		BuffId_ = p1.BuffId_;
		BattleAssistId_ = p1.BattleAssistId_;
		ExtensionProperties_ = p1.ExtensionProperties_.Clone();
		Properties_ = p1.Properties_.Clone();
		Effect_ = p1.Effect_;
		Icon_ = p1.Icon_;
		NameStrKey_ = p1.NameStrKey_;
		DescStrKey_ = p1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataInnerPowerUnitInfo Clone()
	{
		return new ConfigDataInnerPowerUnitInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataInnerPowerUnitInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataInnerPowerUnitInfo p1)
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
		if (NeedCharLevel != p1.NeedCharLevel)
		{
			return false;
		}
		if (DependencyUnitId != p1.DependencyUnitId)
		{
			return false;
		}
		if (CostPointCount != p1.CostPointCount)
		{
			return false;
		}
		if (UnitType != p1.UnitType)
		{
			return false;
		}
		if (WeaponLevel != p1.WeaponLevel)
		{
			return false;
		}
		if (BuffId != p1.BuffId)
		{
			return false;
		}
		if (BattleAssistId != p1.BattleAssistId)
		{
			return false;
		}
		if (!ExtensionProperties_.Equals(p1.ExtensionProperties_))
		{
			return false;
		}
		if (!Properties_.Equals(p1.Properties_))
		{
			return false;
		}
		if (Effect != p1.Effect)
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
		if (NeedCharLevel != 0)
		{
			num ^= NeedCharLevel.GetHashCode();
		}
		if (DependencyUnitId != 0)
		{
			num ^= DependencyUnitId.GetHashCode();
		}
		if (CostPointCount != 0)
		{
			num ^= CostPointCount.GetHashCode();
		}
		if (UnitType != InnerPowerUnitType.InnerPowerUnitType_None)
		{
			num ^= UnitType.GetHashCode();
		}
		if (WeaponLevel != 0)
		{
			num ^= WeaponLevel.GetHashCode();
		}
		if (BuffId != 0)
		{
			num ^= BuffId.GetHashCode();
		}
		if (BattleAssistId != 0)
		{
			num ^= BattleAssistId.GetHashCode();
		}
		num ^= ExtensionProperties_.GetHashCode();
		num ^= Properties_.GetHashCode();
		if (Effect.Length != 0)
		{
			num ^= Effect.GetHashCode();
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
		if (NeedCharLevel != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(NeedCharLevel);
		}
		if (DependencyUnitId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(DependencyUnitId);
		}
		if (CostPointCount != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(CostPointCount);
		}
		if (UnitType != InnerPowerUnitType.InnerPowerUnitType_None)
		{
			p1.WriteRawTag(48);
			p1.WriteEnum((int)UnitType);
		}
		if (WeaponLevel != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(WeaponLevel);
		}
		if (BuffId != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(BuffId);
		}
		if (BattleAssistId != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(BattleAssistId);
		}
		ExtensionProperties_.WriteTo(p1, _repeated_ExtensionProperties_codec);
		Properties_.WriteTo(p1, _repeated_Properties_codec);
		if (Effect.Length != 0)
		{
			p1.WriteRawTag(98);
			p1.WriteString(Effect);
		}
		if (Icon.Length != 0)
		{
			p1.WriteRawTag(106);
			p1.WriteString(Icon);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(114);
			p1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(122);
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
		if (NeedCharLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NeedCharLevel);
		}
		if (DependencyUnitId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DependencyUnitId);
		}
		if (CostPointCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CostPointCount);
		}
		if (UnitType != InnerPowerUnitType.InnerPowerUnitType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)UnitType);
		}
		if (WeaponLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponLevel);
		}
		if (BuffId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BuffId);
		}
		if (BattleAssistId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleAssistId);
		}
		num += ExtensionProperties_.CalculateSize(_repeated_ExtensionProperties_codec);
		num += Properties_.CalculateSize(_repeated_Properties_codec);
		if (Effect.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Effect);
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataInnerPowerUnitInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.NeedCharLevel != 0)
		{
			NeedCharLevel = p1.NeedCharLevel;
		}
		if (p1.DependencyUnitId != 0)
		{
			DependencyUnitId = p1.DependencyUnitId;
		}
		if (p1.CostPointCount != 0)
		{
			CostPointCount = p1.CostPointCount;
		}
		if (p1.UnitType != InnerPowerUnitType.InnerPowerUnitType_None)
		{
			UnitType = p1.UnitType;
		}
		if (p1.WeaponLevel != 0)
		{
			WeaponLevel = p1.WeaponLevel;
		}
		if (p1.BuffId != 0)
		{
			BuffId = p1.BuffId;
		}
		if (p1.BattleAssistId != 0)
		{
			BattleAssistId = p1.BattleAssistId;
		}
		if (ExtensionProperties_ == CommonFields.DefaultCommonPropertyInfos)
		{
			ExtensionProperties_ = CommonFields.TempCommonPropertyInfos;
			ExtensionProperties_.Add(p1.ExtensionProperties_);
			if (ExtensionProperties_.Count != 0)
			{
				CommonFields.TempCommonPropertyInfos = new RepeatedField<CommonPropertyInfo>();
			}
			else
			{
				ExtensionProperties_ = CommonFields.DefaultCommonPropertyInfos;
			}
		}
		else
		{
			ExtensionProperties_.Add(p1.ExtensionProperties_);
		}
		if (Properties_ == CommonFields.DefaultCommonPropertyInfos)
		{
			Properties_ = CommonFields.TempCommonPropertyInfos;
			Properties_.Add(p1.Properties_);
			if (Properties_.Count != 0)
			{
				CommonFields.TempCommonPropertyInfos = new RepeatedField<CommonPropertyInfo>();
			}
			else
			{
				Properties_ = CommonFields.DefaultCommonPropertyInfos;
			}
		}
		else
		{
			Properties_.Add(p1.Properties_);
		}
		if (p1.Effect.Length != 0)
		{
			Effect = p1.Effect;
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
				NeedCharLevel = p1.ReadInt32();
				break;
			case 32u:
				DependencyUnitId = p1.ReadInt32();
				break;
			case 40u:
				CostPointCount = p1.ReadInt32();
				break;
			case 48u:
				UnitType_ = (InnerPowerUnitType)p1.ReadEnum();
				break;
			case 56u:
				WeaponLevel = p1.ReadInt32();
				break;
			case 64u:
				BuffId = p1.ReadInt32();
				break;
			case 72u:
				BattleAssistId = p1.ReadInt32();
				break;
			case 82u:
				if (ExtensionProperties_ == CommonFields.DefaultCommonPropertyInfos)
				{
					ExtensionProperties_ = CommonFields.TempCommonPropertyInfos;
					ExtensionProperties_.AddEntriesFrom(p1, _repeated_ExtensionProperties_codec);
					if (ExtensionProperties_.Count != 0)
					{
						CommonFields.TempCommonPropertyInfos = new RepeatedField<CommonPropertyInfo>();
					}
					else
					{
						ExtensionProperties_ = CommonFields.DefaultCommonPropertyInfos;
					}
				}
				else
				{
					ExtensionProperties_.AddEntriesFrom(p1, _repeated_ExtensionProperties_codec);
				}
				break;
			case 90u:
				if (Properties_ == CommonFields.DefaultCommonPropertyInfos)
				{
					Properties_ = CommonFields.TempCommonPropertyInfos;
					Properties_.AddEntriesFrom(p1, _repeated_Properties_codec);
					if (Properties_.Count != 0)
					{
						CommonFields.TempCommonPropertyInfos = new RepeatedField<CommonPropertyInfo>();
					}
					else
					{
						Properties_ = CommonFields.DefaultCommonPropertyInfos;
					}
				}
				else
				{
					Properties_.AddEntriesFrom(p1, _repeated_Properties_codec);
				}
				break;
			case 98u:
				Effect = string.Intern(p1.ReadString());
				break;
			case 106u:
				Icon = string.Intern(p1.ReadString());
				break;
			case 114u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 122u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
