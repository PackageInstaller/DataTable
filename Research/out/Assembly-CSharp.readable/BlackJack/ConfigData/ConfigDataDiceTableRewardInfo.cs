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
	public ConfigDataDiceTableRewardInfo(ConfigDataDiceTableRewardInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Reward_ = p1.Reward_;
		IsLuckyItem_ = p1.IsLuckyItem_;
		OperationID_ = p1.OperationID_;
		SlotIndex_ = p1.SlotIndex_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataDiceTableRewardInfo Clone()
	{
		return new ConfigDataDiceTableRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataDiceTableRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataDiceTableRewardInfo p1)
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
		if (IsLuckyItem != p1.IsLuckyItem)
		{
			return false;
		}
		if (OperationID != p1.OperationID)
		{
			return false;
		}
		if (SlotIndex != p1.SlotIndex)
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
		if (IsLuckyItem != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(IsLuckyItem);
		}
		if (OperationID != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(OperationID);
		}
		if (SlotIndex != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(SlotIndex);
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
	public void MergeFrom(ConfigDataDiceTableRewardInfo p1)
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
			if (p1.IsLuckyItem != 0)
			{
				IsLuckyItem = p1.IsLuckyItem;
			}
			if (p1.OperationID != 0)
			{
				OperationID = p1.OperationID;
			}
			if (p1.SlotIndex != 0)
			{
				SlotIndex = p1.SlotIndex;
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
				IsLuckyItem = p1.ReadInt32();
				break;
			case 40u:
				OperationID = p1.ReadInt32();
				break;
			case 48u:
				SlotIndex = p1.ReadInt32();
				break;
			}
		}
	}
}
