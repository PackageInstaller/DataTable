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
	public ProSBSectChallengeInfo(ProSBSectChallengeInfo p1)
		: this()
	{
		InstanceId_ = p1.InstanceId_;
		DefenderInfo_ = ((p1.DefenderInfo_ != null) ? p1.DefenderInfo_.Clone() : null);
		DefenderSummaryInfo_ = ((p1.DefenderSummaryInfo_ != null) ? p1.DefenderSummaryInfo_.Clone() : null);
		Status_ = p1.Status_;
		StatusTimeoutTime_ = p1.StatusTimeoutTime_;
		MyForce_ = p1.MyForce_;
		OtherForce_ = p1.OtherForce_;
		GetTotalMorale_ = p1.GetTotalMorale_;
		GetTotalReputation_ = p1.GetTotalReputation_;
		DeadCharIds_ = p1.DeadCharIds_.Clone();
		CityChallengeInfos_ = p1.CityChallengeInfos_.Clone();
		RewardRecords_ = p1.RewardRecords_.Clone();
		FromRevengeId_ = p1.FromRevengeId_;
		BattleTimes_ = p1.BattleTimes_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSBSectChallengeInfo Clone()
	{
		return new ProSBSectChallengeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProSBSectChallengeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSBSectChallengeInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (InstanceId != p1.InstanceId)
		{
			return false;
		}
		if (!object.Equals(DefenderInfo, p1.DefenderInfo))
		{
			return false;
		}
		if (!object.Equals(DefenderSummaryInfo, p1.DefenderSummaryInfo))
		{
			return false;
		}
		if (Status != p1.Status)
		{
			return false;
		}
		if (StatusTimeoutTime != p1.StatusTimeoutTime)
		{
			return false;
		}
		if (MyForce != p1.MyForce)
		{
			return false;
		}
		if (OtherForce != p1.OtherForce)
		{
			return false;
		}
		if (GetTotalMorale != p1.GetTotalMorale)
		{
			return false;
		}
		if (GetTotalReputation != p1.GetTotalReputation)
		{
			return false;
		}
		if (!DeadCharIds_.Equals(p1.DeadCharIds_))
		{
			return false;
		}
		if (!CityChallengeInfos_.Equals(p1.CityChallengeInfos_))
		{
			return false;
		}
		if (!RewardRecords_.Equals(p1.RewardRecords_))
		{
			return false;
		}
		if (FromRevengeId != p1.FromRevengeId)
		{
			return false;
		}
		if (BattleTimes != p1.BattleTimes)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (InstanceId != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt64(InstanceId);
		}
		if (DefenderInfo_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(DefenderInfo);
		}
		if (DefenderSummaryInfo_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(DefenderSummaryInfo);
		}
		if (Status != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Status);
		}
		if (StatusTimeoutTime != 0L)
		{
			p1.WriteRawTag(40);
			p1.WriteInt64(StatusTimeoutTime);
		}
		if (MyForce != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(MyForce);
		}
		if (OtherForce != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(OtherForce);
		}
		if (GetTotalMorale != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(GetTotalMorale);
		}
		if (GetTotalReputation != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(GetTotalReputation);
		}
		DeadCharIds_.WriteTo(p1, _repeated_DeadCharIds_codec);
		CityChallengeInfos_.WriteTo(p1, _repeated_CityChallengeInfos_codec);
		RewardRecords_.WriteTo(p1, _repeated_RewardRecords_codec);
		if (FromRevengeId != 0L)
		{
			p1.WriteRawTag(104);
			p1.WriteUInt64(FromRevengeId);
		}
		if (BattleTimes != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(BattleTimes);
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
	public void MergeFrom(ProSBSectChallengeInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.InstanceId != 0L)
		{
			InstanceId = p1.InstanceId;
		}
		if (p1.DefenderInfo_ != null)
		{
			if (DefenderInfo_ == null)
			{
				DefenderInfo_ = new ProSBSectDefenceInfo();
			}
			DefenderInfo.MergeFrom(p1.DefenderInfo);
		}
		if (p1.DefenderSummaryInfo_ != null)
		{
			if (DefenderSummaryInfo_ == null)
			{
				DefenderSummaryInfo_ = new ProSBSectDefencePlayerSummaryInfo();
			}
			DefenderSummaryInfo.MergeFrom(p1.DefenderSummaryInfo);
		}
		if (p1.Status != 0)
		{
			Status = p1.Status;
		}
		if (p1.StatusTimeoutTime != 0L)
		{
			StatusTimeoutTime = p1.StatusTimeoutTime;
		}
		if (p1.MyForce != 0)
		{
			MyForce = p1.MyForce;
		}
		if (p1.OtherForce != 0)
		{
			OtherForce = p1.OtherForce;
		}
		if (p1.GetTotalMorale != 0)
		{
			GetTotalMorale = p1.GetTotalMorale;
		}
		if (p1.GetTotalReputation != 0)
		{
			GetTotalReputation = p1.GetTotalReputation;
		}
		DeadCharIds_.Add(p1.DeadCharIds_);
		CityChallengeInfos_.Add(p1.CityChallengeInfos_);
		RewardRecords_.Add(p1.RewardRecords_);
		if (p1.FromRevengeId != 0L)
		{
			FromRevengeId = p1.FromRevengeId;
		}
		if (p1.BattleTimes != 0)
		{
			BattleTimes = p1.BattleTimes;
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
			case 8u:
				InstanceId = p1.ReadUInt64();
				break;
			case 18u:
				if (DefenderInfo_ == null)
				{
					DefenderInfo_ = new ProSBSectDefenceInfo();
				}
				p1.ReadMessage(DefenderInfo_);
				break;
			case 26u:
				if (DefenderSummaryInfo_ == null)
				{
					DefenderSummaryInfo_ = new ProSBSectDefencePlayerSummaryInfo();
				}
				p1.ReadMessage(DefenderSummaryInfo_);
				break;
			case 32u:
				Status = p1.ReadInt32();
				break;
			case 40u:
				StatusTimeoutTime = p1.ReadInt64();
				break;
			case 48u:
				MyForce = p1.ReadInt32();
				break;
			case 56u:
				OtherForce = p1.ReadInt32();
				break;
			case 64u:
				GetTotalMorale = p1.ReadInt32();
				break;
			case 72u:
				GetTotalReputation = p1.ReadInt32();
				break;
			case 80u:
			case 82u:
				DeadCharIds_.AddEntriesFrom(p1, _repeated_DeadCharIds_codec);
				break;
			case 90u:
				CityChallengeInfos_.AddEntriesFrom(p1, _repeated_CityChallengeInfos_codec);
				break;
			case 98u:
				RewardRecords_.AddEntriesFrom(p1, _repeated_RewardRecords_codec);
				break;
			case 104u:
				FromRevengeId = p1.ReadUInt64();
				break;
			case 112u:
				BattleTimes = p1.ReadInt32();
				break;
			}
		}
	}
}
