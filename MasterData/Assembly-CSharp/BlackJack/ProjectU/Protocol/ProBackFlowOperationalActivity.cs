using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBackFlowOperationalActivity : IMessage<ProBackFlowOperationalActivity>, IMessage, IEquatable<ProBackFlowOperationalActivity>, IDeepCloneable<ProBackFlowOperationalActivity>
{
	private static readonly MessageParser<ProBackFlowOperationalActivity> _parser = new MessageParser<ProBackFlowOperationalActivity>(() => new ProBackFlowOperationalActivity());

	private UnknownFieldSet _unknownFields;

	public const int LastLoginTimeFieldNumber = 1;

	private long LastLoginTime_;

	public const int LoginDaysFieldNumber = 2;

	private int LoginDays_;

	public const int RewardClaimsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_RewardClaims_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> RewardClaims_ = new RepeatedField<int>();

	public const int MissionsFieldNumber = 4;

	private static readonly FieldCodec<ProOperationalActivityEmbedMission> _repeated_Missions_codec = FieldCodec.ForMessage(34u, ProOperationalActivityEmbedMission.Parser);

	private readonly RepeatedField<ProOperationalActivityEmbedMission> Missions_ = new RepeatedField<ProOperationalActivityEmbedMission>();

	public const int MissionScoreFieldNumber = 6;

	private int MissionScore_;

	public const int MissionRewardClaimsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_MissionRewardClaims_codec = FieldCodec.ForInt32(58u);

	private readonly RepeatedField<int> MissionRewardClaims_ = new RepeatedField<int>();

	public const int OfflineDaysFieldNumber = 8;

	private int OfflineDays_;

	public const int ExtRewardClaimsFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_ExtRewardClaims_codec = FieldCodec.ForInt32(74u);

	private readonly RepeatedField<int> ExtRewardClaims_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProBackFlowOperationalActivity> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(153);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public long LastLoginTime
	{
		get
		{
			return LastLoginTime_;
		}
		set
		{
			LastLoginTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LoginDays
	{
		get
		{
			return LoginDays_;
		}
		set
		{
			LoginDays_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> RewardClaims => RewardClaims_;

	[DebuggerNonUserCode]
	public RepeatedField<ProOperationalActivityEmbedMission> Missions => Missions_;

	[DebuggerNonUserCode]
	public int MissionScore
	{
		get
		{
			return MissionScore_;
		}
		set
		{
			MissionScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> MissionRewardClaims => MissionRewardClaims_;

	[DebuggerNonUserCode]
	public int OfflineDays
	{
		get
		{
			return OfflineDays_;
		}
		set
		{
			OfflineDays_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ExtRewardClaims => ExtRewardClaims_;

	[DebuggerNonUserCode]
	public ProBackFlowOperationalActivity()
	{
	}

	[DebuggerNonUserCode]
	public ProBackFlowOperationalActivity(ProBackFlowOperationalActivity p1)
		: this()
	{
		LastLoginTime_ = p1.LastLoginTime_;
		LoginDays_ = p1.LoginDays_;
		RewardClaims_ = p1.RewardClaims_.Clone();
		Missions_ = p1.Missions_.Clone();
		MissionScore_ = p1.MissionScore_;
		MissionRewardClaims_ = p1.MissionRewardClaims_.Clone();
		OfflineDays_ = p1.OfflineDays_;
		ExtRewardClaims_ = p1.ExtRewardClaims_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBackFlowOperationalActivity Clone()
	{
		return new ProBackFlowOperationalActivity(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProBackFlowOperationalActivity);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBackFlowOperationalActivity p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (LastLoginTime != p1.LastLoginTime)
		{
			return false;
		}
		if (LoginDays != p1.LoginDays)
		{
			return false;
		}
		if (!RewardClaims_.Equals(p1.RewardClaims_))
		{
			return false;
		}
		if (!Missions_.Equals(p1.Missions_))
		{
			return false;
		}
		if (MissionScore != p1.MissionScore)
		{
			return false;
		}
		if (!MissionRewardClaims_.Equals(p1.MissionRewardClaims_))
		{
			return false;
		}
		if (OfflineDays != p1.OfflineDays)
		{
			return false;
		}
		if (!ExtRewardClaims_.Equals(p1.ExtRewardClaims_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LastLoginTime != 0L)
		{
			num ^= LastLoginTime.GetHashCode();
		}
		if (LoginDays != 0)
		{
			num ^= LoginDays.GetHashCode();
		}
		num ^= RewardClaims_.GetHashCode();
		num ^= Missions_.GetHashCode();
		if (MissionScore != 0)
		{
			num ^= MissionScore.GetHashCode();
		}
		num ^= MissionRewardClaims_.GetHashCode();
		if (OfflineDays != 0)
		{
			num ^= OfflineDays.GetHashCode();
		}
		num ^= ExtRewardClaims_.GetHashCode();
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
		if (LastLoginTime != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteInt64(LastLoginTime);
		}
		if (LoginDays != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(LoginDays);
		}
		RewardClaims_.WriteTo(p1, _repeated_RewardClaims_codec);
		Missions_.WriteTo(p1, _repeated_Missions_codec);
		if (MissionScore != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(MissionScore);
		}
		MissionRewardClaims_.WriteTo(p1, _repeated_MissionRewardClaims_codec);
		if (OfflineDays != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(OfflineDays);
		}
		ExtRewardClaims_.WriteTo(p1, _repeated_ExtRewardClaims_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (LastLoginTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LastLoginTime);
		}
		if (LoginDays != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LoginDays);
		}
		num += RewardClaims_.CalculateSize(_repeated_RewardClaims_codec);
		num += Missions_.CalculateSize(_repeated_Missions_codec);
		if (MissionScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MissionScore);
		}
		num += MissionRewardClaims_.CalculateSize(_repeated_MissionRewardClaims_codec);
		if (OfflineDays != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OfflineDays);
		}
		num += ExtRewardClaims_.CalculateSize(_repeated_ExtRewardClaims_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBackFlowOperationalActivity p1)
	{
		if (p1 != null)
		{
			if (p1.LastLoginTime != 0L)
			{
				LastLoginTime = p1.LastLoginTime;
			}
			if (p1.LoginDays != 0)
			{
				LoginDays = p1.LoginDays;
			}
			RewardClaims_.Add(p1.RewardClaims_);
			Missions_.Add(p1.Missions_);
			if (p1.MissionScore != 0)
			{
				MissionScore = p1.MissionScore;
			}
			MissionRewardClaims_.Add(p1.MissionRewardClaims_);
			if (p1.OfflineDays != 0)
			{
				OfflineDays = p1.OfflineDays;
			}
			ExtRewardClaims_.Add(p1.ExtRewardClaims_);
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
			case 8u:
				LastLoginTime = p1.ReadInt64();
				break;
			case 16u:
				LoginDays = p1.ReadInt32();
				break;
			case 24u:
			case 26u:
				RewardClaims_.AddEntriesFrom(p1, _repeated_RewardClaims_codec);
				break;
			case 34u:
				Missions_.AddEntriesFrom(p1, _repeated_Missions_codec);
				break;
			case 48u:
				MissionScore = p1.ReadInt32();
				break;
			case 56u:
			case 58u:
				MissionRewardClaims_.AddEntriesFrom(p1, _repeated_MissionRewardClaims_codec);
				break;
			case 64u:
				OfflineDays = p1.ReadInt32();
				break;
			case 72u:
			case 74u:
				ExtRewardClaims_.AddEntriesFrom(p1, _repeated_ExtRewardClaims_codec);
				break;
			}
		}
	}
}
