using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataDiceTableRewardInfo : IMessage<ConfigDataDiceTableRewardInfo>, IMessage, IEquatable<ConfigDataDiceTableRewardInfo>, IDeepCloneable<ConfigDataDiceTableRewardInfo>
{
	private static readonly MessageParser<ConfigDataDiceTableRewardInfo> _parser = new MessageParser<ConfigDataDiceTableRewardInfo>(() => new ConfigDataDiceTableRewardInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int RewardFieldNumber = 3;

	private int Reward_;

	public const int IsLuckyItemFieldNumber = 4;

	private int IsLuckyItem_;

	public const int OperationIDFieldNumber = 5;

	private int OperationID_;

	public const int SlotIndexFieldNumber = 6;

	private int SlotIndex_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataDiceTableRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataDiceTableRewardInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int IsLuckyItem
	{
		get
		{
			return IsLuckyItem_;
		}
		set
		{
			IsLuckyItem_ = value;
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
	public int SlotIndex
	{
		get
		{
			return SlotIndex_;
		}
		set
		{
			SlotIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataDiceTableRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataDiceTableRewardInfo(ConfigDataDiceTableRewardInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Reward_ = _1.Reward_;
		IsLuckyItem_ = _1.IsLuckyItem_;
		OperationID_ = _1.OperationID_;
		SlotIndex_ = _1.SlotIndex_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataDiceTableRewardInfo Clone()
	{
		return new ConfigDataDiceTableRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataDiceTableRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataDiceTableRewardInfo _1)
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
		if (IsLuckyItem != _1.IsLuckyItem)
		{
			return false;
		}
		if (OperationID != _1.OperationID)
		{
			return false;
		}
		if (SlotIndex != _1.SlotIndex)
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
		if (IsLuckyItem != 0)
		{
			num ^= IsLuckyItem.GetHashCode();
		}
		if (OperationID != 0)
		{
			num ^= OperationID.GetHashCode();
		}
		if (SlotIndex != 0)
		{
			num ^= SlotIndex.GetHashCode();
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
		if (IsLuckyItem != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(IsLuckyItem);
		}
		if (OperationID != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(OperationID);
		}
		if (SlotIndex != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(SlotIndex);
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
		if (IsLuckyItem != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IsLuckyItem);
		}
		if (OperationID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OperationID);
		}
		if (SlotIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlotIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataDiceTableRewardInfo _1)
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
			if (_1.IsLuckyItem != 0)
			{
				IsLuckyItem = _1.IsLuckyItem;
			}
			if (_1.OperationID != 0)
			{
				OperationID = _1.OperationID;
			}
			if (_1.SlotIndex != 0)
			{
				SlotIndex = _1.SlotIndex;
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
				IsLuckyItem = _1.ReadInt32();
				break;
			case 40u:
				OperationID = _1.ReadInt32();
				break;
			case 48u:
				SlotIndex = _1.ReadInt32();
				break;
			}
		}
	}
}
