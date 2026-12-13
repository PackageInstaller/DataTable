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

	public string Words => ConfigDataUtils._0024MGb(WordsStrKey);

	[DebuggerNonUserCode]
	public ConfigDataShrineAccumulateReward()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataShrineAccumulateReward(ConfigDataShrineAccumulateReward _1)
		: this()
	{
		ID_ = _1.ID_;
		Count_ = _1.Count_;
		RewardID_ = _1.RewardID_;
		WordsStrKey_ = _1.WordsStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataShrineAccumulateReward Clone()
	{
		return new ConfigDataShrineAccumulateReward(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataShrineAccumulateReward);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataShrineAccumulateReward _1)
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
		if (Count != _1.Count)
		{
			return false;
		}
		if (RewardID != _1.RewardID)
		{
			return false;
		}
		if (WordsStrKey != _1.WordsStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Count != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Count);
		}
		if (RewardID != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(RewardID);
		}
		if (WordsStrKey.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(WordsStrKey);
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
	public void MergeFrom(ConfigDataShrineAccumulateReward _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Count != 0)
			{
				Count = _1.Count;
			}
			if (_1.RewardID != 0)
			{
				RewardID = _1.RewardID;
			}
			if (_1.WordsStrKey.Length != 0)
			{
				WordsStrKey = _1.WordsStrKey;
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
				Count = _1.ReadInt32();
				break;
			case 32u:
				RewardID = _1.ReadInt32();
				break;
			case 42u:
				WordsStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
