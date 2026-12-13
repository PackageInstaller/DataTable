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
	public ProArenaBattleInfo(ProArenaBattleInfo _1)
		: this()
	{
		OpponentInfo_ = ((_1.OpponentInfo_ != null) ? _1.OpponentInfo_.Clone() : null);
		ArenaBattleId_ = _1.ArenaBattleId_;
		OpponentIndex_ = _1.OpponentIndex_;
		BattleExpiredTime_ = _1.BattleExpiredTime_;
		IsAutoBattle_ = _1.IsAutoBattle_;
		BattleAssistId_ = _1.BattleAssistId_;
		Members_ = _1.Members_.Clone();
		Status_ = _1.Status_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProArenaBattleInfo Clone()
	{
		return new ProArenaBattleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProArenaBattleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProArenaBattleInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(OpponentInfo, _1.OpponentInfo))
		{
			return false;
		}
		if (ArenaBattleId != _1.ArenaBattleId)
		{
			return false;
		}
		if (OpponentIndex != _1.OpponentIndex)
		{
			return false;
		}
		if (BattleExpiredTime != _1.BattleExpiredTime)
		{
			return false;
		}
		if (IsAutoBattle != _1.IsAutoBattle)
		{
			return false;
		}
		if (BattleAssistId != _1.BattleAssistId)
		{
			return false;
		}
		if (!Members_.Equals(_1.Members_))
		{
			return false;
		}
		if (Status != _1.Status)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (OpponentInfo_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(OpponentInfo);
		}
		if (ArenaBattleId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ArenaBattleId);
		}
		if (OpponentIndex != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(OpponentIndex);
		}
		if (BattleExpiredTime != 0L)
		{
			_1.WriteRawTag(32);
			_1.WriteInt64(BattleExpiredTime);
		}
		if (IsAutoBattle)
		{
			_1.WriteRawTag(40);
			_1.WriteBool(IsAutoBattle);
		}
		if (BattleAssistId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(BattleAssistId);
		}
		Members_.WriteTo(_1, _repeated_Members_codec);
		if (Status != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(Status);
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
	public void MergeFrom(ProArenaBattleInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.OpponentInfo_ != null)
		{
			if (OpponentInfo_ == null)
			{
				OpponentInfo_ = new ProArenaPlayerSimpleInfo();
			}
			OpponentInfo.MergeFrom(_1.OpponentInfo);
		}
		if (_1.ArenaBattleId != 0)
		{
			ArenaBattleId = _1.ArenaBattleId;
		}
		if (_1.OpponentIndex != 0)
		{
			OpponentIndex = _1.OpponentIndex;
		}
		if (_1.BattleExpiredTime != 0L)
		{
			BattleExpiredTime = _1.BattleExpiredTime;
		}
		if (_1.IsAutoBattle)
		{
			IsAutoBattle = _1.IsAutoBattle;
		}
		if (_1.BattleAssistId != 0)
		{
			BattleAssistId = _1.BattleAssistId;
		}
		Members_.Add(_1.Members_);
		if (_1.Status != 0)
		{
			Status = _1.Status;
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
			case 10u:
				if (OpponentInfo_ == null)
				{
					OpponentInfo_ = new ProArenaPlayerSimpleInfo();
				}
				_1.ReadMessage(OpponentInfo_);
				break;
			case 16u:
				ArenaBattleId = _1.ReadInt32();
				break;
			case 24u:
				OpponentIndex = _1.ReadInt32();
				break;
			case 32u:
				BattleExpiredTime = _1.ReadInt64();
				break;
			case 40u:
				IsAutoBattle = _1.ReadBool();
				break;
			case 48u:
				BattleAssistId = _1.ReadInt32();
				break;
			case 58u:
				Members_.AddEntriesFrom(_1, _repeated_Members_codec);
				break;
			case 64u:
				Status = _1.ReadInt32();
				break;
			}
		}
	}
}
