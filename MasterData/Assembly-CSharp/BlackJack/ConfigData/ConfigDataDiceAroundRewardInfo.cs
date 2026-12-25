using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataDiceAroundRewardInfo : IMessage<ConfigDataDiceAroundRewardInfo>, IMessage, IEquatable<ConfigDataDiceAroundRewardInfo>, IDeepCloneable<ConfigDataDiceAroundRewardInfo>
{
	private static readonly MessageParser<ConfigDataDiceAroundRewardInfo> _parser = new MessageParser<ConfigDataDiceAroundRewardInfo>(() => new ConfigDataDiceAroundRewardInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int AroundFieldNumber = 3;

	private int Around_;

	public const int RewardFieldNumber = 4;

	private int Reward_;

	public const int OperationIDFieldNumber = 5;

	private int OperationID_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataDiceAroundRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataDiceAroundRewardInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Around
	{
		get
		{
			return Around_;
		}
		set
		{
			Around_ = value;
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
	public int OperationID
	{
		get
		{
			return OperationID_;
		}
		set
		{
			OperationID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataDiceAroundRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataDiceAroundRewardInfo(ConfigDataDiceAroundRewardInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Around_ = p1.Around_;
		Reward_ = p1.Reward_;
		OperationID_ = p1.OperationID_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataDiceAroundRewardInfo Clone()
	{
		return new ConfigDataDiceAroundRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataDiceAroundRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataDiceAroundRewardInfo p1)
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
		if (Around != p1.Around)
		{
			return false;
		}
		if (Reward != p1.Reward)
		{
			return false;
		}
		if (OperationID != p1.OperationID)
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
		if (Around != 0)
		{
			num ^= Around.GetHashCode();
		}
		if (Reward != 0)
		{
			num ^= Reward.GetHashCode();
		}
		if (OperationID != 0)
		{
			num ^= OperationID.GetHashCode();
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
		if (Around != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Around);
		}
		if (Reward != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Reward);
		}
		if (OperationID != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(OperationID);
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
		if (Around != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Around);
		}
		if (Reward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Reward);
		}
		if (OperationID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OperationID);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataDiceAroundRewardInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Around != 0)
			{
				Around = p1.Around;
			}
			if (p1.Reward != 0)
			{
				Reward = p1.Reward;
			}
			if (p1.OperationID != 0)
			{
				OperationID = p1.OperationID;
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
				Around = p1.ReadInt32();
				break;
			case 32u:
				Reward = p1.ReadInt32();
				break;
			case 40u:
				OperationID = p1.ReadInt32();
				break;
			}
		}
	}
}
