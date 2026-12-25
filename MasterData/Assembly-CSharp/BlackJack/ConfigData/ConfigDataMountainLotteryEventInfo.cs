using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataMountainLotteryEventInfo : IMessage<ConfigDataMountainLotteryEventInfo>, IMessage, IEquatable<ConfigDataMountainLotteryEventInfo>, IDeepCloneable<ConfigDataMountainLotteryEventInfo>
{
	private static readonly MessageParser<ConfigDataMountainLotteryEventInfo> _parser = new MessageParser<ConfigDataMountainLotteryEventInfo>(() => new ConfigDataMountainLotteryEventInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int PriceFieldNumber = 3;

	private static readonly FieldCodec<ItemInfo> _repeated_Price_codec = FieldCodec.ForMessage(26u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> Price_ = CommonFields.DefaultItemInfos;

	public const int PrizeFieldNumber = 4;

	private int Prize_;

	public const int WeightFieldNumber = 5;

	private int Weight_;

	public const int GroupFieldNumber = 6;

	private int Group_;

	public const int ModelIdFieldNumber = 7;

	private int ModelId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataMountainLotteryEventInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataMountainLotteryEventInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<ItemInfo> Price => Price_;

	[DebuggerNonUserCode]
	public int Prize
	{
		get
		{
			return Prize_;
		}
		set
		{
			Prize_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Weight
	{
		get
		{
			return Weight_;
		}
		set
		{
			Weight_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Group
	{
		get
		{
			return Group_;
		}
		set
		{
			Group_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ModelId
	{
		get
		{
			return ModelId_;
		}
		set
		{
			ModelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataMountainLotteryEventInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMountainLotteryEventInfo(ConfigDataMountainLotteryEventInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Price_ = p1.Price_.Clone();
		Prize_ = p1.Prize_;
		Weight_ = p1.Weight_;
		Group_ = p1.Group_;
		ModelId_ = p1.ModelId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMountainLotteryEventInfo Clone()
	{
		return new ConfigDataMountainLotteryEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataMountainLotteryEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMountainLotteryEventInfo p1)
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
		if (!Price_.Equals(p1.Price_))
		{
			return false;
		}
		if (Prize != p1.Prize)
		{
			return false;
		}
		if (Weight != p1.Weight)
		{
			return false;
		}
		if (Group != p1.Group)
		{
			return false;
		}
		if (ModelId != p1.ModelId)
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
		num ^= Price_.GetHashCode();
		if (Prize != 0)
		{
			num ^= Prize.GetHashCode();
		}
		if (Weight != 0)
		{
			num ^= Weight.GetHashCode();
		}
		if (Group != 0)
		{
			num ^= Group.GetHashCode();
		}
		if (ModelId != 0)
		{
			num ^= ModelId.GetHashCode();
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
		Price_.WriteTo(p1, _repeated_Price_codec);
		if (Prize != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Prize);
		}
		if (Weight != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Weight);
		}
		if (Group != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(Group);
		}
		if (ModelId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(ModelId);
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
		num += Price_.CalculateSize(_repeated_Price_codec);
		if (Prize != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Prize);
		}
		if (Weight != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Weight);
		}
		if (Group != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Group);
		}
		if (ModelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ModelId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataMountainLotteryEventInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (Price_ == CommonFields.DefaultItemInfos)
		{
			Price_ = CommonFields.TempItemInfos;
			Price_.Add(p1.Price_);
			if (Price_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				Price_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			Price_.Add(p1.Price_);
		}
		if (p1.Prize != 0)
		{
			Prize = p1.Prize;
		}
		if (p1.Weight != 0)
		{
			Weight = p1.Weight;
		}
		if (p1.Group != 0)
		{
			Group = p1.Group;
		}
		if (p1.ModelId != 0)
		{
			ModelId = p1.ModelId;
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
			case 26u:
				if (Price_ == CommonFields.DefaultItemInfos)
				{
					Price_ = CommonFields.TempItemInfos;
					Price_.AddEntriesFrom(p1, _repeated_Price_codec);
					if (Price_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						Price_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					Price_.AddEntriesFrom(p1, _repeated_Price_codec);
				}
				break;
			case 32u:
				Prize = p1.ReadInt32();
				break;
			case 40u:
				Weight = p1.ReadInt32();
				break;
			case 48u:
				Group = p1.ReadInt32();
				break;
			case 56u:
				ModelId = p1.ReadInt32();
				break;
			}
		}
	}
}
