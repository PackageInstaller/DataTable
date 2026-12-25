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
	public ConfigDataCardPoolExchangeNewInfo(ConfigDataCardPoolExchangeNewInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CardPoolId_ = p1.CardPoolId_;
		ExchangeItemIds_ = p1.ExchangeItemIds_.Clone();
		ItemNum_ = p1.ItemNum_;
		IsStarFull_ = p1.IsStarFull_;
		ExchangeTimes_ = p1.ExchangeTimes_;
		OtherConsumeItems_ = p1.OtherConsumeItems_.Clone();
		OtherGiveItems_ = p1.OtherGiveItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCardPoolExchangeNewInfo Clone()
	{
		return new ConfigDataCardPoolExchangeNewInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCardPoolExchangeNewInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCardPoolExchangeNewInfo p1)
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
		if (CardPoolId != p1.CardPoolId)
		{
			return false;
		}
		if (!ExchangeItemIds_.Equals(p1.ExchangeItemIds_))
		{
			return false;
		}
		if (ItemNum != p1.ItemNum)
		{
			return false;
		}
		if (IsStarFull != p1.IsStarFull)
		{
			return false;
		}
		if (ExchangeTimes != p1.ExchangeTimes)
		{
			return false;
		}
		if (!OtherConsumeItems_.Equals(p1.OtherConsumeItems_))
		{
			return false;
		}
		if (!OtherGiveItems_.Equals(p1.OtherGiveItems_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (CardPoolId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CardPoolId);
		}
		ExchangeItemIds_.WriteTo(p1, _repeated_ExchangeItemIds_codec);
		if (ItemNum != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(ItemNum);
		}
		if (IsStarFull)
		{
			p1.WriteRawTag(48);
			p1.WriteBool(IsStarFull);
		}
		if (ExchangeTimes != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(ExchangeTimes);
		}
		OtherConsumeItems_.WriteTo(p1, _repeated_OtherConsumeItems_codec);
		OtherGiveItems_.WriteTo(p1, _repeated_OtherGiveItems_codec);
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
	public void MergeFrom(ConfigDataCardPoolExchangeNewInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.CardPoolId != 0)
		{
			CardPoolId = p1.CardPoolId;
		}
		if (ExchangeItemIds_ == CommonFields.DefaultInts)
		{
			ExchangeItemIds_ = CommonFields.TempInts;
			ExchangeItemIds_.Add(p1.ExchangeItemIds_);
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
			ExchangeItemIds_.Add(p1.ExchangeItemIds_);
		}
		if (p1.ItemNum != 0)
		{
			ItemNum = p1.ItemNum;
		}
		if (p1.IsStarFull)
		{
			IsStarFull = p1.IsStarFull;
		}
		if (p1.ExchangeTimes != 0)
		{
			ExchangeTimes = p1.ExchangeTimes;
		}
		if (OtherConsumeItems_ == CommonFields.DefaultItemInfos)
		{
			OtherConsumeItems_ = CommonFields.TempItemInfos;
			OtherConsumeItems_.Add(p1.OtherConsumeItems_);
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
			OtherConsumeItems_.Add(p1.OtherConsumeItems_);
		}
		if (OtherGiveItems_ == CommonFields.DefaultItemInfos)
		{
			OtherGiveItems_ = CommonFields.TempItemInfos;
			OtherGiveItems_.Add(p1.OtherGiveItems_);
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
			OtherGiveItems_.Add(p1.OtherGiveItems_);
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
				CardPoolId = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (ExchangeItemIds_ == CommonFields.DefaultInts)
				{
					ExchangeItemIds_ = CommonFields.TempInts;
					ExchangeItemIds_.AddEntriesFrom(p1, _repeated_ExchangeItemIds_codec);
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
					ExchangeItemIds_.AddEntriesFrom(p1, _repeated_ExchangeItemIds_codec);
				}
				break;
			case 40u:
				ItemNum = p1.ReadInt32();
				break;
			case 48u:
				IsStarFull = p1.ReadBool();
				break;
			case 56u:
				ExchangeTimes = p1.ReadInt32();
				break;
			case 66u:
				if (OtherConsumeItems_ == CommonFields.DefaultItemInfos)
				{
					OtherConsumeItems_ = CommonFields.TempItemInfos;
					OtherConsumeItems_.AddEntriesFrom(p1, _repeated_OtherConsumeItems_codec);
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
					OtherConsumeItems_.AddEntriesFrom(p1, _repeated_OtherConsumeItems_codec);
				}
				break;
			case 74u:
				if (OtherGiveItems_ == CommonFields.DefaultItemInfos)
				{
					OtherGiveItems_ = CommonFields.TempItemInfos;
					OtherGiveItems_.AddEntriesFrom(p1, _repeated_OtherGiveItems_codec);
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
					OtherGiveItems_.AddEntriesFrom(p1, _repeated_OtherGiveItems_codec);
				}
				break;
			}
		}
	}
}
