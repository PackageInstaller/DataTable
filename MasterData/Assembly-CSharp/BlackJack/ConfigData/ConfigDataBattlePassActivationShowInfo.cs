using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBattlePassActivationShowInfo : IMessage<ConfigDataBattlePassActivationShowInfo>, IMessage, IEquatable<ConfigDataBattlePassActivationShowInfo>, IDeepCloneable<ConfigDataBattlePassActivationShowInfo>
{
	private static readonly MessageParser<ConfigDataBattlePassActivationShowInfo> _parser = new MessageParser<ConfigDataBattlePassActivationShowInfo>(() => new ConfigDataBattlePassActivationShowInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int IconFieldNumber = 3;

	private string Icon_ = "";

	public const int ItemShowFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_ItemShow_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> ItemShow_ = CommonFields.DefaultInts;

	public const int AdvanceActivitionRewardFieldNumber = 5;

	private static readonly FieldCodec<ItemInfo> _repeated_AdvanceActivitionReward_codec = FieldCodec.ForMessage(42u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> AdvanceActivitionReward_ = CommonFields.DefaultItemInfos;

	public const int OrginalPriceFieldNumber = 6;

	private int OrginalPrice_;

	public const int LevelUpToFieldNumber = 7;

	private int LevelUpTo_;

	public const int NameStrKeyFieldNumber = 8;

	private string NameStrKey_ = "";

	public const int TextShowStrKeyFieldNumber = 9;

	private string TextShowStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBattlePassActivationShowInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBattlePassActivationShowInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> ItemShow => ItemShow_;

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> AdvanceActivitionReward => AdvanceActivitionReward_;

	[DebuggerNonUserCode]
	public int OrginalPrice
	{
		get
		{
			return OrginalPrice_;
		}
		set
		{
			OrginalPrice_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LevelUpTo
	{
		get
		{
			return LevelUpTo_;
		}
		set
		{
			LevelUpTo_ = value;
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
	public string TextShowStrKey
	{
		get
		{
			return TextShowStrKey_;
		}
		set
		{
			TextShowStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string TextShow => ConfigDataUtils._0024kGb(TextShowStrKey);

	[DebuggerNonUserCode]
	public ConfigDataBattlePassActivationShowInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBattlePassActivationShowInfo(ConfigDataBattlePassActivationShowInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Icon_ = _1.Icon_;
		ItemShow_ = _1.ItemShow_.Clone();
		AdvanceActivitionReward_ = _1.AdvanceActivitionReward_.Clone();
		OrginalPrice_ = _1.OrginalPrice_;
		LevelUpTo_ = _1.LevelUpTo_;
		NameStrKey_ = _1.NameStrKey_;
		TextShowStrKey_ = _1.TextShowStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattlePassActivationShowInfo Clone()
	{
		return new ConfigDataBattlePassActivationShowInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBattlePassActivationShowInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattlePassActivationShowInfo _1)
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
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (!ItemShow_.Equals(_1.ItemShow_))
		{
			return false;
		}
		if (!AdvanceActivitionReward_.Equals(_1.AdvanceActivitionReward_))
		{
			return false;
		}
		if (OrginalPrice != _1.OrginalPrice)
		{
			return false;
		}
		if (LevelUpTo != _1.LevelUpTo)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (TextShowStrKey != _1.TextShowStrKey)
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
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		num ^= ItemShow_.GetHashCode();
		num ^= AdvanceActivitionReward_.GetHashCode();
		if (OrginalPrice != 0)
		{
			num ^= OrginalPrice.GetHashCode();
		}
		if (LevelUpTo != 0)
		{
			num ^= LevelUpTo.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (TextShowStrKey.Length != 0)
		{
			num ^= TextShowStrKey.GetHashCode();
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
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(Icon);
		}
		ItemShow_.WriteTo(_1, _repeated_ItemShow_codec);
		AdvanceActivitionReward_.WriteTo(_1, _repeated_AdvanceActivitionReward_codec);
		if (OrginalPrice != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(OrginalPrice);
		}
		if (LevelUpTo != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(LevelUpTo);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(NameStrKey);
		}
		if (TextShowStrKey.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(TextShowStrKey);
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
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		num += ItemShow_.CalculateSize(_repeated_ItemShow_codec);
		num += AdvanceActivitionReward_.CalculateSize(_repeated_AdvanceActivitionReward_codec);
		if (OrginalPrice != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OrginalPrice);
		}
		if (LevelUpTo != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelUpTo);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (TextShowStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TextShowStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBattlePassActivationShowInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Icon.Length != 0)
		{
			Icon = _1.Icon;
		}
		if (ItemShow_ == CommonFields.DefaultInts)
		{
			ItemShow_ = CommonFields.TempInts;
			ItemShow_.Add(_1.ItemShow_);
			if (ItemShow_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ItemShow_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ItemShow_.Add(_1.ItemShow_);
		}
		if (AdvanceActivitionReward_ == CommonFields.DefaultItemInfos)
		{
			AdvanceActivitionReward_ = CommonFields.TempItemInfos;
			AdvanceActivitionReward_.Add(_1.AdvanceActivitionReward_);
			if (AdvanceActivitionReward_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				AdvanceActivitionReward_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			AdvanceActivitionReward_.Add(_1.AdvanceActivitionReward_);
		}
		if (_1.OrginalPrice != 0)
		{
			OrginalPrice = _1.OrginalPrice;
		}
		if (_1.LevelUpTo != 0)
		{
			LevelUpTo = _1.LevelUpTo;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.TextShowStrKey.Length != 0)
		{
			TextShowStrKey = _1.TextShowStrKey;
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
			case 26u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 32u:
			case 34u:
				if (ItemShow_ == CommonFields.DefaultInts)
				{
					ItemShow_ = CommonFields.TempInts;
					ItemShow_.AddEntriesFrom(_1, _repeated_ItemShow_codec);
					if (ItemShow_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ItemShow_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ItemShow_.AddEntriesFrom(_1, _repeated_ItemShow_codec);
				}
				break;
			case 42u:
				if (AdvanceActivitionReward_ == CommonFields.DefaultItemInfos)
				{
					AdvanceActivitionReward_ = CommonFields.TempItemInfos;
					AdvanceActivitionReward_.AddEntriesFrom(_1, _repeated_AdvanceActivitionReward_codec);
					if (AdvanceActivitionReward_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						AdvanceActivitionReward_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					AdvanceActivitionReward_.AddEntriesFrom(_1, _repeated_AdvanceActivitionReward_codec);
				}
				break;
			case 48u:
				OrginalPrice = _1.ReadInt32();
				break;
			case 56u:
				LevelUpTo = _1.ReadInt32();
				break;
			case 66u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 74u:
				TextShowStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
