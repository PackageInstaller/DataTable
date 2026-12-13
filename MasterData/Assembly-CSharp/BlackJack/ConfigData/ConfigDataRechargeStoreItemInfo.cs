using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataRechargeStoreItemInfo : IMessage<ConfigDataRechargeStoreItemInfo>, IMessage, IEquatable<ConfigDataRechargeStoreItemInfo>, IDeepCloneable<ConfigDataRechargeStoreItemInfo>
{
	private static readonly MessageParser<ConfigDataRechargeStoreItemInfo> _parser = new MessageParser<ConfigDataRechargeStoreItemInfo>(() => new ConfigDataRechargeStoreItemInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CommodityIDFieldNumber = 3;

	private string CommodityID_ = "";

	public const int GoodsRegisterIdFieldNumber = 4;

	private string GoodsRegisterId_ = "";

	public const int PriceFieldNumber = 5;

	private double Price_;

	public const int GotCrystalNumsFieldNumber = 6;

	private int GotCrystalNums_;

	public const int FirstBoughtRewardFieldNumber = 7;

	private int FirstBoughtReward_;

	public const int RepeatlyBoughtRewardFieldNumber = 8;

	private int RepeatlyBoughtReward_;

	public const int IconFieldNumber = 9;

	private string Icon_ = "";

	public const int RechargeThredFieldNumber = 10;

	private int RechargeThred_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataRechargeStoreItemInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataRechargeStoreItemInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string CommodityID
	{
		get
		{
			return CommodityID_;
		}
		set
		{
			CommodityID_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string GoodsRegisterId
	{
		get
		{
			return GoodsRegisterId_;
		}
		set
		{
			GoodsRegisterId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public double Price
	{
		get
		{
			return Price_;
		}
		set
		{
			Price_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GotCrystalNums
	{
		get
		{
			return GotCrystalNums_;
		}
		set
		{
			GotCrystalNums_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FirstBoughtReward
	{
		get
		{
			return FirstBoughtReward_;
		}
		set
		{
			FirstBoughtReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RepeatlyBoughtReward
	{
		get
		{
			return RepeatlyBoughtReward_;
		}
		set
		{
			RepeatlyBoughtReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Icon
	{
		get
		{
			return Icon_;
		}
		set
		{
			Icon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int RechargeThred
	{
		get
		{
			return RechargeThred_;
		}
		set
		{
			RechargeThred_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataRechargeStoreItemInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataRechargeStoreItemInfo(ConfigDataRechargeStoreItemInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		CommodityID_ = _1.CommodityID_;
		GoodsRegisterId_ = _1.GoodsRegisterId_;
		Price_ = _1.Price_;
		GotCrystalNums_ = _1.GotCrystalNums_;
		FirstBoughtReward_ = _1.FirstBoughtReward_;
		RepeatlyBoughtReward_ = _1.RepeatlyBoughtReward_;
		Icon_ = _1.Icon_;
		RechargeThred_ = _1.RechargeThred_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRechargeStoreItemInfo Clone()
	{
		return new ConfigDataRechargeStoreItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataRechargeStoreItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRechargeStoreItemInfo _1)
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
		if (CommodityID != _1.CommodityID)
		{
			return false;
		}
		if (GoodsRegisterId != _1.GoodsRegisterId)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(Price, _1.Price))
		{
			return false;
		}
		if (GotCrystalNums != _1.GotCrystalNums)
		{
			return false;
		}
		if (FirstBoughtReward != _1.FirstBoughtReward)
		{
			return false;
		}
		if (RepeatlyBoughtReward != _1.RepeatlyBoughtReward)
		{
			return false;
		}
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (RechargeThred != _1.RechargeThred)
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
		if (CommodityID.Length != 0)
		{
			num ^= CommodityID.GetHashCode();
		}
		if (GoodsRegisterId.Length != 0)
		{
			num ^= GoodsRegisterId.GetHashCode();
		}
		if (Price != 0.0)
		{
			num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(Price);
		}
		if (GotCrystalNums != 0)
		{
			num ^= GotCrystalNums.GetHashCode();
		}
		if (FirstBoughtReward != 0)
		{
			num ^= FirstBoughtReward.GetHashCode();
		}
		if (RepeatlyBoughtReward != 0)
		{
			num ^= RepeatlyBoughtReward.GetHashCode();
		}
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (RechargeThred != 0)
		{
			num ^= RechargeThred.GetHashCode();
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
		if (CommodityID.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(CommodityID);
		}
		if (GoodsRegisterId.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(GoodsRegisterId);
		}
		if (Price != 0.0)
		{
			_1.WriteRawTag(41);
			_1.WriteDouble(Price);
		}
		if (GotCrystalNums != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(GotCrystalNums);
		}
		if (FirstBoughtReward != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(FirstBoughtReward);
		}
		if (RepeatlyBoughtReward != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(RepeatlyBoughtReward);
		}
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(Icon);
		}
		if (RechargeThred != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(RechargeThred);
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
		if (CommodityID.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CommodityID);
		}
		if (GoodsRegisterId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GoodsRegisterId);
		}
		if (Price != 0.0)
		{
			num += 9;
		}
		if (GotCrystalNums != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GotCrystalNums);
		}
		if (FirstBoughtReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstBoughtReward);
		}
		if (RepeatlyBoughtReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RepeatlyBoughtReward);
		}
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (RechargeThred != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RechargeThred);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataRechargeStoreItemInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.CommodityID.Length != 0)
			{
				CommodityID = _1.CommodityID;
			}
			if (_1.GoodsRegisterId.Length != 0)
			{
				GoodsRegisterId = _1.GoodsRegisterId;
			}
			if (_1.Price != 0.0)
			{
				Price = _1.Price;
			}
			if (_1.GotCrystalNums != 0)
			{
				GotCrystalNums = _1.GotCrystalNums;
			}
			if (_1.FirstBoughtReward != 0)
			{
				FirstBoughtReward = _1.FirstBoughtReward;
			}
			if (_1.RepeatlyBoughtReward != 0)
			{
				RepeatlyBoughtReward = _1.RepeatlyBoughtReward;
			}
			if (_1.Icon.Length != 0)
			{
				Icon = _1.Icon;
			}
			if (_1.RechargeThred != 0)
			{
				RechargeThred = _1.RechargeThred;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
				CommodityID = string.Intern(_1.ReadString());
				break;
			case 34u:
				GoodsRegisterId = string.Intern(_1.ReadString());
				break;
			case 41u:
				Price = _1.ReadDouble();
				break;
			case 48u:
				GotCrystalNums = _1.ReadInt32();
				break;
			case 56u:
				FirstBoughtReward = _1.ReadInt32();
				break;
			case 64u:
				RepeatlyBoughtReward = _1.ReadInt32();
				break;
			case 74u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 80u:
				RechargeThred = _1.ReadInt32();
				break;
			}
		}
	}
}
