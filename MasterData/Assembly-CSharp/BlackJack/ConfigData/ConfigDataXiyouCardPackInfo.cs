using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataXiyouCardPackInfo : IMessage<ConfigDataXiyouCardPackInfo>, IMessage, IEquatable<ConfigDataXiyouCardPackInfo>, IDeepCloneable<ConfigDataXiyouCardPackInfo>
{
	public Dictionary<int, int> CardId2Weight = new Dictionary<int, int>();

	public Dictionary<int, int> LuckyCardId2Weight = new Dictionary<int, int>();

	private static readonly MessageParser<ConfigDataXiyouCardPackInfo> _parser = new MessageParser<ConfigDataXiyouCardPackInfo>(() => new ConfigDataXiyouCardPackInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CardWeightItemListFieldNumber = 3;

	private static readonly FieldCodec<XiyouWeightItem> _repeated_CardWeightItemList_codec = FieldCodec.ForMessage(26u, XiyouWeightItem.Parser);

	private RepeatedField<XiyouWeightItem> CardWeightItemList_ = CommonFields.DefaultXiyouWeightItems;

	public const int TotalCountFieldNumber = 4;

	private int TotalCount_;

	public const int SelectCountFieldNumber = 5;

	private int SelectCount_;

	public const int LuckyTotalCountFieldNumber = 6;

	private int LuckyTotalCount_;

	public const int LuckySelectCountFieldNumber = 7;

	private int LuckySelectCount_;

	public const int LuckyProbabilityFieldNumber = 8;

	private int LuckyProbability_;

	public const int LuckyCardWeightItemListFieldNumber = 9;

	private static readonly FieldCodec<XiyouWeightItem> _repeated_LuckyCardWeightItemList_codec = FieldCodec.ForMessage(74u, XiyouWeightItem.Parser);

	private RepeatedField<XiyouWeightItem> LuckyCardWeightItemList_ = CommonFields.DefaultXiyouWeightItems;

	public const int PackShopCoinCountFieldNumber = 10;

	private int PackShopCoinCount_;

	public const int IconResFieldNumber = 11;

	private string IconRes_ = "";

	public const int SpineResFieldNumber = 12;

	private string SpineRes_ = "";

	public const int DescStrKeyFieldNumber = 13;

	private string DescStrKey_ = "";

	public const int NameStrKeyFieldNumber = 14;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataXiyouCardPackInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataXiyouCardPackInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<XiyouWeightItem> CardWeightItemList => CardWeightItemList_;

	[DebuggerNonUserCode]
	public int TotalCount
	{
		get
		{
			return TotalCount_;
		}
		set
		{
			TotalCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SelectCount
	{
		get
		{
			return SelectCount_;
		}
		set
		{
			SelectCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LuckyTotalCount
	{
		get
		{
			return LuckyTotalCount_;
		}
		set
		{
			LuckyTotalCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LuckySelectCount
	{
		get
		{
			return LuckySelectCount_;
		}
		set
		{
			LuckySelectCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LuckyProbability
	{
		get
		{
			return LuckyProbability_;
		}
		set
		{
			LuckyProbability_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<XiyouWeightItem> LuckyCardWeightItemList => LuckyCardWeightItemList_;

	[DebuggerNonUserCode]
	public int PackShopCoinCount
	{
		get
		{
			return PackShopCoinCount_;
		}
		set
		{
			PackShopCoinCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string IconRes
	{
		get
		{
			return IconRes_;
		}
		set
		{
			IconRes_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string SpineRes
	{
		get
		{
			return SpineRes_;
		}
		set
		{
			SpineRes_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public ConfigDataXiyouCardPackInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouCardPackInfo(ConfigDataXiyouCardPackInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		CardWeightItemList_ = _1.CardWeightItemList_.Clone();
		TotalCount_ = _1.TotalCount_;
		SelectCount_ = _1.SelectCount_;
		LuckyTotalCount_ = _1.LuckyTotalCount_;
		LuckySelectCount_ = _1.LuckySelectCount_;
		LuckyProbability_ = _1.LuckyProbability_;
		LuckyCardWeightItemList_ = _1.LuckyCardWeightItemList_.Clone();
		PackShopCoinCount_ = _1.PackShopCoinCount_;
		IconRes_ = _1.IconRes_;
		SpineRes_ = _1.SpineRes_;
		DescStrKey_ = _1.DescStrKey_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouCardPackInfo Clone()
	{
		return new ConfigDataXiyouCardPackInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataXiyouCardPackInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataXiyouCardPackInfo _1)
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
		if (!CardWeightItemList_.Equals(_1.CardWeightItemList_))
		{
			return false;
		}
		if (TotalCount != _1.TotalCount)
		{
			return false;
		}
		if (SelectCount != _1.SelectCount)
		{
			return false;
		}
		if (LuckyTotalCount != _1.LuckyTotalCount)
		{
			return false;
		}
		if (LuckySelectCount != _1.LuckySelectCount)
		{
			return false;
		}
		if (LuckyProbability != _1.LuckyProbability)
		{
			return false;
		}
		if (!LuckyCardWeightItemList_.Equals(_1.LuckyCardWeightItemList_))
		{
			return false;
		}
		if (PackShopCoinCount != _1.PackShopCoinCount)
		{
			return false;
		}
		if (IconRes != _1.IconRes)
		{
			return false;
		}
		if (SpineRes != _1.SpineRes)
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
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
		num ^= CardWeightItemList_.GetHashCode();
		if (TotalCount != 0)
		{
			num ^= TotalCount.GetHashCode();
		}
		if (SelectCount != 0)
		{
			num ^= SelectCount.GetHashCode();
		}
		if (LuckyTotalCount != 0)
		{
			num ^= LuckyTotalCount.GetHashCode();
		}
		if (LuckySelectCount != 0)
		{
			num ^= LuckySelectCount.GetHashCode();
		}
		if (LuckyProbability != 0)
		{
			num ^= LuckyProbability.GetHashCode();
		}
		num ^= LuckyCardWeightItemList_.GetHashCode();
		if (PackShopCoinCount != 0)
		{
			num ^= PackShopCoinCount.GetHashCode();
		}
		if (IconRes.Length != 0)
		{
			num ^= IconRes.GetHashCode();
		}
		if (SpineRes.Length != 0)
		{
			num ^= SpineRes.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
		CardWeightItemList_.WriteTo(_1, _repeated_CardWeightItemList_codec);
		if (TotalCount != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(TotalCount);
		}
		if (SelectCount != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(SelectCount);
		}
		if (LuckyTotalCount != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(LuckyTotalCount);
		}
		if (LuckySelectCount != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(LuckySelectCount);
		}
		if (LuckyProbability != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(LuckyProbability);
		}
		LuckyCardWeightItemList_.WriteTo(_1, _repeated_LuckyCardWeightItemList_codec);
		if (PackShopCoinCount != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(PackShopCoinCount);
		}
		if (IconRes.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(IconRes);
		}
		if (SpineRes.Length != 0)
		{
			_1.WriteRawTag(98);
			_1.WriteString(SpineRes);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(106);
			_1.WriteString(DescStrKey);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(114);
			_1.WriteString(NameStrKey);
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
		num += CardWeightItemList_.CalculateSize(_repeated_CardWeightItemList_codec);
		if (TotalCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalCount);
		}
		if (SelectCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SelectCount);
		}
		if (LuckyTotalCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LuckyTotalCount);
		}
		if (LuckySelectCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LuckySelectCount);
		}
		if (LuckyProbability != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LuckyProbability);
		}
		num += LuckyCardWeightItemList_.CalculateSize(_repeated_LuckyCardWeightItemList_codec);
		if (PackShopCoinCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PackShopCoinCount);
		}
		if (IconRes.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IconRes);
		}
		if (SpineRes.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SpineRes);
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataXiyouCardPackInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (CardWeightItemList_ == CommonFields.DefaultXiyouWeightItems)
		{
			CardWeightItemList_ = CommonFields.TempXiyouWeightItems;
			CardWeightItemList_.Add(_1.CardWeightItemList_);
			if (CardWeightItemList_.Count != 0)
			{
				CommonFields.TempXiyouWeightItems = new RepeatedField<XiyouWeightItem>();
			}
			else
			{
				CardWeightItemList_ = CommonFields.DefaultXiyouWeightItems;
			}
		}
		else
		{
			CardWeightItemList_.Add(_1.CardWeightItemList_);
		}
		if (_1.TotalCount != 0)
		{
			TotalCount = _1.TotalCount;
		}
		if (_1.SelectCount != 0)
		{
			SelectCount = _1.SelectCount;
		}
		if (_1.LuckyTotalCount != 0)
		{
			LuckyTotalCount = _1.LuckyTotalCount;
		}
		if (_1.LuckySelectCount != 0)
		{
			LuckySelectCount = _1.LuckySelectCount;
		}
		if (_1.LuckyProbability != 0)
		{
			LuckyProbability = _1.LuckyProbability;
		}
		if (LuckyCardWeightItemList_ == CommonFields.DefaultXiyouWeightItems)
		{
			LuckyCardWeightItemList_ = CommonFields.TempXiyouWeightItems;
			LuckyCardWeightItemList_.Add(_1.LuckyCardWeightItemList_);
			if (LuckyCardWeightItemList_.Count != 0)
			{
				CommonFields.TempXiyouWeightItems = new RepeatedField<XiyouWeightItem>();
			}
			else
			{
				LuckyCardWeightItemList_ = CommonFields.DefaultXiyouWeightItems;
			}
		}
		else
		{
			LuckyCardWeightItemList_.Add(_1.LuckyCardWeightItemList_);
		}
		if (_1.PackShopCoinCount != 0)
		{
			PackShopCoinCount = _1.PackShopCoinCount;
		}
		if (_1.IconRes.Length != 0)
		{
			IconRes = _1.IconRes;
		}
		if (_1.SpineRes.Length != 0)
		{
			SpineRes = _1.SpineRes;
		}
		if (_1.DescStrKey.Length != 0)
		{
			DescStrKey = _1.DescStrKey;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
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
				if (CardWeightItemList_ == CommonFields.DefaultXiyouWeightItems)
				{
					CardWeightItemList_ = CommonFields.TempXiyouWeightItems;
					CardWeightItemList_.AddEntriesFrom(_1, _repeated_CardWeightItemList_codec);
					if (CardWeightItemList_.Count != 0)
					{
						CommonFields.TempXiyouWeightItems = new RepeatedField<XiyouWeightItem>();
					}
					else
					{
						CardWeightItemList_ = CommonFields.DefaultXiyouWeightItems;
					}
				}
				else
				{
					CardWeightItemList_.AddEntriesFrom(_1, _repeated_CardWeightItemList_codec);
				}
				break;
			case 32u:
				TotalCount = _1.ReadInt32();
				break;
			case 40u:
				SelectCount = _1.ReadInt32();
				break;
			case 48u:
				LuckyTotalCount = _1.ReadInt32();
				break;
			case 56u:
				LuckySelectCount = _1.ReadInt32();
				break;
			case 64u:
				LuckyProbability = _1.ReadInt32();
				break;
			case 74u:
				if (LuckyCardWeightItemList_ == CommonFields.DefaultXiyouWeightItems)
				{
					LuckyCardWeightItemList_ = CommonFields.TempXiyouWeightItems;
					LuckyCardWeightItemList_.AddEntriesFrom(_1, _repeated_LuckyCardWeightItemList_codec);
					if (LuckyCardWeightItemList_.Count != 0)
					{
						CommonFields.TempXiyouWeightItems = new RepeatedField<XiyouWeightItem>();
					}
					else
					{
						LuckyCardWeightItemList_ = CommonFields.DefaultXiyouWeightItems;
					}
				}
				else
				{
					LuckyCardWeightItemList_.AddEntriesFrom(_1, _repeated_LuckyCardWeightItemList_codec);
				}
				break;
			case 80u:
				PackShopCoinCount = _1.ReadInt32();
				break;
			case 90u:
				IconRes = string.Intern(_1.ReadString());
				break;
			case 98u:
				SpineRes = string.Intern(_1.ReadString());
				break;
			case 106u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			case 114u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
