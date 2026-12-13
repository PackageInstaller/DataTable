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
	public GuildBattleSimulateAttackFormationStartReq(GuildBattleSimulateAttackFormationStartReq _1)
		: this()
	{
		AttackIdx_ = _1.AttackIdx_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildBattleSimulateAttackFormationStartReq Clone()
	{
		return new GuildBattleSimulateAttackFormationStartReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GuildBattleSimulateAttackFormationStartReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildBattleSimulateAttackFormationStartReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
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
		if (AttackIdx != 0)
		{
			_1.WriteRawTag(8);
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
	public void MergeFrom(GuildBattleSimulateAttackFormationStartReq _1)
	{
		if (_1 != null)
		{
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				AttackIdx = _1.ReadInt32();
			}
		}
	}
}
