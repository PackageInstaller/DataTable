using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataStarCrystalCondense : IMessage<ConfigDataStarCrystalCondense>, IMessage, IEquatable<ConfigDataStarCrystalCondense>, IDeepCloneable<ConfigDataStarCrystalCondense>
{
	private static readonly MessageParser<ConfigDataStarCrystalCondense> _parser = new MessageParser<ConfigDataStarCrystalCondense>(() => new ConfigDataStarCrystalCondense());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SlotTypeFieldNumber = 3;

	private StarCrystalSlotType SlotType_;

	public const int ConsumeItemIDFieldNumber = 4;

	private int ConsumeItemID_;

	public const int NeedItemsFieldNumber = 5;

	private static readonly FieldCodec<ItemInfo> _repeated_NeedItems_codec = FieldCodec.ForMessage(42u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> NeedItems_ = CommonFields.DefaultItemInfos;

	public const int RandomPoolFieldNumber = 6;

	private static readonly FieldCodec<StarCrystalWeight> _repeated_RandomPool_codec = FieldCodec.ForMessage(50u, StarCrystalWeight.Parser);

	private RepeatedField<StarCrystalWeight> RandomPool_ = CommonFields.DefaultStarCrystalWeights;

	public const int SparkleAddFieldNumber = 7;

	private int SparkleAdd_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataStarCrystalCondense> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataStarCrystalCondenseReflection.Descriptor.MessageTypes.get_Item(0);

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
	public StarCrystalSlotType SlotType
	{
		get
		{
			return SlotType_;
		}
		set
		{
			SlotType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ConsumeItemID
	{
		get
		{
			return ConsumeItemID_;
		}
		set
		{
			ConsumeItemID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> NeedItems => NeedItems_;

	[DebuggerNonUserCode]
	public RepeatedField<StarCrystalWeight> RandomPool => RandomPool_;

	[DebuggerNonUserCode]
	public int SparkleAdd
	{
		get
		{
			return SparkleAdd_;
		}
		set
		{
			SparkleAdd_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataStarCrystalCondense()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataStarCrystalCondense(ConfigDataStarCrystalCondense _1)
		: this()
	{
		ID_ = _1.ID_;
		SlotType_ = _1.SlotType_;
		ConsumeItemID_ = _1.ConsumeItemID_;
		NeedItems_ = _1.NeedItems_.Clone();
		RandomPool_ = _1.RandomPool_.Clone();
		SparkleAdd_ = _1.SparkleAdd_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataStarCrystalCondense Clone()
	{
		return new ConfigDataStarCrystalCondense(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataStarCrystalCondense);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataStarCrystalCondense _1)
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
		if (SlotType != _1.SlotType)
		{
			return false;
		}
		if (ConsumeItemID != _1.ConsumeItemID)
		{
			return false;
		}
		if (!NeedItems_.Equals(_1.NeedItems_))
		{
			return false;
		}
		if (!RandomPool_.Equals(_1.RandomPool_))
		{
			return false;
		}
		if (SparkleAdd != _1.SparkleAdd)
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
		if (SlotType != StarCrystalSlotType.StarCrystalSlotType_None)
		{
			num ^= SlotType.GetHashCode();
		}
		if (ConsumeItemID != 0)
		{
			num ^= ConsumeItemID.GetHashCode();
		}
		num ^= NeedItems_.GetHashCode();
		num ^= RandomPool_.GetHashCode();
		if (SparkleAdd != 0)
		{
			num ^= SparkleAdd.GetHashCode();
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
		if (SlotType != StarCrystalSlotType.StarCrystalSlotType_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)SlotType);
		}
		if (ConsumeItemID != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(ConsumeItemID);
		}
		NeedItems_.WriteTo(_1, _repeated_NeedItems_codec);
		RandomPool_.WriteTo(_1, _repeated_RandomPool_codec);
		if (SparkleAdd != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(SparkleAdd);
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
		if (SlotType != StarCrystalSlotType.StarCrystalSlotType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)SlotType);
		}
		if (ConsumeItemID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConsumeItemID);
		}
		num += NeedItems_.CalculateSize(_repeated_NeedItems_codec);
		num += RandomPool_.CalculateSize(_repeated_RandomPool_codec);
		if (SparkleAdd != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SparkleAdd);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataStarCrystalCondense _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.SlotType != StarCrystalSlotType.StarCrystalSlotType_None)
		{
			SlotType = _1.SlotType;
		}
		if (_1.ConsumeItemID != 0)
		{
			ConsumeItemID = _1.ConsumeItemID;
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
		if (RandomPool_ == CommonFields.DefaultStarCrystalWeights)
		{
			RandomPool_ = CommonFields.TempStarCrystalWeights;
			RandomPool_.Add(_1.RandomPool_);
			if (RandomPool_.Count != 0)
			{
				CommonFields.TempStarCrystalWeights = new RepeatedField<StarCrystalWeight>();
			}
			else
			{
				RandomPool_ = CommonFields.DefaultStarCrystalWeights;
			}
		}
		else
		{
			RandomPool_.Add(_1.RandomPool_);
		}
		if (_1.SparkleAdd != 0)
		{
			SparkleAdd = _1.SparkleAdd;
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
				SlotType_ = (StarCrystalSlotType)_1.ReadEnum();
				break;
			case 32u:
				ConsumeItemID = _1.ReadInt32();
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
			case 50u:
				if (RandomPool_ == CommonFields.DefaultStarCrystalWeights)
				{
					RandomPool_ = CommonFields.TempStarCrystalWeights;
					RandomPool_.AddEntriesFrom(_1, _repeated_RandomPool_codec);
					if (RandomPool_.Count != 0)
					{
						CommonFields.TempStarCrystalWeights = new RepeatedField<StarCrystalWeight>();
					}
					else
					{
						RandomPool_ = CommonFields.DefaultStarCrystalWeights;
					}
				}
				else
				{
					RandomPool_.AddEntriesFrom(_1, _repeated_RandomPool_codec);
				}
				break;
			case 56u:
				SparkleAdd = _1.ReadInt32();
				break;
			}
		}
	}
}
