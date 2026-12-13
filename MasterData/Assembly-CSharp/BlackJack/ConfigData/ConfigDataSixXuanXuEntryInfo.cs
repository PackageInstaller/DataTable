using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSixXuanXuEntryInfo : IMessage<ConfigDataSixXuanXuEntryInfo>, IMessage, IEquatable<ConfigDataSixXuanXuEntryInfo>, IDeepCloneable<ConfigDataSixXuanXuEntryInfo>
{
	private static readonly MessageParser<ConfigDataSixXuanXuEntryInfo> _parser = new MessageParser<ConfigDataSixXuanXuEntryInfo>(() => new ConfigDataSixXuanXuEntryInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ActivityIdFieldNumber = 3;

	private int ActivityId_;

	public const int ActorSignFieldNumber = 4;

	private ActorSign ActorSign_;

	public const int IsResidentFieldNumber = 5;

	private bool IsResident_;

	public const int LevelGroupIdFieldNumber = 6;

	private int LevelGroupId_;

	public const int TalismanGroupIdFieldNumber = 7;

	private int TalismanGroupId_;

	public const int SlotGroupIdFieldNumber = 8;

	private int SlotGroupId_;

	public const int DamageRewardGroupIdFieldNumber = 9;

	private int DamageRewardGroupId_;

	public const int PermanentMissionListFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_PermanentMissionList_codec = FieldCodec.ForInt32(82u);

	private RepeatedField<int> PermanentMissionList_ = CommonFields.DefaultInts;

	public const int ESTypeFieldNumber = 11;

	private EquipSeparatorType ESType_;

	public const int IconFieldNumber = 12;

	private string Icon_ = "";

	public const int BaseAddDamageRateFieldNumber = 13;

	private int BaseAddDamageRate_;

	public const int NameStrKeyFieldNumber = 14;

	private string NameStrKey_ = "";

	public const int EffectDescStrKeyFieldNumber = 15;

	private string EffectDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSixXuanXuEntryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSixXuanXuEntryInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int ActivityId
	{
		get
		{
			return ActivityId_;
		}
		set
		{
			ActivityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ActorSign ActorSign
	{
		get
		{
			return ActorSign_;
		}
		set
		{
			ActorSign_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsResident
	{
		get
		{
			return IsResident_;
		}
		set
		{
			IsResident_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LevelGroupId
	{
		get
		{
			return LevelGroupId_;
		}
		set
		{
			LevelGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TalismanGroupId
	{
		get
		{
			return TalismanGroupId_;
		}
		set
		{
			TalismanGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SlotGroupId
	{
		get
		{
			return SlotGroupId_;
		}
		set
		{
			SlotGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DamageRewardGroupId
	{
		get
		{
			return DamageRewardGroupId_;
		}
		set
		{
			DamageRewardGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> PermanentMissionList => PermanentMissionList_;

	[DebuggerNonUserCode]
	public EquipSeparatorType ESType
	{
		get
		{
			return ESType_;
		}
		set
		{
			ESType_ = value;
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
	public int BaseAddDamageRate
	{
		get
		{
			return BaseAddDamageRate_;
		}
		set
		{
			BaseAddDamageRate_ = value;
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

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

	[DebuggerNonUserCode]
	public string EffectDescStrKey
	{
		get
		{
			return EffectDescStrKey_;
		}
		set
		{
			EffectDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string EffectDesc => ConfigDataUtils._0024MGb(EffectDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSixXuanXuEntryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSixXuanXuEntryInfo(ConfigDataSixXuanXuEntryInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ActivityId_ = _1.ActivityId_;
		ActorSign_ = _1.ActorSign_;
		IsResident_ = _1.IsResident_;
		LevelGroupId_ = _1.LevelGroupId_;
		TalismanGroupId_ = _1.TalismanGroupId_;
		SlotGroupId_ = _1.SlotGroupId_;
		DamageRewardGroupId_ = _1.DamageRewardGroupId_;
		PermanentMissionList_ = _1.PermanentMissionList_.Clone();
		ESType_ = _1.ESType_;
		Icon_ = _1.Icon_;
		BaseAddDamageRate_ = _1.BaseAddDamageRate_;
		NameStrKey_ = _1.NameStrKey_;
		EffectDescStrKey_ = _1.EffectDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSixXuanXuEntryInfo Clone()
	{
		return new ConfigDataSixXuanXuEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSixXuanXuEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSixXuanXuEntryInfo _1)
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
		if (ActivityId != _1.ActivityId)
		{
			return false;
		}
		if (ActorSign != _1.ActorSign)
		{
			return false;
		}
		if (IsResident != _1.IsResident)
		{
			return false;
		}
		if (LevelGroupId != _1.LevelGroupId)
		{
			return false;
		}
		if (TalismanGroupId != _1.TalismanGroupId)
		{
			return false;
		}
		if (SlotGroupId != _1.SlotGroupId)
		{
			return false;
		}
		if (DamageRewardGroupId != _1.DamageRewardGroupId)
		{
			return false;
		}
		if (!PermanentMissionList_.Equals(_1.PermanentMissionList_))
		{
			return false;
		}
		if (ESType != _1.ESType)
		{
			return false;
		}
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (BaseAddDamageRate != _1.BaseAddDamageRate)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (EffectDescStrKey != _1.EffectDescStrKey)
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
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (ActorSign != ActorSign.ActorSign_Unknow)
		{
			num ^= ActorSign.GetHashCode();
		}
		if (IsResident)
		{
			num ^= IsResident.GetHashCode();
		}
		if (LevelGroupId != 0)
		{
			num ^= LevelGroupId.GetHashCode();
		}
		if (TalismanGroupId != 0)
		{
			num ^= TalismanGroupId.GetHashCode();
		}
		if (SlotGroupId != 0)
		{
			num ^= SlotGroupId.GetHashCode();
		}
		if (DamageRewardGroupId != 0)
		{
			num ^= DamageRewardGroupId.GetHashCode();
		}
		num ^= PermanentMissionList_.GetHashCode();
		if (ESType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			num ^= ESType.GetHashCode();
		}
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (BaseAddDamageRate != 0)
		{
			num ^= BaseAddDamageRate.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (EffectDescStrKey.Length != 0)
		{
			num ^= EffectDescStrKey.GetHashCode();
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
		if (ActivityId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ActivityId);
		}
		if (ActorSign != ActorSign.ActorSign_Unknow)
		{
			_1.WriteRawTag(32);
			_1.WriteEnum((int)ActorSign);
		}
		if (IsResident)
		{
			_1.WriteRawTag(40);
			_1.WriteBool(IsResident);
		}
		if (LevelGroupId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(LevelGroupId);
		}
		if (TalismanGroupId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(TalismanGroupId);
		}
		if (SlotGroupId != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(SlotGroupId);
		}
		if (DamageRewardGroupId != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(DamageRewardGroupId);
		}
		PermanentMissionList_.WriteTo(_1, _repeated_PermanentMissionList_codec);
		if (ESType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			_1.WriteRawTag(88);
			_1.WriteEnum((int)ESType);
		}
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(98);
			_1.WriteString(Icon);
		}
		if (BaseAddDamageRate != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(BaseAddDamageRate);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(114);
			_1.WriteString(NameStrKey);
		}
		if (EffectDescStrKey.Length != 0)
		{
			_1.WriteRawTag(122);
			_1.WriteString(EffectDescStrKey);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (ActorSign != ActorSign.ActorSign_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ActorSign);
		}
		if (IsResident)
		{
			num += 2;
		}
		if (LevelGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelGroupId);
		}
		if (TalismanGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TalismanGroupId);
		}
		if (SlotGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlotGroupId);
		}
		if (DamageRewardGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DamageRewardGroupId);
		}
		num += PermanentMissionList_.CalculateSize(_repeated_PermanentMissionList_codec);
		if (ESType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ESType);
		}
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (BaseAddDamageRate != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BaseAddDamageRate);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (EffectDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EffectDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSixXuanXuEntryInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.ActivityId != 0)
		{
			ActivityId = _1.ActivityId;
		}
		if (_1.ActorSign != ActorSign.ActorSign_Unknow)
		{
			ActorSign = _1.ActorSign;
		}
		if (_1.IsResident)
		{
			IsResident = _1.IsResident;
		}
		if (_1.LevelGroupId != 0)
		{
			LevelGroupId = _1.LevelGroupId;
		}
		if (_1.TalismanGroupId != 0)
		{
			TalismanGroupId = _1.TalismanGroupId;
		}
		if (_1.SlotGroupId != 0)
		{
			SlotGroupId = _1.SlotGroupId;
		}
		if (_1.DamageRewardGroupId != 0)
		{
			DamageRewardGroupId = _1.DamageRewardGroupId;
		}
		if (PermanentMissionList_ == CommonFields.DefaultInts)
		{
			PermanentMissionList_ = CommonFields.TempInts;
			PermanentMissionList_.Add(_1.PermanentMissionList_);
			if (PermanentMissionList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				PermanentMissionList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			PermanentMissionList_.Add(_1.PermanentMissionList_);
		}
		if (_1.ESType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			ESType = _1.ESType;
		}
		if (_1.Icon.Length != 0)
		{
			Icon = _1.Icon;
		}
		if (_1.BaseAddDamageRate != 0)
		{
			BaseAddDamageRate = _1.BaseAddDamageRate;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.EffectDescStrKey.Length != 0)
		{
			EffectDescStrKey = _1.EffectDescStrKey;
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
				ActivityId = _1.ReadInt32();
				break;
			case 32u:
				ActorSign_ = (ActorSign)_1.ReadEnum();
				break;
			case 40u:
				IsResident = _1.ReadBool();
				break;
			case 48u:
				LevelGroupId = _1.ReadInt32();
				break;
			case 56u:
				TalismanGroupId = _1.ReadInt32();
				break;
			case 64u:
				SlotGroupId = _1.ReadInt32();
				break;
			case 72u:
				DamageRewardGroupId = _1.ReadInt32();
				break;
			case 80u:
			case 82u:
				if (PermanentMissionList_ == CommonFields.DefaultInts)
				{
					PermanentMissionList_ = CommonFields.TempInts;
					PermanentMissionList_.AddEntriesFrom(_1, _repeated_PermanentMissionList_codec);
					if (PermanentMissionList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						PermanentMissionList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					PermanentMissionList_.AddEntriesFrom(_1, _repeated_PermanentMissionList_codec);
				}
				break;
			case 88u:
				ESType_ = (EquipSeparatorType)_1.ReadEnum();
				break;
			case 98u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 104u:
				BaseAddDamageRate = _1.ReadInt32();
				break;
			case 114u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 122u:
				EffectDescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
