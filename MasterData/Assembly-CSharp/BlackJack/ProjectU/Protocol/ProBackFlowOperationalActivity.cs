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
	public ProBackFlowOperationalActivity(ProBackFlowOperationalActivity _1)
		: this()
	{
		LastLoginTime_ = _1.LastLoginTime_;
		LoginDays_ = _1.LoginDays_;
		RewardClaims_ = _1.RewardClaims_.Clone();
		Missions_ = _1.Missions_.Clone();
		MissionScore_ = _1.MissionScore_;
		MissionRewardClaims_ = _1.MissionRewardClaims_.Clone();
		OfflineDays_ = _1.OfflineDays_;
		ExtRewardClaims_ = _1.ExtRewardClaims_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBackFlowOperationalActivity Clone()
	{
		return new ProBackFlowOperationalActivity(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProBackFlowOperationalActivity);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBackFlowOperationalActivity _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (LastLoginTime != _1.LastLoginTime)
		{
			return false;
		}
		if (LoginDays != _1.LoginDays)
		{
			return false;
		}
		if (!RewardClaims_.Equals(_1.RewardClaims_))
		{
			return false;
		}
		if (!Missions_.Equals(_1.Missions_))
		{
			return false;
		}
		if (MissionScore != _1.MissionScore)
		{
			return false;
		}
		if (!MissionRewardClaims_.Equals(_1.MissionRewardClaims_))
		{
			return false;
		}
		if (OfflineDays != _1.OfflineDays)
		{
			return false;
		}
		if (!ExtRewardClaims_.Equals(_1.ExtRewardClaims_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (LastLoginTime != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteInt64(LastLoginTime);
		}
		if (LoginDays != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(LoginDays);
		}
		RewardClaims_.WriteTo(_1, _repeated_RewardClaims_codec);
		Missions_.WriteTo(_1, _repeated_Missions_codec);
		if (MissionScore != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(MissionScore);
		}
		MissionRewardClaims_.WriteTo(_1, _repeated_MissionRewardClaims_codec);
		if (OfflineDays != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(OfflineDays);
		}
		ExtRewardClaims_.WriteTo(_1, _repeated_ExtRewardClaims_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ProBackFlowOperationalActivity _1)
	{
		if (_1 != null)
		{
			if (_1.LastLoginTime != 0L)
			{
				LastLoginTime = _1.LastLoginTime;
			}
			if (_1.LoginDays != 0)
			{
				LoginDays = _1.LoginDays;
			}
			RewardClaims_.Add(_1.RewardClaims_);
			Missions_.Add(_1.Missions_);
			if (_1.MissionScore != 0)
			{
				MissionScore = _1.MissionScore;
			}
			MissionRewardClaims_.Add(_1.MissionRewardClaims_);
			if (_1.OfflineDays != 0)
			{
				OfflineDays = _1.OfflineDays;
			}
			ExtRewardClaims_.Add(_1.ExtRewardClaims_);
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
			case 8u:
				LastLoginTime = _1.ReadInt64();
				break;
			case 16u:
				LoginDays = _1.ReadInt32();
				break;
			case 24u:
			case 26u:
				RewardClaims_.AddEntriesFrom(_1, _repeated_RewardClaims_codec);
				break;
			case 34u:
				Missions_.AddEntriesFrom(_1, _repeated_Missions_codec);
				break;
			case 48u:
				MissionScore = _1.ReadInt32();
				break;
			case 56u:
			case 58u:
				MissionRewardClaims_.AddEntriesFrom(_1, _repeated_MissionRewardClaims_codec);
				break;
			case 64u:
				OfflineDays = _1.ReadInt32();
				break;
			case 72u:
			case 74u:
				ExtRewardClaims_.AddEntriesFrom(_1, _repeated_ExtRewardClaims_codec);
				break;
			}
		}
	}
}
