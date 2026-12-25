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
	public GuildBattleAttackFormationStartReq(GuildBattleAttackFormationStartReq p1)
		: this()
	{
		TargetGuildId_ = p1.TargetGuildId_;
		TeamIdx_ = p1.TeamIdx_;
		ConfigId_ = p1.ConfigId_;
		Stage_ = p1.Stage_;
		AttackIdx_ = p1.AttackIdx_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildBattleAttackFormationStartReq Clone()
	{
		return new GuildBattleAttackFormationStartReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GuildBattleAttackFormationStartReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildBattleAttackFormationStartReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (TargetGuildId != p1.TargetGuildId)
		{
			return false;
		}
		if (TeamIdx != p1.TeamIdx)
		{
			return false;
		}
		if (ConfigId != p1.ConfigId)
		{
			return false;
		}
		if (Stage != p1.Stage)
		{
			return false;
		}
		if (AttackIdx != p1.AttackIdx)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (TargetGuildId != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt64(TargetGuildId);
		}
		if (TeamIdx != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(TeamIdx);
		}
		if (ConfigId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ConfigId);
		}
		if (Stage != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Stage);
		}
		if (AttackIdx != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(AttackIdx);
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
	public void MergeFrom(GuildBattleAttackFormationStartReq p1)
	{
		if (p1 != null)
		{
			if (p1.TargetGuildId != 0L)
			{
				TargetGuildId = p1.TargetGuildId;
			}
			if (p1.TeamIdx != 0)
			{
				TeamIdx = p1.TeamIdx;
			}
			if (p1.ConfigId != 0)
			{
				ConfigId = p1.ConfigId;
			}
			if (p1.Stage != 0)
			{
				Stage = p1.Stage;
			}
			if (p1.AttackIdx != 0)
			{
				AttackIdx = p1.AttackIdx;
			}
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
				TargetGuildId = p1.ReadUInt64();
				break;
			case 16u:
				TeamIdx = p1.ReadInt32();
				break;
			case 24u:
				ConfigId = p1.ReadInt32();
				break;
			case 32u:
				Stage = p1.ReadInt32();
				break;
			case 40u:
				AttackIdx = p1.ReadInt32();
				break;
			}
		}
	}
}
