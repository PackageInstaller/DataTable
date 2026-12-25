using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTianDiZhanJiScoreRewardInfo : IMessage<ConfigDataTianDiZhanJiScoreRewardInfo>, IMessage, IEquatable<ConfigDataTianDiZhanJiScoreRewardInfo>, IDeepCloneable<ConfigDataTianDiZhanJiScoreRewardInfo>
{
	private static readonly MessageParser<ConfigDataTianDiZhanJiScoreRewardInfo> _parser = new MessageParser<ConfigDataTianDiZhanJiScoreRewardInfo>(() => new ConfigDataTianDiZhanJiScoreRewardInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ScoreFieldNumber = 3;

	private int Score_;

	public const int RewardFieldNumber = 4;

	private int Reward_;

	public const int EntryIdFieldNumber = 5;

	private int EntryId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTianDiZhanJiScoreRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTianDiZhanJiScoreRewardInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Score
	{
		get
		{
			return Score_;
		}
		set
		{
			Score_ = value;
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
	public int EntryId
	{
		get
		{
			return EntryId_;
		}
		set
		{
			EntryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataTianDiZhanJiScoreRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTianDiZhanJiScoreRewardInfo(ConfigDataTianDiZhanJiScoreRewardInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Score_ = p1.Score_;
		Reward_ = p1.Reward_;
		EntryId_ = p1.EntryId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTianDiZhanJiScoreRewardInfo Clone()
	{
		return new ConfigDataTianDiZhanJiScoreRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataTianDiZhanJiScoreRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTianDiZhanJiScoreRewardInfo p1)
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
		if (Score != p1.Score)
		{
			return false;
		}
		if (Reward != p1.Reward)
		{
			return false;
		}
		if (EntryId != p1.EntryId)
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
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		if (Reward != 0)
		{
			num ^= Reward.GetHashCode();
		}
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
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
		if (Score != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Score);
		}
		if (Reward != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Reward);
		}
		if (EntryId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(EntryId);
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
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (Reward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Reward);
		}
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTianDiZhanJiScoreRewardInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Score != 0)
			{
				Score = p1.Score;
			}
			if (p1.Reward != 0)
			{
				Reward = p1.Reward;
			}
			if (p1.EntryId != 0)
			{
				EntryId = p1.EntryId;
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
				Score = p1.ReadInt32();
				break;
			case 32u:
				Reward = p1.ReadInt32();
				break;
			case 40u:
				EntryId = p1.ReadInt32();
				break;
			}
		}
	}
}
