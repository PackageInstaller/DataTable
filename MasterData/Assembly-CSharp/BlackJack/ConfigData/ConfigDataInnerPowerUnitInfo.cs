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
	public ConfigDataInnerPowerUnitInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataInnerPowerUnitInfo(ConfigDataInnerPowerUnitInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		NeedCharLevel_ = _1.NeedCharLevel_;
		DependencyUnitId_ = _1.DependencyUnitId_;
		CostPointCount_ = _1.CostPointCount_;
		UnitType_ = _1.UnitType_;
		WeaponLevel_ = _1.WeaponLevel_;
		BuffId_ = _1.BuffId_;
		BattleAssistId_ = _1.BattleAssistId_;
		ExtensionProperties_ = _1.ExtensionProperties_.Clone();
		Properties_ = _1.Properties_.Clone();
		Effect_ = _1.Effect_;
		Icon_ = _1.Icon_;
		NameStrKey_ = _1.NameStrKey_;
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataInnerPowerUnitInfo Clone()
	{
		return new ConfigDataInnerPowerUnitInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataInnerPowerUnitInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataInnerPowerUnitInfo _1)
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
		if (NeedCharLevel != _1.NeedCharLevel)
		{
			return false;
		}
		if (DependencyUnitId != _1.DependencyUnitId)
		{
			return false;
		}
		if (CostPointCount != _1.CostPointCount)
		{
			return false;
		}
		if (UnitType != _1.UnitType)
		{
			return false;
		}
		if (WeaponLevel != _1.WeaponLevel)
		{
			return false;
		}
		if (BuffId != _1.BuffId)
		{
			return false;
		}
		if (BattleAssistId != _1.BattleAssistId)
		{
			return false;
		}
		if (!ExtensionProperties_.Equals(_1.ExtensionProperties_))
		{
			return false;
		}
		if (!Properties_.Equals(_1.Properties_))
		{
			return false;
		}
		if (Effect != _1.Effect)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (NeedCharLevel != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(NeedCharLevel);
		}
		if (DependencyUnitId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(DependencyUnitId);
		}
		if (CostPointCount != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(CostPointCount);
		}
		if (UnitType != InnerPowerUnitType.InnerPowerUnitType_None)
		{
			_1.WriteRawTag(48);
			_1.WriteEnum((int)UnitType);
		}
		if (WeaponLevel != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(WeaponLevel);
		}
		if (BuffId != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(BuffId);
		}
		if (BattleAssistId != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(BattleAssistId);
		}
		ExtensionProperties_.WriteTo(_1, _repeated_ExtensionProperties_codec);
		Properties_.WriteTo(_1, _repeated_Properties_codec);
		if (Effect.Length != 0)
		{
			_1.WriteRawTag(98);
			_1.WriteString(Effect);
		}
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(106);
			_1.WriteString(Icon);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(114);
			_1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(122);
			_1.WriteString(DescStrKey);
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
	public void MergeFrom(ConfigDataInnerPowerUnitInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.NeedCharLevel != 0)
		{
			NeedCharLevel = _1.NeedCharLevel;
		}
		if (_1.DependencyUnitId != 0)
		{
			DependencyUnitId = _1.DependencyUnitId;
		}
		if (_1.CostPointCount != 0)
		{
			CostPointCount = _1.CostPointCount;
		}
		if (_1.UnitType != InnerPowerUnitType.InnerPowerUnitType_None)
		{
			UnitType = _1.UnitType;
		}
		if (_1.WeaponLevel != 0)
		{
			WeaponLevel = _1.WeaponLevel;
		}
		if (_1.BuffId != 0)
		{
			BuffId = _1.BuffId;
		}
		if (_1.BattleAssistId != 0)
		{
			BattleAssistId = _1.BattleAssistId;
		}
		if (ExtensionProperties_ == CommonFields.DefaultCommonPropertyInfos)
		{
			ExtensionProperties_ = CommonFields.TempCommonPropertyInfos;
			ExtensionProperties_.Add(_1.ExtensionProperties_);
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
			ExtensionProperties_.Add(_1.ExtensionProperties_);
		}
		if (Properties_ == CommonFields.DefaultCommonPropertyInfos)
		{
			Properties_ = CommonFields.TempCommonPropertyInfos;
			Properties_.Add(_1.Properties_);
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
			Properties_.Add(_1.Properties_);
		}
		if (_1.Effect.Length != 0)
		{
			Effect = _1.Effect;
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
				NeedCharLevel = _1.ReadInt32();
				break;
			case 32u:
				DependencyUnitId = _1.ReadInt32();
				break;
			case 40u:
				CostPointCount = _1.ReadInt32();
				break;
			case 48u:
				UnitType_ = (InnerPowerUnitType)_1.ReadEnum();
				break;
			case 56u:
				WeaponLevel = _1.ReadInt32();
				break;
			case 64u:
				BuffId = _1.ReadInt32();
				break;
			case 72u:
				BattleAssistId = _1.ReadInt32();
				break;
			case 82u:
				if (ExtensionProperties_ == CommonFields.DefaultCommonPropertyInfos)
				{
					ExtensionProperties_ = CommonFields.TempCommonPropertyInfos;
					ExtensionProperties_.AddEntriesFrom(_1, _repeated_ExtensionProperties_codec);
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
					ExtensionProperties_.AddEntriesFrom(_1, _repeated_ExtensionProperties_codec);
				}
				break;
			case 90u:
				if (Properties_ == CommonFields.DefaultCommonPropertyInfos)
				{
					Properties_ = CommonFields.TempCommonPropertyInfos;
					Properties_.AddEntriesFrom(_1, _repeated_Properties_codec);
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
					Properties_.AddEntriesFrom(_1, _repeated_Properties_codec);
				}
				break;
			case 98u:
				Effect = string.Intern(_1.ReadString());
				break;
			case 106u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 114u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 122u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
