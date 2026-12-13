using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildBattleAttackFormationFinishReq : IMessage<GuildBattleAttackFormationFinishReq>, IMessage, IEquatable<GuildBattleAttackFormationFinishReq>, IDeepCloneable<GuildBattleAttackFormationFinishReq>
{
	private static readonly MessageParser<GuildBattleAttackFormationFinishReq> _parser = new MessageParser<GuildBattleAttackFormationFinishReq>(() => new GuildBattleAttackFormationFinishReq());

	private UnknownFieldSet _unknownFields;

	public const int TargetGuildIdFieldNumber = 1;

	private ulong TargetGuildId_;

	public const int AttackIdxFieldNumber = 2;

	private int AttackIdx_;

	public const int TeamIdxFieldNumber = 3;

	private int TeamIdx_;

	public const int BattleReportFieldNumber = 4;

	private ProBattleRecord BattleReport_;

	public const int StatisticsInfoFieldNumber = 5;

	private ProBattleStatisticsInfo StatisticsInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<GuildBattleAttackFormationFinishReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildBattleReflection.Descriptor.MessageTypes.get_Item(22);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong TargetGuildId
	{
		get
		{
			return TargetGuildId_;
		}
		set
		{
			TargetGuildId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AttackIdx
	{
		get
		{
			return AttackIdx_;
		}
		set
		{
			AttackIdx_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TeamIdx
	{
		get
		{
			return TeamIdx_;
		}
		set
		{
			TeamIdx_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBattleRecord BattleReport
	{
		get
		{
			return BattleReport_;
		}
		set
		{
			BattleReport_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBattleStatisticsInfo StatisticsInfo
	{
		get
		{
			return StatisticsInfo_;
		}
		set
		{
			StatisticsInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GuildBattleAttackFormationFinishReq()
	{
	}

	[DebuggerNonUserCode]
	public GuildBattleAttackFormationFinishReq(GuildBattleAttackFormationFinishReq _1)
		: this()
	{
		TargetGuildId_ = _1.TargetGuildId_;
		AttackIdx_ = _1.AttackIdx_;
		TeamIdx_ = _1.TeamIdx_;
		BattleReport_ = ((_1.BattleReport_ != null) ? _1.BattleReport_.Clone() : null);
		StatisticsInfo_ = ((_1.StatisticsInfo_ != null) ? _1.StatisticsInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildBattleAttackFormationFinishReq Clone()
	{
		return new GuildBattleAttackFormationFinishReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GuildBattleAttackFormationFinishReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildBattleAttackFormationFinishReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (TargetGuildId != _1.TargetGuildId)
		{
			return false;
		}
		if (AttackIdx != _1.AttackIdx)
		{
			return false;
		}
		if (TeamIdx != _1.TeamIdx)
		{
			return false;
		}
		if (!object.Equals(BattleReport, _1.BattleReport))
		{
			return false;
		}
		if (!object.Equals(StatisticsInfo, _1.StatisticsInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TargetGuildId != 0L)
		{
			num ^= TargetGuildId.GetHashCode();
		}
		if (AttackIdx != 0)
		{
			num ^= AttackIdx.GetHashCode();
		}
		if (TeamIdx != 0)
		{
			num ^= TeamIdx.GetHashCode();
		}
		if (BattleReport_ != null)
		{
			num ^= BattleReport.GetHashCode();
		}
		if (StatisticsInfo_ != null)
		{
			num ^= StatisticsInfo.GetHashCode();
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
		if (TargetGuildId != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt64(TargetGuildId);
		}
		if (AttackIdx != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(AttackIdx);
		}
		if (TeamIdx != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(TeamIdx);
		}
		if (BattleReport_ != null)
		{
			_1.WriteRawTag(34);
			_1.WriteMessage(BattleReport);
		}
		if (StatisticsInfo_ != null)
		{
			_1.WriteRawTag(42);
			_1.WriteMessage(StatisticsInfo);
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
		if (TargetGuildId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(TargetGuildId);
		}
		if (AttackIdx != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AttackIdx);
		}
		if (TeamIdx != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TeamIdx);
		}
		if (BattleReport_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BattleReport);
		}
		if (StatisticsInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(StatisticsInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildBattleAttackFormationFinishReq _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.TargetGuildId != 0L)
		{
			TargetGuildId = _1.TargetGuildId;
		}
		if (_1.AttackIdx != 0)
		{
			AttackIdx = _1.AttackIdx;
		}
		if (_1.TeamIdx != 0)
		{
			TeamIdx = _1.TeamIdx;
		}
		if (_1.BattleReport_ != null)
		{
			if (BattleReport_ == null)
			{
				BattleReport_ = new ProBattleRecord();
			}
			BattleReport.MergeFrom(_1.BattleReport);
		}
		if (_1.StatisticsInfo_ != null)
		{
			if (StatisticsInfo_ == null)
			{
				StatisticsInfo_ = new ProBattleStatisticsInfo();
			}
			StatisticsInfo.MergeFrom(_1.StatisticsInfo);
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
				TargetGuildId = _1.ReadUInt64();
				break;
			case 16u:
				AttackIdx = _1.ReadInt32();
				break;
			case 24u:
				TeamIdx = _1.ReadInt32();
				break;
			case 34u:
				if (BattleReport_ == null)
				{
					BattleReport_ = new ProBattleRecord();
				}
				_1.ReadMessage(BattleReport_);
				break;
			case 42u:
				if (StatisticsInfo_ == null)
				{
					StatisticsInfo_ = new ProBattleStatisticsInfo();
				}
				_1.ReadMessage(StatisticsInfo_);
				break;
			}
		}
	}
}
