using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataShrineAccumulateReward : IMessage<ConfigDataShrineAccumulateReward>, IMessage, IEquatable<ConfigDataShrineAccumulateReward>, IDeepCloneable<ConfigDataShrineAccumulateReward>
{
	private static readonly MessageParser<ConfigDataShrineAccumulateReward> _parser = new MessageParser<ConfigDataShrineAccumulateReward>(() => new ConfigDataShrineAccumulateReward());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CountFieldNumber = 3;

	private int Count_;

	public const int RewardIDFieldNumber = 4;

	private int RewardID_;

	public const int WordsStrKeyFieldNumber = 5;

	private string WordsStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataShrineAccumulateReward> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataShrineAccumulateRewardReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Count
	{
		get
		{
			return Count_;
		}
		set
		{
			Count_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RewardID
	{
		get
		{
			return RewardID_;
		}
		set
		{
			RewardID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string WordsStrKey
	{
		get
		{
			return WordsStrKey_;
		}
		set
		{
			WordsStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Words => ConfigDataUtils._0024Shb(WordsStrKey);

	[DebuggerNonUserCode]
	public ConfigDataShrineAccumulateReward()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataShrineAccumulateReward(ConfigDataShrineAccumulateReward p1)
		: this()
	{
		ID_ = p1.ID_;
		Count_ = p1.Count_;
		RewardID_ = p1.RewardID_;
		WordsStrKey_ = p1.WordsStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataShrineAccumulateReward Clone()
	{
		return new ConfigDataShrineAccumulateReward(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataShrineAccumulateReward);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataShrineAccumulateReward p1)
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
		if (Count != p1.Count)
		{
			return false;
		}
		if (RewardID != p1.RewardID)
		{
			return false;
		}
		if (WordsStrKey != p1.WordsStrKey)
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
		if (Count != 0)
		{
			num ^= Count.GetHashCode();
		}
		if (RewardID != 0)
		{
			num ^= RewardID.GetHashCode();
		}
		if (WordsStrKey.Length != 0)
		{
			num ^= WordsStrKey.GetHashCode();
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
		if (Count != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Count);
		}
		if (RewardID != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(RewardID);
		}
		if (WordsStrKey.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(WordsStrKey);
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
		if (Count != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Count);
		}
		if (RewardID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardID);
		}
		if (WordsStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(WordsStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataShrineAccumulateReward p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Count != 0)
			{
				Count = p1.Count;
			}
			if (p1.RewardID != 0)
			{
				RewardID = p1.RewardID;
			}
			if (p1.WordsStrKey.Length != 0)
			{
				WordsStrKey = p1.WordsStrKey;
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
				Count = p1.ReadInt32();
				break;
			case 32u:
				RewardID = p1.ReadInt32();
				break;
			case 42u:
				WordsStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
