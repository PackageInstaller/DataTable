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

	public const int ActorSignListFieldNumber = 4;

	private static readonly FieldCodec<ActorSign> _repeated_ActorSignList_codec = FieldCodec.ForEnum(34u, (ActorSign p1) => (int)p1, (int p1) => (ActorSign)p1);

	private RepeatedField<ActorSign> ActorSignList_ = CommonFields.DefaultActorSigns;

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
	public RepeatedField<ActorSign> ActorSignList => ActorSignList_;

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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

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

	public string EffectDesc => ConfigDataUtils._0024Shb(EffectDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSixXuanXuEntryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSixXuanXuEntryInfo(ConfigDataSixXuanXuEntryInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ActivityId_ = p1.ActivityId_;
		ActorSignList_ = p1.ActorSignList_.Clone();
		IsResident_ = p1.IsResident_;
		LevelGroupId_ = p1.LevelGroupId_;
		TalismanGroupId_ = p1.TalismanGroupId_;
		SlotGroupId_ = p1.SlotGroupId_;
		DamageRewardGroupId_ = p1.DamageRewardGroupId_;
		PermanentMissionList_ = p1.PermanentMissionList_.Clone();
		ESType_ = p1.ESType_;
		Icon_ = p1.Icon_;
		BaseAddDamageRate_ = p1.BaseAddDamageRate_;
		NameStrKey_ = p1.NameStrKey_;
		EffectDescStrKey_ = p1.EffectDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSixXuanXuEntryInfo Clone()
	{
		return new ConfigDataSixXuanXuEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSixXuanXuEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSixXuanXuEntryInfo p1)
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
		if (ActivityId != p1.ActivityId)
		{
			return false;
		}
		if (!ActorSignList_.Equals(p1.ActorSignList_))
		{
			return false;
		}
		if (IsResident != p1.IsResident)
		{
			return false;
		}
		if (LevelGroupId != p1.LevelGroupId)
		{
			return false;
		}
		if (TalismanGroupId != p1.TalismanGroupId)
		{
			return false;
		}
		if (SlotGroupId != p1.SlotGroupId)
		{
			return false;
		}
		if (DamageRewardGroupId != p1.DamageRewardGroupId)
		{
			return false;
		}
		if (!PermanentMissionList_.Equals(p1.PermanentMissionList_))
		{
			return false;
		}
		if (ESType != p1.ESType)
		{
			return false;
		}
		if (Icon != p1.Icon)
		{
			return false;
		}
		if (BaseAddDamageRate != p1.BaseAddDamageRate)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (EffectDescStrKey != p1.EffectDescStrKey)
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
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		num ^= ActorSignList_.GetHashCode();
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (ActivityId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ActivityId);
		}
		ActorSignList_.WriteTo(p1, _repeated_ActorSignList_codec);
		if (IsResident)
		{
			p1.WriteRawTag(40);
			p1.WriteBool(IsResident);
		}
		if (LevelGroupId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(LevelGroupId);
		}
		if (TalismanGroupId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(TalismanGroupId);
		}
		if (SlotGroupId != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(SlotGroupId);
		}
		if (DamageRewardGroupId != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(DamageRewardGroupId);
		}
		PermanentMissionList_.WriteTo(p1, _repeated_PermanentMissionList_codec);
		if (ESType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			p1.WriteRawTag(88);
			p1.WriteEnum((int)ESType);
		}
		if (Icon.Length != 0)
		{
			p1.WriteRawTag(98);
			p1.WriteString(Icon);
		}
		if (BaseAddDamageRate != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(BaseAddDamageRate);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(114);
			p1.WriteString(NameStrKey);
		}
		if (EffectDescStrKey.Length != 0)
		{
			p1.WriteRawTag(122);
			p1.WriteString(EffectDescStrKey);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		num += ActorSignList_.CalculateSize(_repeated_ActorSignList_codec);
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
	public void MergeFrom(ConfigDataSixXuanXuEntryInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.ActivityId != 0)
		{
			ActivityId = p1.ActivityId;
		}
		if (ActorSignList_ == CommonFields.DefaultActorSigns)
		{
			ActorSignList_ = CommonFields.TempActorSigns;
			ActorSignList_.Add(p1.ActorSignList_);
			if (ActorSignList_.Count != 0)
			{
				CommonFields.TempActorSigns = new RepeatedField<ActorSign>();
			}
			else
			{
				ActorSignList_ = CommonFields.DefaultActorSigns;
			}
		}
		else
		{
			ActorSignList_.Add(p1.ActorSignList_);
		}
		if (p1.IsResident)
		{
			IsResident = p1.IsResident;
		}
		if (p1.LevelGroupId != 0)
		{
			LevelGroupId = p1.LevelGroupId;
		}
		if (p1.TalismanGroupId != 0)
		{
			TalismanGroupId = p1.TalismanGroupId;
		}
		if (p1.SlotGroupId != 0)
		{
			SlotGroupId = p1.SlotGroupId;
		}
		if (p1.DamageRewardGroupId != 0)
		{
			DamageRewardGroupId = p1.DamageRewardGroupId;
		}
		if (PermanentMissionList_ == CommonFields.DefaultInts)
		{
			PermanentMissionList_ = CommonFields.TempInts;
			PermanentMissionList_.Add(p1.PermanentMissionList_);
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
			PermanentMissionList_.Add(p1.PermanentMissionList_);
		}
		if (p1.ESType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			ESType = p1.ESType;
		}
		if (p1.Icon.Length != 0)
		{
			Icon = p1.Icon;
		}
		if (p1.BaseAddDamageRate != 0)
		{
			BaseAddDamageRate = p1.BaseAddDamageRate;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.EffectDescStrKey.Length != 0)
		{
			EffectDescStrKey = p1.EffectDescStrKey;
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
				ActivityId = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (ActorSignList_ == CommonFields.DefaultActorSigns)
				{
					ActorSignList_ = CommonFields.TempActorSigns;
					ActorSignList_.AddEntriesFrom(p1, _repeated_ActorSignList_codec);
					if (ActorSignList_.Count != 0)
					{
						CommonFields.TempActorSigns = new RepeatedField<ActorSign>();
					}
					else
					{
						ActorSignList_ = CommonFields.DefaultActorSigns;
					}
				}
				else
				{
					ActorSignList_.AddEntriesFrom(p1, _repeated_ActorSignList_codec);
				}
				break;
			case 40u:
				IsResident = p1.ReadBool();
				break;
			case 48u:
				LevelGroupId = p1.ReadInt32();
				break;
			case 56u:
				TalismanGroupId = p1.ReadInt32();
				break;
			case 64u:
				SlotGroupId = p1.ReadInt32();
				break;
			case 72u:
				DamageRewardGroupId = p1.ReadInt32();
				break;
			case 80u:
			case 82u:
				if (PermanentMissionList_ == CommonFields.DefaultInts)
				{
					PermanentMissionList_ = CommonFields.TempInts;
					PermanentMissionList_.AddEntriesFrom(p1, _repeated_PermanentMissionList_codec);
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
					PermanentMissionList_.AddEntriesFrom(p1, _repeated_PermanentMissionList_codec);
				}
				break;
			case 88u:
				ESType_ = (EquipSeparatorType)p1.ReadEnum();
				break;
			case 98u:
				Icon = string.Intern(p1.ReadString());
				break;
			case 104u:
				BaseAddDamageRate = p1.ReadInt32();
				break;
			case 114u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 122u:
				EffectDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
