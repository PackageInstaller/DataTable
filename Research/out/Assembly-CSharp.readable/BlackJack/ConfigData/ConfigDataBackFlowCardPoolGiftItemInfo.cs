using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBackFlowCardPoolGiftItemInfo : IMessage<ConfigDataBackFlowCardPoolGiftItemInfo>, IMessage, IEquatable<ConfigDataBackFlowCardPoolGiftItemInfo>, IDeepCloneable<ConfigDataBackFlowCardPoolGiftItemInfo>
{
	private static readonly MessageParser<ConfigDataBackFlowCardPoolGiftItemInfo> _parser = new MessageParser<ConfigDataBackFlowCardPoolGiftItemInfo>(() => new ConfigDataBackFlowCardPoolGiftItemInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LimitDaysFieldNumber = 3;

	private int LimitDays_;

	public const int DurationDaysFieldNumber = 4;

	private int DurationDays_;

	public const int DailyFreeTimesFieldNumber = 5;

	private int DailyFreeTimes_;

	public const int IsSingleSelectFieldNumber = 6;

	private bool IsSingleSelect_;

	public const int CardPoolIdListFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_CardPoolIdList_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> CardPoolIdList_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBackFlowCardPoolGiftItemInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBackFlowCardPoolGiftItemInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int LimitDays
	{
		get
		{
			return LimitDays_;
		}
		set
		{
			LimitDays_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DurationDays
	{
		get
		{
			return DurationDays_;
		}
		set
		{
			DurationDays_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DailyFreeTimes
	{
		get
		{
			return DailyFreeTimes_;
		}
		set
		{
			DailyFreeTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsSingleSelect
	{
		get
		{
			return IsSingleSelect_;
		}
		set
		{
			IsSingleSelect_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CardPoolIdList => CardPoolIdList_;

	[DebuggerNonUserCode]
	public ConfigDataBackFlowCardPoolGiftItemInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBackFlowCardPoolGiftItemInfo(ConfigDataBackFlowCardPoolGiftItemInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		LimitDays_ = p1.LimitDays_;
		DurationDays_ = p1.DurationDays_;
		DailyFreeTimes_ = p1.DailyFreeTimes_;
		IsSingleSelect_ = p1.IsSingleSelect_;
		CardPoolIdList_ = p1.CardPoolIdList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBackFlowCardPoolGiftItemInfo Clone()
	{
		return new ConfigDataBackFlowCardPoolGiftItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBackFlowCardPoolGiftItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBackFlowCardPoolGiftItemInfo p1)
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
		if (LimitDays != p1.LimitDays)
		{
			return false;
		}
		if (DurationDays != p1.DurationDays)
		{
			return false;
		}
		if (DailyFreeTimes != p1.DailyFreeTimes)
		{
			return false;
		}
		if (IsSingleSelect != p1.IsSingleSelect)
		{
			return false;
		}
		if (!CardPoolIdList_.Equals(p1.CardPoolIdList_))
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
		if (LimitDays != 0)
		{
			num ^= LimitDays.GetHashCode();
		}
		if (DurationDays != 0)
		{
			num ^= DurationDays.GetHashCode();
		}
		if (DailyFreeTimes != 0)
		{
			num ^= DailyFreeTimes.GetHashCode();
		}
		if (IsSingleSelect)
		{
			num ^= IsSingleSelect.GetHashCode();
		}
		num ^= CardPoolIdList_.GetHashCode();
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
		if (LimitDays != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(LimitDays);
		}
		if (DurationDays != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(DurationDays);
		}
		if (DailyFreeTimes != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(DailyFreeTimes);
		}
		if (IsSingleSelect)
		{
			p1.WriteRawTag(48);
			p1.WriteBool(IsSingleSelect);
		}
		CardPoolIdList_.WriteTo(p1, _repeated_CardPoolIdList_codec);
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
		if (LimitDays != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LimitDays);
		}
		if (DurationDays != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DurationDays);
		}
		if (DailyFreeTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DailyFreeTimes);
		}
		if (IsSingleSelect)
		{
			num += 2;
		}
		num += CardPoolIdList_.CalculateSize(_repeated_CardPoolIdList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBackFlowCardPoolGiftItemInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.LimitDays != 0)
		{
			LimitDays = p1.LimitDays;
		}
		if (p1.DurationDays != 0)
		{
			DurationDays = p1.DurationDays;
		}
		if (p1.DailyFreeTimes != 0)
		{
			DailyFreeTimes = p1.DailyFreeTimes;
		}
		if (p1.IsSingleSelect)
		{
			IsSingleSelect = p1.IsSingleSelect;
		}
		if (CardPoolIdList_ == CommonFields.DefaultInts)
		{
			CardPoolIdList_ = CommonFields.TempInts;
			CardPoolIdList_.Add(p1.CardPoolIdList_);
			if (CardPoolIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				CardPoolIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			CardPoolIdList_.Add(p1.CardPoolIdList_);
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
				LimitDays = p1.ReadInt32();
				break;
			case 32u:
				DurationDays = p1.ReadInt32();
				break;
			case 40u:
				DailyFreeTimes = p1.ReadInt32();
				break;
			case 48u:
				IsSingleSelect = p1.ReadBool();
				break;
			case 56u:
			case 58u:
				if (CardPoolIdList_ == CommonFields.DefaultInts)
				{
					CardPoolIdList_ = CommonFields.TempInts;
					CardPoolIdList_.AddEntriesFrom(p1, _repeated_CardPoolIdList_codec);
					if (CardPoolIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						CardPoolIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					CardPoolIdList_.AddEntriesFrom(p1, _repeated_CardPoolIdList_codec);
				}
				break;
			}
		}
	}
}
