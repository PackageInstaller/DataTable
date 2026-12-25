using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSpringFestivalLionDanceInfo : IMessage<ConfigDataSpringFestivalLionDanceInfo>, IMessage, IEquatable<ConfigDataSpringFestivalLionDanceInfo>, IDeepCloneable<ConfigDataSpringFestivalLionDanceInfo>
{
	private static readonly MessageParser<ConfigDataSpringFestivalLionDanceInfo> _parser = new MessageParser<ConfigDataSpringFestivalLionDanceInfo>(() => new ConfigDataSpringFestivalLionDanceInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int UnlockTimeFieldNumber = 3;

	private long UnlockTime_;

	public const int HighestScoreFieldNumber = 4;

	private int HighestScore_;

	public const int RewardFieldNumber = 5;

	private int Reward_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSpringFestivalLionDanceInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSpringFestivalLionDanceInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public long UnlockTime
	{
		get
		{
			return UnlockTime_;
		}
		set
		{
			UnlockTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HighestScore
	{
		get
		{
			return HighestScore_;
		}
		set
		{
			HighestScore_ = value;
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
	public ConfigDataSpringFestivalLionDanceInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSpringFestivalLionDanceInfo(ConfigDataSpringFestivalLionDanceInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		UnlockTime_ = p1.UnlockTime_;
		HighestScore_ = p1.HighestScore_;
		Reward_ = p1.Reward_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSpringFestivalLionDanceInfo Clone()
	{
		return new ConfigDataSpringFestivalLionDanceInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSpringFestivalLionDanceInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSpringFestivalLionDanceInfo p1)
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
		if (UnlockTime != p1.UnlockTime)
		{
			return false;
		}
		if (HighestScore != p1.HighestScore)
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
		if (UnlockTime != 0L)
		{
			num ^= UnlockTime.GetHashCode();
		}
		if (HighestScore != 0)
		{
			num ^= HighestScore.GetHashCode();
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
		if (UnlockTime != 0L)
		{
			p1.WriteRawTag(24);
			p1.WriteInt64(UnlockTime);
		}
		if (HighestScore != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(HighestScore);
		}
		if (Reward != 0)
		{
			p1.WriteRawTag(40);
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
		if (UnlockTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(UnlockTime);
		}
		if (HighestScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HighestScore);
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
	public void MergeFrom(ConfigDataSpringFestivalLionDanceInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.UnlockTime != 0L)
			{
				UnlockTime = p1.UnlockTime;
			}
			if (p1.HighestScore != 0)
			{
				HighestScore = p1.HighestScore;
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
				UnlockTime = p1.ReadInt64();
				break;
			case 32u:
				HighestScore = p1.ReadInt32();
				break;
			case 40u:
				Reward = p1.ReadInt32();
				break;
			}
		}
	}
}
