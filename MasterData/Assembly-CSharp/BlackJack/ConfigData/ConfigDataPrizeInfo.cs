using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataPrizeInfo : IMessage<ConfigDataPrizeInfo>, IMessage, IEquatable<ConfigDataPrizeInfo>, IDeepCloneable<ConfigDataPrizeInfo>
{
	private static readonly MessageParser<ConfigDataPrizeInfo> _parser = new MessageParser<ConfigDataPrizeInfo>(() => new ConfigDataPrizeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int PrizePoolIdFieldNumber = 3;

	private int PrizePoolId_;

	public const int PrizeItemFieldNumber = 4;

	private static readonly FieldCodec<ItemInfo> _repeated_PrizeItem_codec = FieldCodec.ForMessage(34u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> PrizeItem_ = CommonFields.DefaultItemInfos;

	public const int PrizeItemCoutFieldNumber = 5;

	private int PrizeItemCout_;

	public const int IsGrandPrizeFieldNumber = 6;

	private bool IsGrandPrize_;

	public const int IsScendPrizeFieldNumber = 7;

	private bool IsScendPrize_;

	public const int AccSelectTimesFieldNumber = 8;

	private int AccSelectTimes_;

	public const int WeightFieldNumber = 9;

	private int Weight_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataPrizeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataPrizeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int PrizePoolId
	{
		get
		{
			return PrizePoolId_;
		}
		set
		{
			PrizePoolId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> PrizeItem => PrizeItem_;

	[DebuggerNonUserCode]
	public int PrizeItemCout
	{
		get
		{
			return PrizeItemCout_;
		}
		set
		{
			PrizeItemCout_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsGrandPrize
	{
		get
		{
			return IsGrandPrize_;
		}
		set
		{
			IsGrandPrize_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsScendPrize
	{
		get
		{
			return IsScendPrize_;
		}
		set
		{
			IsScendPrize_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AccSelectTimes
	{
		get
		{
			return AccSelectTimes_;
		}
		set
		{
			AccSelectTimes_ = value;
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
	public ConfigDataPrizeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataPrizeInfo(ConfigDataPrizeInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		PrizePoolId_ = p1.PrizePoolId_;
		PrizeItem_ = p1.PrizeItem_.Clone();
		PrizeItemCout_ = p1.PrizeItemCout_;
		IsGrandPrize_ = p1.IsGrandPrize_;
		IsScendPrize_ = p1.IsScendPrize_;
		AccSelectTimes_ = p1.AccSelectTimes_;
		Weight_ = p1.Weight_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPrizeInfo Clone()
	{
		return new ConfigDataPrizeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataPrizeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPrizeInfo p1)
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
		if (PrizePoolId != p1.PrizePoolId)
		{
			return false;
		}
		if (!PrizeItem_.Equals(p1.PrizeItem_))
		{
			return false;
		}
		if (PrizeItemCout != p1.PrizeItemCout)
		{
			return false;
		}
		if (IsGrandPrize != p1.IsGrandPrize)
		{
			return false;
		}
		if (IsScendPrize != p1.IsScendPrize)
		{
			return false;
		}
		if (AccSelectTimes != p1.AccSelectTimes)
		{
			return false;
		}
		if (Weight != p1.Weight)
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
		if (PrizePoolId != 0)
		{
			num ^= PrizePoolId.GetHashCode();
		}
		num ^= PrizeItem_.GetHashCode();
		if (PrizeItemCout != 0)
		{
			num ^= PrizeItemCout.GetHashCode();
		}
		if (IsGrandPrize)
		{
			num ^= IsGrandPrize.GetHashCode();
		}
		if (IsScendPrize)
		{
			num ^= IsScendPrize.GetHashCode();
		}
		if (AccSelectTimes != 0)
		{
			num ^= AccSelectTimes.GetHashCode();
		}
		if (Weight != 0)
		{
			num ^= Weight.GetHashCode();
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
		if (PrizePoolId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(PrizePoolId);
		}
		PrizeItem_.WriteTo(p1, _repeated_PrizeItem_codec);
		if (PrizeItemCout != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(PrizeItemCout);
		}
		if (IsGrandPrize)
		{
			p1.WriteRawTag(48);
			p1.WriteBool(IsGrandPrize);
		}
		if (IsScendPrize)
		{
			p1.WriteRawTag(56);
			p1.WriteBool(IsScendPrize);
		}
		if (AccSelectTimes != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(AccSelectTimes);
		}
		if (Weight != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(Weight);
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
		if (PrizePoolId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PrizePoolId);
		}
		num += PrizeItem_.CalculateSize(_repeated_PrizeItem_codec);
		if (PrizeItemCout != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PrizeItemCout);
		}
		if (IsGrandPrize)
		{
			num += 2;
		}
		if (IsScendPrize)
		{
			num += 2;
		}
		if (AccSelectTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AccSelectTimes);
		}
		if (Weight != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Weight);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataPrizeInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.PrizePoolId != 0)
		{
			PrizePoolId = p1.PrizePoolId;
		}
		if (PrizeItem_ == CommonFields.DefaultItemInfos)
		{
			PrizeItem_ = CommonFields.TempItemInfos;
			PrizeItem_.Add(p1.PrizeItem_);
			if (PrizeItem_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				PrizeItem_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			PrizeItem_.Add(p1.PrizeItem_);
		}
		if (p1.PrizeItemCout != 0)
		{
			PrizeItemCout = p1.PrizeItemCout;
		}
		if (p1.IsGrandPrize)
		{
			IsGrandPrize = p1.IsGrandPrize;
		}
		if (p1.IsScendPrize)
		{
			IsScendPrize = p1.IsScendPrize;
		}
		if (p1.AccSelectTimes != 0)
		{
			AccSelectTimes = p1.AccSelectTimes;
		}
		if (p1.Weight != 0)
		{
			Weight = p1.Weight;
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
				PrizePoolId = p1.ReadInt32();
				break;
			case 34u:
				if (PrizeItem_ == CommonFields.DefaultItemInfos)
				{
					PrizeItem_ = CommonFields.TempItemInfos;
					PrizeItem_.AddEntriesFrom(p1, _repeated_PrizeItem_codec);
					if (PrizeItem_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						PrizeItem_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					PrizeItem_.AddEntriesFrom(p1, _repeated_PrizeItem_codec);
				}
				break;
			case 40u:
				PrizeItemCout = p1.ReadInt32();
				break;
			case 48u:
				IsGrandPrize = p1.ReadBool();
				break;
			case 56u:
				IsScendPrize = p1.ReadBool();
				break;
			case 64u:
				AccSelectTimes = p1.ReadInt32();
				break;
			case 72u:
				Weight = p1.ReadInt32();
				break;
			}
		}
	}
}
