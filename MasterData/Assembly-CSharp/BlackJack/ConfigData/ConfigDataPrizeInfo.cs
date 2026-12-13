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
	public ConfigDataPrizeInfo(ConfigDataPrizeInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		PrizePoolId_ = _1.PrizePoolId_;
		PrizeItem_ = _1.PrizeItem_.Clone();
		PrizeItemCout_ = _1.PrizeItemCout_;
		IsGrandPrize_ = _1.IsGrandPrize_;
		IsScendPrize_ = _1.IsScendPrize_;
		AccSelectTimes_ = _1.AccSelectTimes_;
		Weight_ = _1.Weight_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPrizeInfo Clone()
	{
		return new ConfigDataPrizeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataPrizeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPrizeInfo _1)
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
		if (PrizePoolId != _1.PrizePoolId)
		{
			return false;
		}
		if (!PrizeItem_.Equals(_1.PrizeItem_))
		{
			return false;
		}
		if (PrizeItemCout != _1.PrizeItemCout)
		{
			return false;
		}
		if (IsGrandPrize != _1.IsGrandPrize)
		{
			return false;
		}
		if (IsScendPrize != _1.IsScendPrize)
		{
			return false;
		}
		if (AccSelectTimes != _1.AccSelectTimes)
		{
			return false;
		}
		if (Weight != _1.Weight)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (PrizePoolId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(PrizePoolId);
		}
		PrizeItem_.WriteTo(_1, _repeated_PrizeItem_codec);
		if (PrizeItemCout != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(PrizeItemCout);
		}
		if (IsGrandPrize)
		{
			_1.WriteRawTag(48);
			_1.WriteBool(IsGrandPrize);
		}
		if (IsScendPrize)
		{
			_1.WriteRawTag(56);
			_1.WriteBool(IsScendPrize);
		}
		if (AccSelectTimes != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(AccSelectTimes);
		}
		if (Weight != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(Weight);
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
	public void MergeFrom(ConfigDataPrizeInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.PrizePoolId != 0)
		{
			PrizePoolId = _1.PrizePoolId;
		}
		if (PrizeItem_ == CommonFields.DefaultItemInfos)
		{
			PrizeItem_ = CommonFields.TempItemInfos;
			PrizeItem_.Add(_1.PrizeItem_);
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
			PrizeItem_.Add(_1.PrizeItem_);
		}
		if (_1.PrizeItemCout != 0)
		{
			PrizeItemCout = _1.PrizeItemCout;
		}
		if (_1.IsGrandPrize)
		{
			IsGrandPrize = _1.IsGrandPrize;
		}
		if (_1.IsScendPrize)
		{
			IsScendPrize = _1.IsScendPrize;
		}
		if (_1.AccSelectTimes != 0)
		{
			AccSelectTimes = _1.AccSelectTimes;
		}
		if (_1.Weight != 0)
		{
			Weight = _1.Weight;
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
				PrizePoolId = _1.ReadInt32();
				break;
			case 34u:
				if (PrizeItem_ == CommonFields.DefaultItemInfos)
				{
					PrizeItem_ = CommonFields.TempItemInfos;
					PrizeItem_.AddEntriesFrom(_1, _repeated_PrizeItem_codec);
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
					PrizeItem_.AddEntriesFrom(_1, _repeated_PrizeItem_codec);
				}
				break;
			case 40u:
				PrizeItemCout = _1.ReadInt32();
				break;
			case 48u:
				IsGrandPrize = _1.ReadBool();
				break;
			case 56u:
				IsScendPrize = _1.ReadBool();
				break;
			case 64u:
				AccSelectTimes = _1.ReadInt32();
				break;
			case 72u:
				Weight = _1.ReadInt32();
				break;
			}
		}
	}
}
