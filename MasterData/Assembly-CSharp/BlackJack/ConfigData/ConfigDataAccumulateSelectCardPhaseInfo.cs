using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataAccumulateSelectCardPhaseInfo : IMessage<ConfigDataAccumulateSelectCardPhaseInfo>, IMessage, IEquatable<ConfigDataAccumulateSelectCardPhaseInfo>, IDeepCloneable<ConfigDataAccumulateSelectCardPhaseInfo>
{
	private int m_maxSelectCardCount;

	private static readonly MessageParser<ConfigDataAccumulateSelectCardPhaseInfo> _parser = new MessageParser<ConfigDataAccumulateSelectCardPhaseInfo>(() => new ConfigDataAccumulateSelectCardPhaseInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NextPhaseIdFieldNumber = 3;

	private int NextPhaseId_;

	public const int MilestoneIdListFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_MilestoneIdList_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> MilestoneIdList_ = CommonFields.DefaultInts;

	public const int PhaseRewardFieldNumber = 5;

	private int PhaseReward_;

	public const int DurationFieldNumber = 6;

	private int Duration_;

	public const int BGImageResPathFieldNumber = 7;

	private string BGImageResPath_ = "";

	public const int DescStrKeyFieldNumber = 8;

	private string DescStrKey_ = "";

	public static bool AllHasInit { get; set; }

	public bool HasInit { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataAccumulateSelectCardPhaseInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataAccumulateSelectCardPhaseInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int NextPhaseId
	{
		get
		{
			return NextPhaseId_;
		}
		set
		{
			NextPhaseId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> MilestoneIdList => MilestoneIdList_;

	[DebuggerNonUserCode]
	public int PhaseReward
	{
		get
		{
			return PhaseReward_;
		}
		set
		{
			PhaseReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Duration
	{
		get
		{
			return Duration_;
		}
		set
		{
			Duration_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string BGImageResPath
	{
		get
		{
			return BGImageResPath_;
		}
		set
		{
			BGImageResPath_ = ProtoPreconditions.CheckNotNull(value, "value");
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

	public void PhaseMaxSelectCardCountSet(int p1)
	{
		m_maxSelectCardCount = p1;
	}

	public int PhaseMaxSelectCardCountGet()
	{
		ConfigDataLoader.Instance.GetAllConfigDataAccumulateSelectCardPhaseInfo();
		return m_maxSelectCardCount;
	}

	[DebuggerNonUserCode]
	public ConfigDataAccumulateSelectCardPhaseInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataAccumulateSelectCardPhaseInfo(ConfigDataAccumulateSelectCardPhaseInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		NextPhaseId_ = p1.NextPhaseId_;
		MilestoneIdList_ = p1.MilestoneIdList_.Clone();
		PhaseReward_ = p1.PhaseReward_;
		Duration_ = p1.Duration_;
		BGImageResPath_ = p1.BGImageResPath_;
		DescStrKey_ = p1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataAccumulateSelectCardPhaseInfo Clone()
	{
		return new ConfigDataAccumulateSelectCardPhaseInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataAccumulateSelectCardPhaseInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataAccumulateSelectCardPhaseInfo p1)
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
		if (NextPhaseId != p1.NextPhaseId)
		{
			return false;
		}
		if (!MilestoneIdList_.Equals(p1.MilestoneIdList_))
		{
			return false;
		}
		if (PhaseReward != p1.PhaseReward)
		{
			return false;
		}
		if (Duration != p1.Duration)
		{
			return false;
		}
		if (BGImageResPath != p1.BGImageResPath)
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
		if (NextPhaseId != 0)
		{
			num ^= NextPhaseId.GetHashCode();
		}
		num ^= MilestoneIdList_.GetHashCode();
		if (PhaseReward != 0)
		{
			num ^= PhaseReward.GetHashCode();
		}
		if (Duration != 0)
		{
			num ^= Duration.GetHashCode();
		}
		if (BGImageResPath.Length != 0)
		{
			num ^= BGImageResPath.GetHashCode();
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
		if (NextPhaseId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(NextPhaseId);
		}
		MilestoneIdList_.WriteTo(p1, _repeated_MilestoneIdList_codec);
		if (PhaseReward != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(PhaseReward);
		}
		if (Duration != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(Duration);
		}
		if (BGImageResPath.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(BGImageResPath);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(66);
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
		if (NextPhaseId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NextPhaseId);
		}
		num += MilestoneIdList_.CalculateSize(_repeated_MilestoneIdList_codec);
		if (PhaseReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PhaseReward);
		}
		if (Duration != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Duration);
		}
		if (BGImageResPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BGImageResPath);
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
	public void MergeFrom(ConfigDataAccumulateSelectCardPhaseInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.NextPhaseId != 0)
		{
			NextPhaseId = p1.NextPhaseId;
		}
		if (MilestoneIdList_ == CommonFields.DefaultInts)
		{
			MilestoneIdList_ = CommonFields.TempInts;
			MilestoneIdList_.Add(p1.MilestoneIdList_);
			if (MilestoneIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				MilestoneIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			MilestoneIdList_.Add(p1.MilestoneIdList_);
		}
		if (p1.PhaseReward != 0)
		{
			PhaseReward = p1.PhaseReward;
		}
		if (p1.Duration != 0)
		{
			Duration = p1.Duration;
		}
		if (p1.BGImageResPath.Length != 0)
		{
			BGImageResPath = p1.BGImageResPath;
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
			case 24u:
				NextPhaseId = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (MilestoneIdList_ == CommonFields.DefaultInts)
				{
					MilestoneIdList_ = CommonFields.TempInts;
					MilestoneIdList_.AddEntriesFrom(p1, _repeated_MilestoneIdList_codec);
					if (MilestoneIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						MilestoneIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					MilestoneIdList_.AddEntriesFrom(p1, _repeated_MilestoneIdList_codec);
				}
				break;
			case 40u:
				PhaseReward = p1.ReadInt32();
				break;
			case 48u:
				Duration = p1.ReadInt32();
				break;
			case 58u:
				BGImageResPath = string.Intern(p1.ReadString());
				break;
			case 66u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
