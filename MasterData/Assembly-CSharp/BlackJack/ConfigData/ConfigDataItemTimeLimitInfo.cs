using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataItemTimeLimitInfo : IMessage<ConfigDataItemTimeLimitInfo>, IMessage, IEquatable<ConfigDataItemTimeLimitInfo>, IDeepCloneable<ConfigDataItemTimeLimitInfo>
{
	public DateTime OvertimeDateTime;

	private static readonly MessageParser<ConfigDataItemTimeLimitInfo> _parser = new MessageParser<ConfigDataItemTimeLimitInfo>(() => new ConfigDataItemTimeLimitInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int OvertimeDateFieldNumber = 3;

	private string OvertimeDate_ = "";

	public const int RecycleRateFieldNumber = 4;

	private int RecycleRate_;

	public const int RecycleExchangeInfoFieldNumber = 5;

	private static readonly FieldCodec<ItemExchangeInfo> _repeated_RecycleExchangeInfo_codec = FieldCodec.ForMessage(42u, ItemExchangeInfo.Parser);

	private RepeatedField<ItemExchangeInfo> RecycleExchangeInfo_ = CommonFields.DefaultItemExchangeInfos;

	public const int ItemRecycleMailFieldNumber = 6;

	private int ItemRecycleMail_;

	public const int ExpiredWarning1FieldNumber = 7;

	private int ExpiredWarning1_;

	public const int ExpiredWarning2FieldNumber = 8;

	private int ExpiredWarning2_;

	public const int ExpiredWarning3FieldNumber = 9;

	private int ExpiredWarning3_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataItemTimeLimitInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataItemTimeLimitInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string OvertimeDate
	{
		get
		{
			return OvertimeDate_;
		}
		set
		{
			OvertimeDate_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int RecycleRate
	{
		get
		{
			return RecycleRate_;
		}
		set
		{
			RecycleRate_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ItemExchangeInfo> RecycleExchangeInfo => RecycleExchangeInfo_;

	[DebuggerNonUserCode]
	public int ItemRecycleMail
	{
		get
		{
			return ItemRecycleMail_;
		}
		set
		{
			ItemRecycleMail_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ExpiredWarning1
	{
		get
		{
			return ExpiredWarning1_;
		}
		set
		{
			ExpiredWarning1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ExpiredWarning2
	{
		get
		{
			return ExpiredWarning2_;
		}
		set
		{
			ExpiredWarning2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ExpiredWarning3
	{
		get
		{
			return ExpiredWarning3_;
		}
		set
		{
			ExpiredWarning3_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataItemTimeLimitInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataItemTimeLimitInfo(ConfigDataItemTimeLimitInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		OvertimeDate_ = p1.OvertimeDate_;
		RecycleRate_ = p1.RecycleRate_;
		RecycleExchangeInfo_ = p1.RecycleExchangeInfo_.Clone();
		ItemRecycleMail_ = p1.ItemRecycleMail_;
		ExpiredWarning1_ = p1.ExpiredWarning1_;
		ExpiredWarning2_ = p1.ExpiredWarning2_;
		ExpiredWarning3_ = p1.ExpiredWarning3_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataItemTimeLimitInfo Clone()
	{
		return new ConfigDataItemTimeLimitInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataItemTimeLimitInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataItemTimeLimitInfo p1)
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
		if (OvertimeDate != p1.OvertimeDate)
		{
			return false;
		}
		if (RecycleRate != p1.RecycleRate)
		{
			return false;
		}
		if (!RecycleExchangeInfo_.Equals(p1.RecycleExchangeInfo_))
		{
			return false;
		}
		if (ItemRecycleMail != p1.ItemRecycleMail)
		{
			return false;
		}
		if (ExpiredWarning1 != p1.ExpiredWarning1)
		{
			return false;
		}
		if (ExpiredWarning2 != p1.ExpiredWarning2)
		{
			return false;
		}
		if (ExpiredWarning3 != p1.ExpiredWarning3)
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
		if (OvertimeDate.Length != 0)
		{
			num ^= OvertimeDate.GetHashCode();
		}
		if (RecycleRate != 0)
		{
			num ^= RecycleRate.GetHashCode();
		}
		num ^= RecycleExchangeInfo_.GetHashCode();
		if (ItemRecycleMail != 0)
		{
			num ^= ItemRecycleMail.GetHashCode();
		}
		if (ExpiredWarning1 != 0)
		{
			num ^= ExpiredWarning1.GetHashCode();
		}
		if (ExpiredWarning2 != 0)
		{
			num ^= ExpiredWarning2.GetHashCode();
		}
		if (ExpiredWarning3 != 0)
		{
			num ^= ExpiredWarning3.GetHashCode();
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
		if (OvertimeDate.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(OvertimeDate);
		}
		if (RecycleRate != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(RecycleRate);
		}
		RecycleExchangeInfo_.WriteTo(p1, _repeated_RecycleExchangeInfo_codec);
		if (ItemRecycleMail != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(ItemRecycleMail);
		}
		if (ExpiredWarning1 != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(ExpiredWarning1);
		}
		if (ExpiredWarning2 != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(ExpiredWarning2);
		}
		if (ExpiredWarning3 != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(ExpiredWarning3);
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
		if (OvertimeDate.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OvertimeDate);
		}
		if (RecycleRate != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RecycleRate);
		}
		num += RecycleExchangeInfo_.CalculateSize(_repeated_RecycleExchangeInfo_codec);
		if (ItemRecycleMail != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemRecycleMail);
		}
		if (ExpiredWarning1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExpiredWarning1);
		}
		if (ExpiredWarning2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExpiredWarning2);
		}
		if (ExpiredWarning3 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExpiredWarning3);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataItemTimeLimitInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.OvertimeDate.Length != 0)
		{
			OvertimeDate = p1.OvertimeDate;
		}
		if (p1.RecycleRate != 0)
		{
			RecycleRate = p1.RecycleRate;
		}
		if (RecycleExchangeInfo_ == CommonFields.DefaultItemExchangeInfos)
		{
			RecycleExchangeInfo_ = CommonFields.TempItemExchangeInfos;
			RecycleExchangeInfo_.Add(p1.RecycleExchangeInfo_);
			if (RecycleExchangeInfo_.Count != 0)
			{
				CommonFields.TempItemExchangeInfos = new RepeatedField<ItemExchangeInfo>();
			}
			else
			{
				RecycleExchangeInfo_ = CommonFields.DefaultItemExchangeInfos;
			}
		}
		else
		{
			RecycleExchangeInfo_.Add(p1.RecycleExchangeInfo_);
		}
		if (p1.ItemRecycleMail != 0)
		{
			ItemRecycleMail = p1.ItemRecycleMail;
		}
		if (p1.ExpiredWarning1 != 0)
		{
			ExpiredWarning1 = p1.ExpiredWarning1;
		}
		if (p1.ExpiredWarning2 != 0)
		{
			ExpiredWarning2 = p1.ExpiredWarning2;
		}
		if (p1.ExpiredWarning3 != 0)
		{
			ExpiredWarning3 = p1.ExpiredWarning3;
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
				OvertimeDate = string.Intern(p1.ReadString());
				break;
			case 32u:
				RecycleRate = p1.ReadInt32();
				break;
			case 42u:
				if (RecycleExchangeInfo_ == CommonFields.DefaultItemExchangeInfos)
				{
					RecycleExchangeInfo_ = CommonFields.TempItemExchangeInfos;
					RecycleExchangeInfo_.AddEntriesFrom(p1, _repeated_RecycleExchangeInfo_codec);
					if (RecycleExchangeInfo_.Count != 0)
					{
						CommonFields.TempItemExchangeInfos = new RepeatedField<ItemExchangeInfo>();
					}
					else
					{
						RecycleExchangeInfo_ = CommonFields.DefaultItemExchangeInfos;
					}
				}
				else
				{
					RecycleExchangeInfo_.AddEntriesFrom(p1, _repeated_RecycleExchangeInfo_codec);
				}
				break;
			case 48u:
				ItemRecycleMail = p1.ReadInt32();
				break;
			case 56u:
				ExpiredWarning1 = p1.ReadInt32();
				break;
			case 64u:
				ExpiredWarning2 = p1.ReadInt32();
				break;
			case 72u:
				ExpiredWarning3 = p1.ReadInt32();
				break;
			}
		}
	}
}
