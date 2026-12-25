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
	public ConfigDataStarCrystalCondense(ConfigDataStarCrystalCondense p1)
		: this()
	{
		ID_ = p1.ID_;
		SlotType_ = p1.SlotType_;
		ConsumeItemID_ = p1.ConsumeItemID_;
		NeedItems_ = p1.NeedItems_.Clone();
		RandomPool_ = p1.RandomPool_.Clone();
		SparkleAdd_ = p1.SparkleAdd_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataStarCrystalCondense Clone()
	{
		return new ConfigDataStarCrystalCondense(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataStarCrystalCondense);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataStarCrystalCondense p1)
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
		if (SlotType != p1.SlotType)
		{
			return false;
		}
		if (ConsumeItemID != p1.ConsumeItemID)
		{
			return false;
		}
		if (!NeedItems_.Equals(p1.NeedItems_))
		{
			return false;
		}
		if (!RandomPool_.Equals(p1.RandomPool_))
		{
			return false;
		}
		if (SparkleAdd != p1.SparkleAdd)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (SlotType != StarCrystalSlotType.StarCrystalSlotType_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)SlotType);
		}
		if (ConsumeItemID != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(ConsumeItemID);
		}
		NeedItems_.WriteTo(p1, _repeated_NeedItems_codec);
		RandomPool_.WriteTo(p1, _repeated_RandomPool_codec);
		if (SparkleAdd != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(SparkleAdd);
		}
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
	public void MergeFrom(ConfigDataStarCrystalCondense p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.SlotType != StarCrystalSlotType.StarCrystalSlotType_None)
		{
			SlotType = p1.SlotType;
		}
		if (p1.ConsumeItemID != 0)
		{
			ConsumeItemID = p1.ConsumeItemID;
		}
		if (NeedItems_ == CommonFields.DefaultItemInfos)
		{
			NeedItems_ = CommonFields.TempItemInfos;
			NeedItems_.Add(p1.NeedItems_);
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
			NeedItems_.Add(p1.NeedItems_);
		}
		if (RandomPool_ == CommonFields.DefaultStarCrystalWeights)
		{
			RandomPool_ = CommonFields.TempStarCrystalWeights;
			RandomPool_.Add(p1.RandomPool_);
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
			RandomPool_.Add(p1.RandomPool_);
		}
		if (p1.SparkleAdd != 0)
		{
			SparkleAdd = p1.SparkleAdd;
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
				SlotType_ = (StarCrystalSlotType)p1.ReadEnum();
				break;
			case 32u:
				ConsumeItemID = p1.ReadInt32();
				break;
			case 42u:
				if (NeedItems_ == CommonFields.DefaultItemInfos)
				{
					NeedItems_ = CommonFields.TempItemInfos;
					NeedItems_.AddEntriesFrom(p1, _repeated_NeedItems_codec);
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
					NeedItems_.AddEntriesFrom(p1, _repeated_NeedItems_codec);
				}
				break;
			case 50u:
				if (RandomPool_ == CommonFields.DefaultStarCrystalWeights)
				{
					RandomPool_ = CommonFields.TempStarCrystalWeights;
					RandomPool_.AddEntriesFrom(p1, _repeated_RandomPool_codec);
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
					RandomPool_.AddEntriesFrom(p1, _repeated_RandomPool_codec);
				}
				break;
			case 56u:
				SparkleAdd = p1.ReadInt32();
				break;
			}
		}
	}
}
