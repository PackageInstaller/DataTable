using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFateTurntableRewardInfo : IMessage<ConfigDataFateTurntableRewardInfo>, IMessage, IEquatable<ConfigDataFateTurntableRewardInfo>, IDeepCloneable<ConfigDataFateTurntableRewardInfo>
{
	private static readonly MessageParser<ConfigDataFateTurntableRewardInfo> _parser = new MessageParser<ConfigDataFateTurntableRewardInfo>(() => new ConfigDataFateTurntableRewardInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TitleFieldNumber = 3;

	private string Title_ = "";

	public const int RewardFieldNumber = 4;

	private int Reward_;

	public const int AccLotteryTimesFieldNumber = 5;

	private int AccLotteryTimes_;

	public const int WeightFieldNumber = 6;

	private int Weight_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFateTurntableRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFateTurntableRewardInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string Title
	{
		get
		{
			return Title_;
		}
		set
		{
			Title_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int Reward
	{
		get
		{
			return Reward_;
		}
		set
		{
			Reward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AccLotteryTimes
	{
		get
		{
			return AccLotteryTimes_;
		}
		set
		{
			AccLotteryTimes_ = value;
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
	public ConfigDataFateTurntableRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFateTurntableRewardInfo(ConfigDataFateTurntableRewardInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Title_ = p1.Title_;
		Reward_ = p1.Reward_;
		AccLotteryTimes_ = p1.AccLotteryTimes_;
		Weight_ = p1.Weight_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFateTurntableRewardInfo Clone()
	{
		return new ConfigDataFateTurntableRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFateTurntableRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFateTurntableRewardInfo p1)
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
		if (Title != p1.Title)
		{
			return false;
		}
		if (Reward != p1.Reward)
		{
			return false;
		}
		if (AccLotteryTimes != p1.AccLotteryTimes)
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
		if (Title.Length != 0)
		{
			num ^= Title.GetHashCode();
		}
		if (Reward != 0)
		{
			num ^= Reward.GetHashCode();
		}
		if (AccLotteryTimes != 0)
		{
			num ^= AccLotteryTimes.GetHashCode();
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
		if (Title.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(Title);
		}
		if (Reward != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Reward);
		}
		if (AccLotteryTimes != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(AccLotteryTimes);
		}
		if (Weight != 0)
		{
			p1.WriteRawTag(48);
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
		if (Title.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Title);
		}
		if (Reward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Reward);
		}
		if (AccLotteryTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AccLotteryTimes);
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
	public void MergeFrom(ConfigDataFateTurntableRewardInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Title.Length != 0)
			{
				Title = p1.Title;
			}
			if (p1.Reward != 0)
			{
				Reward = p1.Reward;
			}
			if (p1.AccLotteryTimes != 0)
			{
				AccLotteryTimes = p1.AccLotteryTimes;
			}
			if (p1.Weight != 0)
			{
				Weight = p1.Weight;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
				Title = string.Intern(p1.ReadString());
				break;
			case 32u:
				Reward = p1.ReadInt32();
				break;
			case 40u:
				AccLotteryTimes = p1.ReadInt32();
				break;
			case 48u:
				Weight = p1.ReadInt32();
				break;
			}
		}
	}
}
