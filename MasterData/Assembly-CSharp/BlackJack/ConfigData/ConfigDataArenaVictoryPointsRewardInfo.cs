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
	public ConfigDataArenaVictoryPointsRewardInfo(ConfigDataArenaVictoryPointsRewardInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Reward_ = _1.Reward_;
		VictoryPoints_ = _1.VictoryPoints_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataArenaVictoryPointsRewardInfo Clone()
	{
		return new ConfigDataArenaVictoryPointsRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataArenaVictoryPointsRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataArenaVictoryPointsRewardInfo _1)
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
		if (Reward != _1.Reward)
		{
			return false;
		}
		if (VictoryPoints != _1.VictoryPoints)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Reward != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Reward);
		}
		if (VictoryPoints != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(VictoryPoints);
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
	public void MergeFrom(ConfigDataArenaVictoryPointsRewardInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Reward != 0)
			{
				Reward = _1.Reward;
			}
			if (_1.VictoryPoints != 0)
			{
				VictoryPoints = _1.VictoryPoints;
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
				Reward = _1.ReadInt32();
				break;
			case 32u:
				VictoryPoints = _1.ReadInt32();
				break;
			}
		}
	}
}
