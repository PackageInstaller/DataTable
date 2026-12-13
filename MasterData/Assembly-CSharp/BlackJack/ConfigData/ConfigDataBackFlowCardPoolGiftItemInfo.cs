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
	public ConfigDataBackFlowCardPoolGiftItemInfo(ConfigDataBackFlowCardPoolGiftItemInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		LimitDays_ = _1.LimitDays_;
		DurationDays_ = _1.DurationDays_;
		DailyFreeTimes_ = _1.DailyFreeTimes_;
		IsSingleSelect_ = _1.IsSingleSelect_;
		CardPoolIdList_ = _1.CardPoolIdList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBackFlowCardPoolGiftItemInfo Clone()
	{
		return new ConfigDataBackFlowCardPoolGiftItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBackFlowCardPoolGiftItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBackFlowCardPoolGiftItemInfo _1)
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
		if (LimitDays != _1.LimitDays)
		{
			return false;
		}
		if (DurationDays != _1.DurationDays)
		{
			return false;
		}
		if (DailyFreeTimes != _1.DailyFreeTimes)
		{
			return false;
		}
		if (IsSingleSelect != _1.IsSingleSelect)
		{
			return false;
		}
		if (!CardPoolIdList_.Equals(_1.CardPoolIdList_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (LimitDays != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(LimitDays);
		}
		if (DurationDays != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(DurationDays);
		}
		if (DailyFreeTimes != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(DailyFreeTimes);
		}
		if (IsSingleSelect)
		{
			_1.WriteRawTag(48);
			_1.WriteBool(IsSingleSelect);
		}
		CardPoolIdList_.WriteTo(_1, _repeated_CardPoolIdList_codec);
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
	public void MergeFrom(ConfigDataBackFlowCardPoolGiftItemInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.LimitDays != 0)
		{
			LimitDays = _1.LimitDays;
		}
		if (_1.DurationDays != 0)
		{
			DurationDays = _1.DurationDays;
		}
		if (_1.DailyFreeTimes != 0)
		{
			DailyFreeTimes = _1.DailyFreeTimes;
		}
		if (_1.IsSingleSelect)
		{
			IsSingleSelect = _1.IsSingleSelect;
		}
		if (CardPoolIdList_ == CommonFields.DefaultInts)
		{
			CardPoolIdList_ = CommonFields.TempInts;
			CardPoolIdList_.Add(_1.CardPoolIdList_);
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
			CardPoolIdList_.Add(_1.CardPoolIdList_);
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
				LimitDays = _1.ReadInt32();
				break;
			case 32u:
				DurationDays = _1.ReadInt32();
				break;
			case 40u:
				DailyFreeTimes = _1.ReadInt32();
				break;
			case 48u:
				IsSingleSelect = _1.ReadBool();
				break;
			case 56u:
			case 58u:
				if (CardPoolIdList_ == CommonFields.DefaultInts)
				{
					CardPoolIdList_ = CommonFields.TempInts;
					CardPoolIdList_.AddEntriesFrom(_1, _repeated_CardPoolIdList_codec);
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
					CardPoolIdList_.AddEntriesFrom(_1, _repeated_CardPoolIdList_codec);
				}
				break;
			}
		}
	}
}
