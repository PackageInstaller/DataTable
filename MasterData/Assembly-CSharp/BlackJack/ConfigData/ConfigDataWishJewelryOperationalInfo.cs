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
	public ConfigDataWishJewelryOperationalInfo(ConfigDataWishJewelryOperationalInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		PoolIds_ = _1.PoolIds_.Clone();
		ExtSelectTimeMax_ = _1.ExtSelectTimeMax_;
		SingleExtConsumeItems_ = _1.SingleExtConsumeItems_.Clone();
		GiftItems_ = _1.GiftItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataWishJewelryOperationalInfo Clone()
	{
		return new ConfigDataWishJewelryOperationalInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataWishJewelryOperationalInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataWishJewelryOperationalInfo _1)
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
		if (!PoolIds_.Equals(_1.PoolIds_))
		{
			return false;
		}
		if (ExtSelectTimeMax != _1.ExtSelectTimeMax)
		{
			return false;
		}
		if (!SingleExtConsumeItems_.Equals(_1.SingleExtConsumeItems_))
		{
			return false;
		}
		if (!GiftItems_.Equals(_1.GiftItems_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		PoolIds_.WriteTo(_1, _repeated_PoolIds_codec);
		if (ExtSelectTimeMax != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(ExtSelectTimeMax);
		}
		SingleExtConsumeItems_.WriteTo(_1, _repeated_SingleExtConsumeItems_codec);
		GiftItems_.WriteTo(_1, _repeated_GiftItems_codec);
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
	public void MergeFrom(ConfigDataWishJewelryOperationalInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (PoolIds_ == CommonFields.DefaultInts)
		{
			PoolIds_ = CommonFields.TempInts;
			PoolIds_.Add(_1.PoolIds_);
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
			PoolIds_.Add(_1.PoolIds_);
		}
		if (_1.ExtSelectTimeMax != 0)
		{
			ExtSelectTimeMax = _1.ExtSelectTimeMax;
		}
		if (SingleExtConsumeItems_ == CommonFields.DefaultItemInfos)
		{
			SingleExtConsumeItems_ = CommonFields.TempItemInfos;
			SingleExtConsumeItems_.Add(_1.SingleExtConsumeItems_);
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
			SingleExtConsumeItems_.Add(_1.SingleExtConsumeItems_);
		}
		if (GiftItems_ == CommonFields.DefaultItemInfos)
		{
			GiftItems_ = CommonFields.TempItemInfos;
			GiftItems_.Add(_1.GiftItems_);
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
			GiftItems_.Add(_1.GiftItems_);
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
			case 26u:
				if (PoolIds_ == CommonFields.DefaultInts)
				{
					PoolIds_ = CommonFields.TempInts;
					PoolIds_.AddEntriesFrom(_1, _repeated_PoolIds_codec);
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
					PoolIds_.AddEntriesFrom(_1, _repeated_PoolIds_codec);
				}
				break;
			case 32u:
				ExtSelectTimeMax = _1.ReadInt32();
				break;
			case 42u:
				if (SingleExtConsumeItems_ == CommonFields.DefaultItemInfos)
				{
					SingleExtConsumeItems_ = CommonFields.TempItemInfos;
					SingleExtConsumeItems_.AddEntriesFrom(_1, _repeated_SingleExtConsumeItems_codec);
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
					SingleExtConsumeItems_.AddEntriesFrom(_1, _repeated_SingleExtConsumeItems_codec);
				}
				break;
			case 50u:
				if (GiftItems_ == CommonFields.DefaultItemInfos)
				{
					GiftItems_ = CommonFields.TempItemInfos;
					GiftItems_.AddEntriesFrom(_1, _repeated_GiftItems_codec);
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
					GiftItems_.AddEntriesFrom(_1, _repeated_GiftItems_codec);
				}
				break;
			}
		}
	}
}
