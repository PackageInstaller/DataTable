using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataUnrealSeaStarRewardInfo : IMessage<ConfigDataUnrealSeaStarRewardInfo>, IMessage, IEquatable<ConfigDataUnrealSeaStarRewardInfo>, IDeepCloneable<ConfigDataUnrealSeaStarRewardInfo>
{
	private static readonly MessageParser<ConfigDataUnrealSeaStarRewardInfo> _parser = new MessageParser<ConfigDataUnrealSeaStarRewardInfo>(() => new ConfigDataUnrealSeaStarRewardInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int StarCountFieldNumber = 3;

	private int StarCount_;

	public const int RewardFieldNumber = 4;

	private int Reward_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataUnrealSeaStarRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataUnrealSeaStarRewardInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int StarCount
	{
		get
		{
			return StarCount_;
		}
		set
		{
			StarCount_ = value;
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
	public ConfigDataUnrealSeaStarRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaStarRewardInfo(ConfigDataUnrealSeaStarRewardInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		StarCount_ = _1.StarCount_;
		Reward_ = _1.Reward_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaStarRewardInfo Clone()
	{
		return new ConfigDataUnrealSeaStarRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataUnrealSeaStarRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataUnrealSeaStarRewardInfo _1)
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
		if (StarCount != _1.StarCount)
		{
			return false;
		}
		if (Reward != _1.Reward)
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
		if (StarCount != 0)
		{
			num ^= StarCount.GetHashCode();
		}
		if (Reward != 0)
		{
			num ^= Reward.GetHashCode();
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
		if (StarCount != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(StarCount);
		}
		if (Reward != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Reward);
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
		if (StarCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StarCount);
		}
		if (Reward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Reward);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataUnrealSeaStarRewardInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.StarCount != 0)
			{
				StarCount = _1.StarCount;
			}
			if (_1.Reward != 0)
			{
				Reward = _1.Reward;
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
			case 24u:
				StarCount = _1.ReadInt32();
				break;
			case 32u:
				Reward = _1.ReadInt32();
				break;
			}
		}
	}
}
