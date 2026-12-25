using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProArenaBattleInfo : IMessage<ProArenaBattleInfo>, IMessage, IEquatable<ProArenaBattleInfo>, IDeepCloneable<ProArenaBattleInfo>
{
	private static readonly MessageParser<ProArenaBattleInfo> _parser = new MessageParser<ProArenaBattleInfo>(() => new ProArenaBattleInfo());

	private UnknownFieldSet _unknownFields;

	public const int OpponentInfoFieldNumber = 1;

	private ProArenaPlayerSimpleInfo OpponentInfo_;

	public const int ArenaBattleIdFieldNumber = 2;

	private int ArenaBattleId_;

	public const int OpponentIndexFieldNumber = 3;

	private int OpponentIndex_;

	public const int BattleExpiredTimeFieldNumber = 4;

	private long BattleExpiredTime_;

	public const int IsAutoBattleFieldNumber = 5;

	private bool IsAutoBattle_;

	public const int BattleAssistIdFieldNumber = 6;

	private int BattleAssistId_;

	public const int MembersFieldNumber = 7;

	private static readonly FieldCodec<ProPlayerTeamBattleFormationMember> _repeated_Members_codec = FieldCodec.ForMessage(58u, ProPlayerTeamBattleFormationMember.Parser);

	private readonly RepeatedField<ProPlayerTeamBattleFormationMember> Members_ = new RepeatedField<ProPlayerTeamBattleFormationMember>();

	public const int StatusFieldNumber = 8;

	private int Status_;

	[DebuggerNonUserCode]
	public static MessageParser<ProArenaBattleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ArenaProtocolReflection.Descriptor.MessageTypes.get_Item(43);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProArenaPlayerSimpleInfo OpponentInfo
	{
		get
		{
			return OpponentInfo_;
		}
		set
		{
			OpponentInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ArenaBattleId
	{
		get
		{
			return ArenaBattleId_;
		}
		set
		{
			ArenaBattleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int OpponentIndex
	{
		get
		{
			return OpponentIndex_;
		}
		set
		{
			OpponentIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long BattleExpiredTime
	{
		get
		{
			return BattleExpiredTime_;
		}
		set
		{
			BattleExpiredTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsAutoBattle
	{
		get
		{
			return IsAutoBattle_;
		}
		set
		{
			IsAutoBattle_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleAssistId
	{
		get
		{
			return BattleAssistId_;
		}
		set
		{
			BattleAssistId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProPlayerTeamBattleFormationMember> Members => Members_;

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
	public ProArenaBattleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProArenaBattleInfo(ProArenaBattleInfo p1)
		: this()
	{
		OpponentInfo_ = ((p1.OpponentInfo_ != null) ? p1.OpponentInfo_.Clone() : null);
		ArenaBattleId_ = p1.ArenaBattleId_;
		OpponentIndex_ = p1.OpponentIndex_;
		BattleExpiredTime_ = p1.BattleExpiredTime_;
		IsAutoBattle_ = p1.IsAutoBattle_;
		BattleAssistId_ = p1.BattleAssistId_;
		Members_ = p1.Members_.Clone();
		Status_ = p1.Status_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProArenaBattleInfo Clone()
	{
		return new ProArenaBattleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProArenaBattleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProArenaBattleInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(OpponentInfo, p1.OpponentInfo))
		{
			return false;
		}
		if (ArenaBattleId != p1.ArenaBattleId)
		{
			return false;
		}
		if (OpponentIndex != p1.OpponentIndex)
		{
			return false;
		}
		if (BattleExpiredTime != p1.BattleExpiredTime)
		{
			return false;
		}
		if (IsAutoBattle != p1.IsAutoBattle)
		{
			return false;
		}
		if (BattleAssistId != p1.BattleAssistId)
		{
			return false;
		}
		if (!Members_.Equals(p1.Members_))
		{
			return false;
		}
		if (Status != p1.Status)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OpponentInfo_ != null)
		{
			num ^= OpponentInfo.GetHashCode();
		}
		if (ArenaBattleId != 0)
		{
			num ^= ArenaBattleId.GetHashCode();
		}
		if (OpponentIndex != 0)
		{
			num ^= OpponentIndex.GetHashCode();
		}
		if (BattleExpiredTime != 0L)
		{
			num ^= BattleExpiredTime.GetHashCode();
		}
		if (IsAutoBattle)
		{
			num ^= IsAutoBattle.GetHashCode();
		}
		if (BattleAssistId != 0)
		{
			num ^= BattleAssistId.GetHashCode();
		}
		num ^= Members_.GetHashCode();
		if (Status != 0)
		{
			num ^= Status.GetHashCode();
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
		if (OpponentInfo_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(OpponentInfo);
		}
		if (ArenaBattleId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ArenaBattleId);
		}
		if (OpponentIndex != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(OpponentIndex);
		}
		if (BattleExpiredTime != 0L)
		{
			p1.WriteRawTag(32);
			p1.WriteInt64(BattleExpiredTime);
		}
		if (IsAutoBattle)
		{
			p1.WriteRawTag(40);
			p1.WriteBool(IsAutoBattle);
		}
		if (BattleAssistId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(BattleAssistId);
		}
		Members_.WriteTo(p1, _repeated_Members_codec);
		if (Status != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(Status);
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
		if (OpponentInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OpponentInfo);
		}
		if (ArenaBattleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ArenaBattleId);
		}
		if (OpponentIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OpponentIndex);
		}
		if (BattleExpiredTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BattleExpiredTime);
		}
		if (IsAutoBattle)
		{
			num += 2;
		}
		if (BattleAssistId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleAssistId);
		}
		num += Members_.CalculateSize(_repeated_Members_codec);
		if (Status != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Status);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProArenaBattleInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.OpponentInfo_ != null)
		{
			if (OpponentInfo_ == null)
			{
				OpponentInfo_ = new ProArenaPlayerSimpleInfo();
			}
			OpponentInfo.MergeFrom(p1.OpponentInfo);
		}
		if (p1.ArenaBattleId != 0)
		{
			ArenaBattleId = p1.ArenaBattleId;
		}
		if (p1.OpponentIndex != 0)
		{
			OpponentIndex = p1.OpponentIndex;
		}
		if (p1.BattleExpiredTime != 0L)
		{
			BattleExpiredTime = p1.BattleExpiredTime;
		}
		if (p1.IsAutoBattle)
		{
			IsAutoBattle = p1.IsAutoBattle;
		}
		if (p1.BattleAssistId != 0)
		{
			BattleAssistId = p1.BattleAssistId;
		}
		Members_.Add(p1.Members_);
		if (p1.Status != 0)
		{
			Status = p1.Status;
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
			case 10u:
				if (OpponentInfo_ == null)
				{
					OpponentInfo_ = new ProArenaPlayerSimpleInfo();
				}
				p1.ReadMessage(OpponentInfo_);
				break;
			case 16u:
				ArenaBattleId = p1.ReadInt32();
				break;
			case 24u:
				OpponentIndex = p1.ReadInt32();
				break;
			case 32u:
				BattleExpiredTime = p1.ReadInt64();
				break;
			case 40u:
				IsAutoBattle = p1.ReadBool();
				break;
			case 48u:
				BattleAssistId = p1.ReadInt32();
				break;
			case 58u:
				Members_.AddEntriesFrom(p1, _repeated_Members_codec);
				break;
			case 64u:
				Status = p1.ReadInt32();
				break;
			}
		}
	}
}
