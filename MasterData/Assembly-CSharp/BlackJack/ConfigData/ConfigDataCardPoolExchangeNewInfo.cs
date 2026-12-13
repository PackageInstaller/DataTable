using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCardPoolExchangeNewInfo : IMessage<ConfigDataCardPoolExchangeNewInfo>, IMessage, IEquatable<ConfigDataCardPoolExchangeNewInfo>, IDeepCloneable<ConfigDataCardPoolExchangeNewInfo>
{
	private static readonly MessageParser<ConfigDataCardPoolExchangeNewInfo> _parser = new MessageParser<ConfigDataCardPoolExchangeNewInfo>(() => new ConfigDataCardPoolExchangeNewInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CardPoolIdFieldNumber = 3;

	private int CardPoolId_;

	public const int ExchangeItemIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_ExchangeItemIds_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> ExchangeItemIds_ = CommonFields.DefaultInts;

	public const int ItemNumFieldNumber = 5;

	private int ItemNum_;

	public const int IsStarFullFieldNumber = 6;

	private bool IsStarFull_;

	public const int ExchangeTimesFieldNumber = 7;

	private int ExchangeTimes_;

	public const int OtherConsumeItemsFieldNumber = 8;

	private static readonly FieldCodec<ItemInfo> _repeated_OtherConsumeItems_codec = FieldCodec.ForMessage(66u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> OtherConsumeItems_ = CommonFields.DefaultItemInfos;

	public const int OtherGiveItemsFieldNumber = 9;

	private static readonly FieldCodec<ItemInfo> _repeated_OtherGiveItems_codec = FieldCodec.ForMessage(74u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> OtherGiveItems_ = CommonFields.DefaultItemInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCardPoolExchangeNewInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCardPoolExchangeNewInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int CardPoolId
	{
		get
		{
			return CardPoolId_;
		}
		set
		{
			CardPoolId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ExchangeItemIds => ExchangeItemIds_;

	[DebuggerNonUserCode]
	public int ItemNum
	{
		get
		{
			return ItemNum_;
		}
		set
		{
			ItemNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsStarFull
	{
		get
		{
			return IsStarFull_;
		}
		set
		{
			IsStarFull_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ExchangeTimes
	{
		get
		{
			return ExchangeTimes_;
		}
		set
		{
			ExchangeTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> OtherConsumeItems => OtherConsumeItems_;

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> OtherGiveItems => OtherGiveItems_;

	[DebuggerNonUserCode]
	public ConfigDataCardPoolExchangeNewInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCardPoolExchangeNewInfo(ConfigDataCardPoolExchangeNewInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		CardPoolId_ = _1.CardPoolId_;
		ExchangeItemIds_ = _1.ExchangeItemIds_.Clone();
		ItemNum_ = _1.ItemNum_;
		IsStarFull_ = _1.IsStarFull_;
		ExchangeTimes_ = _1.ExchangeTimes_;
		OtherConsumeItems_ = _1.OtherConsumeItems_.Clone();
		OtherGiveItems_ = _1.OtherGiveItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCardPoolExchangeNewInfo Clone()
	{
		return new ConfigDataCardPoolExchangeNewInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCardPoolExchangeNewInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCardPoolExchangeNewInfo _1)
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
		if (CardPoolId != _1.CardPoolId)
		{
			return false;
		}
		if (!ExchangeItemIds_.Equals(_1.ExchangeItemIds_))
		{
			return false;
		}
		if (ItemNum != _1.ItemNum)
		{
			return false;
		}
		if (IsStarFull != _1.IsStarFull)
		{
			return false;
		}
		if (ExchangeTimes != _1.ExchangeTimes)
		{
			return false;
		}
		if (!OtherConsumeItems_.Equals(_1.OtherConsumeItems_))
		{
			return false;
		}
		if (!OtherGiveItems_.Equals(_1.OtherGiveItems_))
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
		if (CardPoolId != 0)
		{
			num ^= CardPoolId.GetHashCode();
		}
		num ^= ExchangeItemIds_.GetHashCode();
		if (ItemNum != 0)
		{
			num ^= ItemNum.GetHashCode();
		}
		if (IsStarFull)
		{
			num ^= IsStarFull.GetHashCode();
		}
		if (ExchangeTimes != 0)
		{
			num ^= ExchangeTimes.GetHashCode();
		}
		num ^= OtherConsumeItems_.GetHashCode();
		num ^= OtherGiveItems_.GetHashCode();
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
		if (CardPoolId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(CardPoolId);
		}
		ExchangeItemIds_.WriteTo(_1, _repeated_ExchangeItemIds_codec);
		if (ItemNum != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(ItemNum);
		}
		if (IsStarFull)
		{
			_1.WriteRawTag(48);
			_1.WriteBool(IsStarFull);
		}
		if (ExchangeTimes != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(ExchangeTimes);
		}
		OtherConsumeItems_.WriteTo(_1, _repeated_OtherConsumeItems_codec);
		OtherGiveItems_.WriteTo(_1, _repeated_OtherGiveItems_codec);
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
		if (CardPoolId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardPoolId);
		}
		num += ExchangeItemIds_.CalculateSize(_repeated_ExchangeItemIds_codec);
		if (ItemNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemNum);
		}
		if (IsStarFull)
		{
			num += 2;
		}
		if (ExchangeTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExchangeTimes);
		}
		num += OtherConsumeItems_.CalculateSize(_repeated_OtherConsumeItems_codec);
		num += OtherGiveItems_.CalculateSize(_repeated_OtherGiveItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCardPoolExchangeNewInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.CardPoolId != 0)
		{
			CardPoolId = _1.CardPoolId;
		}
		if (ExchangeItemIds_ == CommonFields.DefaultInts)
		{
			ExchangeItemIds_ = CommonFields.TempInts;
			ExchangeItemIds_.Add(_1.ExchangeItemIds_);
			if (ExchangeItemIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ExchangeItemIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ExchangeItemIds_.Add(_1.ExchangeItemIds_);
		}
		if (_1.ItemNum != 0)
		{
			ItemNum = _1.ItemNum;
		}
		if (_1.IsStarFull)
		{
			IsStarFull = _1.IsStarFull;
		}
		if (_1.ExchangeTimes != 0)
		{
			ExchangeTimes = _1.ExchangeTimes;
		}
		if (OtherConsumeItems_ == CommonFields.DefaultItemInfos)
		{
			OtherConsumeItems_ = CommonFields.TempItemInfos;
			OtherConsumeItems_.Add(_1.OtherConsumeItems_);
			if (OtherConsumeItems_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				OtherConsumeItems_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			OtherConsumeItems_.Add(_1.OtherConsumeItems_);
		}
		if (OtherGiveItems_ == CommonFields.DefaultItemInfos)
		{
			OtherGiveItems_ = CommonFields.TempItemInfos;
			OtherGiveItems_.Add(_1.OtherGiveItems_);
			if (OtherGiveItems_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				OtherGiveItems_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			OtherGiveItems_.Add(_1.OtherGiveItems_);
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
				CardPoolId = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (ExchangeItemIds_ == CommonFields.DefaultInts)
				{
					ExchangeItemIds_ = CommonFields.TempInts;
					ExchangeItemIds_.AddEntriesFrom(_1, _repeated_ExchangeItemIds_codec);
					if (ExchangeItemIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ExchangeItemIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ExchangeItemIds_.AddEntriesFrom(_1, _repeated_ExchangeItemIds_codec);
				}
				break;
			case 40u:
				ItemNum = _1.ReadInt32();
				break;
			case 48u:
				IsStarFull = _1.ReadBool();
				break;
			case 56u:
				ExchangeTimes = _1.ReadInt32();
				break;
			case 66u:
				if (OtherConsumeItems_ == CommonFields.DefaultItemInfos)
				{
					OtherConsumeItems_ = CommonFields.TempItemInfos;
					OtherConsumeItems_.AddEntriesFrom(_1, _repeated_OtherConsumeItems_codec);
					if (OtherConsumeItems_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						OtherConsumeItems_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					OtherConsumeItems_.AddEntriesFrom(_1, _repeated_OtherConsumeItems_codec);
				}
				break;
			case 74u:
				if (OtherGiveItems_ == CommonFields.DefaultItemInfos)
				{
					OtherGiveItems_ = CommonFields.TempItemInfos;
					OtherGiveItems_.AddEntriesFrom(_1, _repeated_OtherGiveItems_codec);
					if (OtherGiveItems_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						OtherGiveItems_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					OtherGiveItems_.AddEntriesFrom(_1, _repeated_OtherGiveItems_codec);
				}
				break;
			}
		}
	}
}
