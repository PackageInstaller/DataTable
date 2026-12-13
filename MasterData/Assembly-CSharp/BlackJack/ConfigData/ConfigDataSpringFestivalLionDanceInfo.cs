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
	public ConfigDataSpringFestivalLionDanceInfo(ConfigDataSpringFestivalLionDanceInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		UnlockTime_ = _1.UnlockTime_;
		HighestScore_ = _1.HighestScore_;
		Reward_ = _1.Reward_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSpringFestivalLionDanceInfo Clone()
	{
		return new ConfigDataSpringFestivalLionDanceInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSpringFestivalLionDanceInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSpringFestivalLionDanceInfo _1)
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
		if (UnlockTime != _1.UnlockTime)
		{
			return false;
		}
		if (HighestScore != _1.HighestScore)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (UnlockTime != 0L)
		{
			_1.WriteRawTag(24);
			_1.WriteInt64(UnlockTime);
		}
		if (HighestScore != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(HighestScore);
		}
		if (Reward != 0)
		{
			_1.WriteRawTag(40);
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
	public void MergeFrom(ConfigDataSpringFestivalLionDanceInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.UnlockTime != 0L)
			{
				UnlockTime = _1.UnlockTime;
			}
			if (_1.HighestScore != 0)
			{
				HighestScore = _1.HighestScore;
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
				UnlockTime = _1.ReadInt64();
				break;
			case 32u:
				HighestScore = _1.ReadInt32();
				break;
			case 40u:
				Reward = _1.ReadInt32();
				break;
			}
		}
	}
}
