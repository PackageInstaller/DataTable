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
	public ConfigDataFateTurntableRewardInfo(ConfigDataFateTurntableRewardInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Title_ = _1.Title_;
		Reward_ = _1.Reward_;
		AccLotteryTimes_ = _1.AccLotteryTimes_;
		Weight_ = _1.Weight_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFateTurntableRewardInfo Clone()
	{
		return new ConfigDataFateTurntableRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataFateTurntableRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFateTurntableRewardInfo _1)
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
		if (Title != _1.Title)
		{
			return false;
		}
		if (Reward != _1.Reward)
		{
			return false;
		}
		if (AccLotteryTimes != _1.AccLotteryTimes)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Title.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(Title);
		}
		if (Reward != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Reward);
		}
		if (AccLotteryTimes != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(AccLotteryTimes);
		}
		if (Weight != 0)
		{
			_1.WriteRawTag(48);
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
	public void MergeFrom(ConfigDataFateTurntableRewardInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Title.Length != 0)
			{
				Title = _1.Title;
			}
			if (_1.Reward != 0)
			{
				Reward = _1.Reward;
			}
			if (_1.AccLotteryTimes != 0)
			{
				AccLotteryTimes = _1.AccLotteryTimes;
			}
			if (_1.Weight != 0)
			{
				Weight = _1.Weight;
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
				Title = string.Intern(_1.ReadString());
				break;
			case 32u:
				Reward = _1.ReadInt32();
				break;
			case 40u:
				AccLotteryTimes = _1.ReadInt32();
				break;
			case 48u:
				Weight = _1.ReadInt32();
				break;
			}
		}
	}
}
