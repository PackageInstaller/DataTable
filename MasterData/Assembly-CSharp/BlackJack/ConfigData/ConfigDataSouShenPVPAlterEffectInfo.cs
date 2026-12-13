using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSouShenPVPAlterEffectInfo : IMessage<ConfigDataSouShenPVPAlterEffectInfo>, IMessage, IEquatable<ConfigDataSouShenPVPAlterEffectInfo>, IDeepCloneable<ConfigDataSouShenPVPAlterEffectInfo>
{
	private static Dictionary<int, List<ConfigDataSouShenPVPAlterEffectInfo>> s_effectOfGroup = new Dictionary<int, List<ConfigDataSouShenPVPAlterEffectInfo>>();

	private static readonly MessageParser<ConfigDataSouShenPVPAlterEffectInfo> _parser = new MessageParser<ConfigDataSouShenPVPAlterEffectInfo>(() => new ConfigDataSouShenPVPAlterEffectInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int groupIdFieldNumber = 3;

	private int groupId_;

	public const int ValidPeriodFieldNumber = 4;

	private int ValidPeriod_;

	public const int CardGroupSelectTypeFieldNumber = 5;

	private SouShenPVPCardGroupSelectType CardGroupSelectType_;

	public const int PreCardGroupIdsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_PreCardGroupIds_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> PreCardGroupIds_ = CommonFields.DefaultInts;

	public const int attackBattleAssertIdsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_attackBattleAssertIds_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> attackBattleAssertIds_ = CommonFields.DefaultInts;

	public const int defendBattleAssertIdsFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_defendBattleAssertIds_codec = FieldCodec.ForInt32(66u);

	private RepeatedField<int> defendBattleAssertIds_ = CommonFields.DefaultInts;

	public const int CardCustomBufIdsFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_CardCustomBufIds_codec = FieldCodec.ForInt32(74u);

	private RepeatedField<int> CardCustomBufIds_ = CommonFields.DefaultInts;

	public const int IconFieldNumber = 10;

	private string Icon_ = "";

	public const int NameStrKeyFieldNumber = 11;

	private string NameStrKey_ = "";

	public const int DescriptionStrKeyFieldNumber = 12;

	private string DescriptionStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSouShenPVPAlterEffectInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSouShenPVPAlterEffectInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int groupId
	{
		get
		{
			return groupId_;
		}
		set
		{
			groupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ValidPeriod
	{
		get
		{
			return ValidPeriod_;
		}
		set
		{
			ValidPeriod_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SouShenPVPCardGroupSelectType CardGroupSelectType
	{
		get
		{
			return CardGroupSelectType_;
		}
		set
		{
			CardGroupSelectType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> PreCardGroupIds => PreCardGroupIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> attackBattleAssertIds => attackBattleAssertIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> defendBattleAssertIds => defendBattleAssertIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> CardCustomBufIds => CardCustomBufIds_;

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
	public string DescriptionStrKey
	{
		get
		{
			return DescriptionStrKey_;
		}
		set
		{
			DescriptionStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Description => ConfigDataUtils._0024kGb(DescriptionStrKey);

	public static List<ConfigDataSouShenPVPAlterEffectInfo> GetAlterEffectOfGroupId(int _1)
	{
		if (!s_effectOfGroup.TryGetValue(_1, out var value) || value == null)
		{
			return null;
		}
		return value;
	}

	public static void RegistAlterEffectInfo(ConfigDataSouShenPVPAlterEffectInfo _1)
	{
		if (_1 != null)
		{
			if (!s_effectOfGroup.TryGetValue(_1.groupId, out var value))
			{
				value = new List<ConfigDataSouShenPVPAlterEffectInfo>();
				s_effectOfGroup.set_Item(_1.groupId, value);
			}
			value.Add(_1);
			value.Sort((ConfigDataSouShenPVPAlterEffectInfo configDataSouShenPVPAlterEffectInfo, ConfigDataSouShenPVPAlterEffectInfo configDataSouShenPVPAlterEffectInfo2) => configDataSouShenPVPAlterEffectInfo.ID - configDataSouShenPVPAlterEffectInfo2.ID);
		}
	}

	public static void ClearConfigDataCacheForGM()
	{
		s_effectOfGroup.Clear();
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenPVPAlterEffectInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenPVPAlterEffectInfo(ConfigDataSouShenPVPAlterEffectInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		groupId_ = _1.groupId_;
		ValidPeriod_ = _1.ValidPeriod_;
		CardGroupSelectType_ = _1.CardGroupSelectType_;
		PreCardGroupIds_ = _1.PreCardGroupIds_.Clone();
		attackBattleAssertIds_ = _1.attackBattleAssertIds_.Clone();
		defendBattleAssertIds_ = _1.defendBattleAssertIds_.Clone();
		CardCustomBufIds_ = _1.CardCustomBufIds_.Clone();
		Icon_ = _1.Icon_;
		NameStrKey_ = _1.NameStrKey_;
		DescriptionStrKey_ = _1.DescriptionStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenPVPAlterEffectInfo Clone()
	{
		return new ConfigDataSouShenPVPAlterEffectInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSouShenPVPAlterEffectInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSouShenPVPAlterEffectInfo _1)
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
		if (groupId != _1.groupId)
		{
			return false;
		}
		if (ValidPeriod != _1.ValidPeriod)
		{
			return false;
		}
		if (CardGroupSelectType != _1.CardGroupSelectType)
		{
			return false;
		}
		if (!PreCardGroupIds_.Equals(_1.PreCardGroupIds_))
		{
			return false;
		}
		if (!attackBattleAssertIds_.Equals(_1.attackBattleAssertIds_))
		{
			return false;
		}
		if (!defendBattleAssertIds_.Equals(_1.defendBattleAssertIds_))
		{
			return false;
		}
		if (!CardCustomBufIds_.Equals(_1.CardCustomBufIds_))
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
		if (DescriptionStrKey != _1.DescriptionStrKey)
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
		if (groupId != 0)
		{
			num ^= groupId.GetHashCode();
		}
		if (ValidPeriod != 0)
		{
			num ^= ValidPeriod.GetHashCode();
		}
		if (CardGroupSelectType != SouShenPVPCardGroupSelectType.SouShenPVPCardGroupSelectType_Unknow)
		{
			num ^= CardGroupSelectType.GetHashCode();
		}
		num ^= PreCardGroupIds_.GetHashCode();
		num ^= attackBattleAssertIds_.GetHashCode();
		num ^= defendBattleAssertIds_.GetHashCode();
		num ^= CardCustomBufIds_.GetHashCode();
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (DescriptionStrKey.Length != 0)
		{
			num ^= DescriptionStrKey.GetHashCode();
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
		if (groupId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(groupId);
		}
		if (ValidPeriod != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(ValidPeriod);
		}
		if (CardGroupSelectType != SouShenPVPCardGroupSelectType.SouShenPVPCardGroupSelectType_Unknow)
		{
			_1.WriteRawTag(40);
			_1.WriteEnum((int)CardGroupSelectType);
		}
		PreCardGroupIds_.WriteTo(_1, _repeated_PreCardGroupIds_codec);
		attackBattleAssertIds_.WriteTo(_1, _repeated_attackBattleAssertIds_codec);
		defendBattleAssertIds_.WriteTo(_1, _repeated_defendBattleAssertIds_codec);
		CardCustomBufIds_.WriteTo(_1, _repeated_CardCustomBufIds_codec);
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(Icon);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(NameStrKey);
		}
		if (DescriptionStrKey.Length != 0)
		{
			_1.WriteRawTag(98);
			_1.WriteString(DescriptionStrKey);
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
		if (groupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(groupId);
		}
		if (ValidPeriod != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ValidPeriod);
		}
		if (CardGroupSelectType != SouShenPVPCardGroupSelectType.SouShenPVPCardGroupSelectType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)CardGroupSelectType);
		}
		num += PreCardGroupIds_.CalculateSize(_repeated_PreCardGroupIds_codec);
		num += attackBattleAssertIds_.CalculateSize(_repeated_attackBattleAssertIds_codec);
		num += defendBattleAssertIds_.CalculateSize(_repeated_defendBattleAssertIds_codec);
		num += CardCustomBufIds_.CalculateSize(_repeated_CardCustomBufIds_codec);
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DescriptionStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescriptionStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSouShenPVPAlterEffectInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.groupId != 0)
		{
			groupId = _1.groupId;
		}
		if (_1.ValidPeriod != 0)
		{
			ValidPeriod = _1.ValidPeriod;
		}
		if (_1.CardGroupSelectType != SouShenPVPCardGroupSelectType.SouShenPVPCardGroupSelectType_Unknow)
		{
			CardGroupSelectType = _1.CardGroupSelectType;
		}
		if (PreCardGroupIds_ == CommonFields.DefaultInts)
		{
			PreCardGroupIds_ = CommonFields.TempInts;
			PreCardGroupIds_.Add(_1.PreCardGroupIds_);
			if (PreCardGroupIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				PreCardGroupIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			PreCardGroupIds_.Add(_1.PreCardGroupIds_);
		}
		if (attackBattleAssertIds_ == CommonFields.DefaultInts)
		{
			attackBattleAssertIds_ = CommonFields.TempInts;
			attackBattleAssertIds_.Add(_1.attackBattleAssertIds_);
			if (attackBattleAssertIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				attackBattleAssertIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			attackBattleAssertIds_.Add(_1.attackBattleAssertIds_);
		}
		if (defendBattleAssertIds_ == CommonFields.DefaultInts)
		{
			defendBattleAssertIds_ = CommonFields.TempInts;
			defendBattleAssertIds_.Add(_1.defendBattleAssertIds_);
			if (defendBattleAssertIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				defendBattleAssertIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			defendBattleAssertIds_.Add(_1.defendBattleAssertIds_);
		}
		if (CardCustomBufIds_ == CommonFields.DefaultInts)
		{
			CardCustomBufIds_ = CommonFields.TempInts;
			CardCustomBufIds_.Add(_1.CardCustomBufIds_);
			if (CardCustomBufIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				CardCustomBufIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			CardCustomBufIds_.Add(_1.CardCustomBufIds_);
		}
		if (_1.Icon.Length != 0)
		{
			Icon = _1.Icon;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.DescriptionStrKey.Length != 0)
		{
			DescriptionStrKey = _1.DescriptionStrKey;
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
				groupId = _1.ReadInt32();
				break;
			case 32u:
				ValidPeriod = _1.ReadInt32();
				break;
			case 40u:
				CardGroupSelectType_ = (SouShenPVPCardGroupSelectType)_1.ReadEnum();
				break;
			case 48u:
			case 50u:
				if (PreCardGroupIds_ == CommonFields.DefaultInts)
				{
					PreCardGroupIds_ = CommonFields.TempInts;
					PreCardGroupIds_.AddEntriesFrom(_1, _repeated_PreCardGroupIds_codec);
					if (PreCardGroupIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						PreCardGroupIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					PreCardGroupIds_.AddEntriesFrom(_1, _repeated_PreCardGroupIds_codec);
				}
				break;
			case 56u:
			case 58u:
				if (attackBattleAssertIds_ == CommonFields.DefaultInts)
				{
					attackBattleAssertIds_ = CommonFields.TempInts;
					attackBattleAssertIds_.AddEntriesFrom(_1, _repeated_attackBattleAssertIds_codec);
					if (attackBattleAssertIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						attackBattleAssertIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					attackBattleAssertIds_.AddEntriesFrom(_1, _repeated_attackBattleAssertIds_codec);
				}
				break;
			case 64u:
			case 66u:
				if (defendBattleAssertIds_ == CommonFields.DefaultInts)
				{
					defendBattleAssertIds_ = CommonFields.TempInts;
					defendBattleAssertIds_.AddEntriesFrom(_1, _repeated_defendBattleAssertIds_codec);
					if (defendBattleAssertIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						defendBattleAssertIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					defendBattleAssertIds_.AddEntriesFrom(_1, _repeated_defendBattleAssertIds_codec);
				}
				break;
			case 72u:
			case 74u:
				if (CardCustomBufIds_ == CommonFields.DefaultInts)
				{
					CardCustomBufIds_ = CommonFields.TempInts;
					CardCustomBufIds_.AddEntriesFrom(_1, _repeated_CardCustomBufIds_codec);
					if (CardCustomBufIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						CardCustomBufIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					CardCustomBufIds_.AddEntriesFrom(_1, _repeated_CardCustomBufIds_codec);
				}
				break;
			case 82u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 90u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 98u:
				DescriptionStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
