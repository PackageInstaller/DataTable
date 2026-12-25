using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataAccumulateSelectCardMilestoneInfo : IMessage<ConfigDataAccumulateSelectCardMilestoneInfo>, IMessage, IEquatable<ConfigDataAccumulateSelectCardMilestoneInfo>, IDeepCloneable<ConfigDataAccumulateSelectCardMilestoneInfo>
{
	private int m_maxSelectCardCount;

	private int m_relatedPhaseId;

	private static readonly MessageParser<ConfigDataAccumulateSelectCardMilestoneInfo> _parser = new MessageParser<ConfigDataAccumulateSelectCardMilestoneInfo>(() => new ConfigDataAccumulateSelectCardMilestoneInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SelectCardRewardsFieldNumber = 3;

	private static readonly FieldCodec<AccumulateSelectCardReward> _repeated_SelectCardRewards_codec = FieldCodec.ForMessage(26u, AccumulateSelectCardReward.Parser);

	private RepeatedField<AccumulateSelectCardReward> SelectCardRewards_ = CommonFields.DefaultAccumulateSelectCardRewards;

	public const int MilestoneRewardFieldNumber = 4;

	private int MilestoneReward_;

	public const int DescStrKeyFieldNumber = 5;

	private string DescStrKey_ = "";

	public static bool AllHasInit { get; set; }

	public bool HasInit { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataAccumulateSelectCardMilestoneInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataAccumulateSelectCardMilestoneInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<AccumulateSelectCardReward> SelectCardRewards => SelectCardRewards_;

	[DebuggerNonUserCode]
	public int MilestoneReward
	{
		get
		{
			return MilestoneReward_;
		}
		set
		{
			MilestoneReward_ = value;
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

	public string Desc => ConfigDataUtils._0024Shb(DescStrKey);

	public void MilestoneMaxSelectCardCountSet(int p1)
	{
		m_maxSelectCardCount = p1;
	}

	public int MilestoneMaxSelectCardCountGet()
	{
		ConfigDataLoader.Instance.GetAllConfigDataAccumulateSelectCardMilestoneInfo();
		return m_maxSelectCardCount;
	}

	public void RelatedPhaseIdSet(int p1)
	{
		m_relatedPhaseId = p1;
	}

	public int RelatedPhaseIdGet()
	{
		ConfigDataLoader.Instance.GetAllConfigDataAccumulateSelectCardMilestoneInfo();
		return m_relatedPhaseId;
	}

	[DebuggerNonUserCode]
	public ConfigDataAccumulateSelectCardMilestoneInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataAccumulateSelectCardMilestoneInfo(ConfigDataAccumulateSelectCardMilestoneInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		SelectCardRewards_ = p1.SelectCardRewards_.Clone();
		MilestoneReward_ = p1.MilestoneReward_;
		DescStrKey_ = p1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataAccumulateSelectCardMilestoneInfo Clone()
	{
		return new ConfigDataAccumulateSelectCardMilestoneInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataAccumulateSelectCardMilestoneInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataAccumulateSelectCardMilestoneInfo p1)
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
		if (!SelectCardRewards_.Equals(p1.SelectCardRewards_))
		{
			return false;
		}
		if (MilestoneReward != p1.MilestoneReward)
		{
			return false;
		}
		if (DescStrKey != p1.DescStrKey)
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
		num ^= SelectCardRewards_.GetHashCode();
		if (MilestoneReward != 0)
		{
			num ^= MilestoneReward.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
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
		SelectCardRewards_.WriteTo(p1, _repeated_SelectCardRewards_codec);
		if (MilestoneReward != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(MilestoneReward);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(DescStrKey);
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
		num += SelectCardRewards_.CalculateSize(_repeated_SelectCardRewards_codec);
		if (MilestoneReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MilestoneReward);
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataAccumulateSelectCardMilestoneInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (SelectCardRewards_ == CommonFields.DefaultAccumulateSelectCardRewards)
		{
			SelectCardRewards_ = CommonFields.TempAccumulateSelectCardRewards;
			SelectCardRewards_.Add(p1.SelectCardRewards_);
			if (SelectCardRewards_.Count != 0)
			{
				CommonFields.TempAccumulateSelectCardRewards = new RepeatedField<AccumulateSelectCardReward>();
			}
			else
			{
				SelectCardRewards_ = CommonFields.DefaultAccumulateSelectCardRewards;
			}
		}
		else
		{
			SelectCardRewards_.Add(p1.SelectCardRewards_);
		}
		if (p1.MilestoneReward != 0)
		{
			MilestoneReward = p1.MilestoneReward;
		}
		if (p1.DescStrKey.Length != 0)
		{
			DescStrKey = p1.DescStrKey;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
			case 26u:
				if (SelectCardRewards_ == CommonFields.DefaultAccumulateSelectCardRewards)
				{
					SelectCardRewards_ = CommonFields.TempAccumulateSelectCardRewards;
					SelectCardRewards_.AddEntriesFrom(p1, _repeated_SelectCardRewards_codec);
					if (SelectCardRewards_.Count != 0)
					{
						CommonFields.TempAccumulateSelectCardRewards = new RepeatedField<AccumulateSelectCardReward>();
					}
					else
					{
						SelectCardRewards_ = CommonFields.DefaultAccumulateSelectCardRewards;
					}
				}
				else
				{
					SelectCardRewards_.AddEntriesFrom(p1, _repeated_SelectCardRewards_codec);
				}
				break;
			case 32u:
				MilestoneReward = p1.ReadInt32();
				break;
			case 42u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
