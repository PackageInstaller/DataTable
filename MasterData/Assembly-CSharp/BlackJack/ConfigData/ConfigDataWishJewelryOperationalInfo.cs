using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataWishJewelryOperationalInfo : IMessage<ConfigDataWishJewelryOperationalInfo>, IMessage, IEquatable<ConfigDataWishJewelryOperationalInfo>, IDeepCloneable<ConfigDataWishJewelryOperationalInfo>
{
	private static readonly MessageParser<ConfigDataWishJewelryOperationalInfo> _parser = new MessageParser<ConfigDataWishJewelryOperationalInfo>(() => new ConfigDataWishJewelryOperationalInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int PoolIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_PoolIds_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> PoolIds_ = CommonFields.DefaultInts;

	public const int ExtSelectTimeMaxFieldNumber = 4;

	private int ExtSelectTimeMax_;

	public const int SingleExtConsumeItemsFieldNumber = 5;

	private static readonly FieldCodec<ItemInfo> _repeated_SingleExtConsumeItems_codec = FieldCodec.ForMessage(42u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> SingleExtConsumeItems_ = CommonFields.DefaultItemInfos;

	public const int GiftItemsFieldNumber = 6;

	private static readonly FieldCodec<ItemInfo> _repeated_GiftItems_codec = FieldCodec.ForMessage(50u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> GiftItems_ = CommonFields.DefaultItemInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataWishJewelryOperationalInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataWishJewelryOperationalInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> PoolIds => PoolIds_;

	[DebuggerNonUserCode]
	public int ExtSelectTimeMax
	{
		get
		{
			return ExtSelectTimeMax_;
		}
		set
		{
			ExtSelectTimeMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> SingleExtConsumeItems => SingleExtConsumeItems_;

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> GiftItems => GiftItems_;

	[DebuggerNonUserCode]
	public ConfigDataWishJewelryOperationalInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataWishJewelryOperationalInfo(ConfigDataWishJewelryOperationalInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		PoolIds_ = p1.PoolIds_.Clone();
		ExtSelectTimeMax_ = p1.ExtSelectTimeMax_;
		SingleExtConsumeItems_ = p1.SingleExtConsumeItems_.Clone();
		GiftItems_ = p1.GiftItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataWishJewelryOperationalInfo Clone()
	{
		return new ConfigDataWishJewelryOperationalInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataWishJewelryOperationalInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataWishJewelryOperationalInfo p1)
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
		if (!PoolIds_.Equals(p1.PoolIds_))
		{
			return false;
		}
		if (ExtSelectTimeMax != p1.ExtSelectTimeMax)
		{
			return false;
		}
		if (!SingleExtConsumeItems_.Equals(p1.SingleExtConsumeItems_))
		{
			return false;
		}
		if (!GiftItems_.Equals(p1.GiftItems_))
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
		num ^= PoolIds_.GetHashCode();
		if (ExtSelectTimeMax != 0)
		{
			num ^= ExtSelectTimeMax.GetHashCode();
		}
		num ^= SingleExtConsumeItems_.GetHashCode();
		num ^= GiftItems_.GetHashCode();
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
		PoolIds_.WriteTo(p1, _repeated_PoolIds_codec);
		if (ExtSelectTimeMax != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(ExtSelectTimeMax);
		}
		SingleExtConsumeItems_.WriteTo(p1, _repeated_SingleExtConsumeItems_codec);
		GiftItems_.WriteTo(p1, _repeated_GiftItems_codec);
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
		num += PoolIds_.CalculateSize(_repeated_PoolIds_codec);
		if (ExtSelectTimeMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExtSelectTimeMax);
		}
		num += SingleExtConsumeItems_.CalculateSize(_repeated_SingleExtConsumeItems_codec);
		num += GiftItems_.CalculateSize(_repeated_GiftItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataWishJewelryOperationalInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (PoolIds_ == CommonFields.DefaultInts)
		{
			PoolIds_ = CommonFields.TempInts;
			PoolIds_.Add(p1.PoolIds_);
			if (PoolIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				PoolIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			PoolIds_.Add(p1.PoolIds_);
		}
		if (p1.ExtSelectTimeMax != 0)
		{
			ExtSelectTimeMax = p1.ExtSelectTimeMax;
		}
		if (SingleExtConsumeItems_ == CommonFields.DefaultItemInfos)
		{
			SingleExtConsumeItems_ = CommonFields.TempItemInfos;
			SingleExtConsumeItems_.Add(p1.SingleExtConsumeItems_);
			if (SingleExtConsumeItems_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				SingleExtConsumeItems_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			SingleExtConsumeItems_.Add(p1.SingleExtConsumeItems_);
		}
		if (GiftItems_ == CommonFields.DefaultItemInfos)
		{
			GiftItems_ = CommonFields.TempItemInfos;
			GiftItems_.Add(p1.GiftItems_);
			if (GiftItems_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				GiftItems_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			GiftItems_.Add(p1.GiftItems_);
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
			case 26u:
				if (PoolIds_ == CommonFields.DefaultInts)
				{
					PoolIds_ = CommonFields.TempInts;
					PoolIds_.AddEntriesFrom(p1, _repeated_PoolIds_codec);
					if (PoolIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						PoolIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					PoolIds_.AddEntriesFrom(p1, _repeated_PoolIds_codec);
				}
				break;
			case 32u:
				ExtSelectTimeMax = p1.ReadInt32();
				break;
			case 42u:
				if (SingleExtConsumeItems_ == CommonFields.DefaultItemInfos)
				{
					SingleExtConsumeItems_ = CommonFields.TempItemInfos;
					SingleExtConsumeItems_.AddEntriesFrom(p1, _repeated_SingleExtConsumeItems_codec);
					if (SingleExtConsumeItems_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						SingleExtConsumeItems_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					SingleExtConsumeItems_.AddEntriesFrom(p1, _repeated_SingleExtConsumeItems_codec);
				}
				break;
			case 50u:
				if (GiftItems_ == CommonFields.DefaultItemInfos)
				{
					GiftItems_ = CommonFields.TempItemInfos;
					GiftItems_.AddEntriesFrom(p1, _repeated_GiftItems_codec);
					if (GiftItems_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						GiftItems_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					GiftItems_.AddEntriesFrom(p1, _repeated_GiftItems_codec);
				}
				break;
			}
		}
	}
}
