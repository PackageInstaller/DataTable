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

	public string Desc => ConfigDataUtils._0024kGb(DescStrKey);

	public void PhaseMaxSelectCardCountSet(int _1)
	{
		m_maxSelectCardCount = _1;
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
	public ConfigDataAccumulateSelectCardPhaseInfo(ConfigDataAccumulateSelectCardPhaseInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		NextPhaseId_ = _1.NextPhaseId_;
		MilestoneIdList_ = _1.MilestoneIdList_.Clone();
		PhaseReward_ = _1.PhaseReward_;
		Duration_ = _1.Duration_;
		BGImageResPath_ = _1.BGImageResPath_;
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataAccumulateSelectCardPhaseInfo Clone()
	{
		return new ConfigDataAccumulateSelectCardPhaseInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataAccumulateSelectCardPhaseInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataAccumulateSelectCardPhaseInfo _1)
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
		if (NextPhaseId != _1.NextPhaseId)
		{
			return false;
		}
		if (!MilestoneIdList_.Equals(_1.MilestoneIdList_))
		{
			return false;
		}
		if (PhaseReward != _1.PhaseReward)
		{
			return false;
		}
		if (Duration != _1.Duration)
		{
			return false;
		}
		if (BGImageResPath != _1.BGImageResPath)
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (NextPhaseId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(NextPhaseId);
		}
		MilestoneIdList_.WriteTo(_1, _repeated_MilestoneIdList_codec);
		if (PhaseReward != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(PhaseReward);
		}
		if (Duration != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(Duration);
		}
		if (BGImageResPath.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(BGImageResPath);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(DescStrKey);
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
	public void MergeFrom(ConfigDataAccumulateSelectCardPhaseInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.NextPhaseId != 0)
		{
			NextPhaseId = _1.NextPhaseId;
		}
		if (MilestoneIdList_ == CommonFields.DefaultInts)
		{
			MilestoneIdList_ = CommonFields.TempInts;
			MilestoneIdList_.Add(_1.MilestoneIdList_);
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
			MilestoneIdList_.Add(_1.MilestoneIdList_);
		}
		if (_1.PhaseReward != 0)
		{
			PhaseReward = _1.PhaseReward;
		}
		if (_1.Duration != 0)
		{
			Duration = _1.Duration;
		}
		if (_1.BGImageResPath.Length != 0)
		{
			BGImageResPath = _1.BGImageResPath;
		}
		if (_1.DescStrKey.Length != 0)
		{
			DescStrKey = _1.DescStrKey;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				NextPhaseId = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (MilestoneIdList_ == CommonFields.DefaultInts)
				{
					MilestoneIdList_ = CommonFields.TempInts;
					MilestoneIdList_.AddEntriesFrom(_1, _repeated_MilestoneIdList_codec);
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
					MilestoneIdList_.AddEntriesFrom(_1, _repeated_MilestoneIdList_codec);
				}
				break;
			case 40u:
				PhaseReward = _1.ReadInt32();
				break;
			case 48u:
				Duration = _1.ReadInt32();
				break;
			case 58u:
				BGImageResPath = string.Intern(_1.ReadString());
				break;
			case 66u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
