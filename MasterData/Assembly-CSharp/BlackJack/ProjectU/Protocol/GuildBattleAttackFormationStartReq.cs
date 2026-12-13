using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildBattleAttackFormationStartReq : IMessage<GuildBattleAttackFormationStartReq>, IMessage, IEquatable<GuildBattleAttackFormationStartReq>, IDeepCloneable<GuildBattleAttackFormationStartReq>
{
	private static readonly MessageParser<GuildBattleAttackFormationStartReq> _parser = new MessageParser<GuildBattleAttackFormationStartReq>(() => new GuildBattleAttackFormationStartReq());

	private UnknownFieldSet _unknownFields;

	public const int TargetGuildIdFieldNumber = 1;

	private ulong TargetGuildId_;

	public const int TeamIdxFieldNumber = 2;

	private int TeamIdx_;

	public const int ConfigIdFieldNumber = 3;

	private int ConfigId_;

	public const int StageFieldNumber = 4;

	private int Stage_;

	public const int AttackIdxFieldNumber = 5;

	private int AttackIdx_;

	[DebuggerNonUserCode]
	public static MessageParser<GuildBattleAttackFormationStartReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildBattleReflection.Descriptor.MessageTypes.get_Item(20);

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
	public int ConfigId
	{
		get
		{
			return ConfigId_;
		}
		set
		{
			ConfigId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Stage
	{
		get
		{
			return Stage_;
		}
		set
		{
			Stage_ = value;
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
	public GuildBattleAttackFormationStartReq()
	{
	}

	[DebuggerNonUserCode]
	public GuildBattleAttackFormationStartReq(GuildBattleAttackFormationStartReq _1)
		: this()
	{
		TargetGuildId_ = _1.TargetGuildId_;
		TeamIdx_ = _1.TeamIdx_;
		ConfigId_ = _1.ConfigId_;
		Stage_ = _1.Stage_;
		AttackIdx_ = _1.AttackIdx_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildBattleAttackFormationStartReq Clone()
	{
		return new GuildBattleAttackFormationStartReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GuildBattleAttackFormationStartReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildBattleAttackFormationStartReq _1)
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
		if (TeamIdx != _1.TeamIdx)
		{
			return false;
		}
		if (ConfigId != _1.ConfigId)
		{
			return false;
		}
		if (Stage != _1.Stage)
		{
			return false;
		}
		if (AttackIdx != _1.AttackIdx)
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
		if (TeamIdx != 0)
		{
			num ^= TeamIdx.GetHashCode();
		}
		if (ConfigId != 0)
		{
			num ^= ConfigId.GetHashCode();
		}
		if (Stage != 0)
		{
			num ^= Stage.GetHashCode();
		}
		if (AttackIdx != 0)
		{
			num ^= AttackIdx.GetHashCode();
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
		if (TeamIdx != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(TeamIdx);
		}
		if (ConfigId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ConfigId);
		}
		if (Stage != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Stage);
		}
		if (AttackIdx != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(AttackIdx);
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
		if (TeamIdx != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TeamIdx);
		}
		if (ConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConfigId);
		}
		if (Stage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Stage);
		}
		if (AttackIdx != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AttackIdx);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildBattleAttackFormationStartReq _1)
	{
		if (_1 != null)
		{
			if (_1.TargetGuildId != 0L)
			{
				TargetGuildId = _1.TargetGuildId;
			}
			if (_1.TeamIdx != 0)
			{
				TeamIdx = _1.TeamIdx;
			}
			if (_1.ConfigId != 0)
			{
				ConfigId = _1.ConfigId;
			}
			if (_1.Stage != 0)
			{
				Stage = _1.Stage;
			}
			if (_1.AttackIdx != 0)
			{
				AttackIdx = _1.AttackIdx;
			}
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
				TargetGuildId = _1.ReadUInt64();
				break;
			case 16u:
				TeamIdx = _1.ReadInt32();
				break;
			case 24u:
				ConfigId = _1.ReadInt32();
				break;
			case 32u:
				Stage = _1.ReadInt32();
				break;
			case 40u:
				AttackIdx = _1.ReadInt32();
				break;
			}
		}
	}
}
