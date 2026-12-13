using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSBSectChallengeInfo : IMessage<ProSBSectChallengeInfo>, IMessage, IEquatable<ProSBSectChallengeInfo>, IDeepCloneable<ProSBSectChallengeInfo>
{
	private static readonly MessageParser<ProSBSectChallengeInfo> _parser = new MessageParser<ProSBSectChallengeInfo>(() => new ProSBSectChallengeInfo());

	private UnknownFieldSet _unknownFields;

	public const int InstanceIdFieldNumber = 1;

	private ulong InstanceId_;

	public const int DefenderInfoFieldNumber = 2;

	private ProSBSectDefenceInfo DefenderInfo_;

	public const int DefenderSummaryInfoFieldNumber = 3;

	private ProSBSectDefencePlayerSummaryInfo DefenderSummaryInfo_;

	public const int StatusFieldNumber = 4;

	private int Status_;

	public const int StatusTimeoutTimeFieldNumber = 5;

	private long StatusTimeoutTime_;

	public const int MyForceFieldNumber = 6;

	private int MyForce_;

	public const int OtherForceFieldNumber = 7;

	private int OtherForce_;

	public const int GetTotalMoraleFieldNumber = 8;

	private int GetTotalMorale_;

	public const int GetTotalReputationFieldNumber = 9;

	private int GetTotalReputation_;

	public const int DeadCharIdsFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_DeadCharIds_codec = FieldCodec.ForInt32(82u);

	private readonly RepeatedField<int> DeadCharIds_ = new RepeatedField<int>();

	public const int CityChallengeInfosFieldNumber = 11;

	private static readonly FieldCodec<ProSBSectCityChallengeInfo> _repeated_CityChallengeInfos_codec = FieldCodec.ForMessage(90u, ProSBSectCityChallengeInfo.Parser);

	private readonly RepeatedField<ProSBSectCityChallengeInfo> CityChallengeInfos_ = new RepeatedField<ProSBSectCityChallengeInfo>();

	public const int RewardRecordsFieldNumber = 12;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_RewardRecords_codec = FieldCodec.ForMessage(98u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> RewardRecords_ = new RepeatedField<ProBagItemInfo>();

	public const int FromRevengeIdFieldNumber = 13;

	private ulong FromRevengeId_;

	public const int BattleTimesFieldNumber = 14;

	private int BattleTimes_;

	[DebuggerNonUserCode]
	public static MessageParser<ProSBSectChallengeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelfBuildSectReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong InstanceId
	{
		get
		{
			return InstanceId_;
		}
		set
		{
			InstanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSBSectDefenceInfo DefenderInfo
	{
		get
		{
			return DefenderInfo_;
		}
		set
		{
			DefenderInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSBSectDefencePlayerSummaryInfo DefenderSummaryInfo
	{
		get
		{
			return DefenderSummaryInfo_;
		}
		set
		{
			DefenderSummaryInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Status
	{
		get
		{
			return Status_;
		}
		set
		{
			Status_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long StatusTimeoutTime
	{
		get
		{
			return StatusTimeoutTime_;
		}
		set
		{
			StatusTimeoutTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MyForce
	{
		get
		{
			return MyForce_;
		}
		set
		{
			MyForce_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int OtherForce
	{
		get
		{
			return OtherForce_;
		}
		set
		{
			OtherForce_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GetTotalMorale
	{
		get
		{
			return GetTotalMorale_;
		}
		set
		{
			GetTotalMorale_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GetTotalReputation
	{
		get
		{
			return GetTotalReputation_;
		}
		set
		{
			GetTotalReputation_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> DeadCharIds => DeadCharIds_;

	[DebuggerNonUserCode]
	public RepeatedField<ProSBSectCityChallengeInfo> CityChallengeInfos => CityChallengeInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> RewardRecords => RewardRecords_;

	[DebuggerNonUserCode]
	public ulong FromRevengeId
	{
		get
		{
			return FromRevengeId_;
		}
		set
		{
			FromRevengeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleTimes
	{
		get
		{
			return BattleTimes_;
		}
		set
		{
			BattleTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSBSectChallengeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSBSectChallengeInfo(ProSBSectChallengeInfo _1)
		: this()
	{
		InstanceId_ = _1.InstanceId_;
		DefenderInfo_ = ((_1.DefenderInfo_ != null) ? _1.DefenderInfo_.Clone() : null);
		DefenderSummaryInfo_ = ((_1.DefenderSummaryInfo_ != null) ? _1.DefenderSummaryInfo_.Clone() : null);
		Status_ = _1.Status_;
		StatusTimeoutTime_ = _1.StatusTimeoutTime_;
		MyForce_ = _1.MyForce_;
		OtherForce_ = _1.OtherForce_;
		GetTotalMorale_ = _1.GetTotalMorale_;
		GetTotalReputation_ = _1.GetTotalReputation_;
		DeadCharIds_ = _1.DeadCharIds_.Clone();
		CityChallengeInfos_ = _1.CityChallengeInfos_.Clone();
		RewardRecords_ = _1.RewardRecords_.Clone();
		FromRevengeId_ = _1.FromRevengeId_;
		BattleTimes_ = _1.BattleTimes_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSBSectChallengeInfo Clone()
	{
		return new ProSBSectChallengeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSBSectChallengeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSBSectChallengeInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (InstanceId != _1.InstanceId)
		{
			return false;
		}
		if (!object.Equals(DefenderInfo, _1.DefenderInfo))
		{
			return false;
		}
		if (!object.Equals(DefenderSummaryInfo, _1.DefenderSummaryInfo))
		{
			return false;
		}
		if (Status != _1.Status)
		{
			return false;
		}
		if (StatusTimeoutTime != _1.StatusTimeoutTime)
		{
			return false;
		}
		if (MyForce != _1.MyForce)
		{
			return false;
		}
		if (OtherForce != _1.OtherForce)
		{
			return false;
		}
		if (GetTotalMorale != _1.GetTotalMorale)
		{
			return false;
		}
		if (GetTotalReputation != _1.GetTotalReputation)
		{
			return false;
		}
		if (!DeadCharIds_.Equals(_1.DeadCharIds_))
		{
			return false;
		}
		if (!CityChallengeInfos_.Equals(_1.CityChallengeInfos_))
		{
			return false;
		}
		if (!RewardRecords_.Equals(_1.RewardRecords_))
		{
			return false;
		}
		if (FromRevengeId != _1.FromRevengeId)
		{
			return false;
		}
		if (BattleTimes != _1.BattleTimes)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (InstanceId != 0L)
		{
			num ^= InstanceId.GetHashCode();
		}
		if (DefenderInfo_ != null)
		{
			num ^= DefenderInfo.GetHashCode();
		}
		if (DefenderSummaryInfo_ != null)
		{
			num ^= DefenderSummaryInfo.GetHashCode();
		}
		if (Status != 0)
		{
			num ^= Status.GetHashCode();
		}
		if (StatusTimeoutTime != 0L)
		{
			num ^= StatusTimeoutTime.GetHashCode();
		}
		if (MyForce != 0)
		{
			num ^= MyForce.GetHashCode();
		}
		if (OtherForce != 0)
		{
			num ^= OtherForce.GetHashCode();
		}
		if (GetTotalMorale != 0)
		{
			num ^= GetTotalMorale.GetHashCode();
		}
		if (GetTotalReputation != 0)
		{
			num ^= GetTotalReputation.GetHashCode();
		}
		num ^= DeadCharIds_.GetHashCode();
		num ^= CityChallengeInfos_.GetHashCode();
		num ^= RewardRecords_.GetHashCode();
		if (FromRevengeId != 0L)
		{
			num ^= FromRevengeId.GetHashCode();
		}
		if (BattleTimes != 0)
		{
			num ^= BattleTimes.GetHashCode();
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
		if (InstanceId != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt64(InstanceId);
		}
		if (DefenderInfo_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(DefenderInfo);
		}
		if (DefenderSummaryInfo_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(DefenderSummaryInfo);
		}
		if (Status != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Status);
		}
		if (StatusTimeoutTime != 0L)
		{
			_1.WriteRawTag(40);
			_1.WriteInt64(StatusTimeoutTime);
		}
		if (MyForce != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(MyForce);
		}
		if (OtherForce != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(OtherForce);
		}
		if (GetTotalMorale != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(GetTotalMorale);
		}
		if (GetTotalReputation != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(GetTotalReputation);
		}
		DeadCharIds_.WriteTo(_1, _repeated_DeadCharIds_codec);
		CityChallengeInfos_.WriteTo(_1, _repeated_CityChallengeInfos_codec);
		RewardRecords_.WriteTo(_1, _repeated_RewardRecords_codec);
		if (FromRevengeId != 0L)
		{
			_1.WriteRawTag(104);
			_1.WriteUInt64(FromRevengeId);
		}
		if (BattleTimes != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(BattleTimes);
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
		if (InstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(InstanceId);
		}
		if (DefenderInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DefenderInfo);
		}
		if (DefenderSummaryInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DefenderSummaryInfo);
		}
		if (Status != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Status);
		}
		if (StatusTimeoutTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(StatusTimeoutTime);
		}
		if (MyForce != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MyForce);
		}
		if (OtherForce != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OtherForce);
		}
		if (GetTotalMorale != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GetTotalMorale);
		}
		if (GetTotalReputation != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GetTotalReputation);
		}
		num += DeadCharIds_.CalculateSize(_repeated_DeadCharIds_codec);
		num += CityChallengeInfos_.CalculateSize(_repeated_CityChallengeInfos_codec);
		num += RewardRecords_.CalculateSize(_repeated_RewardRecords_codec);
		if (FromRevengeId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(FromRevengeId);
		}
		if (BattleTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleTimes);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSBSectChallengeInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.InstanceId != 0L)
		{
			InstanceId = _1.InstanceId;
		}
		if (_1.DefenderInfo_ != null)
		{
			if (DefenderInfo_ == null)
			{
				DefenderInfo_ = new ProSBSectDefenceInfo();
			}
			DefenderInfo.MergeFrom(_1.DefenderInfo);
		}
		if (_1.DefenderSummaryInfo_ != null)
		{
			if (DefenderSummaryInfo_ == null)
			{
				DefenderSummaryInfo_ = new ProSBSectDefencePlayerSummaryInfo();
			}
			DefenderSummaryInfo.MergeFrom(_1.DefenderSummaryInfo);
		}
		if (_1.Status != 0)
		{
			Status = _1.Status;
		}
		if (_1.StatusTimeoutTime != 0L)
		{
			StatusTimeoutTime = _1.StatusTimeoutTime;
		}
		if (_1.MyForce != 0)
		{
			MyForce = _1.MyForce;
		}
		if (_1.OtherForce != 0)
		{
			OtherForce = _1.OtherForce;
		}
		if (_1.GetTotalMorale != 0)
		{
			GetTotalMorale = _1.GetTotalMorale;
		}
		if (_1.GetTotalReputation != 0)
		{
			GetTotalReputation = _1.GetTotalReputation;
		}
		DeadCharIds_.Add(_1.DeadCharIds_);
		CityChallengeInfos_.Add(_1.CityChallengeInfos_);
		RewardRecords_.Add(_1.RewardRecords_);
		if (_1.FromRevengeId != 0L)
		{
			FromRevengeId = _1.FromRevengeId;
		}
		if (_1.BattleTimes != 0)
		{
			BattleTimes = _1.BattleTimes;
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
			case 8u:
				InstanceId = _1.ReadUInt64();
				break;
			case 18u:
				if (DefenderInfo_ == null)
				{
					DefenderInfo_ = new ProSBSectDefenceInfo();
				}
				_1.ReadMessage(DefenderInfo_);
				break;
			case 26u:
				if (DefenderSummaryInfo_ == null)
				{
					DefenderSummaryInfo_ = new ProSBSectDefencePlayerSummaryInfo();
				}
				_1.ReadMessage(DefenderSummaryInfo_);
				break;
			case 32u:
				Status = _1.ReadInt32();
				break;
			case 40u:
				StatusTimeoutTime = _1.ReadInt64();
				break;
			case 48u:
				MyForce = _1.ReadInt32();
				break;
			case 56u:
				OtherForce = _1.ReadInt32();
				break;
			case 64u:
				GetTotalMorale = _1.ReadInt32();
				break;
			case 72u:
				GetTotalReputation = _1.ReadInt32();
				break;
			case 80u:
			case 82u:
				DeadCharIds_.AddEntriesFrom(_1, _repeated_DeadCharIds_codec);
				break;
			case 90u:
				CityChallengeInfos_.AddEntriesFrom(_1, _repeated_CityChallengeInfos_codec);
				break;
			case 98u:
				RewardRecords_.AddEntriesFrom(_1, _repeated_RewardRecords_codec);
				break;
			case 104u:
				FromRevengeId = _1.ReadUInt64();
				break;
			case 112u:
				BattleTimes = _1.ReadInt32();
				break;
			}
		}
	}
}
