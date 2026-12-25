using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataArenaVictoryPointsRewardInfo : IMessage<ConfigDataArenaVictoryPointsRewardInfo>, IMessage, IEquatable<ConfigDataArenaVictoryPointsRewardInfo>, IDeepCloneable<ConfigDataArenaVictoryPointsRewardInfo>
{
	private static readonly MessageParser<ConfigDataArenaVictoryPointsRewardInfo> _parser = new MessageParser<ConfigDataArenaVictoryPointsRewardInfo>(() => new ConfigDataArenaVictoryPointsRewardInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int RewardFieldNumber = 3;

	private int Reward_;

	public const int VictoryPointsFieldNumber = 4;

	private int VictoryPoints_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataArenaVictoryPointsRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataArenaVictoryPointsRewardInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int VictoryPoints
	{
		get
		{
			return VictoryPoints_;
		}
		set
		{
			VictoryPoints_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataArenaVictoryPointsRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataArenaVictoryPointsRewardInfo(ConfigDataArenaVictoryPointsRewardInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Reward_ = p1.Reward_;
		VictoryPoints_ = p1.VictoryPoints_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataArenaVictoryPointsRewardInfo Clone()
	{
		return new ConfigDataArenaVictoryPointsRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataArenaVictoryPointsRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataArenaVictoryPointsRewardInfo p1)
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
		if (Reward != p1.Reward)
		{
			return false;
		}
		if (VictoryPoints != p1.VictoryPoints)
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
		if (Reward != 0)
		{
			num ^= Reward.GetHashCode();
		}
		if (VictoryPoints != 0)
		{
			num ^= VictoryPoints.GetHashCode();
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
		if (Reward != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Reward);
		}
		if (VictoryPoints != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(VictoryPoints);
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
		if (Reward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Reward);
		}
		if (VictoryPoints != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(VictoryPoints);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataArenaVictoryPointsRewardInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Reward != 0)
			{
				Reward = p1.Reward;
			}
			if (p1.VictoryPoints != 0)
			{
				VictoryPoints = p1.VictoryPoints;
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
				Reward = p1.ReadInt32();
				break;
			case 32u:
				VictoryPoints = p1.ReadInt32();
				break;
			}
		}
	}
}
