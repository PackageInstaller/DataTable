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
	public ConfigDataUnrealSeaStarRewardInfo(ConfigDataUnrealSeaStarRewardInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		StarCount_ = p1.StarCount_;
		Reward_ = p1.Reward_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaStarRewardInfo Clone()
	{
		return new ConfigDataUnrealSeaStarRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataUnrealSeaStarRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataUnrealSeaStarRewardInfo p1)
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
		if (StarCount != p1.StarCount)
		{
			return false;
		}
		if (Reward != p1.Reward)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (StarCount != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(StarCount);
		}
		if (Reward != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Reward);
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
	public void MergeFrom(ConfigDataUnrealSeaStarRewardInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.StarCount != 0)
			{
				StarCount = p1.StarCount;
			}
			if (p1.Reward != 0)
			{
				Reward = p1.Reward;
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
			case 24u:
				StarCount = p1.ReadInt32();
				break;
			case 32u:
				Reward = p1.ReadInt32();
				break;
			}
		}
	}
}
