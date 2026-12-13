using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFundDailySignRewardInfo : IMessage<ConfigDataFundDailySignRewardInfo>, IMessage, IEquatable<ConfigDataFundDailySignRewardInfo>, IDeepCloneable<ConfigDataFundDailySignRewardInfo>
{
	private static readonly MessageParser<ConfigDataFundDailySignRewardInfo> _parser = new MessageParser<ConfigDataFundDailySignRewardInfo>(() => new ConfigDataFundDailySignRewardInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int FundIDFieldNumber = 3;

	private int FundID_;

	public const int DailySignCountFieldNumber = 4;

	private int DailySignCount_;

	public const int RewardFieldNumber = 5;

	private static readonly FieldCodec<ItemInfo> _repeated_Reward_codec = FieldCodec.ForMessage(42u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> Reward_ = CommonFields.DefaultItemInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFundDailySignRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFundDailySignRewardInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int FundID
	{
		get
		{
			return FundID_;
		}
		set
		{
			FundID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DailySignCount
	{
		get
		{
			return DailySignCount_;
		}
		set
		{
			DailySignCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> Reward => Reward_;

	[DebuggerNonUserCode]
	public ConfigDataFundDailySignRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFundDailySignRewardInfo(ConfigDataFundDailySignRewardInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		FundID_ = _1.FundID_;
		DailySignCount_ = _1.DailySignCount_;
		Reward_ = _1.Reward_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFundDailySignRewardInfo Clone()
	{
		return new ConfigDataFundDailySignRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataFundDailySignRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFundDailySignRewardInfo _1)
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
		if (FundID != _1.FundID)
		{
			return false;
		}
		if (DailySignCount != _1.DailySignCount)
		{
			return false;
		}
		if (!Reward_.Equals(_1.Reward_))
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
		if (FundID != 0)
		{
			num ^= FundID.GetHashCode();
		}
		if (DailySignCount != 0)
		{
			num ^= DailySignCount.GetHashCode();
		}
		num ^= Reward_.GetHashCode();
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
		if (FundID != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(FundID);
		}
		if (DailySignCount != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(DailySignCount);
		}
		Reward_.WriteTo(_1, _repeated_Reward_codec);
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
		if (FundID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FundID);
		}
		if (DailySignCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DailySignCount);
		}
		num += Reward_.CalculateSize(_repeated_Reward_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFundDailySignRewardInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.FundID != 0)
		{
			FundID = _1.FundID;
		}
		if (_1.DailySignCount != 0)
		{
			DailySignCount = _1.DailySignCount;
		}
		if (Reward_ == CommonFields.DefaultItemInfos)
		{
			Reward_ = CommonFields.TempItemInfos;
			Reward_.Add(_1.Reward_);
			if (Reward_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				Reward_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			Reward_.Add(_1.Reward_);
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
				FundID = _1.ReadInt32();
				break;
			case 32u:
				DailySignCount = _1.ReadInt32();
				break;
			case 42u:
				if (Reward_ == CommonFields.DefaultItemInfos)
				{
					Reward_ = CommonFields.TempItemInfos;
					Reward_.AddEntriesFrom(_1, _repeated_Reward_codec);
					if (Reward_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						Reward_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					Reward_.AddEntriesFrom(_1, _repeated_Reward_codec);
				}
				break;
			}
		}
	}
}
