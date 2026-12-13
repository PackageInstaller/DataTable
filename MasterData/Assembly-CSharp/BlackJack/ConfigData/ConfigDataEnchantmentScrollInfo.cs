using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataEnchantmentScrollInfo : IMessage<ConfigDataEnchantmentScrollInfo>, IMessage, IEquatable<ConfigDataEnchantmentScrollInfo>, IDeepCloneable<ConfigDataEnchantmentScrollInfo>
{
	private static readonly MessageParser<ConfigDataEnchantmentScrollInfo> _parser = new MessageParser<ConfigDataEnchantmentScrollInfo>(() => new ConfigDataEnchantmentScrollInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int VersionTagFieldNumber = 3;

	private int VersionTag_;

	public const int EquipFieldNumber = 4;

	private CharacterEquipType Equip_;

	public const int RarityFieldNumber = 5;

	private Rarity Rarity_;

	public const int ActorBuffIdFieldNumber = 6;

	private int ActorBuffId_;

	public const int BattlePowerFieldNumber = 7;

	private int BattlePower_;

	public const int MoneyCostFieldNumber = 8;

	private int MoneyCost_;

	public const int TrinketTypeFieldNumber = 9;

	private static readonly FieldCodec<TrinketType> _repeated_TrinketType_codec = FieldCodec.ForEnum(74u, (TrinketType result) => (int)result, (int result) => (TrinketType)result);

	private RepeatedField<TrinketType> TrinketType_ = CommonFields.DefaultTrinketTypes;

	public const int CareersFieldNumber = 10;

	private static readonly FieldCodec<CareerType> _repeated_Careers_codec = FieldCodec.ForEnum(82u, (CareerType result) => (int)result, (int result) => (CareerType)result);

	private RepeatedField<CareerType> Careers_ = CommonFields.DefaultCareerTypes;

	public const int IconFieldNumber = 11;

	private string Icon_ = "";

	public const int HideFieldNumber = 12;

	private int Hide_;

	public const int NameStrKeyFieldNumber = 13;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 14;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataEnchantmentScrollInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataEnchantmentScrollInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public CharacterEquipType Equip
	{
		get
		{
			return Equip_;
		}
		set
		{
			Equip_ = value;
		}
	}

	[DebuggerNonUserCode]
	public Rarity Rarity
	{
		get
		{
			return Rarity_;
		}
		set
		{
			Rarity_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ActorBuffId
	{
		get
		{
			return ActorBuffId_;
		}
		set
		{
			ActorBuffId_ = value;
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
	public int MoneyCost
	{
		get
		{
			return MoneyCost_;
		}
		set
		{
			MoneyCost_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<TrinketType> TrinketType => TrinketType_;

	[DebuggerNonUserCode]
	public RepeatedField<CareerType> Careers => Careers_;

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
	public int Hide
	{
		get
		{
			return Hide_;
		}
		set
		{
			Hide_ = value;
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
	public ConfigDataEnchantmentScrollInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataEnchantmentScrollInfo(ConfigDataEnchantmentScrollInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		VersionTag_ = _1.VersionTag_;
		Equip_ = _1.Equip_;
		Rarity_ = _1.Rarity_;
		ActorBuffId_ = _1.ActorBuffId_;
		BattlePower_ = _1.BattlePower_;
		MoneyCost_ = _1.MoneyCost_;
		TrinketType_ = _1.TrinketType_.Clone();
		Careers_ = _1.Careers_.Clone();
		Icon_ = _1.Icon_;
		Hide_ = _1.Hide_;
		NameStrKey_ = _1.NameStrKey_;
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataEnchantmentScrollInfo Clone()
	{
		return new ConfigDataEnchantmentScrollInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataEnchantmentScrollInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataEnchantmentScrollInfo _1)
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
		if (Equip != _1.Equip)
		{
			return false;
		}
		if (Rarity != _1.Rarity)
		{
			return false;
		}
		if (ActorBuffId != _1.ActorBuffId)
		{
			return false;
		}
		if (BattlePower != _1.BattlePower)
		{
			return false;
		}
		if (MoneyCost != _1.MoneyCost)
		{
			return false;
		}
		if (!TrinketType_.Equals(_1.TrinketType_))
		{
			return false;
		}
		if (!Careers_.Equals(_1.Careers_))
		{
			return false;
		}
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (Hide != _1.Hide)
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
		if (VersionTag != 0)
		{
			num ^= VersionTag.GetHashCode();
		}
		if (Equip != CharacterEquipType.CharacterEquipType_Cuirass)
		{
			num ^= Equip.GetHashCode();
		}
		if (Rarity != Rarity.Rarity_None)
		{
			num ^= Rarity.GetHashCode();
		}
		if (ActorBuffId != 0)
		{
			num ^= ActorBuffId.GetHashCode();
		}
		if (BattlePower != 0)
		{
			num ^= BattlePower.GetHashCode();
		}
		if (MoneyCost != 0)
		{
			num ^= MoneyCost.GetHashCode();
		}
		num ^= TrinketType_.GetHashCode();
		num ^= Careers_.GetHashCode();
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (Hide != 0)
		{
			num ^= Hide.GetHashCode();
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
		if (VersionTag != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(VersionTag);
		}
		if (Equip != CharacterEquipType.CharacterEquipType_Cuirass)
		{
			_1.WriteRawTag(32);
			_1.WriteEnum((int)Equip);
		}
		if (Rarity != Rarity.Rarity_None)
		{
			_1.WriteRawTag(40);
			_1.WriteEnum((int)Rarity);
		}
		if (ActorBuffId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(ActorBuffId);
		}
		if (BattlePower != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(BattlePower);
		}
		if (MoneyCost != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(MoneyCost);
		}
		TrinketType_.WriteTo(_1, _repeated_TrinketType_codec);
		Careers_.WriteTo(_1, _repeated_Careers_codec);
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(Icon);
		}
		if (Hide != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(Hide);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(106);
			_1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(114);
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
		if (VersionTag != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(VersionTag);
		}
		if (Equip != CharacterEquipType.CharacterEquipType_Cuirass)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Equip);
		}
		if (Rarity != Rarity.Rarity_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Rarity);
		}
		if (ActorBuffId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActorBuffId);
		}
		if (BattlePower != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattlePower);
		}
		if (MoneyCost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MoneyCost);
		}
		num += TrinketType_.CalculateSize(_repeated_TrinketType_codec);
		num += Careers_.CalculateSize(_repeated_Careers_codec);
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (Hide != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Hide);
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
	public void MergeFrom(ConfigDataEnchantmentScrollInfo _1)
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
		if (_1.Equip != CharacterEquipType.CharacterEquipType_Cuirass)
		{
			Equip = _1.Equip;
		}
		if (_1.Rarity != Rarity.Rarity_None)
		{
			Rarity = _1.Rarity;
		}
		if (_1.ActorBuffId != 0)
		{
			ActorBuffId = _1.ActorBuffId;
		}
		if (_1.BattlePower != 0)
		{
			BattlePower = _1.BattlePower;
		}
		if (_1.MoneyCost != 0)
		{
			MoneyCost = _1.MoneyCost;
		}
		if (TrinketType_ == CommonFields.DefaultTrinketTypes)
		{
			TrinketType_ = CommonFields.TempTrinketTypes;
			TrinketType_.Add(_1.TrinketType_);
			if (TrinketType_.Count != 0)
			{
				CommonFields.TempTrinketTypes = new RepeatedField<TrinketType>();
			}
			else
			{
				TrinketType_ = CommonFields.DefaultTrinketTypes;
			}
		}
		else
		{
			TrinketType_.Add(_1.TrinketType_);
		}
		if (Careers_ == CommonFields.DefaultCareerTypes)
		{
			Careers_ = CommonFields.TempCareerTypes;
			Careers_.Add(_1.Careers_);
			if (Careers_.Count != 0)
			{
				CommonFields.TempCareerTypes = new RepeatedField<CareerType>();
			}
			else
			{
				Careers_ = CommonFields.DefaultCareerTypes;
			}
		}
		else
		{
			Careers_.Add(_1.Careers_);
		}
		if (_1.Icon.Length != 0)
		{
			Icon = _1.Icon;
		}
		if (_1.Hide != 0)
		{
			Hide = _1.Hide;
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
				VersionTag = _1.ReadInt32();
				break;
			case 32u:
				Equip_ = (CharacterEquipType)_1.ReadEnum();
				break;
			case 40u:
				Rarity_ = (Rarity)_1.ReadEnum();
				break;
			case 48u:
				ActorBuffId = _1.ReadInt32();
				break;
			case 56u:
				BattlePower = _1.ReadInt32();
				break;
			case 64u:
				MoneyCost = _1.ReadInt32();
				break;
			case 72u:
			case 74u:
				if (TrinketType_ == CommonFields.DefaultTrinketTypes)
				{
					TrinketType_ = CommonFields.TempTrinketTypes;
					TrinketType_.AddEntriesFrom(_1, _repeated_TrinketType_codec);
					if (TrinketType_.Count != 0)
					{
						CommonFields.TempTrinketTypes = new RepeatedField<TrinketType>();
					}
					else
					{
						TrinketType_ = CommonFields.DefaultTrinketTypes;
					}
				}
				else
				{
					TrinketType_.AddEntriesFrom(_1, _repeated_TrinketType_codec);
				}
				break;
			case 80u:
			case 82u:
				if (Careers_ == CommonFields.DefaultCareerTypes)
				{
					Careers_ = CommonFields.TempCareerTypes;
					Careers_.AddEntriesFrom(_1, _repeated_Careers_codec);
					if (Careers_.Count != 0)
					{
						CommonFields.TempCareerTypes = new RepeatedField<CareerType>();
					}
					else
					{
						Careers_ = CommonFields.DefaultCareerTypes;
					}
				}
				else
				{
					Careers_.AddEntriesFrom(_1, _repeated_Careers_codec);
				}
				break;
			case 90u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 96u:
				Hide = _1.ReadInt32();
				break;
			case 106u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 114u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
