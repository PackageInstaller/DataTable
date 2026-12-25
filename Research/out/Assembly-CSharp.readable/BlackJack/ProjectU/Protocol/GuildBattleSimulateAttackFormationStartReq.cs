using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildBattleSimulateAttackFormationStartReq : IMessage<GuildBattleSimulateAttackFormationStartReq>, IMessage, IEquatable<GuildBattleSimulateAttackFormationStartReq>, IDeepCloneable<GuildBattleSimulateAttackFormationStartReq>
{
	private static readonly MessageParser<GuildBattleSimulateAttackFormationStartReq> _parser = new MessageParser<GuildBattleSimulateAttackFormationStartReq>(() => new GuildBattleSimulateAttackFormationStartReq());

	private UnknownFieldSet _unknownFields;

	public const int AttackIdxFieldNumber = 1;

	private int AttackIdx_;

	[DebuggerNonUserCode]
	public static MessageParser<GuildBattleSimulateAttackFormationStartReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildBattleReflection.Descriptor.MessageTypes.get_Item(16);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public GuildBattleSimulateAttackFormationStartReq()
	{
	}

	[DebuggerNonUserCode]
	public GuildBattleSimulateAttackFormationStartReq(GuildBattleSimulateAttackFormationStartReq p1)
		: this()
	{
		AttackIdx_ = p1.AttackIdx_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildBattleSimulateAttackFormationStartReq Clone()
	{
		return new GuildBattleSimulateAttackFormationStartReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GuildBattleSimulateAttackFormationStartReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildBattleSimulateAttackFormationStartReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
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
		if (AttackIdx != 0)
		{
			p1.WriteRawTag(8);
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
	public void MergeFrom(GuildBattleSimulateAttackFormationStartReq p1)
	{
		if (p1 != null)
		{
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				AttackIdx = p1.ReadInt32();
			}
		}
	}
}
