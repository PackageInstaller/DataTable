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
	public ConfigDataDiceAroundRewardInfo(ConfigDataDiceAroundRewardInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Around_ = _1.Around_;
		Reward_ = _1.Reward_;
		OperationID_ = _1.OperationID_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataDiceAroundRewardInfo Clone()
	{
		return new ConfigDataDiceAroundRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataDiceAroundRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataDiceAroundRewardInfo _1)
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
		if (Around != _1.Around)
		{
			return false;
		}
		if (Reward != _1.Reward)
		{
			return false;
		}
		if (OperationID != _1.OperationID)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Around != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Around);
		}
		if (Reward != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Reward);
		}
		if (OperationID != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(OperationID);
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
	public void MergeFrom(ConfigDataDiceAroundRewardInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Around != 0)
			{
				Around = _1.Around;
			}
			if (_1.Reward != 0)
			{
				Reward = _1.Reward;
			}
			if (_1.OperationID != 0)
			{
				OperationID = _1.OperationID;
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
				Around = _1.ReadInt32();
				break;
			case 32u:
				Reward = _1.ReadInt32();
				break;
			case 40u:
				OperationID = _1.ReadInt32();
				break;
			}
		}
	}
}
