using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataXiyouShopEventInfo : IMessage<ConfigDataXiyouShopEventInfo>, IMessage, IEquatable<ConfigDataXiyouShopEventInfo>, IDeepCloneable<ConfigDataXiyouShopEventInfo>
{
	public Dictionary<int, int> CardPackItemId2Weight = new Dictionary<int, int>();

	public Dictionary<int, int> RelicShopItem2Weight = new Dictionary<int, int>();

	private static readonly MessageParser<ConfigDataXiyouShopEventInfo> _parser = new MessageParser<ConfigDataXiyouShopEventInfo>(() => new ConfigDataXiyouShopEventInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CardPackCountFieldNumber = 3;

	private int CardPackCount_;

	public const int CardPackItemWeightInfoListFieldNumber = 4;

	private static readonly FieldCodec<XiyouWeightItem> _repeated_CardPackItemWeightInfoList_codec = FieldCodec.ForMessage(34u, XiyouWeightItem.Parser);

	private RepeatedField<XiyouWeightItem> CardPackItemWeightInfoList_ = CommonFields.DefaultXiyouWeightItems;

	public const int RelicCountFieldNumber = 5;

	private int RelicCount_;

	public const int RelicShopItemWeightInfoListFieldNumber = 6;

	private static readonly FieldCodec<XiyouWeightItem> _repeated_RelicShopItemWeightInfoList_codec = FieldCodec.ForMessage(50u, XiyouWeightItem.Parser);

	private RepeatedField<XiyouWeightItem> RelicShopItemWeightInfoList_ = CommonFields.DefaultXiyouWeightItems;

	public const int CustomizeCardShopItemIdFieldNumber = 7;

	private int CustomizeCardShopItemId_;

	public const int RemoveCardShopItemIdFieldNumber = 8;

	private int RemoveCardShopItemId_;

	public const int DescStrKeyFieldNumber = 9;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataXiyouShopEventInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataXiyouShopEventInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int CardPackCount
	{
		get
		{
			return CardPackCount_;
		}
		set
		{
			CardPackCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<XiyouWeightItem> CardPackItemWeightInfoList => CardPackItemWeightInfoList_;

	[DebuggerNonUserCode]
	public int RelicCount
	{
		get
		{
			return RelicCount_;
		}
		set
		{
			RelicCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<XiyouWeightItem> RelicShopItemWeightInfoList => RelicShopItemWeightInfoList_;

	[DebuggerNonUserCode]
	public int CustomizeCardShopItemId
	{
		get
		{
			return CustomizeCardShopItemId_;
		}
		set
		{
			CustomizeCardShopItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RemoveCardShopItemId
	{
		get
		{
			return RemoveCardShopItemId_;
		}
		set
		{
			RemoveCardShopItemId_ = value;
		}
	}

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

	public string Desc => ConfigDataUtils._0024MGb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataXiyouShopEventInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouShopEventInfo(ConfigDataXiyouShopEventInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		CardPackCount_ = _1.CardPackCount_;
		CardPackItemWeightInfoList_ = _1.CardPackItemWeightInfoList_.Clone();
		RelicCount_ = _1.RelicCount_;
		RelicShopItemWeightInfoList_ = _1.RelicShopItemWeightInfoList_.Clone();
		CustomizeCardShopItemId_ = _1.CustomizeCardShopItemId_;
		RemoveCardShopItemId_ = _1.RemoveCardShopItemId_;
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouShopEventInfo Clone()
	{
		return new ConfigDataXiyouShopEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataXiyouShopEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataXiyouShopEventInfo _1)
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
		if (CardPackCount != _1.CardPackCount)
		{
			return false;
		}
		if (!CardPackItemWeightInfoList_.Equals(_1.CardPackItemWeightInfoList_))
		{
			return false;
		}
		if (RelicCount != _1.RelicCount)
		{
			return false;
		}
		if (!RelicShopItemWeightInfoList_.Equals(_1.RelicShopItemWeightInfoList_))
		{
			return false;
		}
		if (CustomizeCardShopItemId != _1.CustomizeCardShopItemId)
		{
			return false;
		}
		if (RemoveCardShopItemId != _1.RemoveCardShopItemId)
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
		if (CardPackCount != 0)
		{
			num ^= CardPackCount.GetHashCode();
		}
		num ^= CardPackItemWeightInfoList_.GetHashCode();
		if (RelicCount != 0)
		{
			num ^= RelicCount.GetHashCode();
		}
		num ^= RelicShopItemWeightInfoList_.GetHashCode();
		if (CustomizeCardShopItemId != 0)
		{
			num ^= CustomizeCardShopItemId.GetHashCode();
		}
		if (RemoveCardShopItemId != 0)
		{
			num ^= RemoveCardShopItemId.GetHashCode();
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
		if (CardPackCount != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(CardPackCount);
		}
		CardPackItemWeightInfoList_.WriteTo(_1, _repeated_CardPackItemWeightInfoList_codec);
		if (RelicCount != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(RelicCount);
		}
		RelicShopItemWeightInfoList_.WriteTo(_1, _repeated_RelicShopItemWeightInfoList_codec);
		if (CustomizeCardShopItemId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(CustomizeCardShopItemId);
		}
		if (RemoveCardShopItemId != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(RemoveCardShopItemId);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(74);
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
		if (CardPackCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardPackCount);
		}
		num += CardPackItemWeightInfoList_.CalculateSize(_repeated_CardPackItemWeightInfoList_codec);
		if (RelicCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RelicCount);
		}
		num += RelicShopItemWeightInfoList_.CalculateSize(_repeated_RelicShopItemWeightInfoList_codec);
		if (CustomizeCardShopItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CustomizeCardShopItemId);
		}
		if (RemoveCardShopItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RemoveCardShopItemId);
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
	public void MergeFrom(ConfigDataXiyouShopEventInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.CardPackCount != 0)
		{
			CardPackCount = _1.CardPackCount;
		}
		if (CardPackItemWeightInfoList_ == CommonFields.DefaultXiyouWeightItems)
		{
			CardPackItemWeightInfoList_ = CommonFields.TempXiyouWeightItems;
			CardPackItemWeightInfoList_.Add(_1.CardPackItemWeightInfoList_);
			if (CardPackItemWeightInfoList_.Count != 0)
			{
				CommonFields.TempXiyouWeightItems = new RepeatedField<XiyouWeightItem>();
			}
			else
			{
				CardPackItemWeightInfoList_ = CommonFields.DefaultXiyouWeightItems;
			}
		}
		else
		{
			CardPackItemWeightInfoList_.Add(_1.CardPackItemWeightInfoList_);
		}
		if (_1.RelicCount != 0)
		{
			RelicCount = _1.RelicCount;
		}
		if (RelicShopItemWeightInfoList_ == CommonFields.DefaultXiyouWeightItems)
		{
			RelicShopItemWeightInfoList_ = CommonFields.TempXiyouWeightItems;
			RelicShopItemWeightInfoList_.Add(_1.RelicShopItemWeightInfoList_);
			if (RelicShopItemWeightInfoList_.Count != 0)
			{
				CommonFields.TempXiyouWeightItems = new RepeatedField<XiyouWeightItem>();
			}
			else
			{
				RelicShopItemWeightInfoList_ = CommonFields.DefaultXiyouWeightItems;
			}
		}
		else
		{
			RelicShopItemWeightInfoList_.Add(_1.RelicShopItemWeightInfoList_);
		}
		if (_1.CustomizeCardShopItemId != 0)
		{
			CustomizeCardShopItemId = _1.CustomizeCardShopItemId;
		}
		if (_1.RemoveCardShopItemId != 0)
		{
			RemoveCardShopItemId = _1.RemoveCardShopItemId;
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
				CardPackCount = _1.ReadInt32();
				break;
			case 34u:
				if (CardPackItemWeightInfoList_ == CommonFields.DefaultXiyouWeightItems)
				{
					CardPackItemWeightInfoList_ = CommonFields.TempXiyouWeightItems;
					CardPackItemWeightInfoList_.AddEntriesFrom(_1, _repeated_CardPackItemWeightInfoList_codec);
					if (CardPackItemWeightInfoList_.Count != 0)
					{
						CommonFields.TempXiyouWeightItems = new RepeatedField<XiyouWeightItem>();
					}
					else
					{
						CardPackItemWeightInfoList_ = CommonFields.DefaultXiyouWeightItems;
					}
				}
				else
				{
					CardPackItemWeightInfoList_.AddEntriesFrom(_1, _repeated_CardPackItemWeightInfoList_codec);
				}
				break;
			case 40u:
				RelicCount = _1.ReadInt32();
				break;
			case 50u:
				if (RelicShopItemWeightInfoList_ == CommonFields.DefaultXiyouWeightItems)
				{
					RelicShopItemWeightInfoList_ = CommonFields.TempXiyouWeightItems;
					RelicShopItemWeightInfoList_.AddEntriesFrom(_1, _repeated_RelicShopItemWeightInfoList_codec);
					if (RelicShopItemWeightInfoList_.Count != 0)
					{
						CommonFields.TempXiyouWeightItems = new RepeatedField<XiyouWeightItem>();
					}
					else
					{
						RelicShopItemWeightInfoList_ = CommonFields.DefaultXiyouWeightItems;
					}
				}
				else
				{
					RelicShopItemWeightInfoList_.AddEntriesFrom(_1, _repeated_RelicShopItemWeightInfoList_codec);
				}
				break;
			case 56u:
				CustomizeCardShopItemId = _1.ReadInt32();
				break;
			case 64u:
				RemoveCardShopItemId = _1.ReadInt32();
				break;
			case 74u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
