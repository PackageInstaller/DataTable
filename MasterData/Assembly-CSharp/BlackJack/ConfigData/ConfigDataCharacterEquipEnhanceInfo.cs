using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCharacterEquipEnhanceInfo : IMessage<ConfigDataCharacterEquipEnhanceInfo>, IMessage, IEquatable<ConfigDataCharacterEquipEnhanceInfo>, IDeepCloneable<ConfigDataCharacterEquipEnhanceInfo>
{
	private static readonly MessageParser<ConfigDataCharacterEquipEnhanceInfo> _parser = new MessageParser<ConfigDataCharacterEquipEnhanceInfo>(() => new ConfigDataCharacterEquipEnhanceInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int EquipIdFieldNumber = 3;

	private int EquipId_;

	public const int SectionFieldNumber = 4;

	private int Section_;

	public const int NeedItemsFieldNumber = 5;

	private static readonly FieldCodec<ItemInfo> _repeated_NeedItems_codec = FieldCodec.ForMessage(42u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> NeedItems_ = CommonFields.DefaultItemInfos;

	public const int MoneyCostFieldNumber = 6;

	private int MoneyCost_;

	public const int PropertiesFieldNumber = 7;

	private static readonly FieldCodec<CommonPropertyInfo> _repeated_Properties_codec = FieldCodec.ForMessage(58u, CommonPropertyInfo.Parser);

	private RepeatedField<CommonPropertyInfo> Properties_ = CommonFields.DefaultCommonPropertyInfos;

	public const int CharacterLevelLimitFieldNumber = 8;

	private int CharacterLevelLimit_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCharacterEquipEnhanceInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCharacterEquipEnhanceInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int EquipId
	{
		get
		{
			return EquipId_;
		}
		set
		{
			EquipId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Section
	{
		get
		{
			return Section_;
		}
		set
		{
			Section_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> NeedItems => NeedItems_;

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
	public RepeatedField<CommonPropertyInfo> Properties => Properties_;

	[DebuggerNonUserCode]
	public int CharacterLevelLimit
	{
		get
		{
			return CharacterLevelLimit_;
		}
		set
		{
			CharacterLevelLimit_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterEquipEnhanceInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterEquipEnhanceInfo(ConfigDataCharacterEquipEnhanceInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		EquipId_ = _1.EquipId_;
		Section_ = _1.Section_;
		NeedItems_ = _1.NeedItems_.Clone();
		MoneyCost_ = _1.MoneyCost_;
		Properties_ = _1.Properties_.Clone();
		CharacterLevelLimit_ = _1.CharacterLevelLimit_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterEquipEnhanceInfo Clone()
	{
		return new ConfigDataCharacterEquipEnhanceInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCharacterEquipEnhanceInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharacterEquipEnhanceInfo _1)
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
		if (EquipId != _1.EquipId)
		{
			return false;
		}
		if (Section != _1.Section)
		{
			return false;
		}
		if (!NeedItems_.Equals(_1.NeedItems_))
		{
			return false;
		}
		if (MoneyCost != _1.MoneyCost)
		{
			return false;
		}
		if (!Properties_.Equals(_1.Properties_))
		{
			return false;
		}
		if (CharacterLevelLimit != _1.CharacterLevelLimit)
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
		if (EquipId != 0)
		{
			num ^= EquipId.GetHashCode();
		}
		if (Section != 0)
		{
			num ^= Section.GetHashCode();
		}
		num ^= NeedItems_.GetHashCode();
		if (MoneyCost != 0)
		{
			num ^= MoneyCost.GetHashCode();
		}
		num ^= Properties_.GetHashCode();
		if (CharacterLevelLimit != 0)
		{
			num ^= CharacterLevelLimit.GetHashCode();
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
		if (EquipId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(EquipId);
		}
		if (Section != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Section);
		}
		NeedItems_.WriteTo(_1, _repeated_NeedItems_codec);
		if (MoneyCost != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(MoneyCost);
		}
		Properties_.WriteTo(_1, _repeated_Properties_codec);
		if (CharacterLevelLimit != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(CharacterLevelLimit);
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
		if (EquipId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EquipId);
		}
		if (Section != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Section);
		}
		num += NeedItems_.CalculateSize(_repeated_NeedItems_codec);
		if (MoneyCost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MoneyCost);
		}
		num += Properties_.CalculateSize(_repeated_Properties_codec);
		if (CharacterLevelLimit != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterLevelLimit);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCharacterEquipEnhanceInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.EquipId != 0)
		{
			EquipId = _1.EquipId;
		}
		if (_1.Section != 0)
		{
			Section = _1.Section;
		}
		if (NeedItems_ == CommonFields.DefaultItemInfos)
		{
			NeedItems_ = CommonFields.TempItemInfos;
			NeedItems_.Add(_1.NeedItems_);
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
			NeedItems_.Add(_1.NeedItems_);
		}
		if (_1.MoneyCost != 0)
		{
			MoneyCost = _1.MoneyCost;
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
		if (_1.CharacterLevelLimit != 0)
		{
			CharacterLevelLimit = _1.CharacterLevelLimit;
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
				EquipId = _1.ReadInt32();
				break;
			case 32u:
				Section = _1.ReadInt32();
				break;
			case 42u:
				if (NeedItems_ == CommonFields.DefaultItemInfos)
				{
					NeedItems_ = CommonFields.TempItemInfos;
					NeedItems_.AddEntriesFrom(_1, _repeated_NeedItems_codec);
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
					NeedItems_.AddEntriesFrom(_1, _repeated_NeedItems_codec);
				}
				break;
			case 48u:
				MoneyCost = _1.ReadInt32();
				break;
			case 58u:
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
			case 64u:
				CharacterLevelLimit = _1.ReadInt32();
				break;
			}
		}
	}
}
