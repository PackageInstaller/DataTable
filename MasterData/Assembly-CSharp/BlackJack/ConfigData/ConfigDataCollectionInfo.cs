using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCollectionInfo : IMessage<ConfigDataCollectionInfo>, IMessage, IEquatable<ConfigDataCollectionInfo>, IDeepCloneable<ConfigDataCollectionInfo>
{
	private static readonly MessageParser<ConfigDataCollectionInfo> _parser = new MessageParser<ConfigDataCollectionInfo>(() => new ConfigDataCollectionInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ActivityIdFieldNumber = 3;

	private int ActivityId_;

	public const int ItemIdFieldNumber = 4;

	private int ItemId_;

	public const int RewardFieldNumber = 5;

	private int Reward_;

	public const int DescStrKeyFieldNumber = 6;

	private string DescStrKey_ = "";

	public const int GetPathStrKeyFieldNumber = 7;

	private string GetPathStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCollectionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCollectionInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int ActivityId
	{
		get
		{
			return ActivityId_;
		}
		set
		{
			ActivityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ItemId
	{
		get
		{
			return ItemId_;
		}
		set
		{
			ItemId_ = value;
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
	public string DescStrKey
	{
		get
		{
			return DescStrKey_;
		}
		set
		{
			DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string ItemDesc => ConfigDataUtils._0024Shb(DescStrKey);

	[DebuggerNonUserCode]
	public string GetPathStrKey
	{
		get
		{
			return GetPathStrKey_;
		}
		set
		{
			GetPathStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string GetPathText => ConfigDataUtils._0024Shb(GetPathStrKey);

	[DebuggerNonUserCode]
	public ConfigDataCollectionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCollectionInfo(ConfigDataCollectionInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ActivityId_ = p1.ActivityId_;
		ItemId_ = p1.ItemId_;
		Reward_ = p1.Reward_;
		DescStrKey_ = p1.DescStrKey_;
		GetPathStrKey_ = p1.GetPathStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCollectionInfo Clone()
	{
		return new ConfigDataCollectionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCollectionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCollectionInfo p1)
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
		if (ActivityId != p1.ActivityId)
		{
			return false;
		}
		if (ItemId != p1.ItemId)
		{
			return false;
		}
		if (Reward != p1.Reward)
		{
			return false;
		}
		if (DescStrKey != p1.DescStrKey)
		{
			return false;
		}
		if (GetPathStrKey != p1.GetPathStrKey)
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
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (ItemId != 0)
		{
			num ^= ItemId.GetHashCode();
		}
		if (Reward != 0)
		{
			num ^= Reward.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
		}
		if (GetPathStrKey.Length != 0)
		{
			num ^= GetPathStrKey.GetHashCode();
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
		if (ActivityId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ActivityId);
		}
		if (ItemId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(ItemId);
		}
		if (Reward != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Reward);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(DescStrKey);
		}
		if (GetPathStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(GetPathStrKey);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (ItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemId);
		}
		if (Reward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Reward);
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (GetPathStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GetPathStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCollectionInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.ActivityId != 0)
			{
				ActivityId = p1.ActivityId;
			}
			if (p1.ItemId != 0)
			{
				ItemId = p1.ItemId;
			}
			if (p1.Reward != 0)
			{
				Reward = p1.Reward;
			}
			if (p1.DescStrKey.Length != 0)
			{
				DescStrKey = p1.DescStrKey;
			}
			if (p1.GetPathStrKey.Length != 0)
			{
				GetPathStrKey = p1.GetPathStrKey;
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
				ActivityId = p1.ReadInt32();
				break;
			case 32u:
				ItemId = p1.ReadInt32();
				break;
			case 40u:
				Reward = p1.ReadInt32();
				break;
			case 50u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			case 58u:
				GetPathStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
