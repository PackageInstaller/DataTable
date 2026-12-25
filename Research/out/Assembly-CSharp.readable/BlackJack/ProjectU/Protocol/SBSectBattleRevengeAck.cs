using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectBattleRevengeAck : IMessage<SBSectBattleRevengeAck>, IMessage, IEquatable<SBSectBattleRevengeAck>, IDeepCloneable<SBSectBattleRevengeAck>
{
	private static readonly MessageParser<SBSectBattleRevengeAck> _parser = new MessageParser<SBSectBattleRevengeAck>(() => new SBSectBattleRevengeAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int FromRevengeIdFieldNumber = 2;

	private ulong FromRevengeId_;

	public const int InstanceIdFieldNumber = 3;

	private ulong InstanceId_;

	public const int MatchedUserInfoFieldNumber = 4;

	private ProSBSectDefenceInfo MatchedUserInfo_;

	public const int ConfirmEndTimeFieldNumber = 5;

	private long ConfirmEndTime_;

	public const int OtherForceFieldNumber = 6;

	private int OtherForce_;

	public const int DefenderSummaryInfoFieldNumber = 7;

	private ProSBSectDefencePlayerSummaryInfo DefenderSummaryInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<SBSectBattleRevengeAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelfBuildSectReflection.Descriptor.MessageTypes.get_Item(42);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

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
	public ProSBSectDefenceInfo MatchedUserInfo
	{
		get
		{
			return MatchedUserInfo_;
		}
		set
		{
			MatchedUserInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long ConfirmEndTime
	{
		get
		{
			return ConfirmEndTime_;
		}
		set
		{
			ConfirmEndTime_ = value;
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
	public SBSectBattleRevengeAck()
	{
	}

	[DebuggerNonUserCode]
	public SBSectBattleRevengeAck(SBSectBattleRevengeAck p1)
		: this()
	{
		Result_ = p1.Result_;
		FromRevengeId_ = p1.FromRevengeId_;
		InstanceId_ = p1.InstanceId_;
		MatchedUserInfo_ = ((p1.MatchedUserInfo_ != null) ? p1.MatchedUserInfo_.Clone() : null);
		ConfirmEndTime_ = p1.ConfirmEndTime_;
		OtherForce_ = p1.OtherForce_;
		DefenderSummaryInfo_ = ((p1.DefenderSummaryInfo_ != null) ? p1.DefenderSummaryInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectBattleRevengeAck Clone()
	{
		return new SBSectBattleRevengeAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SBSectBattleRevengeAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectBattleRevengeAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (FromRevengeId != p1.FromRevengeId)
		{
			return false;
		}
		if (InstanceId != p1.InstanceId)
		{
			return false;
		}
		if (!object.Equals(MatchedUserInfo, p1.MatchedUserInfo))
		{
			return false;
		}
		if (ConfirmEndTime != p1.ConfirmEndTime)
		{
			return false;
		}
		if (OtherForce != p1.OtherForce)
		{
			return false;
		}
		if (!object.Equals(DefenderSummaryInfo, p1.DefenderSummaryInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (FromRevengeId != 0L)
		{
			num ^= FromRevengeId.GetHashCode();
		}
		if (InstanceId != 0L)
		{
			num ^= InstanceId.GetHashCode();
		}
		if (MatchedUserInfo_ != null)
		{
			num ^= MatchedUserInfo.GetHashCode();
		}
		if (ConfirmEndTime != 0L)
		{
			num ^= ConfirmEndTime.GetHashCode();
		}
		if (OtherForce != 0)
		{
			num ^= OtherForce.GetHashCode();
		}
		if (DefenderSummaryInfo_ != null)
		{
			num ^= DefenderSummaryInfo.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (FromRevengeId != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteUInt64(FromRevengeId);
		}
		if (InstanceId != 0L)
		{
			p1.WriteRawTag(24);
			p1.WriteUInt64(InstanceId);
		}
		if (MatchedUserInfo_ != null)
		{
			p1.WriteRawTag(34);
			p1.WriteMessage(MatchedUserInfo);
		}
		if (ConfirmEndTime != 0L)
		{
			p1.WriteRawTag(40);
			p1.WriteInt64(ConfirmEndTime);
		}
		if (OtherForce != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(OtherForce);
		}
		if (DefenderSummaryInfo_ != null)
		{
			p1.WriteRawTag(58);
			p1.WriteMessage(DefenderSummaryInfo);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (FromRevengeId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(FromRevengeId);
		}
		if (InstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(InstanceId);
		}
		if (MatchedUserInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MatchedUserInfo);
		}
		if (ConfirmEndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ConfirmEndTime);
		}
		if (OtherForce != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OtherForce);
		}
		if (DefenderSummaryInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DefenderSummaryInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSectBattleRevengeAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.FromRevengeId != 0L)
		{
			FromRevengeId = p1.FromRevengeId;
		}
		if (p1.InstanceId != 0L)
		{
			InstanceId = p1.InstanceId;
		}
		if (p1.MatchedUserInfo_ != null)
		{
			if (MatchedUserInfo_ == null)
			{
				MatchedUserInfo_ = new ProSBSectDefenceInfo();
			}
			MatchedUserInfo.MergeFrom(p1.MatchedUserInfo);
		}
		if (p1.ConfirmEndTime != 0L)
		{
			ConfirmEndTime = p1.ConfirmEndTime;
		}
		if (p1.OtherForce != 0)
		{
			OtherForce = p1.OtherForce;
		}
		if (p1.DefenderSummaryInfo_ != null)
		{
			if (DefenderSummaryInfo_ == null)
			{
				DefenderSummaryInfo_ = new ProSBSectDefencePlayerSummaryInfo();
			}
			DefenderSummaryInfo.MergeFrom(p1.DefenderSummaryInfo);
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				FromRevengeId = p1.ReadUInt64();
				break;
			case 24u:
				InstanceId = p1.ReadUInt64();
				break;
			case 34u:
				if (MatchedUserInfo_ == null)
				{
					MatchedUserInfo_ = new ProSBSectDefenceInfo();
				}
				p1.ReadMessage(MatchedUserInfo_);
				break;
			case 40u:
				ConfirmEndTime = p1.ReadInt64();
				break;
			case 48u:
				OtherForce = p1.ReadInt32();
				break;
			case 58u:
				if (DefenderSummaryInfo_ == null)
				{
					DefenderSummaryInfo_ = new ProSBSectDefencePlayerSummaryInfo();
				}
				p1.ReadMessage(DefenderSummaryInfo_);
				break;
			}
		}
	}
}
