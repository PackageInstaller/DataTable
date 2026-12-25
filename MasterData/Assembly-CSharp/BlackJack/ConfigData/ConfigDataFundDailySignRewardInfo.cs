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
	public ConfigDataFundDailySignRewardInfo(ConfigDataFundDailySignRewardInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		FundID_ = p1.FundID_;
		DailySignCount_ = p1.DailySignCount_;
		Reward_ = p1.Reward_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFundDailySignRewardInfo Clone()
	{
		return new ConfigDataFundDailySignRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFundDailySignRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFundDailySignRewardInfo p1)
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
		if (FundID != p1.FundID)
		{
			return false;
		}
		if (DailySignCount != p1.DailySignCount)
		{
			return false;
		}
		if (!Reward_.Equals(p1.Reward_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (FundID != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(FundID);
		}
		if (DailySignCount != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(DailySignCount);
		}
		Reward_.WriteTo(p1, _repeated_Reward_codec);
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
	public void MergeFrom(ConfigDataFundDailySignRewardInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.FundID != 0)
		{
			FundID = p1.FundID;
		}
		if (p1.DailySignCount != 0)
		{
			DailySignCount = p1.DailySignCount;
		}
		if (Reward_ == CommonFields.DefaultItemInfos)
		{
			Reward_ = CommonFields.TempItemInfos;
			Reward_.Add(p1.Reward_);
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
			Reward_.Add(p1.Reward_);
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
				FundID = p1.ReadInt32();
				break;
			case 32u:
				DailySignCount = p1.ReadInt32();
				break;
			case 42u:
				if (Reward_ == CommonFields.DefaultItemInfos)
				{
					Reward_ = CommonFields.TempItemInfos;
					Reward_.AddEntriesFrom(p1, _repeated_Reward_codec);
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
					Reward_.AddEntriesFrom(p1, _repeated_Reward_codec);
				}
				break;
			}
		}
	}
}
